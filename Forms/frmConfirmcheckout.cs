using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.Forms
{
    // Shows one checked-in guest's bill and completes check-out.
    // Closes with DialogResult.OK only when the check-out was saved.
    public partial class frmConfirmcheckout : Form
    {
        private static readonly Color NormalText = Color.FromArgb(45, 55, 50);
        private static readonly Color WarningText = Color.FromArgb(160, 40, 40);

        private readonly int _reservationId;

        private string _bookingRef;
        private string _guestName;
        private string _roomNumbers;   // Null when no room is assigned
        private StayBill _bill;        // Null when the guest cannot be checked out

        // Used by the Visual Studio designer. The app opens the form with a reservation number.
        public frmConfirmcheckout() : this(0)
        {
        }

        public frmConfirmcheckout(int reservationId)
        {
            InitializeComponent();
            _reservationId = reservationId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
                LoadStay();
        }

        // Reads the reservation and works out its bill. Runs when the form opens, and again
        // before check-out so a payment recorded elsewhere is included.
        private void LoadStay()
        {
            DataTable table;

            try
            {
                table = DbHelper.GetTable(
                    "SELECT r.booking_ref, r.status, g.full_name, r.check_in_date, r.check_out_date, r.actual_check_in, " +
                    "GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') AS room_numbers, " +
                    "GROUP_CONCAT(DISTINCT rt.type_name ORDER BY rt.type_name SEPARATOR ', ') AS room_types, " +
                    "COALESCE(SUM(rr.weekday_rate), 0) AS weekday_rate, " +
                    "COALESCE(SUM(rr.weekend_rate), 0) AS weekend_rate, " +
                    "COALESCE((SELECT SUM(c.amount) FROM charges c WHERE c.reservation_id = r.reservation_id), 0) AS extra_charges, " +
                    "COALESCE((SELECT SUM(p.amount) FROM payments p WHERE p.reservation_id = r.reservation_id), 0) AS paid " +
                    "FROM reservations r " +
                    "JOIN guests g ON g.guest_id = r.guest_id " +
                    "LEFT JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                    "LEFT JOIN rooms rm ON rm.room_id = rr.room_id " +
                    "LEFT JOIN room_types rt ON rt.room_type_id = rm.room_type_id " +
                    "WHERE r.reservation_id = @id " +
                    "GROUP BY r.reservation_id, r.booking_ref, r.status, g.full_name, " +
                    "r.check_in_date, r.check_out_date, r.actual_check_in",
                    new MySqlParameter("@id", _reservationId));
            }
            catch (Exception ex)
            {
                ShowProblem("Could not load this reservation. " + ex.Message);
                return;
            }

            if (table.Rows.Count == 0)
            {
                ShowProblem("This reservation could not be found.");
                return;
            }

            DataRow row = table.Rows[0];

            _bookingRef = row["booking_ref"].ToString();
            _guestName = row["full_name"].ToString();
            _roomNumbers = row["room_numbers"] == DBNull.Value ? null : row["room_numbers"].ToString();

            txtBookingRef.Text = _bookingRef;
            txtGuestName.Text = _guestName;
            txtRoomNo.Text = string.IsNullOrEmpty(_roomNumbers) ? "No room assigned" : _roomNumbers;
            txtRoomType.Text = row["room_types"] == DBNull.Value ? "" : row["room_types"].ToString();
            txtCheckedInAt.Text = row["actual_check_in"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["actual_check_in"]).ToString("MMM dd, yyyy hh:mm tt");

            if (row["status"].ToString() != "CheckedIn")
            {
                ShowProblem("This guest is not checked in. Only checked-in guests can be checked out.");
                return;
            }

            DateTime checkIn = Convert.ToDateTime(row["check_in_date"]);
            DateTime checkOut = Convert.ToDateTime(row["check_out_date"]);

            _bill = StayBill.Calculate(checkIn, checkOut,
                Convert.ToDecimal(row["weekday_rate"]),
                Convert.ToDecimal(row["weekend_rate"]),
                Convert.ToDecimal(row["extra_charges"]),
                Convert.ToDecimal(row["paid"]));

            txtCheckIn.Text = checkIn.ToString("MMM dd, yyyy");
            txtCheckOut.Text = checkOut.ToString("MMM dd, yyyy");
            txtNights.Text = _bill.Nights.ToString();
            txtRoomCharges.Text = Peso(_bill.RoomCharges);
            txtExtraCharges.Text = Peso(_bill.ExtraCharges);
            txtTotalCharges.Text = Peso(_bill.TotalCharges);
            txtPaidSoFar.Text = Peso(_bill.Paid);

            UpdateBill();
        }

        private void ShowProblem(string message)
        {
            _bill = null;

            txtNights.Clear();
            txtRoomCharges.Clear();
            txtExtraCharges.Clear();
            txtTotalCharges.Clear();
            txtPaidSoFar.Clear();

            lblNotice.Text = message;
            lblNotice.ForeColor = WarningText;

            UpdateBill();   // Clears the balance and change, and disables Check Out
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            UpdateBill();
        }

        // Works out the balance, change, and notice from the amount typed in Amount Paid
        private void UpdateBill()
        {
            if (_bill == null)
            {
                txtBalance.Text = Peso(0m);
                txtChange.Text = Peso(0m);
                btnCheckOut.Enabled = false;
                return;
            }

            decimal tendered = GetAmountPaid();
            bool enough = tendered >= _bill.Balance;

            txtBalance.Text = Peso(_bill.Balance);
            txtChange.Text = Peso(Math.Max(0m, tendered - _bill.Balance));
            btnCheckOut.Enabled = enough;

            if (!enough)
            {
                lblNotice.Text = "Collect " + Peso(_bill.Balance - tendered) + " before checking out.";
                lblNotice.ForeColor = WarningText;
            }
            else if (_bill.Balance == 0m)
            {
                lblNotice.Text = "This guest has no balance. Check out when ready.";
                lblNotice.ForeColor = NormalText;
            }
            else
            {
                lblNotice.Text = "Payment covers the balance. Confirm to check the guest out.";
                lblNotice.ForeColor = NormalText;
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (_bill == null)
            {
                Warn("This guest cannot be checked out.");
                return;
            }

            decimal balanceShown = _bill.Balance;

            // Reload first, in case a payment was recorded on the Billing page while this window was open
            LoadStay();

            if (_bill == null)
                return;   // LoadStay has already explained why

            if (_bill.Balance != balanceShown)
            {
                Warn("The bill has changed. Please check the new balance before checking out.");
                return;
            }

            decimal tendered = GetAmountPaid();

            if (tendered < _bill.Balance)
            {
                Warn("The guest still owes " + Peso(_bill.Balance - tendered) +
                     ". Please collect the full amount before checking out.");
                txtAmountPaid.Focus();
                return;
            }

            if (Session.CurrentUser == null)
            {
                Warn("Please sign in again.");
                return;
            }

            string room = string.IsNullOrEmpty(_roomNumbers) ? "(no room)" : _roomNumbers;

            if (MessageBox.Show("Check out " + _guestName + " from Room " + room + "?",
                    "Confirm Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            decimal amountDue = _bill.Balance;
            decimal change = Math.Max(0m, tendered - amountDue);

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    if (amountDue > 0m)
                    {
                        using (var payment = new MySqlCommand(
                            "INSERT INTO payments (reservation_id, amount, method, payment_type, amount_tendered, change_given, received_by) " +
                            "VALUES (@id, @amount, 'Cash', 'Full', @tender, @change, @user)", connection, transaction))
                        {
                            payment.Parameters.AddWithValue("@id", _reservationId);
                            payment.Parameters.AddWithValue("@amount", amountDue);
                            payment.Parameters.AddWithValue("@tender", tendered);
                            payment.Parameters.AddWithValue("@change", change);
                            payment.Parameters.AddWithValue("@user", Session.CurrentUser.UserId);
                            payment.ExecuteNonQuery();
                        }
                    }

                    using (var command = new MySqlCommand(
                        "UPDATE reservations SET status='CheckedOut', actual_check_out=NOW() " +
                        "WHERE reservation_id=@id AND status='CheckedIn'", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", _reservationId);

                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException(
                                "The reservation is no longer checked in. Refresh the list and try again.");
                    }

                    using (var command = new MySqlCommand(
                        "UPDATE rooms rm " +
                        "JOIN reservation_rooms rr ON rr.room_id = rm.room_id " +
                        "JOIN room_status currentStatus ON currentStatus.room_status_id = rm.room_status_id " +
                        "JOIN room_status availableStatus ON availableStatus.status_name = 'AVAILABLE' " +
                        "SET rm.room_status_id = availableStatus.room_status_id " +
                        "WHERE rr.reservation_id = @id AND currentStatus.status_name = 'OCCUPIED'", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", _reservationId);
                        command.ExecuteNonQuery();
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-out could not be completed. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Check-out completed. Change: " + Peso(change), "Check-Out",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Saved. Closing with OK tells the list to reload.
            DialogResult = DialogResult.OK;
        }

        private decimal GetAmountPaid()
        {
            decimal amount;

            if (decimal.TryParse(txtAmountPaid.Text.Trim(), out amount) && amount > 0m)
                return amount;

            return 0m;
        }

        private static string Peso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // The bill rules for a stay. The check-out list and the bill form both use this,
    // so they always show the same numbers.
    public sealed class StayBill
    {
        public int Nights { get; private set; }
        public decimal RoomCharges { get; private set; }
        public decimal ExtraCharges { get; private set; }
        public decimal TotalCharges { get; private set; }   // Room charges plus extra charges
        public decimal Paid { get; private set; }
        public decimal Balance { get; private set; }        // Still owed. Never below zero.

        public static StayBill Calculate(DateTime checkIn, DateTime checkOut,
            decimal weekdayRate, decimal weekendRate, decimal extraCharges, decimal paid)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);

            decimal roomCharges = 0m;

            for (int i = 0; i < nights; i++)
            {
                DayOfWeek day = checkIn.Date.AddDays(i).DayOfWeek;
                bool weekend = day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
                roomCharges += weekend ? weekendRate : weekdayRate;
            }

            decimal total = roomCharges + extraCharges;

            return new StayBill
            {
                Nights = nights,
                RoomCharges = roomCharges,
                ExtraCharges = extraCharges,
                TotalCharges = total,
                Paid = paid,
                Balance = Math.Max(0m, total - paid)
            };
        }
    }
}
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;

namespace hotelReservation.Forms
{
    // Shows one reservation and confirms the guest's check-in.
    // Closes with DialogResult.OK only when the check-in was saved.
    public partial class frmConfirmcheckin : Form
    {
        private static readonly Color NormalText = Color.FromArgb(45, 55, 50);
        private static readonly Color WarningText = Color.FromArgb(160, 40, 40);

        private readonly int _reservationId;

        private string _bookingRef;
        private string _status;       // Database value: Confirmed or CheckedIn
        private string _roomNumbers;  // Null when no room is assigned
        private DateTime _checkIn;

        public frmConfirmcheckin(int reservationId)
        {
            InitializeComponent();
            _reservationId = reservationId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadDetails();
        }

        private void LoadDetails()
        {
            DataTable table;

            try
            {
                table = DbHelper.GetTable(
                    "SELECT r.booking_ref, r.status, r.check_in_date, r.check_out_date, r.adults, " +
                    "g.full_name, g.phone, g.email, " +
                    "GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') AS room_numbers, " +
                    "GROUP_CONCAT(DISTINCT rt.type_name ORDER BY rt.type_name SEPARATOR ', ') AS room_types " +
                    "FROM reservations r " +
                    "JOIN guests g ON g.guest_id = r.guest_id " +
                    "LEFT JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                    "LEFT JOIN rooms rm ON rm.room_id = rr.room_id " +
                    "LEFT JOIN room_types rt ON rt.room_type_id = rm.room_type_id " +
                    "WHERE r.reservation_id = @id " +
                    "GROUP BY r.reservation_id, r.booking_ref, r.status, r.check_in_date, r.check_out_date, " +
                    "r.adults, g.full_name, g.phone, g.email",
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
            _status = row["status"].ToString();
            _checkIn = Convert.ToDateTime(row["check_in_date"]);
            _roomNumbers = row["room_numbers"] == DBNull.Value ? null : row["room_numbers"].ToString();

            txtBookingRef.Text = _bookingRef;
            txtGuestName.Text = row["full_name"].ToString();
            txtPhone.Text = row["phone"].ToString();
            txtEmail.Text = row["email"].ToString();
            txtGuests.Text = row["adults"].ToString();
            txtRoomNo.Text = string.IsNullOrEmpty(_roomNumbers) ? "No room assigned" : _roomNumbers;
            txtRoomType.Text = row["room_types"] == DBNull.Value ? "" : row["room_types"].ToString();
            txtCheckIn.Text = _checkIn.ToString("MMM dd, yyyy");
            txtCheckOut.Text = Convert.ToDateTime(row["check_out_date"]).ToString("MMM dd, yyyy");
            txtStatus.Text = DisplayStatus(_status);

            ShowNotice();
        }

        // Explains what can be done with this reservation, and enables Confirm only when check-in is allowed
        private void ShowNotice()
        {
            bool canConfirm = false;
            string message;

            if (_status == "CheckedIn")
            {
                message = "This guest has already been checked in.";
            }
            else if (_status != "Confirmed")
            {
                message = "This reservation is " + _status + ". Only confirmed reservations can be checked in.";
            }
            else if (string.IsNullOrEmpty(_roomNumbers))
            {
                message = "No room is assigned. Edit the reservation and choose a room first.";
            }
            else
            {
                canConfirm = true;
                message = _checkIn.Date > DateTime.Today
                    ? "This stay starts on " + _checkIn.ToString("MMM dd, yyyy") + ". Check the guest in only if they have arrived."
                    : "Check the details, then confirm the guest has arrived.";
            }

            lblNotice.Text = message;
            lblNotice.ForeColor = canConfirm ? NormalText : WarningText;
            btnConfirm.Enabled = canConfirm;
        }

        private void ShowProblem(string message)
        {
            lblNotice.Text = message;
            lblNotice.ForeColor = WarningText;
            btnConfirm.Enabled = false;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_status != "Confirmed" || string.IsNullOrEmpty(_roomNumbers))
            {
                MessageBox.Show("This reservation cannot be checked in.", "Confirm Check-In",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string question = "Check in " + txtGuestName.Text + " (" + _bookingRef +
                              ") to room " + _roomNumbers + "?";

            if (_checkIn.Date > DateTime.Today)
                question = "This stay is booked to start on " + _checkIn.ToString("MMM dd, yyyy") +
                           ".\n\n" + question;

            if (MessageBox.Show(question, "Confirm Check-In",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var command = new MySqlCommand(
                        "UPDATE reservations SET status='CheckedIn', actual_check_in=NOW() " +
                        "WHERE reservation_id=@id AND status='Confirmed'", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", _reservationId);

                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException(
                                "The reservation is no longer confirmed. Refresh the list and try again.");
                    }

                    using (var command = new MySqlCommand(
                        "UPDATE rooms rm " +
                        "JOIN reservation_rooms rr ON rr.room_id = rm.room_id " +
                        "JOIN room_status rs ON rs.status_name = 'OCCUPIED' " +
                        "SET rm.room_status_id = rs.room_status_id " +
                        "WHERE rr.reservation_id = @id", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", _reservationId);
                        command.ExecuteNonQuery();
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-in could not be completed. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Saved. Closing with OK tells the list to reload.
            DialogResult = DialogResult.OK;
        }

        private static string DisplayStatus(string status)
        {
            if (status == "CheckedIn") return "Checked-In";
            if (status == "Confirmed") return "Pending Check-In";
            return status;
        }
    }
}
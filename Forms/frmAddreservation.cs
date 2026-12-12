using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.Forms
{
    public partial class frmAddreservation : Form
    {
        private readonly ComboBox cmbGuestName;

        public frmAddreservation()
        {
            InitializeComponent();

            Text = "Add Reservation";
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;

            cmbGuestName = ReservationData.CreateGuestPicker(txtGuestName);

            txtBookingNo.Text = "Auto-generated";
            txtBookingNo.ReadOnly = true;

            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Confirmed");
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Enabled = false;

            btnSaveReservation.Text = "Add Reservation";
            btnSaveReservation.Click += btnSaveReservation_Click;

            dtpCheckIn.ValueChanged += DatesChanged;
            dtpCheckOut.ValueChanged += DatesChanged;
            DatesChanged(this, EventArgs.Empty);
        }

        private void DatesChanged(object sender, EventArgs e)
        {
            string current = cmbRoomNo.SelectedItem as string;
            ReservationData.LoadRooms(cmbRoomNo, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date, "", current);
        }

        private void btnSaveReservation_Click(object sender, EventArgs e)
        {
            string bookingNo = "RSV-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();

            if (ReservationData.Save(true, bookingNo, cmbGuestName.Text.Trim(), cmbRoomNo.SelectedItem as string,
                dtpCheckIn.Value.Date, dtpCheckOut.Value.Date, (int)numGuests.Value, null))
            {
                DialogResult = DialogResult.OK;
            }
        }
    }

    // Shared by the add and edit forms. Keep it below the form class so the Designer still works.
    internal static class ReservationData
    {
        // Puts a typeable guest list where the guest name textbox is
        public static ComboBox CreateGuestPicker(TextBox original)
        {
            var combo = new ComboBox
            {
                Name = "cmbGuestName",
                DropDownStyle = ComboBoxStyle.DropDown,
                Font = original.Font,
                Location = original.Location,
                Size = original.Size,
                TabIndex = original.TabIndex
            };

            DataTable table = DbHelper.GetTable("SELECT DISTINCT full_name FROM guests ORDER BY full_name");

            foreach (DataRow row in table.Rows)
                combo.Items.Add(row["full_name"].ToString());

            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            original.Parent.Controls.Add(combo);
            original.Visible = false;

            return combo;
        }

        public static void LoadRooms(ComboBox combo, DateTime checkIn, DateTime checkOut,
            string bookingNo, string preferredRoom)
        {
            combo.Items.Clear();

            if (checkOut <= checkIn)
                return;

            DataTable table = DbHelper.GetTable(
                "SELECT rm.room_number FROM rooms rm JOIN room_status rs ON rs.room_status_id=rm.room_status_id " +
                "WHERE rs.status_name NOT IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS') " +
                "AND NOT EXISTS (SELECT 1 FROM reservation_rooms rr JOIN reservations r ON r.reservation_id=rr.reservation_id " +
                "WHERE rr.room_id=rm.room_id AND r.status NOT IN ('Cancelled','CheckedOut','NoShow') " +
                "AND r.check_in_date<@checkOut AND @checkIn<r.check_out_date AND (@bookingRef='' OR r.booking_ref<>@bookingRef)) " +
                "ORDER BY rm.room_number",
                new MySqlParameter("@checkIn", checkIn),
                new MySqlParameter("@checkOut", checkOut),
                new MySqlParameter("@bookingRef", bookingNo));

            foreach (DataRow row in table.Rows)
                combo.Items.Add(row["room_number"].ToString());

            if (preferredRoom != null)
                combo.SelectedItem = preferredRoom; // stays blank if that room is not available
            else if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        public static bool Save(bool isNew, string bookingNo, string guestName, string roomNo,
            DateTime checkIn, DateTime checkOut, int adults, DateTime? originalCheckIn)
        {
            if (guestName.Length == 0)
            {
                Warn("Please choose or type the guest name.");
                return false;
            }

            if (roomNo == null)
            {
                Warn("Please select an available room.");
                return false;
            }

            // An existing booking may keep its old check-in date, even if it is in the past
            bool validDates = originalCheckIn == checkIn
                ? checkOut > checkIn
                : Validator.IsValidStay(checkIn, checkOut);

            if (!validDates)
            {
                Warn("Check-in must be today or later, and check-out must be after check-in.");
                return false;
            }

            object guestId = DbHelper.Scalar("SELECT guest_id FROM guests WHERE full_name=@name ORDER BY guest_id LIMIT 1",
                new MySqlParameter("@name", guestName));

            if (guestId == null)
            {
                Warn("\"" + guestName + "\" is not on the Guests page yet. Add the guest first.");
                return false;
            }

            object roomId = DbHelper.Scalar("SELECT room_id FROM rooms WHERE room_number=@number",
                new MySqlParameter("@number", roomNo));
            object planId = DbHelper.Scalar("SELECT rate_plan_id FROM rate_plans WHERE plan_name='Standard Rate' ORDER BY rate_plan_id LIMIT 1");

            if (roomId == null || planId == null || Session.CurrentUser == null)
            {
                Warn("Create the room, rate plan, and user records before saving a reservation.");
                return false;
            }

            DataTable rateTable = DbHelper.GetTable(
                "SELECT IFNULL(rr.base_rate,0) weekday_rate, IFNULL(rr.weekend_rate,0) weekend_rate, IFNULL(rr.extra_guest_fee,0) extra_guest_fee " +
                "FROM rooms rm JOIN room_types rt ON rt.room_type_id=rm.room_type_id " +
                "LEFT JOIN room_rates rr ON rr.room_type_id=rt.room_type_id AND rr.rate_plan_id=@plan AND rr.effective_from<=@checkIn " +
                "WHERE rm.room_id=@room ORDER BY rr.effective_from DESC LIMIT 1",
                new MySqlParameter("@plan", planId),
                new MySqlParameter("@checkIn", checkIn),
                new MySqlParameter("@room", roomId));

            decimal weekdayRate = 0m;
            decimal weekendRate = 0m;
            decimal extraGuestFee = 0m;

            if (rateTable.Rows.Count > 0)
            {
                weekdayRate = Convert.ToDecimal(rateTable.Rows[0]["weekday_rate"]);
                weekendRate = Convert.ToDecimal(rateTable.Rows[0]["weekend_rate"]);
                extraGuestFee = Convert.ToDecimal(rateTable.Rows[0]["extra_guest_fee"]);
            }

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var availability = new MySqlCommand("SELECT rm.room_id FROM rooms rm JOIN room_status rs ON rs.room_status_id=rm.room_status_id WHERE rm.room_id=@room AND rs.status_name NOT IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS') AND NOT EXISTS (SELECT 1 FROM reservations r JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id WHERE rr.room_id=rm.room_id AND r.status NOT IN ('Cancelled','CheckedOut','NoShow') AND r.check_in_date<@out AND @in<r.check_out_date AND r.booking_ref<>@ref) FOR UPDATE", connection, transaction))
                    {
                        availability.Parameters.AddWithValue("@room", roomId);
                        availability.Parameters.AddWithValue("@out", checkOut);
                        availability.Parameters.AddWithValue("@in", checkIn);
                        availability.Parameters.AddWithValue("@ref", bookingNo);

                        if (availability.ExecuteScalar() == null)
                            throw new InvalidOperationException("The selected room is unavailable for those dates.");
                    }

                    if (isNew)
                    {
                        long reservationId;

                        using (var command = new MySqlCommand("INSERT INTO reservations (booking_ref,guest_id,rate_plan_id,check_in_date,check_out_date,adults,status,created_by) VALUES (@ref,@guest,@plan,@in,@out,@adults,'Confirmed',@user)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ref", bookingNo);
                            command.Parameters.AddWithValue("@guest", guestId);
                            command.Parameters.AddWithValue("@plan", planId);
                            command.Parameters.AddWithValue("@in", checkIn);
                            command.Parameters.AddWithValue("@out", checkOut);
                            command.Parameters.AddWithValue("@adults", adults);
                            command.Parameters.AddWithValue("@user", Session.CurrentUser.UserId);
                            command.ExecuteNonQuery();
                            reservationId = command.LastInsertedId;
                        }

                        using (var command = new MySqlCommand("INSERT INTO reservation_rooms (reservation_id,room_id,weekday_rate,weekend_rate,extra_guest_fee) VALUES (@reservation,@room,@weekday,@weekend,@extra)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@reservation", reservationId);
                            command.Parameters.AddWithValue("@room", roomId);
                            command.Parameters.AddWithValue("@weekday", weekdayRate);
                            command.Parameters.AddWithValue("@weekend", weekendRate);
                            command.Parameters.AddWithValue("@extra", extraGuestFee);
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var command = new MySqlCommand("UPDATE reservations SET guest_id=@guest,check_in_date=@in,check_out_date=@out,adults=@adults WHERE booking_ref=@ref", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@guest", guestId);
                            command.Parameters.AddWithValue("@in", checkIn);
                            command.Parameters.AddWithValue("@out", checkOut);
                            command.Parameters.AddWithValue("@adults", adults);
                            command.Parameters.AddWithValue("@ref", bookingNo);

                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The selected reservation no longer exists.");
                        }

                        using (var command = new MySqlCommand("UPDATE reservation_rooms rr JOIN reservations r ON r.reservation_id=rr.reservation_id SET rr.room_id=@room,rr.weekday_rate=@weekday,rr.weekend_rate=@weekend,rr.extra_guest_fee=@extra WHERE r.booking_ref=@ref", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@room", roomId);
                            command.Parameters.AddWithValue("@weekday", weekdayRate);
                            command.Parameters.AddWithValue("@weekend", weekendRate);
                            command.Parameters.AddWithValue("@extra", extraGuestFee);
                            command.Parameters.AddWithValue("@ref", bookingNo);

                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The reservation room no longer exists.");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reservation could not be saved. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Reservation " + bookingNo + " saved.", "Reservation Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Check Reservation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
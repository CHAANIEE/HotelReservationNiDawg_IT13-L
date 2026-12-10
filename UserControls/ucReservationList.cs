using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.UserControls
{
    public partial class ucReservationList : UserControl
    {
        private class ReservationRecord
        {
            public string BookingNo { get; set; }
            public string GuestName { get; set; }
            public string RoomNo { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public int Guests { get; set; }
            public string Status { get; set; }
        }

        private readonly List<ReservationRecord> _reservations = new List<ReservationRecord>();
        private ReservationRecord _editing; // null while creating a new reservation
        private int _nextBookingNumber = 1006;

        public ucReservationList()
        {
            InitializeComponent();

            dtpCheckIn.ValueChanged += ReservationDatesChanged;
            dtpCheckOut.ValueChanged += ReservationDatesChanged;
            LoadReservations();
            LoadAvailableRooms();
            RefreshGrid();
            ClearDetails();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearDetails();
            txtGuestName.Focus();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ReservationRecord reservation = GetSelectedReservation();

            if (reservation == null)
            {
                MessageBox.Show(
                    "Please select a reservation to view.",
                    "No Reservation Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowDetails(reservation, true);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ReservationRecord reservation = GetSelectedReservation();

            if (reservation == null)
            {
                MessageBox.Show(
                    "Please select a reservation to edit.",
                    "No Reservation Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (reservation.Status == "Checked-Out" || reservation.Status == "Cancelled")
            {
                MessageBox.Show(
                    "Only confirmed or checked-in reservations can be edited.",
                    "Cannot Edit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowDetails(reservation, false);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ReservationRecord reservation = GetSelectedReservation();

            if (reservation == null)
            {
                MessageBox.Show(
                    "Please select a reservation to cancel.",
                    "No Reservation Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (reservation.Status == "Checked-In")
            {
                MessageBox.Show(
                    "This guest is already checked in. Use Check Out instead.",
                    "Cannot Cancel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (reservation.Status == "Checked-Out" || reservation.Status == "Cancelled")
            {
                MessageBox.Show(
                    "This reservation is already " + reservation.Status.ToLower() + ".",
                    "Cannot Cancel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Cancel reservation " + reservation.BookingNo + " for " + reservation.GuestName + "?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            DbHelper.Execute("UPDATE reservations SET status='Cancelled', cancelled_at=NOW() WHERE booking_ref=@ref", new MySqlParameter("@ref", reservation.BookingNo));

            reservation.Status = "Cancelled";

            if (_editing == reservation)
                ClearDetails();

            RefreshGrid();
        }

        private void btnSaveReservation_Click(object sender, EventArgs e)
        {
            string guestName = txtGuestName.Text.Trim();

            if (guestName.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the guest name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtGuestName.Focus();
                return;
            }

            if (cmbRoomNo.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a room.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string roomNo = cmbRoomNo.SelectedItem.ToString();
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            if (!Validator.IsValidStay(checkIn, checkOut))
            {
                MessageBox.Show(
                    "Check-in must be today or later, and check-out must be after check-in.",
                    "Invalid Dates",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                dtpCheckOut.Focus();
                return;
            }

            bool isNew = _editing == null;
            ReservationRecord reservation = isNew
                ? new ReservationRecord { BookingNo = NextBookingNo(), Status = "Confirmed" }
                : _editing;
            object guestId = DbHelper.Scalar("SELECT guest_id FROM guests WHERE full_name=@name ORDER BY guest_id LIMIT 1", new MySqlParameter("@name", guestName));
            object roomId = DbHelper.Scalar("SELECT room_id FROM rooms WHERE room_number=@number", new MySqlParameter("@number", roomNo));
            object planId = DbHelper.Scalar("SELECT rate_plan_id FROM rate_plans WHERE plan_name='Standard Rate' ORDER BY rate_plan_id LIMIT 1");
            if (guestId == null || roomId == null || planId == null || Session.CurrentUser == null)
            {
                MessageBox.Show("Create the guest, room, rate plan, and user records before saving a reservation.", "Missing Database Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable rateTable = DbHelper.GetTable(
                "SELECT IFNULL(rr.base_rate,0) weekday_rate, IFNULL(rr.weekend_rate,0) weekend_rate, IFNULL(rr.extra_guest_fee,0) extra_guest_fee " +
                "FROM rooms rm JOIN room_types rt ON rt.room_type_id=rm.room_type_id " +
                "LEFT JOIN room_rates rr ON rr.room_type_id=rt.room_type_id AND rr.rate_plan_id=@plan AND rr.effective_from<=@checkIn " +
                "WHERE rm.room_id=@room ORDER BY rr.effective_from DESC LIMIT 1",
                new MySqlParameter("@plan", planId), new MySqlParameter("@checkIn", checkIn), new MySqlParameter("@room", roomId));
            decimal weekdayRate = 0m;
            decimal weekendRate = 0m;
            decimal extraGuestFee = 0m;
            if (rateTable.Rows.Count > 0)
            {
                weekdayRate = Convert.ToDecimal(rateTable.Rows[0]["weekday_rate"]);
                weekendRate = Convert.ToDecimal(rateTable.Rows[0]["weekend_rate"]);
                extraGuestFee = Convert.ToDecimal(rateTable.Rows[0]["extra_guest_fee"]);
            }

            long reservationId = 0;
            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var availability = new MySqlCommand("SELECT rm.room_id FROM rooms rm JOIN room_status rs ON rs.room_status_id=rm.room_status_id WHERE rm.room_id=@room AND rs.status_name NOT IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS') AND NOT EXISTS (SELECT 1 FROM reservations r JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id WHERE rr.room_id=rm.room_id AND r.status NOT IN ('Cancelled','CheckedOut','NoShow') AND r.check_in_date<@out AND @in<r.check_out_date AND r.booking_ref<>@ref) FOR UPDATE", connection, transaction))
                    {
                        availability.Parameters.AddWithValue("@room", roomId);
                        availability.Parameters.AddWithValue("@out", checkOut);
                        availability.Parameters.AddWithValue("@in", checkIn);
                        availability.Parameters.AddWithValue("@ref", reservation.BookingNo);
                        if (availability.ExecuteScalar() == null)
                            throw new InvalidOperationException("The selected room is unavailable for those dates or is not in a bookable status.");
                    }

                    if (isNew)
                    {
                        using (var command = new MySqlCommand("INSERT INTO reservations (booking_ref,guest_id,rate_plan_id,check_in_date,check_out_date,adults,status,created_by) VALUES (@ref,@guest,@plan,@in,@out,@adults,'Confirmed',@user)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ref", reservation.BookingNo);
                            command.Parameters.AddWithValue("@guest", guestId);
                            command.Parameters.AddWithValue("@plan", planId);
                            command.Parameters.AddWithValue("@in", checkIn);
                            command.Parameters.AddWithValue("@out", checkOut);
                            command.Parameters.AddWithValue("@adults", (int)numGuests.Value);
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
                            command.Parameters.AddWithValue("@adults", (int)numGuests.Value);
                            command.Parameters.AddWithValue("@ref", reservation.BookingNo);
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The selected reservation no longer exists.");
                        }
                        using (var command = new MySqlCommand("UPDATE reservation_rooms rr JOIN reservations r ON r.reservation_id=rr.reservation_id SET rr.room_id=@room,rr.weekday_rate=@weekday,rr.weekend_rate=@weekend,rr.extra_guest_fee=@extra WHERE r.booking_ref=@ref", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@room", roomId);
                            command.Parameters.AddWithValue("@weekday", weekdayRate);
                            command.Parameters.AddWithValue("@weekend", weekendRate);
                            command.Parameters.AddWithValue("@extra", extraGuestFee);
                            command.Parameters.AddWithValue("@ref", reservation.BookingNo);
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The reservation room no longer exists.");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reservation could not be saved. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            reservation.GuestName = guestName;
            reservation.RoomNo = roomNo;
            reservation.CheckIn = checkIn;
            reservation.CheckOut = checkOut;
            reservation.Guests = (int)numGuests.Value;

            if (isNew)
                _reservations.Add(reservation);

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Reservation " + reservation.BookingNo + " saved.",
                "Reservation Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ReservationDatesChanged(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        private void LoadReservations()
        {
            _reservations.Clear();
            DataTable table = DbHelper.GetTable("SELECT r.reservation_id,r.booking_ref,g.full_name,rm.room_number,r.check_in_date,r.check_out_date,r.adults,r.status FROM reservations r JOIN guests g ON g.guest_id=r.guest_id JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id JOIN rooms rm ON rm.room_id=rr.room_id ORDER BY r.check_in_date");
            foreach (DataRow row in table.Rows)
                _reservations.Add(new ReservationRecord { BookingNo=row["booking_ref"].ToString(), GuestName=row["full_name"].ToString(), RoomNo=row["room_number"].ToString(), CheckIn=Convert.ToDateTime(row["check_in_date"]), CheckOut=Convert.ToDateTime(row["check_out_date"]), Guests=Convert.ToInt32(row["adults"]), Status=row["status"].ToString().Replace("CheckedIn", "Checked-In").Replace("CheckedOut", "Checked-Out") });
        }

        private void LoadAvailableRooms()
        {
            string selectedRoom = cmbRoomNo.SelectedItem == null ? null : cmbRoomNo.SelectedItem.ToString();
            cmbRoomNo.Items.Clear();
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
                return;

            DataTable table = DbHelper.GetTable(
                "SELECT rm.room_number FROM rooms rm JOIN room_status rs ON rs.room_status_id=rm.room_status_id " +
                "WHERE rs.status_name NOT IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS') " +
                "AND NOT EXISTS (SELECT 1 FROM reservation_rooms rr JOIN reservations r ON r.reservation_id=rr.reservation_id " +
                "WHERE rr.room_id=rm.room_id AND r.status NOT IN ('Cancelled','CheckedOut','NoShow') " +
                "AND r.check_in_date<@checkOut AND @checkIn<r.check_out_date AND (@bookingRef='' OR r.booking_ref<>@bookingRef)) " +
                "ORDER BY rm.room_number",
                new MySqlParameter("@checkIn", dtpCheckIn.Value.Date),
                new MySqlParameter("@checkOut", dtpCheckOut.Value.Date),
                new MySqlParameter("@bookingRef", _editing == null ? string.Empty : _editing.BookingNo));
            foreach (DataRow row in table.Rows)
                cmbRoomNo.Items.Add(row["room_number"].ToString());

            if (selectedRoom != null && cmbRoomNo.Items.Contains(selectedRoom))
                cmbRoomNo.SelectedItem = selectedRoom;
            else if (cmbRoomNo.Items.Count > 0)
                cmbRoomNo.SelectedIndex = 0;
        }

        private string NextBookingNo()
        {
            return "RSV-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
        }

        private void RefreshGrid()
        {
            string field = cmbSearchBy.SelectedItem != null
                ? cmbSearchBy.SelectedItem.ToString()
                : "All";
            string keyword = txtSearch.Text.Trim();

            dgvReservations.Rows.Clear();

            foreach (ReservationRecord reservation in _reservations
                .Where(r => MatchesSearch(r, field, keyword))
                .OrderBy(r => r.CheckIn)
                .ThenBy(r => r.BookingNo))
            {
                int row = dgvReservations.Rows.Add(
                    reservation.BookingNo,
                    reservation.GuestName,
                    reservation.RoomNo,
                    reservation.CheckIn.ToString("MMM dd, yyyy"),
                    reservation.CheckOut.ToString("MMM dd, yyyy"),
                    reservation.Status
                );

                dgvReservations.Rows[row].Tag = reservation;
            }
        }

        private bool MatchesSearch(ReservationRecord reservation, string field, string keyword)
        {
            if (keyword.Length == 0) return true;

            switch (field)
            {
                case "Booking No":
                    return ContainsText(reservation.BookingNo, keyword);
                case "Guest Name":
                    return ContainsText(reservation.GuestName, keyword);
                case "Room No":
                    return ContainsText(reservation.RoomNo, keyword);
                case "Status":
                    return ContainsText(reservation.Status, keyword);
                default:
                    return ContainsText(reservation.BookingNo, keyword)
                        || ContainsText(reservation.GuestName, keyword)
                        || ContainsText(reservation.RoomNo, keyword)
                        || ContainsText(reservation.Status, keyword);
            }
        }

        private static bool ContainsText(string text, string keyword)
        {
            return text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private ReservationRecord GetSelectedReservation()
        {
            if (dgvReservations.SelectedRows.Count == 0)
                return null;

            return dgvReservations.SelectedRows[0].Tag as ReservationRecord;
        }

        private void ShowDetails(ReservationRecord reservation, bool readOnly)
        {
            _editing = reservation;

            txtBookingNo.Text = reservation.BookingNo;
            txtGuestName.Text = reservation.GuestName;
            cmbRoomNo.SelectedItem = reservation.RoomNo;
            dtpCheckIn.Value = reservation.CheckIn;
            dtpCheckOut.Value = reservation.CheckOut;
            numGuests.Value = reservation.Guests;
            cmbStatus.SelectedItem = reservation.Status;

            SetDetailsReadOnly(readOnly);
        }

        private void ClearDetails()
        {
            _editing = null;

            txtBookingNo.Text = "Auto-generated";
            txtGuestName.Clear();
            cmbRoomNo.SelectedIndex = cmbRoomNo.Items.Count > 0 ? 0 : -1;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            numGuests.Value = 1;
            cmbStatus.SelectedIndex = 0; // Confirmed

            SetDetailsReadOnly(false);
        }

        private void SetDetailsReadOnly(bool readOnly)
        {
            bool hasRooms = cmbRoomNo.Items.Count > 0;

            txtGuestName.ReadOnly = readOnly;
            cmbRoomNo.Enabled = !readOnly && hasRooms;
            dtpCheckIn.Enabled = !readOnly;
            dtpCheckOut.Enabled = !readOnly;
            numGuests.Enabled = !readOnly;
            btnSaveReservation.Enabled = !readOnly && hasRooms;
        }
    }
}
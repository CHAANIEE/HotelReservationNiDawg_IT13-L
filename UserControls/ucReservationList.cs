using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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

            LoadSampleReservations(); // TODO: remove when the database is connected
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

            // TODO: Update the reservation status in your database here.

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

            if (checkOut <= checkIn)
            {
                MessageBox.Show(
                    "The check-out date must be after the check-in date.",
                    "Invalid Dates",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                dtpCheckOut.Focus();
                return;
            }

            bool roomBooked = _reservations.Any(r =>
                r != _editing &&
                r.RoomNo == roomNo &&
                r.Status != "Cancelled" &&
                r.Status != "Checked-Out" &&
                r.CheckIn < checkOut &&
                checkIn < r.CheckOut);

            if (roomBooked)
            {
                MessageBox.Show(
                    "Room " + roomNo + " is already booked for those dates.",
                    "Room Not Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool isNew = _editing == null;
            ReservationRecord reservation = isNew
                ? new ReservationRecord { BookingNo = NextBookingNo(), Status = "Confirmed" }
                : _editing;

            reservation.GuestName = guestName;
            reservation.RoomNo = roomNo;
            reservation.CheckIn = checkIn;
            reservation.CheckOut = checkOut;
            reservation.Guests = (int)numGuests.Value;

            if (isNew)
                _reservations.Add(reservation);

            // TODO: Save the reservation to your database here.

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Reservation " + reservation.BookingNo + " saved for this session. Connect your database to save it permanently.",
                "Reservation Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample reservations with a query to your database.
        private void LoadSampleReservations()
        {
            _reservations.Add(new ReservationRecord { BookingNo = "RSV-1001", GuestName = "Maria Santos", RoomNo = "205", CheckIn = DateTime.Today.AddDays(-3), CheckOut = DateTime.Today, Guests = 2, Status = "Checked-In" });
            _reservations.Add(new ReservationRecord { BookingNo = "RSV-1002", GuestName = "Juan dela Cruz", RoomNo = "101", CheckIn = DateTime.Today.AddDays(-2), CheckOut = DateTime.Today, Guests = 2, Status = "Checked-In" });
            _reservations.Add(new ReservationRecord { BookingNo = "RSV-1003", GuestName = "Liza Mendoza", RoomNo = "206", CheckIn = DateTime.Today.AddDays(2), CheckOut = DateTime.Today.AddDays(4), Guests = 2, Status = "Confirmed" });
            _reservations.Add(new ReservationRecord { BookingNo = "RSV-1004", GuestName = "Carlo Ramos", RoomNo = "301", CheckIn = DateTime.Today.AddDays(5), CheckOut = DateTime.Today.AddDays(7), Guests = 4, Status = "Confirmed" });
            _reservations.Add(new ReservationRecord { BookingNo = "RSV-1005", GuestName = "Rosa Lim", RoomNo = "102", CheckIn = DateTime.Today.AddDays(1), CheckOut = DateTime.Today.AddDays(2), Guests = 1, Status = "Cancelled" });
        }

        private string NextBookingNo()
        {
            return "RSV-" + (_nextBookingNumber++);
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
            cmbRoomNo.SelectedIndex = 0;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            numGuests.Value = 1;
            cmbStatus.SelectedIndex = 0; // Confirmed

            SetDetailsReadOnly(false);
        }

        private void SetDetailsReadOnly(bool readOnly)
        {
            txtGuestName.ReadOnly = readOnly;
            cmbRoomNo.Enabled = !readOnly;
            dtpCheckIn.Enabled = !readOnly;
            dtpCheckOut.Enabled = !readOnly;
            numGuests.Enabled = !readOnly;
            btnSaveReservation.Enabled = !readOnly;
        }
    }
}
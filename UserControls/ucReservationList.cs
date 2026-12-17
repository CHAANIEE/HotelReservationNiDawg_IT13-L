using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Forms;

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

        public ucReservationList()
        {
            InitializeComponent();

            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.MultiSelect = false;

            // Double-clicking a row opens it for editing (-= first, so a double-click never runs twice)
            dgvReservations.CellDoubleClick -= dgvReservations_CellDoubleClick;
            dgvReservations.CellDoubleClick += dgvReservations_CellDoubleClick;

            LoadReservations();
            RefreshGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var form = new frmAddreservation())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReservations();
                    RefreshGrid();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            OpenEditForm(GetSelectedReservation());
        }

        private void dgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore double-clicks on the column headers
            if (e.RowIndex < 0)
                return;

            OpenEditForm(dgvReservations.Rows[e.RowIndex].Tag as ReservationRecord);
        }

        // Opens frmEditreservation for one reservation. Used by the Edit button and by double-clicking a row.
        private void OpenEditForm(ReservationRecord reservation)
        {
            if (reservation == null)
            {
                MessageBox.Show("Please select a reservation to edit.", "No Reservation Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (reservation.Status == "Checked-Out" || reservation.Status == "Cancelled")
            {
                MessageBox.Show("Only confirmed or checked-in reservations can be edited.", "Cannot Edit",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new frmEditreservation(reservation.BookingNo, reservation.GuestName,
                reservation.RoomNo, reservation.CheckIn, reservation.CheckOut,
                reservation.Guests, reservation.Status))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReservations();
                    RefreshGrid();
                }
            }
        }

        private void btnCancelreservaton_Click(object sender, EventArgs e)
        {
            ReservationRecord reservation = GetSelectedReservation();

            if (reservation == null)
            {
                MessageBox.Show("Please select a reservation to cancel.", "No Reservation Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (reservation.Status == "Checked-In")
            {
                MessageBox.Show("This guest is already checked in. Use Check Out instead.", "Cannot Cancel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (reservation.Status == "Checked-Out" || reservation.Status == "Cancelled")
            {
                MessageBox.Show("This reservation is already " + reservation.Status.ToLower() + ".",
                    "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Cancel reservation " + reservation.BookingNo + " for " + reservation.GuestName + "?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            DbHelper.Execute("UPDATE reservations SET status='Cancelled', cancelled_at=NOW() WHERE booking_ref=@ref",
                new MySqlParameter("@ref", reservation.BookingNo));

            LoadReservations();
            RefreshGrid();
        }

        private void LoadReservations()
        {
            _reservations.Clear();

            DataTable table = DbHelper.GetTable("SELECT r.reservation_id,r.booking_ref,g.full_name,rm.room_number,r.check_in_date,r.check_out_date,r.adults,r.status FROM reservations r JOIN guests g ON g.guest_id=r.guest_id JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id JOIN rooms rm ON rm.room_id=rr.room_id ORDER BY r.check_in_date");

            foreach (DataRow row in table.Rows)
            {
                _reservations.Add(new ReservationRecord
                {
                    BookingNo = row["booking_ref"].ToString(),
                    GuestName = row["full_name"].ToString(),
                    RoomNo = row["room_number"].ToString(),
                    CheckIn = Convert.ToDateTime(row["check_in_date"]),
                    CheckOut = Convert.ToDateTime(row["check_out_date"]),
                    Guests = Convert.ToInt32(row["adults"]),
                    Status = row["status"].ToString().Replace("PendingPayment", "Pending").Replace("CheckedIn", "Checked-In").Replace("CheckedOut", "Checked-Out")
                });
            }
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
                    reservation.Status);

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
    }
}
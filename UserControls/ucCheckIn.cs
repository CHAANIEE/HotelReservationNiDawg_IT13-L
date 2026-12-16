using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Forms;

namespace hotelReservation.UserControls
{
    public partial class ucCheckIn : UserControl
    {
        // Choices in the Show dropdown. The designer uses the same text.
        private const string FilterAll = "All";
        private const string FilterPending = "Pending Check-In";
        private const string FilterCheckedIn = "Checked-In";

        // One reservation as shown in the arrivals list
        private class Arrival
        {
            public int ReservationId { get; set; }
            public string BookingRef { get; set; }
            public string GuestName { get; set; }
            public string RoomNumbers { get; set; }   // Null when no room is assigned
            public string RoomTypes { get; set; }
            public int Guests { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public string Status { get; set; }         // Database value: Confirmed or CheckedIn
            public DateTime? CheckedInAt { get; set; }

            public bool IsPending { get { return Status == "Confirmed"; } }
            public bool HasRoom { get { return !string.IsNullOrEmpty(RoomNumbers); } }
        }

        // Every reservation loaded from the database. The list shows the part that matches the filters.
        private readonly List<Arrival> _arrivals = new List<Arrival>();

        public ucCheckIn()
        {
            InitializeComponent();
            SetupGrid();

            // The list refreshes itself, so the manual button is not needed
            btnRefresh.Visible = false;

            // Double-clicking a row opens its details
            dgvArrivals.CellDoubleClick += dgvArrivals_CellDoubleClick;

            // Shows all arrivals. Changing the dropdown fills the list through its event handler.
            cmbFilter.SelectedIndex = 0;
        }

        // Reloads the list. The main form can call this when it switches to this page.
        public void RefreshData()
        {
            LoadArrivals();
        }

        // Loads the list the first time the page appears
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
                RefreshData();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (Parent != null)
            {
                Parent.Layout -= Parent_Layout;
                Parent.Layout += Parent_Layout;
            }
        }

        // Reloads when the main form calls BringToFront on this page
        private void Parent_Layout(object sender, LayoutEventArgs e)
        {
            if (e.AffectedControl == this && e.AffectedProperty == "ChildIndex"
                && Parent.Controls.GetChildIndex(this) == 0 && Visible && !DesignMode)
                RefreshData();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            // Reload each time the page is opened, so new bookings and check-ins appear
            if (Visible && !DesignMode)
                RefreshData();
        }

        // Kept because the designer file still refers to it
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowArrivals();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowArrivals();
        }

        private void dgvArrivals_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons(SelectedArrival);
        }

        private void dgvArrivals_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenDetails();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            OpenDetails();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            OpenDetails();
        }

        // Opens the details form for the selected reservation. The form does the check-in,
        // and the list refreshes whenever the form closes.
        private void OpenDetails()
        {
            Arrival arrival = SelectedArrival;

            if (arrival == null)
            {
                Warn("Select a reservation first.");
                return;
            }

            bool checkedIn;

            using (var form = new frmConfirmcheckin(arrival.ReservationId))
            {
                checkedIn = form.ShowDialog(this) == DialogResult.OK;
            }

            RefreshData();

            if (checkedIn)
            {
                MessageBox.Show(arrival.GuestName + " has been checked in.", "Check-In",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Reads all arrivals and checked-in guests from the database, then rebuilds the list
        private void LoadArrivals()
        {
            _arrivals.Clear();

            try
            {
                // Confirmed bookings waiting for arrival, and guests already checked in.
                // Confirmed bookings whose check-out date has passed are left out (no-shows).
                DataTable table = DbHelper.GetTable(
                    "SELECT r.reservation_id, r.booking_ref, g.full_name, r.adults, " +
                    "r.status, r.check_in_date, r.check_out_date, r.actual_check_in, " +
                    "GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') AS room_numbers, " +
                    "GROUP_CONCAT(DISTINCT rt.type_name ORDER BY rt.type_name SEPARATOR ', ') AS room_types " +
                    "FROM reservations r " +
                    "JOIN guests g ON g.guest_id = r.guest_id " +
                    "LEFT JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                    "LEFT JOIN rooms rm ON rm.room_id = rr.room_id " +
                    "LEFT JOIN room_types rt ON rt.room_type_id = rm.room_type_id " +
                    "WHERE r.status IN ('Confirmed', 'CheckedIn') " +
                    "AND (r.status = 'CheckedIn' OR r.check_out_date >= CURDATE()) " +
                    "GROUP BY r.reservation_id, r.booking_ref, g.full_name, r.adults, " +
                    "r.status, r.check_in_date, r.check_out_date, r.actual_check_in " +
                    "ORDER BY r.check_in_date, g.full_name");

                foreach (DataRow row in table.Rows)
                {
                    _arrivals.Add(new Arrival
                    {
                        ReservationId = Convert.ToInt32(row["reservation_id"]),
                        BookingRef = row["booking_ref"].ToString(),
                        GuestName = row["full_name"].ToString(),
                        RoomNumbers = row["room_numbers"] == DBNull.Value ? null : row["room_numbers"].ToString(),
                        RoomTypes = row["room_types"] == DBNull.Value ? null : row["room_types"].ToString(),
                        Guests = Convert.ToInt32(row["adults"]),
                        CheckIn = Convert.ToDateTime(row["check_in_date"]),
                        CheckOut = Convert.ToDateTime(row["check_out_date"]),
                        Status = row["status"].ToString(),
                        CheckedInAt = row["actual_check_in"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(row["actual_check_in"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load arrivals. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ShowArrivals();
        }

        // Rebuilds the list using the Show filter and the search text
        private void ShowArrivals()
        {
            // Keep the same reservation selected if it is still in the list
            int? selectedId = SelectedReservationId;

            string filter = cmbFilter.SelectedItem as string ?? FilterAll;
            string search = txtSearch.Text.Trim();

            dgvArrivals.Rows.Clear();

            int shown = 0;
            foreach (Arrival arrival in _arrivals)
            {
                if (!MatchesFilter(arrival, filter, search))
                    continue;

                int index = dgvArrivals.Rows.Add(
                    arrival.BookingRef,
                    arrival.GuestName,
                    arrival.RoomNumbers ?? "None",
                    arrival.RoomTypes ?? "",
                    arrival.Guests,
                    arrival.CheckIn.ToString("MMM dd, yyyy"),
                    arrival.CheckOut.ToString("MMM dd, yyyy"),
                    DisplayStatus(arrival.Status),
                    FormatTime(arrival.CheckedInAt));

                dgvArrivals.Rows[index].Tag = arrival;
                shown++;
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvArrivals.Rows)
                {
                    Arrival arrival = row.Tag as Arrival;

                    if (arrival != null && arrival.ReservationId == selectedId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            lblCount.Text = "Showing " + shown + " of " + _arrivals.Count + " reservation(s)";
            UpdateButtons(SelectedArrival);
        }

        // View Details works for any selected row. Confirm only works for pending reservations with a room.
        private void UpdateButtons(Arrival arrival)
        {
            btnDetails.Enabled = arrival != null;
            btnConfirm.Enabled = arrival != null && arrival.IsPending && arrival.HasRoom;
        }

        private Arrival SelectedArrival
        {
            get
            {
                if (dgvArrivals.SelectedRows.Count == 0)
                    return null;

                return dgvArrivals.SelectedRows[0].Tag as Arrival;
            }
        }

        private int? SelectedReservationId
        {
            get
            {
                Arrival arrival = SelectedArrival;
                return arrival == null ? (int?)null : arrival.ReservationId;
            }
        }

        private void SetupGrid()
        {
            AddColumn("Booking Ref", 100);
            AddColumn("Guest", 160);
            AddColumn("Room", 70);
            AddColumn("Room Type", 110);
            AddColumn("Guests", 60);
            AddColumn("Check-In", 100);
            AddColumn("Check-Out", 100);
            AddColumn("Status", 120);
            AddColumn("Checked-In At", 150);
        }

        private void AddColumn(string header, int fillWeight)
        {
            int index = dgvArrivals.Columns.Add("col" + dgvArrivals.Columns.Count, header);
            dgvArrivals.Columns[index].FillWeight = fillWeight;
            dgvArrivals.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private static bool MatchesFilter(Arrival arrival, string filter, string search)
        {
            if (filter == FilterPending && !arrival.IsPending)
                return false;

            if (filter == FilterCheckedIn && arrival.IsPending)
                return false;

            if (search.Length == 0)
                return true;

            return Contains(arrival.BookingRef, search)
                || Contains(arrival.GuestName, search)
                || Contains(arrival.RoomNumbers, search);
        }

        private static bool Contains(string text, string search)
        {
            return text != null && text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string DisplayStatus(string status)
        {
            if (status == "CheckedIn") return "Checked-In";
            if (status == "Confirmed") return "Pending Check-In";
            return status;
        }

        private static string FormatTime(DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("MMM dd, yyyy hh:mm tt") : "";
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
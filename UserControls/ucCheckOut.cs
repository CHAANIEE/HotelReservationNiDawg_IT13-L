using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Forms;

namespace hotelReservation.UserControls
{
    public partial class ucCheckOut : UserControl
    {
        // Choices in the Show dropdown. The designer uses the same text.
        private const string FilterAll = "All";
        private const string FilterBalanceDue = "Balance Due";
        private const string FilterPaidInFull = "Paid in Full";

        // One checked-in guest as shown in the list
        private class CheckedInGuest
        {
            public int ReservationId { get; set; }
            public string BookingRef { get; set; }
            public string GuestName { get; set; }
            public string RoomNumbers { get; set; }   // Null when no room is assigned
            public string RoomTypes { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public DateTime? CheckedInAt { get; set; }
            public decimal Balance { get; set; }      // Still owed. Zero when paid in full.

            public bool HasBalance { get { return Balance > 0m; } }
        }

        // Every checked-in guest loaded from the database. The list shows the part that matches the filters.
        private readonly List<CheckedInGuest> _guests = new List<CheckedInGuest>();

        public ucCheckOut()
        {
            InitializeComponent();
            SetupGrid();

            // The list refreshes itself, so the manual button is not needed
            btnRefresh.Visible = false;

            // Shows all guests. Changing the dropdown fills the list through its event handler.
            cmbFilter.SelectedIndex = 0;
        }

        // Reloads the list. The main form can call this when it switches to this page.
        public void RefreshData()
        {
            LoadGuests();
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

            // Reload each time the page is opened, so new check-ins and payments appear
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
            ShowGuests();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowGuests();
        }

        private void dgvGuests_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons(SelectedGuest);
        }

        private void dgvGuests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenBill();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            OpenBill();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            OpenBill();
        }

        // Opens the bill for the selected guest. The list refreshes whenever the bill closes,
        // so payments made without checking out also show.
        private void OpenBill()
        {
            CheckedInGuest guest = SelectedGuest;

            if (guest == null)
            {
                Warn("Select a guest first.");
                return;
            }

            using (var form = new frmConfirmcheckout(guest.ReservationId))
            {
                form.ShowDialog(this);
            }

            RefreshData();
        }

        // Reads every checked-in guest and works out what each one owes, then rebuilds the list
        private void LoadGuests()
        {
            _guests.Clear();

            try
            {
                DataTable table = DbHelper.GetTable(
                    "SELECT r.reservation_id, r.booking_ref, g.full_name, r.check_in_date, r.check_out_date, r.actual_check_in, " +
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
                    "WHERE r.status = 'CheckedIn' " +
                    "GROUP BY r.reservation_id, r.booking_ref, g.full_name, r.check_in_date, r.check_out_date, r.actual_check_in " +
                    "ORDER BY r.check_out_date, g.full_name");

                foreach (DataRow row in table.Rows)
                {
                    DateTime checkIn = Convert.ToDateTime(row["check_in_date"]);
                    DateTime checkOut = Convert.ToDateTime(row["check_out_date"]);

                    StayBill bill = StayBill.Calculate(checkIn, checkOut,
                        Convert.ToDecimal(row["weekday_rate"]),
                        Convert.ToDecimal(row["weekend_rate"]),
                        Convert.ToDecimal(row["extra_charges"]),
                        Convert.ToDecimal(row["paid"]));

                    _guests.Add(new CheckedInGuest
                    {
                        ReservationId = Convert.ToInt32(row["reservation_id"]),
                        BookingRef = row["booking_ref"].ToString(),
                        GuestName = row["full_name"].ToString(),
                        RoomNumbers = row["room_numbers"] == DBNull.Value ? null : row["room_numbers"].ToString(),
                        RoomTypes = row["room_types"] == DBNull.Value ? null : row["room_types"].ToString(),
                        CheckIn = checkIn,
                        CheckOut = checkOut,
                        CheckedInAt = row["actual_check_in"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(row["actual_check_in"]),
                        Balance = bill.Balance
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load checked-in guests. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ShowGuests();
        }

        // Rebuilds the list using the Show filter and the search text
        private void ShowGuests()
        {
            // Keep the same guest selected if still listed
            int? selectedId = SelectedReservationId;

            string filter = cmbFilter.SelectedItem as string ?? FilterAll;
            string search = txtSearch.Text.Trim();

            dgvGuests.Rows.Clear();

            int shown = 0;
            foreach (CheckedInGuest guest in _guests)
            {
                if (!MatchesFilter(guest, filter, search))
                    continue;

                int index = dgvGuests.Rows.Add(
                    guest.BookingRef,
                    guest.GuestName,
                    guest.RoomNumbers ?? "None",
                    guest.RoomTypes ?? "",
                    guest.CheckIn.ToString("MMM dd, yyyy"),
                    guest.CheckOut.ToString("MMM dd, yyyy"),
                    FormatTime(guest.CheckedInAt),
                    FormatPeso(guest.Balance));

                dgvGuests.Rows[index].Tag = guest;
                shown++;
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvGuests.Rows)
                {
                    CheckedInGuest guest = row.Tag as CheckedInGuest;

                    if (guest != null && guest.ReservationId == selectedId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            lblCount.Text = "Showing " + shown + " of " + _guests.Count + " checked-in guest(s)";
            UpdateButtons(SelectedGuest);
        }

        // Both buttons open the same bill, so they are enabled whenever a guest is selected
        private void UpdateButtons(CheckedInGuest guest)
        {
            btnDetails.Enabled = guest != null;
            btnCheckOut.Enabled = guest != null;
        }

        private CheckedInGuest SelectedGuest
        {
            get
            {
                if (dgvGuests.SelectedRows.Count == 0)
                    return null;

                return dgvGuests.SelectedRows[0].Tag as CheckedInGuest;
            }
        }

        private int? SelectedReservationId
        {
            get
            {
                CheckedInGuest guest = SelectedGuest;
                return guest == null ? (int?)null : guest.ReservationId;
            }
        }

        private void SetupGrid()
        {
            AddColumn("Booking Ref", 90, false);
            AddColumn("Guest", 160, false);
            AddColumn("Room", 70, false);
            AddColumn("Room Type", 110, false);
            AddColumn("Check-In", 100, false);
            AddColumn("Check-Out", 100, false);
            AddColumn("Checked-In At", 150, false);
            AddColumn("Balance Due", 110, true);
        }

        private void AddColumn(string header, int fillWeight, bool alignRight)
        {
            int index = dgvGuests.Columns.Add("col" + dgvGuests.Columns.Count, header);
            dgvGuests.Columns[index].FillWeight = fillWeight;
            dgvGuests.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;

            if (alignRight)
                dgvGuests.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static bool MatchesFilter(CheckedInGuest guest, string filter, string search)
        {
            if (filter == FilterBalanceDue && !guest.HasBalance)
                return false;

            if (filter == FilterPaidInFull && guest.HasBalance)
                return false;

            if (search.Length == 0)
                return true;

            return Contains(guest.BookingRef, search)
                || Contains(guest.GuestName, search)
                || Contains(guest.RoomNumbers, search);
        }

        private static bool Contains(string text, string search)
        {
            return text != null && text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }

        private static string FormatTime(DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("MMM dd, yyyy hh:mm tt") : "";
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
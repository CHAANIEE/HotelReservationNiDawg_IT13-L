using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Forms;
using hotelReservation.Helpers;

namespace hotelReservation.UserControls
{
    public partial class ucBilling : UserControl
    {
        // Choices in the Show dropdown. The designer uses the same text.
        private const string FilterAll = "All";
        private const string FilterReserved = "Reserved";
        private const string FilterCheckedIn = "Checked-In";
        private const string FilterBalanceDue = "Balance Due";

        // One reservation's bill as shown in the list
        private class GuestBill
        {
            public decimal RequiredDownpayment { get; set; }
            public int ReservationId { get; set; }
            public string BookingRef { get; set; }
            public string GuestName { get; set; }
            public string RoomNumbers { get; set; }   // Null when no room is assigned
            public string Status { get; set; }        // Database value: Confirmed or CheckedIn
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public decimal FullPrice { get; set; }    // Room charges for the booked stay plus extra charges
            public decimal Paid { get; set; }
            public decimal Balance { get; set; }      // Still owed. Never below zero.

            public bool HasRoom { get { return !string.IsNullOrEmpty(RoomNumbers); } }
            public bool HasBalance { get { return Balance > 0m; } }

            public bool IsPending
            {
                get { return Status == "PendingPayment" || Status == "Pending"; }
            }

            public bool IsReserved
            {
                get { return Status == "Confirmed"; }
            }

            public bool IsCheckedIn
            {
                get { return Status == "CheckedIn"; }
            }
        }

        // Every reserved or checked-in guest. The grid shows the part that matches the filters.
        private readonly List<GuestBill> _bills = new List<GuestBill>();

        public ucBilling()
        {
            InitializeComponent();
            SetupGrid();

            // The list refreshes itself, so the manual button is not needed
            btnRefresh.Visible = false;

            // Shows all guests. Changing the dropdown fills the list through its event handler.
            cmbFilter.SelectedIndex = 0;
        }

        // Reloads the list
        public void RefreshData()
        {
            LoadBills();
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

            // Reload each time the page is opened, so new bookings and payments appear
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
            ShowBills();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowBills();
        }

        private void dgvBills_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void dgvBills_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore double-clicks on the column headers
            if (e.RowIndex >= 0)
                OpenPayment();
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            OpenPayment();
        }

        // Opens the payment window for the selected guest. Payments can be taken at any time,
        // before arrival, during the stay, or before the check-out date.
        private void OpenPayment()
        {
            GuestBill bill = SelectedBill;

            if (bill == null)
            {
                Warn("Select a guest first.");
                return;
            }

            if (!bill.HasRoom)
            {
                Warn("Assign a room to this reservation before recording a payment. Edit the reservation first.");
                return;
            }

            using (var form = new frmPayment(bill.BookingRef))
            {
                form.ShowDialog(this);
            }

            RefreshData();
        }

        // Reads every reserved and checked-in guest, works out the full price and balance, then rebuilds the list
        private void LoadBills()
        {
            _bills.Clear();

            try
            {
                DataTable stays = DbHelper.GetTable(
                    "SELECT r.reservation_id, r.booking_ref, r.status, g.full_name, r.check_in_date, r.check_out_date, " +
                    "GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') AS room_numbers, " +
                    "COALESCE(SUM(rr.weekday_rate), 0) AS weekday_rate, " +
                    "COALESCE(SUM(rr.weekend_rate), 0) AS weekend_rate " +
                    "FROM reservations r " +
                    "JOIN guests g ON g.guest_id = r.guest_id " +
                    "LEFT JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                    "LEFT JOIN rooms rm ON rm.room_id = rr.room_id " +
                    "WHERE r.status IN ('PendingPayment', 'Pending', 'Confirmed', 'CheckedIn') " +
                    "GROUP BY r.reservation_id, r.booking_ref, r.status, g.full_name, r.check_in_date, r.check_out_date " +
                    "ORDER BY r.check_in_date, g.full_name");

                // Totals are read once for all reservations, not once per row
                Dictionary<int, decimal> extras = TotalsByReservation(
                    "SELECT reservation_id, COALESCE(SUM(amount), 0) AS total FROM charges GROUP BY reservation_id");
                Dictionary<int, decimal> payments = TotalsByReservation(
                    "SELECT reservation_id, COALESCE(SUM(amount), 0) AS total FROM payments GROUP BY reservation_id");

                foreach (DataRow row in stays.Rows)
                {
                    int reservationId = Convert.ToInt32(row["reservation_id"]);

                    // Same bill rules as the check-out and payment windows
                    DateTime checkIn = Convert.ToDateTime(row["check_in_date"]);
                    DateTime checkOut = Convert.ToDateTime(row["check_out_date"]);

                    StayBill bill = StayBill.Calculate(
                        checkIn,
                        checkOut,
                        Convert.ToDecimal(row["weekday_rate"]),
                        Convert.ToDecimal(row["weekend_rate"]),
                        ValueOrZero(extras, reservationId),
                        ValueOrZero(payments, reservationId));

                    int nights = (checkOut - checkIn).Days;

                    decimal downpaymentRate = nights == 1 ? 0.30m : 0.20m;

                    decimal requiredDownpayment = bill.TotalCharges * downpaymentRate;

                    _bills.Add(new GuestBill
                    {
                        ReservationId = reservationId,
                        BookingRef = row["booking_ref"].ToString(),
                        GuestName = row["full_name"].ToString(),
                        RoomNumbers = row["room_numbers"] == DBNull.Value ? null : row["room_numbers"].ToString(),
                        Status = row["status"].ToString(),
                        CheckIn = Convert.ToDateTime(row["check_in_date"]),
                        CheckOut = Convert.ToDateTime(row["check_out_date"]),
                        FullPrice = bill.TotalCharges,
                        RequiredDownpayment = requiredDownpayment,
                        Paid = bill.Paid,
                        Balance = bill.Balance
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load billing. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ShowBills();
        }

        // Rebuilds the grid using the Show filter and the search text
        private void ShowBills()
        {
            // Keep the same guest selected if still listed
            int? selectedId = SelectedReservationId;

            string filter = cmbFilter.SelectedItem as string ?? FilterAll;
            string search = txtSearch.Text.Trim();

            dgvBills.Rows.Clear();

            int shown = 0;
            decimal shownBalance = 0m;

            foreach (GuestBill bill in _bills)
            {
                if (!MatchesFilter(bill, filter, search))
                    continue;

                int index = dgvBills.Rows.Add(
                bill.BookingRef,
                bill.GuestName,
                bill.HasRoom ? bill.RoomNumbers : "None",
                bill.IsPending ? "Pending" :
                bill.IsReserved ? "Confirmed" : "Checked-In",
                bill.CheckIn.ToString("MMM dd, yyyy"),
                bill.CheckOut.ToString("MMM dd, yyyy"),
                bill.HasRoom ? FolioService.Peso(bill.FullPrice) : "Assign a room",
                bill.HasRoom ? FolioService.Peso(bill.RequiredDownpayment) : "-",
                FolioService.Peso(bill.Paid),
                bill.HasRoom ? FolioService.Peso(bill.Balance) : "-");

                dgvBills.Rows[index].Tag = bill;
                shown++;
                shownBalance += bill.Balance;
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvBills.Rows)
                {
                    GuestBill bill = row.Tag as GuestBill;

                    if (bill != null && bill.ReservationId == selectedId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            if (_bills.Count == 0)
                lblCount.Text = "No reserved or checked-in guests right now. New reservations appear here once they are saved.";
            else
                lblCount.Text = "Showing " + shown + " of " + _bills.Count + " guest(s)   |   Balance due: " +
                                FolioService.Peso(shownBalance);

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnRecordPayment.Enabled = SelectedBill != null;
        }

        private GuestBill SelectedBill
        {
            get
            {
                if (dgvBills.SelectedRows.Count == 0)
                    return null;

                return dgvBills.SelectedRows[0].Tag as GuestBill;
            }
        }

        private int? SelectedReservationId
        {
            get
            {
                GuestBill bill = SelectedBill;
                return bill == null ? (int?)null : bill.ReservationId;
            }
        }

        private void SetupGrid()
        {
            // Keeps each header on one line, so "Booking Ref" does not wrap
            dgvBills.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            AddColumn("Booking Ref", 120, false);
            AddColumn("Guest", 170, false);
            AddColumn("Room", 80, false);
            AddColumn("Status", 110, false);
            AddColumn("Check-In", 100, false);
            AddColumn("Check-Out", 100, false);
            AddColumn("Full Price", 110, true);
            AddColumn("Required DP", 120, true);
            AddColumn("Paid", 90, true);
            AddColumn("Balance Due", 100, true);
        }

        private void AddColumn(string header, int fillWeight, bool alignRight)
        {
            int index = dgvBills.Columns.Add("col" + dgvBills.Columns.Count, header);
            dgvBills.Columns[index].FillWeight = fillWeight;
            dgvBills.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;

            if (alignRight)
            {
                dgvBills.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBills.Columns[index].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private static bool MatchesFilter(GuestBill bill, string filter, string search)
        {
            if (filter == FilterReserved && !bill.IsReserved)
                return false;

            if (filter == FilterCheckedIn && !bill.IsCheckedIn)
                return false;

            if (filter == FilterBalanceDue && !bill.HasBalance)
                return false;

            if (search.Length == 0)
                return true;

            return Contains(bill.BookingRef, search)
                || Contains(bill.GuestName, search)
                || Contains(bill.RoomNumbers, search);
        }

        private static bool Contains(string text, string search)
        {
            return text != null && text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static Dictionary<int, decimal> TotalsByReservation(string sql)
        {
            var totals = new Dictionary<int, decimal>();
            DataTable table = DbHelper.GetTable(sql);

            foreach (DataRow row in table.Rows)
                totals[Convert.ToInt32(row["reservation_id"])] = Convert.ToDecimal(row["total"]);

            return totals;
        }

        private static decimal ValueOrZero(Dictionary<int, decimal> totals, int reservationId)
        {
            decimal value;
            return totals.TryGetValue(reservationId, out value) ? value : 0m;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Billing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
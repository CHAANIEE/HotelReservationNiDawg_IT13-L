using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using hotelReservation.Data;

namespace hotelReservation.UserControls
{
    public partial class ucReports : UserControl
    {
        // Report names are defined once, so the dropdown and the switch always match
        private const string RevenueByRoomType = "Revenue by Room Type";
        private const string RevenueByDay = "Revenue by Day";
        private const string StaysByStatus = "Stays by Status";

        // One row per room stay. A reservation with two rooms makes two rows.
        private class StayRecord
        {
            public string RoomType { get; set; }
            public DateTime CheckOut { get; set; }
            public string Status { get; set; }
            public int Nights { get; set; }
            public decimal Amount { get; set; }   // Revenue: room rate x nights + extra charges
            public decimal Paid { get; set; }     // Money received for the reservation
        }

        private readonly List<StayRecord> _stays = new List<StayRecord>();

        public ucReports()
        {
            InitializeComponent();

            // The report grid is output only, so hide the blank row at the bottom
            dgvReport.AllowUserToAddRows = false;

            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[] { RevenueByRoomType, RevenueByDay, StaysByStatus });
            cmbReportType.SelectedItem = RevenueByRoomType;

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            ReloadAndGenerate();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            ReloadAndGenerate();
        }

        // Reads the latest data from the database, then builds the report from it
        private void ReloadAndGenerate()
        {
            LoadStays();
            GenerateReport();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There is nothing to export. Generate a report first.",
                    "No Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "Report_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    WriteCsv(dialog.FileName);
                }
                catch (IOException ex)
                {
                    // Usually happens when the file is already open in Excel
                    MessageBox.Show(
                        "Could not save the file. Is it open in Excel?\n\n" + ex.Message,
                        "Export Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show(
                "Report exported.",
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoadStays()
        {
            _stays.Clear();

            // One row per room. The rate is stored per night and is applied to every night.
            // Actual dates are used when they exist, so the filter and the money use the same dates.
            DataTable rooms = DbHelper.GetTable(
                "SELECT rr.reservation_id, rt.type_name, r.status, " +
                "COALESCE(r.actual_check_in, r.check_in_date) AS check_in, " +
                "COALESCE(r.actual_check_out, r.check_out_date) AS check_out, " +
                "COALESCE(rr.weekday_rate, 0) AS nightly_rate " +
                "FROM reservations r " +
                "JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                "JOIN rooms rm ON rm.room_id = rr.room_id " +
                "JOIN room_types rt ON rt.room_type_id = rm.room_type_id " +
                "WHERE r.status <> 'Cancelled'");

            // Extra charges per reservation (food, minibar, etc.).
            DataTable extras = DbHelper.GetTable(
                "SELECT r.reservation_id, " +
                "COALESCE((SELECT SUM(c.amount) FROM charges c WHERE c.reservation_id = r.reservation_id), 0) AS extra_charges " +
                "FROM reservations r " +
                "WHERE r.status <> 'Cancelled'");

            var extrasByReservation = new Dictionary<int, decimal>();
            foreach (DataRow row in extras.Rows)
            {
                extrasByReservation[Convert.ToInt32(row["reservation_id"])] = Convert.ToDecimal(row["extra_charges"]);
            }

            // Total payments per reservation. Shown in the Paid column, not added to Revenue.
            DataTable payments = DbHelper.GetTable(
                "SELECT p.reservation_id, COALESCE(SUM(p.amount), 0) AS total_paid " +
                "FROM payments p " +
                "GROUP BY p.reservation_id");

            var paidByReservation = new Dictionary<int, decimal>();
            foreach (DataRow row in payments.Rows)
            {
                paidByReservation[Convert.ToInt32(row["reservation_id"])] = Convert.ToDecimal(row["total_paid"]);
            }

            var reservationsCounted = new HashSet<int>();

            foreach (DataRow row in rooms.Rows)
            {
                int reservationId = Convert.ToInt32(row["reservation_id"]);
                DateTime checkIn = Convert.ToDateTime(row["check_in"]);
                DateTime checkOut = Convert.ToDateTime(row["check_out"]);

                // A stay always counts as at least one night
                int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
                decimal amount = Convert.ToDecimal(row["nightly_rate"]) * nights;
                decimal paid = 0m;

                // Extras and payments belong to the reservation, so they are added
                // only to its first room row. This stops them being counted twice.
                if (reservationsCounted.Add(reservationId))
                {
                    decimal extra;
                    if (extrasByReservation.TryGetValue(reservationId, out extra))
                    {
                        amount += extra;
                    }

                    decimal total;
                    if (paidByReservation.TryGetValue(reservationId, out total))
                    {
                        paid = total;
                    }
                }

                _stays.Add(new StayRecord
                {
                    RoomType = row["type_name"].ToString(),
                    CheckOut = checkOut.Date,
                    Status = row["status"].ToString(),
                    Nights = nights,
                    Amount = amount,
                    Paid = paid
                });
            }
        }

        private void GenerateReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (to < from)
            {
                MessageBox.Show(
                    "The end date must be on or after the start date.",
                    "Invalid Period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // A stay counts toward the period on its check-out date
            List<StayRecord> stays = _stays
                .Where(s => s.CheckOut >= from && s.CheckOut <= to)
                .ToList();

            dgvReport.Columns.Clear();
            dgvReport.Rows.Clear();

            string reportType = cmbReportType.SelectedItem as string ?? RevenueByRoomType;

            switch (reportType)
            {
                case RevenueByDay:
                    BuildRevenueByDay(stays);
                    break;
                case StaysByStatus:
                    BuildStaysByStatus(stays);
                    break;
                default:
                    BuildRevenueByRoomType(stays);
                    break;
            }

            lblPeriod.Text = "Period: " + from.ToString("MMM dd, yyyy") + " to " + to.ToString("MMM dd, yyyy");
            UpdateSummary(stays);
        }

        private void BuildRevenueByRoomType(List<StayRecord> stays)
        {
            AddColumns("Room Type", "Stays", "Room-Nights", "Revenue", "Paid");

            foreach (var group in stays.GroupBy(s => s.RoomType).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    group.Key,
                    group.Count(),
                    group.Sum(s => s.Nights),
                    FormatPeso(group.Sum(s => s.Amount)),
                    FormatPeso(group.Sum(s => s.Paid)));
            }

            AddTotalRow(
                "Total",
                stays.Count,
                stays.Sum(s => s.Nights),
                FormatPeso(stays.Sum(s => s.Amount)),
                FormatPeso(stays.Sum(s => s.Paid)));
        }

        private void BuildRevenueByDay(List<StayRecord> stays)
        {
            AddColumns("Check-Out Date", "Stays", "Revenue", "Paid");

            foreach (var group in stays.GroupBy(s => s.CheckOut).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    group.Key.ToString("MMM dd, yyyy"),
                    group.Count(),
                    FormatPeso(group.Sum(s => s.Amount)),
                    FormatPeso(group.Sum(s => s.Paid)));
            }

            AddTotalRow(
                "Total",
                stays.Count,
                FormatPeso(stays.Sum(s => s.Amount)),
                FormatPeso(stays.Sum(s => s.Paid)));
        }

        private void BuildStaysByStatus(List<StayRecord> stays)
        {
            AddColumns("Status", "Stays", "Revenue", "Paid");

            foreach (var group in stays.GroupBy(s => s.Status).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    group.Key,
                    group.Count(),
                    FormatPeso(group.Sum(s => s.Amount)),
                    FormatPeso(group.Sum(s => s.Paid)));
            }

            AddTotalRow(
                "Total",
                stays.Count,
                FormatPeso(stays.Sum(s => s.Amount)),
                FormatPeso(stays.Sum(s => s.Paid)));
        }

        private void AddColumns(params string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                int index = dgvReport.Columns.Add("col" + i, headers[i]);

                // Numbers line up on the right. The first column stays on the left.
                if (i > 0)
                {
                    dgvReport.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        // Adds a bold totals row at the bottom of the table
        private void AddTotalRow(params object[] values)
        {
            int index = dgvReport.Rows.Add(values);
            dgvReport.Rows[index].DefaultCellStyle.Font = new Font(dgvReport.Font, FontStyle.Bold);
        }

        private void UpdateSummary(List<StayRecord> stays)
        {
            decimal total = stays.Sum(s => s.Amount);
            int stayCount = stays.Count;

            lblStaysValue.Text = stayCount.ToString();
            lblNightsValue.Text = stays.Sum(s => s.Nights).ToString();
            lblRevenueValue.Text = FormatPeso(total);
            lblAverageValue.Text = FormatPeso(stayCount == 0 ? 0m : total / stayCount);
        }

        private void WriteCsv(string path)
        {
            var lines = new List<string>();

            lines.Add(ToCsvLine(dgvReport.Columns
                .Cast<DataGridViewColumn>()
                .Select(c => c.HeaderText)));

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                lines.Add(ToCsvLine(row.Cells
                    .Cast<DataGridViewCell>()
                    .Select(c => Convert.ToString(c.Value))));
            }

            // UTF-8 with a byte order mark so Excel shows the peso sign correctly
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        private string ToCsvLine(IEnumerable<string> values)
        {
            return string.Join(",", values.Select(v => "\"" + v.Replace("\"", "\"\"") + "\""));
        }

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}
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
    public partial class ucReports : UserControl
    {
        private class StayRecord
        {
            public string RoomType { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public string Status { get; set; }
            public decimal Amount { get; set; }

            public int Nights
            {
                get { return Math.Max(1, (CheckOut.Date - CheckIn.Date).Days); }
            }
        }

        private readonly List<StayRecord> _stays = new List<StayRecord>();

        public ucReports()
        {
            InitializeComponent();

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            LoadSampleStays(); // TODO: remove when the database is connected
            GenerateReport();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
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
                    MessageBoxIcon.Information
                );
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "Report_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                List<string> lines = new List<string>();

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
                System.IO.File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
            }

            MessageBox.Show(
                "Report exported.",
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample stays with a query to your database.
        private void LoadSampleStays()
        {
            _stays.Add(new StayRecord { RoomType = "Family", CheckIn = DateTime.Today.AddDays(-25), CheckOut = DateTime.Today.AddDays(-22), Status = "Checked-Out", Amount = 15000m });
            _stays.Add(new StayRecord { RoomType = "Deluxe", CheckIn = DateTime.Today.AddDays(-20), CheckOut = DateTime.Today.AddDays(-17), Status = "Checked-Out", Amount = 12350m });
            _stays.Add(new StayRecord { RoomType = "Standard", CheckIn = DateTime.Today.AddDays(-15), CheckOut = DateTime.Today.AddDays(-13), Status = "Checked-Out", Amount = 5780m });
            _stays.Add(new StayRecord { RoomType = "Suite", CheckIn = DateTime.Today.AddDays(-12), CheckOut = DateTime.Today.AddDays(-9), Status = "Checked-Out", Amount = 22500m });
            _stays.Add(new StayRecord { RoomType = "Family", CheckIn = DateTime.Today.AddDays(-10), CheckOut = DateTime.Today.AddDays(-7), Status = "Checked-Out", Amount = 15400m });
            _stays.Add(new StayRecord { RoomType = "Deluxe", CheckIn = DateTime.Today.AddDays(-8), CheckOut = DateTime.Today.AddDays(-5), Status = "Checked-Out", Amount = 12850m });
            _stays.Add(new StayRecord { RoomType = "Standard", CheckIn = DateTime.Today.AddDays(-6), CheckOut = DateTime.Today.AddDays(-4), Status = "Checked-Out", Amount = 5600m });
            _stays.Add(new StayRecord { RoomType = "Standard", CheckIn = DateTime.Today.AddDays(-4), CheckOut = DateTime.Today.AddDays(-3), Status = "Checked-Out", Amount = 2500m });
            _stays.Add(new StayRecord { RoomType = "Suite", CheckIn = DateTime.Today.AddDays(-5), CheckOut = DateTime.Today.AddDays(-2), Status = "Checked-Out", Amount = 19500m });
            _stays.Add(new StayRecord { RoomType = "Deluxe", CheckIn = DateTime.Today.AddDays(-3), CheckOut = DateTime.Today.AddDays(-1), Status = "Checked-Out", Amount = 8500m });
            _stays.Add(new StayRecord { RoomType = "Deluxe", CheckIn = DateTime.Today.AddDays(-3), CheckOut = DateTime.Today, Status = "Checked-In", Amount = 12850m });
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
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Stays are counted by their check-out date within the chosen period
            List<StayRecord> stays = _stays
                .Where(s => s.CheckOut.Date >= from && s.CheckOut.Date <= to)
                .ToList();

            dgvReport.Columns.Clear();
            dgvReport.Rows.Clear();

            string reportType = cmbReportType.SelectedItem != null
                ? cmbReportType.SelectedItem.ToString()
                : "Revenue by Room Type";

            switch (reportType)
            {
                case "Revenue by Day":
                    BuildRevenueByDay(stays);
                    break;
                case "Stays by Status":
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
            AddColumns("Room Type", "Stays", "Room-Nights", "Revenue");

            foreach (var grp in stays.GroupBy(s => s.RoomType).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    grp.Key,
                    grp.Count(),
                    grp.Sum(s => s.Nights),
                    FormatPeso(grp.Sum(s => s.Amount))
                );
            }
        }

        private void BuildRevenueByDay(List<StayRecord> stays)
        {
            AddColumns("Check-Out Date", "Stays", "Revenue");

            foreach (var grp in stays.GroupBy(s => s.CheckOut.Date).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    grp.Key.ToString("MMM dd, yyyy"),
                    grp.Count(),
                    FormatPeso(grp.Sum(s => s.Amount))
                );
            }
        }

        private void BuildStaysByStatus(List<StayRecord> stays)
        {
            AddColumns("Status", "Stays", "Revenue");

            foreach (var grp in stays.GroupBy(s => s.Status).OrderBy(g => g.Key))
            {
                dgvReport.Rows.Add(
                    grp.Key,
                    grp.Count(),
                    FormatPeso(grp.Sum(s => s.Amount))
                );
            }
        }

        private void AddColumns(params string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                int index = dgvReport.Columns.Add("col" + i, headers[i]);

                // Numbers line up on the right; the first column stays on the left
                if (i > 0)
                    dgvReport.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void UpdateSummary(List<StayRecord> stays)
        {
            decimal total = stays.Sum(s => s.Amount);

            lblStaysValue.Text = stays.Count.ToString();
            lblNightsValue.Text = stays.Sum(s => s.Nights).ToString();
            lblRevenueValue.Text = FormatPeso(total);
            lblAverageValue.Text = stays.Count == 0
                ? FormatPeso(0m)
                : FormatPeso(total / stays.Count);
        }

        private string ToCsvLine(IEnumerable<string> values)
        {
            return string.Join(",", values.Select(v => "\"" + (v ?? "").Replace("\"", "\"\"") + "\""));
        }

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}
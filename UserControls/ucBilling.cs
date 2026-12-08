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
    public partial class ucBilling : UserControl
    {
        private class FolioLine
        {
            public DateTime Date { get; set; }
            public string Description { get; set; }
            public decimal Amount { get; set; } // Positive = charge, negative = payment
        }

        private class Folio
        {
            public string ReservationNo { get; set; }
            public string GuestName { get; set; }
            public string RoomNo { get; set; }
            public string RoomType { get; set; }
            public List<FolioLine> Lines { get; set; }
        }

        private readonly List<Folio> _folios = new List<Folio>();
        private Folio _folio;

        public ucBilling()
        {
            InitializeComponent();

            SetupGrid();
            LoadSampleFolios(); // TODO: remove when the database is connected
            RefreshFolio();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationNo.Text))
            {
                MessageBox.Show(
                    "Please enter a reservation number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Folio folio = FindFolio(txtReservationNo.Text.Trim());

            if (folio == null)
            {
                MessageBox.Show(
                    "No folio was found for that reservation number.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                ClearFolio();
                return;
            }

            ShowFolio(folio);
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (_folio == null)
            {
                MessageBox.Show(
                    "Please search for a folio first.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmountReceived.Text.Trim(), out amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount received.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAmountReceived.Focus();
                return;
            }

            decimal balance = GetBalance();
            if (amount > balance)
            {
                MessageBox.Show(
                    "The amount received is more than the balance due of " + FormatPeso(balance) + ".",
                    "Amount Too High",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAmountReceived.Focus();
                return;
            }

            string method = cmbPaymentMethod.SelectedItem.ToString();
            string reference = txtReference.Text.Trim();

            if (method != "Cash" && reference.Length == 0)
            {
                MessageBox.Show(
                    "Please enter a reference number for " + method + " payments.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtReference.Focus();
                return;
            }

            string description = "Payment - " + method;
            if (reference.Length > 0)
                description += " (Ref: " + reference + ")";

            _folio.Lines.Add(new FolioLine
            {
                Date = DateTime.Now,
                Description = description,
                Amount = -amount
            });

            txtAmountReceived.Clear();
            txtReference.Clear();
            RefreshFolio();

            MessageBox.Show(
                "Payment recorded for this session. Connect your database to save it permanently.",
                "Payment Recorded",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnSaveReceipt_Click(object sender, EventArgs e)
        {
            if (_folio == null)
            {
                MessageBox.Show(
                    "Please search for a folio first.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text files (*.txt)|*.txt";
                dialog.FileName = "Receipt_" + _folio.ReservationNo + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                System.IO.File.WriteAllText(dialog.FileName, BuildReceiptText());
            }

            MessageBox.Show(
                "Receipt saved.",
                "Save Receipt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReservationNo.Clear();
            ClearFolio();
            txtReservationNo.Focus();
        }

        private void SetupGrid()
        {
            dgvFolio.Columns.Clear();
            dgvFolio.Columns.Add("Date", "Date");
            dgvFolio.Columns.Add("Description", "Description");
            dgvFolio.Columns.Add("Amount", "Amount");

            dgvFolio.Columns["Date"].FillWeight = 34;
            dgvFolio.Columns["Description"].FillWeight = 40;
            dgvFolio.Columns["Amount"].FillWeight = 26;
            dgvFolio.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        // TODO: Replace the sample folios with a query to your database.
        private void LoadSampleFolios()
        {
            _folios.Add(new Folio
            {
                ReservationNo = "RSV-1001",
                GuestName = "Maria Santos",
                RoomNo = "205",
                RoomType = "Deluxe",
                Lines = new List<FolioLine>
                {
                    new FolioLine { Date = DateTime.Today.AddDays(-3), Description = "Room charge - Night 1", Amount = 4000m },
                    new FolioLine { Date = DateTime.Today.AddDays(-2), Description = "Room charge - Night 2", Amount = 4000m },
                    new FolioLine { Date = DateTime.Today.AddDays(-1), Description = "Room charge - Night 3", Amount = 4000m },
                    new FolioLine { Date = DateTime.Today.AddDays(-1), Description = "Minibar", Amount = 350m },
                    new FolioLine { Date = DateTime.Today, Description = "Laundry", Amount = 500m },
                    new FolioLine { Date = DateTime.Today.AddDays(-3), Description = "Payment - Cash (deposit)", Amount = -5000m }
                }
            });

            _folios.Add(new Folio
            {
                ReservationNo = "RSV-1002",
                GuestName = "Juan dela Cruz",
                RoomNo = "101",
                RoomType = "Standard",
                Lines = new List<FolioLine>
                {
                    new FolioLine { Date = DateTime.Today.AddDays(-2), Description = "Room charge - Night 1", Amount = 2500m },
                    new FolioLine { Date = DateTime.Today.AddDays(-1), Description = "Room charge - Night 2", Amount = 2500m },
                    new FolioLine { Date = DateTime.Today, Description = "Restaurant", Amount = 780m }
                }
            });
        }

        private Folio FindFolio(string reservationNo)
        {
            return _folios.FirstOrDefault(f =>
                string.Equals(f.ReservationNo, reservationNo, StringComparison.OrdinalIgnoreCase));
        }

        private void ShowFolio(Folio folio)
        {
            _folio = folio;
            txtAmountReceived.Clear();
            txtReference.Clear();
            cmbPaymentMethod.SelectedIndex = 0;
            RefreshFolio();
        }

        private void ClearFolio()
        {
            _folio = null;
            txtAmountReceived.Clear();
            txtReference.Clear();
            cmbPaymentMethod.SelectedIndex = 0;
            RefreshFolio();
        }

        private void RefreshFolio()
        {
            dgvFolio.Rows.Clear();

            if (_folio == null)
            {
                lblFolioInfo.Text = "No folio selected";
                txtTotalCharges.Text = FormatPeso(0m);
                txtPaidToDate.Text = FormatPeso(0m);
                txtBalance.Text = FormatPeso(0m);
                btnRecordPayment.Enabled = false;
                btnSaveReceipt.Enabled = false;
                return;
            }

            lblFolioInfo.Text = _folio.GuestName + "  |  Room " + _folio.RoomNo + " (" + _folio.RoomType + ")";

            foreach (FolioLine line in OrderedLines())
            {
                dgvFolio.Rows.Add(
                    line.Date.ToString("MMM dd, yyyy h:mm tt"),
                    line.Description,
                    FormatPeso(line.Amount)
                );
            }

            txtTotalCharges.Text = FormatPeso(GetTotalCharges());
            txtPaidToDate.Text = FormatPeso(GetPaidToDate());
            txtBalance.Text = FormatPeso(GetBalance());

            btnRecordPayment.Enabled = GetBalance() > 0m;
            btnSaveReceipt.Enabled = true;
        }

        private IEnumerable<FolioLine> OrderedLines()
        {
            return _folio.Lines.OrderBy(l => l.Date);
        }

        private decimal GetTotalCharges()
        {
            if (_folio == null) return 0m;
            return _folio.Lines.Where(l => l.Amount > 0).Sum(l => l.Amount);
        }

        private decimal GetPaidToDate()
        {
            if (_folio == null) return 0m;
            return -_folio.Lines.Where(l => l.Amount < 0).Sum(l => l.Amount);
        }

        private decimal GetBalance()
        {
            return GetTotalCharges() - GetPaidToDate();
        }

        private string BuildReceiptText()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("LUMINA HOTEL");
            sb.AppendLine("Billing Statement");
            sb.AppendLine("--------------------------------------------");
            sb.AppendLine("Reservation No.: " + _folio.ReservationNo);
            sb.AppendLine("Guest: " + _folio.GuestName);
            sb.AppendLine("Room: " + _folio.RoomNo + " (" + _folio.RoomType + ")");
            sb.AppendLine("Printed: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"));
            sb.AppendLine("--------------------------------------------");

            foreach (FolioLine line in OrderedLines())
            {
                sb.AppendLine(line.Date.ToString("MMM dd, yyyy") + "  " + line.Description + "  " + FormatPeso(line.Amount));
            }

            sb.AppendLine("--------------------------------------------");
            sb.AppendLine("Total Charges: " + FormatPeso(GetTotalCharges()));
            sb.AppendLine("Paid to Date:  " + FormatPeso(GetPaidToDate()));
            sb.AppendLine("Balance Due:   " + FormatPeso(GetBalance()));

            return sb.ToString();
        }

        private string FormatPeso(decimal amount)
        {
            string sign = amount < 0 ? "-" : "";
            return sign + "\u20B1" + Math.Abs(amount).ToString("N2");
        }
    }
}

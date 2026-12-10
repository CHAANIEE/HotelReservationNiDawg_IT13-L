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

        private Folio _folio;

        public ucBilling()
        {
            InitializeComponent();

            SetupGrid();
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

            if (cmbPaymentMethod.SelectedItem == null || Session.CurrentUser == null)
            {
                MessageBox.Show("Select a payment method and sign in again before recording a payment.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            string paymentType = amount >= balance ? "Full" : "Partial";
            try
            {
                if (DbHelper.Execute("INSERT INTO payments (reservation_id,amount,method,payment_type,amount_tendered,change_given,reference_no,received_by) SELECT reservation_id,@amount,@method,@type,@tender,@change,@reference,@user FROM reservations WHERE booking_ref=@ref", new MySqlParameter("@amount", amount), new MySqlParameter("@method", method), new MySqlParameter("@type", paymentType), new MySqlParameter("@tender", amount), new MySqlParameter("@change", 0m), new MySqlParameter("@reference", string.IsNullOrEmpty(reference) ? (object)DBNull.Value : reference), new MySqlParameter("@user", Session.CurrentUser.UserId), new MySqlParameter("@ref", _folio.ReservationNo)) != 1)
                    throw new InvalidOperationException("The reservation no longer exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment could not be recorded. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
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
                "Payment recorded successfully.",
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

        private Folio FindFolio(string reservationNo)
        {
            DataTable table = DbHelper.GetTable("SELECT r.booking_ref,g.full_name,rm.room_number,rt.type_name,r.check_in_date,r.check_out_date,IFNULL(rrm.weekday_rate,0) weekday_rate,IFNULL(rrm.weekend_rate,0) weekend_rate FROM reservations r JOIN guests g ON g.guest_id=r.guest_id JOIN reservation_rooms rrm ON rrm.reservation_id=r.reservation_id JOIN rooms rm ON rm.room_id=rrm.room_id JOIN room_types rt ON rt.room_type_id=rm.room_type_id WHERE r.booking_ref=@ref LIMIT 1", new MySqlParameter("@ref", reservationNo));
            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            Folio folio = new Folio { ReservationNo=row["booking_ref"].ToString(), GuestName=row["full_name"].ToString(), RoomNo=row["room_number"].ToString(), RoomType=row["type_name"].ToString(), Lines=new List<FolioLine>() };
            int nights = Math.Max(1, (Convert.ToDateTime(row["check_out_date"]) - Convert.ToDateTime(row["check_in_date"])).Days);
            decimal weekdayRate = Convert.ToDecimal(row["weekday_rate"]);
            decimal weekendRate = Convert.ToDecimal(row["weekend_rate"]);
            DateTime checkIn = Convert.ToDateTime(row["check_in_date"]);
            for (int i = 0; i < nights; i++)
            {
                DateTime night = checkIn.AddDays(i);
                decimal nightRate = night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday ? weekendRate : weekdayRate;
                folio.Lines.Add(new FolioLine { Date = night, Description = "Room charge - Night " + (i + 1), Amount = nightRate });
            }
            DataTable charges = DbHelper.GetTable("SELECT c.description,c.amount,c.charged_at FROM charges c JOIN reservations r ON r.reservation_id=c.reservation_id WHERE r.booking_ref=@ref UNION ALL SELECT CONCAT('Payment - ',p.method),-p.amount,p.paid_at FROM payments p JOIN reservations r ON r.reservation_id=p.reservation_id WHERE r.booking_ref=@ref", new MySqlParameter("@ref", reservationNo));
            foreach (DataRow charge in charges.Rows) folio.Lines.Add(new FolioLine { Date=Convert.ToDateTime(charge[2]), Description=charge[0].ToString(), Amount=Convert.ToDecimal(charge[1]) });
            return folio;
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

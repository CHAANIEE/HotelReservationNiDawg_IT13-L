using hotelReservation.Data;
using hotelReservation.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    // Records payments for one reservation and saves its receipt.
    // Opened by double-clicking a line on the Billing page.
    public partial class frmPayment : Form
    {
        private static readonly Color NormalText = Color.FromArgb(45, 55, 50);
        private static readonly Color WarningText = Color.FromArgb(160, 40, 40);

        private readonly string _reservationNo;
        private Folio _folio;   // Null when the bill could not be loaded

        // True once a payment has been saved, so the Billing page knows to reload its statement
        public bool PaymentRecorded { get; private set; }

        // Used by the Visual Studio designer. The app always opens this form with a reservation number.
        public frmPayment() : this(string.Empty)
        {
        }

        public frmPayment(string reservationNo)
        {
            InitializeComponent();
            _reservationNo = reservationNo;
            cmbPaymentMethod.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
                LoadBill();
        }

        // Reads the bill from the database. Runs when the form opens, before each payment,
        // and after each payment, so the totals always match what has been saved.
        private void LoadBill()
        {
            try
            {
                _folio = FolioService.Load(_reservationNo);
            }
            catch (Exception ex)
            {
                _folio = null;
                MessageBox.Show("Could not load this bill. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ShowBill();
        }

        private void ShowBill()
        {
            if (_folio == null)
            {
                txtBookingRef.Text = _reservationNo;
                txtRoom.Clear();
                txtGuestName.Clear();
                txtTotalCharges.Clear();
                txtPaidToDate.Clear();
                txtBalance.Clear();

                ShowNotice("No bill was found for this reservation.", true);
                btnRecordPayment.Enabled = false;
                btnSaveReceipt.Enabled = false;
                return;
            }

            txtBookingRef.Text = _folio.ReservationNo;
            txtGuestName.Text = _folio.GuestName;
            txtRoom.Text = _folio.RoomLabel;
            txtTotalCharges.Text = FolioService.Peso(_folio.TotalCharges);
            txtPaidToDate.Text = FolioService.Peso(_folio.PaidToDate);
            txtBalance.Text = FolioService.Peso(_folio.Balance);

            bool owes = _folio.Balance > 0m;
            btnRecordPayment.Enabled = owes;
            btnSaveReceipt.Enabled = true;

            if (owes)
                ShowNotice("Enter the amount received, then record the payment.", false);
            else
                ShowNotice("This bill is paid in full. You can still save the receipt.", false);
        }

        private void ShowNotice(string message, bool warning)
        {
            lblNotice.Text = message;
            lblNotice.ForeColor = warning ? WarningText : NormalText;
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            // Reload first, in case a payment was recorded elsewhere while this window was open
            LoadBill();

            if (_folio == null)
                return;

            decimal balance = _folio.Balance;

            if (balance <= 0m)
            {
                Warn("This bill is already paid in full.");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmountReceived.Text.Trim(), out amount) || amount <= 0m)
            {
                Warn("Please enter a valid amount received.");
                txtAmountReceived.Focus();
                return;
            }

            if (amount > balance)
            {
                Warn("The amount received is more than the balance due of " + FolioService.Peso(balance) + ".");
                txtAmountReceived.Focus();
                return;
            }

            if (Session.CurrentUser == null)
            {
                Warn("Please sign in again before recording a payment.");
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null)
            {
                Warn("Please select a payment method.");
                return;
            }

            string method = cmbPaymentMethod.SelectedItem.ToString();
            string reference = txtReference.Text.Trim();

            if (method != "Cash" && reference.Length == 0)
            {
                Warn("Please enter a reference number for " + method + " payments.");
                txtReference.Focus();
                return;
            }

            string paymentType = amount >= balance ? "Full" : "Partial";

            try
            {
                int saved = DbHelper.Execute(
                    "INSERT INTO payments (reservation_id, amount, method, payment_type, amount_tendered, change_given, reference_no, received_by) " +
                    "VALUES (@id, @amount, @method, @type, @tender, 0, @reference, @user)",
                    new MySqlParameter("@id", _folio.ReservationId),
                    new MySqlParameter("@amount", amount),
                    new MySqlParameter("@method", method),
                    new MySqlParameter("@type", paymentType),
                    new MySqlParameter("@tender", amount),
                    new MySqlParameter("@reference", reference.Length == 0 ? (object)DBNull.Value : reference),
                    new MySqlParameter("@user", Session.CurrentUser.UserId));

                if (saved != 1)
                    throw new InvalidOperationException("The payment was not saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment could not be recorded. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            // AUTOMATIC RESERVATION CONFIRMATION
            try
            {
                int reservationId = _folio.ReservationId;

                DataTable reservationInfo = DbHelper.GetTable(
                    "SELECT check_in_date, check_out_date " +
                    "FROM reservations WHERE reservation_id = " + reservationId);

                if (reservationInfo.Rows.Count > 0)
                {
                    DateTime checkIn = Convert.ToDateTime(
                        reservationInfo.Rows[0]["check_in_date"]);

                    DateTime checkOut = Convert.ToDateTime(
                        reservationInfo.Rows[0]["check_out_date"]);

                    int nights = (checkOut - checkIn).Days;

                    decimal rate = nights == 1 ? 0.30m : 0.20m;

                    decimal requiredDP = _folio.TotalCharges * rate;

                    DataTable paidTable = DbHelper.GetTable(
                        "SELECT COALESCE(SUM(amount), 0) AS total_paid " +
                        "FROM payments WHERE reservation_id = " + reservationId);

                    decimal totalPaid = Convert.ToDecimal(
                        paidTable.Rows[0]["total_paid"]);

                    if (totalPaid >= requiredDP)
                    {
                        // 1. Confirm the reservation
                        DbHelper.Execute(
                            "UPDATE reservations SET status = 'Confirmed' " +
                            "WHERE reservation_id = @id " +
                            "AND status IN ('PendingPayment', 'Pending')",
                            new MySqlParameter("@id", reservationId));

                        // 2. Automatically change the assigned room to RESERVED
                        DbHelper.Execute(
                            "UPDATE rooms r " +
                            "INNER JOIN reservation_rooms rr ON rr.room_id = r.room_id " +
                            "INNER JOIN room_status rs ON UPPER(rs.status_name) = 'RESERVED' " +
                            "SET r.room_status_id = rs.room_status_id " +
                            "WHERE rr.reservation_id = @id",
                            new MySqlParameter("@id", reservationId));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Payment was saved, but automatic confirmation failed: " + ex.Message,
                    "Confirmation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            PaymentRecorded = true;
            txtAmountReceived.Clear();
            txtReference.Clear();

            // Show the new totals straight away. The window stays open for more payments.
            LoadBill();

            MessageBox.Show("Payment of " + FolioService.Peso(amount) + " recorded.", "Payment Recorded",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSaveReceipt_Click(object sender, EventArgs e)
        {
            if (_folio == null)
            {
                Warn("No bill is loaded.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text files (*.txt)|*.txt";
                dialog.FileName = "Receipt_" + _folio.ReservationNo + ".txt";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    System.IO.File.WriteAllText(dialog.FileName, BuildReceiptText());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save the receipt. " + ex.Message, "Save Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Receipt saved.", "Save Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string BuildReceiptText()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("LUMINA HOTEL");
            sb.AppendLine("Billing Statement");
            sb.AppendLine("--------------------------------------------");
            sb.AppendLine("Reservation No.: " + _folio.ReservationNo);
            sb.AppendLine("Guest: " + _folio.GuestName);
            sb.AppendLine("Room: " + _folio.RoomLabel);
            sb.AppendLine("Printed: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"));
            sb.AppendLine("--------------------------------------------");

            foreach (FolioLine line in _folio.Lines.OrderBy(l => l.Date))
            {
                sb.AppendLine(FolioService.FormatDate(line.Date) + "  " + line.Description + "  " +
                              FolioService.Peso(line.Amount));
            }

            sb.AppendLine("--------------------------------------------");
            sb.AppendLine("Total Charges: " + FolioService.Peso(_folio.TotalCharges));
            sb.AppendLine("Paid to Date:  " + FolioService.Peso(_folio.PaidToDate));
            sb.AppendLine("Balance Due:   " + FolioService.Peso(_folio.Balance));

            return sb.ToString();
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
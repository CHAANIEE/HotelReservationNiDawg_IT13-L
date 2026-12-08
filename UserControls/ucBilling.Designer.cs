namespace hotelReservation.UserControls
{
    partial class ucBilling
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblReservationNo = new System.Windows.Forms.Label();
            this.txtReservationNo = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.grpFolio = new System.Windows.Forms.GroupBox();
            this.lblFolioInfo = new System.Windows.Forms.Label();
            this.dgvFolio = new System.Windows.Forms.DataGridView();

            this.grpPayment = new System.Windows.Forms.GroupBox();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.txtTotalCharges = new System.Windows.Forms.TextBox();
            this.lblPaidToDate = new System.Windows.Forms.Label();
            this.txtPaidToDate = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblAmountReceived = new System.Windows.Forms.Label();
            this.txtAmountReceived = new System.Windows.Forms.TextBox();
            this.lblReference = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();

            this.btnSaveReceipt = new System.Windows.Forms.Button();
            this.btnRecordPayment = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.grpFolio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFolio)).BeginInit();
            this.grpPayment.SuspendLayout();
            this.SuspendLayout();

            // 
            // ucBilling
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucBilling";
            this.Size = new System.Drawing.Size(900, 600);

            // 
            // Header
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.pnlHeader.Location = new System.Drawing.Point(20, 20);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(860, 90);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Billing and Payment";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "View guest folios, record payments, and save receipts";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Folio Search
            // 
            this.grpSearch.BackColor = System.Drawing.Color.White;
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSearch.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpSearch.Location = new System.Drawing.Point(20, 130);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(860, 100);
            this.grpSearch.Text = "Guest Folio Search";

            this.lblReservationNo.AutoSize = true;
            this.lblReservationNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReservationNo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblReservationNo.Location = new System.Drawing.Point(25, 45);
            this.lblReservationNo.Name = "lblReservationNo";
            this.lblReservationNo.Text = "Reservation No.:";

            this.txtReservationNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReservationNo.Location = new System.Drawing.Point(155, 42);
            this.txtReservationNo.Name = "txtReservationNo";
            this.txtReservationNo.Size = new System.Drawing.Size(430, 25);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(610, 39);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.grpSearch.Controls.Add(this.lblReservationNo);
            this.grpSearch.Controls.Add(this.txtReservationNo);
            this.grpSearch.Controls.Add(this.btnSearch);

            // 
            // Folio Statement
            // 
            this.grpFolio.BackColor = System.Drawing.Color.White;
            this.grpFolio.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpFolio.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpFolio.Location = new System.Drawing.Point(20, 250);
            this.grpFolio.Name = "grpFolio";
            this.grpFolio.Size = new System.Drawing.Size(520, 255);
            this.grpFolio.Text = "Folio Statement";

            this.lblFolioInfo.AutoSize = false;
            this.lblFolioInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFolioInfo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFolioInfo.Location = new System.Drawing.Point(15, 28);
            this.lblFolioInfo.Name = "lblFolioInfo";
            this.lblFolioInfo.Size = new System.Drawing.Size(490, 20);
            this.lblFolioInfo.Text = "No folio selected";
            this.lblFolioInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dgvFolio.AllowUserToAddRows = false;
            this.dgvFolio.AllowUserToDeleteRows = false;
            this.dgvFolio.AllowUserToResizeRows = false;
            this.dgvFolio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFolio.BackgroundColor = System.Drawing.Color.White;
            this.dgvFolio.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFolio.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvFolio.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvFolio.ColumnHeadersHeight = 30;
            this.dgvFolio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFolio.EnableHeadersVisualStyles = false;
            this.dgvFolio.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvFolio.Location = new System.Drawing.Point(15, 55);
            this.dgvFolio.MultiSelect = false;
            this.dgvFolio.Name = "dgvFolio";
            this.dgvFolio.ReadOnly = true;
            this.dgvFolio.RowHeadersVisible = false;
            this.dgvFolio.RowTemplate.Height = 26;
            this.dgvFolio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFolio.Size = new System.Drawing.Size(490, 190);
            this.dgvFolio.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvFolio.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvFolio.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFolio.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvFolio.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFolio.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvFolio.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvFolio.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvFolio.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvFolio.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvFolio.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFolio.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFolio)).EndInit();

            this.grpFolio.Controls.Add(this.lblFolioInfo);
            this.grpFolio.Controls.Add(this.dgvFolio);

            // 
            // Payment
            // 
            this.grpPayment.BackColor = System.Drawing.Color.White;
            this.grpPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpPayment.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpPayment.Location = new System.Drawing.Point(555, 250);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.Size = new System.Drawing.Size(325, 255);
            this.grpPayment.Text = "Payment";

            this.lblTotalCharges.AutoSize = true;
            this.lblTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalCharges.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblTotalCharges.Location = new System.Drawing.Point(20, 40);
            this.lblTotalCharges.Name = "lblTotalCharges";
            this.lblTotalCharges.Text = "Total Charges:";

            this.txtTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalCharges.Location = new System.Drawing.Point(140, 37);
            this.txtTotalCharges.Name = "txtTotalCharges";
            this.txtTotalCharges.ReadOnly = true;
            this.txtTotalCharges.Size = new System.Drawing.Size(165, 23);

            this.lblPaidToDate.AutoSize = true;
            this.lblPaidToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaidToDate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPaidToDate.Location = new System.Drawing.Point(20, 75);
            this.lblPaidToDate.Name = "lblPaidToDate";
            this.lblPaidToDate.Text = "Paid to Date:";

            this.txtPaidToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPaidToDate.Location = new System.Drawing.Point(140, 72);
            this.txtPaidToDate.Name = "txtPaidToDate";
            this.txtPaidToDate.ReadOnly = true;
            this.txtPaidToDate.Size = new System.Drawing.Size(165, 23);

            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBalance.Location = new System.Drawing.Point(20, 110);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Text = "Balance Due:";

            this.txtBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtBalance.Location = new System.Drawing.Point(140, 107);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Size = new System.Drawing.Size(165, 23);

            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPaymentMethod.Location = new System.Drawing.Point(20, 150);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Text = "Method:";

            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Credit Card",
            "Debit Card",
            "GCash",
            "Bank Transfer"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(140, 147);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(165, 23);
            this.cmbPaymentMethod.SelectedIndex = 0;

            this.lblAmountReceived.AutoSize = true;
            this.lblAmountReceived.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmountReceived.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblAmountReceived.Location = new System.Drawing.Point(20, 185);
            this.lblAmountReceived.Name = "lblAmountReceived";
            this.lblAmountReceived.Text = "Amount Received:";

            this.txtAmountReceived.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountReceived.Location = new System.Drawing.Point(140, 182);
            this.txtAmountReceived.Name = "txtAmountReceived";
            this.txtAmountReceived.Size = new System.Drawing.Size(165, 23);
            this.txtAmountReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.lblReference.AutoSize = true;
            this.lblReference.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReference.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblReference.Location = new System.Drawing.Point(20, 220);
            this.lblReference.Name = "lblReference";
            this.lblReference.Text = "Reference No.:";

            this.txtReference.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReference.Location = new System.Drawing.Point(140, 217);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(165, 23);

            this.grpPayment.Controls.Add(this.lblTotalCharges);
            this.grpPayment.Controls.Add(this.txtTotalCharges);
            this.grpPayment.Controls.Add(this.lblPaidToDate);
            this.grpPayment.Controls.Add(this.txtPaidToDate);
            this.grpPayment.Controls.Add(this.lblBalance);
            this.grpPayment.Controls.Add(this.txtBalance);
            this.grpPayment.Controls.Add(this.lblPaymentMethod);
            this.grpPayment.Controls.Add(this.cmbPaymentMethod);
            this.grpPayment.Controls.Add(this.lblAmountReceived);
            this.grpPayment.Controls.Add(this.txtAmountReceived);
            this.grpPayment.Controls.Add(this.lblReference);
            this.grpPayment.Controls.Add(this.txtReference);

            // 
            // Save Receipt Button
            // 
            this.btnSaveReceipt.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnSaveReceipt.Enabled = false;
            this.btnSaveReceipt.FlatAppearance.BorderSize = 0;
            this.btnSaveReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveReceipt.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnSaveReceipt.Location = new System.Drawing.Point(410, 530);
            this.btnSaveReceipt.Name = "btnSaveReceipt";
            this.btnSaveReceipt.Size = new System.Drawing.Size(175, 40);
            this.btnSaveReceipt.Text = "Save Receipt";
            this.btnSaveReceipt.UseVisualStyleBackColor = false;
            this.btnSaveReceipt.Click += new System.EventHandler(this.btnSaveReceipt_Click);

            // 
            // Record Payment Button
            // 
            this.btnRecordPayment.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnRecordPayment.Enabled = false;
            this.btnRecordPayment.FlatAppearance.BorderSize = 0;
            this.btnRecordPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRecordPayment.ForeColor = System.Drawing.Color.White;
            this.btnRecordPayment.Location = new System.Drawing.Point(600, 530);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(170, 40);
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.UseVisualStyleBackColor = false;
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);

            // 
            // Clear Button
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnClear.Location = new System.Drawing.Point(785, 530);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpFolio);
            this.Controls.Add(this.grpPayment);
            this.Controls.Add(this.btnSaveReceipt);
            this.Controls.Add(this.btnRecordPayment);
            this.Controls.Add(this.btnClear);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpFolio.ResumeLayout(false);
            this.grpFolio.PerformLayout();
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblReservationNo;
        private System.Windows.Forms.TextBox txtReservationNo;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.GroupBox grpFolio;
        private System.Windows.Forms.Label lblFolioInfo;
        private System.Windows.Forms.DataGridView dgvFolio;

        private System.Windows.Forms.GroupBox grpPayment;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.TextBox txtTotalCharges;
        private System.Windows.Forms.Label lblPaidToDate;
        private System.Windows.Forms.TextBox txtPaidToDate;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblAmountReceived;
        private System.Windows.Forms.TextBox txtAmountReceived;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TextBox txtReference;

        private System.Windows.Forms.Button btnSaveReceipt;
        private System.Windows.Forms.Button btnRecordPayment;
        private System.Windows.Forms.Button btnClear;
    }
}
namespace hotelReservation.UserControls
{
    partial class ucSettings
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

            this.grpHotel = new System.Windows.Forms.GroupBox();
            this.lblHotelName = new System.Windows.Forms.Label();
            this.txtHotelName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTin = new System.Windows.Forms.Label();
            this.txtTin = new System.Windows.Forms.TextBox();
            this.lblHotelNote = new System.Windows.Forms.Label();

            this.grpStay = new System.Windows.Forms.GroupBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckInTime = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOutTime = new System.Windows.Forms.DateTimePicker();
            this.lblVat = new System.Windows.Forms.Label();
            this.numVatRate = new System.Windows.Forms.NumericUpDown();
            this.lblPayment = new System.Windows.Forms.Label();
            this.cmbDefaultPayment = new System.Windows.Forms.ComboBox();
            this.lblFreeCancel = new System.Windows.Forms.Label();
            this.numFreeCancelDays = new System.Windows.Forms.NumericUpDown();
            this.lblFooter = new System.Windows.Forms.Label();
            this.txtReceiptFooter = new System.Windows.Forms.TextBox();
            this.lblStayNote = new System.Windows.Forms.Label();

            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpHotel.SuspendLayout();
            this.grpStay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVatRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFreeCancelDays)).BeginInit();
            this.SuspendLayout();

            // 
            // ucSettings
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucSettings";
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
            this.lblTitle.Text = "System Settings";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Hotel details, check-in and check-out times, and billing defaults";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Hotel Information
            // 
            this.grpHotel.BackColor = System.Drawing.Color.White;
            this.grpHotel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpHotel.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpHotel.Location = new System.Drawing.Point(20, 130);
            this.grpHotel.Name = "grpHotel";
            this.grpHotel.Size = new System.Drawing.Size(425, 350);
            this.grpHotel.Text = "Hotel Information";

            this.lblHotelName.AutoSize = true;
            this.lblHotelName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHotelName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblHotelName.Location = new System.Drawing.Point(15, 40);
            this.lblHotelName.Name = "lblHotelName";
            this.lblHotelName.Text = "Hotel Name:";

            this.txtHotelName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHotelName.Location = new System.Drawing.Point(130, 37);
            this.txtHotelName.Name = "txtHotelName";
            this.txtHotelName.Size = new System.Drawing.Size(275, 23);

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblAddress.Location = new System.Drawing.Point(15, 76);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address:";

            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(130, 73);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(275, 23);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPhone.Location = new System.Drawing.Point(15, 112);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone:";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(130, 109);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(275, 23);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblEmail.Location = new System.Drawing.Point(15, 148);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email:";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(130, 145);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(275, 23);

            this.lblTin.AutoSize = true;
            this.lblTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTin.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblTin.Location = new System.Drawing.Point(15, 184);
            this.lblTin.Name = "lblTin";
            this.lblTin.Text = "TIN:";

            this.txtTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTin.Location = new System.Drawing.Point(130, 181);
            this.txtTin.Name = "txtTin";
            this.txtTin.Size = new System.Drawing.Size(275, 23);

            this.lblHotelNote.AutoSize = false;
            this.lblHotelNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHotelNote.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblHotelNote.Location = new System.Drawing.Point(15, 220);
            this.lblHotelNote.Name = "lblHotelNote";
            this.lblHotelNote.Size = new System.Drawing.Size(390, 40);
            this.lblHotelNote.Text = "The TIN and hotel details appear on receipts. Use the format 123-456-789-000.";

            this.grpHotel.Controls.Add(this.lblHotelName);
            this.grpHotel.Controls.Add(this.txtHotelName);
            this.grpHotel.Controls.Add(this.lblAddress);
            this.grpHotel.Controls.Add(this.txtAddress);
            this.grpHotel.Controls.Add(this.lblPhone);
            this.grpHotel.Controls.Add(this.txtPhone);
            this.grpHotel.Controls.Add(this.lblEmail);
            this.grpHotel.Controls.Add(this.txtEmail);
            this.grpHotel.Controls.Add(this.lblTin);
            this.grpHotel.Controls.Add(this.txtTin);
            this.grpHotel.Controls.Add(this.lblHotelNote);

            // 
            // Stay and Billing Defaults
            // 
            this.grpStay.BackColor = System.Drawing.Color.White;
            this.grpStay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpStay.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpStay.Location = new System.Drawing.Point(465, 130);
            this.grpStay.Name = "grpStay";
            this.grpStay.Size = new System.Drawing.Size(415, 350);
            this.grpStay.Text = "Stay and Billing Defaults";

            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckIn.Location = new System.Drawing.Point(15, 40);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Text = "Check-In Time:";

            this.dtpCheckInTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckInTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpCheckInTime.Location = new System.Drawing.Point(195, 37);
            this.dtpCheckInTime.Name = "dtpCheckInTime";
            this.dtpCheckInTime.ShowUpDown = true;
            this.dtpCheckInTime.Size = new System.Drawing.Size(205, 23);

            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckOut.Location = new System.Drawing.Point(15, 76);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Text = "Check-Out Time:";

            this.dtpCheckOutTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckOutTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpCheckOutTime.Location = new System.Drawing.Point(195, 73);
            this.dtpCheckOutTime.Name = "dtpCheckOutTime";
            this.dtpCheckOutTime.ShowUpDown = true;
            this.dtpCheckOutTime.Size = new System.Drawing.Size(205, 23);

            this.lblVat.AutoSize = true;
            this.lblVat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVat.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblVat.Location = new System.Drawing.Point(15, 112);
            this.lblVat.Name = "lblVat";
            this.lblVat.Text = "VAT Rate (%):";

            this.numVatRate.DecimalPlaces = 2;
            this.numVatRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numVatRate.Location = new System.Drawing.Point(195, 109);
            this.numVatRate.Maximum = 100;
            this.numVatRate.Name = "numVatRate";
            this.numVatRate.Size = new System.Drawing.Size(205, 23);
            this.numVatRate.Value = 12;

            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPayment.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPayment.Location = new System.Drawing.Point(15, 148);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Text = "Default Payment Method:";

            this.cmbDefaultPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefaultPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDefaultPayment.Items.AddRange(new object[] {
            "Cash",
            "Credit Card",
            "Debit Card",
            "GCash",
            "Bank Transfer"});
            this.cmbDefaultPayment.Location = new System.Drawing.Point(195, 145);
            this.cmbDefaultPayment.Name = "cmbDefaultPayment";
            this.cmbDefaultPayment.Size = new System.Drawing.Size(205, 23);
            this.cmbDefaultPayment.SelectedIndex = 0;

            this.lblFreeCancel.AutoSize = true;
            this.lblFreeCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFreeCancel.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFreeCancel.Location = new System.Drawing.Point(15, 184);
            this.lblFreeCancel.Name = "lblFreeCancel";
            this.lblFreeCancel.Text = "Free Cancel (days before):";

            this.numFreeCancelDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numFreeCancelDays.Location = new System.Drawing.Point(195, 181);
            this.numFreeCancelDays.Maximum = 30;
            this.numFreeCancelDays.Name = "numFreeCancelDays";
            this.numFreeCancelDays.Size = new System.Drawing.Size(205, 23);
            this.numFreeCancelDays.Value = 2;

            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFooter.Location = new System.Drawing.Point(15, 220);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Text = "Receipt Footer:";

            this.txtReceiptFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReceiptFooter.Location = new System.Drawing.Point(195, 217);
            this.txtReceiptFooter.Name = "txtReceiptFooter";
            this.txtReceiptFooter.Size = new System.Drawing.Size(205, 23);

            this.lblStayNote.AutoSize = false;
            this.lblStayNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStayNote.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblStayNote.Location = new System.Drawing.Point(15, 256);
            this.lblStayNote.Name = "lblStayNote";
            this.lblStayNote.Size = new System.Drawing.Size(385, 40);
            this.lblStayNote.Text = "These defaults are used by the Check-In, Check-Out, Billing, and Reports pages once they read from the database.";

            this.grpStay.Controls.Add(this.lblCheckIn);
            this.grpStay.Controls.Add(this.dtpCheckInTime);
            this.grpStay.Controls.Add(this.lblCheckOut);
            this.grpStay.Controls.Add(this.dtpCheckOutTime);
            this.grpStay.Controls.Add(this.lblVat);
            this.grpStay.Controls.Add(this.numVatRate);
            this.grpStay.Controls.Add(this.lblPayment);
            this.grpStay.Controls.Add(this.cmbDefaultPayment);
            this.grpStay.Controls.Add(this.lblFreeCancel);
            this.grpStay.Controls.Add(this.numFreeCancelDays);
            this.grpStay.Controls.Add(this.lblFooter);
            this.grpStay.Controls.Add(this.txtReceiptFooter);
            this.grpStay.Controls.Add(this.lblStayNote);

            ((System.ComponentModel.ISupportInitialize)(this.numVatRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFreeCancelDays)).EndInit();

            // 
            // Reset Button
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnReset.Location = new System.Drawing.Point(650, 500);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 40);
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // 
            // Save Button
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(760, 500);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Save Settings";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpHotel);
            this.Controls.Add(this.grpStay);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSave);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpHotel.ResumeLayout(false);
            this.grpHotel.PerformLayout();
            this.grpStay.ResumeLayout(false);
            this.grpStay.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpHotel;
        private System.Windows.Forms.Label lblHotelName;
        private System.Windows.Forms.TextBox txtHotelName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTin;
        private System.Windows.Forms.TextBox txtTin;
        private System.Windows.Forms.Label lblHotelNote;

        private System.Windows.Forms.GroupBox grpStay;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckInTime;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOutTime;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.NumericUpDown numVatRate;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.ComboBox cmbDefaultPayment;
        private System.Windows.Forms.Label lblFreeCancel;
        private System.Windows.Forms.NumericUpDown numFreeCancelDays;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.TextBox txtReceiptFooter;
        private System.Windows.Forms.Label lblStayNote;

        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;
    }
}
namespace hotelReservation.Forms
{
    partial class frmPayment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpGuest = new System.Windows.Forms.GroupBox();
            this.lblBookingRef = new System.Windows.Forms.Label();
            this.txtBookingRef = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.grpPayment = new System.Windows.Forms.GroupBox();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.txtTotalCharges = new System.Windows.Forms.TextBox();
            this.lblPaidToDate = new System.Windows.Forms.Label();
            this.txtPaidToDate = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblAmountReceived = new System.Windows.Forms.Label();
            this.txtAmountReceived = new System.Windows.Forms.TextBox();
            this.lblReference = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();
            this.lblNotice = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSaveReceipt = new System.Windows.Forms.Button();
            this.btnRecordPayment = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpGuest.SuspendLayout();
            this.grpPayment.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(760, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Record Payment";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Review the bill, record the payment, then save the receipt";
            // 
            // grpGuest
            // 
            this.grpGuest.BackColor = System.Drawing.Color.White;
            this.grpGuest.Controls.Add(this.lblBookingRef);
            this.grpGuest.Controls.Add(this.txtBookingRef);
            this.grpGuest.Controls.Add(this.lblRoom);
            this.grpGuest.Controls.Add(this.txtRoom);
            this.grpGuest.Controls.Add(this.lblGuestName);
            this.grpGuest.Controls.Add(this.txtGuestName);
            this.grpGuest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpGuest.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpGuest.Location = new System.Drawing.Point(20, 85);
            this.grpGuest.Name = "grpGuest";
            this.grpGuest.Size = new System.Drawing.Size(720, 95);
            this.grpGuest.TabIndex = 1;
            this.grpGuest.TabStop = false;
            this.grpGuest.Text = "Guest";
            // 
            // lblBookingRef
            // 
            this.lblBookingRef.AutoSize = true;
            this.lblBookingRef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBookingRef.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBookingRef.Location = new System.Drawing.Point(20, 35);
            this.lblBookingRef.Name = "lblBookingRef";
            this.lblBookingRef.TabIndex = 0;
            this.lblBookingRef.Text = "Reservation No.:";
            // 
            // txtBookingRef
            // 
            this.txtBookingRef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBookingRef.Location = new System.Drawing.Point(130, 32);
            this.txtBookingRef.Name = "txtBookingRef";
            this.txtBookingRef.ReadOnly = true;
            this.txtBookingRef.Size = new System.Drawing.Size(200, 23);
            this.txtBookingRef.TabIndex = 1;
            this.txtBookingRef.TabStop = false;
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoom.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoom.Location = new System.Drawing.Point(370, 35);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.TabIndex = 2;
            this.lblRoom.Text = "Room:";
            // 
            // txtRoom
            // 
            this.txtRoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoom.Location = new System.Drawing.Point(410, 32);
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.ReadOnly = true;
            this.txtRoom.Size = new System.Drawing.Size(290, 23);
            this.txtRoom.TabIndex = 3;
            this.txtRoom.TabStop = false;
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestName.Location = new System.Drawing.Point(20, 65);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.TabIndex = 4;
            this.lblGuestName.Text = "Guest Name:";
            // 
            // txtGuestName
            // 
            this.txtGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.Location = new System.Drawing.Point(130, 62);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.ReadOnly = true;
            this.txtGuestName.Size = new System.Drawing.Size(570, 23);
            this.txtGuestName.TabIndex = 5;
            this.txtGuestName.TabStop = false;
            // 
            // grpPayment
            // 
            this.grpPayment.BackColor = System.Drawing.Color.White;
            this.grpPayment.Controls.Add(this.lblTotalCharges);
            this.grpPayment.Controls.Add(this.txtTotalCharges);
            this.grpPayment.Controls.Add(this.lblPaidToDate);
            this.grpPayment.Controls.Add(this.txtPaidToDate);
            this.grpPayment.Controls.Add(this.lblBalance);
            this.grpPayment.Controls.Add(this.txtBalance);
            this.grpPayment.Controls.Add(this.lblMethod);
            this.grpPayment.Controls.Add(this.cmbPaymentMethod);
            this.grpPayment.Controls.Add(this.lblAmountReceived);
            this.grpPayment.Controls.Add(this.txtAmountReceived);
            this.grpPayment.Controls.Add(this.lblReference);
            this.grpPayment.Controls.Add(this.txtReference);
            this.grpPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPayment.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpPayment.Location = new System.Drawing.Point(20, 195);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.Size = new System.Drawing.Size(720, 140);
            this.grpPayment.TabIndex = 2;
            this.grpPayment.TabStop = false;
            this.grpPayment.Text = "Payment";
            // 
            // lblTotalCharges
            // 
            this.lblTotalCharges.AutoSize = true;
            this.lblTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalCharges.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblTotalCharges.Location = new System.Drawing.Point(20, 35);
            this.lblTotalCharges.Name = "lblTotalCharges";
            this.lblTotalCharges.TabIndex = 0;
            this.lblTotalCharges.Text = "Total Charges:";
            // 
            // txtTotalCharges
            // 
            this.txtTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalCharges.Location = new System.Drawing.Point(170, 32);
            this.txtTotalCharges.Name = "txtTotalCharges";
            this.txtTotalCharges.ReadOnly = true;
            this.txtTotalCharges.Size = new System.Drawing.Size(200, 23);
            this.txtTotalCharges.TabIndex = 1;
            this.txtTotalCharges.TabStop = false;
            this.txtTotalCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPaidToDate
            // 
            this.lblPaidToDate.AutoSize = true;
            this.lblPaidToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaidToDate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPaidToDate.Location = new System.Drawing.Point(20, 70);
            this.lblPaidToDate.Name = "lblPaidToDate";
            this.lblPaidToDate.TabIndex = 2;
            this.lblPaidToDate.Text = "Paid to Date:";
            // 
            // txtPaidToDate
            // 
            this.txtPaidToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPaidToDate.Location = new System.Drawing.Point(170, 67);
            this.txtPaidToDate.Name = "txtPaidToDate";
            this.txtPaidToDate.ReadOnly = true;
            this.txtPaidToDate.Size = new System.Drawing.Size(200, 23);
            this.txtPaidToDate.TabIndex = 3;
            this.txtPaidToDate.TabStop = false;
            this.txtPaidToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBalance.Location = new System.Drawing.Point(20, 105);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.TabIndex = 4;
            this.lblBalance.Text = "Balance Due:";
            // 
            // txtBalance
            // 
            this.txtBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtBalance.Location = new System.Drawing.Point(170, 102);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Size = new System.Drawing.Size(200, 23);
            this.txtBalance.TabIndex = 5;
            this.txtBalance.TabStop = false;
            this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblMethod.Location = new System.Drawing.Point(370, 35);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.TabIndex = 6;
            this.lblMethod.Text = "Method:";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "GCash",
            "Bank Transfer"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(480, 32);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(200, 23);
            this.cmbPaymentMethod.TabIndex = 7;
            // 
            // lblAmountReceived
            // 
            this.lblAmountReceived.AutoSize = true;
            this.lblAmountReceived.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmountReceived.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblAmountReceived.Location = new System.Drawing.Point(370, 70);
            this.lblAmountReceived.Name = "lblAmountReceived";
            this.lblAmountReceived.TabIndex = 8;
            this.lblAmountReceived.Text = "Amount Received:";
            // 
            // txtAmountReceived
            // 
            this.txtAmountReceived.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountReceived.Location = new System.Drawing.Point(480, 67);
            this.txtAmountReceived.Name = "txtAmountReceived";
            this.txtAmountReceived.Size = new System.Drawing.Size(200, 23);
            this.txtAmountReceived.TabIndex = 9;
            this.txtAmountReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
            this.lblReference.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReference.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblReference.Location = new System.Drawing.Point(370, 105);
            this.lblReference.Name = "lblReference";
            this.lblReference.TabIndex = 10;
            this.lblReference.Text = "Reference No.:";
            // 
            // txtReference
            // 
            this.txtReference.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReference.Location = new System.Drawing.Point(480, 102);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(200, 23);
            this.txtReference.TabIndex = 11;
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = false;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNotice.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblNotice.Location = new System.Drawing.Point(20, 350);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(720, 36);
            this.lblNotice.TabIndex = 3;
            this.lblNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnClose.Location = new System.Drawing.Point(20, 405);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 40);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSaveReceipt
            // 
            this.btnSaveReceipt.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnSaveReceipt.FlatAppearance.BorderSize = 0;
            this.btnSaveReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveReceipt.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnSaveReceipt.Location = new System.Drawing.Point(420, 405);
            this.btnSaveReceipt.Name = "btnSaveReceipt";
            this.btnSaveReceipt.Size = new System.Drawing.Size(140, 40);
            this.btnSaveReceipt.TabIndex = 5;
            this.btnSaveReceipt.Text = "Save Receipt";
            this.btnSaveReceipt.UseVisualStyleBackColor = false;
            this.btnSaveReceipt.Click += new System.EventHandler(this.btnSaveReceipt_Click);
            // 
            // btnRecordPayment
            // 
            this.btnRecordPayment.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnRecordPayment.FlatAppearance.BorderSize = 0;
            this.btnRecordPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRecordPayment.ForeColor = System.Drawing.Color.White;
            this.btnRecordPayment.Location = new System.Drawing.Point(570, 405);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(170, 40);
            this.btnRecordPayment.TabIndex = 6;
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.UseVisualStyleBackColor = false;
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);
            // 
            // frmPayment
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 470);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpGuest);
            this.Controls.Add(this.grpPayment);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveReceipt);
            this.Controls.Add(this.btnRecordPayment);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Record Payment";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpGuest.ResumeLayout(false);
            this.grpGuest.PerformLayout();
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpGuest;
        private System.Windows.Forms.Label lblBookingRef;
        private System.Windows.Forms.TextBox txtBookingRef;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.TextBox txtGuestName;

        private System.Windows.Forms.GroupBox grpPayment;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.TextBox txtTotalCharges;
        private System.Windows.Forms.Label lblPaidToDate;
        private System.Windows.Forms.TextBox txtPaidToDate;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblAmountReceived;
        private System.Windows.Forms.TextBox txtAmountReceived;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TextBox txtReference;

        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSaveReceipt;
        private System.Windows.Forms.Button btnRecordPayment;
    }
}
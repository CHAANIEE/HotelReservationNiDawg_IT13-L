namespace hotelReservation.Forms
{
    partial class frmConfirmcheckout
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
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.txtRoomType = new System.Windows.Forms.TextBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.txtCheckIn = new System.Windows.Forms.TextBox();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.txtCheckOut = new System.Windows.Forms.TextBox();
            this.lblNights = new System.Windows.Forms.Label();
            this.txtNights = new System.Windows.Forms.TextBox();
            this.lblCheckedInAt = new System.Windows.Forms.Label();
            this.txtCheckedInAt = new System.Windows.Forms.TextBox();
            this.grpBill = new System.Windows.Forms.GroupBox();
            this.lblRoomCharges = new System.Windows.Forms.Label();
            this.txtRoomCharges = new System.Windows.Forms.TextBox();
            this.lblExtraCharges = new System.Windows.Forms.Label();
            this.txtExtraCharges = new System.Windows.Forms.TextBox();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.txtTotalCharges = new System.Windows.Forms.TextBox();
            this.lblPaidSoFar = new System.Windows.Forms.Label();
            this.txtPaidSoFar = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.lblNotice = new System.Windows.Forms.Label();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpGuest.SuspendLayout();
            this.grpBill.SuspendLayout();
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
            this.lblTitle.Text = "Guest Check-Out";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Review the bill, collect payment, then check the guest out";
            // 
            // grpGuest
            // 
            this.grpGuest.BackColor = System.Drawing.Color.White;
            this.grpGuest.Controls.Add(this.lblBookingRef);
            this.grpGuest.Controls.Add(this.txtBookingRef);
            this.grpGuest.Controls.Add(this.lblGuestName);
            this.grpGuest.Controls.Add(this.txtGuestName);
            this.grpGuest.Controls.Add(this.lblRoomNo);
            this.grpGuest.Controls.Add(this.txtRoomNo);
            this.grpGuest.Controls.Add(this.lblRoomType);
            this.grpGuest.Controls.Add(this.txtRoomType);
            this.grpGuest.Controls.Add(this.lblCheckIn);
            this.grpGuest.Controls.Add(this.txtCheckIn);
            this.grpGuest.Controls.Add(this.lblCheckOut);
            this.grpGuest.Controls.Add(this.txtCheckOut);
            this.grpGuest.Controls.Add(this.lblNights);
            this.grpGuest.Controls.Add(this.txtNights);
            this.grpGuest.Controls.Add(this.lblCheckedInAt);
            this.grpGuest.Controls.Add(this.txtCheckedInAt);
            this.grpGuest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpGuest.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpGuest.Location = new System.Drawing.Point(20, 85);
            this.grpGuest.Name = "grpGuest";
            this.grpGuest.Size = new System.Drawing.Size(350, 320);
            this.grpGuest.TabIndex = 1;
            this.grpGuest.TabStop = false;
            this.grpGuest.Text = "Guest and Stay";
            // 
            // lblBookingRef
            // 
            this.lblBookingRef.AutoSize = true;
            this.lblBookingRef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBookingRef.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBookingRef.Location = new System.Drawing.Point(20, 35);
            this.lblBookingRef.Name = "lblBookingRef";
            this.lblBookingRef.TabIndex = 0;
            this.lblBookingRef.Text = "Booking Ref:";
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
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestName.Location = new System.Drawing.Point(20, 70);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.TabIndex = 2;
            this.lblGuestName.Text = "Guest Name:";
            // 
            // txtGuestName
            // 
            this.txtGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.Location = new System.Drawing.Point(130, 67);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.ReadOnly = true;
            this.txtGuestName.Size = new System.Drawing.Size(200, 23);
            this.txtGuestName.TabIndex = 3;
            this.txtGuestName.TabStop = false;
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomNo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomNo.Location = new System.Drawing.Point(20, 105);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.TabIndex = 4;
            this.lblRoomNo.Text = "Room No.:";
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomNo.Location = new System.Drawing.Point(130, 102);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.ReadOnly = true;
            this.txtRoomNo.Size = new System.Drawing.Size(200, 23);
            this.txtRoomNo.TabIndex = 5;
            this.txtRoomNo.TabStop = false;
            // 
            // lblRoomType
            // 
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomType.Location = new System.Drawing.Point(20, 140);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.TabIndex = 6;
            this.lblRoomType.Text = "Room Type:";
            // 
            // txtRoomType
            // 
            this.txtRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomType.Location = new System.Drawing.Point(130, 137);
            this.txtRoomType.Name = "txtRoomType";
            this.txtRoomType.ReadOnly = true;
            this.txtRoomType.Size = new System.Drawing.Size(200, 23);
            this.txtRoomType.TabIndex = 7;
            this.txtRoomType.TabStop = false;
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckIn.Location = new System.Drawing.Point(20, 175);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.TabIndex = 8;
            this.lblCheckIn.Text = "Check-In:";
            // 
            // txtCheckIn
            // 
            this.txtCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCheckIn.Location = new System.Drawing.Point(130, 172);
            this.txtCheckIn.Name = "txtCheckIn";
            this.txtCheckIn.ReadOnly = true;
            this.txtCheckIn.Size = new System.Drawing.Size(200, 23);
            this.txtCheckIn.TabIndex = 9;
            this.txtCheckIn.TabStop = false;
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckOut.Location = new System.Drawing.Point(20, 210);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.TabIndex = 10;
            this.lblCheckOut.Text = "Check-Out:";
            // 
            // txtCheckOut
            // 
            this.txtCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCheckOut.Location = new System.Drawing.Point(130, 207);
            this.txtCheckOut.Name = "txtCheckOut";
            this.txtCheckOut.ReadOnly = true;
            this.txtCheckOut.Size = new System.Drawing.Size(200, 23);
            this.txtCheckOut.TabIndex = 11;
            this.txtCheckOut.TabStop = false;
            // 
            // lblNights
            // 
            this.lblNights.AutoSize = true;
            this.lblNights.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNights.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblNights.Location = new System.Drawing.Point(20, 245);
            this.lblNights.Name = "lblNights";
            this.lblNights.TabIndex = 12;
            this.lblNights.Text = "Nights:";
            // 
            // txtNights
            // 
            this.txtNights.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNights.Location = new System.Drawing.Point(130, 242);
            this.txtNights.Name = "txtNights";
            this.txtNights.ReadOnly = true;
            this.txtNights.Size = new System.Drawing.Size(200, 23);
            this.txtNights.TabIndex = 13;
            this.txtNights.TabStop = false;
            // 
            // lblCheckedInAt
            // 
            this.lblCheckedInAt.AutoSize = true;
            this.lblCheckedInAt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckedInAt.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckedInAt.Location = new System.Drawing.Point(20, 280);
            this.lblCheckedInAt.Name = "lblCheckedInAt";
            this.lblCheckedInAt.TabIndex = 14;
            this.lblCheckedInAt.Text = "Checked-In At:";
            // 
            // txtCheckedInAt
            // 
            this.txtCheckedInAt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCheckedInAt.Location = new System.Drawing.Point(130, 277);
            this.txtCheckedInAt.Name = "txtCheckedInAt";
            this.txtCheckedInAt.ReadOnly = true;
            this.txtCheckedInAt.Size = new System.Drawing.Size(200, 23);
            this.txtCheckedInAt.TabIndex = 15;
            this.txtCheckedInAt.TabStop = false;
            // 
            // grpBill
            // 
            this.grpBill.BackColor = System.Drawing.Color.White;
            this.grpBill.Controls.Add(this.lblRoomCharges);
            this.grpBill.Controls.Add(this.txtRoomCharges);
            this.grpBill.Controls.Add(this.lblExtraCharges);
            this.grpBill.Controls.Add(this.txtExtraCharges);
            this.grpBill.Controls.Add(this.lblTotalCharges);
            this.grpBill.Controls.Add(this.txtTotalCharges);
            this.grpBill.Controls.Add(this.lblPaidSoFar);
            this.grpBill.Controls.Add(this.txtPaidSoFar);
            this.grpBill.Controls.Add(this.lblBalance);
            this.grpBill.Controls.Add(this.txtBalance);
            this.grpBill.Controls.Add(this.lblAmountPaid);
            this.grpBill.Controls.Add(this.txtAmountPaid);
            this.grpBill.Controls.Add(this.lblChange);
            this.grpBill.Controls.Add(this.txtChange);
            this.grpBill.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBill.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpBill.Location = new System.Drawing.Point(390, 85);
            this.grpBill.Name = "grpBill";
            this.grpBill.Size = new System.Drawing.Size(350, 320);
            this.grpBill.TabIndex = 2;
            this.grpBill.TabStop = false;
            this.grpBill.Text = "Bill Summary";
            // 
            // lblRoomCharges
            // 
            this.lblRoomCharges.AutoSize = true;
            this.lblRoomCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomCharges.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomCharges.Location = new System.Drawing.Point(20, 35);
            this.lblRoomCharges.Name = "lblRoomCharges";
            this.lblRoomCharges.TabIndex = 0;
            this.lblRoomCharges.Text = "Room Charges:";
            // 
            // txtRoomCharges
            // 
            this.txtRoomCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomCharges.Location = new System.Drawing.Point(130, 32);
            this.txtRoomCharges.Name = "txtRoomCharges";
            this.txtRoomCharges.ReadOnly = true;
            this.txtRoomCharges.Size = new System.Drawing.Size(200, 23);
            this.txtRoomCharges.TabIndex = 1;
            this.txtRoomCharges.TabStop = false;
            this.txtRoomCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblExtraCharges
            // 
            this.lblExtraCharges.AutoSize = true;
            this.lblExtraCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExtraCharges.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblExtraCharges.Location = new System.Drawing.Point(20, 70);
            this.lblExtraCharges.Name = "lblExtraCharges";
            this.lblExtraCharges.TabIndex = 2;
            this.lblExtraCharges.Text = "Extra Charges:";
            // 
            // txtExtraCharges
            // 
            this.txtExtraCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtExtraCharges.Location = new System.Drawing.Point(130, 67);
            this.txtExtraCharges.Name = "txtExtraCharges";
            this.txtExtraCharges.ReadOnly = true;
            this.txtExtraCharges.Size = new System.Drawing.Size(200, 23);
            this.txtExtraCharges.TabIndex = 3;
            this.txtExtraCharges.TabStop = false;
            this.txtExtraCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotalCharges
            // 
            this.lblTotalCharges.AutoSize = true;
            this.lblTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalCharges.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblTotalCharges.Location = new System.Drawing.Point(20, 105);
            this.lblTotalCharges.Name = "lblTotalCharges";
            this.lblTotalCharges.TabIndex = 4;
            this.lblTotalCharges.Text = "Total Charges:";
            // 
            // txtTotalCharges
            // 
            this.txtTotalCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalCharges.Location = new System.Drawing.Point(130, 102);
            this.txtTotalCharges.Name = "txtTotalCharges";
            this.txtTotalCharges.ReadOnly = true;
            this.txtTotalCharges.Size = new System.Drawing.Size(200, 23);
            this.txtTotalCharges.TabIndex = 5;
            this.txtTotalCharges.TabStop = false;
            this.txtTotalCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPaidSoFar
            // 
            this.lblPaidSoFar.AutoSize = true;
            this.lblPaidSoFar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaidSoFar.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPaidSoFar.Location = new System.Drawing.Point(20, 140);
            this.lblPaidSoFar.Name = "lblPaidSoFar";
            this.lblPaidSoFar.TabIndex = 6;
            this.lblPaidSoFar.Text = "Already Paid:";
            // 
            // txtPaidSoFar
            // 
            this.txtPaidSoFar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPaidSoFar.Location = new System.Drawing.Point(130, 137);
            this.txtPaidSoFar.Name = "txtPaidSoFar";
            this.txtPaidSoFar.ReadOnly = true;
            this.txtPaidSoFar.Size = new System.Drawing.Size(200, 23);
            this.txtPaidSoFar.TabIndex = 7;
            this.txtPaidSoFar.TabStop = false;
            this.txtPaidSoFar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBalance.Location = new System.Drawing.Point(20, 175);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.TabIndex = 8;
            this.lblBalance.Text = "Balance Due:";
            // 
            // txtBalance
            // 
            this.txtBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtBalance.Location = new System.Drawing.Point(130, 172);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Size = new System.Drawing.Size(200, 23);
            this.txtBalance.TabIndex = 9;
            this.txtBalance.TabStop = false;
            this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmountPaid.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblAmountPaid.Location = new System.Drawing.Point(20, 220);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.TabIndex = 10;
            this.lblAmountPaid.Text = "Amount Paid:";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountPaid.Location = new System.Drawing.Point(130, 217);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(200, 23);
            this.txtAmountPaid.TabIndex = 11;
            this.txtAmountPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmountPaid.TextChanged += new System.EventHandler(this.txtAmountPaid_TextChanged);
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblChange.Location = new System.Drawing.Point(20, 255);
            this.lblChange.Name = "lblChange";
            this.lblChange.TabIndex = 12;
            this.lblChange.Text = "Change:";
            // 
            // txtChange
            // 
            this.txtChange.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtChange.Location = new System.Drawing.Point(130, 252);
            this.txtChange.Name = "txtChange";
            this.txtChange.ReadOnly = true;
            this.txtChange.Size = new System.Drawing.Size(200, 23);
            this.txtChange.TabIndex = 13;
            this.txtChange.TabStop = false;
            this.txtChange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = false;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNotice.Location = new System.Drawing.Point(20, 418);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(720, 36);
            this.lblNotice.TabIndex = 3;
            this.lblNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnCheckOut.Enabled = false;
            this.btnCheckOut.FlatAppearance.BorderSize = 0;
            this.btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCheckOut.ForeColor = System.Drawing.Color.White;
            this.btnCheckOut.Location = new System.Drawing.Point(490, 465);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(170, 40);
            this.btnCheckOut.TabIndex = 4;
            this.btnCheckOut.Text = "Confirm Check-Out";
            this.btnCheckOut.UseVisualStyleBackColor = false;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnClose.Location = new System.Drawing.Point(670, 465);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(70, 40);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // frmConfirmcheckout
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 525);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpGuest);
            this.Controls.Add(this.grpBill);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfirmcheckout";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Guest Check-Out";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpGuest.ResumeLayout(false);
            this.grpGuest.PerformLayout();
            this.grpBill.ResumeLayout(false);
            this.grpBill.PerformLayout();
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
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.TextBox txtRoomType;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.TextBox txtCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.TextBox txtCheckOut;
        private System.Windows.Forms.Label lblNights;
        private System.Windows.Forms.TextBox txtNights;
        private System.Windows.Forms.Label lblCheckedInAt;
        private System.Windows.Forms.TextBox txtCheckedInAt;

        private System.Windows.Forms.GroupBox grpBill;
        private System.Windows.Forms.Label lblRoomCharges;
        private System.Windows.Forms.TextBox txtRoomCharges;
        private System.Windows.Forms.Label lblExtraCharges;
        private System.Windows.Forms.TextBox txtExtraCharges;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.TextBox txtTotalCharges;
        private System.Windows.Forms.Label lblPaidSoFar;
        private System.Windows.Forms.TextBox txtPaidSoFar;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.TextBox txtChange;

        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnClose;
    }
}
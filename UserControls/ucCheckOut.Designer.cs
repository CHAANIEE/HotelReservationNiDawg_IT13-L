namespace hotelReservation.UserControls
{
    partial class ucCheckOut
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
            this.grpGuest = new System.Windows.Forms.GroupBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.txtRoomType = new System.Windows.Forms.TextBox();
            this.lblCheckInDate = new System.Windows.Forms.Label();
            this.txtCheckInDate = new System.Windows.Forms.TextBox();
            this.lblCheckOutDate = new System.Windows.Forms.Label();
            this.txtCheckOutDate = new System.Windows.Forms.TextBox();
            this.grpBill = new System.Windows.Forms.GroupBox();
            this.lblNights = new System.Windows.Forms.Label();
            this.txtNights = new System.Windows.Forms.TextBox();
            this.lblRoomCharges = new System.Windows.Forms.Label();
            this.txtRoomCharges = new System.Windows.Forms.TextBox();
            this.lblExtraCharges = new System.Windows.Forms.Label();
            this.txtExtraCharges = new System.Windows.Forms.TextBox();
            this.lblTotalDue = new System.Windows.Forms.Label();
            this.txtTotalDue = new System.Windows.Forms.TextBox();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.grpGuest.SuspendLayout();
            this.grpBill.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Location = new System.Drawing.Point(20, 20);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(860, 90);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(236, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Guest Check-Out";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(220)))));
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(251, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Settle the final bill and release the room";
            // 
            // grpSearch
            // 
            this.grpSearch.BackColor = System.Drawing.Color.White;
            this.grpSearch.Controls.Add(this.lblReservationNo);
            this.grpSearch.Controls.Add(this.txtReservationNo);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.grpSearch.Location = new System.Drawing.Point(20, 130);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(860, 100);
            this.grpSearch.TabIndex = 1;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Find Checked-In Guest";
            // 
            // lblReservationNo
            // 
            this.lblReservationNo.AutoSize = true;
            this.lblReservationNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReservationNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblReservationNo.Location = new System.Drawing.Point(25, 45);
            this.lblReservationNo.Name = "lblReservationNo";
            this.lblReservationNo.Size = new System.Drawing.Size(108, 19);
            this.lblReservationNo.TabIndex = 0;
            this.lblReservationNo.Text = "Reservation No.:";
            // 
            // txtReservationNo
            // 
            this.txtReservationNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReservationNo.Location = new System.Drawing.Point(155, 42);
            this.txtReservationNo.Name = "txtReservationNo";
            this.txtReservationNo.Size = new System.Drawing.Size(430, 25);
            this.txtReservationNo.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(65)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(610, 39);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // grpGuest
            // 
            this.grpGuest.BackColor = System.Drawing.Color.White;
            this.grpGuest.Controls.Add(this.lblGuestName);
            this.grpGuest.Controls.Add(this.txtGuestName);
            this.grpGuest.Controls.Add(this.lblRoomNo);
            this.grpGuest.Controls.Add(this.txtRoomNo);
            this.grpGuest.Controls.Add(this.lblRoomType);
            this.grpGuest.Controls.Add(this.txtRoomType);
            this.grpGuest.Controls.Add(this.lblCheckInDate);
            this.grpGuest.Controls.Add(this.txtCheckInDate);
            this.grpGuest.Controls.Add(this.lblCheckOutDate);
            this.grpGuest.Controls.Add(this.txtCheckOutDate);
            this.grpGuest.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpGuest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.grpGuest.Location = new System.Drawing.Point(20, 250);
            this.grpGuest.Name = "grpGuest";
            this.grpGuest.Size = new System.Drawing.Size(420, 255);
            this.grpGuest.TabIndex = 2;
            this.grpGuest.TabStop = false;
            this.grpGuest.Text = "Guest and Stay Details";
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblGuestName.Location = new System.Drawing.Point(20, 45);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(75, 15);
            this.lblGuestName.TabIndex = 0;
            this.lblGuestName.Text = "Guest Name:";
            // 
            // txtGuestName
            // 
            this.txtGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.Location = new System.Drawing.Point(145, 42);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.ReadOnly = true;
            this.txtGuestName.Size = new System.Drawing.Size(245, 23);
            this.txtGuestName.TabIndex = 1;
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblRoomNo.Location = new System.Drawing.Point(20, 85);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(64, 15);
            this.lblRoomNo.TabIndex = 2;
            this.lblRoomNo.Text = "Room No.:";
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomNo.Location = new System.Drawing.Point(145, 82);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.ReadOnly = true;
            this.txtRoomNo.Size = new System.Drawing.Size(245, 23);
            this.txtRoomNo.TabIndex = 3;
            // 
            // lblRoomType
            // 
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblRoomType.Location = new System.Drawing.Point(20, 125);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(70, 15);
            this.lblRoomType.TabIndex = 4;
            this.lblRoomType.Text = "Room Type:";
            // 
            // txtRoomType
            // 
            this.txtRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomType.Location = new System.Drawing.Point(145, 122);
            this.txtRoomType.Name = "txtRoomType";
            this.txtRoomType.ReadOnly = true;
            this.txtRoomType.Size = new System.Drawing.Size(245, 23);
            this.txtRoomType.TabIndex = 5;
            // 
            // lblCheckInDate
            // 
            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckInDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblCheckInDate.Location = new System.Drawing.Point(20, 165);
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Size = new System.Drawing.Size(85, 15);
            this.lblCheckInDate.TabIndex = 6;
            this.lblCheckInDate.Text = "Check-In Date:";
            // 
            // txtCheckInDate
            // 
            this.txtCheckInDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCheckInDate.Location = new System.Drawing.Point(145, 162);
            this.txtCheckInDate.Name = "txtCheckInDate";
            this.txtCheckInDate.ReadOnly = true;
            this.txtCheckInDate.Size = new System.Drawing.Size(245, 23);
            this.txtCheckInDate.TabIndex = 7;
            // 
            // lblCheckOutDate
            // 
            this.lblCheckOutDate.AutoSize = true;
            this.lblCheckOutDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckOutDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblCheckOutDate.Location = new System.Drawing.Point(20, 205);
            this.lblCheckOutDate.Name = "lblCheckOutDate";
            this.lblCheckOutDate.Size = new System.Drawing.Size(95, 15);
            this.lblCheckOutDate.TabIndex = 8;
            this.lblCheckOutDate.Text = "Check-Out Date:";
            // 
            // txtCheckOutDate
            // 
            this.txtCheckOutDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCheckOutDate.Location = new System.Drawing.Point(145, 202);
            this.txtCheckOutDate.Name = "txtCheckOutDate";
            this.txtCheckOutDate.ReadOnly = true;
            this.txtCheckOutDate.Size = new System.Drawing.Size(245, 23);
            this.txtCheckOutDate.TabIndex = 9;
            // 
            // grpBill
            // 
            this.grpBill.BackColor = System.Drawing.Color.White;
            this.grpBill.Controls.Add(this.lblNights);
            this.grpBill.Controls.Add(this.txtNights);
            this.grpBill.Controls.Add(this.lblRoomCharges);
            this.grpBill.Controls.Add(this.txtRoomCharges);
            this.grpBill.Controls.Add(this.lblExtraCharges);
            this.grpBill.Controls.Add(this.txtExtraCharges);
            this.grpBill.Controls.Add(this.lblTotalDue);
            this.grpBill.Controls.Add(this.txtTotalDue);
            this.grpBill.Controls.Add(this.lblAmountPaid);
            this.grpBill.Controls.Add(this.txtAmountPaid);
            this.grpBill.Controls.Add(this.lblBalance);
            this.grpBill.Controls.Add(this.txtBalance);
            this.grpBill.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpBill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.grpBill.Location = new System.Drawing.Point(455, 250);
            this.grpBill.Name = "grpBill";
            this.grpBill.Size = new System.Drawing.Size(425, 255);
            this.grpBill.TabIndex = 3;
            this.grpBill.TabStop = false;
            this.grpBill.Text = "Bill Summary";
            // 
            // lblNights
            // 
            this.lblNights.AutoSize = true;
            this.lblNights.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNights.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblNights.Location = new System.Drawing.Point(20, 40);
            this.lblNights.Name = "lblNights";
            this.lblNights.Size = new System.Drawing.Size(45, 15);
            this.lblNights.TabIndex = 0;
            this.lblNights.Text = "Nights:";
            // 
            // txtNights
            // 
            this.txtNights.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNights.Location = new System.Drawing.Point(145, 37);
            this.txtNights.Name = "txtNights";
            this.txtNights.ReadOnly = true;
            this.txtNights.Size = new System.Drawing.Size(245, 23);
            this.txtNights.TabIndex = 1;
            // 
            // lblRoomCharges
            // 
            this.lblRoomCharges.AutoSize = true;
            this.lblRoomCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomCharges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblRoomCharges.Location = new System.Drawing.Point(20, 75);
            this.lblRoomCharges.Name = "lblRoomCharges";
            this.lblRoomCharges.Size = new System.Drawing.Size(88, 15);
            this.lblRoomCharges.TabIndex = 2;
            this.lblRoomCharges.Text = "Room Charges:";
            // 
            // txtRoomCharges
            // 
            this.txtRoomCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomCharges.Location = new System.Drawing.Point(145, 72);
            this.txtRoomCharges.Name = "txtRoomCharges";
            this.txtRoomCharges.ReadOnly = true;
            this.txtRoomCharges.Size = new System.Drawing.Size(245, 23);
            this.txtRoomCharges.TabIndex = 3;
            // 
            // lblExtraCharges
            // 
            this.lblExtraCharges.AutoSize = true;
            this.lblExtraCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExtraCharges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblExtraCharges.Location = new System.Drawing.Point(20, 110);
            this.lblExtraCharges.Name = "lblExtraCharges";
            this.lblExtraCharges.Size = new System.Drawing.Size(81, 15);
            this.lblExtraCharges.TabIndex = 4;
            this.lblExtraCharges.Text = "Extra Charges:";
            // 
            // txtExtraCharges
            // 
            this.txtExtraCharges.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtExtraCharges.Location = new System.Drawing.Point(145, 107);
            this.txtExtraCharges.Name = "txtExtraCharges";
            this.txtExtraCharges.ReadOnly = true;
            this.txtExtraCharges.Size = new System.Drawing.Size(245, 23);
            this.txtExtraCharges.TabIndex = 5;
            // 
            // lblTotalDue
            // 
            this.lblTotalDue.AutoSize = true;
            this.lblTotalDue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblTotalDue.Location = new System.Drawing.Point(20, 145);
            this.lblTotalDue.Name = "lblTotalDue";
            this.lblTotalDue.Size = new System.Drawing.Size(63, 15);
            this.lblTotalDue.TabIndex = 6;
            this.lblTotalDue.Text = "Total Due:";
            // 
            // txtTotalDue
            // 
            this.txtTotalDue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtTotalDue.Location = new System.Drawing.Point(145, 142);
            this.txtTotalDue.Name = "txtTotalDue";
            this.txtTotalDue.ReadOnly = true;
            this.txtTotalDue.Size = new System.Drawing.Size(245, 23);
            this.txtTotalDue.TabIndex = 7;
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmountPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblAmountPaid.Location = new System.Drawing.Point(20, 180);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(80, 15);
            this.lblAmountPaid.TabIndex = 8;
            this.lblAmountPaid.Text = "Amount Paid:";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountPaid.Location = new System.Drawing.Point(145, 177);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(245, 23);
            this.txtAmountPaid.TabIndex = 9;
            this.txtAmountPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmountPaid.TextChanged += new System.EventHandler(this.txtAmountPaid_TextChanged);
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(50)))));
            this.lblBalance.Location = new System.Drawing.Point(20, 215);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(53, 15);
            this.lblBalance.TabIndex = 10;
            this.lblBalance.Text = "Balance:";
            // 
            // txtBalance
            // 
            this.txtBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtBalance.Location = new System.Drawing.Point(145, 212);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Size = new System.Drawing.Size(245, 23);
            this.txtBalance.TabIndex = 11;
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(65)))));
            this.btnCheckOut.Enabled = false;
            this.btnCheckOut.FlatAppearance.BorderSize = 0;
            this.btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCheckOut.ForeColor = System.Drawing.Color.White;
            this.btnCheckOut.Location = new System.Drawing.Point(600, 530);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(170, 40);
            this.btnCheckOut.TabIndex = 4;
            this.btnCheckOut.Text = "Confirm Check-Out";
            this.btnCheckOut.UseVisualStyleBackColor = false;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(232)))), ((int)(((byte)(224)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.btnClear.Location = new System.Drawing.Point(785, 530);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 40);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // ucCheckOut
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpGuest);
            this.Controls.Add(this.grpBill);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.btnClear);
            this.Name = "ucCheckOut";
            this.Size = new System.Drawing.Size(900, 600);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpGuest.ResumeLayout(false);
            this.grpGuest.PerformLayout();
            this.grpBill.ResumeLayout(false);
            this.grpBill.PerformLayout();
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

        private System.Windows.Forms.GroupBox grpGuest;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.TextBox txtRoomType;
        private System.Windows.Forms.Label lblCheckInDate;
        private System.Windows.Forms.TextBox txtCheckInDate;
        private System.Windows.Forms.Label lblCheckOutDate;
        private System.Windows.Forms.TextBox txtCheckOutDate;

        private System.Windows.Forms.GroupBox grpBill;
        private System.Windows.Forms.Label lblNights;
        private System.Windows.Forms.TextBox txtNights;
        private System.Windows.Forms.Label lblRoomCharges;
        private System.Windows.Forms.TextBox txtRoomCharges;
        private System.Windows.Forms.Label lblExtraCharges;
        private System.Windows.Forms.TextBox txtExtraCharges;
        private System.Windows.Forms.Label lblTotalDue;
        private System.Windows.Forms.TextBox txtTotalDue;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtBalance;

        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnClear;
    }
}
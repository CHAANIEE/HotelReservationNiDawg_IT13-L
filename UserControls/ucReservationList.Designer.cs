namespace hotelReservation.UserControls
{
    partial class ucReservationList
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
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvReservations = new System.Windows.Forms.DataGridView();
            this.clmBooking = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmGuestname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRoomno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCheckin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCheckout = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblBookingNo = new System.Windows.Forms.Label();
            this.txtBookingNo = new System.Windows.Forms.TextBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.cmbRoomNo = new System.Windows.Forms.ComboBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblGuests = new System.Windows.Forms.Label();
            this.numGuests = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSaveReservation = new System.Windows.Forms.Button();

            this.btnCancel = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).BeginInit();
            this.SuspendLayout();

            // 
            // ucReservationList
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucReservationList";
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
            this.lblTitle.Text = "Reservations";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Create, view, edit, and cancel guest bookings";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Reservation Search
            // 
            this.grpSearch.BackColor = System.Drawing.Color.White;
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSearch.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpSearch.Location = new System.Drawing.Point(20, 130);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(560, 80);
            this.grpSearch.Text = "Reservation Search";

            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchBy.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblSearchBy.Location = new System.Drawing.Point(15, 32);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Text = "Search By:";

            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSearchBy.Items.AddRange(new object[] {
            "All",
            "Booking No",
            "Guest Name",
            "Room No",
            "Status"});
            this.cmbSearchBy.Location = new System.Drawing.Point(85, 29);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(130, 23);
            this.cmbSearchBy.SelectedIndex = 0;

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(225, 29);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 23);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(455, 27);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 28);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.grpSearch.Controls.Add(this.lblSearchBy);
            this.grpSearch.Controls.Add(this.cmbSearchBy);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.btnSearch);

            // 
            // Reservation List
            // 
            this.grpList.BackColor = System.Drawing.Color.White;
            this.grpList.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpList.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpList.Location = new System.Drawing.Point(20, 220);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(560, 260);
            this.grpList.Text = "Reservation List";

            this.dgvReservations.AllowUserToAddRows = false;
            this.dgvReservations.AllowUserToDeleteRows = false;
            this.dgvReservations.AllowUserToResizeRows = false;
            this.dgvReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservations.BackgroundColor = System.Drawing.Color.White;
            this.dgvReservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReservations.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReservations.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReservations.ColumnHeadersHeight = 30;
            this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReservations.EnableHeadersVisualStyles = false;
            this.dgvReservations.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvReservations.Location = new System.Drawing.Point(15, 30);
            this.dgvReservations.MultiSelect = false;
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.ReadOnly = true;
            this.dgvReservations.RowHeadersVisible = false;
            this.dgvReservations.RowTemplate.Height = 26;
            this.dgvReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservations.Size = new System.Drawing.Size(530, 215);
            this.dgvReservations.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvReservations.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvReservations.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReservations.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvReservations.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvReservations.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvReservations.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvReservations.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvReservations.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvReservations.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvReservations.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvReservations.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            this.dgvReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmBooking,
            this.clmGuestname,
            this.clmRoomno,
            this.clmCheckin,
            this.clmCheckout,
            this.clmStatus});
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();

            this.clmBooking.FillWeight = 18F;
            this.clmBooking.HeaderText = "Booking No";
            this.clmBooking.Name = "clmBooking";

            this.clmGuestname.FillWeight = 26F;
            this.clmGuestname.HeaderText = "Guest Name";
            this.clmGuestname.Name = "clmGuestname";

            this.clmRoomno.FillWeight = 12F;
            this.clmRoomno.HeaderText = "Room No";
            this.clmRoomno.Name = "clmRoomno";

            this.clmCheckin.FillWeight = 16F;
            this.clmCheckin.HeaderText = "Check In";
            this.clmCheckin.Name = "clmCheckin";

            this.clmCheckout.FillWeight = 16F;
            this.clmCheckout.HeaderText = "Check Out";
            this.clmCheckout.Name = "clmCheckout";

            this.clmStatus.FillWeight = 12F;
            this.clmStatus.HeaderText = "Status";
            this.clmStatus.Name = "clmStatus";

            this.grpList.Controls.Add(this.dgvReservations);

            // 
            // Reservation Details
            // 
            this.grpDetails.BackColor = System.Drawing.Color.White;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpDetails.Location = new System.Drawing.Point(595, 130);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(285, 350);
            this.grpDetails.Text = "Reservation Details";

            this.lblBookingNo.AutoSize = true;
            this.lblBookingNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBookingNo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBookingNo.Location = new System.Drawing.Point(15, 40);
            this.lblBookingNo.Name = "lblBookingNo";
            this.lblBookingNo.Text = "Booking No.:";

            this.txtBookingNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBookingNo.Location = new System.Drawing.Point(115, 37);
            this.txtBookingNo.Name = "txtBookingNo";
            this.txtBookingNo.ReadOnly = true;
            this.txtBookingNo.Size = new System.Drawing.Size(155, 23);

            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestName.Location = new System.Drawing.Point(15, 76);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Text = "Guest Name:";

            this.txtGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.Location = new System.Drawing.Point(115, 73);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(155, 23);

            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomNo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomNo.Location = new System.Drawing.Point(15, 112);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Text = "Room No.:";

            this.cmbRoomNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRoomNo.Items.AddRange(new object[] {
            "101",
            "102",
            "205",
            "206",
            "301",
            "312"});
            this.cmbRoomNo.Location = new System.Drawing.Point(115, 109);
            this.cmbRoomNo.Name = "cmbRoomNo";
            this.cmbRoomNo.Size = new System.Drawing.Size(155, 23);
            this.cmbRoomNo.SelectedIndex = 0;

            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckIn.Location = new System.Drawing.Point(15, 148);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Text = "Check-In:";

            this.dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.Location = new System.Drawing.Point(115, 145);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(155, 23);

            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckOut.Location = new System.Drawing.Point(15, 184);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Text = "Check-Out:";

            this.dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.Location = new System.Drawing.Point(115, 181);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(155, 23);

            this.lblGuests.AutoSize = true;
            this.lblGuests.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuests.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuests.Location = new System.Drawing.Point(15, 220);
            this.lblGuests.Name = "lblGuests";
            this.lblGuests.Text = "No. of Guests:";

            this.numGuests.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numGuests.Location = new System.Drawing.Point(115, 217);
            this.numGuests.Maximum = 10;
            this.numGuests.Minimum = 1;
            this.numGuests.Name = "numGuests";
            this.numGuests.Size = new System.Drawing.Size(155, 23);
            this.numGuests.Value = 1;
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).EndInit();

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblStatus.Location = new System.Drawing.Point(15, 256);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Enabled = false;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.Items.AddRange(new object[] {
            "Confirmed",
            "Checked-In",
            "Checked-Out",
            "Cancelled"});
            this.cmbStatus.Location = new System.Drawing.Point(115, 253);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(155, 23);
            this.cmbStatus.SelectedIndex = 0;

            this.btnSaveReservation.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSaveReservation.FlatAppearance.BorderSize = 0;
            this.btnSaveReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReservation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveReservation.ForeColor = System.Drawing.Color.White;
            this.btnSaveReservation.Location = new System.Drawing.Point(15, 292);
            this.btnSaveReservation.Name = "btnSaveReservation";
            this.btnSaveReservation.Size = new System.Drawing.Size(255, 36);
            this.btnSaveReservation.Text = "Save Reservation";
            this.btnSaveReservation.UseVisualStyleBackColor = false;
            this.btnSaveReservation.Click += new System.EventHandler(this.btnSaveReservation_Click);

            this.grpDetails.Controls.Add(this.lblBookingNo);
            this.grpDetails.Controls.Add(this.txtBookingNo);
            this.grpDetails.Controls.Add(this.lblGuestName);
            this.grpDetails.Controls.Add(this.txtGuestName);
            this.grpDetails.Controls.Add(this.lblRoomNo);
            this.grpDetails.Controls.Add(this.cmbRoomNo);
            this.grpDetails.Controls.Add(this.lblCheckIn);
            this.grpDetails.Controls.Add(this.dtpCheckIn);
            this.grpDetails.Controls.Add(this.lblCheckOut);
            this.grpDetails.Controls.Add(this.dtpCheckOut);
            this.grpDetails.Controls.Add(this.lblGuests);
            this.grpDetails.Controls.Add(this.numGuests);
            this.grpDetails.Controls.Add(this.lblStatus);
            this.grpDetails.Controls.Add(this.cmbStatus);
            this.grpDetails.Controls.Add(this.btnSaveReservation);

            // 
            // Cancel Button
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnCancel.Location = new System.Drawing.Point(450, 500);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // View Button
            // 
            this.btnView.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnView.Location = new System.Drawing.Point(560, 500);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 40);
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);

            // 
            // Edit Button
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnEdit.Location = new System.Drawing.Point(670, 500);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 40);
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // 
            // New Button
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(780, 500);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 40);
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnNew);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvReservations;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBooking;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmGuestname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRoomno;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCheckin;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCheckout;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStatus;

        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblBookingNo;
        private System.Windows.Forms.TextBox txtBookingNo;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.ComboBox cmbRoomNo;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.NumericUpDown numGuests;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSaveReservation;

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnNew;
    }
}
namespace hotelReservation.UserControls
{
    partial class ucRoomList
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

            this.grpRooms = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.clmRoomno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRoomtype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmViewType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBedtype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRate = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.lblViewType = new System.Windows.Forms.Label();
            this.cmbViewType = new System.Windows.Forms.ComboBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.numFloor = new System.Windows.Forms.NumericUpDown();
            this.lblBedType = new System.Windows.Forms.Label();
            this.cmbBedType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.btnSaveRoom = new System.Windows.Forms.Button();

            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).BeginInit();
            this.SuspendLayout();

            // 
            // ucRoomList
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucRoomList";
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
            this.lblTitle.Text = "Room Management";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Add, edit, and monitor room types, rates, and status";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Room List
            // 
            this.grpRooms.BackColor = System.Drawing.Color.White;
            this.grpRooms.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpRooms.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpRooms.Location = new System.Drawing.Point(20, 130);
            this.grpRooms.Name = "grpRooms";
            this.grpRooms.Size = new System.Drawing.Size(560, 350);
            this.grpRooms.Text = "Room List";

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblSearch.Location = new System.Drawing.Point(15, 36);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Search:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(70, 33);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblStatusFilter.Location = new System.Drawing.Point(325, 36);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Text = "Status:";

            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All",
            "Available",
            "Reserved",
            "Occupied",
            "Cleaning",
            "Maintenance"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(380, 33);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(165, 23);
            this.cmbStatusFilter.SelectedIndex = 0;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);

            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.AllowUserToResizeRows = false;
            this.dgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRooms.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRooms.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRooms.ColumnHeadersHeight = 30;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRooms.EnableHeadersVisualStyles = false;
            this.dgvRooms.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvRooms.Location = new System.Drawing.Point(15, 70);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.RowTemplate.Height = 26;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(530, 265);
            this.dgvRooms.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvRooms.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRooms.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRooms.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvRooms.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRooms.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRooms.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRooms.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvRooms.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvRooms.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvRooms.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRooms.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            this.dgvRooms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmRoomno,
            this.clmRoomtype,
            this.clmViewType,
            this.clmFloor,
            this.clmBedtype,
            this.clmStatus,
            this.clmRate});
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();

            this.clmRoomno.FillWeight = 16F;
            this.clmRoomno.HeaderText = "Room No.";
            this.clmRoomno.Name = "clmRoomno";

            this.clmRoomtype.FillWeight = 20F;
            this.clmRoomtype.HeaderText = "Room Type";
            this.clmRoomtype.Name = "clmRoomtype";

            this.clmViewType.FillWeight = 18F;
            this.clmViewType.HeaderText = "View";
            this.clmViewType.Name = "clmViewType";

            this.clmFloor.FillWeight = 12F;
            this.clmFloor.HeaderText = "Floor";
            this.clmFloor.Name = "clmFloor";

            this.clmBedtype.FillWeight = 18F;
            this.clmBedtype.HeaderText = "Bed Type";
            this.clmBedtype.Name = "clmBedtype";

            this.clmStatus.FillWeight = 18F;
            this.clmStatus.HeaderText = "Status";
            this.clmStatus.Name = "clmStatus";

            this.clmRate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmRate.FillWeight = 16F;
            this.clmRate.HeaderText = "Rate";
            this.clmRate.Name = "clmRate";

            this.grpRooms.Controls.Add(this.lblSearch);
            this.grpRooms.Controls.Add(this.txtSearch);
            this.grpRooms.Controls.Add(this.lblStatusFilter);
            this.grpRooms.Controls.Add(this.cmbStatusFilter);
            this.grpRooms.Controls.Add(this.dgvRooms);

            // 
            // Room Details
            // 
            this.grpDetails.BackColor = System.Drawing.Color.White;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpDetails.Location = new System.Drawing.Point(595, 130);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(285, 350);
            this.grpDetails.Text = "Room Details";

            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomNo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomNo.Location = new System.Drawing.Point(15, 40);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Text = "Room No.:";

            this.txtRoomNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomNo.Location = new System.Drawing.Point(115, 37);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.Size = new System.Drawing.Size(155, 23);

            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomType.Location = new System.Drawing.Point(15, 76);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Text = "Room Type:";

            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRoomType.Location = new System.Drawing.Point(115, 73);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(155, 23);

            this.lblFloor.AutoSize = true;
            this.lblFloor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFloor.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFloor.Location = new System.Drawing.Point(15, 112);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Text = "Floor:";

            this.numFloor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numFloor.Location = new System.Drawing.Point(115, 109);
            this.numFloor.Maximum = 10;
            this.numFloor.Minimum = 1;
            this.numFloor.Name = "numFloor";
            this.numFloor.Size = new System.Drawing.Size(155, 23);
            this.numFloor.Value = 1;
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).EndInit();

            this.lblBedType.AutoSize = true;
            this.lblBedType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBedType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBedType.Location = new System.Drawing.Point(15, 148);
            this.lblBedType.Name = "lblBedType";
            this.lblBedType.Text = "Bed Type:";

            this.cmbBedType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBedType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBedType.Location = new System.Drawing.Point(115, 145);
            this.cmbBedType.Name = "cmbBedType";
            this.cmbBedType.Size = new System.Drawing.Size(155, 23);

            this.lblViewType.AutoSize = true;
            this.lblViewType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblViewType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblViewType.Location = new System.Drawing.Point(15, 184);
            this.lblViewType.Name = "lblViewType";
            this.lblViewType.Text = "View Type:";

            this.cmbViewType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViewType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbViewType.Location = new System.Drawing.Point(115, 181);
            this.cmbViewType.Name = "cmbViewType";
            this.cmbViewType.Size = new System.Drawing.Size(155, 23);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblStatus.Location = new System.Drawing.Point(15, 220);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.Location = new System.Drawing.Point(115, 217);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(155, 23);

            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRate.Location = new System.Drawing.Point(15, 256);
            this.lblRate.Name = "lblRate";
            this.lblRate.Text = "Rate per Night:";

            this.txtRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRate.Location = new System.Drawing.Point(115, 253);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(155, 23);

            this.btnSaveRoom.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSaveRoom.FlatAppearance.BorderSize = 0;
            this.btnSaveRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRoom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveRoom.ForeColor = System.Drawing.Color.White;
            this.btnSaveRoom.Location = new System.Drawing.Point(15, 292);
            this.btnSaveRoom.Name = "btnSaveRoom";
            this.btnSaveRoom.Size = new System.Drawing.Size(255, 36);
            this.btnSaveRoom.Text = "Save Room";
            this.btnSaveRoom.UseVisualStyleBackColor = false;
            this.btnSaveRoom.Click += new System.EventHandler(this.btnSaveRoom_Click);

            this.grpDetails.Controls.Add(this.lblRoomNo);
            this.grpDetails.Controls.Add(this.txtRoomNo);
            this.grpDetails.Controls.Add(this.lblRoomType);
            this.grpDetails.Controls.Add(this.cmbRoomType);
            this.grpDetails.Controls.Add(this.lblViewType);
            this.grpDetails.Controls.Add(this.cmbViewType);
            this.grpDetails.Controls.Add(this.lblFloor);
            this.grpDetails.Controls.Add(this.numFloor);
            this.grpDetails.Controls.Add(this.lblBedType);
            this.grpDetails.Controls.Add(this.cmbBedType);
            this.grpDetails.Controls.Add(this.lblStatus);
            this.grpDetails.Controls.Add(this.cmbStatus);
            this.grpDetails.Controls.Add(this.lblRate);
            this.grpDetails.Controls.Add(this.txtRate);
            this.grpDetails.Controls.Add(this.btnSaveRoom);

            // 
            // Refresh Button
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnRefresh.Location = new System.Drawing.Point(450, 500);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 40);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // Delete Button
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnDelete.Location = new System.Drawing.Point(560, 500);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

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
            // Add Button
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(780, 500);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 40);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpRooms);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpRooms.ResumeLayout(false);
            this.grpRooms.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpRooms;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRoomno;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRoomtype;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmViewType;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBedtype;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRate;

        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.Label lblViewType;
        private System.Windows.Forms.ComboBox cmbViewType;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.NumericUpDown numFloor;
        private System.Windows.Forms.Label lblBedType;
        private System.Windows.Forms.ComboBox cmbBedType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.Button btnSaveRoom;

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
    }
}
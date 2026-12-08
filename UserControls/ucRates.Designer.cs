namespace hotelReservation.UserControls
{
    partial class ucRates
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

            this.grpRates = new System.Windows.Forms.GroupBox();
            this.lblFilterType = new System.Windows.Forms.Label();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.clmRoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmWeekendRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmExtraFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmEffectiveFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.lblBaseRate = new System.Windows.Forms.Label();
            this.txtBaseRate = new System.Windows.Forms.TextBox();
            this.lblWeekendRate = new System.Windows.Forms.Label();
            this.txtWeekendRate = new System.Windows.Forms.TextBox();
            this.lblExtraFee = new System.Windows.Forms.Label();
            this.txtExtraFee = new System.Windows.Forms.TextBox();
            this.lblEffectiveFrom = new System.Windows.Forms.Label();
            this.dtpEffective = new System.Windows.Forms.DateTimePicker();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSaveRate = new System.Windows.Forms.Button();

            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            // 
            // ucRates
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucRates";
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
            this.lblTitle.Text = "Rates";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Set room type prices, weekend rates, and extra guest fees";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Rate Schedule
            // 
            this.grpRates.BackColor = System.Drawing.Color.White;
            this.grpRates.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpRates.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpRates.Location = new System.Drawing.Point(20, 130);
            this.grpRates.Name = "grpRates";
            this.grpRates.Size = new System.Drawing.Size(560, 350);
            this.grpRates.Text = "Rate Schedule";

            this.lblFilterType.AutoSize = true;
            this.lblFilterType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilterType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFilterType.Location = new System.Drawing.Point(15, 36);
            this.lblFilterType.Name = "lblFilterType";
            this.lblFilterType.Text = "Room Type:";

            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFilterType.Items.AddRange(new object[] {
            "All",
            "Standard",
            "Deluxe",
            "Family",
            "Suite"});
            this.cmbFilterType.Location = new System.Drawing.Point(95, 33);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(150, 23);
            this.cmbFilterType.SelectedIndex = 0;
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.cmbFilterType_SelectedIndexChanged);

            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.White;
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRates.ColumnHeadersHeight = 30;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvRates.Location = new System.Drawing.Point(15, 70);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowTemplate.Height = 26;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(530, 265);
            this.dgvRates.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvRates.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRates.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvRates.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRates.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRates.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRates.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvRates.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvRates.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvRates.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRates.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmRoomType,
            this.clmBaseRate,
            this.clmWeekendRate,
            this.clmExtraFee,
            this.clmEffectiveFrom,
            this.clmStatus});
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();

            this.clmRoomType.FillWeight = 18F;
            this.clmRoomType.HeaderText = "Room Type";
            this.clmRoomType.Name = "clmRoomType";

            this.clmBaseRate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmBaseRate.FillWeight = 16F;
            this.clmBaseRate.HeaderText = "Base Rate";
            this.clmBaseRate.Name = "clmBaseRate";

            this.clmWeekendRate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmWeekendRate.FillWeight = 16F;
            this.clmWeekendRate.HeaderText = "Weekend Rate";
            this.clmWeekendRate.Name = "clmWeekendRate";

            this.clmExtraFee.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmExtraFee.FillWeight = 16F;
            this.clmExtraFee.HeaderText = "Extra Guest Fee";
            this.clmExtraFee.Name = "clmExtraFee";

            this.clmEffectiveFrom.FillWeight = 18F;
            this.clmEffectiveFrom.HeaderText = "Effective From";
            this.clmEffectiveFrom.Name = "clmEffectiveFrom";

            this.clmStatus.FillWeight = 16F;
            this.clmStatus.HeaderText = "Status";
            this.clmStatus.Name = "clmStatus";

            this.grpRates.Controls.Add(this.lblFilterType);
            this.grpRates.Controls.Add(this.cmbFilterType);
            this.grpRates.Controls.Add(this.dgvRates);

            // 
            // Rate Details
            // 
            this.grpDetails.BackColor = System.Drawing.Color.White;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpDetails.Location = new System.Drawing.Point(595, 130);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(285, 350);
            this.grpDetails.Text = "Rate Details";

            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomType.Location = new System.Drawing.Point(15, 40);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Text = "Room Type:";

            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRoomType.Items.AddRange(new object[] {
            "Standard",
            "Deluxe",
            "Family",
            "Suite"});
            this.cmbRoomType.Location = new System.Drawing.Point(115, 37);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(155, 23);
            this.cmbRoomType.SelectedIndex = 0;

            this.lblBaseRate.AutoSize = true;
            this.lblBaseRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBaseRate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblBaseRate.Location = new System.Drawing.Point(15, 76);
            this.lblBaseRate.Name = "lblBaseRate";
            this.lblBaseRate.Text = "Base Rate:";

            this.txtBaseRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBaseRate.Location = new System.Drawing.Point(115, 73);
            this.txtBaseRate.Name = "txtBaseRate";
            this.txtBaseRate.Size = new System.Drawing.Size(155, 23);
            this.txtBaseRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.lblWeekendRate.AutoSize = true;
            this.lblWeekendRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWeekendRate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblWeekendRate.Location = new System.Drawing.Point(15, 112);
            this.lblWeekendRate.Name = "lblWeekendRate";
            this.lblWeekendRate.Text = "Weekend Rate:";

            this.txtWeekendRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWeekendRate.Location = new System.Drawing.Point(115, 109);
            this.txtWeekendRate.Name = "txtWeekendRate";
            this.txtWeekendRate.Size = new System.Drawing.Size(155, 23);
            this.txtWeekendRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.lblExtraFee.AutoSize = true;
            this.lblExtraFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExtraFee.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblExtraFee.Location = new System.Drawing.Point(15, 148);
            this.lblExtraFee.Name = "lblExtraFee";
            this.lblExtraFee.Text = "Extra Guest Fee:";

            this.txtExtraFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtExtraFee.Location = new System.Drawing.Point(115, 145);
            this.txtExtraFee.Name = "txtExtraFee";
            this.txtExtraFee.Size = new System.Drawing.Size(155, 23);
            this.txtExtraFee.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.lblEffectiveFrom.AutoSize = true;
            this.lblEffectiveFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEffectiveFrom.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblEffectiveFrom.Location = new System.Drawing.Point(15, 184);
            this.lblEffectiveFrom.Name = "lblEffectiveFrom";
            this.lblEffectiveFrom.Text = "Effective From:";

            this.dtpEffective.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpEffective.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEffective.Location = new System.Drawing.Point(115, 181);
            this.dtpEffective.Name = "dtpEffective";
            this.dtpEffective.Size = new System.Drawing.Size(155, 23);

            this.lblNote.AutoSize = false;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblNote.Location = new System.Drawing.Point(15, 222);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(255, 50);
            this.lblNote.Text = "Rates are per room, per night. The weekend rate applies to Friday and Saturday nights. The extra guest fee is charged per extra guest, per night.";

            this.btnSaveRate.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSaveRate.FlatAppearance.BorderSize = 0;
            this.btnSaveRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveRate.ForeColor = System.Drawing.Color.White;
            this.btnSaveRate.Location = new System.Drawing.Point(15, 280);
            this.btnSaveRate.Name = "btnSaveRate";
            this.btnSaveRate.Size = new System.Drawing.Size(255, 36);
            this.btnSaveRate.Text = "Save Rate";
            this.btnSaveRate.UseVisualStyleBackColor = false;
            this.btnSaveRate.Click += new System.EventHandler(this.btnSaveRate_Click);

            this.grpDetails.Controls.Add(this.lblRoomType);
            this.grpDetails.Controls.Add(this.cmbRoomType);
            this.grpDetails.Controls.Add(this.lblBaseRate);
            this.grpDetails.Controls.Add(this.txtBaseRate);
            this.grpDetails.Controls.Add(this.lblWeekendRate);
            this.grpDetails.Controls.Add(this.txtWeekendRate);
            this.grpDetails.Controls.Add(this.lblExtraFee);
            this.grpDetails.Controls.Add(this.txtExtraFee);
            this.grpDetails.Controls.Add(this.lblEffectiveFrom);
            this.grpDetails.Controls.Add(this.dtpEffective);
            this.grpDetails.Controls.Add(this.lblNote);
            this.grpDetails.Controls.Add(this.btnSaveRate);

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
            this.Controls.Add(this.grpRates);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpRates.ResumeLayout(false);
            this.grpRates.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpRates;
        private System.Windows.Forms.Label lblFilterType;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmWeekendRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmExtraFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmEffectiveFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStatus;

        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.Label lblBaseRate;
        private System.Windows.Forms.TextBox txtBaseRate;
        private System.Windows.Forms.Label lblWeekendRate;
        private System.Windows.Forms.TextBox txtWeekendRate;
        private System.Windows.Forms.Label lblExtraFee;
        private System.Windows.Forms.TextBox txtExtraFee;
        private System.Windows.Forms.Label lblEffectiveFrom;
        private System.Windows.Forms.DateTimePicker dtpEffective;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSaveRate;

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
    }
}
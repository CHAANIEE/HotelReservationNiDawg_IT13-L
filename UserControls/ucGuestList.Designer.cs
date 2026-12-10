namespace hotelReservation.UserControls
{
    partial class ucGuestList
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

            this.grpGuests = new System.Windows.Forms.GroupBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvGuests = new System.Windows.Forms.DataGridView();
            this.clmGuestId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmIdType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmGuestType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmTotalStays = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblGuestId = new System.Windows.Forms.Label();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblNationality = new System.Windows.Forms.Label();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.lblIdType = new System.Windows.Forms.Label();
            this.cmbIdType = new System.Windows.Forms.ComboBox();
            this.lblIdNumber = new System.Windows.Forms.Label();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.lblGuestType = new System.Windows.Forms.Label();
            this.cmbGuestType = new System.Windows.Forms.ComboBox();
            this.lblCorporate = new System.Windows.Forms.Label();
            this.cmbCorporate = new System.Windows.Forms.ComboBox();
            this.lblTotalStays = new System.Windows.Forms.Label();
            this.txtTotalStays = new System.Windows.Forms.TextBox();
            this.btnSaveGuest = new System.Windows.Forms.Button();

            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpGuests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuests)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            // 
            // ucGuestList
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucGuestList";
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
            this.lblTitle.Text = "Guest Management";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Register guests, update contact and ID details, and view stay history";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Guest List
            // 
            this.grpGuests.BackColor = System.Drawing.Color.White;
            this.grpGuests.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpGuests.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpGuests.Location = new System.Drawing.Point(20, 130);
            this.grpGuests.Name = "grpGuests";
            this.grpGuests.Size = new System.Drawing.Size(560, 350);
            this.grpGuests.Text = "Guest List";

            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchBy.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblSearchBy.Location = new System.Drawing.Point(15, 36);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Text = "Search By:";

            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSearchBy.Items.AddRange(new object[] {
            "All",
            "Guest ID",
            "Name",
            "Phone",
            "Email"});
            this.cmbSearchBy.Location = new System.Drawing.Point(90, 33);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(120, 23);
            this.cmbSearchBy.SelectedIndex = 0;
            this.cmbSearchBy.SelectedIndexChanged += new System.EventHandler(this.cmbSearchBy_SelectedIndexChanged);

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(220, 33);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(325, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.dgvGuests.AllowUserToAddRows = false;
            this.dgvGuests.AllowUserToDeleteRows = false;
            this.dgvGuests.AllowUserToResizeRows = false;
            this.dgvGuests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGuests.BackgroundColor = System.Drawing.Color.White;
            this.dgvGuests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGuests.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGuests.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGuests.ColumnHeadersHeight = 30;
            this.dgvGuests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGuests.EnableHeadersVisualStyles = false;
            this.dgvGuests.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvGuests.Location = new System.Drawing.Point(15, 70);
            this.dgvGuests.MultiSelect = false;
            this.dgvGuests.Name = "dgvGuests";
            this.dgvGuests.ReadOnly = true;
            this.dgvGuests.RowHeadersVisible = false;
            this.dgvGuests.RowTemplate.Height = 26;
            this.dgvGuests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGuests.Size = new System.Drawing.Size(530, 265);
            this.dgvGuests.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvGuests.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvGuests.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvGuests.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvGuests.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvGuests.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvGuests.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvGuests.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvGuests.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvGuests.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvGuests.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvGuests.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            this.dgvGuests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmGuestId,
            this.clmFullName,
            this.clmPhone,
            this.clmEmail,
            this.clmIdType,
            this.clmGuestType,
            this.clmTotalStays});
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuests)).EndInit();

            this.clmGuestId.FillWeight = 12F;
            this.clmGuestId.HeaderText = "Guest ID";
            this.clmGuestId.Name = "clmGuestId";

            this.clmFullName.FillWeight = 24F;
            this.clmFullName.HeaderText = "Full Name";
            this.clmFullName.Name = "clmFullName";

            this.clmPhone.FillWeight = 17F;
            this.clmPhone.HeaderText = "Phone";
            this.clmPhone.Name = "clmPhone";

            this.clmEmail.FillWeight = 22F;
            this.clmEmail.HeaderText = "Email";
            this.clmEmail.Name = "clmEmail";

            this.clmIdType.FillWeight = 15F;
            this.clmIdType.HeaderText = "ID Type";
            this.clmIdType.Name = "clmIdType";

            this.clmGuestType.FillWeight = 18F;
            this.clmGuestType.HeaderText = "Guest Type";
            this.clmGuestType.Name = "clmGuestType";

            this.clmTotalStays.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmTotalStays.FillWeight = 10F;
            this.clmTotalStays.HeaderText = "Total Stays";
            this.clmTotalStays.Name = "clmTotalStays";

            this.grpGuests.Controls.Add(this.lblSearchBy);
            this.grpGuests.Controls.Add(this.cmbSearchBy);
            this.grpGuests.Controls.Add(this.txtSearch);
            this.grpGuests.Controls.Add(this.dgvGuests);

            // 
            // Guest Details
            // 
            this.grpDetails.BackColor = System.Drawing.Color.White;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpDetails.Location = new System.Drawing.Point(595, 130);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(285, 430);
            this.grpDetails.Text = "Guest Details";

            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestId.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestId.Location = new System.Drawing.Point(15, 40);
            this.lblGuestId.Name = "lblGuestId";
            this.lblGuestId.Text = "Guest ID:";

            this.txtGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestId.Location = new System.Drawing.Point(115, 37);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.ReadOnly = true;
            this.txtGuestId.Size = new System.Drawing.Size(155, 23);

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFullName.Location = new System.Drawing.Point(15, 62);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "Full Name:";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFullName.Location = new System.Drawing.Point(115, 59);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(155, 23);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPhone.Location = new System.Drawing.Point(15, 88);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone:";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(115, 85);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(155, 23);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblEmail.Location = new System.Drawing.Point(15, 114);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email:";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(115, 111);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(155, 23);

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblAddress.Location = new System.Drawing.Point(15, 140);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address:";

            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(115, 137);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(155, 42);

            this.lblNationality.AutoSize = true;
            this.lblNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNationality.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblNationality.Location = new System.Drawing.Point(15, 188);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Text = "Nationality:";

            this.txtNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNationality.Location = new System.Drawing.Point(115, 185);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(155, 23);

            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblDateOfBirth.Location = new System.Drawing.Point(15, 214);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Text = "Date of Birth:";

            this.dtpDateOfBirth.Checked = false;
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(115, 211);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.ShowCheckBox = true;
            this.dtpDateOfBirth.Size = new System.Drawing.Size(155, 23);

            this.lblIdType.AutoSize = true;
            this.lblIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblIdType.Location = new System.Drawing.Point(15, 240);
            this.lblIdType.Name = "lblIdType";
            this.lblIdType.Text = "ID Type:";

            this.cmbIdType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbIdType.Items.AddRange(new object[] {
            "Passport",
            "Driver's License",
            "UMID",
            "PhilSys ID",
            "Other"});
            this.cmbIdType.Location = new System.Drawing.Point(115, 237);
            this.cmbIdType.Name = "cmbIdType";
            this.cmbIdType.Size = new System.Drawing.Size(155, 23);

            this.lblIdNumber.AutoSize = true;
            this.lblIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdNumber.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblIdNumber.Location = new System.Drawing.Point(15, 266);
            this.lblIdNumber.Name = "lblIdNumber";
            this.lblIdNumber.Text = "ID Number:";

            this.txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIdNumber.Location = new System.Drawing.Point(115, 263);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(155, 23);

            this.lblTotalStays.AutoSize = true;
            this.lblTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalStays.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestType.AutoSize = true;
            this.lblGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestType.Location = new System.Drawing.Point(15, 292);
            this.lblGuestType.Name = "lblGuestType";
            this.lblGuestType.Text = "Guest Type:";

            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbGuestType.Location = new System.Drawing.Point(115, 289);
            this.cmbGuestType.Name = "cmbGuestType";
            this.cmbGuestType.Size = new System.Drawing.Size(155, 23);

            this.lblCorporate.AutoSize = true;
            this.lblCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCorporate.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCorporate.Location = new System.Drawing.Point(15, 318);
            this.lblCorporate.Name = "lblCorporate";
            this.lblCorporate.Text = "Corporate:";

            this.cmbCorporate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCorporate.Location = new System.Drawing.Point(115, 315);
            this.cmbCorporate.Name = "cmbCorporate";
            this.cmbCorporate.Size = new System.Drawing.Size(155, 23);

            this.lblTotalStays.Location = new System.Drawing.Point(15, 344);
            this.lblTotalStays.Name = "lblTotalStays";
            this.lblTotalStays.Text = "Total Stays:";

            this.txtTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalStays.Location = new System.Drawing.Point(115, 341);
            this.txtTotalStays.Name = "txtTotalStays";
            this.txtTotalStays.ReadOnly = true;
            this.txtTotalStays.Size = new System.Drawing.Size(155, 23);

            this.btnSaveGuest.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSaveGuest.FlatAppearance.BorderSize = 0;
            this.btnSaveGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGuest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveGuest.ForeColor = System.Drawing.Color.White;
            this.btnSaveGuest.Location = new System.Drawing.Point(15, 380);
            this.btnSaveGuest.Name = "btnSaveGuest";
            this.btnSaveGuest.Size = new System.Drawing.Size(255, 36);
            this.btnSaveGuest.Text = "Save Guest";
            this.btnSaveGuest.UseVisualStyleBackColor = false;
            this.btnSaveGuest.Click += new System.EventHandler(this.btnSaveGuest_Click);

            this.grpDetails.Controls.Add(this.lblGuestId);
            this.grpDetails.Controls.Add(this.txtGuestId);
            this.grpDetails.Controls.Add(this.lblFullName);
            this.grpDetails.Controls.Add(this.txtFullName);
            this.grpDetails.Controls.Add(this.lblPhone);
            this.grpDetails.Controls.Add(this.txtPhone);
            this.grpDetails.Controls.Add(this.lblEmail);
            this.grpDetails.Controls.Add(this.txtEmail);
            this.grpDetails.Controls.Add(this.lblAddress);
            this.grpDetails.Controls.Add(this.txtAddress);
            this.grpDetails.Controls.Add(this.lblNationality);
            this.grpDetails.Controls.Add(this.txtNationality);
            this.grpDetails.Controls.Add(this.lblDateOfBirth);
            this.grpDetails.Controls.Add(this.dtpDateOfBirth);
            this.grpDetails.Controls.Add(this.lblIdType);
            this.grpDetails.Controls.Add(this.cmbIdType);
            this.grpDetails.Controls.Add(this.lblIdNumber);
            this.grpDetails.Controls.Add(this.txtIdNumber);
            this.grpDetails.Controls.Add(this.lblGuestType);
            this.grpDetails.Controls.Add(this.cmbGuestType);
            this.grpDetails.Controls.Add(this.lblCorporate);
            this.grpDetails.Controls.Add(this.cmbCorporate);
            this.grpDetails.Controls.Add(this.lblTotalStays);
            this.grpDetails.Controls.Add(this.txtTotalStays);
            this.grpDetails.Controls.Add(this.btnSaveGuest);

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
            this.Controls.Add(this.grpGuests);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpGuests.ResumeLayout(false);
            this.grpGuests.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpGuests;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvGuests;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmGuestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmIdType;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmGuestType;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotalStays;

        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.Label lblIdType;
        private System.Windows.Forms.ComboBox cmbIdType;
        private System.Windows.Forms.Label lblIdNumber;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.Label lblGuestType;
        private System.Windows.Forms.ComboBox cmbGuestType;
        private System.Windows.Forms.Label lblCorporate;
        private System.Windows.Forms.ComboBox cmbCorporate;
        private System.Windows.Forms.Label lblTotalStays;
        private System.Windows.Forms.TextBox txtTotalStays;
        private System.Windows.Forms.Button btnSaveGuest;

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
    }
}
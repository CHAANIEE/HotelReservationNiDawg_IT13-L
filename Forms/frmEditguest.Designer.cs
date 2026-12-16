namespace hotelReservation.Forms
{
    partial class frmEditguest
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblGuestId = new System.Windows.Forms.Label();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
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
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSaveGuest = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(480, 70);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(21, 9);
            this.lblTitle.Text = "Edit Guest";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 225);
            this.lblSubtitle.Location = new System.Drawing.Point(23, 43);
            this.lblSubtitle.Text = "Update this guest’s contact and ID details";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.lblGuestId);
            this.grpDetails.Controls.Add(this.txtGuestId);
            this.grpDetails.Controls.Add(this.lblFirstName);
            this.grpDetails.Controls.Add(this.txtFirstName);
            this.grpDetails.Controls.Add(this.lblMiddleName);
            this.grpDetails.Controls.Add(this.txtMiddleName);
            this.grpDetails.Controls.Add(this.lblLastName);
            this.grpDetails.Controls.Add(this.txtLastName);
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
            this.grpDetails.Controls.Add(this.lblHint);
            this.grpDetails.BackColor = System.Drawing.Color.White;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpDetails.Location = new System.Drawing.Point(20, 86);
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Guest Details";
            this.grpDetails.Size = new System.Drawing.Size(440, 494);
            this.grpDetails.Name = "grpDetails";
            // 
            // lblGuestId
            // 
            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestId.Location = new System.Drawing.Point(20, 33);
            this.lblGuestId.Text = "Guest ID:";
            this.lblGuestId.Name = "lblGuestId";
            // 
            // txtGuestId
            // 
            this.txtGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestId.Location = new System.Drawing.Point(130, 30);
            this.txtGuestId.Size = new System.Drawing.Size(290, 23);
            this.txtGuestId.TabIndex = 0;
            this.txtGuestId.ReadOnly = true;
            this.txtGuestId.TabStop = false;
            this.txtGuestId.Name = "txtGuestId";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFirstName.Location = new System.Drawing.Point(20, 62);
            this.lblFirstName.Text = "First Name:";
            this.lblFirstName.Name = "lblFirstName";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFirstName.Location = new System.Drawing.Point(130, 59);
            this.txtFirstName.Size = new System.Drawing.Size(290, 23);
            this.txtFirstName.TabIndex = 1;
            this.txtFirstName.Name = "txtFirstName";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMiddleName.Location = new System.Drawing.Point(20, 91);
            this.lblMiddleName.Text = "Middle Name:";
            this.lblMiddleName.Name = "lblMiddleName";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMiddleName.Location = new System.Drawing.Point(130, 88);
            this.txtMiddleName.Size = new System.Drawing.Size(290, 23);
            this.txtMiddleName.TabIndex = 2;
            this.txtMiddleName.Name = "txtMiddleName";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLastName.Location = new System.Drawing.Point(20, 120);
            this.lblLastName.Text = "Last Name:";
            this.lblLastName.Name = "lblLastName";
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLastName.Location = new System.Drawing.Point(130, 117);
            this.txtLastName.Size = new System.Drawing.Size(290, 23);
            this.txtLastName.TabIndex = 3;
            this.txtLastName.Name = "txtLastName";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.Location = new System.Drawing.Point(20, 149);
            this.lblPhone.Text = "Phone:";
            this.lblPhone.Name = "lblPhone";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(130, 146);
            this.txtPhone.Size = new System.Drawing.Size(290, 23);
            this.txtPhone.TabIndex = 4;
            this.txtPhone.Name = "txtPhone";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.Location = new System.Drawing.Point(20, 178);
            this.lblEmail.Text = "Email:";
            this.lblEmail.Name = "lblEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(130, 175);
            this.txtEmail.Size = new System.Drawing.Size(290, 23);
            this.txtEmail.TabIndex = 5;
            this.txtEmail.Name = "txtEmail";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.Location = new System.Drawing.Point(20, 207);
            this.lblAddress.Text = "Address:";
            this.lblAddress.Name = "lblAddress";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(130, 204);
            this.txtAddress.Size = new System.Drawing.Size(290, 47);
            this.txtAddress.TabIndex = 6;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            // 
            // lblNationality
            // 
            this.lblNationality.AutoSize = true;
            this.lblNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNationality.Location = new System.Drawing.Point(20, 260);
            this.lblNationality.Text = "Nationality:";
            this.lblNationality.Name = "lblNationality";
            // 
            // txtNationality
            // 
            this.txtNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNationality.Location = new System.Drawing.Point(130, 257);
            this.txtNationality.Size = new System.Drawing.Size(290, 23);
            this.txtNationality.TabIndex = 7;
            this.txtNationality.Name = "txtNationality";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateOfBirth.Location = new System.Drawing.Point(20, 289);
            this.lblDateOfBirth.Text = "Date of Birth:";
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfBirth.Location = new System.Drawing.Point(130, 286);
            this.dtpDateOfBirth.Size = new System.Drawing.Size(290, 23);
            this.dtpDateOfBirth.TabIndex = 8;
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.ShowCheckBox = true;
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            // 
            // lblIdType
            // 
            this.lblIdType.AutoSize = true;
            this.lblIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdType.Location = new System.Drawing.Point(20, 318);
            this.lblIdType.Text = "ID Type:";
            this.lblIdType.Name = "lblIdType";
            // 
            // cmbIdType
            // 
            this.cmbIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbIdType.Location = new System.Drawing.Point(130, 315);
            this.cmbIdType.Size = new System.Drawing.Size(290, 23);
            this.cmbIdType.TabIndex = 9;
            this.cmbIdType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdType.Name = "cmbIdType";
            // 
            // lblIdNumber
            // 
            this.lblIdNumber.AutoSize = true;
            this.lblIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdNumber.Location = new System.Drawing.Point(20, 347);
            this.lblIdNumber.Text = "ID Number:";
            this.lblIdNumber.Name = "lblIdNumber";
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIdNumber.Location = new System.Drawing.Point(130, 344);
            this.txtIdNumber.Size = new System.Drawing.Size(290, 23);
            this.txtIdNumber.TabIndex = 10;
            this.txtIdNumber.Name = "txtIdNumber";
            // 
            // lblGuestType
            // 
            this.lblGuestType.AutoSize = true;
            this.lblGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestType.Location = new System.Drawing.Point(20, 376);
            this.lblGuestType.Text = "Guest Type:";
            this.lblGuestType.Name = "lblGuestType";
            // 
            // cmbGuestType
            // 
            this.cmbGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbGuestType.Location = new System.Drawing.Point(130, 373);
            this.cmbGuestType.Size = new System.Drawing.Size(290, 23);
            this.cmbGuestType.TabIndex = 11;
            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGuestType.Name = "cmbGuestType";
            // 
            // lblCorporate
            // 
            this.lblCorporate.AutoSize = true;
            this.lblCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCorporate.Location = new System.Drawing.Point(20, 405);
            this.lblCorporate.Text = "Corporate:";
            this.lblCorporate.Name = "lblCorporate";
            // 
            // cmbCorporate
            // 
            this.cmbCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCorporate.Location = new System.Drawing.Point(130, 402);
            this.cmbCorporate.Size = new System.Drawing.Size(290, 23);
            this.cmbCorporate.TabIndex = 12;
            this.cmbCorporate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorporate.Name = "cmbCorporate";
            // 
            // lblTotalStays
            // 
            this.lblTotalStays.AutoSize = true;
            this.lblTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalStays.Location = new System.Drawing.Point(20, 434);
            this.lblTotalStays.Text = "Total Stays:";
            this.lblTotalStays.Name = "lblTotalStays";
            // 
            // txtTotalStays
            // 
            this.txtTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalStays.Location = new System.Drawing.Point(130, 431);
            this.txtTotalStays.Size = new System.Drawing.Size(290, 23);
            this.txtTotalStays.TabIndex = 13;
            this.txtTotalStays.ReadOnly = true;
            this.txtTotalStays.TabStop = false;
            this.txtTotalStays.Name = "txtTotalStays";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(20, 461);
            this.lblHint.Text = "First name, last name, phone, and ID number are required.";
            this.lblHint.Name = "lblHint";
            // 
            // btnSaveGuest
            // 
            this.btnSaveGuest.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSaveGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGuest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveGuest.Location = new System.Drawing.Point(330, 596);
            this.btnSaveGuest.Size = new System.Drawing.Size(130, 40);
            this.btnSaveGuest.TabIndex = 1;
            this.btnSaveGuest.Text = "Save Changes";
            this.btnSaveGuest.UseVisualStyleBackColor = false;
            this.btnSaveGuest.ForeColor = System.Drawing.Color.White;
            this.btnSaveGuest.FlatAppearance.BorderSize = 0;
            this.btnSaveGuest.Name = "btnSaveGuest";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(218, 596);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            // 
            // frmEditguest
            // 
            this.AcceptButton = this.btnSaveGuest;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 652);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnSaveGuest);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEditguest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Guest";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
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
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnSaveGuest;
        private System.Windows.Forms.Button btnCancel;
    }
}
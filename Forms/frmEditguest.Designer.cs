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
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDetails
            // 
            this.grpDetails.BackColor = System.Drawing.Color.White;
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
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(50)))));
            this.grpDetails.Location = new System.Drawing.Point(12, 12);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(285, 430);
            this.grpDetails.TabIndex = 0;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Guest Details";
            // 
            // lblGuestId
            // 
            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestId.Location = new System.Drawing.Point(15, 35);
            this.lblGuestId.Name = "lblGuestId";
            this.lblGuestId.Size = new System.Drawing.Size(54, 15);
            this.lblGuestId.TabIndex = 0;
            this.lblGuestId.Text = "Guest ID:";
            // 
            // txtGuestId
            // 
            this.txtGuestId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestId.Location = new System.Drawing.Point(115, 32);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.ReadOnly = true;
            this.txtGuestId.Size = new System.Drawing.Size(155, 23);
            this.txtGuestId.TabIndex = 1;
            this.txtGuestId.TabStop = false;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFullName.Location = new System.Drawing.Point(15, 61);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(64, 15);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFullName.Location = new System.Drawing.Point(115, 58);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(155, 23);
            this.txtFullName.TabIndex = 1;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.Location = new System.Drawing.Point(15, 87);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(44, 15);
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(115, 84);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(155, 23);
            this.txtPhone.TabIndex = 2;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.Location = new System.Drawing.Point(15, 113);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(115, 110);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(155, 23);
            this.txtEmail.TabIndex = 3;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.Location = new System.Drawing.Point(15, 139);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(52, 15);
            this.lblAddress.TabIndex = 5;
            this.lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(115, 136);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(155, 44);
            this.txtAddress.TabIndex = 4;
            // 
            // lblNationality
            // 
            this.lblNationality.AutoSize = true;
            this.lblNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNationality.Location = new System.Drawing.Point(15, 189);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(68, 15);
            this.lblNationality.TabIndex = 6;
            this.lblNationality.Text = "Nationality:";
            // 
            // txtNationality
            // 
            this.txtNationality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNationality.Location = new System.Drawing.Point(115, 186);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(155, 23);
            this.txtNationality.TabIndex = 5;
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateOfBirth.Location = new System.Drawing.Point(15, 215);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(76, 15);
            this.lblDateOfBirth.TabIndex = 7;
            this.lblDateOfBirth.Text = "Date of Birth:";
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(115, 212);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.ShowCheckBox = true;
            this.dtpDateOfBirth.Size = new System.Drawing.Size(155, 23);
            this.dtpDateOfBirth.TabIndex = 6;
            // 
            // lblIdType
            // 
            this.lblIdType.AutoSize = true;
            this.lblIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdType.Location = new System.Drawing.Point(15, 241);
            this.lblIdType.Name = "lblIdType";
            this.lblIdType.Size = new System.Drawing.Size(49, 15);
            this.lblIdType.TabIndex = 8;
            this.lblIdType.Text = "ID Type:";
            // 
            // cmbIdType
            // 
            this.cmbIdType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbIdType.Location = new System.Drawing.Point(115, 238);
            this.cmbIdType.Name = "cmbIdType";
            this.cmbIdType.Size = new System.Drawing.Size(155, 23);
            this.cmbIdType.TabIndex = 7;
            // 
            // lblIdNumber
            // 
            this.lblIdNumber.AutoSize = true;
            this.lblIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdNumber.Location = new System.Drawing.Point(15, 267);
            this.lblIdNumber.Name = "lblIdNumber";
            this.lblIdNumber.Size = new System.Drawing.Size(68, 15);
            this.lblIdNumber.TabIndex = 9;
            this.lblIdNumber.Text = "ID Number:";
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIdNumber.Location = new System.Drawing.Point(115, 264);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(155, 23);
            this.txtIdNumber.TabIndex = 8;
            // 
            // lblGuestType
            // 
            this.lblGuestType.AutoSize = true;
            this.lblGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestType.Location = new System.Drawing.Point(15, 293);
            this.lblGuestType.Name = "lblGuestType";
            this.lblGuestType.Size = new System.Drawing.Size(68, 15);
            this.lblGuestType.TabIndex = 10;
            this.lblGuestType.Text = "Guest Type:";
            // 
            // cmbGuestType
            // 
            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGuestType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbGuestType.Location = new System.Drawing.Point(115, 290);
            this.cmbGuestType.Name = "cmbGuestType";
            this.cmbGuestType.Size = new System.Drawing.Size(155, 23);
            this.cmbGuestType.TabIndex = 9;
            // 
            // lblCorporate
            // 
            this.lblCorporate.AutoSize = true;
            this.lblCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCorporate.Location = new System.Drawing.Point(15, 319);
            this.lblCorporate.Name = "lblCorporate";
            this.lblCorporate.Size = new System.Drawing.Size(63, 15);
            this.lblCorporate.TabIndex = 11;
            this.lblCorporate.Text = "Corporate:";
            // 
            // cmbCorporate
            // 
            this.cmbCorporate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCorporate.Location = new System.Drawing.Point(115, 316);
            this.cmbCorporate.Name = "cmbCorporate";
            this.cmbCorporate.Size = new System.Drawing.Size(155, 23);
            this.cmbCorporate.TabIndex = 10;
            // 
            // lblTotalStays
            // 
            this.lblTotalStays.AutoSize = true;
            this.lblTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalStays.Location = new System.Drawing.Point(15, 345);
            this.lblTotalStays.Name = "lblTotalStays";
            this.lblTotalStays.Size = new System.Drawing.Size(66, 15);
            this.lblTotalStays.TabIndex = 12;
            this.lblTotalStays.Text = "Total Stays:";
            // 
            // txtTotalStays
            // 
            this.txtTotalStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTotalStays.Location = new System.Drawing.Point(115, 342);
            this.txtTotalStays.Name = "txtTotalStays";
            this.txtTotalStays.ReadOnly = true;
            this.txtTotalStays.Size = new System.Drawing.Size(155, 23);
            this.txtTotalStays.TabIndex = 13;
            this.txtTotalStays.TabStop = false;
            // 
            // btnSaveGuest
            // 
            this.btnSaveGuest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(65)))));
            this.btnSaveGuest.FlatAppearance.BorderSize = 0;
            this.btnSaveGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGuest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveGuest.ForeColor = System.Drawing.Color.White;
            this.btnSaveGuest.Location = new System.Drawing.Point(15, 378);
            this.btnSaveGuest.Name = "btnSaveGuest";
            this.btnSaveGuest.Size = new System.Drawing.Size(255, 36);
            this.btnSaveGuest.TabIndex = 11;
            this.btnSaveGuest.Text = "Confirm";
            this.btnSaveGuest.UseVisualStyleBackColor = false;
            // 
            // frmEditguest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(309, 454);
            this.Controls.Add(this.grpDetails);
            this.Name = "frmEditguest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Guest";
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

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
    }
}
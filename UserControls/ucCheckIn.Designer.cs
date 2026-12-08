
namespace hotelReservation.UserControls
{
    partial class ucCheckIn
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

            this.grpReservation = new System.Windows.Forms.GroupBox();
            this.lblReservationNo = new System.Windows.Forms.Label();
            this.txtReservationNo = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.grpGuest = new System.Windows.Forms.GroupBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblGuestCount = new System.Windows.Forms.Label();
            this.numGuests = new System.Windows.Forms.NumericUpDown();

            this.grpRoom = new System.Windows.Forms.GroupBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.txtRoomType = new System.Windows.Forms.TextBox();
            this.lblCheckInDate = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();

            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpReservation.SuspendLayout();
            this.grpGuest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).BeginInit();
            this.grpRoom.SuspendLayout();
            this.SuspendLayout();

            // 
            // ucCheckIn
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucCheckIn";
            this.Size = new System.Drawing.Size(900, 600);

            // 
            // Header
            // 
            this.pnlHeader.BackColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.pnlHeader.Location = new System.Drawing.Point(20, 20);
            this.pnlHeader.Size = new System.Drawing.Size(860, 90);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font =
                new System.Drawing.Font("Segoe UI", 21F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Text = "Guest Check-In";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor =
                System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Text =
                "Register guest arrival and assign room";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Reservation Search
            // 
            this.grpReservation.BackColor = System.Drawing.Color.White;
            this.grpReservation.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpReservation.Font =
                new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.grpReservation.Location =
                new System.Drawing.Point(20, 130);
            this.grpReservation.Size = new System.Drawing.Size(860, 100);
            this.grpReservation.Text = "Reservation Search";

            this.lblReservationNo.AutoSize = true;
            this.lblReservationNo.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblReservationNo.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblReservationNo.Location =
                new System.Drawing.Point(25, 45);
            this.lblReservationNo.Text = "Reservation No.:";

            this.txtReservationNo.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.txtReservationNo.Location =
                new System.Drawing.Point(155, 42);
            this.txtReservationNo.Size =
                new System.Drawing.Size(430, 25);

            this.btnSearch.BackColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnSearch.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Font =
                new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Bold);
            this.btnSearch.Location =
                new System.Drawing.Point(610, 39);
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;

            this.grpReservation.Controls.Add(this.lblReservationNo);
            this.grpReservation.Controls.Add(this.txtReservationNo);
            this.grpReservation.Controls.Add(this.btnSearch);

            // 
            // Guest Information
            // 
            this.grpGuest.BackColor = System.Drawing.Color.White;
            this.grpGuest.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpGuest.Font =
                new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.grpGuest.Location =
                new System.Drawing.Point(20, 250);
            this.grpGuest.Size = new System.Drawing.Size(420, 255);
            this.grpGuest.Text = "Guest Information";

            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestName.Location =
                new System.Drawing.Point(20, 45);
            this.lblGuestName.Text = "Guest Name:";

            this.txtGuestName.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.Location =
                new System.Drawing.Point(135, 42);
            this.txtGuestName.Size =
                new System.Drawing.Size(250, 23);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPhone.Location =
                new System.Drawing.Point(20, 90);
            this.lblPhone.Text = "Phone:";

            this.txtPhone.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location =
                new System.Drawing.Point(135, 87);
            this.txtPhone.Size =
                new System.Drawing.Size(250, 23);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblEmail.Location =
                new System.Drawing.Point(20, 135);
            this.lblEmail.Text = "Email:";

            this.txtEmail.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location =
                new System.Drawing.Point(135, 132);
            this.txtEmail.Size =
                new System.Drawing.Size(250, 23);

            this.lblGuestCount.AutoSize = true;
            this.lblGuestCount.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestCount.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblGuestCount.Location =
                new System.Drawing.Point(20, 180);
            this.lblGuestCount.Text = "No. of Guests:";

            this.numGuests.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.numGuests.Location =
                new System.Drawing.Point(135, 177);
            this.numGuests.Size =
                new System.Drawing.Size(100, 23);
            this.numGuests.Minimum = 1;
            this.numGuests.Maximum = 20;
            this.numGuests.Value = 1;

            this.grpGuest.Controls.Add(this.lblGuestName);
            this.grpGuest.Controls.Add(this.txtGuestName);
            this.grpGuest.Controls.Add(this.lblPhone);
            this.grpGuest.Controls.Add(this.txtPhone);
            this.grpGuest.Controls.Add(this.lblEmail);
            this.grpGuest.Controls.Add(this.txtEmail);
            this.grpGuest.Controls.Add(this.lblGuestCount);
            this.grpGuest.Controls.Add(this.numGuests);

            // 
            // Room and Check-In Details
            // 
            this.grpRoom.BackColor = System.Drawing.Color.White;
            this.grpRoom.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpRoom.Font =
                new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.grpRoom.Location =
                new System.Drawing.Point(455, 250);
            this.grpRoom.Size = new System.Drawing.Size(425, 255);
            this.grpRoom.Text = "Room and Check-In Details";

            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomNo.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomNo.Location =
                new System.Drawing.Point(20, 45);
            this.lblRoomNo.Text = "Room No.:";

            this.txtRoomNo.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomNo.Location =
                new System.Drawing.Point(145, 42);
            this.txtRoomNo.Size =
                new System.Drawing.Size(245, 23);
            this.txtRoomNo.ReadOnly = true;

            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblRoomType.Location =
                new System.Drawing.Point(20, 90);
            this.lblRoomType.Text = "Room Type:";

            this.txtRoomType.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomType.Location =
                new System.Drawing.Point(145, 87);
            this.txtRoomType.Size =
                new System.Drawing.Size(245, 23);
            this.txtRoomType.ReadOnly = true;

            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckInDate.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblCheckInDate.Location =
                new System.Drawing.Point(20, 135);
            this.lblCheckInDate.Text = "Check-In Date:";

            this.dtpCheckIn.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckIn.Location =
                new System.Drawing.Point(145, 132);
            this.dtpCheckIn.Size =
                new System.Drawing.Size(245, 23);
            this.dtpCheckIn.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor =
                System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblStatus.Location =
                new System.Drawing.Point(20, 180);
            this.lblStatus.Text = "Status:";

            this.cmbStatus.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.Location =
                new System.Drawing.Point(145, 177);
            this.cmbStatus.Size =
                new System.Drawing.Size(245, 23);
            this.cmbStatus.Items.AddRange(new object[] {
                "Pending Check-In",
                "Checked-In"
            });
            this.cmbStatus.SelectedIndex = 0;

            this.grpRoom.Controls.Add(this.lblRoomNo);
            this.grpRoom.Controls.Add(this.txtRoomNo);
            this.grpRoom.Controls.Add(this.lblRoomType);
            this.grpRoom.Controls.Add(this.txtRoomType);
            this.grpRoom.Controls.Add(this.lblCheckInDate);
            this.grpRoom.Controls.Add(this.dtpCheckIn);
            this.grpRoom.Controls.Add(this.lblStatus);
            this.grpRoom.Controls.Add(this.cmbStatus);

            // 
            // Confirm Check-In Button
            // 
            this.btnConfirm.BackColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnConfirm.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnConfirm.Location =
                new System.Drawing.Point(600, 530);
            this.btnConfirm.Size =
                new System.Drawing.Size(170, 40);
            this.btnConfirm.Text = "Confirm Check-In";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click +=
                new System.EventHandler(this.btnConfirm_Click);

            // 
            // Clear Button
            // 
            this.btnClear.BackColor =
                System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnClear.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnClear.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnClear.Location =
                new System.Drawing.Point(785, 530);
            this.btnClear.Size =
                new System.Drawing.Size(95, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click +=
                new System.EventHandler(this.btnClear_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpReservation);
            this.Controls.Add(this.grpGuest);
            this.Controls.Add(this.grpRoom);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnClear);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpReservation.ResumeLayout(false);
            this.grpReservation.PerformLayout();
            this.grpGuest.ResumeLayout(false);
            this.grpGuest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).EndInit();
            this.grpRoom.ResumeLayout(false);
            this.grpRoom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpReservation;
        private System.Windows.Forms.Label lblReservationNo;
        private System.Windows.Forms.TextBox txtReservationNo;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.GroupBox grpGuest;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGuestCount;
        private System.Windows.Forms.NumericUpDown numGuests;

        private System.Windows.Forms.GroupBox grpRoom;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.TextBox txtRoomType;
        private System.Windows.Forms.Label lblCheckInDate;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;

        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnClear;
    }
}

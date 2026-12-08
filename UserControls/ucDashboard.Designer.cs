
namespace hotelReservation.UserControls
{
    partial class ucDashboard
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblRevenue1 = new System.Windows.Forms.Label();
            this.lblRevenue2 = new System.Windows.Forms.Label();
            this.lblActivity1 = new System.Windows.Forms.Label();
            this.lblActivity2 = new System.Windows.Forms.Label();
            this.lblActivity3 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // 
            // Dashboard Background
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Size = new System.Drawing.Size(900, 600);
            this.Name = "ucDashboard";

            // 
            // pictureBox1 - Header
            // 
            this.pictureBox1.BackColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.pictureBox1.Location = new System.Drawing.Point(20, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(860, 110);
            this.pictureBox1.TabStop = false;

            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Font =
                new System.Drawing.Font("Segoe UI", 22F,
                System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location =
                new System.Drawing.Point(40, 42);
            this.lblWelcome.Size =
                new System.Drawing.Size(700, 40);
            this.lblWelcome.Text = "Welcome to Lumina Hotel";

            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.lblSubtitle.ForeColor =
                System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location =
                new System.Drawing.Point(43, 85);
            this.lblSubtitle.Size =
                new System.Drawing.Size(700, 25);
            this.lblSubtitle.Text =
                "Hotel Reservation and Management System";

            // 
            // label2 - Total Rooms
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.ForeColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.label2.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(20, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 100);
            this.label2.Text = "TOTAL ROOMS\r\n\r\n100";
            this.label2.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label1 - Available
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.ForeColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.label1.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(195, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 100);
            this.label1.Text = "AVAILABLE\r\n\r\n72";
            this.label1.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label3 - Occupied
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.ForeColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.label3.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(370, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 100);
            this.label3.Text = "OCCUPIED\r\n\r\n28";
            this.label3.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label4 - Maintenance
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.ForeColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.label4.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(545, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(160, 100);
            this.label4.Text = "MAINTENANCE\r\n\r\n4";
            this.label4.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label6 - Occupancy
            // 
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.ForeColor =
                System.Drawing.Color.FromArgb(203, 162, 88);
            this.label6.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(720, 155);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(160, 100);
            this.label6.Text = "OCCUPANCY\r\n\r\n78%";
            this.label6.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // groupBox1 - Revenue Overview
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.groupBox1.Font =
                new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(20, 280);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 275);
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Revenue Overview";

            // 
            // lblRevenue1
            // 
            this.lblRevenue1.Location =
                new System.Drawing.Point(25, 65);
            this.lblRevenue1.Size =
                new System.Drawing.Size(350, 50);
            this.lblRevenue1.Font =
                new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblRevenue1.ForeColor =
                System.Drawing.Color.FromArgb(0, 98, 65);
            this.lblRevenue1.Text =
                "Today's Revenue\r\n₱25,000.00";

            // 
            // lblRevenue2
            // 
            this.lblRevenue2.Location =
                new System.Drawing.Point(25, 140);
            this.lblRevenue2.Size =
                new System.Drawing.Size(350, 50);
            this.lblRevenue2.Font =
                new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblRevenue2.ForeColor =
                System.Drawing.Color.FromArgb(203, 162, 88);
            this.lblRevenue2.Text =
                "Monthly Revenue\r\n₱450,000.00";

            // 
            // groupBox2 - Recent Activities
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.ForeColor =
                System.Drawing.Color.FromArgb(30, 57, 50);
            this.groupBox2.Font =
                new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(455, 280);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(425, 275);
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Recent Activities";

            // 
            // Activity Labels
            // 
            this.lblActivity1.Location =
                new System.Drawing.Point(20, 55);
            this.lblActivity1.Size =
                new System.Drawing.Size(380, 35);
            this.lblActivity1.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblActivity1.Text =
                "New Reservation - Room 101";

            this.lblActivity2.Location =
                new System.Drawing.Point(20, 105);
            this.lblActivity2.Size =
                new System.Drawing.Size(380, 35);
            this.lblActivity2.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblActivity2.Text =
                "Guest Check-in - Room 205";

            this.lblActivity3.Location =
                new System.Drawing.Point(20, 155);
            this.lblActivity3.Size =
                new System.Drawing.Size(380, 35);
            this.lblActivity3.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblActivity3.Text =
                "Payment Received - ₱5,000";

            // Add labels to groupboxes
            this.groupBox1.Controls.Add(this.lblRevenue1);
            this.groupBox1.Controls.Add(this.lblRevenue2);

            this.groupBox2.Controls.Add(this.lblActivity1);
            this.groupBox2.Controls.Add(this.lblActivity2);
            this.groupBox2.Controls.Add(this.lblActivity3);

            // Add controls to dashboard
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);

            ((System.ComponentModel.ISupportInitialize)
                (this.pictureBox1)).EndInit();

            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblRevenue1;
        private System.Windows.Forms.Label lblRevenue2;
        private System.Windows.Forms.Label lblActivity1;
        private System.Windows.Forms.Label lblActivity2;
        private System.Windows.Forms.Label lblActivity3;
    }
}

using hotelReservation.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void LoadControl(UserControl control)
        {
            control.Dock = DockStyle.Fill;
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(control);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadControl(new ucDashboard());
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucDashboard());
        }

        private void reservationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucReservationList());
        }

        private void checkinCheckoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucCheckIn());
        }

        private void checkOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucCheckOut());
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucRoomList());
        }

        private void guestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucGuestList());
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucReports());
        }

        private void billingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucBilling());
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadControl(new ucSettings());
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
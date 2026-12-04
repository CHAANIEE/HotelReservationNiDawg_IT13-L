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

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucDashboard dashboard = new ucDashboard();
            pnlMain.Controls.Clear();
            dashboard.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(dashboard);
        }

        private void reservationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucReservationList reservations = new ucReservationList();
            pnlMain.Controls.Clear();
            reservations.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(reservations);
        }

        private void checkinCheckoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucCheckInOut checkInOut = new ucCheckInOut();
            pnlMain.Controls.Clear();
            checkInOut.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(checkInOut);
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucRoomList rooms = new ucRoomList();
            pnlMain.Controls.Clear();
            rooms.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(rooms);
        }

        private void guestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucGuestList guests = new ucGuestList();
            pnlMain.Controls.Clear();
            guests.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(guests);
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucReports reports = new ucReports();
            pnlMain.Controls.Clear();
            reports.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(reports);
        }
    }
}

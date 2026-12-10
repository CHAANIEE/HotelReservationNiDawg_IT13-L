using hotelReservation.Helpers;
using hotelReservation.UserControls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmMain : Form
    {
        private readonly Color sidebarColor = Color.FromArgb(30, 57, 50);
        private readonly Color activeColor = Color.FromArgb(0, 112, 74);
        private Button activeButton;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                Close();
                return;
            }

            lblUser.Text = "User: " + Session.CurrentUser.FullName;

            btnUsers.Visible = Session.IsAdmin;   // admin only

            UpdateClock();
            tmrClock.Start();
            OpenPage(btnDashboard, new ucDashboard());
        }

        private void OpenPage(Button button, UserControl control)
        {
            HighlightButton(button);
            lblTitle.Text = button.Text;
            LoadControl(control);
        }

        private void HighlightButton(Button button)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = sidebarColor;
                activeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 98, 65);
            }

            activeButton = button;
            activeButton.BackColor = activeColor;
            activeButton.FlatAppearance.MouseOverBackColor = activeColor;
        }

        private void LoadControl(UserControl control)
        {
            control.Dock = DockStyle.Fill;
            control.BackColor = pnlMain.BackColor;

            // Dispose the old page so it does not stay in memory.
            while (pnlMain.Controls.Count > 0)
            {
                pnlMain.Controls[0].Dispose();
            }

            pnlMain.Controls.Add(control);
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy  hh:mm:ss tt");
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var dashboard = new ucDashboard();
            dashboard.NavigationRequested += DashboardNavigationRequested;
            OpenPage(btnDashboard, dashboard);
        }

        private void DashboardNavigationRequested(string destination)
        {
            switch (destination)
            {
                case "Reservations":
                    OpenPage(btnReservations, new ucReservationList());
                    break;
                case "Rooms":
                    OpenPage(btnRooms, new ucRoomList());
                    break;
                case "Guests":
                    OpenPage(btnGuests, new ucGuestList());
                    break;
            }
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            OpenPage(btnRooms, new ucRoomList());
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            OpenPage(btnReservations, new ucReservationList());
        }

        private void btnGuests_Click(object sender, EventArgs e)
        {
            OpenPage(btnGuests, new ucGuestList());
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            OpenPage(btnCheckIn, new ucCheckIn());
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            OpenPage(btnCheckOut, new ucCheckOut());
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            OpenPage(btnBilling, new ucBilling());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenPage(btnReports, new ucReports());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenPage(btnSettings, new ucSettings());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Administrator access is required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenPage(btnUsers, new ucUsers());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Logout();
                Close();   // goes back to the login form
            }
        }
    }
}
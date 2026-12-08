using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hotelReservation.UserControls
{
    public partial class ucCheckIn : UserControl
    {
        public ucCheckIn()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationNo.Text))
            {
                MessageBox.Show(
                    "Please enter a reservation number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Reservation search is ready. Database connection is needed to retrieve reservation details.",
                "Search Reservation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationNo.Text) ||
                string.IsNullOrWhiteSpace(txtGuestName.Text) ||
                string.IsNullOrWhiteSpace(txtRoomNo.Text))
            {
                MessageBox.Show(
                    "Please complete the reservation, guest, and room information.",
                    "Incomplete Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Check-in details validated. Connect your database to save the transaction.",
                "Check-In",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReservationNo.Clear();
            txtGuestName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtRoomNo.Clear();
            txtRoomType.Clear();

            numGuests.Value = 1;
            dtpCheckIn.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;

            txtReservationNo.Focus();
        }
    }
}


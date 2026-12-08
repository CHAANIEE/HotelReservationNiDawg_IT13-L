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
    public partial class ucCheckOut : UserControl
    {
        private class StayRecord
        {
            public string ReservationNo { get; set; }
            public string GuestName { get; set; }
            public string RoomNo { get; set; }
            public string RoomType { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public decimal RatePerNight { get; set; }
            public decimal ExtraCharges { get; set; }
        }

        private StayRecord _currentStay;
        private decimal _totalDue;

        public ucCheckOut()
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

            StayRecord stay = FindCheckedInStay(txtReservationNo.Text.Trim());

            if (stay == null)
            {
                MessageBox.Show(
                    "No checked-in stay was found for that reservation number.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                ClearStayDetails();
                return;
            }

            ShowStay(stay);
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            UpdateBalance();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (_currentStay == null)
            {
                MessageBox.Show(
                    "Please search for a checked-in guest first.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal amountPaid = GetAmountPaid();

            if (amountPaid < _totalDue)
            {
                MessageBox.Show(
                    "The guest still has a balance of " + FormatPeso(_totalDue - amountPaid) + ". Please collect the full amount before checking out.",
                    "Balance Due",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAmountPaid.Focus();
                return;
            }

            DialogResult result = MessageBox.Show(
                "Check out " + _currentStay.GuestName + " from Room " + _currentStay.RoomNo + "?",
                "Confirm Check-Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            MessageBox.Show(
                "Check-out details validated. Connect your database to save the payment and update the room status.",
                "Check-Out",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReservationNo.Clear();
            ClearStayDetails();
            txtReservationNo.Focus();
        }

        // TODO: Replace this sample lookup with a query to your database.
        private StayRecord FindCheckedInStay(string reservationNo)
        {
            List<StayRecord> checkedIn = new List<StayRecord>
            {
                new StayRecord
                {
                    ReservationNo = "RSV-1001",
                    GuestName = "Maria Santos",
                    RoomNo = "205",
                    RoomType = "Deluxe",
                    CheckInDate = DateTime.Today.AddDays(-3),
                    CheckOutDate = DateTime.Today,
                    RatePerNight = 4000m,
                    ExtraCharges = 850m
                },
                new StayRecord
                {
                    ReservationNo = "RSV-1002",
                    GuestName = "Juan dela Cruz",
                    RoomNo = "101",
                    RoomType = "Standard",
                    CheckInDate = DateTime.Today.AddDays(-2),
                    CheckOutDate = DateTime.Today,
                    RatePerNight = 2500m,
                    ExtraCharges = 0m
                }
            };

            return checkedIn.FirstOrDefault(s =>
                string.Equals(s.ReservationNo, reservationNo, StringComparison.OrdinalIgnoreCase));
        }

        private void ShowStay(StayRecord stay)
        {
            _currentStay = stay;

            int nights = Math.Max(1, (stay.CheckOutDate.Date - stay.CheckInDate.Date).Days);
            decimal roomCharges = stay.RatePerNight * nights;
            _totalDue = roomCharges + stay.ExtraCharges;

            txtGuestName.Text = stay.GuestName;
            txtRoomNo.Text = stay.RoomNo;
            txtRoomType.Text = stay.RoomType;
            txtCheckInDate.Text = stay.CheckInDate.ToString("MMM dd, yyyy");
            txtCheckOutDate.Text = stay.CheckOutDate.ToString("MMM dd, yyyy");

            txtNights.Text = nights.ToString();
            txtRoomCharges.Text = FormatPeso(roomCharges);
            txtExtraCharges.Text = FormatPeso(stay.ExtraCharges);
            txtTotalDue.Text = FormatPeso(_totalDue);

            txtAmountPaid.Clear();
            UpdateBalance();
        }

        private void ClearStayDetails()
        {
            _currentStay = null;
            _totalDue = 0m;

            txtGuestName.Clear();
            txtRoomNo.Clear();
            txtRoomType.Clear();
            txtCheckInDate.Clear();
            txtCheckOutDate.Clear();
            txtNights.Clear();
            txtRoomCharges.Clear();
            txtExtraCharges.Clear();
            txtTotalDue.Clear();
            txtAmountPaid.Clear();

            UpdateBalance();
        }

        private void UpdateBalance()
        {
            if (_currentStay == null)
            {
                txtBalance.Text = FormatPeso(0m);
                btnCheckOut.Enabled = false;
                return;
            }

            decimal balance = _totalDue - GetAmountPaid();
            txtBalance.Text = FormatPeso(Math.Max(balance, 0m));
            btnCheckOut.Enabled = balance <= 0m;
        }

        private decimal GetAmountPaid()
        {
            decimal amount;

            if (decimal.TryParse(txtAmountPaid.Text.Trim(), out amount))
                return amount;

            return 0m;
        }

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}
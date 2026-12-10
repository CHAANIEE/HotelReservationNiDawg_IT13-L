using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Helpers;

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
            public decimal WeekendRate { get; set; }
            public decimal ExtraCharges { get; set; }
            public decimal Payments { get; set; }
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

            DbHelper.ExecuteInTransaction((connection, transaction) =>
            {
                if (_totalDue > 0m)
                {
                    using (var payment = new MySqlCommand("INSERT INTO payments (reservation_id,amount,method,payment_type,amount_tendered,change_given,received_by) SELECT reservation_id,@amount,'Cash','Full',@tender,@change,@user FROM reservations WHERE booking_ref=@ref", connection, transaction))
                    {
                        payment.Parameters.AddWithValue("@amount", _totalDue);
                        payment.Parameters.AddWithValue("@tender", amountPaid);
                        payment.Parameters.AddWithValue("@change", amountPaid - _totalDue);
                        payment.Parameters.AddWithValue("@user", Session.CurrentUser.UserId);
                        payment.Parameters.AddWithValue("@ref", _currentStay.ReservationNo);
                        payment.ExecuteNonQuery();
                    }
                }
                using (var command = new MySqlCommand("UPDATE reservations SET status='CheckedOut', actual_check_out=NOW() WHERE booking_ref=@ref AND status='CheckedIn'", connection, transaction))
                {
                    command.Parameters.AddWithValue("@ref", _currentStay.ReservationNo);
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The reservation is no longer checked in.");
                }
                using (var command = new MySqlCommand("UPDATE rooms rm JOIN reservation_rooms rr ON rr.room_id=rm.room_id JOIN reservations res ON res.reservation_id=rr.reservation_id JOIN room_status currentStatus ON currentStatus.room_status_id=rm.room_status_id JOIN room_status availableStatus ON availableStatus.status_name='AVAILABLE' SET rm.room_status_id=availableStatus.room_status_id WHERE res.booking_ref=@ref AND currentStatus.status_name='OCCUPIED'", connection, transaction))
                {
                    command.Parameters.AddWithValue("@ref", _currentStay.ReservationNo);
                    command.ExecuteNonQuery();
                }
            });
            MessageBox.Show("Check-out completed.", "Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReservationNo.Clear();
            ClearStayDetails();
            txtReservationNo.Focus();
        }

        private StayRecord FindCheckedInStay(string reservationNo)
        {
            DataTable table = DbHelper.GetTable("SELECT r.booking_ref,g.full_name,GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') room_number,GROUP_CONCAT(DISTINCT rt.type_name ORDER BY rt.type_name SEPARATOR ', ') type_name,r.actual_check_in,CURDATE() AS check_out_date,COALESCE(SUM(rr.weekday_rate),0) rate,COALESCE(SUM(rr.weekend_rate),0) weekend_rate,COALESCE((SELECT SUM(c.amount) FROM charges c WHERE c.reservation_id=r.reservation_id),0) extras,COALESCE((SELECT SUM(p.amount) FROM payments p WHERE p.reservation_id=r.reservation_id),0) paid FROM reservations r JOIN guests g ON g.guest_id=r.guest_id JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id JOIN rooms rm ON rm.room_id=rr.room_id JOIN room_types rt ON rt.room_type_id=rm.room_type_id WHERE r.booking_ref=@ref AND r.status='CheckedIn' GROUP BY r.reservation_id,r.booking_ref,g.full_name,r.actual_check_in", new MySqlParameter("@ref", reservationNo));
            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            return new StayRecord { ReservationNo = row["booking_ref"].ToString(), GuestName = row["full_name"].ToString(), RoomNo = row["room_number"].ToString(), RoomType = row["type_name"].ToString(), CheckInDate = Convert.ToDateTime(row["actual_check_in"]), CheckOutDate = Convert.ToDateTime(row["check_out_date"]), RatePerNight = Convert.ToDecimal(row["rate"]), WeekendRate = Convert.ToDecimal(row["weekend_rate"]), ExtraCharges = Convert.ToDecimal(row["extras"]), Payments = Convert.ToDecimal(row["paid"]) };
        }

        private void ShowStay(StayRecord stay)
        {
            _currentStay = stay;

            int nights = Math.Max(1, (stay.CheckOutDate.Date - stay.CheckInDate.Date).Days);
            decimal roomCharges = 0m;
            for (int i = 0; i < nights; i++)
            {
                DateTime night = stay.CheckInDate.Date.AddDays(i);
                roomCharges += night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday
                    ? stay.WeekendRate
                    : stay.RatePerNight;
            }
            decimal grossTotal = roomCharges + stay.ExtraCharges;
            _totalDue = Math.Max(0m, grossTotal - stay.Payments);

            txtGuestName.Text = stay.GuestName;
            txtRoomNo.Text = stay.RoomNo;
            txtRoomType.Text = stay.RoomType;
            txtCheckInDate.Text = stay.CheckInDate.ToString("MMM dd, yyyy");
            txtCheckOutDate.Text = stay.CheckOutDate.ToString("MMM dd, yyyy");

            txtNights.Text = nights.ToString();
            txtRoomCharges.Text = FormatPeso(roomCharges);
            txtExtraCharges.Text = FormatPeso(stay.ExtraCharges);
            txtTotalDue.Text = FormatPeso(grossTotal);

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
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

            DataTable table = DbHelper.GetTable("SELECT r.booking_ref,g.full_name,g.phone,g.email,rm.room_number,rt.type_name,r.adults,r.check_in_date FROM reservations r JOIN guests g ON g.guest_id=r.guest_id JOIN reservation_rooms rr ON rr.reservation_id=r.reservation_id JOIN rooms rm ON rm.room_id=rr.room_id JOIN room_types rt ON rt.room_type_id=rm.room_type_id WHERE r.booking_ref=@ref AND r.status='Confirmed' LIMIT 1", new MySqlParameter("@ref", txtReservationNo.Text.Trim()));
            if (table.Rows.Count == 0) { MessageBox.Show("Confirmed reservation not found.", "Search Reservation", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            DataRow row=table.Rows[0]; txtGuestName.Text=row["full_name"].ToString(); txtPhone.Text=row["phone"].ToString(); txtEmail.Text=row["email"].ToString(); txtRoomNo.Text=row["room_number"].ToString(); txtRoomType.Text=row["type_name"].ToString(); numGuests.Value=Convert.ToDecimal(row["adults"]); dtpCheckIn.Value=Convert.ToDateTime(row["check_in_date"]);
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

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    using (var command = new MySqlCommand("UPDATE reservations SET status='CheckedIn', actual_check_in=NOW() WHERE booking_ref=@ref AND status='Confirmed'", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ref", txtReservationNo.Text.Trim());
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The reservation is no longer confirmed.");
                    }
                    using (var command = new MySqlCommand("UPDATE rooms rm JOIN reservation_rooms rr ON rr.room_id=rm.room_id JOIN reservations res ON res.reservation_id=rr.reservation_id JOIN room_status rs ON rs.status_name='OCCUPIED' SET rm.room_status_id=rs.room_status_id WHERE res.booking_ref=@ref", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ref", txtReservationNo.Text.Trim());
                        if (command.ExecuteNonQuery() < 1)
                            throw new InvalidOperationException("No rooms are linked to this reservation.");
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-in could not be completed. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Check-in completed.", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);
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


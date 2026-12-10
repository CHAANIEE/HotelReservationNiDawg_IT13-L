using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using hotelReservation.Data;

namespace hotelReservation.UserControls
{
    public partial class ucDashboard : UserControl
    {
        private readonly Label lblReservedRooms = new Label();
        private readonly Label lblTotalReservations = new Label();

        public event Action<string> NavigationRequested;

        public ucDashboard()
        {
            InitializeComponent();
            ConfigureOverview();
            LoadDashboardData();
        }

        private void ConfigureOverview()
        {
            Label[] roomCards = { label2, label1, label3, lblReservedRooms, label4, label6 };
            string[] headings = { "TOTAL ROOMS", "AVAILABLE", "OCCUPIED", "RESERVED", "UNAVAILABLE", "OCCUPANCY" };
            for (int i = 0; i < roomCards.Length; i++)
            {
                Label card = roomCards[i];
                card.Location = new Point(20 + (i * 145), 155);
                card.Size = new Size(135, 100);
                card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                card.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                card.TextAlign = ContentAlignment.MiddleCenter;
                card.Text = headings[i] + "\r\n\r\n0";
            }

            lblReservedRooms.Name = "lblReservedRooms";
            lblReservedRooms.BackColor = Color.White;
            lblReservedRooms.ForeColor = Color.FromArgb(0, 98, 65);
            lblReservedRooms.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblReservedRooms);

            lblTotalReservations.AutoSize = false;
            lblTotalReservations.Location = new Point(25, 210);
            lblTotalReservations.Size = new Size(350, 30);
            lblTotalReservations.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalReservations.ForeColor = Color.FromArgb(30, 57, 50);
            lblTotalReservations.Text = "Total reservations: 0";
            groupBox1.Controls.Add(lblTotalReservations);

            AddQuickAction("New Reservation", 20, "Reservations");
            AddQuickAction("Manage Rooms", 145, "Rooms");
            AddQuickAction("Manage Guests", 270, "Guests");
        }

        private void AddQuickAction(string text, int left, string destination)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(left, 205),
                Size = new Size(115, 34),
                BackColor = Color.FromArgb(30, 57, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, e) => NavigationRequested?.Invoke(destination);
            groupBox2.Controls.Add(button);
        }

        private void LoadDashboardData()
        {
            try
            {
                DataTable counts = DbHelper.GetTable("SELECT COUNT(*) total_rooms,COALESCE(SUM(rs.status_name IN ('AVAILABLE','READY FOR CHECK IN')),0) available_rooms,COALESCE(SUM(rs.status_name='OCCUPIED'),0) occupied_rooms,COALESCE(SUM(rs.status_name='RESERVED'),0) reserved_rooms,COALESCE(SUM(rs.status_name IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS')),0) unavailable_rooms FROM rooms r JOIN room_status rs ON rs.room_status_id=r.room_status_id");
                if (counts.Rows.Count > 0)
                {
                    DataRow row = counts.Rows[0];
                    int total = Convert.ToInt32(row["total_rooms"]);
                    int occupied = Convert.ToInt32(row["occupied_rooms"]);
                    label2.Text = "TOTAL ROOMS\r\n\r\n" + total;
                    label1.Text = "AVAILABLE\r\n\r\n" + Convert.ToInt32(row["available_rooms"]);
                    label3.Text = "OCCUPIED\r\n\r\n" + occupied;
                    lblReservedRooms.Text = "RESERVED\r\n\r\n" + Convert.ToInt32(row["reserved_rooms"]);
                    label4.Text = "UNAVAILABLE\r\n\r\n" + Convert.ToInt32(row["unavailable_rooms"]);
                    label6.Text = "OCCUPANCY\r\n\r\n" + (total == 0 ? 0 : occupied * 100 / total) + "%";
                }

                object totalReservations = DbHelper.Scalar("SELECT COUNT(*) FROM reservations");
                lblTotalReservations.Text = "Total reservations: " + Convert.ToInt64(totalReservations).ToString("N0");

                object todayRevenue = DbHelper.Scalar("SELECT COALESCE(SUM(amount),0) FROM payments WHERE DATE(paid_at)=CURDATE()");
                object monthRevenue = DbHelper.Scalar("SELECT COALESCE(SUM(amount),0) FROM payments WHERE YEAR(paid_at)=YEAR(CURDATE()) AND MONTH(paid_at)=MONTH(CURDATE())");
                lblRevenue1.Text = "Today's Revenue\r\n₱" + Convert.ToDecimal(todayRevenue).ToString("N2");
                lblRevenue2.Text = "Monthly Revenue\r\n₱" + Convert.ToDecimal(monthRevenue).ToString("N2");

                DataTable activity = DbHelper.GetTable(
                    "SELECT event_text FROM (" +
                    "SELECT created_at event_time,CONCAT('Reservation ',booking_ref,' created') event_text FROM reservations " +
                    "UNION ALL SELECT actual_check_in,CONCAT('Guest checked in - ',booking_ref) FROM reservations WHERE actual_check_in IS NOT NULL " +
                    "UNION ALL SELECT paid_at,CONCAT('Payment received - ₱',FORMAT(amount,2)) FROM payments" +
                    ") recent ORDER BY event_time DESC LIMIT 3");
                Label[] labels = { lblActivity1, lblActivity2, lblActivity3 };
                for (int i = 0; i < labels.Length; i++)
                    labels[i].Text = i < activity.Rows.Count ? activity.Rows[i]["event_text"].ToString() : "No recent activity";
            }
            catch (Exception ex)
            {
                lblActivity1.Text = "Dashboard data could not be loaded.";
                lblActivity2.Text = "Verify the hotel_db connection and schema.";
                lblActivity3.Text = ex.Message;
            }
        }
    }
}

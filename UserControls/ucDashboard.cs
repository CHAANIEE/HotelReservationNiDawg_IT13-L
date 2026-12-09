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
        public ucDashboard()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            DataTable counts = DbHelper.GetTable("SELECT COUNT(*) total_rooms,SUM(status='Available') available_rooms,SUM(status='Occupied') occupied_rooms,SUM(status='Maintenance') maintenance_rooms FROM rooms");
            if (counts.Rows.Count > 0)
            {
                DataRow row = counts.Rows[0];
                int total = Convert.ToInt32(row["total_rooms"]);
                int occupied = Convert.ToInt32(row["occupied_rooms"] == DBNull.Value ? 0 : row["occupied_rooms"]);
                label2.Text = "TOTAL ROOMS\r\n\r\n" + total;
                label1.Text = "AVAILABLE\r\n\r\n" + Convert.ToInt32(row["available_rooms"] == DBNull.Value ? 0 : row["available_rooms"]);
                label3.Text = "OCCUPIED\r\n\r\n" + occupied;
                label4.Text = "MAINTENANCE\r\n\r\n" + Convert.ToInt32(row["maintenance_rooms"] == DBNull.Value ? 0 : row["maintenance_rooms"]);
                label6.Text = "OCCUPANCY\r\n\r\n" + (total == 0 ? 0 : occupied * 100 / total) + "%";
            }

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
    }
}

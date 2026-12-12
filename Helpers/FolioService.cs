using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using hotelReservation.Data;

namespace hotelReservation.Helpers
{
    // One line on a bill. Positive amounts are charges, negative amounts are payments.
    public class FolioLine
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }

    // A guest's bill: the stay details plus every charge and payment on the reservation.
    public class Folio
    {
        public int ReservationId { get; set; }
        public string ReservationNo { get; set; }
        public string GuestName { get; set; }
        public string RoomNo { get; set; }
        public string RoomType { get; set; }
        public List<FolioLine> Lines { get; set; }

        public string RoomLabel
        {
            get { return string.IsNullOrEmpty(RoomType) ? RoomNo : RoomNo + " (" + RoomType + ")"; }
        }

        public decimal TotalCharges
        {
            get { return Lines.Where(l => l.Amount > 0m).Sum(l => l.Amount); }
        }

        public decimal PaidToDate
        {
            get { return -Lines.Where(l => l.Amount < 0m).Sum(l => l.Amount); }
        }

        public decimal Balance
        {
            get { return TotalCharges - PaidToDate; }
        }
    }

    public static class FolioService
    {
        // Builds the bill for one reservation, or returns null when no reservation has that number.
        // Room charges use the same weekend rule as the check-out bill, and every room on the
        // reservation is counted.
        public static Folio Load(string reservationNo)
        {
            DataTable stay = DbHelper.GetTable(
                "SELECT r.reservation_id, r.booking_ref, g.full_name, r.check_in_date, r.check_out_date, " +
                "GROUP_CONCAT(DISTINCT rm.room_number ORDER BY rm.room_number SEPARATOR ', ') AS room_numbers, " +
                "GROUP_CONCAT(DISTINCT rt.type_name ORDER BY rt.type_name SEPARATOR ', ') AS room_types, " +
                "COALESCE(SUM(rr.weekday_rate), 0) AS weekday_rate, " +
                "COALESCE(SUM(rr.weekend_rate), 0) AS weekend_rate " +
                "FROM reservations r " +
                "JOIN guests g ON g.guest_id = r.guest_id " +
                "LEFT JOIN reservation_rooms rr ON rr.reservation_id = r.reservation_id " +
                "LEFT JOIN rooms rm ON rm.room_id = rr.room_id " +
                "LEFT JOIN room_types rt ON rt.room_type_id = rm.room_type_id " +
                "WHERE r.booking_ref = @ref " +
                "GROUP BY r.reservation_id, r.booking_ref, g.full_name, r.check_in_date, r.check_out_date",
                new MySqlParameter("@ref", reservationNo));

            if (stay.Rows.Count == 0)
                return null;

            DataRow row = stay.Rows[0];
            int reservationId = Convert.ToInt32(row["reservation_id"]);
            DateTime checkIn = Convert.ToDateTime(row["check_in_date"]).Date;
            DateTime checkOut = Convert.ToDateTime(row["check_out_date"]).Date;
            decimal weekdayRate = Convert.ToDecimal(row["weekday_rate"]);
            decimal weekendRate = Convert.ToDecimal(row["weekend_rate"]);

            Folio folio = new Folio
            {
                ReservationId = reservationId,
                ReservationNo = row["booking_ref"].ToString(),
                GuestName = row["full_name"].ToString(),
                RoomNo = row["room_numbers"] == DBNull.Value ? "None" : row["room_numbers"].ToString(),
                RoomType = row["room_types"] == DBNull.Value ? "" : row["room_types"].ToString(),
                Lines = new List<FolioLine>()
            };

            // One room charge per night, using the sum of all rooms' rates
            int nights = Math.Max(1, (checkOut - checkIn).Days);

            for (int i = 0; i < nights; i++)
            {
                DateTime night = checkIn.AddDays(i);
                bool weekend = night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday;

                folio.Lines.Add(new FolioLine
                {
                    Date = night,
                    Description = "Room charge - Night " + (i + 1),
                    Amount = weekend ? weekendRate : weekdayRate
                });
            }

            // Extra charges and payments for this reservation
            DataTable entries = DbHelper.GetTable(
                "SELECT c.charged_at AS entry_date, c.description, c.amount " +
                "FROM charges c WHERE c.reservation_id = @id " +
                "UNION ALL " +
                "SELECT p.paid_at, CONCAT('Payment - ', p.method, " +
                "IF(p.reference_no IS NULL OR p.reference_no = '', '', CONCAT(' (Ref: ', p.reference_no, ')'))), -p.amount " +
                "FROM payments p WHERE p.reservation_id = @id",
                new MySqlParameter("@id", reservationId));

            foreach (DataRow entry in entries.Rows)
            {
                folio.Lines.Add(new FolioLine
                {
                    Date = Convert.ToDateTime(entry["entry_date"]),
                    Description = entry["description"] == DBNull.Value ? "" : entry["description"].ToString(),
                    Amount = Convert.ToDecimal(entry["amount"])
                });
            }

            return folio;
        }

        public static string Peso(decimal amount)
        {
            string sign = amount < 0m ? "-" : "";
            return sign + "\u20B1" + Math.Abs(amount).ToString("N2");
        }

        public static string FormatDate(DateTime date)
        {
            // Room charges are dated at midnight, so show only the day for them
            return date.TimeOfDay == TimeSpan.Zero
                ? date.ToString("MMM dd, yyyy")
                : date.ToString("MMM dd, yyyy h:mm tt");
        }
    }
}
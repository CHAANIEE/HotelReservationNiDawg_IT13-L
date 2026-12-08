using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelReservation.Interfaces;

namespace hotelReservation.Models
{
    internal class Reservation : IPayable
    {
        public int ReservationId { get; set; }
        public string BookingRef { get; set; }
        public int GuestId { get; set; }
        public int RatePlanId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Adults { get; set; } = 1;
        public int Children { get; set; }
        public string SpecialRequests { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.PendingPayment;
        public bool IsWalkIn { get; set; }
        public DateTime? ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;

        // Billing (IPayable)
        public decimal TotalAmount { get; set; }
        public List<Payment> Payments { get; } = new List<Payment>();

        public decimal AmountPaid =>
            Payments.Sum(p => p.PaymentType == PaymentType.Refund ? -p.Amount : p.Amount);

        public decimal Balance => TotalAmount - AmountPaid;

        public void AddPayment(Payment payment)
        {
            if (payment.Amount <= 0)
                throw new ArgumentException("Payment must be greater than zero.");

            Payments.Add(payment);
        }
    }
}
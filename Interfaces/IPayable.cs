using hotelReservation.Models;

namespace hotelReservation.Interfaces
{
    internal interface IPayable
    {
        decimal TotalAmount { get; }
        decimal AmountPaid { get; }
        decimal Balance { get; }
        void AddPayment(Payment payment);
    }
}
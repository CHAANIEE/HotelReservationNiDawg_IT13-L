using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace hotelReservation.Models
{
    internal class Payment
    {
        public int PaymentId { get; set; }
        public int ReservationId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentType PaymentType { get; set; } = PaymentType.Partial;
        public decimal? AmountTendered { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime PaidAt { get; set; }
        public int ReceivedBy { get; set; }

        public decimal Change =>
            AmountTendered.HasValue ? AmountTendered.Value - Amount : 0m;
    }
}

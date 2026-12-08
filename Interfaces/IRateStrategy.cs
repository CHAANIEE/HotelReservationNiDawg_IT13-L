using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Interfaces
{
    internal interface IRateStrategy
    {
        decimal Calculate(decimal baseRate, int nights);
    }

    internal class StandardRate : IRateStrategy
    {
        public decimal Calculate(decimal baseRate, int nights)
        {
            return baseRate * nights;
        }
    }

    internal class CorporateRate : IRateStrategy
    {
        private readonly decimal discountPct;

        public CorporateRate(decimal discountPct)
        {
            this.discountPct = discountPct;
        }

        // Pass the base rate, not the already discounted rate in room_rates
        public decimal Calculate(decimal baseRate, int nights)
        {
            return Math.Round(baseRate * (1 - discountPct / 100m), 2) * nights;
        }
    }
}
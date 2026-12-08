using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Models
{
    // Combines the rate_plans and room_rates tables
    internal class RateConfiguration
    {
        public int RateId { get; set; }
        public int RoomTypeId { get; set; }
        public int RatePlanId { get; set; }
        public string PlanName { get; set; }
        public decimal DiscountPct { get; set; }
        public decimal RatePerNight { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace hotelReservation.Models
{
    internal abstract class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public RoomType Type { get; set; }
        public int Floor { get; set; }
        public string Building { get; set; } = "Main";
        public BedConfig BedConfig { get; set; }
        public int MaxOccupancy { get; set; }
        public ViewType ViewType { get; set; } = ViewType.City;
        public RoomStatus Status { get; set; } = RoomStatus.Available;
        public string ImagePath { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();

        // Child classes can override this to add their own pricing rules
        public virtual decimal CalculateCost(decimal ratePerNight, int nights)
        {
            return ratePerNight * nights;
        }
    }
}

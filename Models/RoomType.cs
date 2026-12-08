using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Models
{
    internal class RoomType
    {
        public int RoomTypeId { get; set; }
        public RoomTypeName TypeName { get; set; }
        public string Description { get; set; }
        public int MaxOccupancy { get; set; }
        public decimal BaseRate { get; set; }
    }
}

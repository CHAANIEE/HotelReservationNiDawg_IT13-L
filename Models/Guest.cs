using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace hotelReservation.Models
{
    internal class Guest
    {
        public int GuestId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Nationality { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string IdType { get; set; }
        public string IdNumber { get; set; }
        public GuestType GuestType { get; set; } = GuestType.Regular;
        public int? CorporateId { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName => FirstName + " " + LastName;
    }
}

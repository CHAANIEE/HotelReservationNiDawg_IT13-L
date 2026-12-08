using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace hotelReservation.Models
{
    internal abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public abstract UserRole Role { get; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}
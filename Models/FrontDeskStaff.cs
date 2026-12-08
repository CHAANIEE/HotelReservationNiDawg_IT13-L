using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Models
{
    internal class FrontDeskStaff : User
    {
        public override UserRole Role => UserRole.FrontDesk;
    }
}

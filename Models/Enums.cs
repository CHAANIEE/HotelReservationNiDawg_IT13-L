using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Models
{
    // Names must match the ENUM values in schema.sql
    internal enum UserRole { Admin, FrontDesk }
    internal enum PaymentMethod { Cash, CreditCard, DebitCard, GCash, BankTransfer }
    internal enum PaymentType { Deposit, Partial, Full, Refund }
}
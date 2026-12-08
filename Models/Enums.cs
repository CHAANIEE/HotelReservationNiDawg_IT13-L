using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelReservation.Models
{
    // Names must match the ENUM values in schema.sql
    internal enum UserRole { Admin, FrontDesk }
    internal enum GuestType { Regular, VIP, Corporate, TravelAgency }
    internal enum RoomTypeName { Single, Double, Twin, Suite, Deluxe, Presidential }
    internal enum BedConfig { King, Queen, Twin }
    internal enum ViewType { City, Garden, Sea }
    internal enum RoomStatus { Available, Occupied, Reserved, UnderMaintenance, OutOfService, CleaningInProgress, ReadyForCheckIn }
    internal enum ReservationStatus { Confirmed, PendingPayment, CheckedIn, CheckedOut, Cancelled, NoShow }
    internal enum PaymentMethod { Cash, CreditCard, DebitCard, GCash, BankTransfer }
    internal enum PaymentType { Deposit, Partial, Full, Refund }
}
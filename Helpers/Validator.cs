using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace hotelReservation.Helpers
{
    internal static class Validator
    {
        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        // Letters, spaces, periods, hyphens and apostrophes only
        public static bool IsValidName(string name)
        {
            return IsRequired(name) &&
                   name.All(c => char.IsLetter(c) || " .-'".IndexOf(c) >= 0);
        }

        public static bool IsValidEmail(string email)
        {
            return IsRequired(email) &&
                   Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // 09XXXXXXXXX or +639XXXXXXXXX
        public static bool IsValidPhone(string phone)
        {
            return IsRequired(phone) &&
                   Regex.IsMatch(phone, @"^(09|\+639)[0-9]{9}$");
        }

        public static bool IsValidStay(DateTime checkIn, DateTime checkOut)
        {
            return checkIn.Date >= DateTime.Today &&
                   checkOut.Date > checkIn.Date;
        }

        public static bool IsValidGuestCount(int guests, int roomCapacity)
        {
            return guests > 0 && guests <= roomCapacity;
        }

        public static bool IsPositiveAmount(decimal amount)
        {
            return amount > 0;
        }
    }
}
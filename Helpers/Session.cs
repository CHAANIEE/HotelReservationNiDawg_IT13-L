using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelReservation.Models;

namespace hotelReservation.Helpers
{
    // Remembers who is logged in while the program is running
    internal static class Session
    {
        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => IsLoggedIn && CurrentUser.Role == UserRole.Admin;

        public static void Login(User user)
        {
            if (user == null || !user.IsActive)
                throw new ArgumentException("Only an active database user can start a session.", nameof(user));

            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
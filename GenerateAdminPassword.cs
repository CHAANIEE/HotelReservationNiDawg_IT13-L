using System;
using hotelReservation.Helpers;

namespace hotelReservation
{
    internal class GenerateAdminPassword
    {
        public static void Generate()
        {
            string password = "admin123";

            string hash = PasswordHasher.Hash(password);

            Console.WriteLine("Generated Password Hash:");
            Console.WriteLine(hash);

            Console.ReadLine();
        }
    }
}
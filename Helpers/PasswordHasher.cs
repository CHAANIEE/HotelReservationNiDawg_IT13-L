using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;


namespace hotelReservation.Helpers
{
    internal static class PasswordHasher
    {
        // Lowercase hex SHA-256, same result as SHA2(password, 256) in MySQL
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var result = new StringBuilder();

                foreach (byte b in bytes)
                    result.Append(b.ToString("x2"));

                return result.ToString();
            }
        }

        public static bool Verify(string password, string storedHash)
        {
            return Hash(password) == storedHash;
        }
    }
}

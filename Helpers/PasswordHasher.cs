using System;
using System.Security.Cryptography;
using System.Text;

namespace hotelReservation.Helpers
{
    internal static class PasswordHasher
    {
        private const int Iterations = 150000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Prefix = "PBKDF2-SHA256";

        public static string Hash(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            byte[] salt = new byte[SaltSize];
            using (var random = new RNGCryptoServiceProvider())
                random.GetBytes(salt);

            byte[] hash = DeriveKey(password, salt, Iterations);
            return Prefix + "$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string storedHash)
        {
            if (password == null || string.IsNullOrEmpty(storedHash))
                return false;

            string[] parts = storedHash.Split('$');
            if (parts.Length == 4 && parts[0] == Prefix)
            {
                int iterations;
                byte[] salt;
                byte[] expected;
                if (!int.TryParse(parts[1], out iterations) || iterations < 10000 || iterations > 1000000)
                    return false;

                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expected = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length < SaltSize || expected.Length != HashSize)
                    return false;

                return FixedTimeEquals(DeriveKey(password, salt, iterations), expected);
            }

            return VerifyLegacySha256(password, storedHash);
        }

        public static bool NeedsUpgrade(string storedHash)
        {
            return string.IsNullOrEmpty(storedHash) || !storedHash.StartsWith(Prefix + "$", StringComparison.Ordinal);
        }

        private static byte[] DeriveKey(string password, byte[] salt, int iterations)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] block = new byte[salt.Length + 4];
            Buffer.BlockCopy(salt, 0, block, 0, salt.Length);
            block[block.Length - 1] = 1;

            using (var hmac = new HMACSHA256(passwordBytes))
            {
                byte[] u = hmac.ComputeHash(block);
                byte[] result = (byte[])u.Clone();
                for (int i = 1; i < iterations; i++)
                {
                    u = hmac.ComputeHash(u);
                    for (int j = 0; j < result.Length; j++)
                        result[j] ^= u[j];
                }
                return result;
            }
        }

        private static bool VerifyLegacySha256(string password, string storedHash)
        {
            if (storedHash.Length != 64)
                return false;

            byte[] expected = new byte[32];
            try
            {
                for (int i = 0; i < expected.Length; i++)
                    expected[i] = Convert.ToByte(storedHash.Substring(i * 2, 2), 16);
            }
            catch (FormatException)
            {
                return false;
            }

            using (var sha = SHA256.Create())
                return FixedTimeEquals(sha.ComputeHash(Encoding.UTF8.GetBytes(password)), expected);
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length)
                return false;

            int difference = 0;
            for (int i = 0; i < left.Length; i++)
                difference |= left[i] ^ right[i];
            return difference == 0;
        }
    }
}

using System;
using System.Security.Cryptography;
using System.Text;

namespace Supershop_Management
{
    /// <summary>
    /// Salted PBKDF2 password hashes, stored as "PBKDF2$iterations$salt$hash" (about 82 characters).
    /// Older rows that still hold a plain-text or plain SHA-256 password are accepted once and then upgraded.
    /// </summary>
    internal static class Passwords
    {
        private const int Iterations = 10000;
        private const string Prefix = "PBKDF2$";

        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = kdf.GetBytes(32);
                return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        /// <summary>Checks a password. needsUpgrade is true when the stored value is in an old format.</summary>
        public static bool Verify(string password, string stored, out bool needsUpgrade)
        {
            needsUpgrade = false;
            if (string.IsNullOrEmpty(stored) || password == null) return false;

            if (IsHashed(stored))
            {
                string[] parts = stored.Split('$');
                int iterations;
                if (parts.Length != 4 || !int.TryParse(parts[1], out iterations)) return false;
                byte[] salt, expected;
                try { salt = Convert.FromBase64String(parts[2]); expected = Convert.FromBase64String(parts[3]); }
                catch (FormatException) { return false; }
                using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    return SameBytes(kdf.GetBytes(expected.Length), expected);
                }
            }

            // Older formats: a lowercase SHA-256 hex string (customers added by the admin) or plain text.
            needsUpgrade = true;
            if (stored.Length == 64 && IsHex(stored))
            {
                using (SHA256 sha = SHA256.Create())
                {
                    string hex = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(password))).Replace("-", "").ToLowerInvariant();
                    if (SameBytes(Encoding.ASCII.GetBytes(hex), Encoding.ASCII.GetBytes(stored.ToLowerInvariant()))) return true;
                }
            }
            return SameBytes(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(stored));
        }

        private static bool IsHex(string s)
        {
            foreach (char c in s) if (!Uri.IsHexDigit(c)) return false;
            return true;
        }

        private static bool SameBytes(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}

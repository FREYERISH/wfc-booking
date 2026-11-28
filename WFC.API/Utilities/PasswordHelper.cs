using System.Security.Cryptography;
using System.Text;

namespace WFC.API.Utilities
{
    public class PasswordHelper
    {
        // New passwords are hashed with BCrypt: slow by design and salted per-password,
        // which makes offline brute-force / rainbow-table attacks impractical.
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verifies against BCrypt hashes, and still accepts the old unsalted SHA-256 hashes
        // so existing admins can log in until their password is reset/re-hashed.
        public bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword))
                return false;

            // BCrypt hashes start with "$2" (e.g. $2a$, $2b$).
            if (hashedPassword.StartsWith("$2"))
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }

            // Legacy SHA-256 fallback for passwords created before the BCrypt migration.
            return LegacySha256(password) == hashedPassword;
        }

        // True when the stored hash is an old SHA-256 one and should be upgraded to BCrypt
        // the next time the user authenticates successfully.
        public bool NeedsRehash(string hashedPassword)
        {
            return !string.IsNullOrEmpty(hashedPassword) && !hashedPassword.StartsWith("$2");
        }

        private static string LegacySha256(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}

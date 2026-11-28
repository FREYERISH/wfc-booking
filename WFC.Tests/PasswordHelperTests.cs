using System.Security.Cryptography;
using System.Text;
using WFC.API.Utilities;
using Xunit;

namespace WFC.Tests
{
    public class PasswordHelperTests
    {
        private readonly PasswordHelper _helper = new();

        [Fact]
        public void HashPassword_ProducesBCryptHash()
        {
            var hash = _helper.HashPassword("Secret@123");

            // BCrypt hashes start with "$2" and are never the plaintext.
            Assert.StartsWith("$2", hash);
            Assert.NotEqual("Secret@123", hash);
        }

        [Fact]
        public void HashPassword_IsSaltedSoSamePasswordGivesDifferentHashes()
        {
            var hash1 = _helper.HashPassword("Secret@123");
            var hash2 = _helper.HashPassword("Secret@123");

            // A per-password random salt means identical passwords hash differently,
            // which defeats precomputed rainbow-table attacks.
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void VerifyPassword_ReturnsTrue_ForCorrectBCryptPassword()
        {
            var hash = _helper.HashPassword("Secret@123");

            Assert.True(_helper.VerifyPassword("Secret@123", hash));
        }

        [Fact]
        public void VerifyPassword_ReturnsFalse_ForWrongPassword()
        {
            var hash = _helper.HashPassword("Secret@123");

            Assert.False(_helper.VerifyPassword("wrong", hash));
        }

        [Fact]
        public void VerifyPassword_StillAccepts_LegacySha256Hash()
        {
            // Pre-migration accounts were stored as Base64(SHA256(password)).
            var legacyHash = LegacySha256("Admin@123");

            Assert.True(_helper.VerifyPassword("Admin@123", legacyHash));
            Assert.False(_helper.VerifyPassword("wrong", legacyHash));
        }

        [Fact]
        public void NeedsRehash_IsTrue_ForLegacyHash_AndFalse_ForBCrypt()
        {
            var legacyHash = LegacySha256("Admin@123");
            var bcryptHash = _helper.HashPassword("Admin@123");

            Assert.True(_helper.NeedsRehash(legacyHash));
            Assert.False(_helper.NeedsRehash(bcryptHash));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void VerifyPassword_ReturnsFalse_ForEmptyStoredHash(string? storedHash)
        {
            Assert.False(_helper.VerifyPassword("anything", storedHash!));
        }

        private static string LegacySha256(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}

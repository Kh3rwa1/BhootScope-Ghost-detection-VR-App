using NUnit.Framework;
using BhootScope.Utils;

namespace BhootScope.Tests.EditMode
{
    /// <summary>
    /// Tests for SecurityHelper validation and sanitization methods.
    /// </summary>
    public class SecurityHelperTests
    {
        [SetUp]
        public void Setup()
        {
            // Initialize security helper before tests
            SecurityHelper.Initialize();
        }

        #region Username Validation Tests

        [Test]
        public void IsValidUsername_ValidUsername_ReturnsTrue()
        {
            Assert.IsTrue(SecurityHelper.IsValidUsername("Player_123"));
            Assert.IsTrue(SecurityHelper.IsValidUsername("Ghost-Hunter"));
            Assert.IsTrue(SecurityHelper.IsValidUsername("User42"));
        }

        [Test]
        public void IsValidUsername_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidUsername(null));
            Assert.IsFalse(SecurityHelper.IsValidUsername(""));
        }

        [Test]
        public void IsValidUsername_TooShort_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidUsername("ab"));
            Assert.IsFalse(SecurityHelper.IsValidUsername("a"));
        }

        [Test]
        public void IsValidUsername_TooLong_ReturnsFalse()
        {
            string longUsername = new string('a', 21);
            Assert.IsFalse(SecurityHelper.IsValidUsername(longUsername));
        }

        [Test]
        public void IsValidUsername_InvalidCharacters_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidUsername("user@name"));
            Assert.IsFalse(SecurityHelper.IsValidUsername("user name"));
            Assert.IsFalse(SecurityHelper.IsValidUsername("user.name"));
            Assert.IsFalse(SecurityHelper.IsValidUsername("user<script>"));
        }

        [Test]
        public void IsValidUsername_CustomLength_RespectsParameters()
        {
            Assert.IsTrue(SecurityHelper.IsValidUsername("ab", 2, 10));
            Assert.IsFalse(SecurityHelper.IsValidUsername("ab", 3, 10));
        }

        #endregion

        #region Email Validation Tests

        [Test]
        public void IsValidEmail_ValidEmails_ReturnTrue()
        {
            Assert.IsTrue(SecurityHelper.IsValidEmail("test@example.com"));
            Assert.IsTrue(SecurityHelper.IsValidEmail("user.name@domain.org"));
            Assert.IsTrue(SecurityHelper.IsValidEmail("user+tag@subdomain.domain.com"));
        }

        [Test]
        public void IsValidEmail_InvalidEmails_ReturnFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidEmail(null));
            Assert.IsFalse(SecurityHelper.IsValidEmail(""));
            Assert.IsFalse(SecurityHelper.IsValidEmail("invalid"));
            Assert.IsFalse(SecurityHelper.IsValidEmail("@domain.com"));
            Assert.IsFalse(SecurityHelper.IsValidEmail("user@"));
            Assert.IsFalse(SecurityHelper.IsValidEmail("user@domain"));
        }

        #endregion

        #region Input Sanitization Tests

        [Test]
        public void SanitizeInput_RemovesDangerousCharacters()
        {
            string input = "<script>alert('xss')</script>";
            string result = SecurityHelper.SanitizeInput(input);

            Assert.IsFalse(result.Contains("<"));
            Assert.IsFalse(result.Contains(">"));
            Assert.IsFalse(result.Contains("\""));
            Assert.IsFalse(result.Contains("'"));
        }

        [Test]
        public void SanitizeInput_RemovesSqlInjectionAttempts()
        {
            string input = "'; DROP TABLE users; --";
            string result = SecurityHelper.SanitizeInput(input);

            Assert.IsFalse(result.Contains("'"));
            Assert.IsFalse(result.Contains(";"));
            Assert.IsFalse(result.Contains("--"));
        }

        [Test]
        public void SanitizeInput_NullOrEmpty_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, SecurityHelper.SanitizeInput(null));
            Assert.AreEqual(string.Empty, SecurityHelper.SanitizeInput(""));
        }

        [Test]
        public void SanitizeInput_TrimsWhitespace()
        {
            string result = SecurityHelper.SanitizeInput("  test  ");
            Assert.AreEqual("test", result);
        }

        #endregion

        #region Range Validation Tests

        [Test]
        public void IsInRange_ValidValues_ReturnsTrue()
        {
            Assert.IsTrue(SecurityHelper.IsInRange(5f, 0f, 10f));
            Assert.IsTrue(SecurityHelper.IsInRange(0f, 0f, 10f));
            Assert.IsTrue(SecurityHelper.IsInRange(10f, 0f, 10f));
        }

        [Test]
        public void IsInRange_OutOfRange_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsInRange(-1f, 0f, 10f));
            Assert.IsFalse(SecurityHelper.IsInRange(11f, 0f, 10f));
        }

        #endregion

        #region Position Validation Tests

        [Test]
        public void IsValidPosition_ValidPositions_ReturnsTrue()
        {
            Assert.IsTrue(SecurityHelper.IsValidPosition(UnityEngine.Vector3.zero));
            Assert.IsTrue(SecurityHelper.IsValidPosition(new UnityEngine.Vector3(100, 50, 200)));
        }

        [Test]
        public void IsValidPosition_ExtremeValues_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidPosition(new UnityEngine.Vector3(float.NaN, 0, 0)));
            Assert.IsFalse(SecurityHelper.IsValidPosition(new UnityEngine.Vector3(float.PositiveInfinity, 0, 0)));
        }

        [Test]
        public void IsValidPosition_TooFar_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidPosition(new UnityEngine.Vector3(20000, 0, 0)));
        }

        #endregion

        #region Hashing Tests

        [Test]
        public void ComputeSHA256Hash_ConsistentResults()
        {
            string input = "test_string";
            string hash1 = SecurityHelper.ComputeSHA256Hash(input);
            string hash2 = SecurityHelper.ComputeSHA256Hash(input);

            Assert.AreEqual(hash1, hash2);
            Assert.AreEqual(64, hash1.Length); // SHA256 = 64 hex characters
        }

        [Test]
        public void ComputeSHA256Hash_DifferentInputs_DifferentHashes()
        {
            string hash1 = SecurityHelper.ComputeSHA256Hash("input1");
            string hash2 = SecurityHelper.ComputeSHA256Hash("input2");

            Assert.AreNotEqual(hash1, hash2);
        }

        [Test]
        public void VerifyHash_CorrectHash_ReturnsTrue()
        {
            string input = "test_data";
            string hash = SecurityHelper.ComputeSHA256Hash(input);

            Assert.IsTrue(SecurityHelper.VerifyHash(input, hash));
        }

        [Test]
        public void VerifyHash_IncorrectHash_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.VerifyHash("test", "invalid_hash"));
        }

        #endregion

        #region Secure Random Tests

        [Test]
        public void GenerateSecureRandomString_CorrectLength()
        {
            string result = SecurityHelper.GenerateSecureRandomString(16);
            Assert.AreEqual(16, result.Length);
        }

        [Test]
        public void GenerateSecureRandomString_DifferentResults()
        {
            string result1 = SecurityHelper.GenerateSecureRandomString(32);
            string result2 = SecurityHelper.GenerateSecureRandomString(32);

            Assert.AreNotEqual(result1, result2);
        }

        [Test]
        public void GenerateSecureRandomInt_WithinRange()
        {
            for (int i = 0; i < 100; i++)
            {
                int result = SecurityHelper.GenerateSecureRandomInt(10, 20);
                Assert.IsTrue(result >= 10 && result <= 20);
            }
        }

        #endregion

        #region Network Security Tests

        [Test]
        public void IsValidNetworkDataSize_ValidSize_ReturnsTrue()
        {
            Assert.IsTrue(SecurityHelper.IsValidNetworkDataSize(1000));
            Assert.IsTrue(SecurityHelper.IsValidNetworkDataSize(1));
        }

        [Test]
        public void IsValidNetworkDataSize_InvalidSize_ReturnsFalse()
        {
            Assert.IsFalse(SecurityHelper.IsValidNetworkDataSize(0));
            Assert.IsFalse(SecurityHelper.IsValidNetworkDataSize(-1));
            Assert.IsFalse(SecurityHelper.IsValidNetworkDataSize(2000000)); // > 1MB
        }

        [Test]
        public void SanitizeNetworkMessage_TruncatesLongMessages()
        {
            string longMessage = new string('a', 600);
            string result = SecurityHelper.SanitizeNetworkMessage(longMessage);

            Assert.LessOrEqual(result.Length, 500);
        }

        [Test]
        public void SanitizeNetworkMessage_RemovesControlCharacters()
        {
            string input = "Hello\x00World\x1F";
            string result = SecurityHelper.SanitizeNetworkMessage(input);

            Assert.IsFalse(result.Contains("\x00"));
            Assert.IsFalse(result.Contains("\x1F"));
        }

        #endregion

        #region Rate Limiting Tests

        [Test]
        public void IsRateLimited_FirstAttempt_NotLimited()
        {
            string key = "test_rate_limit_" + UnityEngine.Random.Range(0, 100000);
            Assert.IsFalse(SecurityHelper.IsRateLimited(key, 5, 60f));
        }

        [Test]
        public void ResetRateLimit_ClearsLimit()
        {
            string key = "test_reset_" + UnityEngine.Random.Range(0, 100000);

            // Make some attempts
            for (int i = 0; i < 3; i++)
            {
                SecurityHelper.IsRateLimited(key, 5, 60f);
            }

            // Reset
            SecurityHelper.ResetRateLimit(key);

            // Should not be limited after reset
            Assert.IsFalse(SecurityHelper.IsRateLimited(key, 5, 60f));
        }

        #endregion

        #region Checksum Tests

        [Test]
        public void CalculateChecksum_ConsistentResults()
        {
            byte[] data = new byte[] { 1, 2, 3, 4, 5 };
            string checksum1 = SecurityHelper.CalculateChecksum(data);
            string checksum2 = SecurityHelper.CalculateChecksum(data);

            Assert.AreEqual(checksum1, checksum2);
        }

        [Test]
        public void VerifyChecksum_ValidChecksum_ReturnsTrue()
        {
            byte[] data = new byte[] { 1, 2, 3, 4, 5 };
            string checksum = SecurityHelper.CalculateChecksum(data);

            Assert.IsTrue(SecurityHelper.VerifyChecksum(data, checksum));
        }

        [Test]
        public void VerifyChecksum_InvalidChecksum_ReturnsFalse()
        {
            byte[] data = new byte[] { 1, 2, 3, 4, 5 };

            Assert.IsFalse(SecurityHelper.VerifyChecksum(data, "invalid"));
        }

        #endregion
    }
}

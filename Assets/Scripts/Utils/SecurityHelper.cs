using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BhootScope.Utils
{
    /// <summary>
    /// Security helper utilities for encryption, validation, and sanitization.
    /// Provides production-ready security measures for data protection.
    /// </summary>
    public static class SecurityHelper
    {
        // Encryption key - In production, this should be securely generated and stored
        private const string ENCRYPTION_KEY = "BhootScope_2025_SecureKey_Change_In_Production!";
        private static readonly byte[] _salt = Encoding.UTF8.GetBytes("BhootScope_Salt_2025");

        #region Input Validation

        /// <summary>
        /// Validates a username for allowed characters and length.
        /// </summary>
        public static bool IsValidUsername(string username, int minLength = 3, int maxLength = 20)
        {
            if (string.IsNullOrEmpty(username))
                return false;

            if (username.Length < minLength || username.Length > maxLength)
                return false;

            // Allow only alphanumeric characters, underscores, and hyphens
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_-]+$");
        }

        /// <summary>
        /// Validates an email address format.
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sanitizes user input to prevent injection attacks.
        /// </summary>
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove potentially dangerous characters
            input = input.Replace("<", "")
                        .Replace(">", "")
                        .Replace("\"", "")
                        .Replace("'", "")
                        .Replace("&", "")
                        .Replace("--", "")
                        .Replace(";", "");

            return input.Trim();
        }

        /// <summary>
        /// Validates that a number is within a specific range.
        /// </summary>
        public static bool IsInRange(float value, float min, float max)
        {
            return value >= min && value <= max;
        }

        /// <summary>
        /// Validates that a Vector3 position is within reasonable bounds.
        /// Helps prevent exploits with extreme position values.
        /// </summary>
        public static bool IsValidPosition(Vector3 position, float maxDistance = 10000f)
        {
            return position.magnitude <= maxDistance &&
                   !float.IsNaN(position.x) &&
                   !float.IsNaN(position.y) &&
                   !float.IsNaN(position.z) &&
                   !float.IsInfinity(position.x) &&
                   !float.IsInfinity(position.y) &&
                   !float.IsInfinity(position.z);
        }

        #endregion

        #region Encryption/Decryption

        /// <summary>
        /// Encrypts a string using AES encryption.
        /// </summary>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            try
            {
                using (Aes aes = Aes.Create())
                {
                    // Derive key from password
                    using (var deriveBytes = new Rfc2898DeriveBytes(ENCRYPTION_KEY, _salt, 10000))
                    {
                        aes.Key = deriveBytes.GetBytes(32);
                        aes.IV = deriveBytes.GetBytes(16);
                    }

                    ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    return Convert.ToBase64String(encryptedBytes);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Encryption failed: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Decrypts a string that was encrypted with AES.
        /// </summary>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            try
            {
                using (Aes aes = Aes.Create())
                {
                    // Derive key from password
                    using (var deriveBytes = new Rfc2898DeriveBytes(ENCRYPTION_KEY, _salt, 10000))
                    {
                        aes.Key = deriveBytes.GetBytes(32);
                        aes.IV = deriveBytes.GetBytes(16);
                    }

                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    byte[] cipherBytes = Convert.FromBase64String(cipherText);
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Decryption failed: {ex.Message}");
                return string.Empty;
            }
        }

        #endregion

        #region Hashing

        /// <summary>
        /// Creates a SHA256 hash of the input string.
        /// Useful for comparing data without storing the original.
        /// </summary>
        public static string ComputeSHA256Hash(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();
                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2"));
                }

                return result.ToString();
            }
        }

        /// <summary>
        /// Verifies that a hash matches the original input.
        /// </summary>
        public static bool VerifyHash(string input, string hash)
        {
            string inputHash = ComputeSHA256Hash(input);
            return string.Equals(inputHash, hash, StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Random Generation

        /// <summary>
        /// Generates a cryptographically secure random string.
        /// Useful for session tokens, IDs, etc.
        /// </summary>
        public static string GenerateSecureRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[length];
                rng.GetBytes(data);

                StringBuilder result = new StringBuilder(length);
                foreach (byte b in data)
                {
                    result.Append(chars[b % chars.Length]);
                }

                return result.ToString();
            }
        }

        /// <summary>
        /// Generates a cryptographically secure random integer within a range.
        /// </summary>
        public static int GenerateSecureRandomInt(int minValue, int maxValue)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[4];
                rng.GetBytes(data);

                int value = BitConverter.ToInt32(data, 0) & int.MaxValue;
                return minValue + (value % (maxValue - minValue + 1));
            }
        }

        #endregion

        #region Rate Limiting

        private static readonly System.Collections.Generic.Dictionary<string, RateLimitInfo> _rateLimits =
            new System.Collections.Generic.Dictionary<string, RateLimitInfo>();

        private class RateLimitInfo
        {
            public int Count;
            public float LastResetTime;
        }

        /// <summary>
        /// Checks if an action is rate limited.
        /// </summary>
        /// <param name="key">Unique identifier for the action</param>
        /// <param name="maxAttempts">Maximum attempts allowed</param>
        /// <param name="timeWindow">Time window in seconds</param>
        /// <returns>True if rate limit is exceeded</returns>
        public static bool IsRateLimited(string key, int maxAttempts, float timeWindow)
        {
            float currentTime = Time.time;

            if (!_rateLimits.ContainsKey(key))
            {
                _rateLimits[key] = new RateLimitInfo
                {
                    Count = 1,
                    LastResetTime = currentTime
                };
                return false;
            }

            RateLimitInfo info = _rateLimits[key];

            // Reset if time window has passed
            if (currentTime - info.LastResetTime > timeWindow)
            {
                info.Count = 1;
                info.LastResetTime = currentTime;
                return false;
            }

            // Increment and check
            info.Count++;
            if (info.Count > maxAttempts)
            {
                Logger.LogWarning($"Rate limit exceeded for: {key}");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Resets the rate limit for a specific key.
        /// </summary>
        public static void ResetRateLimit(string key)
        {
            if (_rateLimits.ContainsKey(key))
            {
                _rateLimits.Remove(key);
            }
        }

        #endregion

        #region Data Integrity

        /// <summary>
        /// Calculates a checksum for data integrity verification.
        /// </summary>
        public static string CalculateChecksum(byte[] data)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(data);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        /// <summary>
        /// Verifies data integrity using a checksum.
        /// </summary>
        public static bool VerifyChecksum(byte[] data, string expectedChecksum)
        {
            string actualChecksum = CalculateChecksum(data);
            return string.Equals(actualChecksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Network Security

        /// <summary>
        /// Validates that network data is within acceptable limits.
        /// Prevents buffer overflow and memory exhaustion attacks.
        /// </summary>
        public static bool IsValidNetworkDataSize(int dataSize, int maxSize = 1048576) // 1MB default
        {
            return dataSize > 0 && dataSize <= maxSize;
        }

        /// <summary>
        /// Sanitizes network message content.
        /// </summary>
        public static string SanitizeNetworkMessage(string message, int maxLength = 500)
        {
            if (string.IsNullOrEmpty(message))
                return string.Empty;

            // Truncate if too long
            if (message.Length > maxLength)
            {
                message = message.Substring(0, maxLength);
            }

            // Remove control characters
            message = Regex.Replace(message, @"[\x00-\x1F\x7F]", "");

            return SanitizeInput(message);
        }

        #endregion
    }
}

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
        private static string _encryptionKey;
        private static byte[] _salt;
        private static bool _isInitialized;
        private static readonly object _initLock = new object();

        /// <summary>
        /// Initializes the security helper with secure key management.
        /// Keys are derived from device-specific data or environment variables.
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            lock (_initLock)
            {
                if (_isInitialized) return;

                // Try to get key from environment variable first (for CI/CD and production)
                _encryptionKey = Environment.GetEnvironmentVariable("BHOOTSCOPE_ENCRYPTION_KEY");

                if (string.IsNullOrEmpty(_encryptionKey))
                {
                    // Generate device-specific key using hardware identifiers
                    _encryptionKey = GenerateDeviceSpecificKey();
                }

                // Generate salt from device identifier
                string saltBase = Environment.GetEnvironmentVariable("BHOOTSCOPE_SALT")
                    ?? SystemInfo.deviceUniqueIdentifier;
                _salt = GenerateSecureSalt(saltBase);

                _isInitialized = true;
                Logger.LogInfo("SecurityHelper initialized with secure key management");
            }
        }

        /// <summary>
        /// Generates a device-specific encryption key using hardware identifiers.
        /// </summary>
        private static string GenerateDeviceSpecificKey()
        {
            // Combine multiple device identifiers for uniqueness
            string deviceData = $"{SystemInfo.deviceUniqueIdentifier}_{SystemInfo.deviceModel}_{SystemInfo.operatingSystem}";

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(deviceData));
                return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Generates a secure salt from the provided base string.
        /// </summary>
        private static byte[] GenerateSecureSalt(string saltBase)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltBase + "_BhootScope_Salt"));
                byte[] salt = new byte[16];
                Array.Copy(hash, salt, 16);
                return salt;
            }
        }

        /// <summary>
        /// Ensures the security helper is initialized before use.
        /// </summary>
        private static void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
        }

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
        /// <param name="plainText">The text to encrypt</param>
        /// <returns>Base64 encoded encrypted string, or empty string on failure</returns>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            EnsureInitialized();

            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    // Derive key from password using PBKDF2 with 100000 iterations (OWASP recommendation)
                    using (var deriveBytes = new Rfc2898DeriveBytes(_encryptionKey, _salt, 100000, HashAlgorithmName.SHA256))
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
        /// <param name="cipherText">The Base64 encoded encrypted text</param>
        /// <returns>The decrypted string, or empty string on failure</returns>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            EnsureInitialized();

            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    // Derive key from password using PBKDF2 with 100000 iterations (OWASP recommendation)
                    using (var deriveBytes = new Rfc2898DeriveBytes(_encryptionKey, _salt, 100000, HashAlgorithmName.SHA256))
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

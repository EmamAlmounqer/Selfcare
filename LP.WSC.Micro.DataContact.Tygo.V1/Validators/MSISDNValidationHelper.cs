using System;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.DataContact.Tygo.V1.Validators
{
    /// <summary>
    /// Helper class for MSISDN validation that can be reused across controllers and operations
    /// Provides the same validation logic as ValidMSISDNAttribute but as a static method
    /// </summary>
    public static class MSISDNValidationHelper
    {
        private const int DefaultMinLength = 9; // Allow 9-digit local numbers (will be normalized with country code)
        private const int DefaultMaxLength = 15;

        /// <summary>
        /// Validates MSISDN format - must contain only digits without spaces or formatting characters
        /// </summary>
        /// <param name="msisdn">The MSISDN to validate</param>
        /// <param name="minLength">Minimum length (default: 9)</param>
        /// <param name="maxLength">Maximum length (default: 15)</param>
        /// <param name="errorMessage">Output parameter containing error message if validation fails</param>
        /// <returns>True if valid, false otherwise</returns>
        public static bool IsValidMSISDN(string msisdn, out string errorMessage, int minLength = DefaultMinLength, int maxLength = DefaultMaxLength)
        {
            errorMessage = null;

            if (string.IsNullOrEmpty(msisdn))
            {
                errorMessage = "MSISDN is required";
                return false;
            }

            // Reject if input contains spaces or formatting characters
            // MSISDN must be digits-only, no spaces, dashes, parentheses, etc.
            if (msisdn.Contains(" ") || msisdn.Contains("-") || msisdn.Contains("(") || msisdn.Contains(")"))
            {
                errorMessage = "MSISDN must contain only digits without spaces or formatting characters";
                return false;
            }

            // Validate format - must contain only digits
            if (!Regex.IsMatch(msisdn, @"^[0-9]+$"))
            {
                errorMessage = "MSISDN must contain only digits";
                return false;
            }

            // Validate length
            if (msisdn.Length < minLength || msisdn.Length > maxLength)
            {
                errorMessage = $"MSISDN must be between {minLength} and {maxLength} digits";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validates MSISDN format - returns true if valid, false otherwise
        /// </summary>
        public static bool IsValidMSISDN(string msisdn, int minLength = DefaultMinLength, int maxLength = DefaultMaxLength)
        {
            string errorMessage;
            return IsValidMSISDN(msisdn, out errorMessage, minLength, maxLength);
        }
    }
}

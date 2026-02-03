using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace LP.WSC.Micro.DataContact.Tygo.V1.Validators
{
    /// <summary>
    /// Email validation attribute that reuses the same validation logic
    /// used throughout the selfcare codebase (Helpers.IsValidEmailAddress pattern)
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class ValidEmailAddressAttribute : ValidationAttribute
    {
        public int MaxLength { get; set; } = 254; // RFC 5321 max length

        public override bool IsValid(object value)
        {
            // Null values are handled by Required attribute
            if (value == null)
                return true;

            if (!(value is string email))
            {
                ErrorMessage = "Email must be a string value";
                return false;
            }

            // Check if empty (handled by Required attribute, but double-check)
            if (string.IsNullOrWhiteSpace(email))
                return true; // Let Required attribute handle empty validation

            // Check length
            if (email.Length > MaxLength)
            {
                ErrorMessage = $"Email cannot exceed {MaxLength} characters";
                return false;
            }

            // Use the same validation pattern as Helpers.IsValidEmailAddress
            // This ensures consistency across the codebase
            try
            {
                var mailAddress = new MailAddress(email);
                
                // Additional check: ensure the parsed address matches the input
                // This prevents cases like "string" being accepted
                if (mailAddress.Address != email.Trim())
                {
                    ErrorMessage = "Email must be a valid email address format (e.g., user@example.com)";
                    return false;
                }

                return true;
            }
            catch (FormatException)
            {
                ErrorMessage = "Email must be a valid email address format (e.g., user@example.com)";
                return false;
            }
            catch (ArgumentException)
            {
                ErrorMessage = "Email contains invalid characters";
                return false;
            }
        }
    }
}

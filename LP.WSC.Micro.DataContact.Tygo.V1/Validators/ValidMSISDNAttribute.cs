using System;
using System.ComponentModel.DataAnnotations;

namespace LP.WSC.Micro.DataContact.Tygo.V1.Validators
{
    /// <summary>
    /// MSISDN validation attribute for phone numbers
    /// Validates that MSISDN contains only digits and has valid length
    /// Uses MSISDNValidationHelper for consistent validation logic
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class ValidMSISDNAttribute : ValidationAttribute
    {
        public int MinLength { get; set; } = 9; // Minimum digits for local phone number (will be normalized with country code)
        public int MaxLength { get; set; } = 15; // Maximum digits for international numbers

        public override bool IsValid(object value)
        {
            // Null values are handled by Required attribute
            if (value == null)
                return true;

            if (!(value is string msisdn))
            {
                ErrorMessage = "MSISDN must be a string value";
                return false;
            }

            // Check if empty (handled by Required attribute)
            if (string.IsNullOrWhiteSpace(msisdn))
                return true; // Let Required attribute handle empty validation

            // Use MSISDNValidationHelper for consistent validation logic
            string errorMessage;
            bool isValid = MSISDNValidationHelper.IsValidMSISDN(msisdn, out errorMessage, MinLength, MaxLength);
            
            if (!isValid)
            {
                // Set ErrorMessage from helper if not already set by custom message
                if (string.IsNullOrEmpty(ErrorMessage))
                {
                    ErrorMessage = errorMessage;
                }
            }

            return isValid;
        }
    }
}

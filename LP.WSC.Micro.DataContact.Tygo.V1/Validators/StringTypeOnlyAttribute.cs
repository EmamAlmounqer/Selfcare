using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Net;
using Ganss.Xss;

namespace LP.WSC.Micro.DataContact.Tygo.V1.Validators
{
    /// <summary>
    /// Secure input validation attribute that prevents XSS and SQL injection attacks.
    /// Uses HtmlSanitizer for HTML validation and HttpUtility for encoding detection.
    /// Ensures the field accepts only string data type and rejects dangerous content.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class StringTypeOnlyAttribute : ValidationAttribute
    {
        // Compiled regex for SQL injection patterns (better performance)
        private static readonly Regex SqlPattern = new Regex(
            @"\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE|UNION|EXEC|CAST|SLEEP|xp_|sp_)\b|(--|;|/\*|\*/)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Thread-safe static sanitizer instance
        private static readonly HtmlSanitizer sanitizer = new HtmlSanitizer();

        public override bool IsValid(object value)
        {
            // Null values are handled by Required attribute
            if (value == null)
                return true;

            // Only accept string type
            if (value.GetType() != typeof(string))
            {
                ErrorMessage = $"Name must be a string data type, not {value.GetType().Name}";
                return false;
            }

            var input = value.ToString();

            // Check for empty strings (handled by Required attribute)
            if (string.IsNullOrWhiteSpace(input))
                return true;

            // HTML/Script Sanitization Check
            // If sanitizer removes content, it means dangerous HTML/scripts were present
            var cleanHtml = sanitizer.Sanitize(input);
            if (!string.Equals(input, cleanHtml, StringComparison.Ordinal))
            {
                ErrorMessage = "Input contains disallowed HTML or script content";
                return false;
            }

            // XSS Detection - Check for HTML tags and dangerous patterns
            // Only check for actual HTML tags, not all special characters
            if (ContainsDangerousHtml(input))
            {
                ErrorMessage = "Input contains unsafe HTML characters (possible XSS)";
                return false;
            }

            // SQL Injection Pattern Detection
            if (SqlPattern.IsMatch(input))
            {
                ErrorMessage = "Input contains suspicious SQL keywords or patterns";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks for dangerous HTML tags and XSS patterns without flagging safe special characters
        /// </summary>
        private bool ContainsDangerousHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            // Check for HTML tags (more specific than HtmlEncode check)
            if (Regex.IsMatch(input, @"<[^>]+>", RegexOptions.IgnoreCase))
                return true;

            // Check for encoded HTML entities that decode to dangerous content
            string decoded = WebUtility.HtmlDecode(input);
            if (decoded != input && Regex.IsMatch(decoded, @"<[^>]+>", RegexOptions.IgnoreCase))
                return true;

            // Check for URL-encoded HTML tags
            if (Regex.IsMatch(input, @"%3[CE]|%2F", RegexOptions.IgnoreCase))
                return true;

            // Check for event handlers (onclick, onerror, etc.)
            if (Regex.IsMatch(input, @"on\w+\s*=", RegexOptions.IgnoreCase))
                return true;

            // Check for javascript: protocol
            if (Regex.IsMatch(input, @"javascript\s*:", RegexOptions.IgnoreCase))
                return true;

            return false;
        }
    }
}
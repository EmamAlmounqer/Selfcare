using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace LP.WSC.Micro.EvaluateCustomer.API
{
    public class GenerateRandomRefNum
    {
        private static Random random = new Random();

        public static string GenerateKey()
        {
            string pattern = @"^[1-9a-zA-Z]{1}[0-9a-zA-Z_-]{0,40}[0-9a-zA-Z]{1}$";
            Regex regex = new Regex(pattern);
            string result;

            do
            {
                char firstChar = GenerateRandomChar("1-9a-zA-Z");
                string middlePart = GenerateRandomString(0, 39);
                char lastChar = GenerateRandomChar("0-9a-zA-Z");

                result = firstChar + middlePart + lastChar;
            }
            while (!regex.IsMatch(result)|| result.Length<8 || result.Length >40);

            return result;
        }

        private static char GenerateRandomChar(string allowedChars)
        {
            string chars = string.Empty;

            if (allowedChars.Contains("1-9")) chars += "123456789";
            if (allowedChars.Contains("0-9")) chars += "0123456789";
            if (allowedChars.Contains("a-zA-Z")) chars += "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

            return chars[random.Next(chars.Length)];
        }

        private static string GenerateRandomString(int minLength, int maxLength)
        {
            int length = random.Next(minLength, maxLength + 1);
            const string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_-";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public static class WSCExtensions
    {
        private static byte[] key = new byte[16] { 93, 21, 229, 222, 212, 223, 231, 185, 229, 128, 38, 209, 167, 238, 252, 143 };
        private static byte[] initializationVector = new byte[8] { 82, 69, 46, 137, 40, 156, 146, 173 };
        private static string separator = "|";
        private const int PASSWORD_MIN_LENGTH = 6;
        private const int PASSWORD_MAX_LENGTH = 14;
        private static string _wscDateFormat = ConfigurationManager.AppSettings["WSCDateFormat"] ?? "yyyy-MM-dd'T'HH:mm:ss'Z'";
        public static string GetWSCBankEnum<T>(this T type)
        {
            return GetAttributeValue(type, (WSCEnumAttribute a) => a.Value);
        }
        private static TValue GetAttributeValue<TAttribute, TValue, R>(R type, Func<TAttribute, TValue> selector) where TAttribute : Attribute
        {
            return typeof(R).GetField(type.ToString())
                .GetCustomAttributes(false)
                .OfType<TAttribute>()
                .Select(selector)
                .Single();
        }
        public static bool IsInt(this string theValue)
        {
            long retNum;
            return long.TryParse(theValue, System.Globalization.NumberStyles.Integer, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
        }
        public static Stream GetStream(this string str, string type = "json")
        {
            if (type.ToUpper() == "XML")
            {
                return new System.IO.MemoryStream(Encoding.UTF8.GetBytes(str));
            }
            else
            {
                return new System.IO.MemoryStream(Encoding.UTF8.GetBytes(str));
            }
        }
        public static bool IsNumber(this string s, bool floatpoint)
        {
            int i;
            double d;
            string withoutWhiteSpace = s.RemoveSpaces();
            if (floatpoint)
                return double.TryParse(withoutWhiteSpace, NumberStyles.Any,
                    Thread.CurrentThread.CurrentUICulture, out d);
            else
                return int.TryParse(withoutWhiteSpace, out i);
        }
        public static bool IsValidEmailAddress(this string s)
        {
            return new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,6}$").IsMatch(s);
        }


        /// <summary>
        /// Validates the password.
        /// </summary>
        /// <param name="password">The password.</param>
        /// <returns>return if the password valid or not</returns>
        public static bool ValidPassword(string password)
        {
            string no_SpecialCharachters = @"^[^$&+,:;=?@#|]*$";
            //string hasUpperCase = @"[A-Z]";
            string hasLowerCase = @"[a-z]";
            string hasNumbers = @"[\d]";
            bool result = false;
            if (password.Length >= PASSWORD_MIN_LENGTH && password.Length <= PASSWORD_MAX_LENGTH)
            {
                if (new Regex(no_SpecialCharachters).IsMatch(password))
                {
                    if (//Convert.ToInt32(new Regex(hasUpperCase).IsMatch(password)) +
                        Convert.ToInt32(new Regex(hasLowerCase).IsMatch(password))
                        + Convert.ToInt32(new Regex(hasNumbers).IsMatch(password)) > 1)
                    {
                        result = true;
                    }
                }
            }
            return result;
        }
        public static bool SpecialCharExceptEmptySpaceFoundOrEmpty(string s)
        {
            bool result = false;
            if (new Regex(@"^[^<>%$]*$").IsMatch(s))
            {
                if (new Regex(@"^(?!\s*$).+").IsMatch(s))
                {
                    result = true;
                }
            }
            return result;
        }
        public static bool IsValidUrl(this string url)
        {
            string strRegex = "^(https?://)"
        + "?(([0-9a-z_!~*'().&=+$%-]+: )?[0-9a-z_!~*'().&=+$%-]+@)?" //user@
        + @"(([0-9]{1,3}\.){3}[0-9]{1,3}" // IP- 199.194.52.184
        + "|" // allows either IP or domain
        + @"([0-9a-z_!~*'()-]+\.)*" // tertiary domain(s)- www.
        + @"([0-9a-z][0-9a-z-]{0,61})?[0-9a-z]" // second level domain
        + @"(\.[a-z]{2,6})?)" // first level domain- .com or .museum is optional
        + "(:[0-9]{1,5})?" // port number- :80
        + "((/?)|" // a slash isn't required if there is no file name
        + "(/[0-9a-z_!~*'().;?:@&=+$,%#-]+)+/?)$";
            return new Regex(strRegex).IsMatch(url);
        }
        public static bool UrlAvailable(this string httpUrl)
        {
            if (!httpUrl.StartsWith("http://") || !httpUrl.StartsWith("https://"))
                httpUrl = "http://" + httpUrl;
            try
            {
                HttpWebRequest myRequest = (HttpWebRequest)WebRequest.Create(httpUrl);
                myRequest.Method = "GET";
                myRequest.ContentType = "application/x-www-form-urlencoded";
                HttpWebResponse myHttpWebResponse =
                   (HttpWebResponse)myRequest.GetResponse();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static string Reverse(this string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new String(chars);
        }
        public static string RemoveSpaces(this string s)
        {
            return s.Replace(" ", "");
        }
        public static T To<T>(this object input) where T : IConvertible
        {
            string type = typeof(T).Name;

            TypeCode typecode;
            if (!Enum.TryParse(type, out typecode)) throw new ArgumentException("Could not convert!");

            return (T)Convert.ChangeType(input, typecode);
        }

        /// <summary>
        /// Returns true if any character in the input string is a special character. 
        /// Blank Space is not considered as a special character.
        /// </summary>
        /// <param name="strText"></param>
        /// <returns></returns>
        public static bool SpecialCharExceptEmptySpaceFound(string text)
        {
            bool isSpecialCharacter = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (!isSpecialCharacter)
                {
                    if (((int)text[i] < 48) || ((int)text[i] > 57 && (int)text[i] < 65) || ((int)text[i] > 90 && (int)text[i] < 97) || ((int)text[i] > 122))
                    {
                        if ((int)text[i] != 32) // only space is allowed in between words
                            isSpecialCharacter = true;
                    }
                }
            }
            return isSpecialCharacter;
        }

        /// <summary>
        /// Encrypts a clear text into an encrypted string using Triple Data Encryption algorithm.
        /// </summary>
        /// <param name="clearText"></param>
        /// <returns></returns>
        public static string Encrypt(string clearText)
        {
            // Convert the clear text to a byte array.
            byte[] clearData = new byte[100];
            ASCIIEncoding encoding = new ASCIIEncoding();
            clearData = encoding.GetBytes(clearText);

            // Create a MemoryStream to accept the encrypted bytes 
            MemoryStream ms = new MemoryStream();

            // Create a symmetric algorithm. 
            TripleDES alg = TripleDES.Create();

            // Now set the key and the Initialization Vector. We need the Initialization Vector because
            // the algorithm is operating in its default mode called CBC (Cipher Block Chaining).
            // The Initialization Vector is XORed with the first block (8 byte) of the data before it is 
            // encrypted, and then each encrypted block is XORed with the following block of plaintext.
            // This is done to make encryption more secure.
            alg.Key = key;
            alg.IV = initializationVector;

            // Create a CryptoStream through which we are going to be pumping our data. 
            // CryptoStreamMode.Write means that we are going to be writing data to the stream 
            // and the output will be written in the MemoryStream we have provided. 
            CryptoStream cs = new CryptoStream(ms, alg.CreateEncryptor(), CryptoStreamMode.Write);

            // Write the data and make it do the encryption 
            cs.Write(clearData, 0, clearData.Length);

            // Close the crypto stream (or do FlushFinalBlock). This will tell it that we have done our 
            // encryption and there is no more data coming in, and it is now a good time to apply the padding 
            // and finalize the encryption process.
            cs.Close();

            // Now get the encrypted data from the MemoryStream.
            byte[] encryptedData = ms.ToArray();

            // Convert the byte array to pipe(|) separated string.
            StringBuilder sbEncryptedText = new StringBuilder();
            foreach (byte element in encryptedData)
            {
                sbEncryptedText.Append(element);
                sbEncryptedText.Append(separator);
            }
            string encryptedText = sbEncryptedText.ToString();

            // return the encrypted string.
            return encryptedText;
        }


        public static string GetRandomPassword()
        {
            int passwordLength = 9;
            Random random = new Random();
            const string charPool = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";
            StringBuilder rs = new StringBuilder();
            while (passwordLength > 0)
            {
                rs.Append(charPool[(int)(random.NextDouble() * charPool.Length)]);
                passwordLength--;
            }
            return rs.ToString();

        }
        public static string ToWSCFormat(this DateTime dateTime, bool localTime = false)
        {
            string formated = string.Empty;
            if (dateTime != null)
            {
                if (localTime)
                {
                    formated = dateTime.ToString(_wscDateFormat);
                }
                else
                {
                    formated = dateTime.ToUniversalTime().ToString(_wscDateFormat);
                }
            }
            return formated;
        }
        public static string ToWSCFormat(this DateTime? dateTime, bool localTime = false)
        {
            string formated = string.Empty;
            if (dateTime != null && dateTime.HasValue)
            {
                if (localTime)
                {
                    formated = dateTime.Value.ToString(_wscDateFormat);
                }
                else
                {
                    formated = dateTime.Value.ToUniversalTime().ToString(_wscDateFormat);
                }
            }
            return formated;
        }
    }
}

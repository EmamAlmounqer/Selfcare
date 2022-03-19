using LP.WSC.Core.SecurityManagement;
using System;
using System.Web;

namespace LP.WSC.Core.SessionsManagement
{
    public class VMKSAAuthentication
    {
        public string IpAddress { get; set; }

        public string UserName { get; set; }

        public string CreationTime { get; set; }

        public string ChannelToken { get; set; }

        public string ChannelID { get; set; }

        public string ExpiryTime { get; set; }

        public VMKSAAuthentication()
        {
            IpAddress = string.Empty;
            CreationTime = string.Empty;
            UserName = string.Empty;
            ChannelToken = string.Empty;
            ChannelID = string.Empty;
            ExpiryTime = string.Empty;
        }

        public static VMKSAAuthentication DecryptToken(string value)
        {
            try
            {
                string[] data = RijndaelManagedEncryption.DecryptRijndael(HttpUtility.UrlDecode(value), ConfigurationsInfo.Key).Split('|');

                return new VMKSAAuthentication()
                {
                    IpAddress = data[0],
                    CreationTime = data[1],
                    UserName = data[2],
                    ChannelToken = data[3],
                    ChannelID = data[4],
                    ExpiryTime = data[5]
                };
            }
            catch
            {
                return null;
            }
        }

        public static bool IsValid(VMKSAAuthentication obj)
        {
            return true;
        }

        public static string GetLoginID(VMKSAAuthentication obj)
        {
            string Token = RijndaelManagedEncryption.EncryptRijndael(obj.ToString(), ConfigurationsInfo.Key);
            return HttpUtility.UrlEncode(Token);
        }

        public override string ToString()
        {
            return IpAddress + "|" + CreationTime + "|" + UserName + "|" + ChannelToken + "|" + ChannelID + "|" + ExpiryTime;
        }

        private static string ToHexString(string str)
        {
            return str == null ? string.Empty : BitConverter.ToString(GetBytes(str)).Replace("-", string.Empty);
        }

        private static byte[] GetBytes(string str)
        {
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }

        private static string FromHexString(string hexString)
        {
            if (hexString == null)
            {
                return null;
            }

            var numberChars = hexString.Length;
            var bytes = new byte[numberChars / 2];

            for (var i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }

            return GetString(bytes);
        }

        private static string GetString(byte[] bytes)
        {
            char[] chars = new char[bytes.Length / sizeof(char)];
            System.Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);
            return new string(chars);
        }
    }
    public static class ConfigurationsInfo
    {
        public static string Key = "1936-82548-ZR5H-62PR";
    }
}
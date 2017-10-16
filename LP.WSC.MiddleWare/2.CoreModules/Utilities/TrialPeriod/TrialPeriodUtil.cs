using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LP.Core.Utilities.Exceptions;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Management;

namespace LP.Core.Utilities.TrialPeriod
{
    public class TrialPeriodUtil
    {
        private static bool _isValidLicense;

        public static void Setup(string registrySubKey, byte[] encryptionKey, string productName, string dummyString, string key1Name, string key2Name, string key3Name, string key4Name, string key5Name)
        {
            string sysInfo = GetSystemInfo(productName);
            byte[] encryptedSysInfo = EncryptTextToMemory(sysInfo, encryptionKey);

            string installationDate = DateTime.Now.Ticks.ToString();
            byte[] encryptedInstallationDate = EncryptTextToMemory(installationDate, encryptionKey);

            string lastRunDate = DateTime.Now.Ticks.ToString();
            byte[] encryptedLastRunDate = EncryptTextToMemory(lastRunDate, encryptionKey);

            byte[] encryptedDummyString = EncryptTextToMemory(dummyString, encryptionKey);

            byte[] encryptedEvaluationDays = EncryptTextToMemory("2872280564490", encryptionKey);

            WriteRegistry(registrySubKey, key1Name, encryptedSysInfo);
            WriteRegistry(registrySubKey, key2Name, encryptedInstallationDate);
            WriteRegistry(registrySubKey, key3Name, encryptedLastRunDate);
            WriteRegistry(registrySubKey, key4Name, encryptedDummyString);
            WriteRegistry(registrySubKey, key5Name, encryptedEvaluationDays);
        }

        public static void VerifyStartup(string registrySubKey, byte[] encryptionKey, string productName, string key1Name)
        {
            string sysInfo = GetSystemInfo(productName);

            byte[] key1 = (byte[])ReadRegistry(registrySubKey, key1Name);
            string decryptedSysInfo = DecryptTextFromMemory(key1, encryptionKey);

            if (string.CompareOrdinal(sysInfo.Trim('\0'), decryptedSysInfo.Trim('\0')) != 0)
            {
                throw new LPBizException("100", "Invalid System Info, unauthorized new server installation!");
            }
        }

        public static void Verify(string registrySubKey, byte[] encryptionKey, string productName, string dummyString, string key2Name, string key3Name, string key4Name, string key5Name)
        {

            byte[] key2 = (byte[])ReadRegistry(registrySubKey, key2Name);
            string decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            DateTime installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            byte[] key3 = (byte[])ReadRegistry(registrySubKey, key3Name);
            string decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            DateTime lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            byte[] key4 = (byte[])ReadRegistry(registrySubKey, key4Name);
            string decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            byte[] key5 = (byte[])ReadRegistry(registrySubKey, key5Name);
            Int64 evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            DateTime currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal(dummyString.Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            byte[] newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry(registrySubKey, key3Name, newLastRunDate);
        }

        public static void VerifyEx()
        {
            if (_isValidLicense)
                return;

            byte[] encryptionKey = new byte[] { 97, 250, 1, 5, 84, 21, 7, 63,
                                        4, 54, 87, 56, 123, 10, 3, 62,
                                        7, 9, 20, 36, 37, 21, 101, 57};

            Verify("SOFTWARE\\Leading Point\\CAS", encryptionKey, "CAS", "I am a dummy string!", "Key2", "Key3", "Key4", "Key5");


            encryptionKey = new byte[] { 98, 250, 1, 5, 84, 11, 7, 63,
                                        4, 54, 77, 56, 113, 10, 3, 62,
                                        7, 9, 20, 46, 37, 21, 101, 57};
            Verify("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", encryptionKey, "ESS", "Another dummy string!", "Val2", "Val3", "Val4", "Val5");

            encryptionKey = new byte[] { 98, 240, 1, 3, 84, 11, 7, 63,
                                        4, 54, 57, 56, 153, 10, 3, 62,
                                        6, 9, 40, 46, 37, 41, 101, 57};
            Verify("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", encryptionKey, "KDS", "Yet another one!", "Var2", "Var3", "Var4", "Var5");

            _isValidLicense = true;
        }

        private static string GetSystemInfo(string softwareName)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(RunManagementObjectSearcherQuery("Processor", "ProcessorId"));
            sb.Append(RunManagementObjectSearcherQuery("BaseBoard", "Product"));
            sb.Append(RunManagementObjectSearcherQuery("DiskDrive", "Signature"));
            sb.Append(RunManagementObjectSearcherQuery("BIOS", "Version"));

            //Remove useless characters..
            char ch;
            for (int i = sb.Length - 1; i >= 0; i--)
            {
                ch = char.ToUpper(sb[i]);

                if ((ch < 'A' || ch > 'Z') &&
                    (ch < '0' || ch > '9'))
                {
                    sb.Remove(i, 1);
                }
            }

            return sb.ToString();
        }

        private static string RunManagementObjectSearcherQuery(string tableName, string methodName)
        {
            ManagementObjectSearcher MOS = new ManagementObjectSearcher("Select * from Win32_" + tableName);
            foreach (ManagementObject MO in MOS.Get())
            {
                try
                {
                    return MO[methodName].ToString();
                }
                catch
                {
                    return "";
                }
            }
            return "";
        }

        // Key for TripleDES encryption
        private static byte[] IV = { 0, 0, 0, 0, 0, 0, 0, 0 };

        public static byte[] EncryptTextToMemory(string data, byte[] key)
        {
            try
            {
                using (MemoryStream mStream = new MemoryStream())
                {
                    using (CryptoStream cStream = new CryptoStream(mStream, new TripleDESCryptoServiceProvider().CreateEncryptor(key, IV), CryptoStreamMode.Write))
                    {
                        byte[] toEncrypt = new ASCIIEncoding().GetBytes(data);

                        cStream.Write(toEncrypt, 0, toEncrypt.Length);
                        cStream.FlushFinalBlock();

                        return mStream.ToArray();
                    }
                }
            }
            catch
            {
                return null;
            }

        }

        public static string DecryptTextFromMemory(byte[] data, byte[] key)
        {
            try
            {
                using (MemoryStream msDecrypt = new MemoryStream(data))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, new TripleDESCryptoServiceProvider().CreateDecryptor(key, IV), CryptoStreamMode.Read))
                    {
                        byte[] fromEncrypt = new byte[data.Length];
                        csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);

                        //Convert the buffer into a string and return it.
                        return new ASCIIEncoding().GetString(fromEncrypt);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        static public object ReadRegistry(string registrySubKey, string keyName)
        {
            RegistryKey key = null;
            try
            {
                key = Registry.LocalMachine.OpenSubKey(registrySubKey);
                if (key == null)
                {
                    throw new LPBizException("104", "Registry tampered!");
                }
                else
                {
                    // If the RegistryKey does not exist null is returned
                    object ret = key.GetValue(keyName.ToUpper());
                    if (ret == null)
                    {
                        throw new LPBizException("104", "Registry tampered!");
                    }

                    return ret;
                }
            }
            catch
            {
                throw new LPBizException("104", "Registry tampered!");
            }
            finally
            {
                if (key != null)
                {
                    key.Close();
                }
            }
        }

        static public bool WriteRegistry(string registrySubKey, string keyName, object value)
        {
            RegistryKey key = null;

            try
            {
                // create or open if already exits 
                key = Registry.LocalMachine.CreateSubKey(registrySubKey);
                key.SetValue(keyName.ToUpper(), value);

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (key != null)
                {
                    key.Close();
                }
            }
        }

        static private bool DeleteRegistryKey(string registrySubKey, string keyName)
        {
            RegistryKey key = null;
            try
            {
                key = Registry.LocalMachine.OpenSubKey(registrySubKey);
                if (key == null)
                {
                    return true;
                }
                else
                {
                    key.DeleteValue(keyName);
                }

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (key != null)
                {
                    key.Close();
                }
            }
        }

        static private bool DeleteRegistrySubKeyTree(string registrySubKey)
        {
            RegistryKey key = null;
            try
            {
                key = Registry.LocalMachine.OpenSubKey(registrySubKey);
                if (key != null)
                {
                    Registry.LocalMachine.DeleteSubKeyTree(registrySubKey);
                }

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (key != null)
                {
                    key.Close();
                }
            }
        }

        public static void VerifyEx1()
        {
            if (_isValidLicense) return;

            byte[] encryptionKey = new byte[] { 97, 250, 1, 5, 84, 21, 7, 63,
                                        4, 54, 87, 56, 123, 10, 3, 62,
                                        7, 9, 20, 36, 37, 21, 101, 57};

            byte[] key2 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key2");
            string decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            DateTime installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            byte[] key3 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key3");
            string decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            DateTime lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            byte[] key4 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key4");
            string decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            byte[] key5 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key5");
            Int64 evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            DateTime currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("I am a dummy string!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            byte[] newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Leading Point\\CAS", "Key3", newLastRunDate);


            encryptionKey = new byte[] { 98, 250, 1, 5, 84, 11, 7, 63,
                                        4, 54, 77, 56, 113, 10, 3, 62,
                                        7, 9, 20, 46, 37, 21, 101, 57};

            key2 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val2");
            decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            key3 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val3");
            decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            key4 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val4");
            decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            key5 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val5");
            evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("Another dummy string!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val3", newLastRunDate);


            Verify("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", encryptionKey, "ESS", "Another dummy string!", "Val2", "Val3", "Val4", "Val5");



            encryptionKey = new byte[] { 98, 240, 1, 3, 84, 11, 7, 63,
                                        4, 54, 57, 56, 153, 10, 3, 62,
                                        6, 9, 40, 46, 37, 41, 101, 57};


            key2 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var2");
            decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            key3 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var3");
            decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            key4 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var4");
            decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            key5 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var5");
            evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("Yet another one!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var3", newLastRunDate);

        }

        public static void VerifyEx2()
        {
            byte[] encryptionKey = new byte[] { 97, 250, 1, 5, 84, 21, 7, 63,
                                        4, 54, 87, 56, 123, 10, 3, 62,
                                        7, 9, 20, 36, 37, 21, 101, 57};

            byte[] key2 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key2");
            string decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            DateTime installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            byte[] key3 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key3");
            string decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            DateTime lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            byte[] key4 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key4");
            string decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            byte[] key5 = (byte[])ReadRegistry("SOFTWARE\\Leading Point\\CAS", "Key5");
            Int64 evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            DateTime currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("I am a dummy string!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            byte[] newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Leading Point\\CAS", "Key3", newLastRunDate);


            encryptionKey = new byte[] { 98, 250, 1, 5, 84, 11, 7, 63,
                                        4, 54, 77, 56, 113, 10, 3, 62,
                                        7, 9, 20, 46, 37, 21, 101, 57};

            key2 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val2");
            decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            key3 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val3");
            decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            key4 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val4");
            decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            key5 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val5");
            evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("Another dummy string!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", "Val3", newLastRunDate);


            Verify("SOFTWARE\\Microsoft\\.NETFramework\\v4.0.30319", encryptionKey, "ESS", "Another dummy string!", "Val2", "Val3", "Val4", "Val5");



            encryptionKey = new byte[] { 98, 240, 1, 3, 84, 11, 7, 63,
                                        4, 54, 57, 56, 153, 10, 3, 62,
                                        6, 9, 40, 46, 37, 41, 101, 57};


            key2 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var2");
            decryptedInstallationDate = DecryptTextFromMemory(key2, encryptionKey);
            installationDate = new DateTime(long.Parse(decryptedInstallationDate));

            key3 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var3");
            decryptedLastRunDate = DecryptTextFromMemory(key3, encryptionKey);
            lastRunDate = new DateTime(long.Parse(decryptedLastRunDate));

            key4 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var4");
            decryptedDummyString = DecryptTextFromMemory(key4, encryptionKey);

            key5 = (byte[])ReadRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var5");
            evaluationDays = (Int64.Parse(DecryptTextFromMemory(key5, encryptionKey))) / (Int64)95742685483;

            currentDate = DateTime.Now;

            if (lastRunDate > currentDate)
            {
                throw new LPBizException("101", "System date is tampered with!");
            }

            if (installationDate.AddDays(evaluationDays) < currentDate)
            {
                throw new LPBizException("102", "Evaluation period has ended!");
            }

            if (string.CompareOrdinal("Yet another one!".Trim('\0'), decryptedDummyString.Trim('\0')) != 0)
            {
                throw new LPBizException("103", "Invalid and tampered registry info!");
            }

            newLastRunDate = EncryptTextToMemory(currentDate.Ticks.ToString(), encryptionKey);
            WriteRegistry("SOFTWARE\\Microsoft\\ASP.NET\\4.0.30319.0", "Var3", newLastRunDate);

        }
    }
}

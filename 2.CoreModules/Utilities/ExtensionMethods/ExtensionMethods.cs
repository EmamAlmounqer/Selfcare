using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LP.Core.Utilities.ExtensionMethods
{
    public static class ExtensionMethods
    {
        // Deep clone 
        public static T DeepClone<T>(this T a)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, a);
                stream.Position = 0;
                return (T)formatter.Deserialize(stream);
            }
        }
        public static string ToMessageAndCompleteStacktrace(this Exception exception)
        {
            Exception e = exception;
            StringBuilder s = new StringBuilder();
            while (e != null)
            {
                s.AppendLine("Exception type: " + e.GetType().FullName);
                s.AppendLine("Message       : " + e.Message);
                s.AppendLine("Stacktrace:");
                s.AppendLine(e.StackTrace);
                s.AppendLine();
                e = e.InnerException;
            }
            return s.ToString();
        }
        public static byte[] SerilizeToBinary<T>(this T a)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, a);
                stream.Position = 0;
                return stream.ToArray();
            }
        }

        public static T DeserializeFromBinary<T>(this T a, byte[] array)
        {
            using (MemoryStream stream = new MemoryStream(array))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                stream.Position = 0;
                return (T)formatter.Deserialize(stream);
            }
        }

        public static bool ConvertToBoolean(this string a)
        {
            bool result;
            if (bool.TryParse((string)a, out result))
            {
                return result;
            }
            return false;
        }

        public static T GetValue<T>(this Dictionary<string, string> dictionary, string keyName, bool returnDefaultIfNotFound = false) where T : IConvertible
        {
            string type = typeof(T).Name;
            TypeCode typecode = (TypeCode)Enum.Parse(typeof(TypeCode), type);

            if (!dictionary.ContainsKey(keyName))
            {
                if (returnDefaultIfNotFound)
                {
                    return default(T);
                }
                else
                {
                    throw new ArgumentException(string.Format("Key {0} not found in the provided dictionary", keyName));
                }
            }

            return (T)Convert.ChangeType(dictionary[keyName], typecode);
        }
        public static bool IsNumber(this string s)
        {
            return s.All(char.IsDigit);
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
        public static string RemoveSpaces(this string s)
        {
            return s.Replace(" ", "");
        }
        public static T To<T>(this object input) where T : IConvertible
        {
            string type = typeof(T).Name;
            TypeCode typecode;
            if (!Enum.TryParse(type, out typecode))
                throw new ArgumentException("Could not convert!");
            return (T)Convert.ChangeType(input, typecode);
        }


        public static T ConvertToEnum<T>(this string value)
        {
            if (typeof(T).BaseType != typeof(Enum))
            {
                throw new InvalidCastException();
            }
            if (Enum.IsDefined(typeof(T), value) == false)
            {
                throw new InvalidCastException();
            }
            return (T)Enum.Parse(typeof(T), value);
        }

        public static int ToInt(this string value)
        {

            int Result;
            if (int.TryParse(value, out Result))
            {
                return Result;
            }

            throw new FormatException(value + " is not valid integer format");

        }
        public static string ToString2(this decimal[] some)
        {
            string ReturnResult = string.Empty;

            foreach (var d in some)
            {
                ReturnResult += ((Int64)d).ToString() + ",";
            }
            return ReturnResult.TrimEnd(',');
        }
        public static string ToString2(this decimal?[] some)
        {
            string ReturnResult = string.Empty;

            foreach (var d in some)
            {
                if (d != null)
                    ReturnResult += ((Int64)d).ToString() + ",";
            }
            return ReturnResult.TrimEnd(',');
        }       
    }
}

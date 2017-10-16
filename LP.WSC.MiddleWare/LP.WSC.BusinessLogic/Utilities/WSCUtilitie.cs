using System;
using System.ComponentModel;
using System.Net;
using System.Web;

namespace LP.WSC.BusinessLogic.Utilities
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class WSCEnumAttribute : Attribute
    {
        public WSCEnumAttribute(string value)
        {
            this.Value = value;
        }

        public string Value { get; private set; }
    }

    public struct Described<T> where T : struct
    {
        private T _value;

        public Described(T value)
        {
            _value = value;
        }

        /// <summary>
        ///  Get the Description attribute of an item.
        /// </summary>
        /// <returns>The string from the Description attribute.</returns>
        public override string ToString()
        {
            try
            {
                string text = _value.ToString();
                object[] attr = typeof(T).GetField(text).GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attr.Length == 1)
                {
                    text = ((DescriptionAttribute)attr[0]).Description;
                }
                return text;
            }
            catch
            {
                return "";
            }
        }

        public static implicit operator Described<T>(T value)
        {
            return new Described<T>(value);
        }

        public static implicit operator T(Described<T> value)
        {
            return value._value;
        }
    }

    public class NumberFormatter
    {
        private const string POINT = ".";
        private const string ZERO = "0";

        /// <summary>
        /// Rounds off any decimal value to 3 places after the decimal point, e.g. 2.4 will be returned as 2.400.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public static string RoundOffTo3PlacesAfterDecimalPoint(decimal amount, int decimalpoint = 3)
        {
            string strAmount = Decimal.Round(amount, decimalpoint).ToString();

            string[] arrAmount = strAmount.Split(POINT.ToCharArray());
            string postDecimalValue = string.Empty;

            if (arrAmount != null)
            {
                if (arrAmount.Length >= 2)
                {
                    postDecimalValue = arrAmount[1];

                    switch (postDecimalValue.Length)
                    {
                        case 1:
                            strAmount += ZERO + ZERO;
                            break;

                        case 2:
                            if (decimalpoint == 3)
                                strAmount += ZERO;
                            break;
                    }
                }
                else
                {
                    strAmount += POINT + ZERO + ZERO + ZERO;
                }
            }

            return strAmount;
        }
    }

    public class WSCGetLocalMachineIpAddress
    {
        #region PRIVATE VARIABLES

        private const string SELF_IP_ADDRESS = "127.0.0.1";

        #endregion PRIVATE VARIABLES

        #region PUBLIC METHODS

        /// <summary>
        /// Gets the IP Address of the local machine.
        /// </summary>
        /// <returns></returns>
        public static string GetIpAddress()
        {
            string userIpAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

            // Handle the situation if someone is accessing the application from the UI server itself
            // Here, the IP will map to "127.0.0.1"
            if ((userIpAddress == SELF_IP_ADDRESS))
            {
                // First get the host name of local machine.
                string strHostName = Dns.GetHostName();

                // Then using host name, get the IP address list..
                IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);

                IPAddress[] addr = ipEntry.AddressList;

                if (addr != null)
                    userIpAddress = addr.GetValue(0).ToString();
            }

            return userIpAddress;
        }

        /// <summary>
        /// Gets the IP Address of the local machine for a windows based application.
        /// </summary>
        /// <returns></returns>
        public static string GetIpAddressForWindowsApp()
        {
            string userIpAddress = string.Empty;

            // First get the host name of local machine.
            string strHostName = Dns.GetHostName();

            // Then using host name, get the IP address list..
            IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);

            IPAddress[] addr = ipEntry.AddressList;

            if (addr != null)
                userIpAddress = addr.GetValue(0).ToString();

            return userIpAddress;
        }

        #endregion PUBLIC METHODS
    }
}
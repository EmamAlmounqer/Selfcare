using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.NobillCommunicator
{
    public class NobillCustomerDetails
    {
        private static string userName = ConfigurationManager.AppSettings["NobillCallsServiceUserName"] ?? "apita_test";
        private static string password = ConfigurationManager.AppSettings["NobillCallsServicePassword"] ?? "Api@2020!";
        private static string NobillURL = ConfigurationManager.AppSettings.Get("NobillCallsURL");

        private static string RemainingBalanceCounterId = ConfigurationManager.AppSettings.Get("REMAINING_BALANCE_COUNTERID");
        private static string VmPrepaidTackingUsageCounterId = ConfigurationManager.AppSettings.Get("VM_PREPAID_TACKING_USAGE_COUNTERID");


        private const string QUESTION = "?";
        private const string AMPERSAND = "&";
        private const string EQUALS = "=";
        private const string COMMA = ",";
        private const int SEC_TO_MIN = 60;
        private const string ZERO = "0";
        public static string AGGREGATED = "Aggregated";
        public static string TYPE_TIME = "time";
        public static string TYPE_INTEGER = "integer";

        public static int GetCustomer(string MSISDN, out VMNobillAPIs.CustomerDetails customerDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {

                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetCustomer(MSISDN, out customerDetails);
            }
            return result;
        }

        public static int GetCustomerData(string MSISDN, out VMNobillAPIs.CustomerData customerDataDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetCustomerData(MSISDN, out customerDataDetails);
            }
            return result;
        }

        public static int GetCustomerByIMSI(string IMSI, out VMNobillAPIs.CustomerDetails customerDetailsBYIMSI)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetCustomerByIMSI(IMSI, out customerDetailsBYIMSI);
            }
            return result;
        }

        public static int GetSubscribtionDataByImsi(string IMSI, out VMNobillAPIs.SubscribtionData customerDetailsBYIMSI)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetSubscribtionDataByImsi(IMSI, out customerDetailsBYIMSI);
            }
            return result;
        }
        public static bool ModifyUserProfileData(string customerNo, ModifyCustomerData methodName, string value)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.modifyCustomerData(customerNo, methodName.ToString(), value);
            }

            return (result == 0);
        }

        public static int SetProperty(string customerNo, string propertyName, bool value)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.SetProperty(customerNo, propertyName, value);
            }

            return result;
        }

        public static int GetPropertyValue(string customerNo, string propertyName, out string value)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.GetPropertyValue(customerNo, propertyName, out value);
            }

            return result;
        }

        public static int GetPropertiseData(string customerNO, out PropertiesValues propertiesDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //customerNO = "79675";
                result = serviceInstance.GetPropertiesValues(customerNO, out propertiesDetails);
            }
            return result;
        }

        public static int GetCustomerServiceData(string MSISDN, out CustomerServiceData CustomerServicDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetCustomerServiceData(MSISDN, out CustomerServicDetails);
            }
            return result;
        }

        public static int GetSimeData(string MSISDN, out SIMData simDataDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.GetSimData(MSISDN, out simDataDetails);
            }
            return result;
        }

        public static bool GetListCustomerServicesData(string MSISDN, string serviceName, out int returnValue)
        {
            bool result = false;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.ListOfCustomerServices(MSISDN, serviceName, out returnValue);
            }
            return result;
        }

        public static bool GetCustomerServicesList(string msisdn, out string[] customerServices, out int returnValue)
        {
            bool result = false;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.GetCustomerServicesList(msisdn, out customerServices, out returnValue);
            }
            return result;
        }

        public static int GetSubscribtionData(string MSISDN, out SubscribtionData subscribtionDataDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.GetSubscribtionData(MSISDN, out subscribtionDataDetails);

            }
            return result;
        }

        public static int GetAccountData(string MSISDN, out AccountData accountDataDetails)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                //MSISDN = "96898400515";
                result = serviceInstance.GetAccountData(MSISDN, out accountDataDetails);
            }
            return result;
        }


        private static double ConvertBytesToMegabytes(long bytes)
        {
            return (bytes / 1024f) / 1024f;
        }

        public static string FormatBytes(long bytes)
        {
            string[] Suffix = { "KB", " MB", " GB", " TB" };
            int x = 0;
            decimal dblSByte = bytes;
            if (bytes > 1024)
            {
                for (int i = 0; (bytes / 1024) > 0; i++, bytes /= 1024)
                {
                    dblSByte = Convert.ToDecimal(((decimal)bytes / (decimal)1024));
                    x = i;
                }
            }
            return String.Format("{0:0.00}{1}", dblSByte, Suffix[x]);
        }

        public static int ModifySubscription(string msisdn, SubscribtionPropertyName propertyName, SubscibtionPropertyValue value)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.modifySubscribtion(msisdn, propertyName.ToString(), value.ToString());
            }

            return result;
        }

        public static int AddCustomerService(string msisdn, string csName)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.AddCustomerService(msisdn, csName);
            }

            return result;
        }

        public static int ModifyCustomerService(string msisdn, string serviceName, string propertyName, string value)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.ModifyCustomerService(msisdn, serviceName, propertyName, value);
            }

            return result;
        }

        public static int RemoveCustomerService(string msisdn, string csName)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.RemoveCustomerService(msisdn, csName);
            }

            return result;
        }

        public static int GetCreditTransferValueByServiceName(string msisdn, CreditTransferItem item, string serviceName, out string itemValue)
        {
            int result;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.GetCreditTransferValueByServiceName(msisdn, item.ToString(), serviceName, out itemValue,out string pin);
            }

            return result;

        }

        public string GetCounterValue(string msisdn, int counterID)
        {
            using (VMNobillAPIs.NobillCallsEndpointService client = new VMNobillAPIs.NobillCallsEndpointService())
            {
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                VMNobillAPIs.Counter[] counters = null;
                client.PreAuthenticate = true;
                if (client.GetAccountCounters(msisdn, out counters) == 0)
                {
                    foreach (VMNobillAPIs.Counter counter in counters)
                    {
                        if (counter.ID == counterID.ToString())
                        {
                            return counter.CounterValue;
                        }
                    }
                }
            }

            throw new Exception(string.Format("Failed to fetch account counters for msisdn: {0}, countName: {1}", msisdn, counterID));
        }

        public bool AdjustCounterBalance(string msisdn, decimal amount, int counterID, string adjustmentReason, string comments)
        {
            using (VMNobillAPIs.NobillCallsEndpointService client = new VMNobillAPIs.NobillCallsEndpointService())
            {
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.PreAuthenticate = true;
                //comments: free text like payment order id, payment receipt number
                if (client.AdjustCounterBalance(msisdn, amount, counterID, adjustmentReason, comments) != 0)
                {
                    throw new Exception(string.Format("Unable to Adjust counter balance for msisdn: {0}, counterID: {1}, AdjustmentReason: {2}, Amount : {3}", msisdn, counterID, adjustmentReason, amount));
                }
                return true;
            }
        }



        public static int CallUnBarring(string MSISDN, string csName, BarringType barringType, string numberOrGroup)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                
                result = serviceInstance.CallUnBarring(MSISDN, csName, barringType.ToString(), numberOrGroup);
            }
            return result;
        }

        

    }
    public enum BarringType
    {

        /// <remarks/>
        NotSet,

        /// <remarks/>
        Country,

        /// <remarks/>
        Number,
    }
    public enum SubscribtionPropertyName
    {

        /// <remarks/>
        phoneno,

        /// <remarks/>
        locale,

        /// <remarks/>
        sendpostcallbalance,

        /// <remarks/>
        spokenlocale,

        /// <remarks/>
        password,

        /// <remarks/>
        expiry_date,

        /// <remarks/>
        status,

        /// <remarks/>
        subscriptiontype,

        /// <remarks/>
        blocked,

        /// <remarks/>
        unbarrefill,

        /// <remarks/>
        sharing_allowed,
    }

    public enum ModifyCustomerData
    {

        /// <remarks/>
        cellphone,

        /// <remarks/>
        email,

        /// <remarks/>
        firstname,

        /// <remarks/>
        lastname,

        /// <remarks/>
        birthdate,

        /// <remarks/>
        homephone,
    }
    public enum SubscibtionPropertyValue
    {

        /// <remarks/>
        en_GB,

        /// <remarks/>
        ar,

        /// <remarks/>
        en_NZ,
        /// <remarks/>
        en,
        /// <remarks/>
        ar_SA,

        /// <remarks/>
        ur,

        /// <remarks/>
        hi,

        /// <remarks/>
        bn,

        /// <remarks/>
        ml,

        /// <remarks/>
        True,

        /// <remarks/>
        False,

        /// <remarks/>
        yes,

        /// <remarks/>
        no,

        /// <remarks/>
        activeInUse,

        /// <remarks/>
        Frozen,

        /// <remarks/>
        Cold,

        /// <remarks/>
        ms,

        /// <remarks/>
        tl,

        /// <remarks/>
        zh,

        /// <remarks/>
        id,

        /// <remarks/>
        vi,

        /// <remarks/>
        ne,

        /// <remarks/>
        blockall,

        /// <remarks/>
        blockchargeactivity,

        /// <remarks/>
        unblock,

        /// <remarks/>
        Cooling,
    }
    public enum CreditTransferItem
    {

        /// <remarks/>
        p_pin,

        /// <remarks/>
        p_maxamount,

        /// <remarks/>
        pin,

        /// <remarks/>
        maxamount,
    }
}
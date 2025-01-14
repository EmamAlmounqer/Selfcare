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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.modifyCustomerData(customerNo, methodName, value);
            }

            return (result == 0);
        }

        public static int SetProperty(string customerNo, string propertyName, bool value)
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.SetProperty(customerNo, propertyName, value);
            }

            return result;
        }

        public static int GetPropertyValue(string customerNo, string propertyName, out string value)
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetPropertyValue(customerNo, propertyName, out value);
            }

            return result;
        }

        public static int GetPropertiseData(string customerNO, out PropertiesValues propertiesDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                //MSISDN = "96898400515";
                result = serviceInstance.GetSimData(MSISDN, out simDataDetails);
            }
            return result;
        }

        public static bool GetListCustomerServicesData(string MSISDN, string serviceName, out int returnValue)
        {
            bool result = false;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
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
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetCustomerServicesList(msisdn, out customerServices, out returnValue);
            }
            return result;
        }

        public static int GetSubscribtionData(string MSISDN, out SubscribtionData subscribtionDataDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                //MSISDN = "96898400515";
                result = serviceInstance.GetSubscribtionData(MSISDN, out subscribtionDataDetails);
                //result = GetLastCalledNumbers("");
                //APIsProxyCommunicator.NobillCalls.Counter[] counters = null;
                //result =  GetRemainingFreeMinutesAndSms("",out   counters);
            }
            return result;
        }

        public static int GetAccountData(string MSISDN, out AccountData accountDataDetails)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                //MSISDN = "96898400515";
                result = serviceInstance.GetAccountData(MSISDN, out accountDataDetails);
            }
            return result;
        }

       // public static AccountCounterResponse GetRemainingFreeMinutesAndSms(string MSISDN, out Counter[] counters, eSubscriptionType subscriptionType)
       // {
       //     AccountCounterResponse objAccountCounterResponse = null;
       //     int result = -1;
       //     using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
       //     {
       //         serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
       //         //MSISDN = "96898400515";
       //         //List<Counter> m = new List<Counter>();

       //         result = serviceInstance.GetAccountCounters(MSISDN, out counters);
       //         List<Counter> AllData = counters.ToList();
       //         objAccountCounterResponse = CalculateRemainingFreeMinAndSms(AllData, subscriptionType);
       //     }
       //     return objAccountCounterResponse;
       // }

       // private static AccountCounterResponse CalculateRemainingFreeMinAndSms(List<Counter> responseArr, eSubscriptionType subscriptionType)
       // {
       //     //AccountCounterResponse objAccountCounterResponse = null;

       //     string freeMin = ZERO;
       //     string freeSms = ZERO;
       //     string Balance = ZERO;
       //     string SMS = ZERO;
       //     string Data = ZERO;
       //     string counterType = ZERO;
       //     string OriginalData = ZERO;
       //     string Roaming = ZERO;
       //     string OriginalRoaming = ZERO;
       //     string OriginalSMS = ZERO;
       //     string TackingUsage = ZERO; 
       //     //List<string> fields = responseArr.Select(responseArr.ID => responseArr.ToString()).ToList();
       //     foreach (Counter newstr in responseArr)
       //     {
       //         //string[] tempArr = newstr.CounterValue.Split(COMMA.ToCharArray());
       //         if (subscriptionType == eSubscriptionType.Prepaid)
       //         {
       //             if (newstr.ID == VmPrepaidTackingUsageCounterId && newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.amount)
       //             {
       //                 TackingUsage = newstr.CounterValue;
       //             }

       //             if (newstr.ID == RemainingBalanceCounterId && newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.amount)
       //             {
       //                 Balance = newstr.CounterValue;
       //             }

       //             if (newstr.Name.Contains(AGGREGATED) && newstr.Name.Contains(TYPE_TIME))
       //             {
       //                 freeMin = newstr.CounterValue;
       //                 if (!string.IsNullOrEmpty(freeMin))
       //                 {
       //                     int timeInSec = int.Parse(freeMin);
       //                     int timeInMin = timeInSec / SEC_TO_MIN;
       //                     freeMin = timeInMin.ToString();
       //                     counterType = newstr.Type.ToString();
       //                 }
       //             }
       //             //else if (newstr.Name.Contains("SMS") && newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.integer)
       //             //{
       //             //    freeSms = (Convert.ToInt32(freeSms) + Convert.ToInt32(newstr.CounterValue)).ToString();
       //             //    counterType = newstr.Type.ToString();
       //             //}

       //             if (newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.data && !newstr.Name.ToLower().Contains("roaming") && !newstr.Name.ToLower().Contains("tracking"))
       //             {
       //                 if(newstr.initialBalance != null) 
       //                OriginalData = (Convert.ToInt64(OriginalData) + Convert.ToInt64(newstr.initialBalance)).ToString();

       //                 if (newstr.CounterValue != null) 
       //                 Data = (Convert.ToInt64(Data) + Convert.ToInt64(newstr.CounterValue)).ToString();
       //             }

       //             if (newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.data && newstr.Name.ToLower().Contains("roaming") && !newstr.Name.ToLower().Contains("tracking"))
       //             {
       //                 if (newstr.initialBalance != null)
       //                     OriginalRoaming =  (Convert.ToInt64(OriginalRoaming) +Convert.ToInt64(newstr.initialBalance)).ToString();

       //                 if (newstr.CounterValue != null)
       //                    Roaming  = (Convert.ToInt64(Roaming) + Convert.ToInt64(newstr.CounterValue)).ToString();
       //             }

       //             if (newstr.Name.ToLower().Contains("sms") && !newstr.Name.ToLower().Contains("tracking") && newstr.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.integer)
       //             {
       //                 if (newstr.initialBalance != null) 
       //               OriginalSMS = (Convert.ToInt32(OriginalSMS) + Convert.ToInt32(newstr.initialBalance)).ToString();

       //                 if (newstr.CounterValue != null) 
       //                 SMS = (Convert.ToInt32(SMS) + Convert.ToInt32(newstr.CounterValue)).ToString();
       //                 counterType = newstr.Type.ToString();
       //             }
       //         }
       //         //else
       //         //{
       //         //    if (newstr.ID == "100")
       //         //    {
       //         //        Balance = newstr.CounterValue;
       //         //    }
       //         //    if (newstr.ID == "13")
       //         //    {
       //         //        SMS = (int.Parse(SMS) + int.Parse(newstr.CounterValue)).ToString();
       //         //    }
       //         //    if (newstr.ID == "103")
       //         //    {
       //         //        Data = (int.Parse(Data) + long.Parse(newstr.CounterValue)).ToString();
       //         //    }
       //         //}
       //     }
       ////      Data = FormatBytes(long.Parse(Data));

       //     AccountCounterResponse objAccountCounterResponse = new AccountCounterResponse();
       //     objAccountCounterResponse.Type = DataContracts.CounterType.integer;// (Virgin.WSC.Core.Types.CounterType)Virgin.WSC.Core.Types.CounterType.Parse(typeof(Virgin.WSC.Core.Types.CounterType), counterType);
       //     if (!string.IsNullOrEmpty(freeMin))
       //     {
       //         objAccountCounterResponse.RemainingFreeMinutes = freeMin;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingFreeMinutes = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(freeSms))
       //     {
       //         objAccountCounterResponse.RemainingFreeSms = freeSms.Trim();
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingFreeSms = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(SMS))
       //     {
       //         objAccountCounterResponse.RemainingSMS = SMS.Trim();
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingSMS = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(Balance))
       //     {
       //         objAccountCounterResponse.RemainingBalance = Balance;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingBalance = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(Data))
       //     {
       //         objAccountCounterResponse.RemainingData = Data;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingData = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(OriginalData))
       //     {
       //         objAccountCounterResponse.OriginalData = OriginalData;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.OriginalData = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(OriginalSMS))
       //     {
       //         objAccountCounterResponse.OriginalSMS = OriginalSMS;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.OriginalSMS = ZERO;
       //     }

       //     if (!string.IsNullOrEmpty(OriginalRoaming))
       //     {
       //         objAccountCounterResponse.OriginalRoaming = OriginalRoaming;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.OriginalRoaming = ZERO;
       //     }
       //     if (!string.IsNullOrEmpty(Roaming))
       //     {
       //         objAccountCounterResponse.RemainingRoaming = Roaming;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.RemainingRoaming = ZERO;
       //     }

       //     if (!string.IsNullOrEmpty(TackingUsage))
       //     {
       //         objAccountCounterResponse.TackingUsage = TackingUsage;
       //     }
       //     else
       //     {
       //         objAccountCounterResponse.TackingUsage = ZERO;
       //     }
       //     //objAccountCounterResponse.Type= objAccountCounterResponse.Type

       //     return objAccountCounterResponse;
       // }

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

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.modifySubscribtion(msisdn, propertyName, value);
            }

            return result;
        }

        public static int AddCustomerService(string msisdn, string csName)
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.AddCustomerService(msisdn, csName);
            }

            return result;
        }

        public static int ModifyCustomerService(string msisdn, string serviceName, string propertyName, string value)
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.ModifyCustomerService(msisdn, serviceName, propertyName, value);
            }

            return result;
        }

        public static int RemoveCustomerService(string msisdn, string csName)
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.RemoveCustomerService(msisdn, csName);
            }

            return result;
        }

        public static int GetCreditTransferValueByServiceName(string msisdn, CreditTransferItem item, string serviceName, out string itemValue) 
        {
            int result;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetCreditTransferValueByServiceName(msisdn, item, serviceName, out itemValue);
            }

            return result;
        
        }

        public string GetCounterValue(string msisdn, int counterID)
        {
            using (VMNobillAPIs.NobillCalls client = new VMNobillAPIs.NobillCalls())
            {
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                VMNobillAPIs.Counter[] counters = null;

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
            using (VMNobillAPIs.NobillCalls client = new VMNobillAPIs.NobillCalls())
            {
                client.Credentials = new System.Net.NetworkCredential(userName, password);

                //comments: free text like payment order id, payment receipt number
                if (client.AdjustCounterBalance(msisdn, amount, counterID, adjustmentReason, comments) != 0)
                {
                    throw new Exception(string.Format("Unable to Adjust counter balance for msisdn: {0}, counterID: {1}, AdjustmentReason: {2}, Amount : {3}", msisdn, counterID, adjustmentReason, amount));
                }
                return true;
            }
        }

        public static int CallBarring(string MSISDN, string csName, BarringType barringType, string numberOrGroup)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.CallBarring(MSISDN, csName, barringType, numberOrGroup);
            }
            return result;
        }

      

        public static int CallUnBarring(string MSISDN, string csName, BarringType barringType, string numberOrGroup)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.CallUnBarring(MSISDN, csName, barringType, numberOrGroup);
            }
            return result;
        }

        public static int CallBarringList(string MSISDN, string csName, out BarringGroupsDTO barringGroupsDTO)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.CallBarringList(MSISDN, csName, out barringGroupsDTO);
            }
            return result;
        }


       
    }
}
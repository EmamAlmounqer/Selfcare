using System;
using System.Configuration;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.VMNobillAPIs;

namespace LP.WSC.BusinessLogic.Modules.Nobill
{
    public static class CommonAPIs
    {
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");

        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public static bool SendSMS(string sourcePhone, string destinationPhone, string message, bool isArabic)
        {
            int result = -1;
            try
            {
                using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
                {
                    string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
                    string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");
                    serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                    //if (isArabic)
                    //    message = Microsoft.JScript.GlobalObject.encodeURIComponent(message);

                    result = serviceInstance.SendHTTPSMS(sourcePhone, destinationPhone, message, isArabic);
                }
                return (result == 0);
            }
            catch (Exception ex)
            {
                LPLogger.Information("SendSMS:" + sourcePhone + "," + destinationPhone);
                LPLogger.Error(ex);
                return false;
            }
        }

        public static int reservEvent(string MSISDN, int eventID, out int reservedID)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.ReserveEvent(MSISDN, eventID, out  reservedID);
            }
            return result;
        }

        public static int ChargeReservedEvent(string MSISDN, int reservedID)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.ChargeReservedEvent(MSISDN, reservedID);
            }

            return result;
        }

        public static int ReplacePhoneNumber(string OldMSISDN, string NewMSISDN)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.ReplacePhoneNumber(OldMSISDN, NewMSISDN);
            }
            return result;
        }

        public static int cancelReservation(string MSISDN, int reservedID)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.CancelReservation(MSISDN, reservedID);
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

        public static Counter[] GetAccountCounters(string msisdn)
        {
            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            Counter[] counters = null;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                //if (isArabic)
                //    message = Microsoft.JScript.GlobalObject.encodeURIComponent(message);

                var result = serviceInstance.GetAccountCounters(msisdn, out counters);
            }
            return counters;
        }
    }
}
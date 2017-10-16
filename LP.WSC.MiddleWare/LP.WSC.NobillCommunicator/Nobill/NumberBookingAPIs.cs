using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;

namespace LP.WSC.NobillCommunicator
{
    public static class NumberBookingAPIs
    {
        private static string userName = ConfigurationManager.AppSettings["NobillCallsServiceUserName"]??"wsc";
        private static string password = ConfigurationManager.AppSettings["NobillCallsServicePassword"]??"p@ssw0rd";

        public static NumberManagementCalls.Response GetRandomNumbers(string searchPattern, int pageSize)
        {
            NumberManagementCalls.Response response = null;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                //  serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                response = serviceInstance.GetRandomNumbers(searchPattern, pageSize);
            }
            return response;
        }

        public static NumberManagementCalls.Response SearchNumber(string searchPattern,int pageSize,int pageIndex)
        {
            NumberManagementCalls.Response response = null;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                // serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                response = serviceInstance.SearchFreeNumbers(searchPattern,pageSize, pageIndex);
            }

            return response;
        }

        public static int ReserveSpecialNumber(string customerNo, string firstPhoneNo)
        {
            int responseCode;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
              //  serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                responseCode = serviceInstance.ReserveSpecialNumber(Convert.ToInt32(customerNo), firstPhoneNo);
            }

            return responseCode;
        }

        public static int UnReserveNumber(string firstPhoneNo)
        {
            int responseCode;

            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
              //  serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                responseCode = serviceInstance.UnReserveNumber(firstPhoneNo);
            }
            return responseCode;
        }
    }
}
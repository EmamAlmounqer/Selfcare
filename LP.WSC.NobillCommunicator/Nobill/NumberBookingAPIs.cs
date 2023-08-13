using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using static LP.WSC.NobillCommunicator.NumberBookingAPIs;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.NobillCommunicator
{
    public static class NumberBookingAPIs
    {
        private static string userName = ConfigurationManager.AppSettings["NobillCallsServiceUserName"] ?? "apita_test";
        private static string password = ConfigurationManager.AppSettings["NobillCallsServicePassword"] ?? "Api@2020!";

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



        public static NumberManagementCalls.Response GetAndReserveFreeNumber(int category,string APIName , string SessionId , string email )
        {
            NumberManagementCalls.Response response = null;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                using (new OperationContextScope(serviceInstance.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("APIName", "http://tempuri.org", APIName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("SessionId", "http://tempuri.org", SessionId));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("email", "http://tempuri.org", email));
                    response = serviceInstance.GetAndReserveFreeNumber(category);
                }
              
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



        public static NumberResponse GetNumberDetails(string MSISDN)
        {
            NumberResponse responseCode;

            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                //  serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                responseCode = serviceInstance.GetNumberDetails(MSISDN);
            }
            return responseCode;
        }


        public static NumberManagementCalls.Response SearchNumbersWithVanity(string searchPattern,int[] lstVanityIds, int pageSize, int pageIndex)
        {
            NumberManagementCalls.Response response = null;
           
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                response = serviceInstance.SearchNumbersWithVanity(searchPattern,lstVanityIds, pageSize, pageIndex);
            }
            
            
            return response;
        }


        public static NumberManagementCalls.Response GetRandomNumbersWithVanity(string searchPattern, int[] lstVanityIds, int pageSize)
        {
            NumberManagementCalls.Response response = null;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                response = serviceInstance.GetRandomNumbersWithVanity(searchPattern, lstVanityIds, pageSize);
            }
            return response;
        }

        public static int ReserveVanityNumber(string MSISDN, int vanity)
        {
            int responseCode;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                responseCode = serviceInstance.ReserveVanityNumber(MSISDN, vanity);
            }

            return responseCode;
        }

        public static NumberManagementCalls.Response SearchNumbersWithVanityPages(string searchPattern , LP.WSC.NobillCommunicator.NumberManagementCalls.VanityLevelRequest[] lstVanityIds)
        {
            NumberManagementCalls.Response response =null;
            using (NumberManagementCalls.NumberManagementCallsClient serviceInstance = new NumberManagementCalls.NumberManagementCallsClient())
            {
                response = serviceInstance.SearchNumbersWithVanityPages(searchPattern, lstVanityIds);
            }

            return response;
        }
    }


  
}
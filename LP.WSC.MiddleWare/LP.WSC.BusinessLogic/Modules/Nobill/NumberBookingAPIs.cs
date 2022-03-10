using System.Configuration;
using LP.WSC.BusinessLogic.VMNobillAPIs;

namespace LP.WSC.BusinessLogic.Modules.Nobill
{
    public static class NumberBookingAPIs
    {
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");

        public static collectionData[] GetAvailableNumbers(string searchPattern, string maxNumbersToDisplay, string vanityLevelId, out int responseCode)
        {
            collectionData[] numberCollection = null;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                numberCollection            = serviceInstance.GetAvilableNumbers(searchPattern, maxNumbersToDisplay, vanityLevelId, out responseCode);
            }

            return numberCollection;
        }

        public static int ReserveSpecialNumber(string customerNo, string firstPhoneNo, string lastPhoneNo)
        {
            int responseCode;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                responseCode                = serviceInstance.ReserveSpecialNumber(customerNo, firstPhoneNo, lastPhoneNo);
            }

            return responseCode;
        }

        public static int UnReserveNumber(string firstPhoneNo, string lastPhoneNo)
        {
            int responseCode;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                responseCode = serviceInstance.UnReserveNumber(firstPhoneNo, lastPhoneNo);
            }

            return (responseCode);
        }
    }
}
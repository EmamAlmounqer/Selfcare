using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Configuration;


namespace LP.WSC.NobillCommunicator
{
    public static class CreditManagementAPIs
    {
        private static string userName = ConfigurationManager.AppSettings["NobillCallsServiceUserName"] ?? "apita_test";
        private static string password = ConfigurationManager.AppSettings["NobillCallsServicePassword"] ?? "Api@2020!";

        public const int NobillSuccessCode = 0;

        public static int voucherRefill(string MSISDN, string voucherPin, out VoucherRefill voucherRefillDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.Voucherrefill(MSISDN, voucherPin, out voucherRefillDetails);
            }
            return result;
        }
      
        public static int GetVoucherDetails(string voucherCode, out Voucher voucher)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetVoucherDetails(voucherCode, out voucher);
            }
            return result;
        }
        public static int GetCreditTransferPasswordAndMaxAmount(string MSISDN, out CustomerServiceData customerServiceDataDetails)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetCustomerServiceData(MSISDN, out customerServiceDataDetails);
            }
            return result;
        }

        public static int transferMoney(string fromMSISDN, string toMSISDN, string money, string currency, string reason)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                string NUMBER_REPLACEMENT_SMS_SENDING_PHONE = ConfigurationManager.AppSettings["REGISTRATION_SMS_SENDING_PHONE"];
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                result = serviceInstance.TransferCredite(fromMSISDN, toMSISDN, money, currency, reason);
            }
            return result;
        }

        public static int AccountAdjustment(string MSISDN, decimal amount, string transactionNumber, string adjustmentReason, string adjustmentType,string comment)
        {
            int result = 0;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.AdjustAccountByReasonIdempotent(MSISDN, amount, transactionNumber, adjustmentReason, adjustmentType,comment);
            }
            return result;
        }

        public static int AdjustCounterBalance(string MSISDN, decimal amount, int CounterID, string adjustmentReason , string comment)
        {
            int result = 0;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.AdjustCounterBalance(MSISDN, amount, CounterID, adjustmentReason, comment);
            }
            return result;
        }

        public static int ChargeEvent(string MSISDN, int eventId)
        {
            int result = 0;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.ChargeEvent(MSISDN, eventId, null);
            }
            return result;
        }


        public static int GetAccountData(string MSISDN, out AccountData accountDataDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetAccountData(MSISDN, out accountDataDetails);
            }
            return result;
        }
        public static int GetAccountCounters(string MSISDN, out  Counter[] counterStrike)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCallsEndpointService serviceInstance = new VMNobillAPIs.NobillCallsEndpointService())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetAccountCounters(MSISDN, out counterStrike);
            }
            return result;
        }
    }
}
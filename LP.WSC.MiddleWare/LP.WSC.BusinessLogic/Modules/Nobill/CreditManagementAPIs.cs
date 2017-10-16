using System.Configuration;
using LP.WSC.BusinessLogic.VMNobillAPIs;

namespace LP.WSC.BusinessLogic.Modules.Nobill
{
    public static class CreditManagementAPIs
    {
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");

        public static int voucherRefill(string MSISDN, string voucherPin, out VoucherRefill voucherRefillDetails)
        {
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.Voucherrefill(MSISDN, voucherPin, out voucherRefillDetails);
            }
            return result;
        }

        public static int GetCreditTransferPasswordAndMaxAmount(string MSISDN, out CustomerServiceData customerServiceDataDetails)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetCustomerServiceData(MSISDN, out customerServiceDataDetails);
            }
            return result;
        }

        public static int transferMoney(string fromMSISDN, string toMSISDN, string money, string currency, string reason)
        {
            int result = -1;

            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                string NUMBER_REPLACEMENT_SMS_SENDING_PHONE = ConfigurationManager.AppSettings["REGISTRATION_SMS_SENDING_PHONE"];
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                result = serviceInstance.TransferCredite(fromMSISDN, toMSISDN, money, currency, reason);
            }
            return result;
        }

        public static int AccountAdjustment(string MSISDN, decimal amount, string transactionNumber, string adjustmentReason, string adjustmentType)
        {
            int result = 0;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.AdjustAccountByReason(MSISDN, amount, transactionNumber, adjustmentReason, adjustmentType);
            }
            return result;
        }
    }
}
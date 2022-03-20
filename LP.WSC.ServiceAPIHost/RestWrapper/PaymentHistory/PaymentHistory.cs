using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.PasswordManagement;
using System.Runtime.Serialization;
using System.ServiceModel.Activation;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PaymentHistory;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;

namespace LP.WSC.ServiceAPIHost.RestWrapper.PaymentHistory
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _PaymentHistory : IPaymentHistory
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IPaymentHistory";

        private Service<ISCPaymentHistory> service;
        public _PaymentHistory()
        {
            service = new Service<ISCPaymentHistory>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public LP.WSC.Micro.DataContract.PaymentHistory.GetPaymentTransactionsHistoryResponse GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            LP.WSC.Micro.DataContract.PaymentHistory.GetPaymentTransactionsHistoryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
            });
            return returnData;
        }

        public LP.WSC.Micro.DataContract.PaymentHistory.GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {
            LP.WSC.Micro.DataContract.PaymentHistory.GetSpendingTransactionResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSpendingTransactions(fromDate, toDate, MSISDN);
            });

            return returnData;
        }
    }

    public class _PaymentHistoryV2 : IPaymentHistoryV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IPaymentHistoryV2";

        private Service<ISCPaymentHistoryV2> service;
        public _PaymentHistoryV2()
        {
            service = new Service<ISCPaymentHistoryV2>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactionsLogs returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
            });
            return returnData;
        }




        public LP.WSC.Micro.DataContract.PaymentHistoryV2.GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {
            LP.WSC.Micro.DataContract.PaymentHistoryV2.GetSpendingTransactionResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSpendingTransactions(fromDate, toDate, MSISDN);
            });

            return returnData;
        }
    }

}
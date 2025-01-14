using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.PaymentHistory.API
{
    public class PaymentHistory
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        /// <summary>
        /// to get the transactions that affect the spending limit
        /// </summary>
        /// <param name="fromDate">form date</param>
        /// <param name="toDate">to date</param>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {


            GetSpendingTransactionResponse obj = new GetSpendingTransactionResponse();
            obj.SpendingTransactions = new List<GetSpendingTransactions>();
            //obj.SpendingAvarage = 1.05f;
            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 25.00, SpendingEventDatetime = "2016-05-17T21:00:00Z", SpendingEventType = "credit_card" });
            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 15.00, SpendingEventDatetime = "2016-05-17T21:00:00Z", SpendingEventType = "credit_card" });

            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 20.00, SpendingEventDatetime = "2016-05-18T21:00:00Z", SpendingEventType = "voucher" });
            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 35.00, SpendingEventDatetime = "2016-05-18T21:00:00Z", SpendingEventType = "voucher" });

            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 20.00, SpendingEventDatetime = "2016-05-25T21:00:00Z", SpendingEventType = "voucher" });
            //obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 10.00, SpendingEventDatetime = "2016-05-25T21:00:00Z", SpendingEventType = "credit_card" });

            //obj.SpendingTransaction.Add(new DataContract.PaymentHistory.GetOutMoney { adjustmentTypeField = "credit_card", amountField = 100.00, currencyField = "AED", eventDateTimeField = "2016-05-17 11:51:57" });
            return obj;
        }

        /// <summary>
        /// to get payment transactions 
        /// </summary>
        /// <param name="creditCardIDs">list of credit cards for specific user</param>
        /// <param name="fromDate">from date</param>
        /// <param name="toDate">to date</param>
        /// <returns></returns>
        public Core.wsPaymentGateWay.PaymentTransaction[] _PaymentHistory(List<int> creditCardIDs, string uid, DateTime fromDate, DateTime toDate)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            Core.wsPaymentGateWay.PaymentTransaction[] PaymentHistory = paymentgateway.GetPaymentTransactionsAllStatuses(creditCardIDs.ToArray(), uid, fromDate, toDate);
            return PaymentHistory.Where(p => p.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed /*&& p.PaymentService != Core.wsPaymentGateWay.Services.PLAN_SUBSCRIPTION*/).ToArray();
        }
        public Core.wsPaymentGateWay.PaymentTransaction[] GetPaymentTransactionsAllStatusesWithDetailsByUID(string uid, DateTime fromDate, DateTime toDate)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            Core.wsPaymentGateWay.PaymentTransaction[] PaymentHistory = paymentgateway.GetPaymentTransactionsAllStatusesWithDetailsByUID(uid, fromDate, toDate);
            return PaymentHistory.Where(p => p.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed /*&& p.PaymentService != Core.wsPaymentGateWay.Services.PLAN_SUBSCRIPTION*/).ToArray();
        }

        public Core.wsPaymentGateWay.PaymentTransaction[] _PaymentHistoryWithDetails(List<int> creditCardIDs, string uid, DateTime fromDate, DateTime toDate)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            Core.wsPaymentGateWay.PaymentTransaction[] PaymentHistory = paymentgateway.GetPaymentTransactionsAllStatusesWithDetails(creditCardIDs.ToArray(), uid, fromDate, toDate);
                     return PaymentHistory.Where(p => p.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed /*&& p.PaymentService != Core.wsPaymentGateWay.Services.PLAN_SUBSCRIPTION*/).ToArray();
        }
    }
}
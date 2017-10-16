using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.PaymentHistory
{
    public class PaymentHistory
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public GetPaymentTransactionsHistoryResponse GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            GetPaymentTransactionsHistoryResponse obj = new GetPaymentTransactionsHistoryResponse();
            obj.PaymentTransactionsHistory = new List<PaymentTransactionHistory>();
            List<PaymentTransactionDetail> PaymentTransactionDetails=new List<PaymentTransactionDetail>();
            PaymentTransactionDetails.Add(new PaymentTransactionDetail(){Unit="GB",Value=2});
            List<PaymentTransactionBreakDown> PaymentTransactionBreakDowns=new  List<PaymentTransactionBreakDown>();

            obj.SpendingAvarage = 59.76f;
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown(){
                Amount=100.00,PaymentMethod="CreditCard"});
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory{
                Total=100,
                PaymentTransactionDate="2016-07-17 11:51:57",
                PaymentTransactionName="CreditCardRecharge"
                ,PaymentTransactionBreakDowns=PaymentTransactionBreakDowns
                ,PaymentTransactionDetails=PaymentTransactionDetails
                ,});


PaymentTransactionBreakDowns=new List<PaymentTransactionBreakDown>();
PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 50, PaymentMethod = "Voucher" });
PaymentTransactionDetails = new List<PaymentTransactionDetail>();
PaymentTransactionDetails=null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 50,
                    PaymentTransactionDate = "2016-07-23 09:51:57",
                    PaymentTransactionName = "Voucher",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });

            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 200, PaymentMethod = "Voucher" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 200,
                    PaymentTransactionDate = "2016-07-23 01:21:21",
                    PaymentTransactionName = "Voucher",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });


            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 120, PaymentMethod = "CreditCard" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 120,
                    PaymentTransactionDate = "2016-07-09 09:51:57",
                    PaymentTransactionName = "AutoRecharge",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });

            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 50, PaymentMethod = "CreditCard" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 50,
                    PaymentTransactionDate = "2016-07-09 02:13:40",
                    PaymentTransactionName = "AutoRecharge",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });



            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 50, PaymentMethod = "CreditCard" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 50,
                    PaymentTransactionDate = "2016-07-09 02:13:40",
                    PaymentTransactionName = "AutoRecharge",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });


            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 50, PaymentMethod = "CreditCard" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 50,
                    PaymentTransactionDate = "2016-07-06 02:13:40",
                    PaymentTransactionName = "AutoRecharge",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });


            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 200, PaymentMethod = "Voucher" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails = null;
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 200,
                    PaymentTransactionDate = "2016-07-06 11:11:55",
                    PaymentTransactionName = "Voucher",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });


            PaymentTransactionBreakDowns = new List<PaymentTransactionBreakDown>();
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 40, PaymentMethod = "Balance" });
            PaymentTransactionBreakDowns.Add(new PaymentTransactionBreakDown() { Amount = 120, PaymentMethod = "CreditCard" });
            PaymentTransactionDetails = new List<PaymentTransactionDetail>();
            PaymentTransactionDetails.Add(new PaymentTransactionDetail { Unit = "GB", Value = 5 });
            obj.PaymentTransactionsHistory.Add(
                new PaymentTransactionHistory
                {
                    Total = 160,
                    PaymentTransactionDate = "2016-07-09 12:14:57",
                    PaymentTransactionName = "DataRenewal",
                    PaymentTransactionBreakDowns = PaymentTransactionBreakDowns,
                    PaymentTransactionDetails = PaymentTransactionDetails
                });
         

            return obj;
        }
        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {
            GetSpendingTransactionResponse obj = new GetSpendingTransactionResponse();
            obj.SpendingTransactions = new List<GetSpendingTransactions>();
            obj.SpendingAvarage = 1.05f;
            obj.SpendingTransactions.Add(new GetSpendingTransactions(){Amount=25.00,SpendingEventDatetime="2016-05-17 11:51:57",SpendingEventType="credit_card"});
            obj.SpendingTransactions.Add(new GetSpendingTransactions() { Amount = 15.00, SpendingEventDatetime = "2016-05-17 01:40:21", SpendingEventType = "credit_card" });

             obj.SpendingTransactions.Add(new GetSpendingTransactions(){Amount=20.00,SpendingEventDatetime="2016-05-18 02:38:11",SpendingEventType="voucher"});
            obj.SpendingTransactions.Add(new GetSpendingTransactions(){Amount=35.00,SpendingEventDatetime="2016-05-18 08:40:40",SpendingEventType="voucher"});

                  obj.SpendingTransactions.Add(new GetSpendingTransactions(){Amount=20.00,SpendingEventDatetime="2016-05-25 02:40:51",SpendingEventType="voucher"});
            obj.SpendingTransactions.Add(new GetSpendingTransactions(){Amount=10.00,SpendingEventDatetime="2016-05-25 07:14:28",SpendingEventType="credit_card"});

            //obj.SpendingTransaction.Add(new DataContract.PaymentHistory.GetOutMoney { adjustmentTypeField = "credit_card", amountField = 100.00, currencyField = "AED", eventDateTimeField = "2016-05-17 11:51:57" });
          return obj;
        }

        public  UserAccountHistoryResponse GetPaymentAccountHistory(UserAccountHistoryRequest request)
        {
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            //fetch account history from nobill
            //UserAccountHistory[] userAccountHistories = null;
             userAccountHistoryResponse.userAccountHistories=NobilAccountHistory.GetTransactionData_PaymentAccountHistory(request).ToList();
             return userAccountHistoryResponse;
            // return userAccountHistories;
        }

        public Core.wsPaymentGateWay.PaymentTransaction[] _PaymentHistory(List<int> creditCardIDs,DateTime fromDate,DateTime toDate)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            Core.wsPaymentGateWay.PaymentTransaction[] PaymentHistory = paymentgateway.GetPaymentTransactionsAllStatuses(creditCardIDs.ToArray(), fromDate, toDate);
          return PaymentHistory.Where(p => p.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed).ToArray();
        }
    }
}
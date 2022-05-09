using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Text;
using LP.PaymentManagement.DataContracts;
using System;
using System.ServiceModel;
using LP.WSC.DataAccess;
using System.Diagnostics;
using RestSharp;

namespace LP.ESBSubscriber.API.V1.Controllers
{
    public class ESBSubscriberController : ApiController
    {
        [Route("NotifyPaymentStatusChange")]
        [HttpPost]
        public void NotifyPaymentStatusChange(int paymentTransactionID, string orderNumber, /*string callbackData,*/ ePaymentStatus status/*, eServiceTypes serviceType*/)
        {

            int response;
            LP.WSC.Core.Utilites.ePaymentStatus WSCPaymentStatus;
            ePaymentStatus paymentstatus;
            paymentstatus = status == PaymentManagement.DataContracts.ePaymentStatus.COMPLETED ? ePaymentStatus.COMPLETED : ePaymentStatus.DECLINED;

            if (paymentstatus == PaymentManagement.DataContracts.ePaymentStatus.COMPLETED)
            {
                WSCPaymentStatus = LP.WSC.Core.Utilites.ePaymentStatus.COMPLETED;
            }
            else
            {
                WSCPaymentStatus = LP.WSC.Core.Utilites.ePaymentStatus.DECLINED;
            }
            ConfirmPayfortPayment confirmPayfortPayment = new ConfirmPayfortPayment();
            //if (string.IsNullOrEmpty(callbackData))
            //{
            //    callbackData = "-99";
            //}
            bool result;

            try
            {

                //var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                //BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];

                result = confirmPayfortPayment._ConfirmPayfortPayment(paymentTransactionID, /*callbackData,*/ orderNumber, WSCPaymentStatus, /*callbackData,*/ /*DeliveryCount*/ out response);

            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.PaymentCallBack("NotifyPaymentStatusChange", " paymentTransactionId: " + paymentTransactionID.ToString(), ex);
                result = false;
            }


            LP.WSC.Core.Logs.Logs.PaymentCallBack("NotifyPaymentStatusChange", " paymentTransactionId: " + paymentTransactionID.ToString(), orderNumber + "_" + "Result=" + result);



        }

        [Route("UpdatePaymentNotification")]
        [HttpPost]
        public void UpdatePaymentNotification(string orderNumber)
        {
            ConfirmPayfortPayment confirmPayfortPayment = new ConfirmPayfortPayment();
            confirmPayfortPayment.UpdatePaymentNotification(orderNumber);
        }


        [Route("PaymentHotFix")]
        [HttpPost]
        public void PaymentHotFix()
        {
            EventLog eventLog = new EventLog("Application");
            eventLog.Source = "Application";
            eventLog.WriteEntry("Onbordeing Payment Fix Start ", EventLogEntryType.Information);

            PaymentEntities PAYdb = new PaymentEntities();

            WSCEntities SCdb = new WSCEntities();

            List<ServicePayment> Query2 = SCdb.ServicePayment.SqlQuery("select   A.*  FROM ServicePayment A inner join [10.4.95.34].[Payment].[dbo].[PaymentTransactions] B on A.PaymentTransactionId = B.id where[IsServiceDelivered] = 0 and B.[StatusID] = 4 and([IsConfirmed] is null or[IsConfirmed] = 0) and B.[amount] !=0 and b.[CreationDate]>'2022-05-08 00:00' and (ServiceId = 20 or ServiceId = 26)  order by 1 desc").ToList();


            foreach (var Query in Query2)
            {
                bool checkbookednumber = SCdb.Booked_Numbers.Any(x => x.RegId == Query.RegId && x.ReservationStatus == 1);
                if (checkbookednumber)
                    NotifyPaymentStatusChange(Query.PaymentTransactionId ?? 0, Query.OrderID, ePaymentStatus.COMPLETED);
            }


            eventLog.Source = "Application";
            eventLog.WriteEntry("Onbordeing Payment Fix End ", EventLogEntryType.Information);
        }

        //[Route("test")]
        //[HttpPost]
        //public void test()
        //{
        //    try
        //    {
        //        int responseCode = 0;
        //        var client = new RestClient(string.Format("http://10.4.1.29/SCAPI.Digital/Paymentcallback/PaymentHotFix"));
        //        var request = new RestRequest(Method.POST);
        //        var task = client.Execute(request);
        //    }
        //    catch(Exception e)
        //    {

        //    }
        //}
    }
}

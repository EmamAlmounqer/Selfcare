using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.ServiceProcess;
using System.Threading;

namespace RetryChargePaymentServices
{
    public partial class Service1 : ServiceBase
    {
        private Timer timer;
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                int intervalSetting = int.Parse(ConfigurationManager.AppSettings["ExecutionIntervalMinutes"]);
                timer = new Timer(ExecuteTask, null, 0, intervalSetting * 60 * 1000);
            }
            catch (Exception ex)
            {
                // Log error if initialization fails.
                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Error starting service: {ex.Message}");
            }
        }

        protected override void OnStop()
        {

            timer?.Dispose();
        }

        private void ExecuteTask(object state)
        {
            ProccessPaymentTransactionPending();
        }
        public void ProccessPaymentTransactionPending()
        {
            var retryCount = int.Parse(System.Configuration.ConfigurationManager.AppSettings["paymentRetryCount"]);
            System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Service start");
            using (WSCEntities db = new WSCEntities())
            {
                DateTime oneHourAgo = DateTime.Now.AddHours(-1);
                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Service try to get data To proccess");
                var servicePaymentRetryDetails = db.ServicePaymentRetryDetails.Where(x => x.retryCount < retryCount && x.retryDatetime <= oneHourAgo).Select(x => x.ServicePaymentID).ToList();
                var servicePayment = db.ServicePayment.Include("ServicePaymentRetryDetails").Where(pt => (pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding || pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment) && 
                pt.PaymentStatus != (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentConfirmed
                && pt.PaymentStatus != (int)LP.WSC.Core.Utilites.PaymentStatus.Void
                && pt.CreationDate <= oneHourAgo).ToList();
                servicePayment = servicePayment.Where(x => !x.ServicePaymentRetryDetails.Any() || servicePaymentRetryDetails.Contains(x.ID)).ToList();
                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Service Payment To Proccess Count {servicePayment.Count}");
                foreach (var item in servicePayment)
                {
                    System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Service Payment {item.ID} Start Proccess");
                    try
                    {
                        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == item.RegId && x.BookedNumber== item.MSISDN && x.ReservationStatus == 3 && x.IsPrimary && x.BookingStatus==1);
                        using (var payment = new PaymentAPIsClient())
                        {

                            if (payment.ClientCredentials != null)
                            {
                                payment.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings.Get("PaymentgatewayUsername");//"selfcare";
                                payment.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings.Get("PaymentgatewayPassword");// "passw0rd";
                            }

                            UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                            UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();
                            UpdateAuthorizeRequest.AuthID = item.PAYID;
                            UpdateAuthorizeRequest.Subscribername = null;
                            UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                            UpdateAuthorizeRequest.Channel = null;
                            UpdateAuthorizeRequest.COM = "";
                            UpdateAuthorizeRequest.Ownertelno = null;
                            UpdateAuthorizeRequest.Ownertown = null;
                            UpdateAuthorizeRequest.Device = null;
                            UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            UpdateAuthorizeRequest.IsSuccess = true;

                            UpdateAuthorizeResponse = payment.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                            if (UpdateAuthorizeResponse.response.IsSuccess)
                            {
                                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", "Success || " + UpdateAuthorizeResponse.response.SuccessMessage);
                                item.PaymentStatus = (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentConfirmed;
                                item.IsConfirmed = true;
                                item.IsServiceDelivered = true;
                                db.SaveChanges();
                            }
                            else
                            {
                               var resrponse= JsonConvert.SerializeObject(UpdateAuthorizeResponse.response);
                                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", "failed || " + resrponse);
                                if (item.ServicePaymentRetryDetails == null || item.ServicePaymentRetryDetails.Count == 0)
                                {
                                    db.ServicePaymentRetryDetails.Add(new ServicePaymentRetryDetails
                                    {
                                        ServicePaymentID = item.ID,
                                        retryCount = 1,
                                        retryDatetime = DateTime.Now
                                    });
                                    db.SaveChanges();
                                }
                                else
                                {
                                    var retryDetails = item.ServicePaymentRetryDetails.FirstOrDefault();
                                    retryDetails.retryCount++;
                                    retryDetails.retryDatetime = DateTime.Now;
                                    db.SaveChanges();
                                    if (retryDetails.retryCount >= retryCount)
                                    {
                                        string email = BookedNumber?.Email;
                                        string ContactPhone = item.MSISDN;
                                        if (item.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment)
                                        {
                                            var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == item.RegId).OrderByDescending(x=>x.Id).FirstOrDefault();
                                            if (customerAgeRange != null)
                                            {
                                                Booked_Numbers number = db.Booked_Numbers.Where(x => customerAgeRange.SubRegId == x.RegId && x.ReservationStatus == 3).OrderByDescending(x=>x.ID).FirstOrDefault();
                                                email = number.Email;
                                                ContactPhone = number.BookedNumber;
                                                number.ServicePayment = item;
                                                number.ServicePaymentId = item.ID;
                                                db.SaveChanges();
                                            }
                                        }
                                        else
                                        {

                                            BookedNumber.ServicePayment = item;
                                            BookedNumber.ServicePaymentId = item.ID;
                                            db.SaveChanges();
                                        }
                                        NobillCustomerDetails.ModifySubscription(ContactPhone, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                        var Brand = 2;// for VM 
                                        
                                        string Summary = "MSISDN" + " " + ":" + " " + ContactPhone+","+ "Email" + " " + ":" + " " + email + "," + "PaymentAuthorizationCode" + " " + ":" + " " + item.PAYID;
                                        AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                                        {
                                            PhoneNo = ContactPhone,
                                            Summary = Summary,
                                            Description = Summary,
                                            Group_ID = "",
                                            Priorty = "",
                                            Status = "",
                                            TicketType = "",
                                            TicketCategory = "11",//"End service",
                                            SubTicketCategory = "28",// "Final prepaid Deactivation",
                                            Attachment = "",
                                            ContactPhone = ContactPhone,
                                            PendingFor = "",
                                            Source = "",
                                            numberLimit = "",
                                            FileName = "",
                                            Brand = Brand,
                                            Email = email



                                        });
                                    }

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", ex.Message + " || " + ex.InnerException?.Message);
                    }
                }


            }
        }
    }
}

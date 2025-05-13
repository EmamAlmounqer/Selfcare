using LP.WSC.Core.CRMIntegration;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LP.WSC.Core.wsPaymentGateWay;
using Newtonsoft.Json;
namespace RetryChargePaymentServices
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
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
                var servicePayment = db.ServicePayment.Include("ServicePaymentRetryDetails").Where(pt => pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding &&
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
                        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == item.RegId && ((x.ReservationStatus == 3) || (x.ReservationStatus == 1)));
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
                                var resrponse = JsonConvert.SerializeObject(UpdateAuthorizeResponse.response);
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
                                        NobillCustomerDetails.ModifySubscription(item.MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                        var Brand = 2;// for VM 
                                        string ContactPhone = item.MSISDN;
                                        string Summary = "MSISDN" + " " + ":" + " " + ContactPhone + "," + "Email" + " " + ":" + " " + BookedNumber?.Email + "," + "PaymentAuthorizationCode" + " " + ":" + " " + item.PAYID;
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
                                            Email = BookedNumber?.Email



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

using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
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
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();

        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
        private string TicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureTicketCategory"];
        private string SubTicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureSubTicketCategory"];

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
            try
            {
                var retryCount = int.Parse(System.Configuration.ConfigurationManager.AppSettings["paymentRetryCount"]);
                var paymentRetryrepeatTimeInMin = int.Parse(System.Configuration.ConfigurationManager.AppSettings["paymentRetryrepeatTimeInMin"] ?? "60");
                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", $"Service start");
                List<Service> AvailableService = null;
                string Language = HttpClientContext.Get("Lang");
                string data = null;
                string voice_LCL = null;
                string voice_INT = null;
                string data_SOCIAL = null;
                string voice_FLIXE = null;
                string price = "0";
                string Premium_MSISDN = null;
                string subscriptionType = null;

                using (WSCEntities db = new WSCEntities())
                {
                    DateTime oneHourAgo = DateTime.Now.AddMinutes(paymentRetryrepeatTimeInMin * -1);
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
                            List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
                            var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == item.RegId && x.BookedNumber == item.MSISDN && x.ReservationStatus == 3 && x.IsPrimary && x.BookingStatus == 1);
                            if (item.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment)
                            {
                                var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == item.RegId).OrderByDescending(x => x.Id).FirstOrDefault();
                                if (customerAgeRange != null)
                                {
                                    if (customerAgeRange.MainRegId == customerAgeRange.SubRegId)
                                    {
                                        BookedNumber = db.Booked_Numbers.Where(x => x.RegId == customerAgeRange.SubRegId && x.ReservationStatus == 3 && x.BookingStatus == 1 && !x.IsPrimary).OrderByDescending(x => x.ID).FirstOrDefault();
                                    }
                                    else
                                    {
                                        BookedNumber = db.Booked_Numbers.Where(x => x.RegId == customerAgeRange.SubRegId && x.ReservationStatus == 3 && x.BookingStatus == 1).OrderByDescending(x => x.ID).FirstOrDefault();
                                    }
                                }
                            }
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


                                    NobillCustomerDetails.ModifySubscription(BookedNumber.BookedNumber, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                    System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", "Success || " + UpdateAuthorizeResponse.response.SuccessMessage);
                                    item.PaymentStatus = (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentConfirmed;
                                    item.IsConfirmed = true;
                                    item.IsServiceDelivered = true;
                                    BookedNumber.ServicePaymentId = item.ID;
                                    db.SaveChanges();

                                    var notificationAPIName = "Redeemnumber/OnboardingPaymentCapture";
                                    var parameterList = new List<EventParam>();

                                    parameterList.Add(new EventParam() { Name = "MSISDN", Value = BookedNumber.BookedNumber });
                                    parameterList.Add(new EventParam() { Name = "TotalAmount", Value = item.Amount.ToString() });

                                    if (postpaidproducts.Contains(BookedNumber.ProductCode))
                                    {
                                        parameterList.Add(new EventParam() { Name = "Product", Value = "Postpaid" });
                                    }
                                    else
                                    {
                                        parameterList.Add(new EventParam() { Name = "Product", Value = "Prepaid" });
                                    }
                                    var userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == BookedNumber.ID);

                                    if (userSelectedPlan != null && !string.IsNullOrEmpty(userSelectedPlan.SubscriptionTypeIDs))
                                    {
                                        List<int> intPlanID = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();

                                        using (PlanServiceClient client = new PlanServiceClient())
                                        {
                                            AvailableService = client.GetServices(new ServiceRequest { ServiceIds = intPlanID, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle }, IncludeDisabledServices = true });
                                        }

                                        if (AvailableService != null && AvailableService.Count > 0)
                                        {
                                            foreach (var subscription in AvailableService)
                                            {

                                                if (subscription.ServiceType.ToString() == "DATA")
                                                {
                                                    data = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_INT")
                                                {
                                                    voice_INT = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                                                {
                                                    voice_LCL = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                                                {
                                                    data_SOCIAL = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_FLEXI")
                                                {
                                                    voice_FLIXE = subscription.NotificationName;
                                                }

                                            }
                                        }
                                        if (string.IsNullOrEmpty(data_SOCIAL))
                                        {
                                            try
                                            {
                                                SubscribeRequest req = new SubscribeRequest();
                                                req.ServiceIds = intPlanID;
                                                req.CustomerInfo = new SRECustomerInfo
                                                {
                                                    ProductCode = int.Parse(BookedNumber.ProductCode),
                                                    MSISDN = BookedNumber.BookedNumber
                                                };
                                                if (userSelectedPlan.PromotionId != null)
                                                    req.Promotion = new PromotionRequest()
                                                    {
                                                        PromotionId = (int)userSelectedPlan.PromotionId
                                                    };
                                                using (POPlanServices client = new POPlanServices())
                                                {
                                                    var PackagePrice = client.GetPackagePrice(req, true, out var priceResultCode);
                                                    if (PackagePrice != null && PackagePrice.Promotions != null && PackagePrice.Promotions.Count > 0)
                                                    {
                                                        var dataSocial = PackagePrice.Promotions.FirstOrDefault(p => p.FreePlan != null && !p.FreePlan.IsOptional && p.PromotionDTO.Value.Replace("_", "-").Contains("DATA-SOCIAL"));
                                                        if (dataSocial != null)
                                                        {
                                                            var name = dataSocial.PluginCode.Split('_');
                                                            data_SOCIAL = name.Length > 1 ? name[1] : name[0];
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                            }
                                        }


                                    }

                                    var NobillAccountNo = CommonUtilites.GetNobillAccountNumber(BookedNumber.BookedNumber, out subscriptionType);
                                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                    {
                                        if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        {
                                            subscriptionType = NotificationBrandFriendi;
                                        }
                                        else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        {
                                            subscriptionType = NotificationBrandVirgin;
                                        }

                                    }

                                    parameterList.Add(new EventParam() { Name = "RT7_Data", Value = data });
                                    parameterList.Add(new EventParam() { Name = "RT7_International_Min", Value = voice_INT });
                                    parameterList.Add(new EventParam() { Name = "RT7_Local_Min", Value = voice_LCL });
                                    parameterList.Add(new EventParam() { Name = "DevicePrice", Value = null });
                                    parameterList.Add(new EventParam() { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                                    parameterList.Add(new EventParam() { Name = "VOICE_FLEXI", Value = voice_FLIXE });
                                    parameterList.Add(new EventParam() { Name = "TagName", Value = BookedNumber.TagName });
                                    parameterList.Add(new EventParam() { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                                    parameterList.Add(new EventParam() { Name = "Premium_MSISDN_Price", Value = price });
                                    parameterList.Add(new EventParam() { Name = "NE_UserIdentifier_Email", Value = BookedNumber.Email });
                                    parameterList.Add(new EventParam() { Name = "lang", Value = Language });
                                    parameterList.Add(new EventParam() { Name = "PaymentCapture", Value = "Success" });
                                    NotificationEngine notification = new NotificationEngine();
                                    notification.CallNotification(notificationAPIName, new PostEventData() { EventParam = parameterList }, BookedNumber.Registration.Email, "8", 1, subscriptionType, BookedNumber.ProductCode).GetAwaiter().GetResult();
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
                                            string email = BookedNumber?.Email;
                                            string ContactPhone = item.MSISDN;
                                            var contactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == item.RegId);
                                            BookedNumber.ServicePaymentId = item.ID;
                                            db.SaveChanges();
                                            var Brand = 2;// for VM 

                                            string Summary = $"MSISDN: {ContactPhone} , Email: {email} , PaymentAuthorizationCode:{item.PAYID} , ContactNumber: {contactInfo.ContactNumber}";
                                            string description = "Payment Capture has failed after successful payment authorisation and activation. Currently, outgoing network services are blocked kindly contact technical and the customer for assistance.";
                                            AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                                            {
                                                PhoneNo = ContactPhone,
                                                Summary = Summary,
                                                Description = description,
                                                Group_ID = "",
                                                Priorty = "",
                                                Status = "",
                                                TicketType = "",
                                                TicketCategory = TicketCategory,
                                                SubTicketCategory = SubTicketCategory,
                                                Attachment = "",
                                                ContactPhone = contactInfo.ContactNumber,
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
            catch(Exception ex) {
                System.Diagnostics.EventLog.WriteEntry("RetryChargePaymentService", ex.Message + " || " + ex.InnerException?.Message);
            }
        }
    }
}

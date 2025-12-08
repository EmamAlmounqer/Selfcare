using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PaymentManagement;
using LP.WSC.Micro.RechargeAccountBalance;
using LP.WSC.Micro.RegisterCCWVerify;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Schema;

namespace LP.WSC.Micro.PaymentManagement.API
{
    public class PaymentManagement
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        private string TicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureTicketCategory"];
        private string SubTicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureSubTicketCategory"];
        private string contactNumberForCRMTicket = System.Configuration.ConfigurationManager.AppSettings["contactNumberForCRMTicket"];
        /// <summary>
        /// Submit Plan Transaction Online Payment
        /// </summary>
        /// <param name="planIds">ex:101,99,104</param>
        /// <param name="MSISDN"></param>
        /// <param name="CVV"> ex: 123</param>
        /// <param name="transactionType"> Booster = 1,Roaming = 2,ResumePlan = 3,RetryRenewal = 4</param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType, bool skipPendingPaymentCheck, int regId, out int responseCode)
        {
            SubmitPlanTransactionOnlinePaymentResult paymentonetimeresults = new SubmitPlanTransactionOnlinePaymentResult();
            string ChannelID = "Web";
            decimal amount = 0;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string plansList = string.Empty;
            POPlanServices planServices = new POPlanServices();
            List<Service> Services = null;
            ResultCode resultCode = null;
            List<eServiceChargingType> serviceChargingType = new List<eServiceChargingType>();
            serviceChargingType.Add(eServiceChargingType.Booster);
            serviceChargingType.Add(eServiceChargingType.RenewableBundle);
            serviceChargingType.Add(eServiceChargingType.NonRenewableBundle);
            Services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId), ServiceChargingType = serviceChargingType }, out resultCode);
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            Core.wsPaymentGateWay.eServiceTypes serviceType = new Core.wsPaymentGateWay.eServiceTypes();
            if (transactionType != (int)eTransactionType.RetryRenewal)
            {
                foreach (int item in planIds.ToIntegerList())
                {
                    if (!string.IsNullOrEmpty(plansList))
                        plansList += "-";
                    plansList += Services.FirstOrDefault(p => p.Id == item).Name;
                }
                amount = GetPlanPrice(planIds.ToIntegerList(), regId);
            }
            else
            {
                List<int> PlanIDs = new List<int>();
                amount = GetNextRenewablePlansPrice(MSISDN, out PlanIDs);
                foreach (int item in PlanIDs.OrderBy(p => p))
                {
                    if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceType == eServiceType.DATA))
                        plansList += "-";
                    if (Services.Any(p => p.Id == item && p.ServiceType == eServiceType.DATA))
                        plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceType == eServiceType.DATA).Name;
                }
                foreach (int item in PlanIDs.OrderBy(p => p))
                {
                    if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceType != eServiceType.DATA))
                        plansList += "-";
                    if (Services.Any(p => p.Id == item && p.ServiceType != eServiceType.DATA))
                        plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceType != eServiceType.DATA).Name;
                }
                planIds = string.Join(",", PlanIDs);
            }
            string userIp = "10.10.10.10";
            string emailAddresss = ClientContext.Instance["Email"];

            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            switch (transactionType)
            {
                case (int)eTransactionType.Booster:
                    serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeBooster;
                    break;
                case (int)eTransactionType.ResumePlan:
                    serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeResumePlan;
                    break;
                case (int)eTransactionType.Roaming:
                    serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeRoaming;
                    break;
                case (int)eTransactionType.RetryRenewal:
                    serviceType = Core.wsPaymentGateWay.eServiceTypes.RetryRenewal;
                    break;
            }
            planServices.CheckAbilityToPurchaseService(MSISDN, (int)serviceType, planIds.ToIntegerList(), out resultCode);
            if (resultCode.MessageDetails != POPlanServicesDataContract.ResultCodeStatus.Success.ToString() || resultCode.ErrorCode == "081" || resultCode.ErrorCode == "086")
            {
                responseCode = -14;
                return paymentonetimeresults;
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        PlanTransactionHistory plantransactionhistory = new PlanTransactionHistory
                        {
                            Amount = amount,
                            CreationDate = DateTime.Now,
                            MSISDN = MSISDN,
                            PlanID = planIds,
                            RegID = regId,
                            TransactionType = serviceType.ToString()
                        };
                        db.PlanTransactionHistory.Add(plantransactionhistory);


                        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                        if (bookednumber == null)
                        {
                            responseCode = -1;
                            return paymentonetimeresults;
                        }
                        if (amount > 0)
                        {
                            if (paymentsmanagement.CheckPendingPayments((int)serviceType, regId, skipPendingPaymentCheck))
                            {
                                responseCode = -13;
                                return paymentonetimeresults;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)serviceType,
                                MSISDN = MSISDN,
                                Amount = amount,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated
                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();

                            int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                            if (NumberDetails == 0)
                            {
                                if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked )
                                {
                                    responseCode = -2;
                                    return paymentonetimeresults;
                                }
                            }
                            else
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("SubmitPlanTransactionOnlinePayment-APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                                responseCode = -3;
                                return paymentonetimeresults;
                            }
                            UserCreditCard userCreditCard = new UserCreditCard();
                            List<UserCreditCard> listOfUserCreditCard = db.UserCreditCard.Where(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == 1*/).ToList();
                            if (listOfUserCreditCard.Count > 0 && listOfUserCreditCard != null)
                            {
                                userCreditCard = listOfUserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1 && p.IsDefaultForTopUp == true);
                                if (userCreditCard == null) listOfUserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1);
                            }
                            else
                            {
                                responseCode = -4;
                                return paymentonetimeresults;
                            }

                            if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                            {
                                responseCode = -5;
                                return paymentonetimeresults;
                            }

                            var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = planIds + "|" + transactionType + "|" + userCreditCard.CreditID + "|" + MSISDN + "|" + bookednumber?.Registration?.AccountNumber, ServiceType = serviceType, ExtraDetails = MSISDN } };
                            paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, plansList, emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            plantransactionhistory.PAYID = paymentresponse.PAYID;
                            plantransactionhistory.PaymentTransactionsID = paymentresponse.PaymentTransactionsId;
                            db.SaveChanges();
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                responseCode = -6;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                responseCode = -7;
                                return paymentonetimeresults;
                            }
                            if (Convert.ToInt32(paymentresponse.Status) == 9)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("PaymentOnline-SuccessCode", "MSISDN=" + MSISDN + ",responseCode=" + paymentresponse.Status);
                                responseCode = 0;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                responseCode = -12;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 20)
                            {
                                paymentonetimeresults = new SubmitPlanTransactionOnlinePaymentResult
                                {
                                    HTML_ANSWER = paymentresponse.HtmlAnswer,
                                    OrderID = paymentresponse.OrderId,
                                    Status = "2"
                                };
                                responseCode = 1;
                                servicepayment.PaymentTransactionId = paymentresponse.PaymentTransactionsId;
                                servicepayment.OrderID = paymentresponse.OrderId;
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                servicepayment.PAYID = paymentresponse.PAYID;
                                db.SaveChanges();
                                paymentonetimeresults.PayLoad = new PayLoad { Amount = 0 };
                                paymentonetimeresults.PaymentMethod = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(amount), Name = "CrditCard" }, new PaymentMethod() { Amount = 0, Name = "Balance" } };
                                return paymentonetimeresults;

                            }
                            else if (string.IsNullOrWhiteSpace(paymentresponse?.Acquirer_Response_Code))
                            {
                                paymentonetimeresults.Response.ErrorMessage = paymentresponse.Acquirer_Response_Code;
                                db.SaveChanges();
                                responseCode = paymentgateway.AcurierPaymnetResponseCode(paymentresponse.Acquirer_Response_Code);
                                return paymentonetimeresults;
                            }
                            else
                            {
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                db.SaveChanges();
                                responseCode = -30;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            responseCode = -9;
                            return paymentonetimeresults;
                        }
                    }
                    catch (Exception ex)
                    {
                        LPLogger.Error(ex.Message);
                        responseCode = -70;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                responseCode = -11;
                return paymentonetimeresults;
            }
        }
        /// <summary>
        /// Process Payment Response From External Party (check Payment Status)
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {

                //if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                //{
                //    if (result?.Acquirer_Response_Code != "00")
                //    {
                //        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                //        return false;
                //    }
                //}

                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.EsimPayment /*|| servicepayment.ServiceId == (int)Core.Utilites.Services.SIMChangeFee*/)
                            rechargeaccountbalance.ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);


                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.EsimPayment)
                        {
                            Registration userRegistration = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId);
                            parameterList = new List<EventParam>();
                            parameterList.Add(new EventParam() { Name = "RT7_NET_PRICE", Value = servicepayment.Amount.ToString() });
                            parameterList.Add(new EventParam() { Name = "MSISDN", Value = servicepayment.MSISDN });

                            notification.CallNotification("CreditCard/PayForEsim", userRegistration.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                        }
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment|| servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment|| servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                        {
                            if(servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                            {
                                Registration userRegistration = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId);
                            }
                                

                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            foreach (var recharge in recharges)
                            {
                                recharge.Status = 3;
                            }
                            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                            if (IseNET)
                            {
                                var user = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId);
                                var CustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == servicepayment.RegId);
                                var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == CustomerAgeRange.SubRegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.BookingStatus == 0);

                                if (number != null)
                                {
                                    using (var pay = new PaymentGateWayAPIs())
                                    {
                                        var paymentTransactions = pay.GetPaymentTransactionsAllStatusesWithDetailsByUID(user.AccountNumber, servicepayment.CreationDate.AddMinutes(-10), servicepayment.CreationDate.AddMinutes(30));
                                        var transaction = paymentTransactions.FirstOrDefault(x => x.paymentTransactionID == servicepayment.PaymentTransactionId);
                                        if (transaction != null)
                                        {
                                            if (number.IsMNP)
                                            {

                                                var payment = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding);

                                                if (payment != null)
                                                {
                                                    var amount = payment.Amount;
                                                    if (amount > 0)
                                                    {

                                                        string MSISDNWithoutCountry = number.BookedNumber;

                                                        if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                        {
                                                            MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                        }

                                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName =="");


                                                        string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                        if (!string.IsNullOrEmpty(transactionId))
                                                            eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });



                                                    }

                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.ExtrasPayment)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            db.SaveChanges();

                        }
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.SIMChangeFee)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            HttpClientContext.Add("ResponseCode", "8");
                            HttpClientContext.Add("Amount", servicepayment.Amount.ToString());
                        }
                        //---ask Adham
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge)
                        {
                            LP.WSC.Micro.RegisterCCWVerify.RegisterCCWVerify registerCCWVerify = new LP.WSC.Micro.RegisterCCWVerify.RegisterCCWVerify();
                            registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                            rechargeaccountbalance.ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                        }

                        PlanTransactionHistory PlanTransactionHistory = db.PlanTransactionHistory.FirstOrDefault(x => x.PaymentTransactionsID == servicepayment.PaymentTransactionId);
                        using (POPlanServices POPlanServices = new POPlanServices())
                        {
                            planservices.NotifyOnlinePaymentSREProcessStartAsync(servicepayment.MSISDN, servicepayment.ServiceId, PlanTransactionHistory?.PlanID?.ToIntegerList(), out resultCode);
                            if (PlanTransactionHistory != null)
                            {
                                switch (servicepayment.ServiceId)
                                {
                                    case (int)eTransactionType.Booster:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeBooster;
                                        break;
                                    case (int)eTransactionType.ResumePlan:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeResumePlan;
                                        break;
                                    case (int)eTransactionType.Roaming:
                                        //POPlanServices.Subscribe(new SubscribeRequest {PayId= PlanTransactionHistory.PAYID,ServiceIds=PlanTransactionHistory.PlanID.ToIntegerList(),ProcessAction=eProcessAction.Subscribe,TransactionId=(int)PlanTransactionHistory.PaymentTransactionsID,CustomerInfo=new SRECustomerInfo { UID=PlanTransactionHistory.Registration.AccountNumber,ProductCode= Convert.ToInt32(PlanTransactionHistory.Registration.ProductCode),MSISDN=PlanTransactionHistory.MSISDN} }, out resultCode);
                                        break;
                                    case (int)eTransactionType.RetryRenewal:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.RetryRenewal;
                                        break;

                                }

                            }

                            db.SaveChanges();
                        }


                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code) && (result?.Acquirer_Response_Code == "0" || result?.Acquirer_Response_Code == "00"))
                {
                    //if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                    //{
                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                        responseCode = -10;
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        responseCode = -8;
                    else if (!string.IsNullOrEmpty(result?.Processor_Response_Code) || result.response?.Code != null)
                    {
                        int Response_Code = 0;
                        if (!string.IsNullOrEmpty(result?.Processor_Response_Code))
                        {
                            Response_Code = int.Parse(result.Processor_Response_Code);
                        }
                        else
                        {
                            Response_Code = result.response.Code;

                        }
                        var ErrorMappingResponseCode = paymentGateWayAPIs.ErrorMapping(Response_Code);
                        responseCode = (int)ErrorMappingResponseCode;
                        using (WSCEntities db = new WSCEntities())
                        {
                            ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                            if (servicepayment != null)
                            {

                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                                RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                                if (servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                                {
                                    var Msg = (new Described<ResponseCode>(ErrorMappingResponseCode)).ToString();
                                    var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == servicepayment.RegId).OrderByDescending(x => x.Id).FirstOrDefault();
                                    var fatherBookedNumbers=db.Booked_Numbers.FirstOrDefault(x => x.RegId == customerAgeRange.MainRegId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                                    string Summary = $"Email: {customerAgeRange.Booked_Numbers.Email} , MSISDN: {customerAgeRange.Booked_Numbers.BookedNumber} , reason: {Msg}(errorcode: {Response_Code.ToString()})";
                                    string description = "Failed to authorize the payment details of the customer.";
                                    paymentGateWayAPIs.AddCRMTicketWhenPaymentFailed(Response_Code.ToString(), contactNumberForCRMTicket, fatherBookedNumbers.BookedNumber, customerAgeRange.Booked_Numbers.Email, TicketCategory, SubTicketCategory, Summary, description);
                                }
                            }
                    }
                }
                    else
                        responseCode = -70;
                    return false;
                }

            }
        }
        /// <summary>
        /// Get Plan Price in case Booster = 1,Roaming = 2,ResumePlan = 3
        /// </summary>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetPlanPrice(List<int> planIds, int regId)
        {
            PlanPrice planPrice;
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            planPrice = planservices.GetPackagePrice(new SubscribeRequest { ServiceIds = planIds, CustomerInfo = new SRECustomerInfo { ProductCode = planservices.GetProductCode(regId) } }, true, out resultCode);
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                return planPrice.NetCost;
            }
            return -1;
        }
        /// <summary>
        /// Get Next Renewable Plans Price in case  RetryRenewal = 4
        /// </summary>
        /// <param name="msisdn"></param>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetNextRenewablePlansPrice(string msisdn, out List<int> planIds)
        {
            PlanPrice packageprice = new PlanPrice();
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            packageprice = planservices.GetNextRenewablePlansPrice(msisdn, out resultCode);
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                if (packageprice != null)
                {
                    planIds = packageprice.ServiceIds;
                    return packageprice.NetCost;

                }
                else
                {
                    planIds = new List<int>();
                    return 0;
                }
            }
            planIds = new List<int>();
            return -1;
        }
        /// <summary>
        /// Get Pending Payments
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        public bool GetPendingPayments(int serviceType, int regId)
        {
            bool result = false;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            result = paymentsmanagement.CheckPendingPayments(serviceType, regId, false);
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        {
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            var paymentTransactions = paymentgateway.ConfirmUIPaymentAsync(orderID, string.Empty);
            if (paymentTransactions.ID > 0)
            {
                return new PaymentTransactionByOrderIDResult
                {
                    Response = (new ValidationMsg())[ResponseCode.Success].Result,
                    PaymentStatus = Convert.ToInt32(Core.Utilites.PaymentStatus.PaymentConfirmed),
                    PaymentStatusDec = Core.Utilites.PaymentStatus.PaymentConfirmed.ToString()
                };
            }
            else
            {
                var paymentTransactionsByOrderID = paymentgateway.GetPaymentTransactionsByOrderIDs(new List<string> { orderID });
                if (paymentTransactionsByOrderID.Count > 0)
                {
                    var paymentTransaction = paymentTransactionsByOrderID.FirstOrDefault();
                    return new PaymentTransactionByOrderIDResult
                    {
                        Response = (new ValidationMsg())[ResponseCode.Success].Result,
                        PaymentStatus = Convert.ToInt32(paymentTransaction.PaymentStatus),
                        PaymentStatusDec = paymentTransaction.PaymentStatus.ToString()
                    };
                }
                else
                {
                    return new PaymentTransactionByOrderIDResult { Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result };
                }
            }
        }
    }
}
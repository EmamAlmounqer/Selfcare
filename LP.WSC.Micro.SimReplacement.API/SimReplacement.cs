using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.SimReplacement;
using System.Configuration;
using System.Globalization;
using LP.WSC.Core.Integration;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.PlanServices;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.SimReplacement.API
{
    public class SimReplacement
    {
        private string customerjourneystatus_CCregistration = System.Configuration.ConfigurationManager.AppSettings["CRM_CCRegistration"];
        private string customerjourneystatus_PaymentMethod = System.Configuration.ConfigurationManager.AppSettings["CRM_PaymentMethod"];
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];
        private string IsEligibileFlag = ConfigurationManager.AppSettings.Get("IsEligibileFlag");
        private string VATApplied = ConfigurationManager.AppSettings.Get("VATApplied");
        private int NumberofCreditCard = Convert.ToInt16(ConfigurationManager.AppSettings.Get("NumberofCreditCard"));
        private string WhiteListedEmailCreditCard = ConfigurationManager.AppSettings.Get("WhiteListedEmailCreditCard");
        private int ConfirmSleep = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ConfirmSleep"));
        private bool ActivationCompletion = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ActivationCompletion"));
        private int ActivationCompletionTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ActivationCompletionTime"));
        private bool CreditCardExpiryFormatFromBusinessSettings = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("CreditCardExpiryFormatFromBusinessSettings"));
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);
        private int ExtendBookingExpiryDate = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ExtendBookingExpiryDate"));
        private int ImageWidth = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageWidth"));
        private int ImageHeight = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageHeight"));
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private decimal SIM_To_ESIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["SIM_To_ESIMPrice"]);
        private decimal ESIM_To_SIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ESIM_To_SIMPrice"]);
        private decimal ESIM_To_ESIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ESIM_To_ESIMPrice"]);
        private decimal SIM_To_SIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["SIM_To_SIMPrice"]);
        private string CRMBlockedReason = System.Configuration.ConfigurationManager.AppSettings["CRMBlockedReason"];
        private string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        private string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");

        public SummaryResponse Summary(string MSISDN, bool isIntoEsim, int regid, out int code)
        {
            int PaymentId = 0;
            bool IsPaid = false;
            string _esimQR = string.Empty;
            SummaryResponse Results = new SummaryResponse();
            Booked_Numbers BookedNumberDetails = new Booked_Numbers();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = COUNTRY_CODE + MSISDN;

            using (WSCEntities db = new WSCEntities())
            {
                BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (BookedNumberDetails != null)
                {
                    if (BookedNumberDetails.SimReplacement != null && BookedNumberDetails.SimReplacement.IsBlocked == true)
                    {

                        ServicePayment PaymentDetails = new ServicePayment();
                        if (BookedNumberDetails.SimReplacement.ServesPaymentId != null)
                        {
                            PaymentId = BookedNumberDetails.SimReplacement.ServesPaymentId ?? 0;
                            PaymentDetails = db.ServicePayment.FirstOrDefault(x => x.ID == PaymentId && x.IsConfirmed == true && x.PaymentStatus == (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed);
                            string ReplacementOperation = isIntoEsim ? ereplacementOperation.eSIM.ToString() : ereplacementOperation.SIM.ToString();
                            if (PaymentDetails != null && BookedNumberDetails.SimReplacement.ReplacementOperation != ReplacementOperation)
                            {
                                code = -6;
                                return Results;
                            }
                        }
                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;
                            _esimQR = client.GetSMDPByMSISDN(MSISDN);
                        }
                        if (isIntoEsim) BookedNumberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                        else BookedNumberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                        db.SaveChanges();
                        //ESIM To ESIM 
                        if (isIntoEsim && (_esimQR != null && _esimQR != string.Empty))
                        {
                            Results.Price = ESIM_To_ESIMPrice;
                            if ((PaymentId != 0 && PaymentDetails != null) || BookedNumberDetails.SimReplacement.SkipPayment == true) Results.isPaid = true;
                            else Results.isPaid = false;
                        }
                        //SIM To ESIM
                        if (isIntoEsim && (_esimQR == null || _esimQR == string.Empty))
                        {
                            Results.Price = SIM_To_ESIMPrice;
                            if ((PaymentId != 0 && PaymentDetails != null) || BookedNumberDetails.SimReplacement.SkipPayment == true) Results.isPaid = true;
                            else Results.isPaid = false;
                        }
                        //ESIM To SIM
                        if (!isIntoEsim && (_esimQR != null && _esimQR != string.Empty))
                        {
                            Results.Price = ESIM_To_SIMPrice;
                            if ((PaymentId != 0 && PaymentDetails != null) || BookedNumberDetails.SimReplacement.SkipPayment == true) Results.isPaid = true;
                            else Results.isPaid = false;
                        }
                        //SIM To SIM
                        if (!isIntoEsim && (_esimQR == null || _esimQR == string.Empty))
                        {
                            Results.Price = SIM_To_SIMPrice;
                            if ((PaymentId != 0 && PaymentDetails != null) || BookedNumberDetails.SimReplacement.SkipPayment == true) Results.isPaid = true;
                            else Results.isPaid = false;


                        }
                        code = 0;
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;


                    }
                    else
                    {
                        code = 3;
                        return Results;
                    }
                }
                else
                {
                    code = -1;
                    return Results;

                }
            }


        }

        public bool BlockSIM(string MSISDN, bool block, string Email, int regid, out int code)
        {
            using (WSCEntities db = new WSCEntities())
            {

                VMSA.Common.ErrorHandling.ResultCode resultCode;
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = new Booked_Numbers();
                Registration userDetails = new Registration();
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);


                if (BookedNumberDetails != null)
                {
                    if (BookedNumberDetails.RegId == regid) userDetails = db.Registration.FirstOrDefault(x => x.ID == regid);
                    else userDetails = db.Registration.FirstOrDefault(x => x.ID == BookedNumberDetails.RegId);

                    if (block)
                    {
                        if (BookedNumberDetails.RegId == regid)
                        {
                            if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == false)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                if (result == 0)
                                {
                                    //UpdateSubscriptionResponse UpdateSubscription = Core.CRMIntegration.CRMWrapper.UpdateSubscription(new Core.CRMIntegration.UpdateSubscriptionRequest() { msisdn = MSISDN, Blockedreason = CRMBlockedReason });
                                    //if (UpdateSubscription.StatusCode != (int)CRMEnums.CRM_Response.Success || UpdateSubscription.Data == null || string.IsNullOrEmpty(UpdateSubscription.Data.ContactId))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateSubscription, in SimReplacement/block , Email=" + userDetails.Email, "ErrorCode: " + UpdateSubscription.StatusCode + " message: " + UpdateSubscription.Status, UpdateSubscription.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                    //    code = -2;
                                    //    return false;
                                    //}
                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        //db.SaveChanges();
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacementId = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;



                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = booked_numbers.BookedNumber });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("BlockSim", param);
                                    //HttpClientContext.Add("ResponseCode", "Normal");


                                    return true;


                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }
                            }
                            else
                            {
                                code = 0;
                                return true;
                            }




                        }
                        else
                        {
                            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regid && x.AccessTypeID == 1);
                            if (AccessDetails != null && BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == false)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                if (result == 0)
                                {
                                    //UpdateSubscriptionResponse DeactivateSIM = Core.CRMIntegration.CRMWrapper.DeactivateSIM(MSISDN);

                                    //if (DeactivateSIM.StatusCode != (int)CRMEnums.CRM_Response.Success || DeactivateSIM.Data == null || string.IsNullOrEmpty(DeactivateSIM.Data.ContactId))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeactivateSIM, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + DeactivateSIM.StatusCode + " message: " + DeactivateSIM.Status, DeactivateSIM.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                    //    code = -2;
                                    //    return false;
                                    //}

                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacement.Id = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;

                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = AccessDetails.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("LostSimData", param);
                                    //HttpClientContext.Add("ResponseCode", "Family");


                                    return true;
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }




                            }
                            else
                            {
                                code = 0;
                                return true;
                            }
                        }
                    }
                    else
                    {
                        if (BookedNumberDetails.RegId == regid)
                        {
                            if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == true)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    //ReactivateCustomerResponse ReactivateCustomer = Core.CRMIntegration.CRMWrapper.ReactivateCustomer(new Core.CRMIntegration.ReactivateCustomerRequest() { contactid = userDetails.CustomerID, email = userDetails.Email });

                                    //if (ReactivateCustomer.StatusCode != (int)CRMEnums.CRM_Response.Success || ReactivateCustomer.Data == null || string.IsNullOrEmpty(ReactivateCustomer.Data.contactid))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + ReactivateCustomer.StatusCode + " message: " + ReactivateCustomer.Status, ReactivateCustomer.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                    //    code = -2;
                                    //    return false;
                                    //}
                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = false };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacementId = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = false;
                                    }

                                    db.SaveChanges();
                                    //CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;



                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = booked_numbers.BookedNumber });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("BlockSim", param);
                                    //HttpClientContext.Add("ResponseCode", "Normal");


                                    return true;


                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }
                            }
                            else
                            {
                                code = 0;
                                return true;
                            }




                        }
                        else
                        {
                            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regid && x.AccessTypeID == 1);
                            if (AccessDetails != null && BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == true)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    //ReactivateCustomerResponse ReactivateCustomer = Core.CRMIntegration.CRMWrapper.ReactivateCustomer(new Core.CRMIntegration.ReactivateCustomerRequest() { contactid = userDetails.CustomerID, email = userDetails.Email });
                                    //if (ReactivateCustomer.StatusCode != (int)CRMEnums.CRM_Response.Success || ReactivateCustomer.Data == null || string.IsNullOrEmpty(ReactivateCustomer.Data.contactid))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + ReactivateCustomer.StatusCode + " message: " + ReactivateCustomer.Status, ReactivateCustomer.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                    //    code = -2;
                                    //    return false;
                                    //}

                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacement.Id = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;

                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = AccessDetails.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("LostSimData", param);
                                    //HttpClientContext.Add("ResponseCode", "Family");


                                    return true;
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }




                            }
                            else
                            {
                                code = 0;
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    code = -1;
                    return false;
                }


            }
        }

        public Payment Payment(string MSISDN, bool isIntoEsim, string CVV, int PaymentMethodId, int Regid, out ResponseCode responseCode)
        {
            UserCreditCard credit = new UserCreditCard();
            decimal multiplier = (decimal)Math.Pow(10, 2);
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Payment CreditCard = new Payment();
            Registration userReg = new Registration();
            Booked_Numbers numberDetails = new Booked_Numbers();
            List<ESimDetails> _esimDetails = new List<ESimDetails>();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {

                    userReg = db.Registration.FirstOrDefault(x => x.ID == Regid && x.IsActive);
                    numberDetails = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1 && p.SimReplacement != null && p.SimReplacement.IsBlocked == true);
                    if (numberDetails != null)
                    {
                        if (numberDetails.RegId != Regid)
                        {
                            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == numberDetails.ID && x.RegID == Regid && x.AccessTypeID == 1);
                            if (AccessDetails == null)
                            {
                                responseCode = ResponseCode.PhoneNumberNotFound;
                                return CreditCard;
                            }
                        }
                    }
                    else
                    {
                        responseCode = ResponseCode.PhoneNumberNotFound;
                        return CreditCard;
                    }

                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    int code;
                    SummaryResponse NumberSummary = Summary(MSISDN, isIntoEsim, Regid, out code);

                    decimal SimReplacementPrice = NumberSummary.Price;
                    decimal SimReplacementPriceFinalCost = Math.Ceiling((SimReplacementPrice * multiplier)) / multiplier;
                    decimal EsimSIMVATAmount = Math.Ceiling(((SimReplacementPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                    decimal SIMCostVatIncluded = Math.Ceiling((SimReplacementPriceFinalCost + EsimSIMVATAmount) * multiplier) / multiplier;
                    var lstpayment = new List<PaymentItem>();
                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee, ExtraDetails = numberDetails.BookedNumber });
                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    int currentCreditCardId = -99;
                    if (PaymentMethodId != 0 && PaymentMethodId != -1) credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == Regid && p.IsActive && p.CreditID == PaymentMethodId);
                    else credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == Regid && p.IsActive);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }
                    if (SIMCostVatIncluded == 0 && CVV == "000")
                    {
                        numberDetails.SimReplacement.SkipPayment = true;
                        if (isIntoEsim) numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                        else numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        if (isIntoEsim)
                        {
                            _esimDetails = db.ESimDetails.Where(x => x.RegID == numberDetails.RegId && x.BookedNumberID == numberDetails.ID).ToList();
                            if (_esimDetails.Count > 0 && _esimDetails != null) _esimDetails.ForEach(x => x.IsValid = false);
                            ESimDetails SimDetails = (new ESimDetails
                            {
                                RegID = numberDetails.RegId ?? 0,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = isIntoEsim,
                                BookedNumberID = numberDetails.ID
                            });
                            db.ESimDetails.Add(SimDetails);
                        }
                        db.SaveChanges();
                        return CreditCard;
                    }

                    string BenefitedUID = userReg.AccountNumber;
                    if (numberDetails != null && (numberDetails.CRMAccountID != null || numberDetails.CRMAccountID != string.Empty))
                    {
                        BenefitedUID = numberDetails.CRMAccountID;
                    }
                    string MainUaid = userReg.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = numberDetails.CRMAccountID;
                    }
                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = MainUaid;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                    var cardInfo = paymentgateway.GetCreditCardInfo(currentCreditCardId);
                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee.ToString();
                    paymentRequest.CardId = currentCreditCardId;
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = BenefitedUID;
                    paymentRequest.CVV = CVV;

                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                    // paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), numberDetails.CRMAccountID);
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.SIMChangeFee,
                        MSISDN = numberDetails.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = Regid,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = SimReplacementPrice,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);

                    db.SaveChanges();

                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        numberDetails.SimReplacement.ServesPaymentId = servicePayment.ID;
                        responseCode = 0;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        numberDetails.SimReplacement.ServesPaymentId = servicePayment.ID;
                        if (isIntoEsim) numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                        else numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                        if (isIntoEsim)
                        {
                            _esimDetails = db.ESimDetails.Where(x => x.RegID == numberDetails.RegId && x.BookedNumberID == numberDetails.ID).ToList();
                            if (_esimDetails.Count > 0 && _esimDetails != null) _esimDetails.ForEach(x => x.IsValid = false);
                            ESimDetails SimDetails = (new ESimDetails
                            {
                                RegID = numberDetails.RegId ?? 0,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = isIntoEsim,
                                BookedNumberID = numberDetails.ID
                            });
                            db.ESimDetails.Add(SimDetails);
                        }
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;

                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;
                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return CreditCard;
                    }
                }


                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "SimReplacement");
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }

            }
        }

        public bool PaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, string MSISDN, bool isIntoEsim, int Regid, out int responseCode)
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            bool CreditCard = false;
            Registration userReg = new Registration();
            Booked_Numbers numberDetails = new Booked_Numbers();
            List<ESimDetails> _esimDetails = new List<ESimDetails>();
            using (WSCEntities db = new WSCEntities())
            {


                userReg = db.Registration.FirstOrDefault(x => x.ID == Regid && x.IsActive);
                numberDetails = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1 && p.SimReplacement != null && p.SimReplacement.IsBlocked == true);
                if (numberDetails != null)
                {
                    if (numberDetails.RegId != Regid)
                    {
                        Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == numberDetails.ID && x.RegID == Regid && x.AccessTypeID == 1);
                        if (AccessDetails == null)
                        {
                            responseCode = -1;
                            return CreditCard;
                        }
                    }
                }
                else
                {
                    responseCode = -1;
                    return CreditCard;
                }

                int code;
                SummaryResponse NumberSummary = Summary(MSISDN, isIntoEsim, Regid, out code);

                decimal SimReplacementPrice = NumberSummary.Price;
                decimal SimReplacementPriceFinalCost = Math.Ceiling((SimReplacementPrice * multiplier)) / multiplier;
                decimal EsimSIMVATAmount = Math.Ceiling(((SimReplacementPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                decimal SIMCostVatIncluded = Math.Ceiling((SimReplacementPriceFinalCost + EsimSIMVATAmount) * multiplier) / multiplier;
                var lstpayment = new List<PaymentItem>();
                lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee, ExtraDetails = numberDetails.BookedNumber });

                string BenefitedUID = numberDetails.Registration.AccountNumber;
                if (numberDetails != null && (numberDetails.CRMAccountID != null || numberDetails.CRMAccountID != string.Empty))
                {
                    BenefitedUID = numberDetails.CRMAccountID;
                }
                string MainUaid = numberDetails.Registration.AccountNumber;
                if (MainUaid == null)
                {
                    MainUaid = numberDetails.CRMAccountID;
                }

                PaymentRequest paymentRequest = new PaymentRequest();
                paymentRequest.Apple_Header = new AppleHeader();
                paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
                paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                paymentRequest.Apple_Data = apple_data;
                paymentRequest.Apple_Signature = apple_signature;
                paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                //paymentRequest.Apple_PaymentMethod = Payment_type;
                paymentRequest.Items = lstpayment.ToArray();
                paymentRequest.EmailAddresss = emailAddresss;
                paymentRequest.UserIp = userIp;
                paymentRequest.UID = MainUaid;
                paymentRequest.Channel = ChannelID;
                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                paymentRequest.IsOnlinePayment = false;
                paymentRequest.Benefited_UID = BenefitedUID;


                paymentresponse = paymentgateway.Pay(paymentRequest, numberDetails.BookedNumber);
                try
                {
                    if (Convert.ToInt32(paymentresponse.Status) == -100)
                    {
                        responseCode = 27;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
                    {
                        responseCode = -7;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    {
                        responseCode = -8;
                        return CreditCard;
                    }
                }
                catch (Exception ex)
                {

                }
                int ServiceId;
                if (isIntoEsim) ServiceId = (int)Core.Utilites.Services.EsimPayment;
                else ServiceId = (int)Core.Utilites.Services.SIMChangeFee;
                var servicepayment = new ServicePayment
                {
                    ServiceId = ServiceId,
                    MSISDN = numberDetails.BookedNumber,
                    PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                    Amount = SIMCostVatIncluded,
                    ChannelId = ChannelID,
                    CreationDate = DateTime.Now,
                    RegId = Regid,
                    PAYID = paymentresponse.PAYID,
                    OrderID = paymentresponse.OrderId,
                    PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                };

                if (isIntoEsim) numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                else numberDetails.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                if (isIntoEsim)
                {
                    _esimDetails = db.ESimDetails.Where(x => x.RegID == numberDetails.RegId && x.BookedNumberID == numberDetails.ID).ToList();
                    if (_esimDetails.Count > 0 && _esimDetails != null) _esimDetails.ForEach(x => x.IsValid = false);
                    ESimDetails SimDetails = (new ESimDetails
                    {
                        RegID = numberDetails.RegId ?? 0,
                        //IMSI = IMSI,
                        IsValid = true,
                        IsESIM = isIntoEsim,
                        BookedNumberID = numberDetails.ID
                    });
                    db.ESimDetails.Add(SimDetails);
                }

                db.ServicePayment.Add(servicepayment);
                //numberDetails.SimReplacement.ServesPaymentId = servicepayment.ID;

                db.SaveChanges();

                numberDetails.SimReplacement.ServesPaymentId = servicepayment.ID;

                db.SaveChanges();

                return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
            }

        }


        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {
                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                        db.SaveChanges();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.EsimPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.SIMChangeFee)
                            ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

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
                    else
                        responseCode = -2;
                    return false;
                }

            }
        }

        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    PostEventData postEventData = new PostEventData();
                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            if (!servicepayment.IsServiceDelivered)
                            {
                                var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                                paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                                //var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                //comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.Success);
                            }
                            else
                            {
                                responseCode = 0;
                                return true;
                            }
                        }
                        else
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                    else if (status == ePaymentStatus.DECLINED)
                    {

                        var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                        if (oneTimeRechargeByCardLog != null)
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                        responseCode = 5;
                        return true;
                    }
                    else
                    {
                        responseCode = 5;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public bool UpdateServiceAndConfirmDeliveryOnlinePayment(int paymentTransactionId, ExternalApis.ServiceStatus status)
        {
            using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
            {
                client.UpdateServiceStatusAsync(new ExternalApis.ServiceStatusObj { status = status, transactionID = paymentTransactionId });
            }
            return true;
        }

        public ReplacmentSimActivationResponse Activation(string MSISDN, string Email, int Regid)
        {
            decimal simPrice = 0;
            bool isIntoEsim = false;
            int code;
            int PaymentTransactionId = 0;
            int PaymentId = 0;
            ServicePayment PaymentDetails = new ServicePayment();


            ReplacmentSimActivationResponse Results = new ReplacmentSimActivationResponse();


            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                if (NumberDetails != null && NumberDetails.SimReplacement != null)
                {
                    Registration UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.Email == NumberDetails.Email && x.IsActive == true);
                    //AbsherDetails absherDetails = db.AbsherDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == Regid && x.ExpiryTime > DateTime.Now);
                    var CheckIdentity = CheckUserIdentity(Regid);
                    //Registration UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.ID == NumberDetails.RegId && x.IsActive == true);
                    //AbsherDetails absherDetails = db.AbsherDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == Regid && x.ExpiryTime > DateTime.Now);
                    //if (absherDetails == null)
                    if (/*absherDetails == null*/ CheckIdentity.Response.IsSuccess == false || CheckIdentity.Response.Code != 8)
                    {

                        //Results.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        Results.Response = CheckIdentity.Response;
                        return Results;
                    }
                    ESimDetails IMSIDetails = null;
                    POPlanServices Client = new POPlanServices();
                    var POProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);

                    if (/*NumberDetails.ProductCode == "2"*/POProdact.Any(x => x.ProductCode == Convert.ToInt16(NumberDetails.ProductCode)))
                    {
                        IMSIDetails = db.ESimDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == NumberDetails.RegId && x.BookedNumberID == NumberDetails.ID);
                    }
                    else
                    {
                        IMSIDetails = db.ESimDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == Regid && x.BookedNumberID == NumberDetails.ID);
                    }


                    if (IMSIDetails == null)
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                        return Results;
                    }

                    if (IMSIDetails == null)
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                        return Results;
                    }
                    if (NumberDetails.SimReplacement.ReplacementOperation != null && NumberDetails.SimReplacement.ReplacementOperation == ereplacementOperation.eSIM.ToString()) isIntoEsim = true;
                    //call Summary Api to Get The SimPrice 
                    SummaryResponse _summary = Summary(MSISDN, isIntoEsim, Regid, out code);
                    if (code == 0)
                    {
                        simPrice = _summary.Price;
                    }

                    if (NumberDetails.SimReplacement.ServesPaymentId != null || NumberDetails.SimReplacement.SkipPayment == true)
                    {
                        if (!(NumberDetails.SimReplacement.SkipPayment == true))
                        {
                            PaymentId = NumberDetails.SimReplacement.ServesPaymentId ?? 0;
                            PaymentDetails = db.ServicePayment.FirstOrDefault(x => x.ID == PaymentId && x.IsConfirmed == true /*&& x.PaymentStatus == (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed*/);
                            if (PaymentDetails == null)
                            {
                                Results.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                                return Results;
                            }
                            else
                            {
                                PaymentTransactionId = PaymentDetails.PaymentTransactionId ?? 0;
                            }
                        }
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                        return Results;
                    }

                    if (NumberDetails.RegId == Regid && NumberDetails.SimReplacement.IsBlocked == true)
                    {


                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            LP.WSC.Micro.SimReplacement.API.ActivationService.SelfCareSIMReplacementResponse ActivationResults = new ActivationService.SelfCareSIMReplacementResponse();


                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;

                            ActivationResults = client.SelfCareReplaceSIM(new ActivationService.SelfCareSIMReplacementRequest
                            {
                                IAMToken = CheckIdentity.AbsherToken,
                                IsESIM = IMSIDetails.IsESIM ?? false,
                                MSISDN = NumberDetails.BookedNumber,
                                SIMCode = IMSIDetails.IMSI,
                                IDType = string.Empty,
                                IDNumber = string.Empty,
                                SourceBrand = ActivationService.BrandsEnum.Virgin,
                                CountryCode = COUNTRY_CODE,
                                CRMAccountId = UserRegistrationDetails.CustomerID,
                                PaymentTransactionId = PaymentTransactionId,
                                SimPrice = simPrice

                            });


                            var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "simreplacement");


                            if (ActivationResults.IsPassed == true)
                            {
                                if (NumberDetails.SimReplacement.ReplacementOperation == ereplacementOperation.eSIM.ToString())
                                {
                                    Results.smdp_url = ActivationResults.SMDB_URL;
                                    NumberDetails.SimReplacement.IsActivated = true;
                                    NumberDetails.SimReplacement.IsBlocked = false;
                                }
                                else
                                {
                                    Results.smdp_url = string.Empty;
                                    NumberDetails.SimReplacement.IsActivated = true;
                                    NumberDetails.SimReplacement.IsBlocked = false;
                                }
                                bool ISKSA = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ISKSA"]);
                                if (ISKSA)
                                {
                                    

                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.Token == CheckIdentity.AbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                }
                                db.SaveChanges();
                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Results;
                            }
                            else
                            {
                                NumberDetails.SimReplacement.IsActivated = false;
                                Results.Response = ActivationMapedResponseError(Convert.ToInt16(ActivationResults.ResponseCode));
                                LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + ActivationResults.ResponseMessage + "ResponseCode=" + ActivationResults.ResponseCode, null);

                                if (ActivationResults.ResponseCode == ConfigurationManager.AppSettings["AbsherInvalidTokenResponseCode"])
                                {

                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.Token == CheckIdentity.AbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;

                                }
                                db.SaveChanges();
                                return Results;
                            }
                        }


                    }
                    else if (NumberDetails.RegId != Regid && db.Access.Any(x => x.BookedNumberID == NumberDetails.ID && x.RegID == Regid && x.AccessTypeID == 1) && NumberDetails.SimReplacement.IsBlocked == true)
                    {
                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            using (ActivationService.ActivationServiceClient SubAccount = new ActivationService.ActivationServiceClient())
                            {
                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                client.ClientCredentials.UserName.Password = _activationPassword;

                                LP.WSC.Micro.SimReplacement.API.ActivationService.SelfCareSIMReplacementResponse ActivationResults = SubAccount.SelfCareReplaceSIM(new ActivationService.SelfCareSIMReplacementRequest
                                {
                                    IAMToken = CheckIdentity.AbsherToken,
                                    IsESIM = IMSIDetails.IsESIM ?? false,
                                    MSISDN = NumberDetails.BookedNumber,
                                    SIMCode = IMSIDetails.IMSI,
                                    IDType = string.Empty,
                                    IDNumber = string.Empty,
                                    SourceBrand = ActivationService.BrandsEnum.Virgin,
                                    CountryCode = COUNTRY_CODE,
                                    CRMAccountId = NumberDetails.CRMAccountID,
                                    PaymentTransactionId = PaymentTransactionId,
                                    SimPrice = simPrice

                                });
                                var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "simreplacement");

                                if (ActivationResults.IsPassed == true)
                                {
                                    if (NumberDetails.SimReplacement.ReplacementOperation == ereplacementOperation.eSIM.ToString())
                                    {
                                        Results.smdp_url = ActivationResults.SMDB_URL;
                                        NumberDetails.SimReplacement.IsActivated = true;
                                        NumberDetails.SimReplacement.IsBlocked = false;
                                    }
                                    else
                                    {
                                        Results.smdp_url = string.Empty;
                                        NumberDetails.SimReplacement.IsActivated = true;
                                        NumberDetails.SimReplacement.IsBlocked = false;
                                    }

                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.Token == CheckIdentity.AbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                    db.SaveChanges();

                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                                else
                                {
                                    NumberDetails.SimReplacement.IsActivated = false;
                                    Results.Response = ActivationMapedResponseError(Convert.ToInt16(ActivationResults.ResponseCode));
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + ActivationResults.ResponseMessage + "ResponseCode=" + ActivationResults.ResponseCode, null);

                                    if (ActivationResults.ResponseCode == ConfigurationManager.AppSettings["AbsherInvalidTokenResponseCode"])
                                    {
                                        db.AbsherDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.Token == CheckIdentity.AbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;

                                    }
                                    db.SaveChanges();
                                    return Results;
                                }
                            }



                        }
                    }
                    else
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Results;
                    }
                }
                else
                {


                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
            }
        }


        public Core.General.ResponseResult ActivationMapedResponseError(int ErrorCode)
        {
            Core.General.ResponseResult _activationMapedResponseError = new Core.General.ResponseResult();

            switch (ErrorCode)
            {
                case 1:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                    return _activationMapedResponseError;
                case 3:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 12:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NewIMSIAlreadyActivated].Result;
                    return _activationMapedResponseError;
                case 13:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IMSINotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 15:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidCustomerId].Result;
                    return _activationMapedResponseError;
                case 16:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.Kitalreadyactivated].Result;
                    return _activationMapedResponseError;
                case 21:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbersAtNobill].Result;
                    return _activationMapedResponseError;
                case 22:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.FailedToGetAvailableNumbersFromNobill].Result;
                    return _activationMapedResponseError;
                case 24:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SimSubscriptionTypeIsNotFound].Result;
                    return _activationMapedResponseError;
                case 25:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MaxNumberOfSubscriptionsReached].Result;
                    return _activationMapedResponseError;
                case 34:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PreAssignedMsisdnNIsNotAvailable].Result;
                    return _activationMapedResponseError;
                case 60:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IDNotFoundInNIC].Result;
                    return _activationMapedResponseError;
                case 61:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.DeviceIdNotRegistered].Result;
                    return _activationMapedResponseError;
                case 62:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotMatchNIC].Result;
                    return _activationMapedResponseError;
                case 65:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiRequestError].Result;
                    return _activationMapedResponseError;
                case 70:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIdDigits].Result;
                    return _activationMapedResponseError;
                case 103:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
                    return _activationMapedResponseError;
                case 105:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSIMNumber].Result;
                    return _activationMapedResponseError;
                case 106:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileAlreadyActivated].Result;
                    return _activationMapedResponseError;
                case 107:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberNotFound].Result;
                    return _activationMapedResponseError;
                case 108:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberActivatedWithDifferentID].Result;
                    return _activationMapedResponseError;
                case 109:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoActiveSIMFoundForMobileNumber].Result;
                    return _activationMapedResponseError;
                case 110:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MinimumOneActiveSIMShouldRemain].Result;
                    return _activationMapedResponseError;
                case 111:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationAlreadyInProgress].Result;
                    return _activationMapedResponseError;
                case 112:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidVirginKit].Result;
                    return _activationMapedResponseError;
                case 119:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidGeoLocation].Result;
                    return _activationMapedResponseError;
                case 121:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationNotFound].Result;
                    return _activationMapedResponseError;
                case 122:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MSISDNNotBelongToIDNumber].Result;
                    return _activationMapedResponseError;
                case 123:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IDTypeMismatched].Result;
                    return _activationMapedResponseError;
                case 125:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.KithasmorethanoneIMSIorthekitisnotmapped].Result;
                    return _activationMapedResponseError;
                case 129:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SIMReplacementRequestIsAlreadyInProgress].Result;
                    return _activationMapedResponseError;
                case 131:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.RestrictedIdType].Result;
                    return _activationMapedResponseError;
                case 132:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                    return _activationMapedResponseError;
                case 133:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.TheProvidedSIMIsAlreadyUsed].Result;
                    return _activationMapedResponseError;
                case 150:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredSematiToken].Result;
                    return _activationMapedResponseError;
                case 151:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiGeofence].Result;
                    return _activationMapedResponseError;
                case 159:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationBlockedForSameIDNumber].Result;
                    return _activationMapedResponseError;
                case 163:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiNoExceptionCaseForDiplomatic].Result;
                    return _activationMapedResponseError;
                case 166:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotEligible].Result;
                    return _activationMapedResponseError;
                case 167:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiOTP].Result;
                    return _activationMapedResponseError;
                case 173:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSubscriptionType].Result;
                    return _activationMapedResponseError;
                case 181:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbers].Result;
                    return _activationMapedResponseError;
                case 191:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoBookingAvailable].Result;
                    return _activationMapedResponseError;
                case 220:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PaymentIsNotCompleted].Result;
                    return _activationMapedResponseError;
                case 221:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIAMToken].Result;
                    return _activationMapedResponseError;
                case 222:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredIAMToken].Result;
                    return _activationMapedResponseError;
                case 224:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableESIM].Result;
                    return _activationMapedResponseError;
                case 225:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.AuthenticationMethodExceededTheLimit].Result;
                    return _activationMapedResponseError;
                case 237:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.RejectedrequestYoucannotusetheSIMkitcode].Result;
                    return _activationMapedResponseError;
                default:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                    return _activationMapedResponseError;

            }
            _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;

            return _activationMapedResponseError;
        }


        public DataContact.SimReplacement.UserIdentity CheckUserIdentity(int RegId)
        {
            DataContact.SimReplacement.UserIdentity _userIdentity = new DataContact.SimReplacement.UserIdentity();
            using (WSCEntities db = new WSCEntities())
            {
                var AbsherCategory=db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "simreplacement");
                AbsherDetails AbsherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.IsValid == true && x.ExpiryTime >= DateTime.Now && (x.Category == AbsherCategory.ID || x.Category == null));
                if (AbsherToken != null)
                {
                    _userIdentity.AbsherToken = AbsherToken.Token;
                    _userIdentity.IsValid = true;
                }
                else if (db.UserIdentity.Any(x => x.RegId == RegId))
                {
                    DataAccess.UserIdentity _userIdentityDetails = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);
                    IdentityImages image = _userIdentityDetails.IdentityImages.FirstOrDefault(x => x.UserIdentityID == _userIdentityDetails.ID && x.Type == (int)IdentityImageType.UserSignature);
                    if (image != null)
                    {
                        _userIdentity.IsValid = true;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.Success].Result;



                    }
                    else
                    {
                        _userIdentity.IsValid = false;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.NoUserSignatureData].Result;
                    }



                }
                else
                {
                    _userIdentity.IsValid = false;
                    _userIdentity.AbsherToken = null;
                    _userIdentity.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                }



            }



            return _userIdentity;
        }

    }
}



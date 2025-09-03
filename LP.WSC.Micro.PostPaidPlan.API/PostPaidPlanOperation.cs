using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.PostPaidPlan;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System.Net;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.Core.Utilities.Logging;
using Services = LP.WSC.Micro.DataContract.PostPaidPlan.Services;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Reflection.Emit;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using RestSharp;
using booleanResult = LP.WSC.Micro.DataContract.PostPaidPlan.booleanResult;
using System.Configuration;
using System.Globalization;
using LP.WSC.Core.POPlanServices;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json;
using System.IO;

namespace LP.WSC.Micro.PostPaidPlan.API
{
    public class PostPaidPlanOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private decimal VatValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VatValue"]);
        private static List<string> _suspendReasons = ConfigurationManager.AppSettings["SuspendReasons"].ToStringList();
        private decimal _CreditLimitPercentage = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["CreditLimitPercentage"]);




        public booleanResult Suspend(string MSISDN, string Reason)
        {
            SuspendResponse OSuspendResponseResponse = new SuspendResponse();
            booleanResult Result = new booleanResult();
            string Email = string.Empty;
            SuspentionReason result;
            //if (Reason != null)
            //{
            //    switch (Reason)
            //    {
            //        case "BadDebtOnDebtReview":
            //            result = SuspentionReason.BadDebtOnDebtReview;
            //            break;
            //        case "ArrearsAndCollections":
            //            result = SuspentionReason.ArrearsAndCollections;
            //            break;
            //        case "DUNNING":
            //            result = SuspentionReason.DUNNING;
            //            break;
            //        default:
            //            result = SuspentionReason.DUNNING;
            //            break;
            //    }


            //}
            //else
            //{
            result = SuspentionReason.ArrearsAndCollections;
            //}

            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (userNumber != null)
                    {
                        OSuspendResponseResponse = CRMWrapper.Suspend(new SuspendRequest() { PhoneNo = MSISDN, Level = Level.Subscription, Note = null, Reason = result });

                        if (OSuspendResponseResponse.ErrorCode == "0")
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {

                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Result;
            }
            //}
            //else
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Result;
            //}
        }
        public ReasoneResult SuspendReasons()
        {
            ReasoneResult Result = new ReasoneResult();
            Result.Reasones = _suspendReasons;

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public booleanResult Reconnect(string MSISDN)
        {
            ReconnectResponse OReconnectResponse = new ReconnectResponse();
            booleanResult Result = new booleanResult();
            string Email = string.Empty;


            ReconnectionReason result;
            //if (Reason != null)
            //{
            //    switch (Reason)
            //    {
            //        case "AmountPaid":
            //            result = ReconnectionReason.AmountPaid;
            //            break;
            //        case "VIPCustomer":
            //            result = ReconnectionReason.VIPCustomer;
            //            break;
            //        case "Lost":
            //            result = ReconnectionReason.Lost;
            //            break;
            //        case "Exception":
            //            result = ReconnectionReason.Exception;
            //            break;
            //        case "Others":
            //            result = ReconnectionReason.Others;
            //            break;
            //        default:
            //            result = ReconnectionReason.Others;
            //            break;
            //    }


            //}
            //else
            //{
            result = ReconnectionReason.Others;
            //}

            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (userNumber != null)
                    {
                        OReconnectResponse = CRMWrapper.Reconnect(new ReconnectRequest() { PhoneNo = MSISDN, Level = Level.Subscription, Note = null, Reason = result });

                        if (OReconnectResponse.ErrorCode == "0")
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {

                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Result;
            }
            //}
            //else
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Result;
            //}
        }

        public DowngradeDetailsResponse DowngradeDetails(string MSISDN)
        {
            GetDowngradeDetailsResponse ODowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            DowngradeDetailsResponse Result = new DowngradeDetailsResponse();
            string Email = string.Empty;




            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    using (WSCEntities db = new WSCEntities())
                    {
                        Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (userNumber != null)
                        {
                            ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });
                            var PostPaidCurrent = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = MSISDN });
                            if (ODowngradeDetailsResponse != null)
                            {
                                DateTime? effectiveDate = null;
                                string dateFormat = "M/d/yyyy h:mm:ss tt";
                                if (ODowngradeDetailsResponse.EffectiveDate != null)
                                    effectiveDate = DateTime.ParseExact(ODowngradeDetailsResponse.EffectiveDate, dateFormat, CultureInfo.InvariantCulture);
                                if (PostPaidCurrent != null && PostPaidCurrent.PricePlanCode != ODowngradeDetailsResponse.PricePlanCode)
                                {
                                    Result.Status = ODowngradeDetailsResponse.Status;
                                    Result.EffectiveDate = effectiveDate.ToWSCFormat();
                                    Result.PricePlanName = ODowngradeDetailsResponse.PricePlanName;
                                    Result.PricePlanCode = ODowngradeDetailsResponse.PricePlanCode;
                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {

                                Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public booleanResult CancelDowngrade(string MSISDN)
        {
            GetDowngradeDetailsResponse ODowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            CancelDowngradeResponse OCancelDowngradeResponse = new CancelDowngradeResponse();
            booleanResult Result = new booleanResult();
            string Email = string.Empty;




            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    using (WSCEntities db = new WSCEntities())
                    {
                        Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (userNumber != null)
                        {
                            ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                            if (ODowngradeDetailsResponse.ID != null)
                            {

                                OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });

                                if (OCancelDowngradeResponse.ErrorCode == "0" || OCancelDowngradeResponse.ResultValue == "Success")
                                {

                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;
                                }
                                else
                                {

                                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoDowngradeRecourdforthatnumber].Result;
                                return Result;

                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public ExchangePlanSummaryResponse ExchangePlanSummary(string MSISDN, string PPLCode)
        {
            ResultCode resultCode;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            decimal _planAdvancePaymentAmount = 0;
            decimal Deffrantoldandnewbudel = 0;
            GetSubscriptionDataResponse PostPaidCurrent = new GetSubscriptionDataResponse();
            ExchangePlanSummaryResponse Result = new ExchangePlanSummaryResponse();
            EvaluateCustomerResponse evaluateCustomerResponse = null;
            decimal currentAdvancePaymentAmount = 0;
            decimal nextplanprice = 0;
            decimal currentplanprice = 0;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string lang = HttpClientContext.Get("Lang").ToLower();
            bool ispostpaid = false;
            GetFullOutstandingAmountResponse OFullOutstandingAmountResponse = new GetFullOutstandingAmountResponse();

            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    // Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (numberdetails == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }
                    string value;
                    string ProductCode = null;
                    int PropertyValue = NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
                    if (value != null)
                        ProductCode = value;

                    if (string.IsNullOrEmpty(ProductCode))
                        ProductCode = numberdetails.ProductCode;

                    if (postpaidproducts.Contains(ProductCode))
                        ispostpaid = true;


                    string userid = getUserIdNumber(MSISDN, true, lang);
                    if (userid != null)
                    {
                        bool AllowedAction = false;


                        if (ispostpaid)
                        {

                            evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = userid, MSISDN = MSISDN, PPLCode = PPLCode, TransactionType = 2 });
                            AllowedAction = evaluateCustomerResponse.AllowPPLUpgrade;

                        }
                        else
                        {
                            evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = userid, MSISDN = MSISDN, PPLCode = PPLCode, TransactionType = 3 });
                            AllowedAction = evaluateCustomerResponse.AllowPreToPostMigration;
                        }

                        if (AllowedAction)
                        {
                            var ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });
                            if (ODowngradeDetailsResponse != null && ODowngradeDetailsResponse.Status == 1)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.UserHasScheduledDowngrade].Result;
                                return Result;
                            }
                            POPlanServices client = new POPlanServices();



                            PostPaidCurrent = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = MSISDN });
                            List<PredefinedPlan> PredefinedPlanService = new List<PredefinedPlan>();
                            if (ispostpaid)
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(ProductCode), MSISDN = MSISDN }, out resultCode);
                            else
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = 10, MSISDN = MSISDN }, out resultCode);

                            //---------------Plan Amount to pay (it is the deffrant bettwen old plan price and the new plan price) ----------------------------
                            if (ispostpaid)
                            {
                                currentplanprice = PredefinedPlanService.FirstOrDefault(x => x.Code == PostPaidCurrent.PricePlanCode).PlanPrice.NetCost;
                                nextplanprice = PredefinedPlanService.FirstOrDefault(x => x.Code == PPLCode).PlanPrice.NetCost;

                                if (PostPaidCurrent.AdvancePaymentBalance < 0)
                                    currentAdvancePaymentAmount = PostPaidCurrent.AdvancePaymentBalance * -1;
                                else
                                    currentAdvancePaymentAmount = PostPaidCurrent.AdvancePaymentBalance;

                                if (evaluateCustomerResponse.AdvancePaymentAmount > currentAdvancePaymentAmount)
                                    Deffrantoldandnewbudel = evaluateCustomerResponse.AdvancePaymentAmount - currentAdvancePaymentAmount;
                                else
                                    Deffrantoldandnewbudel = 0;




                            }
                            else
                            {
                                Deffrantoldandnewbudel = evaluateCustomerResponse.AdvancePaymentAmount;
                            }


                        }

                        if (evaluateCustomerResponse != null && AllowedAction)
                        {

                            if (ispostpaid)
                            {
                                Result.RankScoreSource = evaluateCustomerResponse.RankScoreSource;
                                Result.AdvancePaymentAmount = currentAdvancePaymentAmount;
                                Result.DepositAmount = evaluateCustomerResponse.DepositAmount;
                                Result.IsEligible = AllowedAction;
                                Result.PlanAdvancePaymentAmount = evaluateCustomerResponse.AdvancePaymentAmount == 0 ? 0 : evaluateCustomerResponse.AdvancePaymentAmount;
                                Result.VatValue = VatValue;
                                Result.EligibilityCreditLimitAmount = nextplanprice == 0 ? 0 : nextplanprice * _CreditLimitPercentage;
                                Result.PaymentAmount = Deffrantoldandnewbudel;

                                if (VatValue > 0)
                                    Result.TotalAmount = evaluateCustomerResponse.AdvancePaymentAmount;//(Deffrantoldandnewbudel + Result.DepositAmount) * (1 + VatValue);
                                else
                                    Result.TotalAmount = evaluateCustomerResponse.AdvancePaymentAmount; //(Deffrantoldandnewbudel + Result.DepositAmount);


                                Result.RemainingAdvancepayment = currentAdvancePaymentAmount;

                                Result.OldbundlePrice = currentplanprice;
                                Result.NewbundlePrice = nextplanprice;

                                //if (currentplanprice < nextplanprice)
                                //{
                                //    OFullOutstandingAmountResponse = CRMWrapper.FullOutstandingAmount(new GetFullOutstandingAmountRequest() { MSISDN = MSISDN });

                                //    if (OFullOutstandingAmountResponse.FullOutstandingAmount != 0)
                                //        Result.TotalAmountWithUnpaidBills = OFullOutstandingAmountResponse.FullOutstandingAmount + Result.TotalAmount;
                                //}
                            }
                            else
                            {
                                Result.RankScoreSource = evaluateCustomerResponse.RankScoreSource;
                                Result.AdvancePaymentAmount = evaluateCustomerResponse.AdvancePaymentAmount;
                                Result.DepositAmount = evaluateCustomerResponse.DepositAmount;
                                Result.IsEligible = AllowedAction;
                                Result.PlanAdvancePaymentAmount = evaluateCustomerResponse.AdvancePaymentAmount;
                                Result.VatValue = VatValue;
                                Result.EligibilityCreditLimitAmount = evaluateCustomerResponse.AdvancePaymentAmount == 0 ? 0 : evaluateCustomerResponse.AdvancePaymentAmount * _CreditLimitPercentage;
                                Result.PaymentAmount = evaluateCustomerResponse.AdvancePaymentAmount;

                                Result.TotalAmount = evaluateCustomerResponse.AdvancePaymentAmount;

                                Result.RemainingAdvancepayment = 0;

                                Result.OldbundlePrice = currentplanprice;
                                Result.NewbundlePrice = evaluateCustomerResponse.AdvancePaymentAmount;
                            }







                            //if (VatValue > 0)
                            //    Result.TotalAmount = (_planAdvancePaymentAmount + Result.DepositAmount) * (1 + VatValue);
                            //else
                            //    Result.TotalAmount = (_planAdvancePaymentAmount + Result.DepositAmount);

                            //if (evaluateCustomerResponse.AdvancePaymentAmount > Result.TotalAmount)
                            //    Result.RemainingAdvancepayment = evaluateCustomerResponse.AdvancePaymentAmount - Result.TotalAmount;

                            //if (evaluateCustomerResponse.AdvancePaymentAmount > 0 && (Result.TotalAmount > evaluateCustomerResponse.AdvancePaymentAmount))
                            //    Result.TotalAmount = Result.TotalAmount - evaluateCustomerResponse.AdvancePaymentAmount;
                            //else
                            //    Result.TotalAmount = evaluateCustomerResponse.AdvancePaymentAmount - Result.TotalAmount;

                            //if (evaluateCustomerResponse.AdvancePaymentAmount > Result.TotalAmount)
                            //{

                            //    Result.TotalAmount = 0;
                            //}

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.CustomerIDNotEligibleforPostpaidplan].Result;
                            return Result;
                        }

                    }

                    else
                    {
                        Result.IsEligible = false;
                        Result.Response = (new ValidationMsg())[ResponseCode.CustomerIDNotEligibleforPostpaidplan].Result;
                        return Result;
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }



        public booleanResult OfflineExchangePlanPayment(string MSISDN, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, int PaymentMethodId, string PPLCode)
        {

            bool result = false;
            string ChannelID = "Web";
            string comment = null;
            booleanResult Result = new booleanResult();
            string userIp = "10.10.10.10";
            MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            GetDowngradeDetailsResponse ODowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            CancelDowngradeResponse OCancelDowngradeResponse = new CancelDowngradeResponse();

            SubscribtionData subscribtionDetails;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }

            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            string emailAddresss = ClientContext.Instance["Email"];


            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    // var threshold = db.Threshold.FirstOrDefault(x => x.IsActive == 1 && x.RegId == regId && x.TypeID == 1);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    if (amount >= 0.1m)
                    {

                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);

                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }

                        decimal AmountWithVat = amount;

                        AuthorizeClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == 1*/);

                        if (userCreditCard == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            return Result;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            return Result;
                        }

                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


                        if (regId == RegIdForMSISDN.RegId)
                        {
                            //--------------------------------------------------------------------------
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            //-------------------------------------------------------------------------
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.ExchangePP,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegID,
                                PaymentStatus = 1

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPayment", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
                                {
                                    string authid = paymentresponse.PAYID;
                                    int AuthPaymentTransactionsId = paymentresponse.PaymentTransactionsId;

                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    //comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    bool isvanity = false;

                                    ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                                    if (ODowngradeDetailsResponse.ID != null)
                                    {

                                        OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });

                                    }


                                    if (bookednumber.VanityLevelId > 0)
                                        isvanity = true;
                                    ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

                                    if (ExchangePricePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {

                                            if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {


                                                result = true;
                                                db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                                userCreditCard.IsDefultforRecurringPayment = true;
                                                db.SaveChanges();
                                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Result;
                                            }
                                            else
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                return Result;
                                            }
                                        }
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {


                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                        HttpClientContext.Add("ResponseCode", "TechnicalError");
                                        Result.Response = (new ValidationMsg())[ResponseCode.MigrationFailed].Result;
                                        return Result;



                                    }

                                }

                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");

                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                    return Result;

                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                        }

                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }
                            //--------------------------------------------------------------------------
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Family_Number_" + MSISDN + "_" + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = CRMAccountNumber;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.ExchangePP,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegIdForMSISDN.RegId,
                                PaymentStatus = 1

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPaymentForSubAccount", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    string authid = paymentresponse.PAYID;
                                    int AuthPaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    //comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    bool isvanity = false;


                                    ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                                    if (ODowngradeDetailsResponse.ID != null)
                                    {

                                        OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });

                                    }
                                    if (bookednumber.VanityLevelId > 0)
                                        isvanity = true;
                                    ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                    if (ExchangePricePlanRequest.ErrorCode == "0")//  "0" Success reponce from CRM
                                    {


                                        if (ExchangePricePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
                                        {
                                            UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                            UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                            UpdateAuthorizeRequest.AuthID = authid;
                                            UpdateAuthorizeRequest.Subscribername = null;
                                            UpdateAuthorizeRequest.UserIp = userIp;
                                            UpdateAuthorizeRequest.Channel = ChannelID;
                                            UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Family_Number_" + MSISDN + "_" + "_PPLCode_" + PPLCode + "_Charge";
                                            UpdateAuthorizeRequest.Ownertelno = null;
                                            UpdateAuthorizeRequest.Ownertown = null;
                                            UpdateAuthorizeRequest.Device = null;
                                            UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                            UpdateAuthorizeRequest.IsSuccess = true;


                                            UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                            if (UpdateAuthorizeResponse.response.IsSuccess)
                                            {

                                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                                {


                                                    result = true;
                                                    db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                                    userCreditCard.IsDefultforRecurringPayment = true;
                                                    db.SaveChanges();
                                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                    return Result;
                                                }
                                                else
                                                {
                                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                    return Result;
                                                }
                                            }
                                            else
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                return Result;
                                            }
                                        }
                                        else
                                        {


                                            UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                            UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                            UpdateAuthorizeRequest.AuthID = authid;
                                            UpdateAuthorizeRequest.Subscribername = null;
                                            UpdateAuthorizeRequest.UserIp = userIp;
                                            UpdateAuthorizeRequest.Channel = ChannelID;
                                            UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Family_Number_" + MSISDN + "_" + "_PPLCode_" + PPLCode + "_Void";
                                            UpdateAuthorizeRequest.Ownertelno = null;
                                            UpdateAuthorizeRequest.Ownertown = null;
                                            UpdateAuthorizeRequest.Device = null;
                                            UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                            UpdateAuthorizeRequest.IsSuccess = false;


                                            UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                            HttpClientContext.Add("ResponseCode", "TechnicalError");
                                            Result.Response = (new ValidationMsg())[ResponseCode.MigrationFailed].Result;
                                            return Result;



                                        }
                                    }
                                    else
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                        return Result;
                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                    return Result;
                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }
                    else
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            return Result;
        }

        public bool UpdateserviceAndConfirmDelivery(int paymentTransactionId, WSCEntities db, int paymentOnlineStatus)
        {
            bool result = false;
            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == paymentTransactionId);
            if (paymentTransaction != null)
            {
                paymentTransaction.IsServiceDelivered = true;
                paymentTransaction.Status = paymentOnlineStatus;
                paymentTransaction.UpdateStatusDate = DateTime.Now;
                paymentTransaction.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                paymentTransaction.IsConfirmed = true;
                result = true;
            }
            else
            {
                result = false;
            }
            db.SaveChanges();
            return result;
        }

        public OnlineExchangePlanPaymentResults OnlineExchangePlanPayment(string MSISDN, decimal Amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string PPLCode, string CustomerName, bool skipPendingPaymentCheck, bool SaveCard = false, string Alias = "", string CVV = "")
        {
            OnlineExchangePlanPaymentResults paymentonetimeresults = new OnlineExchangePlanPaymentResults();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();

            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                    if (!string.IsNullOrEmpty(CVV))
                    {
                        CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    }
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (Booked_NumbersForAccessNumber == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return paymentonetimeresults;
                    }
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return paymentonetimeresults;
                    }
                    if (Amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return paymentonetimeresults;
                        }


                        decimal AmountWithVat = Amount;
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            // New Implementation //

                            if (SaveCard)
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.rememberCard = true;

                                //paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }

                            else
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }
                            //--------------------------------------------------------------------------

                            //------------------------------------------------------------------------

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }

                            int serviceId = (int)Services.ExchangePP;
                            if (SaveCard)
                            {
                                serviceId = (int)Core.Utilites.Services.ExchangePP;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = serviceId,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {

                                db.SaveChanges();

                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new OnlineExchangePlanPaymentResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();


                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }



                            if (SaveCard)
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_PPLCode_" + PPLCode + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";

                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);


                            }
                            else
                            {


                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_PPLCode_" + PPLCode + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = CRMAccountNumber;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.CVV = CVV;



                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            }
                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);

                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {


                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new OnlineExchangePlanPaymentResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();

                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }

                    }
                    else
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return paymentonetimeresults;
            }
            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return paymentonetimeresults;
        }

        public booleanResult ConfirmOnlineExchangePlanPayment(string orderId, string status, string PPLCode, decimal AdvancedPaymentAmount, decimal DepositAmount, string MSISDN, bool SkipPayment)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            booleanResult Result = new booleanResult();
            int responseCode = 0;
            if (SkipPayment)
            {
                ConfirmExchangePlanPayment(0, orderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), MSISDN, SkipPayment, out responseCode);
                if (responseCode == 0)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                    return Result;
                }
            }
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);

            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        ConfirmExchangePlanPayment(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), null, false, out responseCode);
                        if (responseCode == 0)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return Result;
                        }

                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

                    if (result?.Acquirer_Response_Code != "00")
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        responseCode = -10;
                    }
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                        responseCode = -8;
                    }
                    else
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    return Result;
                }

            }
            return Result;
        }

        public bool ConfirmExchangePlanPayment(int paymentTransactionId, string orderID, ePaymentStatus status, string PPLCode, int AdvancedPaymentAmount, int DepositAmount, string MSISDN, bool SkipPayment, out int responseCode)
        {
            GetDowngradeDetailsResponse ODowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            CancelDowngradeResponse OCancelDowngradeResponse = new CancelDowngradeResponse();
            MigrateResponse ExchangePricePlanRequest = new MigrateResponse();

            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (SkipPayment)
                    {
                        Booked_Numbers vanityid = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        if (vanityid != null)
                        {
                            ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                            if (ODowngradeDetailsResponse.ID != null)
                            {

                                OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });


                            }
                            bool isvanity = false;
                            if (vanityid.VanityLevelId > 0)
                                isvanity = true;

                            ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = SkipPayment ? 0 : Convert.ToInt16(AdvancedPaymentAmount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = SkipPayment ? 0 : 3, PhoneNo = MSISDN, ReceiptNumber = null });
                            if (ExchangePricePlanRequest.ErrorCode == "0")
                            {
                                responseCode = 0;
                                return true;

                            }
                            else
                            {
                                responseCode = 1;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            return false;
                        }
                    }

                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    //OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    PostEventData postEventData = new PostEventData();

                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            if (!servicepayment.IsServiceDelivered /*|| servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge*/)
                            {
                                var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                                //paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                                //if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
                                //{
                                //    if (payment.CardALIAS != "DEBITCARD")
                                //    {
                                //        var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                //        if (cardInfo.CARDNO != null)
                                //        {
                                //            if (!string.IsNullOrEmpty(cardInfo.ExpiryDate))
                                //            {
                                //                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                //                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                //            }
                                //            else
                                //            {
                                //                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";;" + servicepayment.PAYID;
                                //            }

                                //        }
                                //        else
                                //        {
                                //            comment = "ApplePay;" + servicepayment.PAYID;
                                //        }
                                //    }
                                //    else
                                //    {
                                //        comment = "DEBITCARD;" + servicepayment.PAYID;
                                //    }
                                //}
                                //else
                                //{
                                //    comment = "ApplePay;" + servicepayment.PAYID;
                                //}

                                ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                                if (ODowngradeDetailsResponse.ID != null)
                                {

                                    OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });


                                }
                                bool isvanity = false;

                                var bookednumberdetails = servicepayment.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == servicepayment.MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);

                                if (bookednumberdetails != null && bookednumberdetails.VanityLevelId > 0)
                                    isvanity = true;
                                ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(servicepayment.Amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = 3, PhoneNo = servicepayment.MSISDN, ReceiptNumber = servicepayment.PaymentTransactionId.ToString() });
                                if (ExchangePricePlanRequest.ErrorCode == "0")
                                {
                                    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                    UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                    UpdateAuthorizeRequest.Subscribername = null;
                                    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                    UpdateAuthorizeRequest.Channel = null;
                                    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "PPLCode_" + PPLCode + "_Charge";
                                    UpdateAuthorizeRequest.Ownertelno = null;
                                    UpdateAuthorizeRequest.Ownertown = null;
                                    UpdateAuthorizeRequest.Device = null;
                                    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    UpdateAuthorizeRequest.IsSuccess = true;


                                    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                    if (UpdateAuthorizeResponse.response.IsSuccess)
                                    {
                                        servicepayment.UpdateStatusDate = DateTime.Now;
                                        servicepayment.Status = (int)status;
                                        servicepayment.IsConfirmed = true;
                                        servicepayment.IsServiceDelivered = true;
                                        responseCode = 0;

                                        db.SaveChanges();
                                        return true;
                                    }
                                }
                                else
                                {

                                    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                    UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                    UpdateAuthorizeRequest.Subscribername = null;
                                    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                    UpdateAuthorizeRequest.Channel = null;
                                    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "PPLCode_" + PPLCode + "_Void";
                                    UpdateAuthorizeRequest.Ownertelno = null;
                                    UpdateAuthorizeRequest.Ownertown = null;
                                    UpdateAuthorizeRequest.Device = null;
                                    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    UpdateAuthorizeRequest.IsSuccess = false;


                                    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);


                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = (int)status;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = false;
                                    db.SaveChanges();
                                }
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
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmBillPaymnet-ConfirmBillPaymnet", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public booleanResult OnlineExchangePlanApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string PPLCode, string MSISDN)
        {
            MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            int responseCode = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            booleanResult Result = new booleanResult();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse = new AuthorizeClientResponse();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            GetDowngradeDetailsResponse ODowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            CancelDowngradeResponse OCancelDowngradeResponse = new CancelDowngradeResponse();
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }
                    if (amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }




                        decimal AmountWithVat = amount;

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;


                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {

                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if ((paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 5) || paymentresponse.Status.ToLower() == "paymenterror")
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                    {
                                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                    {
                                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                        return Result;
                                    }
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.ExchangePP,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();

                            if (ConfirmExchangePlanPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), null, false, out responseCode))
                            {
                                //ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                                //if (ODowngradeDetailsResponse.ID != null)
                                //{

                                //    OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });


                                //}
                                //bool isvanity = false;
                                //if (bookednumber.VanityLevelId > 0)
                                //    isvanity = true;
                                //ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

                                //if (ExchangePricePlanRequest.ErrorCode != "0")//  "0" Success reponce from nobil
                                //{
                                //    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                //    return Result;
                                //}
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                return Result;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber; // Father CrmAccount
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.EXCHANGE_PRICE_PLAN.ToString() + "_Family_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;

                            paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {

                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if ((paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 5) || paymentresponse.Status.ToLower() == "paymenterror")
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                    {
                                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                    {
                                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                        return Result;
                                    }
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.ExchangePP,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };

                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();
                            //return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                            if (ConfirmExchangePlanPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), null, false, out responseCode))
                            {
                                //ODowngradeDetailsResponse = CRMWrapper.GetDowngradeDetails(new GetDowngradeDetailsRequest() { MSISDN = MSISDN });

                                //if (ODowngradeDetailsResponse.ID != null)
                                //{

                                //    OCancelDowngradeResponse = CRMWrapper.CancelDowngrade(new CancelDowngradeRequest() { TransactionNumber = ODowngradeDetailsResponse.ID });


                                //}
                                //bool isvanity = false;
                                //if (bookednumber.VanityLevelId > 0)
                                //    isvanity = true;
                                //ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = isvanity, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

                                //if (ExchangePricePlanRequest.ErrorCode != "0")//  "0" Success reponce from nobil
                                //{
                                //    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                //    return Result;
                                //}
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                return Result;
                            }

                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return Result;
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        //-------------------

        //public booleanResult OfflinMigratePreToPostPayment(string MSISDN, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, int PaymentMethodId, string PPLCode)
        //{
        //    bool result = false;
        //    string ChannelID = "Web";
        //    string comment = null;
        //    booleanResult Result = new booleanResult();
        //    string userIp = "10.10.10.10";
        //    MigrateResponse MigratePlanRequest = new MigrateResponse();
        //    if (HttpContext.Current != null)
        //    {
        //        userIp = HttpContext.Current.Items["UserIP"].ToString();
        //    }

        //    SubscribtionData subscribtionDetails;
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
        //    {
        //        ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
        //    }

        //    if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    string emailAddresss = ClientContext.Instance["Email"];


        //    if (!string.IsNullOrEmpty(emailAddresss))
        //    {
        //        using (var db = new WSCEntities())
        //        {
        //            var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP);
        //            if (AbsherDetails == null)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
        //                return Result;
        //            }


        //            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
        //            // var threshold = db.Threshold.FirstOrDefault(x => x.IsActive == 1 && x.RegId == regId && x.TypeID == 1);
        //            var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
        //            var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //            var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

        //            if (bookednumber == null && IfHaveAccess == null)
        //            {

        //                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //                return Result;
        //            }

        //            if (amount >= 0.1m)
        //            {

        //                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
        //                if (NumberDetails == 0)
        //                {
        //                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
        //                        return Result;
        //                    }
        //                }
        //                else
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);

        //                    Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
        //                    return Result;
        //                }

        //                decimal AmountWithVat = amount;

        //                PaymentClientResponse paymentresponse;
        //                var paymentgateway = new PaymentGateWayAPIs();

        //                var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //                UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == 1*/);

        //                if (userCreditCard == null)
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
        //                    return Result;
        //                }
        //                if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
        //                    return Result;
        //                }

        //                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //                var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


        //                if (regId == RegIdForMSISDN.RegId)
        //                {
        //                    //--------------------------------------------------------------------------
        //                    string BenefitedUID = UserRegistration.AccountNumber;
        //                    if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
        //                    {
        //                        BenefitedUID = bookednumber.CRMAccountID;
        //                    }

        //                    string MainUaid = UserRegistration.AccountNumber;
        //                    if (MainUaid == null)
        //                    {
        //                        MainUaid = bookednumber.CRMAccountID;
        //                    }

        //                    PaymentRequest paymentRequest = new PaymentRequest();
        //                    paymentRequest.Items = lstpayment.ToArray();
        //                    paymentRequest.EmailAddresss = emailAddresss;
        //                    paymentRequest.UserIp = userIp;
        //                    paymentRequest.UID = MainUaid;
        //                    paymentRequest.Channel = ChannelID;
        //                    paymentRequest.PaymentMethodID = eMethodID.RECURRING;
        //                    var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
        //                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
        //                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode;
        //                    paymentRequest.CardId = userCreditCard.CreditID;
        //                    paymentRequest.PaymentTransActionId = -1;
        //                    paymentRequest.IsOnlinePayment = false;
        //                    paymentRequest.Benefited_UID = BenefitedUID;

        //                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                    //-------------------------------------------------------------------------
        //                    //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
        //                    if (Convert.ToInt32(paymentresponse.Status) == -100)
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                        return Result;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
        //                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                        return Result;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
        //                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                        return Result;
        //                    }

        //                    var obj = new ServicePayment
        //                    {
        //                        ServiceId = (int)Services.subscribBilling,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = RegID,

        //                    };
        //                    db.ServicePayment.Add(obj);
        //                    db.SaveChanges();
        //                    HttpClientContext.Add("OfflineBillPayment", "8");
        //                    try
        //                    {

        //                        db.SaveChanges();
        //                        if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
        //                        {
        //                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
        //                            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
        //                            comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
        //                            string subscriptionType = null;
        //                            string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

        //                            if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
        //                            {
        //                                MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
        //                                MigratePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

        //                            }
        //                            else
        //                            {
        //                                MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
        //                            }
        //                            if (MigratePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
        //                            {
        //                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
        //                                {

        //                                    AbsherDetails.IsValid = false;
        //                                    result = true;
        //                                    db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
        //                                    userCreditCard.IsDefultforRecurringPayment = true;

        //                                    db.SaveChanges();

        //                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                                    return Result;
        //                                }
        //                                else
        //                                {
        //                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
        //                                    return Result;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                HttpClientContext.Add("ResponseCode", "TechnicalError");
        //                                Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
        //                                return Result;

        //                            }

        //                        }


        //                        else
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "TechnicalError");

        //                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //                            return Result;

        //                        }

        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "TechnicalError");
        //                        LPLogger.Error(ex.Message);
        //                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //                        return Result;
        //                    }
        //                }

        //                else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
        //                {
        //                    string CRMAccountNumber;
        //                    if (bookednumber == null)
        //                    {
        //                        CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
        //                    }
        //                    else
        //                    {
        //                        CRMAccountNumber = bookednumber.CRMAccountID;
        //                    }
        //                    //--------------------------------------------------------------------------
        //                    PaymentRequest paymentRequest = new PaymentRequest();
        //                    paymentRequest.Items = lstpaymentForSubAccont.ToArray();
        //                    paymentRequest.EmailAddresss = emailAddresss;
        //                    paymentRequest.UserIp = userIp;
        //                    paymentRequest.UID = UserRegistration.AccountNumber;
        //                    paymentRequest.Channel = ChannelID;
        //                    paymentRequest.PaymentMethodID = eMethodID.RECURRING;
        //                    var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
        //                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
        //                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Numbe_" + MSISDN + "_PPLCode_" + PPLCode;
        //                    paymentRequest.CardId = userCreditCard.CreditID;
        //                    paymentRequest.PaymentTransActionId = -1;
        //                    paymentRequest.IsOnlinePayment = false;
        //                    paymentRequest.Benefited_UID = CRMAccountNumber;

        //                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                    //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
        //                    if (Convert.ToInt32(paymentresponse.Status) == -100)
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                        return Result;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
        //                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                        return Result;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
        //                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                        return Result;
        //                    }

        //                    var obj = new ServicePayment
        //                    {
        //                        ServiceId = (int)Services.subscribBilling,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = RegIdForMSISDN.RegId,

        //                    };
        //                    db.ServicePayment.Add(obj);
        //                    db.SaveChanges();
        //                    HttpClientContext.Add("OfflineBillPaymentForSubAccount", "8");
        //                    try
        //                    {

        //                        db.SaveChanges();
        //                        if (Convert.ToInt32(paymentresponse.Status) == 9)
        //                        {
        //                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
        //                            //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
        //                            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
        //                            comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
        //                            string subscriptionType = null;
        //                            if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
        //                            {
        //                                MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
        //                                MigratePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

        //                            }
        //                            else
        //                            {
        //                                MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
        //                            }
        //                            if (MigratePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
        //                            {
        //                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
        //                                {


        //                                    result = true;
        //                                    AbsherDetails.IsValid = false;
        //                                    db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
        //                                    userCreditCard.IsDefultforRecurringPayment = true;
        //                                    db.SaveChanges();
        //                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                                    return Result;
        //                                }
        //                                else
        //                                {
        //                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
        //                                    return Result;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
        //                                return Result;
        //                            }

        //                        }


        //                        else
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "TechnicalError");
        //                            Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
        //                            return Result;
        //                        }

        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        HttpClientContext.Add("ResponseCode", "TechnicalError");
        //                        LPLogger.Error(ex.Message);
        //                        Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
        //                        return Result;
        //                    }
        //                }
        //                else
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //                    return Result;
        //                }
        //            }
        //            else
        //            {

        //                Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
        //                return Result;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Result;
        //    }
        //    return Result;
        //}

        //public OnlineExchangePlanPaymentResults OnlineMigratePreToPostPayment(string MSISDN, decimal Amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, string PPLCode, string CustomerName, bool skipPendingPaymentCheck, bool SaveCard = false, string Alias = "", string CVV = "")
        //{

        //    OnlineExchangePlanPaymentResults paymentonetimeresults = new OnlineExchangePlanPaymentResults();
        //    string ChannelID = "Web";
        //    string comment = null;
        //    string userIp = "10.10.10.10";
        //    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //    string emailAddresss = ClientContext.Instance["Email"];
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    SubscribtionData subscribtionDetails = null;
        //    PaymentClientResponse paymentresponse;
        //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
        //    PaymentsManagement paymentsmanagement = new PaymentsManagement();

        //    if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
        //    {
        //        ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
        //        userIp = HttpContext.Current.Items["UserIP"].ToString();
        //    }

        //    if (!string.IsNullOrEmpty(emailAddresss))
        //    {
        //        using (var db = new WSCEntities())
        //        {
        //            var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP);
        //            if (AbsherDetails == null)
        //            {
        //                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
        //                return paymentonetimeresults;
        //            }
        //            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
        //            if (!string.IsNullOrEmpty(CVV))
        //            {
        //                CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
        //            }
        //            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

        //            var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //            var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //            if (Booked_NumbersForAccessNumber == null)
        //            {
        //                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //                return paymentonetimeresults;
        //            }
        //            var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

        //            if (bookednumber == null && IfHaveAccess == null)
        //            {
        //                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //                return paymentonetimeresults;
        //            }
        //            if (Amount > 0)
        //            {
        //                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
        //                if (NumberDetails == 0)
        //                {
        //                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                }
        //                else
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
        //                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
        //                    return paymentonetimeresults;
        //                }


        //                decimal AmountWithVat = Amount;
        //                var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //                var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

        //                if (regId == RegIdForMSISDN.RegId)
        //                {
        //                    string BenefitedUID = UserRegistration.AccountNumber;
        //                    if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
        //                    {
        //                        BenefitedUID = bookednumber.CRMAccountID;
        //                    }

        //                    string MainUaid = UserRegistration.AccountNumber;
        //                    if (MainUaid == null)
        //                    {
        //                        MainUaid = bookednumber.CRMAccountID;
        //                    }

        //                    // New Implementation //

        //                    if (SaveCard)
        //                    {
        //                        RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
        //                        paymentRequest.Items = lstpayment.ToArray();
        //                        paymentRequest.EmailAddresss = emailAddresss;
        //                        paymentRequest.UserIp = userIp;
        //                        paymentRequest.UID = MainUaid;
        //                        paymentRequest.Channel = ChannelID;
        //                        paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
        //                        paymentRequest.CardAlias = Alias;
        //                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode;
        //                        //paymentRequest.PaymentTransActionId = -1;
        //                        //paymentRequest.IsOnlinePayment = true;
        //                        paymentRequest.Benefited_UID = BenefitedUID;
        //                        paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

        //                        //paymentRequest.CVV = "";





        //                        paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);

        //                        //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
        //                    }

        //                    else
        //                    {
        //                        PaymentRequest paymentRequest = new PaymentRequest();
        //                        paymentRequest.Items = lstpayment.ToArray();
        //                        paymentRequest.EmailAddresss = emailAddresss;
        //                        paymentRequest.UserIp = userIp;
        //                        paymentRequest.UID = MainUaid;
        //                        paymentRequest.Channel = ChannelID;
        //                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
        //                        paymentRequest.CardAlias = Alias;
        //                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode;
        //                        paymentRequest.PaymentTransActionId = -1;
        //                        paymentRequest.IsOnlinePayment = true;
        //                        paymentRequest.Benefited_UID = BenefitedUID;
        //                        paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
        //                        paymentRequest.CVV = "";





        //                        paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                        //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
        //                    }
        //                    //--------------------------------------------------------------------------

        //                    //------------------------------------------------------------------------

        //                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
        //                    if (Convert.ToInt32(paymentresponse.Status) == -100)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                        return paymentonetimeresults;
        //                    }

        //                    int serviceId = (int)Services.subscribBilling;
        //                    if (SaveCard)
        //                    {
        //                        serviceId = (int)Core.Utilites.Services.subscribBilling;
        //                    }
        //                    var servicepayment = new ServicePayment
        //                    {
        //                        ServiceId = serviceId,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = regId,
        //                        PAYID = paymentresponse.PAYID,
        //                        OrderID = paymentresponse.OrderId,
        //                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

        //                    };
        //                    db.ServicePayment.Add(servicepayment);
        //                    db.SaveChanges();
        //                    try
        //                    {

        //                        db.SaveChanges();

        //                        if (Convert.ToInt32(paymentresponse.Status) == 20)
        //                        {
        //                            paymentonetimeresults = new OnlineExchangePlanPaymentResults
        //                            {
        //                                HTML_ANSWER = paymentresponse.HtmlAnswer,
        //                                OrderID = paymentresponse.OrderId,
        //                                Status = "2"
        //                            };
        //                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
        //                            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
        //                            db.SaveChanges();


        //                            return paymentonetimeresults;
        //                        }
        //                        else
        //                        {

        //                            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
        //                            db.SaveChanges();
        //                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
        //                            return paymentonetimeresults;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        LPLogger.Error(ex.Message);
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                }
        //                else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
        //                {
        //                    var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
        //                    string CRMAccountNumber;
        //                    if (bookednumber == null)
        //                    {
        //                        CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
        //                    }
        //                    else
        //                    {
        //                        CRMAccountNumber = bookednumber.CRMAccountID;
        //                    }



        //                    if (SaveCard)
        //                    {
        //                        RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
        //                        paymentRequest.Items = lstpayment.ToArray();
        //                        paymentRequest.EmailAddresss = emailAddresss;
        //                        paymentRequest.UserIp = userIp;
        //                        paymentRequest.UID = UserRegistration.AccountNumber;
        //                        paymentRequest.Channel = ChannelID;
        //                        paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
        //                        paymentRequest.CardAlias = Alias;
        //                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_PPLCode_" + PPLCode; ;
        //                        //paymentRequest.PaymentTransActionId = -1;
        //                        //paymentRequest.IsOnlinePayment = true;
        //                        paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
        //                        paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
        //                        //paymentRequest.CVV = "";

        //                        paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);


        //                    }
        //                    else
        //                    {


        //                        PaymentRequest paymentRequest = new PaymentRequest();
        //                        paymentRequest.Items = lstpaymentForSubAccont.ToArray();
        //                        paymentRequest.EmailAddresss = emailAddresss;
        //                        paymentRequest.UserIp = userIp;
        //                        paymentRequest.UID = UserRegistration.AccountNumber;
        //                        paymentRequest.Channel = ChannelID;
        //                        paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
        //                        paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
        //                        paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_PPLCode_" + PPLCode; ;
        //                        paymentRequest.PaymentTransActionId = -1;
        //                        paymentRequest.IsOnlinePayment = true;
        //                        paymentRequest.Benefited_UID = CRMAccountNumber;
        //                        paymentRequest.CardAlias = Alias;
        //                        paymentRequest.CVV = CVV;



        //                        paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                    }
        //                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);

        //                    if (Convert.ToInt32(paymentresponse.Status) == -100)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                    {
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                    var servicepayment = new ServicePayment
        //                    {
        //                        ServiceId = (int)Services.subscribBilling,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = regId,
        //                        PAYID = paymentresponse.PAYID,
        //                        OrderID = paymentresponse.OrderId,
        //                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

        //                    };
        //                    db.ServicePayment.Add(servicepayment);
        //                    db.SaveChanges();
        //                    try
        //                    {


        //                        if (Convert.ToInt32(paymentresponse.Status) == 20)
        //                        {
        //                            paymentonetimeresults = new OnlineExchangePlanPaymentResults
        //                            {
        //                                HTML_ANSWER = paymentresponse.HtmlAnswer,
        //                                OrderID = paymentresponse.OrderId,
        //                                Status = "2"
        //                            };
        //                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
        //                            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
        //                            db.SaveChanges();

        //                            return paymentonetimeresults;
        //                        }
        //                        else
        //                        {

        //                            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
        //                            db.SaveChanges();
        //                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
        //                            return paymentonetimeresults;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        LPLogger.Error(ex.Message);
        //                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //                        return paymentonetimeresults;
        //                    }
        //                }

        //            }
        //            else
        //            {
        //                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
        //                return paymentonetimeresults;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
        //        return paymentonetimeresults;
        //    }
        //    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return paymentonetimeresults;
        //}

        //public booleanResult ConfirmOnlineMigratePreToPostPayment(string orderId, string status, string PPLCode, decimal AdvancedPaymentAmount, string AbshirOTP, decimal DepositAmount)
        //{
        //    PaymentsManagement paymentsManagement = new PaymentsManagement();
        //    NotificationEngine notification = new NotificationEngine();
        //    List<EventParam> parameterList = new List<EventParam>();
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    booleanResult Result = new booleanResult();
        //    int responseCode = 0;

        //    CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
        //    if (result.ID != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);
        //            var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == servicepayment.RegId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP);
        //            if (AbsherDetails == null)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
        //                return Result;
        //            }

        //            if (servicepayment != null)
        //            {

        //                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

        //                ConfirmMigratePreToPostPayment(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, PPLCode, AdvancedPaymentAmount, DepositAmount, AbshirOTP, out responseCode);
        //                if (responseCode == 0)
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                    return Result;
        //                }
        //                else
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
        //                    return Result;
        //                }

        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
        //        {

        //            if (result?.Acquirer_Response_Code != "00")
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //                return Result;
        //            }
        //            else
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return Result;
        //            }
        //        }
        //        else
        //        {
        //            if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                responseCode = -10;
        //            }
        //            else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                responseCode = -8;
        //            }
        //            else
        //                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
        //            return Result;
        //        }

        //    }
        //    return Result;
        //}

        //public bool ConfirmMigratePreToPostPayment(int paymentTransactionId, string orderID, ePaymentStatus status, string PPLCode, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, out int responseCode)
        //{

        //    MigrateResponse MigratePlanRequest = new MigrateResponse();
        //    bool result = false;
        //    responseCode = 1;
        //    string comment = string.Empty;
        //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        try
        //        {


        //            ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
        //            //OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
        //            PostEventData postEventData = new PostEventData();



        //            if (status == ePaymentStatus.COMPLETED)
        //            {
        //                if (servicepayment != null)
        //                {
        //                    if (!servicepayment.IsServiceDelivered /*|| servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge*/)
        //                    {
        //                        var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
        //                        Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
        //                        //paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
        //                        if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
        //                        {
        //                            if (payment.CardALIAS != "DEBITCARD")
        //                            {
        //                                var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
        //                                if (cardInfo.CARDNO != null)
        //                                {
        //                                    if (!string.IsNullOrEmpty(cardInfo.ExpiryDate))
        //                                    {
        //                                        DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
        //                                        comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
        //                                    }
        //                                    else
        //                                    {
        //                                        comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";;" + servicepayment.PAYID;
        //                                    }

        //                                }
        //                                else
        //                                {
        //                                    comment = "ApplePay;" + servicepayment.PAYID;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                comment = "DEBITCARD;" + servicepayment.PAYID;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            comment = "ApplePay;" + servicepayment.PAYID;
        //                        }

        //                        //bool isvanity = false;
        //                        //if (servicepayment.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == servicepayment.MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1).VanityLevelId > 0)
        //                        //    isvanity = true;

        //                        string subscriptionType = null;
        //                        string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(servicepayment.MSISDN, out subscriptionType);

        //                        if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
        //                        {
        //                            MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
        //                            ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(servicepayment.Amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = servicepayment.MSISDN, ReceiptNumber = servicepayment.PaymentTransactionId.ToString() });
        //                            if (ExchangePricePlanRequest.ErrorCode == "0")
        //                            {
        //                                servicepayment.UpdateStatusDate = DateTime.Now;
        //                                servicepayment.Status = (int)status;
        //                                servicepayment.IsConfirmed = true;
        //                                servicepayment.IsServiceDelivered = true;
        //                                responseCode = 0;

        //                                db.SaveChanges();
        //                                return true;
        //                            }
        //                            else
        //                            {
        //                                servicepayment.UpdateStatusDate = DateTime.Now;
        //                                servicepayment.Status = (int)status;
        //                                servicepayment.IsConfirmed = true;
        //                                servicepayment.IsServiceDelivered = false;
        //                                db.SaveChanges();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = servicepayment.MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(servicepayment.Amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = servicepayment.PaymentTransactionId.ToString() });
        //                            if (MigratePlanRequest.ErrorCode == "0")
        //                            {
        //                                servicepayment.UpdateStatusDate = DateTime.Now;
        //                                servicepayment.Status = (int)status;
        //                                servicepayment.IsConfirmed = true;
        //                                servicepayment.IsServiceDelivered = true;
        //                                responseCode = 0;

        //                                db.SaveChanges();
        //                                return true;


        //                            }
        //                            else
        //                            {
        //                                servicepayment.UpdateStatusDate = DateTime.Now;
        //                                servicepayment.Status = (int)status;
        //                                servicepayment.IsConfirmed = true;
        //                                servicepayment.IsServiceDelivered = false;
        //                                return true;
        //                                db.SaveChanges();
        //                            }

        //                        }




        //                    }
        //                    else
        //                    {
        //                        responseCode = 0;
        //                        return true;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = -2;
        //                    return false;
        //                }
        //            }
        //            else if (status == ePaymentStatus.DECLINED)
        //            {


        //                responseCode = 5;
        //                return true;
        //            }
        //            else
        //            {
        //                responseCode = 5;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmBillPaymnet-ConfirmBillPaymnet", " paymentTransactionId: " + paymentTransactionId, ex);
        //        }

        //    }
        //    return result;
        //}

        //public booleanResult OnlineMigratePreToPostApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, string PPLCode, string MSISDN)
        //{
        //    bool paymentonetimeresults = false;
        //    string ChannelID = "Web";
        //    string comment = null;
        //    string userIp = "10.10.10.10";
        //    int responseCode = 0;
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    booleanResult Result = new booleanResult();
        //    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //    MigrateResponse MigratePlanRequest = new MigrateResponse();
        //    string emailAddresss = ClientContext.Instance["Email"];
        //    SubscribtionData subscribtionDetails = null;
        //    PaymentClientResponse paymentresponse = new PaymentClientResponse();
        //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
        //    PaymentsManagement paymentsmanagement = new PaymentsManagement();
        //    if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
        //    {
        //        ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
        //        userIp = HttpContext.Current.Items["UserIP"].ToString();
        //    }
        //    if (!string.IsNullOrEmpty(emailAddresss))
        //    {
        //        using (var db = new WSCEntities())
        //        {
        //            var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP);
        //            if (AbsherDetails == null)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
        //                return Result;
        //            }
        //            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

        //            var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
        //            var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //            var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

        //            if (bookednumber == null && IfHaveAccess == null)
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //                return Result;
        //            }
        //            if (amount > 0)
        //            {
        //                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
        //                if (NumberDetails == 0)
        //                {
        //                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
        //                        return Result;
        //                    }
        //                }
        //                else
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
        //                    Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
        //                    return Result;
        //                }




        //                decimal AmountWithVat = amount;

        //                var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
        //                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //                var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

        //                if (regId == RegIdForMSISDN.RegId)
        //                {
        //                    string BenefitedUID = UserRegistration.AccountNumber;
        //                    if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
        //                    {
        //                        BenefitedUID = bookednumber.CRMAccountID;
        //                    }

        //                    string MainUaid = UserRegistration.AccountNumber;
        //                    if (MainUaid == null)
        //                    {
        //                        MainUaid = bookednumber.CRMAccountID;
        //                    }
        //                    PaymentRequest paymentRequest = new PaymentRequest();
        //                    paymentRequest.Apple_Header = new AppleHeader();
        //                    paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
        //                    paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
        //                    paymentRequest.Apple_Data = apple_data;
        //                    paymentRequest.Apple_Signature = apple_signature;
        //                    paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
        //                    paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
        //                    paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
        //                    paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
        //                    paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
        //                    paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
        //                    paymentRequest.Items = lstpayment.ToArray();
        //                    paymentRequest.EmailAddresss = emailAddresss;
        //                    paymentRequest.UserIp = userIp;
        //                    paymentRequest.UID = MainUaid;
        //                    paymentRequest.Channel = ChannelID;
        //                    paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
        //                    paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode;
        //                    paymentRequest.IsOnlinePayment = false;
        //                    paymentRequest.Benefited_UID = BenefitedUID;


        //                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                    try
        //                    {
        //                        if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
        //                        {
        //                            Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                            return Result;
        //                        }
        //                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "InsufficientFunds");
        //                            Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                            return Result;
        //                        }
        //                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
        //                            Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                            return Result;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {

        //                    }
        //                    var servicepayment = new ServicePayment
        //                    {
        //                        ServiceId = (int)Services.subscribBilling,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = regId,
        //                        PAYID = paymentresponse.PAYID,
        //                        OrderID = paymentresponse.OrderId,
        //                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

        //                    };
        //                    db.ServicePayment.Add(servicepayment);

        //                    db.SaveChanges();

        //                    if (ConfirmMigratePreToPostPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), AbshirOTP, out responseCode))
        //                    {

        //                        RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
        //                        RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
        //                        PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //                        PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //                        PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
        //                        PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //                        PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //                        PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //                        PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //                        PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
        //                        PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

        //                        IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
        //                        if (ConfirmationResponse.IsSuccessful)
        //                        {
        //                            var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
        //                            var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

        //                            if (ApplePay != null)
        //                            {
        //                                List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
        //                                UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
        //                                UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
        //                                ApplePayCard.IsDefaultForTopUp = true;

        //                            }



        //                        }
        //                        AbsherDetails.IsValid = false;
        //                        db.SaveChanges();
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                        return Result;
        //                    }
        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
        //                        return Result;
        //                    }
        //                }
        //                else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
        //                {
        //                    var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
        //                    string CRMAccountNumber;
        //                    if (bookednumber == null)
        //                    {
        //                        CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
        //                    }
        //                    else
        //                    {
        //                        CRMAccountNumber = bookednumber.CRMAccountID;
        //                    }


        //                    PaymentRequest paymentRequest = new PaymentRequest();
        //                    paymentRequest.Apple_Header = new AppleHeader();
        //                    paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
        //                    paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
        //                    paymentRequest.Apple_Data = apple_data;
        //                    paymentRequest.Apple_Signature = apple_signature;
        //                    paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
        //                    paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
        //                    paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
        //                    paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
        //                    paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
        //                    paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
        //                    paymentRequest.Items = lstpaymentForSubAccont.ToArray();
        //                    paymentRequest.EmailAddresss = emailAddresss;
        //                    paymentRequest.UserIp = userIp;
        //                    paymentRequest.UID = UserRegistration.AccountNumber; // Father CrmAccount
        //                    paymentRequest.Channel = ChannelID;
        //                    paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Number_" + MSISDN + "_PPLCode_" + PPLCode;
        //                    paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;

        //                    paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
        //                    paymentRequest.IsOnlinePayment = false;

        //                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
        //                    try
        //                    {

        //                        if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
        //                        {
        //                            Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
        //                            return Result;
        //                        }
        //                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "InsufficientFunds");
        //                            Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //                            return Result;
        //                        }
        //                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
        //                            Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //                            return Result;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {

        //                    }
        //                    var servicepayment = new ServicePayment
        //                    {
        //                        ServiceId = (int)Services.subscribBilling,
        //                        MSISDN = MSISDN,
        //                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                        Amount = AmountWithVat,
        //                        ChannelId = ChannelID,
        //                        CreationDate = DateTime.Now,
        //                        RegId = regId,
        //                        PAYID = paymentresponse.PAYID,
        //                        OrderID = paymentresponse.OrderId,
        //                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

        //                    };

        //                    db.ServicePayment.Add(servicepayment);

        //                    db.SaveChanges();
        //                    //return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
        //                    if (ConfirmMigratePreToPostPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), AbshirOTP, out responseCode))
        //                    {
        //                        bool isvanity = false;
        //                        if (bookednumber.VanityLevelId > 0)
        //                            isvanity = true;
        //                        MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
        //                        if (MigratePlanRequest.ErrorCode != "0")
        //                        {
        //                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
        //                            return Result;
        //                        }
        //                        RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
        //                        RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
        //                        PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //                        PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //                        PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
        //                        PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //                        PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //                        PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //                        PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //                        PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
        //                        PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

        //                        IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
        //                        if (ConfirmationResponse.IsSuccessful)
        //                        {
        //                            var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
        //                            var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

        //                            if (ApplePay != null)
        //                            {
        //                                List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
        //                                UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
        //                                UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
        //                                ApplePayCard.IsDefaultForTopUp = true;

        //                            }


        //                        }

        //                        AbsherDetails.IsValid = false;
        //                        db.SaveChanges();
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                        return Result;
        //                    }
        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
        //                        return Result;
        //                    }

        //                }
        //            }
        //            else
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
        //                return Result;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        Result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
        //        return Result;
        //    }
        //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return Result;
        //}

        public string getUserIdNumber(string MSISDN, bool ispostpaid, string lang)
        {
            ActivationService.EngineLanguage language;
            SubscribtionData subscribtionDetails = null;
            int result = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);

            if (result == 0)
            {
                string accountNumber = subscribtionDetails.account_number;
                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                {
                    try
                    {
                        ActivationService.ActivationSubscriptionType _SubscriptionType;

                        if (ispostpaid)
                            _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                        else
                            _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;

                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;

                        if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                        else language = ActivationService.EngineLanguage.Local;
                        var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                        {
                            MSISDN = MSISDN,
                            NobillAccountNumber = accountNumber,
                            SubscriptionType = _SubscriptionType,
                            Language = language
                        };
                        ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);

                        if (CheckEligibilityResponse != null && CheckEligibilityResponse.IsEligible)
                            return CheckEligibilityResponse.IDNumber;
                        else
                            return null;

                    }
                    catch (Exception ex)
                    {
                        return null;
                    }


                }

            }
            else
                return null;
        }
        public UpgradePlanDetailsResult UpgradePlanDetails(string currentCode, string nextcode)
        {
            UpgradePlanDetailsResult upgradePlanDetails = new UpgradePlanDetailsResult();
            try
            {


                POPlanServices client = new POPlanServices();
                List<PredefinedPlan> PredefinedPlanService = new List<PredefinedPlan>();
                ResultCode resultCode = new ResultCode();
                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = 10, MSISDN = null }, out resultCode);
                var currentPlanService = PredefinedPlanService.FirstOrDefault(x => x.Code == currentCode);
                var nextPlanService = PredefinedPlanService.FirstOrDefault(x => x.Code == nextcode);
                upgradePlanDetails.priceDifference = nextPlanService.PlanPrice.TotalCost - currentPlanService.PlanPrice.TotalCost;
                var CurrentServiceList = currentPlanService.ServiceList.FirstOrDefault(x => x.ServiceType == eServiceType.DATA);
                var NextServiceList = nextPlanService.ServiceList.FirstOrDefault(x => x.ServiceType == eServiceType.DATA);
                upgradePlanDetails.DataDifference = NextServiceList.InitialValue - CurrentServiceList.InitialValue;
                upgradePlanDetails.unit = "DATA";

                upgradePlanDetails.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            catch (Exception ex)
            {
                upgradePlanDetails.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return upgradePlanDetails;

        }
        public MigrationCheckEligibilityResponse MigrationCheckEligibility()
        {
            MigrationCheckEligibilityResponse migrationCheckEligibilityResponse = new MigrationCheckEligibilityResponse();
            SubscribtionData subscribtionDetails = null;

            int MainAccountRegid = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                MainAccountRegid = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                migrationCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return migrationCheckEligibilityResponse;
            }
            string lang = HttpClientContext.Get("Lang").ToLower();
            ActivationService.EngineLanguage language;

            if (MainAccountRegid != 0)
            {
                WSCEntities db = new WSCEntities();
                Booked_Numbers MainAccountMSISD = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainAccountRegid && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                int result = NobillCustomerDetails.GetSubscribtionData(MainAccountMSISD.BookedNumber, out subscribtionDetails);

                if (result == 0)
                {
                    string accountNumber = subscribtionDetails.account_number;

                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        try
                        {
                            ActivationService.ActivationSubscriptionType _SubscriptionType;
                            string value;
                            string ProductCode = null;
                            int PropertyValue = NobillCustomerDetails.GetPropertyValue(MainAccountMSISD.BookedNumber, "ProductCode", out value);
                            if (value != null)
                                ProductCode = value;

                            if (string.IsNullOrEmpty(ProductCode))
                                ProductCode = MainAccountMSISD.ProductCode;

                            if (postpaidproducts.Contains(ProductCode))
                            {
                                _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;
                            }
                            else
                            {
                                _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                            }

                            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;

                            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                            else language = ActivationService.EngineLanguage.Local;
                            var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                            {
                                MSISDN = MainAccountMSISD.BookedNumber,
                                NobillAccountNumber = accountNumber,
                                SubscriptionType = _SubscriptionType,
                                Language = language
                            };
                            ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);

                            migrationCheckEligibilityResponse.IsEligible = CheckEligibilityResponse.IsEligible;
                            migrationCheckEligibilityResponse.NationalityId = CheckEligibilityResponse.NationalityCode;
                            migrationCheckEligibilityResponse.IDType = CheckEligibilityResponse.IDType;
                            migrationCheckEligibilityResponse.IDNumber = CheckEligibilityResponse.IDNumber;
                            migrationCheckEligibilityResponse.CityId = CheckEligibilityResponse.CityID;
                            migrationCheckEligibilityResponse.CityDescription = CheckEligibilityResponse.City;
                            migrationCheckEligibilityResponse.NationalityDescription = CheckEligibilityResponse.Nationality;

                            if (MainAccountMSISD.Registration.CustomerEligibililtyID == null)
                            {
                                MainAccountMSISD.Registration.CustomerEligibililty = new CustomerEligibililty()
                                {
                                    IDNumber = CheckEligibilityResponse.IDNumber,
                                    IDType = CheckEligibilityResponse.IDType,
                                    NationalityID = CheckEligibilityResponse.NationalityCode,
                                    CityID = CheckEligibilityResponse.CityID,
                                    IsEligibile = CheckEligibilityResponse.IsEligible

                                };


                                MainAccountMSISD.Registration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(CheckEligibilityResponse.IDType);
                                db.SaveChanges();

                            }



                            migrationCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return migrationCheckEligibilityResponse;
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            migrationCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                            return migrationCheckEligibilityResponse;
                        }
                    }
                }


                migrationCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return migrationCheckEligibilityResponse;
            }
            else
            {
                migrationCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return migrationCheckEligibilityResponse;
            }
        }

        //--------------------------------------------------

        public booleanResult OfflinMigratePreToPostPayment(string MSISDN, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, int PaymentMethodId, string PPLCode)
        {
            bool result = false;
            string ChannelID = "Web";
            booleanResult Result = new booleanResult();
            string userIp = "10.10.10.10";
            MigrateResponse MigratePlanRequest = new MigrateResponse();
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            SubscribtionData subscribtionDetails;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }

            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            string emailAddresss = ClientContext.Instance["Email"];


            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "postpaidplan");
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP && (x.Category == AbsherCategory.ID || x.Category == null));
                    if (AbsherDetails == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        return Result;
                    }


                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    if (amount >= 0.1m)
                    {

                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);

                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }

                        decimal AmountWithVat = amount;

                        AuthorizeClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };

                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == 1*/);

                        if (userCreditCard == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            return Result;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            return Result;
                        }

                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


                        if (regId == RegIdForMSISDN.RegId)
                        {
                            //--------------------------------------------------------------------------
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            //-------------------------------------------------------------------------

                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.subscribBilling,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegID,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPayment", "8");
                            try
                            {
                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
                                {
                                    string authid = paymentresponse.PAYID;
                                    int AuthPaymentTransactionsId = paymentresponse.PaymentTransactionsId;

                                    string subscriptionType = null;
                                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

                                    if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
                                    {
                                        MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
                                        MigratePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });

                                    }
                                    else
                                    {
                                        MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                    }
                                    if (MigratePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            if (UpdateserviceAndConfirmDelivery(AuthPaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {

                                                AbsherDetails.IsValid = false;
                                                result = true;
                                                db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                                userCreditCard.IsDefultforRecurringPayment = true;

                                                db.SaveChanges();

                                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Result;
                                            }
                                            else
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                return Result;
                                            }
                                        }
                                        //-----------we need to add roll bake methode then call paymnet to roll bake the paymnet 
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {

                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                        HttpClientContext.Add("ResponseCode", "TechnicalError");
                                        Result.Response = (new ValidationMsg())[ResponseCode.MigrationFailed].Result;
                                        return Result;

                                    }

                                }
                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");

                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                    return Result;

                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                        }

                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }
                            //-----------------------need to call new api authorization--------------------------------------------
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Numbe_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = CRMAccountNumber;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);



                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.subscribBilling,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegIdForMSISDN.RegId,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPaymentForSubAccount", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    string authid = paymentresponse.PAYID;
                                    int AuthPaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                                    string subscriptionType = null;
                                    if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
                                    {
                                        MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
                                        MigratePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = MSISDN, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                    }
                                    else
                                    {
                                        MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                    }
                                    if (MigratePlanRequest.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {

                                        //----------need to call new api from paymnet capture //---------------------
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Numbe_" + MSISDN + "_PPLCode_" + PPLCode + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            if (UpdateserviceAndConfirmDelivery(AuthPaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {


                                                result = true;
                                                AbsherDetails.IsValid = false;
                                                db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                                userCreditCard.IsDefultforRecurringPayment = true;
                                                db.SaveChanges();
                                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Result;
                                            }
                                            else
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                return Result;
                                            }
                                        }
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Numbe_" + MSISDN + "_PPLCode_" + PPLCode + "_Void"; ;
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        Result.Response = (new ValidationMsg())[ResponseCode.MigrationFailed].Result;
                                        return Result;
                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                    return Result;
                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }
                    else
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

        }

        public OnlineExchangePlanPaymentResults OnlineMigratePreToPostPayment(string MSISDN, decimal Amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, string PPLCode, string CustomerName, bool skipPendingPaymentCheck, bool SaveCard = false, string Alias = "", string CVV = "")
        {

            OnlineExchangePlanPaymentResults paymentonetimeresults = new OnlineExchangePlanPaymentResults();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();

            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "postpaidplan");
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP && (x.Category == AbsherCategory.ID || x.Category == null));
                    if (AbsherDetails == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        return paymentonetimeresults;
                    }
                    MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                    if (!string.IsNullOrEmpty(CVV))
                    {
                        CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    }
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (Booked_NumbersForAccessNumber == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return paymentonetimeresults;
                    }
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return paymentonetimeresults;
                    }
                    if (Amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return paymentonetimeresults;
                        }


                        decimal AmountWithVat = Amount;
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            // New Implementation //

                            if (SaveCard)
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.rememberCard = true;

                                //paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }

                            else
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }
                            //--------------------------------------------------------------------------

                            //------------------------------------------------------------------------

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }

                            int serviceId = (int)Services.subscribBilling;
                            if (SaveCard)
                            {
                                serviceId = (int)Core.Utilites.Services.subscribBilling;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = serviceId,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {

                                db.SaveChanges();

                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new OnlineExchangePlanPaymentResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();


                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }



                            if (SaveCard)
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_PPLCode_" + PPLCode + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";

                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);


                            }
                            else
                            {


                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_PPLCode_" + PPLCode + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = CRMAccountNumber;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.CVV = CVV;



                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            }


                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.subscribBilling,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {


                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new OnlineExchangePlanPaymentResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();

                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }

                    }
                    else
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return paymentonetimeresults;
            }
            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return paymentonetimeresults;
        }

        public booleanResult ConfirmOnlineMigratePreToPostPayment(string orderId, string status, string PPLCode, decimal AdvancedPaymentAmount, string AbshirOTP, decimal DepositAmount)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            booleanResult Result = new booleanResult();
            int responseCode = 0;

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);
                    var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "postpaidplan");
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == servicepayment.RegId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP && (x.Category == AbsherCategory.ID || x.Category == null));
                    if (AbsherDetails == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        return Result;
                    }

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        ConfirmMigratePreToPostPayment(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, PPLCode, AdvancedPaymentAmount, DepositAmount, AbshirOTP, out responseCode);
                        if (responseCode == 0)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return Result;
                        }

                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

                    if (result?.Acquirer_Response_Code != "00")
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        responseCode = -10;
                    }
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                        responseCode = -8;
                    }
                    else
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    return Result;
                }

            }
            return Result;
        }

        public bool ConfirmMigratePreToPostPayment(int paymentTransactionId, string orderID, ePaymentStatus status, string PPLCode, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, out int responseCode)
        {

            MigrateResponse MigratePlanRequest = new MigrateResponse();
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

                                //if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
                                //{
                                //    if (payment.CardALIAS != "DEBITCARD")
                                //    {
                                //        var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                //        if (cardInfo.CARDNO != null)
                                //        {
                                //            if (!string.IsNullOrEmpty(cardInfo.ExpiryDate))
                                //            {
                                //                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                //                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                //            }
                                //            else
                                //            {
                                //                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";;" + servicepayment.PAYID;
                                //            }

                                //        }
                                //        else
                                //        {
                                //            comment = "ApplePay;" + servicepayment.PAYID;
                                //        }
                                //    }
                                //    else
                                //    {
                                //        comment = "DEBITCARD;" + servicepayment.PAYID;
                                //    }
                                //}
                                //else
                                //{
                                //    comment = "ApplePay;" + servicepayment.PAYID;
                                //}

                                string subscriptionType = null;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(servicepayment.MSISDN, out subscriptionType);

                                if (subscriptionType != null && subscriptionType == "Virgin_Postpaid_Basic_Voice_Digital_Cust")
                                {
                                    MigrateResponse ExchangePricePlanRequest = new MigrateResponse();
                                    ExchangePricePlanRequest = CRMWrapper.ExchangePricePlan(new Core.CRMIntegration.ExchangePricePlanRequest() { PPLCode = PPLCode, AdvancedPaymentAmount = Convert.ToInt16(servicepayment.Amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), IsVanity = true, PaymentMethod = 3, PhoneNo = servicepayment.MSISDN, ReceiptNumber = servicepayment.PaymentTransactionId.ToString() });
                                    if (ExchangePricePlanRequest.ErrorCode == "0")
                                    {

                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                        UpdateAuthorizeRequest.Channel = null;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            servicepayment.UpdateStatusDate = DateTime.Now;
                                            servicepayment.Status = (int)status;
                                            servicepayment.IsConfirmed = true;
                                            servicepayment.IsServiceDelivered = true;
                                            responseCode = 0;

                                            db.SaveChanges();
                                            return true;
                                        }
                                    }
                                    else
                                    {

                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                        UpdateAuthorizeRequest.Channel = null;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);


                                        servicepayment.UpdateStatusDate = DateTime.Now;
                                        servicepayment.Status = (int)status;
                                        servicepayment.IsConfirmed = true;
                                        servicepayment.IsServiceDelivered = false;
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = servicepayment.MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(servicepayment.Amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = servicepayment.PaymentTransactionId.ToString() });
                                    if (MigratePlanRequest.ErrorCode == "0")
                                    {

                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                        UpdateAuthorizeRequest.Channel = null;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            servicepayment.UpdateStatusDate = DateTime.Now;
                                            servicepayment.Status = (int)status;
                                            servicepayment.IsConfirmed = true;
                                            servicepayment.IsServiceDelivered = true;
                                            responseCode = 0;

                                            db.SaveChanges();
                                            return true;
                                        }



                                    }
                                    else
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                        UpdateAuthorizeRequest.Channel = null;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "PPLCode_" + PPLCode + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        servicepayment.UpdateStatusDate = DateTime.Now;
                                        servicepayment.Status = (int)status;
                                        servicepayment.IsConfirmed = true;
                                        servicepayment.IsServiceDelivered = false;
                                        db.SaveChanges();
                                        return true;

                                    }

                                }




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
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmBillPaymnet-ConfirmBillPaymnet", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public booleanResult OnlineMigratePreToPostApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, decimal AdvancedPaymentAmount, decimal DepositAmount, string AbshirOTP, string PPLCode, string MSISDN)
        {
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            int responseCode = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            booleanResult Result = new booleanResult();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            MigrateResponse MigratePlanRequest = new MigrateResponse();
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse = new AuthorizeClientResponse();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "postpaidplan");
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Token == AbshirOTP && (x.Category == AbsherCategory.ID || x.Category == null));
                    if (AbsherDetails == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        return Result;
                    }
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }
                    if (amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }




                        decimal AmountWithVat = amount;

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_MSISDN_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;


                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {
                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if ((paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 5) || paymentresponse.Status.ToLower() == "paymenterror")
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                    {
                                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                    {
                                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                        return Result;
                                    }
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.subscribBilling,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();

                            if (ConfirmMigratePreToPostPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), AbshirOTP, out responseCode))
                            {

                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;

                                    }



                                }
                                AbsherDetails.IsValid = false;
                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                return Result;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }


                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber; // Father CrmAccount
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString() + "_Family_Number_" + MSISDN + "_PPLCode_" + PPLCode + "_Auth";
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;

                            paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {

                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                    {
                                        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                        return Result;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                    {
                                        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                        return Result;
                                    }

                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                                }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.subscribBilling,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };

                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();
                            //return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                            if (ConfirmMigratePreToPostPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, PPLCode, Convert.ToInt32(AdvancedPaymentAmount), Convert.ToInt32(DepositAmount), AbshirOTP, out responseCode))
                            {
                                bool isvanity = false;
                                if (bookednumber.VanityLevelId > 0)
                                    isvanity = true;
                                MigratePlanRequest = CRMWrapper.MigratePreToPost(new Core.CRMIntegration.SecondaryMigrateRequest() { PhoneNo = MSISDN, PPLCode = PPLCode, IsVanity = true, AbshirOTP = AbshirOTP, AdvancedPaymentAmount = Convert.ToInt16(amount), PricePlanDeposit = Convert.ToInt16(DepositAmount), PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                if (MigratePlanRequest.ErrorCode != "0")
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                    return Result;
                                }
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;

                                    }


                                }

                                AbsherDetails.IsValid = false;
                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                return Result;
                            }

                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return Result;
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }
    }
}










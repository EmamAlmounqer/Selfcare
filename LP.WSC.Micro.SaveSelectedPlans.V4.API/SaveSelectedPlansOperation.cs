using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using RestSharp;
using LP.WSC.Micro.DataContract.Extras;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.SaveSelectedPlans.API.V4
{
    public class SaveSelectedPlansOperation : OperationBase
    {
        private static string _summaryAPIURL = ConfigurationManager.AppSettings["SummaryAPIURL"];
        public SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            SaveSelectedPlanResponse Response = new SaveSelectedPlanResponse();

            string Email = null;
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }


            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            Response = SaveSelectedPlansObj.SaveUserSelectedPlans(RegID, selectedSubscriptionTypeIDs, PromotionCodes, productCode, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                return Response;
            }
            if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                return Response;
            }
            if (responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidNumberOfPlans].Result;
                return Response;
            }
            if (responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisUserPayingAndSavedAPlanFromBefore].Result;
                return Response;
            }
            if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNumberVanityNotSameVanityPlan].Result;
                return Response;
            }
            if (responseCode == 8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThePromoIsNotApplicableWithSocialPlan].Result;
                return Response;
            }
            if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (responseCode == 10)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheSelectedplannotAvailableUnderTheSelectedProduct].Result;
                return Response;
            }
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public DataContract.SaveSelectedPlansV3.PackSubscribeResponse PackSubscribe(string MSISDN, string packCode, string ContentService, bool IsAddon, bool AutoRenew)
        {
            ResultCode result = new ResultCode();
            try
            {
                DataContract.SaveSelectedPlansV3.PackSubscribeResponse response = new DataContract.SaveSelectedPlansV3.PackSubscribeResponse();
                response.AddedPromotions = new List<AddedPromotions>();
                List<PaymentHistory> payments = new List<PaymentHistory>();
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                using (WSCEntities db = new WSCEntities())
                {
                    //------------------------------

                    string[] strList = packCode.Split('_');
                    List<int> ContentServiceList = new List<int>();
                    if (!string.IsNullOrEmpty(ContentService))
                    {
                        string[] nContentService = packCode.Split(',');
                        for (int i = 0; i < strList.Length; i++)
                        {
                            ContentServiceList.Add(Convert.ToInt32(strList[i].Trim()));
                        }
                    }

                    List<string> PromoDetailsList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromoDetailsList.Add(strList[i].Trim());
                    }
                    int planId = 0;
                    string Code = string.Empty;

                    if (PromoDetailsList[0] == "Mix" || PromoDetailsList[0] == "Pack") Code = PromoDetailsList[1];
                    else planId = Convert.ToInt16(PromoDetailsList[1]);

                    //------------------------------
                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID && x.IsActive);
                    //var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1));



                    if (bookednumber == null)
                    {
                        return new DataContract.SaveSelectedPlansV3.PackSubscribeResponse
                        {
                            Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result
                        };
                    }
                    using (POPlanServices Client = new POPlanServices())
                    {
                        ResultCode Plansresult = new ResultCode();
                        if (!IsAddon && !string.IsNullOrEmpty(ContentService))
                        {
                            payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = ContentServiceList, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause }, }, out result);
                        }
                        else
                        {
                            if (PromoDetailsList[0] == "Mix" || PromoDetailsList[0] == "Pack")
                            {
                                var lstGetPredefinedPlans = Client.GetPredefinedPlans(new ServiceRequest() { ProductCode = Convert.ToInt32(bookednumber.ProductCode), PackageTypeID = 7 }, out Plansresult);
                                var Plan = lstGetPredefinedPlans.FirstOrDefault(x => x.Code == Code);
                                var lstChargingType = Plan.ServiceList.Select(x => x.ChargingType);
                                if (!lstChargingType.All(x => x == eServiceChargingType.StandaloneRenewable || x == eServiceChargingType.ConsumptionBasedRenewable))
                                {
                                    AutoRenew = true;
                                }
                            }
                            else
                            {
                                var lstServicesList = Client.GetServices(new ServiceRequest()
                                {
                                    ProductCode = Convert.ToInt32(bookednumber.ProductCode),
                                    ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.ConsumptionBasedOnetime, eServiceChargingType.ConsumptionBasedRenewable,
                                                                                       eServiceChargingType.NonRenewableBundle, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable}
                                }, out Plansresult);
                                var service = lstServicesList.Where(x => x.Id == planId).FirstOrDefault();

                                if (service != null && service.ChargingType != eServiceChargingType.StandaloneRenewable && service.ChargingType != eServiceChargingType.ConsumptionBasedRenewable)
                                {
                                    AutoRenew = true;
                                }

                            }


                            if (Code != string.Empty)
                            {
                                if (AutoRenew)
                                    payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int>(), PackCode = Code }, out result);
                                else// Change requsted by osama to kwt and KSA
                                    payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int>(), PackCode = Code, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause } }, out result);
                            }

                            else
                            {
                                if (AutoRenew)
                                    payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { planId } }, out result);
                                else// Change requsted by osama to kwt and KSA
                                    payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { planId }, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause } }, out result);
                            }
                        }



                        if (result.ErrorCode == "000")
                        {
                            if (IsAddon && !string.IsNullOrEmpty(ContentService))
                            {
                                payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.SubscribeRenewablePromotion, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = ContentServiceList, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause }, }, out result);
                            }
                            //MGM
                            try
                            {
                                var promoForLater = db.PromoForLater.FirstOrDefault(x => x.RegID == RegID && x.IsReserved == true && x.BookedNumberID == bookednumber.ID);

                                if (promoForLater != null)
                                {

                                    var promoCode = db.PromoCode.FirstOrDefault(x => x.ID == promoForLater.PromoCodeID && x.IsMGM == true && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                                    if (promoCode != null && promoCode.PluginCode != null/* && promoForLater.ExpiryTime > DateTime.Now*/)
                                    {
                                        SubscribtionData subscribtionDetails = null;
                                        DateTime UserActivationDateTime;
                                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                                        if (NobillResult == 0)
                                        {
                                            string accountNumber = subscribtionDetails.account_number;


                                            ActivationService.GetClient ActivatioClient = new ActivationService.GetClient();
                                            try
                                            {
                                                // Only for Oman
                                                var ActivationDetails = ActivatioClient.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                                UserActivationDateTime = Convert.ToDateTime(ActivationDetails.ActivationDate);
                                            }
                                            catch
                                            {
                                                LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return response;
                                            }

                                        }
                                        else
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + bookednumber.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                                            response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                            return response;
                                        }

                                        if ((DateTime.Now.AddDays(Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays")) * -1)) > UserActivationDateTime)
                                        {
                                            response.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                                            return response;
                                        }

                                        var generatorCustomer = db.Booked_Numbers.FirstOrDefault(x => x.ID == promoCode.BookedNumberId);

                                        Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                        if (!((promoCode.MaxNumberOfUses != 0 && promoCode.MaxNumberOfUses != -1) && db.RedeemedPromotion.Count(x => x.PromoCodeID == promoCode.ID) >= promoCode.MaxNumberOfUses))
                                        {
                                            bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == bookednumber.RegId && x.BookedNumberID == bookednumber.ID && x.PromoCodeID == promoCode.ID);
                                            if (!UserHadPromo)
                                            {
                                                using (PromotionService.PromotionServiceClient promoClient = new PromotionService.PromotionServiceClient())
                                                {
                                                    using (new OperationContextScope(promoClient.InnerChannel))
                                                    {
                                                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                                        Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                                                        promotionDetails.Add("ReferrerMSISDN", generatorCustomer.BookedNumber);
                                                        promotionDetails.Add("PlanID", planId.ToString());
                                                        promotionDetails.Add("PlanCode", Code);
                                                        PromotionService.PromotionBenefit EvaluatePromotion = new PromotionService.PromotionBenefit();
                                                        try
                                                        {
                                                            EvaluatePromotion = promoClient.EvaluatePromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promoCode.PromoID), null, bookednumber.BookedNumber, null, promotionDetails);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            LP.WSC.Core.Logs.Logs.IntegrationError("EvaluatePromotion-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                            return response;
                                                        }
                                                        PromotionService.PromotionBenefit AddPromoresult = new PromotionService.PromotionBenefit();
                                                        try
                                                        {
                                                            AddPromoresult = promoClient.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promoCode.PromoID), null, bookednumber.BookedNumber, null, promotionDetails);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            LP.WSC.Core.Logs.Logs.IntegrationError("RedeemPromotion-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                            return response;
                                                        }
                                                        RedeemedPromotion UserPromoData = new RedeemedPromotion()
                                                        {
                                                            BookedNumberID = bookednumber.ID,
                                                            RedumptionTime = DateTime.Now,
                                                            RegID = bookednumber?.RegId ?? 0,
                                                            PromoCodeID = promoCode.ID
                                                        };
                                                        db.RedeemedPromotion.Add(UserPromoData);
                                                        promoForLater.IsReserved = false;
                                                        db.SaveChanges();

                                                        response.AddedPromotions.Add(new AddedPromotions()
                                                        {
                                                            Type = AddPromoresult.PromotionDTO.Type,
                                                            Value = AddPromoresult.PromotionDTO.Value
                                                        });
                                                        //-------------Send Notification if the referrer exceeds the max number of redeemed promotions---------//
                                                    }
                                                    try
                                                    {

                                                        if (promoCode.IsMGM == true && promoCode.BookedNumberId != null)
                                                        {
                                                            NotificationEngine notification = new NotificationEngine();
                                                            string referrerNumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == promoCode.BookedNumberId).BookedNumber;
                                                            if (referrerNumber != null)
                                                            {
                                                                List<EventParam> parameterList = new List<EventParam>();
                                                                parameterList = new List<EventParam>();
                                                                parameterList.Add(new EventParam() { Name = "MGMCode", Value = promoCode.Code });
                                                                notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "Canceled").GetAwaiter().GetResult();

                                                                POPlanServices POclient = new POPlanServices();
                                                                var currents = POclient.GetRecentMGMReferees(referrerNumber, out resultCode);
                                                                if (resultCode.ErrorCode == "000" && currents != null && currents.RemainingReferees == 0)
                                                                {

                                                                    parameterList = new List<EventParam>();
                                                                    parameterList = new List<EventParam>();
                                                                    parameterList.Add(new EventParam() { Name = "MGMCode", Value = promoCode.Code });
                                                                    parameterList.Add(new EventParam() { Name = "Message", Value = "max number of referrals has been reached" });
                                                                    parameterList.Add(new EventParam() { Name = "MSISDN", Value = referrerNumber });

                                                                    notification.CallNotification("MGM/ReachedMaxNumber", referrerNumber, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                                                }
                                                            }

                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);
                                                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                        return response;
                                                    }

                                                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                    return response;

                                                }
                                            }
                                        }

                                    }
                                }

                                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return response;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("PackSubscribe-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return response;
                            }
                        }
                        else
                        {

                            if (payments == null && result.ErrorCode == "015")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            }
                            else if (result.ErrorCode == "004")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;

                            }
                            else if (result.ErrorCode == "008")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                            }
                            else if (result.ErrorCode == "009")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;

                            }
                            else if (result.ErrorCode == "017")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;

                            }
                            else if (result.ErrorCode == "001")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;

                            }
                            else if (result.ErrorCode == "016")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;

                            }
                            else if (result.ErrorCode == "014")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;

                            }
                            else if (result.ErrorCode == "015")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;

                            }
                            else if (result.ErrorCode == "069")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;

                            }
                            else if (result.ErrorCode == "002")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;

                            }
                            else if (result.ErrorCode == "018")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;

                            }
                            else if (result.ErrorCode == "019")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                            }
                            else if (result.ErrorCode == "020")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                            }
                            else if (result.ErrorCode == "061" || result.ErrorCode == "067" || result.ErrorCode == "072" || result.ErrorCode == "101")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                            }
                            else if (result.ErrorCode == "062")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            }
                            else if (result.ErrorCode == "084")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                            }
                            else if (result.ErrorCode == "085")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                            }
                            else if (result.ErrorCode == "086")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            }
                            else if (result.ErrorCode == "098")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Notallowedbecuaseofthresholdvalidation].Result;
                            }
                            else if (result.ErrorCode == "161")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Notallowedbecuaseofthresholdvalidation].Result;
                            }
                            else if (result.ErrorCode == "183")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CutomerReachedMaxNumberOfStandaloneSubscriptions].Result;
                            }
                            else
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            }
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + result.ErrorCode + ",MessageDetails=" + result.ErrorCode);

                            return response;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Subscribe", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex);
                return new DataContract.SaveSelectedPlansV3.PackSubscribeResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
            }
        }
    }
}
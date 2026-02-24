using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.ChangePlans;
using LP.WSC.Core.Utilites;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SecurityManagement;

namespace LP.WSC.Micro.ChangePlans.API
{
    public class ChangePlansOperation : OperationBase
    {
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public ChangePlanResponse ChangePlan(string MSISDN, string newID, string PromotionCodes)
        {
            ChangePlanResponse result = new ChangePlanResponse();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                ChangePlans changePlans = new ChangePlans();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                int code = -1;

                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }
                }

                result.PaymentMethod = changePlans.ChangePlan(MSISDN, newID.Trim(), PromotionCodes, regId, out resultCode, out code);
                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }

                else if (resultCode.ErrorCode == "001")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;
                }
                else if (resultCode.ErrorCode == "016")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;
                }
                else if (resultCode.ErrorCode == "014")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
                }
                else if (resultCode.ErrorCode == "015")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                }
                else if (resultCode.ErrorCode == "069")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                }
                else if (resultCode.ErrorCode == "002")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                }
                else if (resultCode.ErrorCode == "018")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;
                }
                else if (resultCode.ErrorCode == "019")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (resultCode.ErrorCode == "020")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                }

                else if (resultCode.ErrorCode == "084")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                }
                else if (resultCode.ErrorCode == "085")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                }

                else if (code == -6)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                }
                else if (code == 5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    // result.Response.ErrorMessage = resultCode.Message;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public PlanUpgradeCostResponse PlanUpgradeCost(string MSISDN, string DistinationPlanIds)
        {
            PlanUpgradeCostResponse result = new PlanUpgradeCostResponse();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                ChangePlans changePlans = new ChangePlans();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                int code = -1;

                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }
                }

                result = changePlans.PlanUpgradeCost(MSISDN, DistinationPlanIds.Trim(), regId, out resultCode, out code);
                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }

                else if (resultCode.ErrorCode == "001")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;
                }
                else if (resultCode.ErrorCode == "016")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;
                }
                else if (resultCode.ErrorCode == "014")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
                }
                else if (resultCode.ErrorCode == "015")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                }
                else if (resultCode.ErrorCode == "069")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                }
                else if (resultCode.ErrorCode == "002")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                }
                else if (resultCode.ErrorCode == "018")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;
                }
                else if (resultCode.ErrorCode == "019")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (resultCode.ErrorCode == "020")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                }

                else if (resultCode.ErrorCode == "084")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                }
                else if (resultCode.ErrorCode == "085")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                }

                else if (code == -6)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                }
                else if (code == 5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    // result.Response.ErrorMessage = resultCode.Message;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;

        }

        public booleanResult IsUpgradePlan(string MSISDN, string DistinationPlanIds)
        {

            booleanResult result = new booleanResult();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                ChangePlans changePlans = new ChangePlans();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                int code = -1;

                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }
                }

                result = changePlans.IsUpgradePlan(MSISDN, DistinationPlanIds.Trim(), out resultCode, out code);
                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }

                else if (resultCode.ErrorCode == "001")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;
                }
                else if (resultCode.ErrorCode == "016")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;
                }
                else if (resultCode.ErrorCode == "014")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
                }
                else if (resultCode.ErrorCode == "015")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                }
                else if (resultCode.ErrorCode == "069")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                }
                else if (resultCode.ErrorCode == "002")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                }
                else if (resultCode.ErrorCode == "018")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;
                }
                else if (resultCode.ErrorCode == "019")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (resultCode.ErrorCode == "020")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                }

                else if (resultCode.ErrorCode == "084")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                }
                else if (resultCode.ErrorCode == "085")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                }

                else if (code == -6)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                }
                else if (code == 5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    // result.Response.ErrorMessage = resultCode.Message;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public PlanUpgrade UpgradePlan(string MSISDN, string DistinationPlanIds, string PromotionCodes)
        {

            PlanUpgrade result = new PlanUpgrade();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                ChangePlans changePlans = new ChangePlans();
                int code = -1;
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                Core.POPlanServices.ResultCode PIsUpgradePlanresult = new Core.POPlanServices.ResultCode();
                int IsUpgradePlancode = -1;
                Core.POPlanServices.ResultCode PlanUpgradeCostresult = new Core.POPlanServices.ResultCode();
                int PlanUpgradeCostcode = -1;

                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    regId = Convert.ToInt32(number.RegId);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }


                }
                booleanResult _IsUpgradePlan = new booleanResult();
                _IsUpgradePlan = changePlans.IsUpgradePlan(MSISDN, DistinationPlanIds, out PIsUpgradePlanresult, out IsUpgradePlancode);
                if (_IsUpgradePlan.IsUpgradePlan == false)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.NoUpGradePlan].Result;
                    return result;
                }

                PlanUpgradeCostResponse _PlanUpgradeCost = new PlanUpgradeCostResponse();
                string ChannelID = HttpClientContext.Get("ChannelID");
                IRestResponse response = null;
                RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseUserBalanceURL"]);
                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["UserBalanceApiURL"], Method.GET);
                request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                request.AddHeader("Channelid", ChannelID);
                request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);


                response = client1.Execute(request);

                var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                var checkResponse = JsonConvert.DeserializeObject<CurrentBalanceResponse>(response.Content);

                if (checkResponse.Response.Code == 0)
                {
                    _PlanUpgradeCost = changePlans.PlanUpgradeCost(MSISDN, DistinationPlanIds, regId, out PlanUpgradeCostresult, out PlanUpgradeCostcode);

                    if (_PlanUpgradeCost.WalletNeededBalance <= checkResponse.RemainingBalanceValue)
                    {

                        result = changePlans.UpgradePlan(MSISDN, DistinationPlanIds.Trim(), PromotionCodes, regId, out resultCode, out code);

                        if (code == 0)
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }

                        else if (resultCode.ErrorCode == "001")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;
                        }
                        else if (resultCode.ErrorCode == "016")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;
                        }
                        else if (resultCode.ErrorCode == "014")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
                        }
                        else if (resultCode.ErrorCode == "015")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        }
                        else if (resultCode.ErrorCode == "069")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                        }
                        else if (resultCode.ErrorCode == "002")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                        }
                        else if (resultCode.ErrorCode == "018")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;
                        }
                        else if (resultCode.ErrorCode == "019")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                        }
                        else if (resultCode.ErrorCode == "020")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        }

                        else if (resultCode.ErrorCode == "084")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                        }
                        else if (resultCode.ErrorCode == "085")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                        }

                        else if (code == -6)
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                        }
                        else if (code == -1)
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                        }
                        else if (code == 5)
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                        }
                        else
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            // result.Response.ErrorMessage = resultCode.Message;
                        }
                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.YouDontHaveEnoughBalanceToProceedWithPricePlanUpgrade].Result;


                    }
                }

                else
                {

                    result.Response.Code = checkResponse.Response.Code;
                    result.Response.ErrorMessage = checkResponse.Response.ErrorMessage;
                    result.Response.IsSuccess = false;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public RenewNow ReNewNow(string MSISDN, string PromotionCodes)
        {
            RenewNow result = new RenewNow();
            Core.POPlanServices.ResultCode resultCode;
            List<LP.WSC.Core.POPlanServices.PaymentHistory> ObjEarlyRenew = new List<PaymentHistory>();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                //MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }

                }
                List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                List<int> promotionIDs = new List<int>();
                if (PromotionCodes != null)
                {
                    List<string> promolist = PromotionCodes.ToStringList();
                    foreach (string promo in promolist)
                    {
                        string[] strList = promo.Split('_');

                        List<string> PromoDetailsList = new List<string>();
                        for (int i = 0; i < strList.Length; i++)
                        {
                            PromoDetailsList.Add(strList[i].Trim());
                        }
                        PromotionRequest promoRequest = new PromotionRequest();
                        promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                        if (PromoDetailsList.Count > 1)
                            promoRequest.PluginCode = PromoDetailsList[1];
                        promotionRequest.Add(promoRequest);
                    }

                }

                using (POPlanServices Client = new POPlanServices())
                {
                    ObjEarlyRenew = Client.EarlyRenew(MSISDN, 0, 0, null, promotionRequest, false, out resultCode);

                    if (resultCode.ErrorCode == "000")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return result;
                    }
                    else
                    {
                        if (resultCode.ErrorCode == "160")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.RenewWithin12Hours].Result;
                            result.Response.IsSuccess = false;
                            LP.WSC.Core.Logs.Logs.IntegrationError("ReNewNow", "ErrorMessage=" + " " + resultCode.MessageDetails + " " + "ResponseCode=" + " " + resultCode.ErrorCode, null);
                            return result;
                        }
                        else if (resultCode.ErrorCode == "161")
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.ConsumedLessThanThreshold].Result;
                            result.Response.IsSuccess = false;
                            LP.WSC.Core.Logs.Logs.IntegrationError("ReNewNow", "ErrorMessage=" + " " + resultCode.MessageDetails + " " + "ResponseCode=" + " " + resultCode.ErrorCode, null);
                            return result;
                        }
                        result.Response.ErrorMessage = resultCode.MessageDetails;
                        result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        result.Response.IsSuccess = false;
                        LP.WSC.Core.Logs.Logs.IntegrationError("ReNewNow", "ErrorMessage=" + " " + resultCode.MessageDetails + " " + "ResponseCode=" + " " + resultCode.ErrorCode, null);
                        return result;
                    }
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }

        public ConfirmRenewNow ConfirmRenewNow(string MSISDN, string PromotionCodes, string Password)
        {
            ConfirmRenewNow result = new ConfirmRenewNow();
            Core.POPlanServices.ResultCode resultCode;
            List<LP.WSC.Core.POPlanServices.PaymentHistory> ObjEarlyRenew = new List<PaymentHistory>();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }

                    string encryptedPassword = CommonSecurity.EncryptPassword(Password);
                    bool ifExist = db.Registration.Any(x => x.ID == regId && x.Password == encryptedPassword);
                    if (!ifExist)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Invalidpassword].Result;
                        return result;
                    }
                }
                List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                List<int> promotionIDs = new List<int>();
                if (PromotionCodes != null)
                {
                    List<string> promolist = PromotionCodes.ToStringList();
                    foreach (string promo in promolist)
                    {
                        string[] strList = promo.Split('_');

                        List<string> PromoDetailsList = new List<string>();
                        for (int i = 0; i < strList.Length; i++)
                        {
                            PromoDetailsList.Add(strList[i].Trim());
                        }
                        PromotionRequest promoRequest = new PromotionRequest();
                        promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                        if (PromoDetailsList.Count > 1)
                            promoRequest.PluginCode = PromoDetailsList[1];
                        promotionRequest.Add(promoRequest);
                    }

                }

                using (POPlanServices Client = new POPlanServices())
                {
                    ObjEarlyRenew = Client.EarlyRenew(MSISDN, 0, 0, null, promotionRequest, true, out resultCode);

                    if (resultCode.ErrorCode == "000")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return result;
                    }
                    else
                    {

                        result.Response.ErrorMessage = resultCode.MessageDetails;
                        result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        result.Response.IsSuccess = false;
                        LP.WSC.Core.Logs.Logs.IntegrationError("ConfirmRenewNow", "ErrorMessage=" + " " + resultCode.MessageDetails + " " + "ResponseCode=" + " " + resultCode.ErrorCode, null);
                        return result;
                    }
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }

        public HasEligiblePlanForUpdateResponse HasEligiblePlanForUpdate(string MSISDN)
        {
            HasEligiblePlanForUpdateResponse result = new HasEligiblePlanForUpdateResponse();
            Core.POPlanServices.ResultCode resultCode;
            bool ispostpaid = false;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (number == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return result;
                    }

                    if(number.ProductCode!=null && ( number.ProductCode=="10" || number.ProductCode=="11" || number.ProductCode == "12") )
                    {
                        result.HasEligiblePlanForUpdate = true;
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return result;
                    }
                }
                
               
                using (POPlanServices Client = new POPlanServices())
                {
                   
                    result.HasEligiblePlanForUpdate = Client.CheckAbilityToChangePlan(MSISDN, out resultCode);

                    if (resultCode.ErrorCode == "000")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return result;
                    }
                    else
                    {

                        result.Response.ErrorMessage = resultCode.MessageDetails;
                        result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        result.Response.IsSuccess = false;
                        LP.WSC.Core.Logs.Logs.IntegrationError("HasEligiblePlanForUpdate", "ErrorMessage=" + " " + resultCode.MessageDetails + " " + "ResponseCode=" + " " + resultCode.ErrorCode, null);
                        return result;
                    }
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }


        public RetryRenwalResponse RetryRenwal(string SubscriptionIds, string MSISDN, string Promocode)
        {
            RetryRenwalResponse oRetryRenwalResponse = new RetryRenwalResponse();
            Core.POPlanServices.ResultCode resultCode;
            List<LP.WSC.Core.POPlanServices.PaymentHistory> ObjEarlyRenew = new List<PaymentHistory>();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (number == null)
                    {
                        oRetryRenwalResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return oRetryRenwalResponse;
                    }
                    List<int> lstSubscriptionIDs = SubscriptionIds.ToIntegerList().Distinct().ToList();
                    POPlanServices client = new POPlanServices();
                    var SubscriptionServices = client.RetryRenew(MSISDN, lstSubscriptionIDs, out resultCode);
                   
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        var CustomerCurrentPlan = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);

                        oRetryRenwalResponse.RetryRenwal = new List<RetryRenwal>();
                        foreach (RetryRenewSubscription item in SubscriptionServices)
                        {
                            //string serviceType = "Plan";
                            //if (CustomerCurrentPlan != null && CustomerCurrentPlan.CustomerServices.Count > 0)
                            //    serviceType = CustomerCurrentPlan.CustomerServices.FirstOrDefault(x => x.SubscriptionId == item.SubscriptionId)?.ServiceType.ToString();

                            oRetryRenwalResponse.RetryRenwal.Add(new RetryRenwal() { ServiceType = item.PackageType, Price = item.PaidAmount, Status = item.SubscriptionStatus.ToString() });


                        }
                    }

                    oRetryRenwalResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
            }
            else
            {
                oRetryRenwalResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oRetryRenwalResponse;
            }
            return oRetryRenwalResponse;
        }
    }
}
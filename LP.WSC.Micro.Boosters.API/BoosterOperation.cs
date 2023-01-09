using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Boosters;
using VMSA.Common.ErrorHandling;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.Boosters.API
{
    public class BoosterOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private Booster boosterObj = new Booster();

        public GetBoostersResponse GetBoosters(string MSISDN, string serviceType)
        {
            GetBoostersResponse Response = new GetBoostersResponse();
            string Email = string.Empty;
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Plans = boosterObj.GetBoosters(MSISDN, serviceType, RegId, out code);
                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public GetBoostersResponse GetBoosterByIDs(string planIds)
        {
            GetBoostersResponse Response = new GetBoostersResponse();
            ResponseCode response;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Plans = boosterObj.GetBoosterByIDs(planIds, RegId, out response);
                Response.Response = (new ValidationMsg())[response].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceTypes)
        {
            GetRecommendedBoosterResponse Response = new GetRecommendedBoosterResponse();

            string Email = string.Empty;
            int code = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {

                Response.Plan = boosterObj.GetRecommendedBooster(MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), serviceTypes, out code);
                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else if (code == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceType].Result;
                    return Response;
                }
                else if (code == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planID)
        {
            SubscribeBoosterResponse Response = new SubscribeBoosterResponse();
            string Email = string.Empty;
            int code;
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.PaymentMethod = boosterObj.SubscribeBooster(MSISDN, planID, RegID, Email, out resultCode, out code);
                if (resultCode.ErrorCode == "000")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }
                else if (resultCode.ErrorCode == "004")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;

                }
                else if (resultCode.ErrorCode == "008")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                }
                else if (resultCode.ErrorCode == "009")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;

                }
                else if (resultCode.ErrorCode == "017")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;

                }
                else if (resultCode.ErrorCode == "001")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;

                }
                else if (resultCode.ErrorCode == "016")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;

                }
                else if (resultCode.ErrorCode == "014")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;

                }
                else if (resultCode.ErrorCode == "015")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;

                }
                else if (resultCode.ErrorCode == "069")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;

                }

                else if (resultCode.ErrorCode == "002")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;

                }
                else if (resultCode.ErrorCode == "018")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;

                }
                else if (resultCode.ErrorCode == "019")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                }
                else if (resultCode.ErrorCode == "020")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                }
                else if (resultCode.ErrorCode == "061" || resultCode.ErrorCode == "067" || resultCode.ErrorCode == "072" || resultCode.ErrorCode == "101")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                }
                else if (resultCode.ErrorCode == "062")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (resultCode.ErrorCode == "084")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                }
                else if (resultCode.ErrorCode == "085")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                }
                else if (resultCode.ErrorCode == "086")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else if (code == -7)
                    Response.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (code == -8)
                    Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                //else if (resultCode.ErrorCode == "1000")
                //{
                //    result.Response = (new ValidationMsg())[ResponseCode.Sequencecontainsnoelements].Result;
                //}

                else if (code == -6)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;// 
                }
                else if (code == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceType].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    //result.Response.ErrorMessage = resultCode.Message;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            return Response;

        }

        public ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN)
        {
            ServiceTypesLowBalanceLevelsResponse Response = new ServiceTypesLowBalanceLevelsResponse();
            string Email = string.Empty;
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Response.ServiceTypesLowBalanceLevels = boosterObj.ServiceTypesLowBalanceLevels(MSISDN, Convert.ToInt32(/*HttpClientContext.Get("RegId")*/ClientContext.Instance["RegId"]), out code);
                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else if (code == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceType].Result;
                    return Response;
                }
                else if (code == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public GetUpSellingBoosterResponse GetUpSellingBooster(string MSISDN)
        {
            GetUpSellingBoosterResponse Response = new GetUpSellingBoosterResponse();
            string Email = string.Empty;
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.UpSellingBooster = boosterObj.GetUpSellingBooster(MSISDN, RegId, out code);
                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public BoosterExpieryDateResponse ExpieryDate(int boosterId, string MSISDN)
        {
           
            BoosterExpieryDateResponse Result = new BoosterExpieryDateResponse();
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


                int code = -1;

                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                    if (number == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }
                }

                using (POPlanServices Client = new POPlanServices())
                {
                    Core.POPlanServices.ResultCode result = new Core.POPlanServices.ResultCode();
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    Core.POPlanServices.ResultCode resultCode;

                    //-----call GetNextBoosterValidty twice with boosterId to get BoosterDataValidity , one without to get BoosterValidity as agree with OsamaR

                    var BoosterValidityResponse = Client.GetNextBoosterValidty(MSISDN, 0, out  resultCode);
                    var BoosterDataValidityResponse = Client.GetNextBoosterValidty(MSISDN, boosterId, out resultCode);

                    result = resultCode;
                    code = 0;
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                       
                        Result.BoosterValidity = BoosterValidityResponse.ToWSCFormat();
                        Result.BoosterDataValidity = BoosterDataValidityResponse.ToWSCFormat();
                        result = resultCode;
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + boosterId + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        code = -1;
                        result = resultCode;

                    }

                }

                //result = new BoosterExpieryDateResponse() { BoosterValidity = DateTime.Now.ToWSCFormat() };
                //result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                //return result;


            }
            return Result;

        }

        //public BoosterExpieryDateResponse ExpieryDate(string boosterId, string MSISDN)
        //{

        //    BoosterExpieryDateResponse Response = new BoosterExpieryDateResponse();
        //    Response= new BoosterExpieryDateResponse() { BoosterValidity = DateTime.Now.ToWSCFormat() };
        //    Response.Response= (new ValidationMsg())[ResponseCode.Success].Result;
        //    return Response;


        //}
    }
}
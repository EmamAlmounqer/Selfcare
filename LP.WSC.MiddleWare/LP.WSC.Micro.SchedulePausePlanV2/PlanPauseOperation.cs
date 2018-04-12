using System;

using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.PlanPause;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.PlanPauseV2
{
    public class PlanPauseOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private PlanPause SchedulePausePlannObj = new PlanPause();

        public booleanResult SchedulePausePlan(string autoResumePlanDate)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            int code = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                Response.Response.IsSuccess = SchedulePausePlannObj._SchedulePausePlan(Convert.ToInt32(ClientContext.Instance["RegId"]), autoResumePlanDate, out code);

                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else if (code == -1)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                    return Response;
                }
                else if (code == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;
                    return Response;
                }
                else if (code == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;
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

        public ResumePausedPlanResponse ResumePausedPlan(string planIDs, string MSISDN)
        {
            ResumePausedPlanResponse Response = new ResumePausedPlanResponse();
            string Email = string.Empty;
            int code = 0;

            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (Regex.Match(planIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(planIDs.Trim(), @"([0-9]){1}$").Success)
                {
                    Email = ClientContext.Instance["Email"].Trim();
                    int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                    Response.PaymentMethod = SchedulePausePlannObj.ResumePausedPlan(MSISDN, planIDs, RegID, out code, out resultCode);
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
                    //else if (resultCode.ErrorCode == "1000")
                    //{
                    //    result.Response = (new ValidationMsg())[ResponseCode.Sequencecontainsnoelements].Result;
                    //}
                    else if (code == 5)
                    {
                        // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                        Response.Response.ErrorMessage = "Saved credit card not found.";
                        Response.Response.Code = -7099;
                        Response.Response.IsSuccess = true;
                        Response.Response.SuccessMessage = "";
                    }
                    else if (code == -7)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;// 
                    }
                    else if (code == -6)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;// 
                    }
                    else if (code == -2)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceType].Result;

                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        //result.Response.ErrorMessage = resultCode.Message;
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidForamtId].Result;

                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

            }

            return Response;
        }

        public booleanResult CancelSchedulePausePlan()
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            int responseCode = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {


                Response.Response.IsSuccess = SchedulePausePlannObj.CancelSchedulePausePlan(Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

                if (responseCode == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responseCode == -1)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else if (responseCode == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

            }
            return Response;
        }

    }
}
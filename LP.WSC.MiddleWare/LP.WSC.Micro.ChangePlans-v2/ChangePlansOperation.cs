using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.ChangePlans;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.ChangePlansV2
{
    public class ChangePlansOperation : OperationBase
    {
      private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
      private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public ChangePlanResponse ChangePlan(string MSISDN, string newID)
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
                int regId =Convert.ToInt32( ClientContext.Instance["RegId"]);
                ChangePlans changePlans = new ChangePlans();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                int code =-1;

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

                result.PaymentMethod = changePlans.ChangePlan(MSISDN, newID.Trim(), regId, out resultCode,out code);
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
                    //result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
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
    }
}
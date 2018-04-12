using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.SubscribePlans;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using VMSA.Common.ErrorHandling;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.SubscribePlansV2
{
    public class SubscribePlansOperation : OperationBase
    {
      private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
      private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public SubscribeResponse Subscribe(string MSISDN, string ID)
        {
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();            
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if(items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }
            SubscribeResponse result = new SubscribeResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                if (Regex.Match(ID.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(ID.Trim(), @"([0-9]){1}$").Success)
                {
                    int  regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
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
                    SubscribePlans subscribePlans = new SubscribePlans();
                    int code;
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    result.PaymentMethod = subscribePlans.Subscribe(MSISDN, ID, regId, ClientContext.Instance["Email"], out resultCode,out code);
                    if (resultCode.ErrorCode =="000")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                       
                    }
                    else if (resultCode.ErrorCode == "004")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;
                        
                    }
                    else if (resultCode.ErrorCode == "008")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                        result.PaymentMethod = new List<PaymentMethod>();
                    }
                    else if (resultCode.ErrorCode == "009")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;
                       
                    }
                    else if (resultCode.ErrorCode == "017")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                       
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
                        result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                    }
                    else if (resultCode.ErrorCode == "061" || resultCode.ErrorCode == "067" || resultCode.ErrorCode == "072" || resultCode.ErrorCode == "101")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                    }
                    else if (resultCode.ErrorCode == "062")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                    }
                    else if (resultCode.ErrorCode == "084")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                    }
                    else if (resultCode.ErrorCode == "085")
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                    }

                    else if (code == -7)
                        result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                    else if (code == -8)
                        result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                    //else if (resultCode.ErrorCode == "1000")
                    //{
                    //    result.Response = (new ValidationMsg())[ResponseCode.Sequencecontainsnoelements].Result;
                    //}
                    else if (code == 5)
                    {
                       // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                        result.Response.ErrorMessage = "Saved credit card not found.";
                        result.Response.Code = -7099;
                        result.Response.IsSuccess = true;
                        result.Response.SuccessMessage = "";
                    }
                    else if (code == -6)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.YourSpendingLimitLessThanPlanPrice].Result;// 
                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        //result.Response.ErrorMessage = resultCode.Message;
                    }
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidForamtId].Result;
                   
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public ChangePlanResponse ChangePlan(string MSISDN, int newID)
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
                SubscribePlans subscribePlans = new SubscribePlans();
                ResultCode resultCode = new ResultCode();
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

                result.PaymentMethod = subscribePlans.ChangePlan(MSISDN, newID, regId, out resultCode,out code);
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

                //else if (resultCode.ErrorCode == "1000")
                //{
                //    result.Response = (new ValidationMsg())[ResponseCode.Sequencecontainsnoelements].Result;
                //}
                else if (code == 5)
                {
                    //result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (code == -6)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YourSpendingLimitLessThanPlanPrice].Result;// 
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

        public booleanResult Unsubscribe(string MSISDN, string ID)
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
                if (Regex.Match(ID.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(ID.Trim(), @"([0-9]){1}$").Success)
                {
                    SubscribePlans subscribePlans = new SubscribePlans();
                    ResultCode resultCode = new ResultCode();

                    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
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

                    result.Response.IsSuccess = subscribePlans.Unsubscribe(MSISDN, ID, out resultCode);
                    if (result.Response.IsSuccess)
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
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                       // result.Response.ErrorMessage = resultCode.Message;
                    }
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidForamtId].Result;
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
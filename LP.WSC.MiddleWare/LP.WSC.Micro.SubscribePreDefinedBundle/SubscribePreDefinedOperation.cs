using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SubscribePreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.SubscribePreDefinedBundle
{
    public class SubscribePreDefinedOperation : OperationBase
    {
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public booleanResult SubscribePreDefinedBundle(string MSISDN, string ID)
        {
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

            booleanResult result = new booleanResult();
            SubscribePreDefined subscribePreDefinedObj = new SubscribePreDefined();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32( ClientContext.Instance["RegId"]);
                int code;
                ResultCode resultCode = new ResultCode();
                result.Response.IsSuccess = subscribePreDefinedObj.SubscribePreDefinedBundle(MSISDN, ID, regId, ClientContext.Instance["Email"], out resultCode, out code);
                if (result.Response.IsSuccess)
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
                else if (resultCode.ErrorCode == "002")
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                }
                else if (code == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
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

                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    //result.Response.ErrorMessage = resultCode.Message;
                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public booleanResult SaveSelectedPreDefinedBundle( string ID)
        {
            int regId = 0;
            booleanResult result = new booleanResult();
            SubscribePreDefined subscribePreDefinedObj = new SubscribePreDefined();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
               regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
                int code;
                ResultCode resultCode = new ResultCode();
                result.Response.IsSuccess = subscribePreDefinedObj.SaveSelectedPreDefinedBundle(ID, regId , out code);
                if (result.Response.IsSuccess)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
               
                else if (code == 002)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                }
                else if (code == 3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                }

                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    //result.Response.ErrorMessage = resultCode.Message;
                }

           
        
            return result;
        }

    }

}
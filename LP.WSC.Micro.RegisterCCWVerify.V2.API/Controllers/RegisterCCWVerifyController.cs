using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.RegisterCCWVerify.V2.API.Controllers
{
    [RoutePrefix("")]
    public class RegisterCCWVerifyController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("UserPaymentMethods")]
        [HttpGet]
        public PaymentMethodsResponse UserPaymentMethods(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();

            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            PaymentMethodsResponse returnParam = new PaymentMethodsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {

                        returnParam = opration.UserPaymentMethods(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserPaymentMethods");
                        //returnParam.PaymentMethods = new List<PaymentMethod>();
                        //returnParam.PaymentMethods.Add(new PaymentMethod
                        //{
                        //    Id = 6235,
                        //    CARDNO = "455701******8902",
                        //    HolderName = "Test",
                        //    CardType = "VISA",
                        //    info = "",
                        //    method = "CreditCard",
                        //    IsDefaultForNonRecurring = true,
                        //    IsDefultforRecurringPayment = true,
                        //    ExpiryDate = "2021-05-30T21:00:00Z",
                        //    SupportRecurringPayment = true
                        //}
                        //);

                        //returnParam.Response.Code = 8;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("CheckEligibility")]
        [HttpPost]
        public CheckCCEligibilityResult CheckEligibility(string ALIAS, string CardNumber, string ExpiryDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "card_number", CardNumber }, { "expiry_date", ExpiryDate } };

            CheckCCEligibilityResult returnParam = new CheckCCEligibilityResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {

                        returnParam = opration.CheckEligibility(ALIAS, CardNumber, ExpiryDate);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckEligibility");
                        // return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        
        #region API Validation MSG
        [APIResponse(-7204, "you can't pay while the delivery request in progress.")]
        [APIResponse(-2010, "No Reserved Number.")]
        [APIResponse(-7104, "your credit card already registered.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-7059, "The card is already in use.")]
        [APIResponse(-10001, "Payment Error.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("PayOnboarding")]
        [HttpPost]
        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, /*bool AutoTopup = false,*/ bool SaveCard = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "CustomerName", CustomerName }, { "CVV", CVV }, { "SaveCard", SaveCard }/*,{ "AutoTopup", AutoTopup } */};

            RegisterCreditCardWithVerificationResults returnParam = new RegisterCreditCardWithVerificationResults();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        returnParam = opration.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard/*, AutoTopup*/);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PayOnboarding");

                        //return returnParam;
                    }


                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "RegisterCCWVerify");
                    //returnParam.Status = "2";
                    //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                    //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
                    //returnParam.Response.Code = 8;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        [Route("PayOnboarding")]
        [HttpPost]
        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool AutoTopup = false, bool SaveCard = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "CustomerName", CustomerName }, { "CVV", CVV }, { "SaveCard", SaveCard }/*,{ "AutoTopup", AutoTopup } */};

            RegisterCreditCardWithVerificationResults returnParam = new RegisterCreditCardWithVerificationResults();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        returnParam = opration.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard, AutoTopup);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PayOnboardingv2");

                        //return returnParam;
                    }


                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "RegisterCCWVerify");
                    //returnParam.Status = "2";
                    //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                    //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
                    //returnParam.Response.Code = 8;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
    }
}


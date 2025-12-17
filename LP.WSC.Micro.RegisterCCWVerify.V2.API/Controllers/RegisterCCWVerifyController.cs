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
        [APIResponse(-426, "The Credit Card Is Not Eligibile.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-8, "Failure.")]
        #endregion
        [Route("ConfirmRegistrationPayFort")]
        [HttpPost]
        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegistrationPayFort(string orderId, string status)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "orderId", orderId }, { "status", status } };

            ConfirmRegisterCreditCardWithVerificationResult returnParam = new ConfirmRegisterCreditCardWithVerificationResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        //System.Threading.Thread.Sleep(15000);
                        returnParam = opration.ConfirmRegisterCreditCardWithVerificationPayFort(orderId, status);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmRegistrationPayFortV2");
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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    }
                        SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }


        //#region API Validation MSG
        //[APIResponse(-7204, "you can't pay while the delivery request in progress.")]
        //[APIResponse(-2010, "No Reserved Number.")]
        //[APIResponse(-7104, "your credit card already registered.")]
        //[APIResponse(-7060, "Please update your Email to complete process.")]
        //[APIResponse(10000, "Waiting Payment Identification.")]
        //[APIResponse(-7059, "The card is already in use.")]
        //[APIResponse(-10001, "Payment Error.")]
        //[APIResponse(-27, "Please call login first.")]
        //[APIResponse(-180, "FAILED.")]
        //#endregion
        //[Route("PayOnboarding")]
        //[HttpPost]
        //public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool AutoTopup = false, bool SaveCard = false)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "CustomerName", CustomerName }, { "CVV", CVV }, { "SaveCard", SaveCard }/*,{ "AutoTopup", AutoTopup } */};

        //    RegisterCreditCardWithVerificationResults returnParam = new RegisterCreditCardWithVerificationResults();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
        //            {
        //                returnParam = opration.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard, AutoTopup);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "PayOnboardingv2");

        //                //return returnParam;
        //            }


        //            //outParam.Add("returnParam", returnParam);
        //            //audit.NotifyOutputParameters(outParam, "", "RegisterCCWVerify");
        //            //returnParam.Status = "2";
        //            //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
        //            //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
        //            //returnParam.Response.Code = 8;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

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
        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "CustomerName", CustomerName }, { "CVV", CVV }, { "SaveCard", SaveCard }};

            RegisterCreditCardWithVerificationResults returnParam = new RegisterCreditCardWithVerificationResults();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        returnParam = opration.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PayOnboardingV2");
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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-7204, "you can't pay while the delivery request in progress.")]
        [APIResponse(-2010, "No Reserved Number.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-10001, "Payment Error.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("RegisterAndPayApple")]
        [HttpPost]
        public booleanResult RegisterAndPayApple(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "apple_data", apple_data }, { "apple_signature", apple_signature }, { "apple_transactionId", apple_transactionId }, { "apple_ephemeralPublicKey", apple_ephemeralPublicKey }, { "apple_displayName", apple_displayName }, { "apple_network", apple_network }, { "apple_type", apple_type }, { "Apple_ApplicationData", Apple_ApplicationData }, { "paymentOperation", paymentOperation } };

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        returnParam = opration.RegisterAndPayApple(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RegisterAndPayAppleV2");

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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        
        
        #region API Validation MSG
        [APIResponse(-426, "The Credit Card Is Not Eligibile.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-8, "Failure.")]
        #endregion
        [Route("RetryConfirmRegistrationPayFort")]
        [HttpPost]
        public ConfirmRegisterCreditCardWithVerificationResult RetryConfirmRegistrationPayFort()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            ConfirmRegisterCreditCardWithVerificationResult returnParam = new ConfirmRegisterCreditCardWithVerificationResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {
                        //System.Threading.Thread.Sleep(15000);
                        returnParam = opration.RetryConfirmRegisterCreditCardWithVerificationPayFort();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RetryConfirmRegistrationPayFort");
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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [APIResponse(-10004, "Payment does not exist")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        [Route("GetOnboardingPaymentSummary")]
        [HttpGet]
        public OnboardingPaymentSummaryResponse GetOnboardingPaymentSummary()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            OnboardingPaymentSummaryResponse returnParam = new OnboardingPaymentSummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation operation = new RegisterCCWVerifyOperation())
                    {
                        returnParam = operation.GetOnboardingPaymentSummary();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetOnboardingPaymentSummary");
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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

    }

}
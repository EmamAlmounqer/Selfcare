using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.AutoRechargeDetails.API.Controllers
{
    [RoutePrefix("")]
    public class AutoRechargeDetailsController : ApiControllerMaster
    {
        #region API validation MSG
        [APIResponse(-7057, "you are already not subscribed.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("AutoRechargeDetails")]
        [HttpGet]
        public GetAutoRechargeDetailsV2Response AutoRechargeDetails(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            GetAutoRechargeDetailsV2Response returnParam = new GetAutoRechargeDetailsV2Response();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.GetAutoRechargeDetails(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAutoRechargeDetailsV2");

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

                if (returnParam.Response.Code == 8)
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

        #region API validation MSG
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7057, "you are already not subscribed.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-366, "Failed to Add AutoRecharge Service.")]
        [APIResponse(-365, "Failed to Remove AutoRecharge Service.")]
        [APIResponse(-7186, "Payment Method Not Supporting the Recurring Payment.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("AutoRechargeDetails")]
        [HttpPost]
        public SetAutoRechargeDetailsResponse AutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool autoRechargeStatus, bool TopUpPlanAmount, int PaymentMethodId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "minimumRechargeBalance", minimumRechargeBalance }, { "Amount", Amount }, { "AutoRechargeStatus", autoRechargeStatus }, { "TopUpPlanAmount", TopUpPlanAmount }, { "PaymentMethodId", PaymentMethodId } };

            SetAutoRechargeDetailsResponse returnParam = new SetAutoRechargeDetailsResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.SetAutoRechargeDetails(MSISDN, minimumRechargeBalance, Amount, autoRechargeStatus, TopUpPlanAmount, PaymentMethodId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SetAutoRechargeDetailsV2");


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

                if (returnParam.Response.Code == 8)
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

        #region API validation MSG
        [APIResponse(-10000, "Waiting Payment Identification.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-7180, "Invalid amount.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-369, "Charge Activity Blocked.")]
        [APIResponse(-4020, "Unknown Error.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-556, "Customer reached the Maximum Allowed Wallet Amount.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7180, "Bank doesnt allow online transactions.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("ApplePayTopup")]
        [HttpPost]
        public ConfirmRechargeResponse ApplePayTopup(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal TopupAmount, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "apple_data", apple_data }, { "apple_signature", apple_signature }, { "apple_transactionId", apple_transactionId }, { "apple_ephemeralPublicKey", apple_ephemeralPublicKey }, { "apple_displayName", apple_displayName }, { "apple_network", apple_network }, { "apple_type", apple_type }, { "Apple_ApplicationData", Apple_ApplicationData }, { "TopupAmount", TopupAmount }, { "MSISDN", MSISDN } };

            ConfirmRechargeResponse returnParam = new ConfirmRechargeResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.ApplePayTopup(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, TopupAmount, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ApplePayTopup");
                        //returnParam.Response.Code = 8;
                        //return returnParam;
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

                if (returnParam.Response.Code == 8)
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

        #region API validation MSG
        [APIResponse(-8, "Failure.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7057, "you are already not subscribed.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-366, "Failed to Add AutoRecharge Service.")]
        [APIResponse(-365, "Failed to Remove AutoRecharge Service.")]
        [APIResponse(-7186, "Payment Method Not Supporting the Recurring Payment.")]
        [APIResponse(-180, "FAILED.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("ScheduleRecharge")]
        [HttpPost]
        public SetAutoRechargeDetailsResponse ScheduleAutoRechargeDetails(string MSISDN, decimal amount, int ?PaymentMethodId = 0)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "Amount", amount },{ "PaymentMethodId", PaymentMethodId } };

            SetAutoRechargeDetailsResponse returnParam = new SetAutoRechargeDetailsResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.SetScheduledRecharge(MSISDN, amount, PaymentMethodId??0);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ScheduleRecharge");
                      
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

                if (returnParam.Response.Code == 8)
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

        #region API validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("AvailableTopupDenominations")]
        [HttpGet]
        public AvailableTopupDenominationsResponse  AvailableTopupDenominations(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            AvailableTopupDenominationsResponse returnParam = new AvailableTopupDenominationsResponse();
            WebAPIResponse faildresponse;
            ResponseResult ListResult = new ResponseResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.AvailableTopupDenominations(MSISDN, out ListResult);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AvailableTopupDenominations");
                        
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ListResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ListResult = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    ListResult = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (ListResult.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }


    }
}

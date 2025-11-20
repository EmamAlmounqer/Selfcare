using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.PaymentManagement;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.PaymentManagement.API.Controllers
{
    [RoutePrefix("")]
    public class PaymentManagementController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")] 
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("ConfirmOnlinePaymentTransaction")]
        [HttpPost]
        public ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);
            var outParam = new Dictionary<string, object>();

#pragma warning disable CS0219 // Variable is assigned but its value is never used
            Core.General.ResponseResult returnParam = null;
#pragma warning restore CS0219 // Variable is assigned but its value is never used

            ConfirmOnlinePaymentTransactionResult boolResult = new ConfirmOnlinePaymentTransactionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {

                        boolResult = subscribePlansOperation.ConfirmOnlinePaymentTransaction(orderId, status);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmOnlinePaymentTransaction");
                      //  return boolResult;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    if (boolResult.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = boolResult.Response.SuccessMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }
            }

        }

        #region API Validation MSG
        [APIResponse(-10004, "Payment Order Id doesn't exist.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("GetPaymentTransactionByOrderID")]
        [HttpGet]
        public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "orderID", orderID } };
            PaymentTransactionByOrderIDResult returnParam = new PaymentTransactionByOrderIDResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.GetPaymentTransactionByOrderID(orderID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionByOrderID");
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


        #region API Validation MSG
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("GetPendingPayments")]
        [HttpGet]
        public PaymentTransactionResult GetPendingPayments(int serviceType)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "serviceType", serviceType } };
            PaymentTransactionResult returnParam = new PaymentTransactionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.GetPendingPayments(serviceType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPendingPayments");
                      //  return returnParam;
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

        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("RetryPayment")]
        [HttpGet]
        public RetryPaymentResponse RetryPayment(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            RetryPaymentResponse returnParam = new RetryPaymentResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.RetryPayment(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RetryPayment");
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

        #region API Validation MSG
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-369, "Charge Activity Blocked.")]
        [APIResponse(-4020, "Unknown Error.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-180, "FAILED.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-551, "Customer Not Allowed To Subscribe Service.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-207, "Invalid ID Format , please enter the ID separated by comma(,).")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("SubmitPlanTransOnlinePayment")]
        [HttpPost]
        public SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType, bool skipPendingPaymentCheck)
        {

            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("planIds", planIds);
            param.Add("CVV", CVV);
            param.Add("transactionType", transactionType);
            param.Add("skipPendingPaymentCheck", skipPendingPaymentCheck);
            var outParam = new Dictionary<string, object>();

            Core.General.ResponseResult returnParam = new ResponseResult();

            SubmitPlanTransactionOnlinePaymentResult boolResult = new SubmitPlanTransactionOnlinePaymentResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {


                        boolResult = subscribePlansOperation.SubmitPlanTransactionOnlinePayment(planIds, MSISDN, CVV, transactionType, skipPendingPaymentCheck);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubmitPlanTransactionOnlinePayment");
                      //  return boolResult;

                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }
            }
        }
        #region API Validation MSG
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("RetryConfirmOnlinePaymentTransaction")]
        [HttpPost]
        public ConfirmOnlinePaymentTransactionResult RetryConfirmOnlinePaymentTransaction()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();

#pragma warning disable CS0219 // Variable is assigned but its value is never used
            Core.General.ResponseResult returnParam = null;
#pragma warning restore CS0219 // Variable is assigned but its value is never used

            ConfirmOnlinePaymentTransactionResult boolResult = new ConfirmOnlinePaymentTransactionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {

                        boolResult = subscribePlansOperation.RetryConfirmOnlinePaymentTransaction();
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "RetryConfirmOnlinePaymentTransaction");
                        //  return boolResult;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    if (boolResult.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = boolResult.Response.SuccessMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }
            }

        }
    }
}

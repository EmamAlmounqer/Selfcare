using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PaymentManagement.API.V3.Controllers
{
    [RoutePrefix("")]
    public class PaymentManagementController : ApiControllerMaster
    {
        //[Route("ConfirmOnlinePaymentTransaction")]
        //[HttpPost]
        //public ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status)
        //{
        //	var param = new Dictionary<string, object>();
        //	param.Add("orderId", orderId);
        //	param.Add("status", status);
        //	var outParam = new Dictionary<string, object>();
        //	ConfirmOnlinePaymentTransactionResult boolResult = new ConfirmOnlinePaymentTransactionResult();
        //	WebAPIResponse faildresponse;
        //	using (Audit audit = new Audit(param, () => boolResult))
        //	{
        //		try
        //		{
        //			using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
        //			{
        //				boolResult = new ConfirmOnlinePaymentTransactionResult { Response = new ResponseResult { Code = 8, IsSuccess = true, SuccessMessage = "Success" } };/*subscribePlansOperation.ConfirmOnlinePaymentTransaction(orderId, status)*/;
        //				outParam.Add("boolResult", boolResult);
        //				audit.NotifyOutputParameters(outParam, "", "Family_ConfirmOnlinePaymentTransaction");
        //				//  return boolResult;
        //			}
        //		}
        //		catch (FaultException ex)
        //		{
        //			LP.WSC.Core.Logs.Logs.Error(ex, null);

        //			boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //			faildresponse = new WebAPIResponse();
        //			faildresponse.ErrorCode = boolResult.Response.Code;
        //			faildresponse.ErrorMessage = ex.Message;
        //			SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //		}
        //		catch (SessionTimeOutException stoe)
        //		{
        //			LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //			boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //			faildresponse = new WebAPIResponse();
        //			faildresponse.ErrorCode = boolResult.Response.Code;
        //			faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //			SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //		}
        //		catch (UnAuthorizedException e)
        //		{
        //			boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //			faildresponse = new WebAPIResponse();
        //			faildresponse.ErrorCode = boolResult.Response.Code;
        //			faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //			SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //		}
        //		catch (LoginIdExpireException)
        //		{
        //			boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //			faildresponse = new WebAPIResponse();
        //			faildresponse.ErrorCode = boolResult.Response.Code;
        //			faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //			SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //		}
        //		catch (Exception ex)
        //		{
        //			audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
        //			LP.WSC.Core.Logs.Logs.Error(ex, null);

        //			boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //			LP.WSC.Core.Logs.Logs.Error(ex, null);
        //		}

        //		if (boolResult.Response.Code == 8)
        //			return SendResponse(boolResult, HttpStatusCode.OK);
        //		else
        //		{
        //			faildresponse = new WebAPIResponse();
        //			faildresponse.ErrorCode = boolResult.Response.Code;
        //			faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //			SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //			return boolResult;
        //		}
        //	}
        //}

        //[Route("GetPaymentTransactionByOrderID")]
        //[HttpGet]
        //public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "orderID", orderID } };
        //    PaymentTransactionByOrderIDResult returnParam = new PaymentTransactionByOrderIDResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (PaymentManagementOperation opration = new PaymentManagementOperation())
        //            {
        //                returnParam = opration.GetPaymentTransactionByOrderID(orderID);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionByOrderID");
        //               // return returnParam;
        //            }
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

        //        if (returnParam.Response.Code == 8)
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
        //[Route("GetPendingPayments")]
        //[HttpGet]
        //public PaymentTransactionResult GetPendingPayments(int serviceType)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "serviceType", serviceType } };
        //    PaymentTransactionResult returnParam = new PaymentTransactionResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (PaymentManagementOperation opration = new PaymentManagementOperation())
        //            {
        //                returnParam = opration.GetPendingPayments(serviceType);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetPendingPayments");
        //              //  return returnParam;
        //            }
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

        //        if (returnParam.Response.Code == 8)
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
        //[Route("RetryPayment")]
        //[HttpGet]
        //public RetryPaymentResponse RetryPayment(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

        //    RetryPaymentResponse returnParam = new RetryPaymentResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (PaymentManagementOperation opration = new PaymentManagementOperation())
        //            {
        //                returnParam = opration.RetryPayment(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "RetryPayment");
        //               // return returnParam;
        //            }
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

        //        if (returnParam.Response.Code == 8)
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
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-551, "Customer Not Allowed To Subscribe Service.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("SubmitFamilyTransOnlinePayment")]
        [HttpPost]
        public SubmitFamilyTransactionOnlinePaymentResult SubmitFamilyTransOnlinePayment(string CVV, string process)
        {
            var param = new Dictionary<string, object>();
            param.Add("CVV", CVV);
            param.Add("process", process);
            var outParam = new Dictionary<string, object>();

            Core.General.ResponseResult returnParam = new ResponseResult();

            SubmitFamilyTransactionOnlinePaymentResult boolResult = new SubmitFamilyTransactionOnlinePaymentResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {
                        boolResult = subscribePlansOperation.SubmitFamilyTransactionOnlinePayment(CVV, process);/*new SubmitFamilyTransactionOnlinePaymentResult { Response = new ResponseResult { Code = 8, IsSuccess = true, SuccessMessage = "Success" }, PayLoad = new PayLoad { }, PaymentMethod = new List<PaymentMethod>(), };*/
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubmitFamilyTransOnlinePayment");
                        boolResult.Response.Code = 8;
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
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-426, "The Credit Card Is Not Eligibile..")]
        [APIResponse(-4020, "Unknown Error.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-551, "Customer Not Allowed To Subscribe Service.")]
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("SubmitFamilyTransApplePay")]
        [HttpPost]
        public ConfirmOnlinePaymentTransactionResult SubmitFamilyTransApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string process)
        {
            var param = new Dictionary<string, object>();

            param.Add("process", process);
            param.Add("apple_data", apple_data);
            param.Add("apple_signature", apple_signature);
            param.Add("apple_transactionId", apple_transactionId);
            param.Add("apple_ephemeralPublicKey", apple_ephemeralPublicKey);
            param.Add("apple_publicKeyHash", apple_publicKeyHash);
            param.Add("apple_displayName", apple_displayName);
            param.Add("apple_network", apple_network);
            param.Add("apple_type", apple_type);
            param.Add("Apple_ApplicationData", Apple_ApplicationData);
            var outParam = new Dictionary<string, object>();

            //Core.General.ResponseResult returnParam = new ResponseResult();

            ConfirmOnlinePaymentTransactionResult returnParam = new ConfirmOnlinePaymentTransactionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {
                        returnParam = subscribePlansOperation.SubmitFamilyTransApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, process);/*new SubmitFamilyTransactionOnlinePaymentResult { Response = new ResponseResult { Code = 8, IsSuccess = true, SuccessMessage = "Success" }, PayLoad = new PayLoad { }, PaymentMethod = new List<PaymentMethod>(), };*/
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SubmitFamilyTransApplePay");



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
                    if (returnParam.Response.Code > 0)
                    {
                        faildresponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    }
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

    }
}
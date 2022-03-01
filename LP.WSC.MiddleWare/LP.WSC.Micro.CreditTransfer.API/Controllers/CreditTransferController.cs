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
using LP.WSC.Micro.DataContract.CreditTransfer;
using LP.WSC.Core.SessionsManagement;
namespace LP.WSC.Micro.CreditTransfer.API.Controllers
{
    [RoutePrefix("")]
    public class CreditTransferController : ApiControllerMaster
    {
        /// <summary>
        /// Validate the credit transfer initial inputs, and send OTP to the customer
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Verification")]
        [HttpPost]
        #region API Validation MSG
        [APIResponse(575, "Transfer to is not a VM customer")]
        [APIResponse(576, "Amount to be transfered is greated than wallet")]
        [APIResponse(577, "Amount is not allowed")]
        [APIResponse(578, "Invalid sender subscription number status")]
        [APIResponse(-4, "InValid Phone Number.")]
        [APIResponse(-7066, "Invalid Source Phone Number.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")] 
        #endregion
        public VerificationResult Verification(CreditTransferOTPRequest request)
        {
            var param = new Dictionary<string, object>();
            param.Add("amount", request.Amount);
            param.Add("transferTo", request.TransferTo);
            var outParam = new Dictionary<string, object>();

            VerificationResult boolResult = new VerificationResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (CreditTransferOperation creditTransferOperation = new CreditTransferOperation())
                    {
                        boolResult = creditTransferOperation.Verification(request);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Verification");
                        //boolResult.Response.Code = 8;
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
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }
            }
        }

        /// <summary>
        /// Validate the credit transfer params without sending OTP. Its input is optional, so the passed values would be validated.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[Route("Validate")]
        //[HttpPost]
        //[APIResponse(575, "Transfer to is not a VM customer")]
        //[APIResponse(576, "Amount to be transfered is greated than wallet")]
        //[APIResponse(577, "Amount is not allowed")]
        //public ValidatenResult Validate(CreditTransferOTPRequest request)

        //{
        //    var param = new Dictionary<string, object>();
        //    param.Add("amount", request.Amount);
        //    param.Add("transferTo", request.TransferTo);
        //    var outParam = new Dictionary<string, object>();
        //    ValidatenResult boolResult = new ValidatenResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => boolResult))
        //    {
        //        try
        //        {
        //            using (CreditTransferOperation creditTransferOperation = new CreditTransferOperation())
        //            {
        //                boolResult = creditTransferOperation.Validate(request);
        //                outParam.Add("boolResult", boolResult);
        //                audit.NotifyOutputParameters(outParam, "", "Validate");
        //                boolResult.Response.Code = 8;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = boolResult.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = boolResult.Response.Code;
        //            faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = boolResult.Response.Code;
        //            faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = boolResult.Response.Code;
        //            faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }
        //        if (boolResult.Response.Code == 8)
        //            return SendResponse(boolResult, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = boolResult.Response.Code;
        //            faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return boolResult;
        //        }
        //    }
        //}
        ///// <summary>
        ///// Complete the credit transfer operation. It uses the same input of the verification with addtional OTP
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        ///
        [Route("Transfer")]
        [HttpPost]
        #region API VAlidation MSG
        [APIResponse(575, "Transfer to is not a VM customer")]
        [APIResponse(576, "Amount to be transfered is greated than wallet")]
        [APIResponse(577, "Amount is not allowed")]
        [APIResponse(7076, "Verification code has been expired.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")] 
        #endregion
        public TransferResult Transfer(CreditTransferRequest request)
        {
            var param = new Dictionary<string, object>();
            param.Add("amount", request.Amount);
            param.Add("transferTo", request.TransferTo);
            param.Add("verificatinCode", request.VerificationCode);
            var outParam = new Dictionary<string, object>();
            TransferResult boolResult = new TransferResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (CreditTransferOperation TransferOperation = new CreditTransferOperation())
                    {
                        boolResult = TransferOperation.Transfer(request);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Transfer");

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
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }
            }
        }
    }
}
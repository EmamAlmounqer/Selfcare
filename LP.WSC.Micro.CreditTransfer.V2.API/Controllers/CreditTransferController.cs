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
using LP.WSC.Micro.DataContract.CreditTransfer.V2;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.CreditTransfer;
namespace LP.WSC.Micro.CreditTransfer.V2.API.Controllers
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
        [APIResponse(575, "Transfer to is not a VM customer")]
        [APIResponse(576, "Amount to be transfered is greated than wallet")]
        [APIResponse(577, "Amount is not allowed")]
        [APIResponse(578, "Invalid sender subscription number status")]
        [APIResponse(-4, "InValid Phone Number.")]
        [APIResponse(-7066, "Invalid Source Phone Number.")]
        [APIResponse(-7247, "You can not transfer credit to yourself.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")]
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
        [Route("Transfer")]
        [HttpPost]
        [APIResponse(575, "Transfer to is not a VM customer")]
        [APIResponse(576, "Amount to be transfered is greated than wallet")]
        [APIResponse(577, "Amount is not allowed")]
        [APIResponse(7076, "Verification code has been expired.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")]
        [APIResponse(-7066, "Invalid Source Phone Number.")]
        [APIResponse(-27, "Please call login first.")]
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
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError
                        ].Result;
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

        [APIResponse(-27, "Please call login first.")]
        [HttpGet]
        [Route("InternatiolDenominations")]
        public InternatiolDenominationsResponse GetInternatiolDenominations(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();

            InternatiolDenominationsResponse getInternatiolDenominations = new InternatiolDenominationsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getInternatiolDenominations))
            {
                try
                {
                    using (CreditTransferOperation creditTransferOperation = new CreditTransferOperation())
                    {
                        getInternatiolDenominations = creditTransferOperation.GetInternatiolDenominations(MSISDN);
                        outParam.Add("getInternatiolDenominations", getInternatiolDenominations);
                        audit.NotifyOutputParameters(outParam, "", "InternatiolDenominations");
                      
                    }




                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getInternatiolDenominations.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getInternatiolDenominations.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getInternatiolDenominations.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getInternatiolDenominations.Response.Code;
                    faildresponse.ErrorMessage = getInternatiolDenominations.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getInternatiolDenominations.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getInternatiolDenominations.Response.Code;
                    faildresponse.ErrorMessage = getInternatiolDenominations.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getInternatiolDenominations.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getInternatiolDenominations.Response.Code;
                    faildresponse.ErrorMessage = getInternatiolDenominations.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getInternatiolDenominations.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (getInternatiolDenominations.Response.Code == 8)
                    return SendResponse(getInternatiolDenominations, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getInternatiolDenominations.Response.Code;
                    faildresponse.ErrorMessage = getInternatiolDenominations.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getInternatiolDenominations;
                }
            }

        }


        [APIResponse(-7066, "Invalid Source Phone Number.")]
        [APIResponse(-575, "Transfer to is not a VM customer.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")]
        [APIResponse(-27, "Please call login first.")]
        [HttpPost]
        [Route("RequestOTPForInternational")]
        public requestOTPForInternational requestOTPForInternational(string senderMSISDN, string destinationMSISDN, int destinationAmount, double localTransferValue)
        {
            var param = new Dictionary<string, object>();
            param.Add("senderMSISDN", senderMSISDN);
            param.Add("destinationMSISDN", destinationMSISDN);
            param.Add("destinationAmount", destinationAmount);
            param.Add("localTransferValue", localTransferValue);
            var outParam = new Dictionary<string, object>();

            requestOTPForInternational boolResult = new requestOTPForInternational();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (CreditTransferOperation creditTransferOperation = new CreditTransferOperation())
                    {
                        boolResult = creditTransferOperation.requestOTPForInternational(senderMSISDN, destinationMSISDN, destinationAmount, localTransferValue);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "RequestOTPForInternational");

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

        [APIResponse(-7066, "Invalid Source Phone Number.")]
        [APIResponse(-575, "Transfer to is not a VM customer.")]
        [APIResponse(-7181, "only 50% of your Credit can be transferred to other number.")]
        [APIResponse(-7076, "Verification code has been expired.")]
        [APIResponse(-27, "Please call login first.")]
        [HttpPost]
        [Route("SubmitInternatiolDenomination")]
        public submitInternatiolDenomination submitInternatiolDenomination(string senderMSISDN, string destinationMSISDN, int destinationAmount, double localTransferValue, string OTP)
        {
            var param = new Dictionary<string, object>();
            param.Add("senderMSISDN", senderMSISDN);
            param.Add("destinationMSISDN", destinationMSISDN);
            param.Add("destinationAmount", destinationAmount);
            param.Add("localTransferValue", localTransferValue);
            param.Add("OTP", OTP);
            var outParam = new Dictionary<string, object>();

            submitInternatiolDenomination boolResult = new submitInternatiolDenomination();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (CreditTransferOperation creditTransferOperation = new CreditTransferOperation())
                    {
                         boolResult = creditTransferOperation.submitInternatiolDenomination(senderMSISDN,destinationMSISDN,destinationAmount,localTransferValue , OTP);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubmitInternatiolDenomination");
                      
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







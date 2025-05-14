using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Deactivation;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.Deactivation.API.v2.Controllers
{
    public class DeactivationController : ApiControllerMaster
    {
       
        #region API Response
        [APIResponse(-7043, "Invalid input_value.")]
        [APIResponse(-7118, "Invalid OTP.")]
        [APIResponse(-7076, "Verification code has been expired.")]
        [APIResponse(-8002, "Invalid MSISDN.")]
        [APIResponse(-7272, "Port In Process Not Completed.")]
        [APIResponse(-7273, "Not Valid Subscription Type For Termination.")]
        [APIResponse(-7135, "Not Valid In Nobill.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-29, "General error.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Confirm")]
        [HttpPost]
        public ConfirmResponseV2 Confirm(string MSISDN, string OTP, string ReasonId,string IBAN,string ContactNumber, string PrimaryNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "OTP", OTP }, { "ReasonId", ReasonId },{ "IBAN", IBAN },{ "ContactNumber", ContactNumber },{ "PrimaryNumber" , PrimaryNumber } };

            ConfirmResponseV2 returnParam = new ConfirmResponseV2();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DeactivationOperation oDeactivationOperation = new DeactivationOperation())
                    {
                        returnParam = oDeactivationOperation.Confirm(MSISDN, OTP, ReasonId, IBAN, ContactNumber, PrimaryNumber);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DeactivationConfirm");
                        //returnParam.Response.Code = 8;
                        //returnParam.Response.IsSuccess = true;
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

       
    }
}

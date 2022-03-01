using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.CommitReservation.API.Controllers
{
    [RoutePrefix("")]
    public class CommitReservationController : ApiControllerMaster
    {
        /// <summary>
        /// to commit reservation 
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-2004, "This number is no longer available.")]
        [APIResponse(-2009, "This Number is not reserved.")]
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-10001, "Payment Error.")]
        [APIResponse(-10002, "Payment Pending.")]
        [APIResponse(-2003, "you reached the max of Booked Numbers For This Email.")]
        [APIResponse(-10003, "Payment Under Processing.")]
        [APIResponse(-2024, "Please enter alias.")]
        [APIResponse(-2025, "Please enter payment type.")]
        [APIResponse(-2023, "This reservation already committed but waiting payment.")]
        [APIResponse(-2026, "Please enter correct payment type.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("commitReservation")]
        [HttpPost]
        public CommitResult commitReservation(string bookingCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode } };
            CommitResult returnParam = new CommitResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CommitReservationOperation opration = new CommitReservationOperation())
                    {
                        returnParam = opration.commitReservation(bookingCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "commitReservation");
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
        /// <summary>
        /// commit reservation for MNP number
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <param name="externalNumber">number to Port In</param>
        /// <param name="Operator">the operator for external number</param>
        /// <returns></returns>
         #region API Validation MSG
        [APIResponse(-2009, "This Number is not reserved.")]
        [APIResponse(-2007, "This reservation already commited.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-2042, "the Booking code and external Number does not have same reference.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("commitReservationForMNP")]
        [HttpGet]
        public CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode }, { "externalNumber", externalNumber }, { "Operator", Operator } };
            CommitResult returnParam = new CommitResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CommitReservationOperation opration = new CommitReservationOperation())
                    {
                        returnParam = opration.commitReservationForMNP(bookingCode, externalNumber, Operator);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "commitReservationForMNP");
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
    }
}


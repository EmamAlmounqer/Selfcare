using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;

using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.ReserveNumbers.API.Controllers
{
    [RoutePrefix("")]
    public class ReserveNumbersController : ApiControllerMaster
    {
        /// <summary>
        /// initial reservation for phone number
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <param name="lang">language</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-2001, "Illegal Format For Phone Number.")]
        [APIResponse(-2002, "Phone Number Already Reserved.")]
        [APIResponse(-2015, "Phone Number Already Reserved But Not Commitd.")]
        [APIResponse(-2004, "This number is no longer available.")]
        [APIResponse(-2014, "Vanity Level Is Not Supported.")]
        [APIResponse(-2016, "you have pending reservations.")]
        [APIResponse(-3, "Not registered in WSC.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-2003, "you reached the max of Booked Numbers For This Email.")]
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-557, "the vanity number is not match with the paid plan.")]
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-1000, "Unknown error.")]
        #endregion
        [HttpPost]
        [Route("Reservation")]
        public ReservationResponse Reservation(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            ReservationResponse returnParam = new ReservationResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {
                        returnParam = opration.Reservation(MSISDN, "en");
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Reservation");
                        //   // return returnParam;
                        ////   var statusCode = returnParam == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //   return SendResponse(returnParam, HttpStatusCode.OK);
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
        /// initial reservation for random number for MNp
        /// </summary>
        /// <param name="externalNumber">number to Port In</param>
        /// <param name="operatorId">the operator for external number</param>
        /// <param name="lang">language</param>
        /// <returns></returns>
        /// 
        /// 
        #region API Validation MSG
        [APIResponse(-2040, "You already have initial number to MNP.")]
        [APIResponse(-3, "Not registered in WSC.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-405, "The external number already reserved.")]
        [APIResponse(-409, "Invalid length for external number.")]
        [APIResponse(-180, "FAILED.")]
        [APIResponse(-1000, "Unknown error.")]
        #endregion
        [HttpGet]
        [Route("ReserveRandomForMNP")]
        public ReservationRandomResponse ReserveRandomForMNP(string externalNumber, int operatorId, string lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "externalNumber", externalNumber }, { "operatorId", operatorId } };
            ReservationRandomResponse returnParam = new ReservationRandomResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {

                        returnParam = opration.ReserveRandomForMNP(externalNumber, operatorId, lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReserveRandomForMNP");
                        //return returnParam;
                        //   var statusCode = returnParam == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        return SendResponse(returnParam, HttpStatusCode.OK);
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;

                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }
        /// <summary>
        /// to extend the reservation period
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <param name="ExtendDays">number of days to extend</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-180, "FAILED.")]
        #endregion
        [HttpGet]
        [Route("ExtendReservations")]
        public booleanResult ExtendReservations(string MSISDN, int ExtendDays)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            param.Add("ExtendDays", ExtendDays);
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {
                        return opration.ExtendReservations(MSISDN, ExtendDays);
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;

                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }
        ///// <summary>
        /// to reserve random number 
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-2001, "Illegal Format For Phone Number.")]
        [APIResponse(-2002, "Phone Number Already Reserved.")]
        [APIResponse(-2015, "Phone Number Already Reserved But Not Commitd.")]
        [APIResponse(-2004, "This number is no longer available.")]
        [APIResponse(-2014, "Vanity Level Is Not Supported.")]
        [APIResponse(-2016, "you have pending reservations.")]
        [APIResponse(-3, "Not registered in WSC.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-2003, "you reached the max of Booked Numbers For This Email.")]
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-180, "FAILED.")]
        [APIResponse(-1000, "Unknown error.")]
        #endregion
        [HttpPost]
        [Route("Random")]
        public ReservationRandomDetailsResponse ReserveRandom()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            ReservationRandomDetailsResponse returnParam = new ReservationRandomDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {

                        returnParam = opration.ReservRandomNumber();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReservRandomNumber");
                        //// return returnParam;

                        // //  var statusCode = returnParam. == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        // return SendResponse(returnParam, HttpStatusCode.OK);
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
        [APIResponse(-5003, "Phone Number not found.")]
        #endregion
        [HttpPost]
        [Route("RandomConfirmation")]
        public booleanResult RandomConfirmation()
        {
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            var param = new Dictionary<string, object> { { "SeesionID", SessionId } };
            WebAPIResponse faildresponse;
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {
                        returnParam = opration.RandomConfirmation();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RandomConfirmation");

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


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetBookedNumbers;

using System.ServiceModel;
using VMSA.Common.AuditLog;


namespace LP.WSC.Micro.NBO.GetBookedNumbers.API.Controllers
{
    [RoutePrefix("")]
    public class GetBookedNumbersController : ApiControllerMaster
    {

        /// <summary>
        /// to get committed reservation for specific user
        /// </summary>
        /// <returns></returns>
        [Route("GetUserCommitedBookingNumbers")]
        [HttpGet]
        public CommitedBookingNumbersResponse GetUserCommitedBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            CommitedBookingNumbersResponse returnParam = new CommitedBookingNumbersResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                        returnParam = opration.GetUserCommitedBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserCommitedBookingNumbers");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;

                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// to get initial reservation for specific user
        /// </summary>
        /// <returns></returns>
        [Route("GetUserInitialBookingNumbers")]
        [HttpGet]
        public InitialBookingNumbersResponse GetUserInitialBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            InitialBookingNumbersResponse returnParam = new InitialBookingNumbersResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                        returnParam = opration.GetUserInitialBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserInitialBookingNumbers");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;

                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// to get the number reserved for MNP process
        /// </summary>
        /// <returns></returns>
        [Route("GetRandomNumberForMNP")]
        [HttpGet]
        public GetRandomNumberDetailsResponse GetRandomNumberForMNP()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            GetRandomNumberDetailsResponse returnParam = new GetRandomNumberDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                        returnParam = opration.GetRandomNumberForMNP();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRandomNumberForMNP");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// to check if the user has any committed number
        /// </summary>
        /// <returns></returns>
        [Route("IsUserCommitedBookingNumbers")]
        [HttpGet]
        public IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            IsUserCommitedBookingNumbers returnParam = new IsUserCommitedBookingNumbers();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                        returnParam = opration.IsUserCommitedBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "IsUserCommitedBookingNumbers");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// to get all reserved number for specific user using the type 
        /// </summary>
        /// <param name="reservationTypes">type of reservation</param>
        /// <returns></returns>
         [Route("MyNumber")]
         [HttpGet]
        public GetMyNumbersResponse MyNumber([FromUri]string reservationTypes)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            GetMyNumbersResponse returnParam = new GetMyNumbersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                        returnParam = opration.GetMyNumbers(reservationTypes);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetMyNumbers");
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

using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Cart;
using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Family.Cart.V3.Controllers
{
    public class CartController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("Summary")]
        [HttpGet]
        public CartSummary Summary(string UIProcess)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            CartSummary returnParam = new CartSummary();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CartOperation opration = new CartOperation())
                    {
                        returnParam = opration.Summary(UIProcess);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CartSummary");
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
        [APIResponse(-2036, "There no booked number for this user.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [HttpGet]
        [Route("PendingReservation")]
        public List<FamilyBookedNumber> FamilyPendingReservation(string process)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "process", process } };
            List<FamilyBookedNumber> returnParam = new List<FamilyBookedNumber>();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                ResponseResult ListResult = new ResponseResult();

                try
                {
                    using (CartOperation opration = new CartOperation())
                    {
                        // ResponseResult ListResult = new ResponseResult();
                        returnParam = opration.FamilyPendingReservation(process, out ListResult);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "FamilyPendingReservation");
                        //   // return returnParam;
                        ////   var statusCode = returnParam == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //   return SendResponse(returnParam, HttpStatusCode.OK);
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
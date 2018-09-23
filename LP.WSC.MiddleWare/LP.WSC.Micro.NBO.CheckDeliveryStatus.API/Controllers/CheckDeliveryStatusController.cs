using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.NBO.CheckDeliveryStatus.API.Controllers
{
    [RoutePrefix("")]
    public class CheckDeliveryStatusController : ApiControllerMaster
    {
        /// <summary>
        /// to check delivery status
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="regId">registration Id</param>
        [Route("Check")]
        [HttpPost]
        public CheckStatusResponse CheckStatus(string deliverybookingID, string regId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliverybookingID", deliverybookingID }, { "regId", regId } };
            WebAPIResponse faildresponse;
            CheckStatusResponse returnParam = new CheckStatusResponse();
            try
            {
                CheckDeliveryStatusOpreation opration = new CheckDeliveryStatusOpreation();
                //   returnParam = opration.CheckStatus(deliverybookingID, regId);
                return SendResponse(returnParam, HttpStatusCode.OK);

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

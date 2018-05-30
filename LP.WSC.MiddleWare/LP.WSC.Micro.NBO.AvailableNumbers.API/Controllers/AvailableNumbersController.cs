using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using VMSA.Common.AuditLog;
using System.ServiceModel;
using LP.WSC.Core.SessionsManagement;


namespace LP.WSC.Micro.NBO.AvailableNumbers.API.Controllers
{
    [RoutePrefix("AvailableNumbers")]
    public class AvailableNumbersController : ApiControllerMaster
    {
        [HttpGet]
        public AvailableNumbersWithVanityLevelResponse GetAvailableNumbers([FromUri]int pageSize, [FromUri] string vanityLevelIDs)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("pageSize", pageSize);
            AvailableNumbersWithVanityLevelResponse returnParam = new AvailableNumbersWithVanityLevelResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AvailableNumbersOperation opration = new AvailableNumbersOperation())
                    {

                        returnParam = opration.GetAvailableNumbers(pageSize, vanityLevelIDs);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAvailableNumbers");
                        //return returnParam;
                        var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        return SendResponse(returnParam, statusCode);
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
    }
}

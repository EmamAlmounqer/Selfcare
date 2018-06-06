using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetUserProfile;
using System.ServiceModel;
using VMSA.Common.AuditLog;
namespace LP.WSC.Micro.GetUserProfile.API.Controllers
{
    [CustomInspectorBehavior]
    [RoutePrefix("GetUserProfile")]
    public class GetUserProfileController : ApiControllerMaster
    {
        /// <summary>
        /// to get user information
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserProfile")]
        public LoginData GetUserProfile()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            LoginData returnParam = new LoginData();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUserProfileOperation opration = new GetUserProfileOperation())
                    {
                        returnParam = opration.GetUserProfile();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserProfile");
                        // return returnParam;
                        //coomen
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
        /// to get user flow status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetFlowStatus")]
        public GetFlowStatusResponse GetFlowStatus()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();


            GetFlowStatusResponse returnParam = new GetFlowStatusResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUserProfileOperation opration = new GetUserProfileOperation())
                    {

                        returnParam = opration.GetFlowStatus();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetFlowStatus");
                        // return returnParam;
                       // var statusCode = returnParam.FlowStatusFlages == null || !returnParam.FlowStatusFlages.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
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

    }
}

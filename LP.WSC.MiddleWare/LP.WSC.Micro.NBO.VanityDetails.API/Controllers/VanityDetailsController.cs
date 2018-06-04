using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using System.ServiceModel;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.VanityDetails;

namespace LP.WSC.Micro.NBO.VanityDetails.API.Controllers
{
    [RoutePrefix("VanityDetails")]
    public class VanityDetailsController : ApiControllerMaster
    {
        #region Public Methods

        [HttpGet]
        public VanityDetailsResponse GetVanityDetails()
        {
            VanityDetailsResponse returnParam = new VanityDetailsResponse();
            VanityPlansDetails vanityPlans = new VanityPlansDetails();

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (VanityDetailsOperation opration = new VanityDetailsOperation())
                    {
                        returnParam = opration.GetVanityDetails();
                        outParam.Add("returnParam", returnParam);
                        // audit.NotifyOutputParameters(outParam, "", "GetVanityDetails");
                        var statusCode = returnParam.VanityDetailsDataContracts == null || !returnParam.VanityDetailsDataContracts.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        return SendResponse(returnParam, statusCode);
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }

            }

        }

        #endregion Public Methods

    }

}
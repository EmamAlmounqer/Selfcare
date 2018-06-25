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
    [RoutePrefix("")]
    public class VanityDetailsController : ApiControllerMaster
    {
        #region Public Methods
        [Route("VanityDetails")]
        [HttpGet]
        public VanityDetailsResponse VanityDetails()
        {
            VanityDetailsResponse returnParam = new VanityDetailsResponse();
            VanityPlansDetails vanityPlans = new VanityPlansDetails();

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            WebAPIResponse faildresponse;
            //using (Audit audit = new Audit(param, () => returnParam))
            //{
            try
            {
                using (VanityDetailsOperation opration = new VanityDetailsOperation())
                {
                    returnParam = opration.GetVanityDetails();
                    outParam.Add("returnParam", returnParam);
                    // audit.NotifyOutputParameters(outParam, "", "GetVanityDetails");
                    //var statusCode = returnParam.VanityDetailsDataContracts == null || !returnParam.VanityDetailsDataContracts.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                    //return SendResponse(returnParam, statusCode);
                }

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

            //}

        }

        #endregion Public Methods

    }

}
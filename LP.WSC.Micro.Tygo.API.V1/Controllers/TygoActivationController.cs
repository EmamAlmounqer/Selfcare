using LP.Core.Utilities.CheckEligibility;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using Audit = LP.WSC.Micro.Tygo.API.V1.Auditing.Audit;

namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{

    /// <summary>
    /// Activation controller for Tygo orders
    /// Note: Activation targets specific TygoOrders record (per booking)
    /// Each order has its own ESimDetails record, so activation does not affect other connections
    /// This supports multiple bookings per Registration (family account)
    /// </summary>
    [RoutePrefix("api/Activation")]
    public class TygoActivationController : ApiController
    {

        [HttpPost]
        [Route("NafathLogin")]
        public IHttpActionResult NafathLogin([FromBody] NafathLoginRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "nationality_id_number", request.nationality_id_number }, { "service", request.service } };
            NafathLoginResponse returnParam = new NafathLoginResponse();
            WebAPIResponse failedresponse;

            var iqamaOrSaudi = IdentifyIqamaOrSaudiId.IdentifyIdTypeFromIdNumber(request.nationality_id_number, "U"); //"U" means unknown, so user is neither Saudi national snor Iqama holder

            if (iqamaOrSaudi != "S" && iqamaOrSaudi != "I")
            {
                returnParam.Response = (new ValidationMsg())[ResponseCode.CustomerNotSaudiOrIqmaHolder].Result;
                failedresponse = new WebAPIResponse
                {
                    ErrorCode = returnParam.Response.Code,
                    ErrorMessage = returnParam.Response.ErrorMessage,
                };
                return Content(HttpStatusCode.Unauthorized, failedresponse);
            }

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNafathOperation opration = new TygoNafathOperation())
                    {
                        returnParam = opration.NafathLogin(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.NafathLogin");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    failedresponse = new WebAPIResponse();
                    failedresponse.ErrorCode = returnParam.Response.Code;
                    failedresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, failedresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);

                else
                {
                    failedresponse = new WebAPIResponse();
                    failedresponse.ErrorCode = returnParam.Response.Code;
                    failedresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, failedresponse);
                }

            }
        }
    }
}

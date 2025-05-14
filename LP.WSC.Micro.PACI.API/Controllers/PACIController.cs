using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.PACI;
using LP.WSC.Micro.PACI.API;
using System.Web.Http.Description;
using Newtonsoft.Json;

namespace LP.WSC.Micro.PACI.Controllers
{
    [RoutePrefix("")]
    public class PACIController : ApiControllerMaster
    {

        [Route("CheckAndSubmitPACI")]
        [HttpGet]
        public CheckAndSubmitPACIResponse CheckAndSubmitPACI(string CivilID, bool IsUpdate = false)
        {
            var param = new Dictionary<string, object>();
            param.Add("CivilID", CivilID);
            param.Add("IsUpdate", IsUpdate);


            var outParam = new Dictionary<string, object>();
            CheckAndSubmitPACIResponse returnParam = new CheckAndSubmitPACIResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PACIOperation PACIOperation = new PACIOperation())
                    {
                        returnParam = PACIOperation.CheckAndSubmitPACI(CivilID, IsUpdate);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckAndSubmitPACI");
                    }

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "CheckAndSubmitPACI");

                    //returnParam.HasPACI = true;

                    //returnParam.Response.Code = 8;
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        [Route("StatusPACI")]
        [HttpGet]
        public StatusPACIResponse StatusPACI()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            StatusPACIResponse returnParam = new StatusPACIResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PACIOperation PACIOperation = new PACIOperation())
                    {
                        returnParam = PACIOperation.StatusPACI();

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "StatusPACI");
                    }

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "StatusPACI");

                    //returnParam.Status = (int)PACIStatus.Activated;

                    //returnParam.Response.Code = 8;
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        [Route("ClientCallBackPACI")]
        [HttpPost]
        public bool ClientCallBackPACI([FromUri] int Id, [FromBody] InitiateAuthRequestPNResponseCallBack request)
        {
            var param = new Dictionary<string, object>();
            param.Add("Id", Id);
            param.Add("request", JsonConvert.SerializeObject(request));

            var outParam = new Dictionary<string, object>();
            StatusPACIResponse returnParam = new StatusPACIResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PACIOperation PACIOperation = new PACIOperation())
                    {

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ClientCallBackPACI");

                        
                        return PACIOperation.ClientCallBackPACI(Id, request);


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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                return false;
                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }


        [Route("CheckExpiryDate")]
        [HttpGet]
        public CheckExpiryDateResponse CheckExpiryDate()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            CheckExpiryDateResponse returnParam = new CheckExpiryDateResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PACIOperation PACIOperation = new PACIOperation())
                    {
                        returnParam = PACIOperation.CheckExpiryDate();

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckExpiryDate");
                    }

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "StatusPACI");

                    //returnParam.Status = (int)PACIStatus.Activated;

                    //returnParam.Response.Code = 8;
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        //[HttpPost]
        //[ResponseType(typeof(bool))]
        //[Route("ClientCallBackPACI2")]
        //public IHttpActionResult PACICallback2([FromUri] string Id, [FromBody] dynamic request)
        //{
        //    try
        //    {
        //        LP.WSC.Core.Logs.Logs.Information("Test" + Id, "PACICallback", null);

        //        bool returnParam = false;
        //        var param = new Dictionary<string, object>();
        //        param.Add("Id", Id);
        //        param.Add("request", request);
        //        var outParam = new Dictionary<string, object>();
        //        outParam.Add("test", "testtttt");

        //        using (Audit audit = new Audit(param, () => returnParam))
        //        {
        //            audit.NotifyOutputParameters(outParam, "", "ClientCallBackPACI");
        //        }

        //        return Ok(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        LP.WSC.Core.Logs.Logs.Information("Error" + Id, "PACICallback", null);
        //        return Ok(true);
        //    }
        //}
    }
}

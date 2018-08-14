using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Extras;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Extras.Controllers
{
    [RoutePrefix("")]
    public class ExtrasController : ApiControllerMaster
    {
        [Route("List")]
        [HttpGet]
        public ListResult List()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ListResult boolResult = new ListResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation List = new ExtrasOperation())
                    {

                        //returnParam.Response = CreditTransferOperation.Verification(request.Amount, request.TransferTo);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "List");
                        boolResult.Response.Code = 8;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }


            }

        }

        [Route("Selection")]
        [HttpPost]
        public SelectionResult Selection()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            SelectionResult boolResult = new SelectionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Selection = new ExtrasOperation())
                    {

                        //returnParam.Response = CreditTransferOperation.Verification(request.Amount, request.TransferTo);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Selection");
                        boolResult.Response.Code = 8;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }


            }

        }

        [Route("Summary")]
        [HttpGet]
        public SummaryResult Summary()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            SummaryResult boolResult = new SummaryResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Summary = new ExtrasOperation())
                    {

                        //returnParam.Response = CreditTransferOperation.Verification(request.Amount, request.TransferTo);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Summary");
                        boolResult.Response.Code = 8;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }


            }

        }


        [Route("Payment")]
        [HttpPost]
        public PaymentResult Payment()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            PaymentResult boolResult = new PaymentResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation List = new ExtrasOperation())
                    {

                        //returnParam.Response = CreditTransferOperation.Verification(request.Amount, request.TransferTo);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Payment");
                        boolResult.Response.Code = 8;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (boolResult.Response.Code == 8)
                    return SendResponse(boolResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = boolResult.Response.Code;
                    faildresponse.ErrorMessage = boolResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return boolResult;
                }


            }

        }
    }
}

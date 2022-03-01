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
using System.Configuration;

namespace LP.WSC.Micro.Extras.Controllers
{
    [RoutePrefix("")]
    public class ExtrasController : ApiControllerMaster
    {
        //private bool ReturnEmptyRespons = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ReturnEmptyRespons"));
        /// <summary>
        /// Get list of available extra lookup.
        /// </summary>
        /// <returns></returns>
        /// 
          #region API Validation MSG
             #endregion
        [Route("List")]
        [HttpGet]
        public ListResult ListExtras()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId } };
            ListResult listResult = new ListResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => listResult))
            {
                try
                {
                    using (ExtrasOperation List = new ExtrasOperation())
                    {

                        listResult = ExtrasOperation.List();
                        outParam.Add("listResult", listResult);
                        audit.NotifyOutputParameters(outParam, "", "List");
                        //listResult.Response.Code = 8;
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    listResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = listResult.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    listResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = listResult.Response.Code;
                    faildresponse.ErrorMessage = listResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    listResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = listResult.Response.Code;
                    faildresponse.ErrorMessage = listResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    listResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = listResult.Response.Code;
                    faildresponse.ErrorMessage = listResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    listResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (listResult.Response.Code == 8)
                    return SendResponse(listResult, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = listResult.Response.Code;
                    faildresponse.ErrorMessage = listResult.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return listResult;
                }


            }

        }

        /// <summary>
        /// Save the customer selected extras
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-7111, "This Type Of Extras Already Paid.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Selection")]
        [HttpPost]
        [APIResponse(400, "Bad request")]
        public SelectionResult SaveSelection(SelectionRequest request)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId },{ "request", request } };
            SelectionResult boolResult = new SelectionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Selection = new ExtrasOperation())
                    {

                        {
                            boolResult = ExtrasOperation.SetSelection(request);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "Selection");
                        }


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
        /// <summary>
        /// Get the selected customer extras
        /// </summary>
        /// <returns></returns>
        [Route("Selection")]
        [HttpGet]
        public SelectionResult GetSelection()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            SelectionResult boolResult = new SelectionResult();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId } };
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Selection = new ExtrasOperation())
                    {


                        {
                            boolResult = ExtrasOperation.GetSelection();
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "Selection");
                            boolResult.Response.Code = 8;
                        }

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


        /// <summary>
        /// Get the summary of the customer selected extras, including payment details
        /// </summary>
        /// <returns></returns>
        /// 
          #region API Validation MSG
        [APIResponse(-579, "No selected extras")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Summary")]
        [HttpGet]
        public SummaryResult Summary()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            //string Email = HttpClientContext.Get("Email");
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId } };
            SummaryResult boolResult = new SummaryResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Summary = new ExtrasOperation())
                    {


                        {
                            boolResult = ExtrasOperation.Summary();
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "Summary");
                        }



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

        /// <summary>
        /// Submit the payment of the selected extras. Payment would be 3D Secure.
        /// </summary>
        /// <returns></returns>
        #region API Validation MSG
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-10012, "Payment declined.")]
        [APIResponse(-7011, "INSUFFICIENT FUNDS.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-7060, "Please update your Email to complete process.")]
        [APIResponse(-7180, "Invalid amount.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-369, "Charge Activity Blocked.")]
        [APIResponse(-4020, "Unknown Error.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-10015, "Pending Payments.")]
        [APIResponse(-556, "Customer reached the Maximum Allowed Wallet Amount.")]
        [APIResponse(-579, "No selected extras.")]
        [APIResponse(-180, "FAILED.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Payment")]
        [HttpPost]
        public PaymentResult Payment(string cvv)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId } };
            PaymentResult boolResult = new PaymentResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation List = new ExtrasOperation())
                    {

                        {
                            boolResult = ExtrasOperation.Payment(cvv);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "Payment");
                        }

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

                if (boolResult.Response.IsSuccess)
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

        #region API Validation MSG
        [APIResponse(-7111, "This Type Of Extras Already Paid.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Delete")]
        [HttpPost]
        [APIResponse(400, "Bad request")]
        public SelectionResult Delete(SelectionRequest request)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "request", request } };
            SelectionResult boolResult = new SelectionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ExtrasOperation Selection = new ExtrasOperation())
                    {

                        {
                            boolResult = ExtrasOperation.Delete(request);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "DeleteExtra");
                        }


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

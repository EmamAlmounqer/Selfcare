using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;

using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;
using System.Configuration;
using LP.WSC.Micro.FamilyExtras.DataContract;

namespace LP.WSC.Micro.FamilyExtras.Controllers
{
    [RoutePrefix("")]
    public class FamilyExtrasController : ApiControllerMaster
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
        public ListResult ListExtras(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "MSISDN", MSISDN } };
            ListResult listResult = new ListResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => listResult))
            {
                try
                {
                    using (FamilyExtrasOperation List = new FamilyExtrasOperation())
                    {

                        listResult = FamilyExtrasOperation.List();
                        outParam.Add("listResult", listResult);
                        audit.NotifyOutputParameters(outParam, "", "FamilyListExtras");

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
        public FamilySelectionResult SaveSelection(string MSISDN, FamilySelectionRequest request)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "request", request }, { "MSISDN", MSISDN } };
            FamilySelectionResult boolResult = new FamilySelectionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (FamilyExtrasOperation Selection = new FamilyExtrasOperation())
                    {
                        {
                            boolResult = FamilyExtrasOperation.SetSelection(MSISDN, request);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "FamilyExtrasSelectionPost");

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
        public FamilySelectionResult GetSelection(string MSISDN)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            FamilySelectionResult boolResult = new FamilySelectionResult();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "MSISDN", MSISDN } };
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (FamilyExtrasOperation Selection = new FamilyExtrasOperation())
                    {
                        {
                            boolResult = FamilyExtrasOperation.GetSelection(MSISDN);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "FamilyExtrasSelectionGet");
                            //boolResult.Extras = new List<FamilyExtra>() {
                            //new FamilyExtra()
                            //{
                            //    Type="ContentServiceType",
                            //    Value="ANGHAMI",
                            //    Price=0.0m,
                            //    Ispaid=true,
                            //    DaysOfTrailLeft=30.0

                            //},
                            //new FamilyExtra()
                            //{
                            //    Type="ContentServiceType",
                            //    Value="STARZPLAY",
                            //    Price=0.0m,
                            //    Ispaid=true,
                            //    DaysOfTrailLeft=30.0
                            //}

                            //};
                            //boolResult.Response.Code = 8;
                            //return boolResult;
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
        public FamilySummaryResult Summary(string MSISDN)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            //string Email = HttpClientContext.Get("Email");
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "MSISDN", MSISDN } };
            FamilySummaryResult boolResult = new FamilySummaryResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (FamilyExtrasOperation Summary = new FamilyExtrasOperation())
                    {
                        {
                            boolResult = FamilyExtrasOperation.Summary(MSISDN);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "FamilyExtrasSummary");

                            //boolResult.Extras = new List<FamilyExtra>() {
                            //new FamilyExtra()
                            //{
                            //    Type="ContentServiceType",
                            //    Value="ANGHAMI",
                            //    Price=0.0m,
                            //    Ispaid=true,
                            //    DaysOfTrailLeft=30.0

                            //},
                            //new FamilyExtra()
                            //{
                            //    Type="ContentServiceType",
                            //    Value="STARZPLAY",
                            //    Price=0.0m,
                            //    Ispaid=true,
                            //    DaysOfTrailLeft=30.0
                            //}

                            //};
                            //boolResult.TotalCost = 0;
                            //boolResult.VATAmount = 0;
                            //boolResult.CostVATex = 0;

                            //boolResult.Response.Code = 8;
                            //return boolResult;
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

        #region API Validation MSG
        [APIResponse(-7111, "This Type Of Extras Already Paid.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Delete")]
        [HttpPost]
        [APIResponse(400, "Bad request")]
        public FamilySelectionResult Delete(string MSISDN, FamilySelectionRequest request)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "request", request } };
            FamilySelectionResult boolResult = new FamilySelectionResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (FamilyExtrasOperation Selection = new FamilyExtrasOperation())
                    {

                        {
                            boolResult = FamilyExtrasOperation.Delete(MSISDN, request);
                            outParam.Add("boolResult", boolResult);
                            audit.NotifyOutputParameters(outParam, "", "FamilyDeleteExtra");
                            //boolResult.Response.Code = 8;
                            //return boolResult;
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
        public FamilyPaymentResult Payment(string MSISDN, string cvv, int? PaymentMethodId = 0)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            string SessionId = (string)HttpClientContext.Get("APISessionId");
            param = new Dictionary<string, object> { { "SeesionID", SessionId }, { "PaymentMethodId", PaymentMethodId }, { "cvv", cvv } };
            FamilyPaymentResult boolResult = new FamilyPaymentResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (FamilyExtrasOperation List = new FamilyExtrasOperation())
                    {

                        boolResult = FamilyExtrasOperation.Payment(MSISDN, cvv, PaymentMethodId ?? 0);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "FamilyExtrasPayment");
                        //boolResult.Status = "2";
                        //boolResult.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                        //boolResult.OrderID = "34332162247420203b61c632-ff1a-";
                        //boolResult.Response.Code = 8;
                        //return boolResult;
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
        [APIResponse(-7105, "Wrong Card Info.")]
        [APIResponse(-579, "No selected extras.")]
        [APIResponse(-7106, "Card Expired.")]
        [APIResponse(-7107, "Bank doesnt allow online transactions.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("PayForExtraApplePay")]
        [HttpPost]
        public booleanResult PayForExtraApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "apple_data", apple_data }, { "apple_signature", apple_signature }, { "apple_transactionId", apple_transactionId }, { "apple_ephemeralPublicKey", apple_ephemeralPublicKey }, { "apple_displayName", apple_displayName }, { "apple_network", apple_network }, { "apple_type", apple_type }, { "Apple_ApplicationData", Apple_ApplicationData }, { "paymentOperation", paymentOperation } };

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FamilyExtrasOperation List = new FamilyExtrasOperation())
                    {

                        returnParam = FamilyExtrasOperation.PayForExtraApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "FamilyPayForExtraApplePay");
                       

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

                if (returnParam.Response.IsSuccess || returnParam.Response.Code == 8)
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
}
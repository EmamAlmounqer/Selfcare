using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using VMSA.Common.AuditLog;

using Newtonsoft.Json;
using System.Text;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using NReco.PdfGenerator;


namespace LP.WSC.Micro.GetUsageHistory.V2.API.Controllers
{
  
    [RoutePrefix("")]
    public class GetUsageHistoryController : ApiControllerMaster
    {
        private static string UsageSummaryPath_Pdf = System.Configuration.ConfigurationManager.AppSettings["UsageSummaryPath_Pdf"];
        private static bool IsOMAN = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOMAN"]);

        [Route("DailySummary")]
        [HttpGet]
        public UsageDailyDetails_ResponseV2 DailySummary(string planTypes, string MSISDN, int filterId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planTypes", planTypes }, { "MSISDN", MSISDN }, { "filterId", filterId }, };
            UsageDailyDetails_ResponseV2 returnParam = new UsageDailyDetails_ResponseV2();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        //returnParam = opration.GetUsageDailyDetails(planTypes, MSISDN, filterId);

                        returnParam = returnParam = opration.GetUsageDailyDetails(planTypes, MSISDN, filterId);
                        //new UsageDailyDetails_ResponseV2 { DailyHistory = new List<UsageDailyDetailsV2> { new UsageDailyDetailsV2 { Timestamp = "2019-05-06T00:00:00Z", Usage = new List<DailyDetails_DataV2> { new DailyDetails_DataV2 { Source = "Other", Unit = "bytes", Value = 4913596.0 }, new DailyDetails_DataV2 { Source = "PAYG", Unit = "bytes", Value = 4913596.0 } } }, new UsageDailyDetailsV2 { Timestamp = "2019-05-06T00:00:00Z", Usage = new List<DailyDetails_DataV2> { new DailyDetails_DataV2 { Source = "Other", Unit = "bytes", Value = 4913596.0 }, new DailyDetails_DataV2 { Source = "PAYG", Unit = "bytes", Value = 4913596.0 } } } }, Response = new ResponseResult { Code = 8, IsSuccess = true, SuccessMessage = "success" } };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUsageDailyDetails");
                        //return returnParam;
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

                if (returnParam.Response.IsSuccess)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                    //return new UsageHistoryDetailsResponse();
                }
            }
        }

        [Route("Details")]
        [HttpGet]
        public UsageHistoryDetailsResponse Details(string planTypes, string MSISDN, int filterId )  
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planTypes", planTypes }, { "MSISDN", MSISDN }, { "filterId", filterId }, };
            UsageHistoryDetailsResponse returnParam = new UsageHistoryDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        if (IsOMAN)
                        {
                            returnParam = opration.GetUsageHistoryDetailsForOman(planTypes, MSISDN, filterId);
                        }
                        else
                        {
                            returnParam = opration.GetUsageHistoryDetails(planTypes, MSISDN, filterId);
                        }

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUsageHistoryDetails");
                        //return returnParam;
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

                if (returnParam.Response.IsSuccess)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                    //return new UsageHistoryDetailsResponse();
                }
            }
        }

        [Route("UsageSummary")]
        [HttpGet]
        public UsageSummaryResponse UsageSummary(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            UsageSummaryResponse returnParam = new UsageSummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        returnParam.ServicesSummary = new List<ServiceSummary>()
                        {
                            new ServiceSummary()
                            {
                                ServiceType="DATA",
                                Value=150,
                                Unit= "minutes",
                                PeriodInDays=30
                            },
                            new ServiceSummary()
                            {
                                 ServiceType="VOICE-LCL",
                                Value=11221454,
                                Unit= "bytes",
                                PeriodInDays=30
                            }
                        };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UsageSummary");
                        returnParam.Response.Code = 8;
                        return returnParam;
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

                if (returnParam.Response.IsSuccess)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                    //return new UsageHistoryDetailsResponse();
                }
            }
        }

        [Route("UsageSummary")]
        [HttpGet]
        public UsageSummaryResponse UsageSummary(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            UsageSummaryResponse returnParam = new UsageSummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        //returnParam.ServicesSummary = new List<ServiceSummary>()
                        //{
                        //    new ServiceSummary()
                        //    {
                        //        ServiceType="DATA",
                        //        Value=150,
                        //        Unit= "minutes",
                        //        PeriodInDays=30
                        //    },
                        //    new ServiceSummary()
                        //    {
                        //         ServiceType="VOICE-LCL",
                        //        Value=11221454,
                        //        Unit= "bytes",
                        //        PeriodInDays=30
                        //    }
                        //};
                        returnParam = opration.UsageSummary(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UsageSummary");
                        //returnParam.Response.Code = 8;
                        //return returnParam;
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

                if (returnParam.Response.IsSuccess)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                    //return new UsageHistoryDetailsResponse();
                }
            }
        }


        [HttpGet]
        [Route("DownloadUsageSummary")]

        public IHttpActionResult DownloadUsageSummary(string MSISDN)
        {
            UsageSummaryPDFResponse PDFRespose = new UsageSummaryPDFResponse();
            string format = "pdf";
            string UsageSummaryName = "UsageSummaryFor_" + MSISDN + "." + format.ToLower();

            GetUsageHistoryOperation opration = new GetUsageHistoryOperation();
            PDFRespose = opration.DownloadUsageSummary(MSISDN);

            var dataStream = new MemoryStream(PDFRespose.dataBytes);
            return new eUsageSummary(dataStream, Request, UsageSummaryName);

        }

        public class eUsageSummary : IHttpActionResult
        {
            MemoryStream bookStuff;
            string PdfFileName;
            HttpRequestMessage httpRequestMessage;
            HttpResponseMessage httpResponseMessage;
            public eUsageSummary(MemoryStream data, HttpRequestMessage request, string filename)
            {
                bookStuff = data;
                httpRequestMessage = request;
                PdfFileName = filename;
            }
            public System.Threading.Tasks.Task<HttpResponseMessage> ExecuteAsync(System.Threading.CancellationToken cancellationToken)
            {

                httpResponseMessage = httpRequestMessage.CreateResponse(HttpStatusCode.OK);
                httpResponseMessage.Content = new StreamContent(bookStuff);
                //httpResponseMessage.Content = new ByteArrayContent(bookStuff.ToArray());
                httpResponseMessage.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
                httpResponseMessage.Content.Headers.ContentDisposition.FileName = PdfFileName;
                httpResponseMessage.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                return System.Threading.Tasks.Task.FromResult(httpResponseMessage);
            }
        }

        [Route("Summary")]
        [HttpGet]
        public UsageHistorySummaryResponse Summary(string planTypes, string MSISDN, int filterId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planTypes", planTypes }, { "MSISDN", MSISDN }, { "filterId", filterId }, };
            UsageHistorySummaryResponse returnParam = new UsageHistorySummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        returnParam = opration.GetUsageHistorySummary(planTypes, MSISDN, filterId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUsageHistorySummary");
                        // return returnParam;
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


}

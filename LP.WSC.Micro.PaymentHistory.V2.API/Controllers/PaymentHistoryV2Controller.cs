using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PaymentHistory.V2.API.Controllers
{
    [RoutePrefix("")]
    public class PaymentHistoryV2Controller : ApiControllerMaster
    {
        /// <summary>
        ///  to get payment transactions history
        /// </summary>
        /// <param name="fromDate">form date</param>
        /// <param name="toDate">to date</param>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-29, "General error.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Transactions")]
        [HttpGet]
        public PaymentTransactionsLogs Transactions(string fromDate, string toDate, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
            PaymentTransactionsLogs returnParam = new PaymentTransactionsLogs();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
                    {
                        returnParam = opration._GetPaymentTransactionsHistory
                            (fromDate, toDate, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
                        
                    }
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
        /// <summary>
        /// to get the transactions that affect the spending limit
        /// </summary>
        /// <param name="fromDate">from date</param>
        /// <param name="toDate">to date</param>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        //[Route("GetSpendingTransactions")]
        //[HttpGet]
        //public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        //{

        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
        //    GetSpendingTransactionResponse returnParam = new GetSpendingTransactionResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
        //            {
        //                returnParam = opration.GetSpendingTransactions(fromDate, toDate, MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetSpendingTransactions");
        //                //  return returnParam;
        //            }
        //        }

        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        #region API Validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-29, "General error.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("PDF")]
        [HttpPost]
        public PDFResponse PaymentHistoryPDF(string fromDate, string toDate, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
            PDFResponse returnParam = new PDFResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
                    {
                        //returnParam = opration.GenerateAccountHistoryStatementPDF(fromDate, toDate, MSISDN);

                        returnParam = opration.GenerateAccountHistoryStatementPDF(fromDate, toDate, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PaymentHistoryPDF");
                        //return returnParam;
                    }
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

                if (returnParam.Response.Code == 8 || returnParam.Response.IsSuccess == true)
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

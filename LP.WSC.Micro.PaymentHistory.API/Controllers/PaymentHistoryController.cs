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

namespace LP.WSC.Micro.PaymentHistory.API.Controllers
{
    [RoutePrefix("")]
    public class PaymentHistoryController : ApiControllerMaster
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
                        returnParam = opration._GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
                        //returnParam = new PaymentTransactionsLogs
                        //{
                        //    PaymentTransaction = new List<PaymentTransactions> {
                        //        new PaymentTransactions
                        //        {
                        //           Amount= 120,
                        //           Datetime= "2016-05-17T21:00:00Z",
                        //           PaymentMethod= "CreditCard",
                        //           ServiceType= "Roaming plan",
                        //           ServiceTypeDetails= new List<ServiceTypeDetails>(){ new  ServiceTypeDetails(){
                        //               Name="CS.RoamBundle_ER_1GB_7D",
                        //               Type= "DATA-ROM",
                        //               Unit= "bytes",
                        //               Value= 1073741824


                        //           } },
                        //           TransactionGroupingKey= null,

                        //        }, new PaymentTransactions
                        //        {
                        //           Amount= 15.75,
                        //           Datetime= "2016-05-17T21:00:00Z",
                        //           PaymentMethod= "CreditCard",
                        //           ServiceType= "Booster",
                        //           ServiceTypeDetails= new List<ServiceTypeDetails>(){new ServiceTypeDetails{
                        //               Name="CS.Booster_LocalMin_50",
                        //               Type= "VOICE-LCL",
                        //               Unit= "VOICE-LCL",
                        //               Value= 3000000



                        //           } },
                        //           TransactionGroupingKey= null,
                        //        },
                        //    },
                        //    SpendingAverage = 135.75
                        //};

                        //outParam.Add("returnParam", returnParam);
                        //audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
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
        /// 
        #region API Validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-29, "General error.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("GetSpendingTransactions")]
        [HttpGet]
        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)    
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
            GetSpendingTransactionResponse returnParam = new GetSpendingTransactionResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
                    {
                        returnParam = opration.GetSpendingTransactions(fromDate, toDate, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSpendingTransactions");
                        //  return returnParam;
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

                if (returnParam.Response.Code == 8 || returnParam.Response.IsSuccess==true)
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

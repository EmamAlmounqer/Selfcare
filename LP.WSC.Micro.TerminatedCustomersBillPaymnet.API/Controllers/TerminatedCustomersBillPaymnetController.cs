using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet;
using LP.WSC.Micro.TerminatedCustomersBillPayment.API.Models;
using static LP.WSC.Micro.TerminatedCustomersBillPayment.API.TerminatedCustomersBillPaymentOperation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.TerminatedCustomersBillPayment.API.Controllers
{
    [RoutePrefix("")]
    public class TerminatedCustomersBillPaymentController : ApiControllerMaster
    {
        /// <summary>
        /// Check unpaid bills for a civil ID (notification service). Returns success status.
        /// </summary>
        [Route("bills/unpaid")]
        [HttpPost]
        public async Task<IHttpActionResult> UnpaidBills([FromUri] string civilId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "civilId", civilId } };
            UnpaidBillsResponse returnParam = new UnpaidBillsResponse();
            WebAPIResponse faildresponse = null;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(civilId))
                    {
                        var civilIdRequired = (new ValidationMsg())[ResponseCode.UnpaidBillsCivilIdRequired].Result;
                        faildresponse = new WebAPIResponse();
                        faildresponse.ErrorCode = civilIdRequired.Code;
                        faildresponse.ErrorMessage = civilIdRequired.ErrorMessage;
                        return ErrorResponse(faildresponse, HttpStatusCode.BadRequest);
                    }
                    if (!TerminatedCustomersBillPaymentOperation.IsValidCivilId(civilId))
                    {
                        var invalidCivilId = (new ValidationMsg())[ResponseCode.UnpaidBillsInvalidCivilId].Result;
                        faildresponse = new WebAPIResponse();
                        faildresponse.ErrorCode = invalidCivilId.Code;
                        faildresponse.ErrorMessage = invalidCivilId.ErrorMessage;
                        return ErrorResponse(faildresponse, HttpStatusCode.BadRequest);
                    }

                    using (var operation = new TerminatedCustomersBillPaymentOperation())
                    {
                        returnParam = await operation.ProcessUnpaidBills(civilId.Trim());
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UnpaidBills");
                    }
                    SendResponse(returnParam, HttpStatusCode.OK);
                    return Ok(returnParam);
                }
                catch (Exception ex)
                {
                    HandleException(ex, ref returnParam, ref faildresponse);
                }
            }
            return InternalServerError();
        }

        /// <summary>
        /// Get bills associated with a secure link ID: resolve link (metadata), then load unpaid bills from CRM.
        /// </summary>
        [Route("secure-links/{secureLinkId}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetSecureLinkBills(string secureLinkId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "secureLinkId", secureLinkId } };
            SecureLinkBillsListResponse returnParam = new SecureLinkBillsListResponse();
            WebAPIResponse faildresponse = null;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    if (string.Equals(Environment.GetEnvironmentVariable("DeploymentEnvironment"), "testing", StringComparison.OrdinalIgnoreCase))
                    {
                        returnParam.Bills = CreateTestingSecureLinkBills();
                        returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSecureLinkBills");
                        SendResponse(returnParam, HttpStatusCode.OK);
                        return Ok(returnParam.Bills ?? new List<SecureLinkBillPaymentItem>());
                    }

                    using (var operation = new TerminatedCustomersBillPaymentOperation())
                    {
                        var outcome = await operation.GetSecureLinkBillsAsync(secureLinkId);
                        if (!outcome.Success)
                        {
                            var validationResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            faildresponse = new WebAPIResponse();
                            faildresponse.ErrorCode = validationResult.Code;
                            faildresponse.ErrorMessage = outcome.ErrorMessage ?? validationResult.ErrorMessage;
                            return ErrorResponse(faildresponse, HttpStatusCode.BadRequest);
                        }

                        returnParam = outcome.Data;
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSecureLinkBills");
                    }

                    SendResponse(returnParam, HttpStatusCode.OK);
                    return Ok(returnParam.Bills ?? new List<SecureLinkBillPaymentItem>());
                }
                
                catch (Exception ex)
                {
                    HandleException(ex, ref returnParam, ref faildresponse);
                }
            }
            return InternalServerError();
        }

        /// <summary>
        /// Process terminated customer payment.
        /// </summary>
        [Route("payment/terminated")]
        [HttpPost]
        public IHttpActionResult TerminatedPayment([FromBody] TerminatedPaymentRequest request)
        {
            try
            {
                var response = new TerminatedPaymentResponse
                {
                    TransactionId = "TXN123456789",
                    Status = "SUCCESS",
                    PaidBills = new List<PaidBillItem>
                    {
                        new PaidBillItem { Msisdn = "9322", ReceiptNumber = "adfs34", Amount = 500m, PaymentStatus = "PAID" },
                        new PaidBillItem { Msisdn = "9323", ReceiptNumber = "adfs35", Amount = 250m, PaymentStatus = "PAID" }
                    },
                    TotalPaid = 750m,
                    PaymentDate = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return InternalServerError();
            }
        }

        [Route("PendingBillsPayment")]
        [HttpGet]
        public PendingBillsPaymentResponse PendingBillsPayment(string CivilID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "CivilID", CivilID }};

            PendingBillsPaymentResponse  returnParam = new PendingBillsPaymentResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {

                    returnParam.PendingBillsPaymentDetails = new List<PendingBillsPaymentDetails>
                {
                    new PendingBillsPaymentDetails
                    {
                        MSISDN = "966573530001",
                        MaskMSISDN = "57*****01",
                        TotalDueAmount = 500m,
                        InvoiceNo = "12345",
                        Status = "active",
                        MinimumAmount = 10m,
                        MaximumAmount = 500m,
                        NumberType = "HBB",
                        SuspensionDate = "08/02/2026",
                        email = "testee@yopmail.com"
                    },
                    new PendingBillsPaymentDetails
                    {
                        MSISDN = "966573520301",
                        MaskMSISDN = "57*****01",
                        TotalDueAmount = 200m,
                        InvoiceNo = "12345",
                        Status = "active",
                        MinimumAmount = 10m,
                        MaximumAmount = 200m,
                        NumberType = "HBB",
                        SuspensionDate = "08/02/2026",
                        email = "testee2@yopmail.com"
                    }
                };

                    returnParam.Response.Code = 8;
                    return returnParam;
                    //using (QuickTopUpOperation opration = new QuickTopUpOperation())
                    //{

                    //    returnParam = opration.OnlineOneOff(alias, RechargeData);
                    //    outParam.Add("returnParam", returnParam);
                    //    audit.NotifyOutputParameters(outParam, "", "OnlineOneOffv2");
                    //    //returnParam.Status = "2";
                    //    //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                    //    //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
                    //    //returnParam.Response.Code = 8;
                    //    //return returnParam;
                    //}
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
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
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return SendResponse(returnParam, HttpStatusCode.OK);
                }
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
        /// Card payment for terminated bills. JSON body: <c>alias</c> (PSP token) and <c>BillPaymentData</c> array (see route <c>terminated_customer/online_bills_payment</c>).
        /// </summary>
        [Route("OnlineBillsPayment")]
        [Route("terminated_customer/online_bills_payment")]
        [HttpPost]
        public OnlineBillsPaymentResults OnlineBillsPayment([FromBody] OnlineBillsPaymentRequestBody body)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "alias", body?.Alias }, { "BillPaymentData", body?.BillPaymentData } };

            OnlineBillsPaymentResults returnParam = new OnlineBillsPaymentResults();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    bool skipOperation = false;
                    if (body == null || string.IsNullOrWhiteSpace(body.Alias))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        skipOperation = true;
                    }

                    LBillPaymentData billPaymentData = null;
                    if (!skipOperation)
                    {
                        if (body.BillPaymentData == null || body.BillPaymentData.Length == 0)
                        {
                            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            skipOperation = true;
                        }
                        else
                        {
                            billPaymentData = new LBillPaymentData { BillPaymentData = body.BillPaymentData };
                        }
                    }

                    if (!skipOperation)
                    {
                        using (TerminatedCustomersBillPaymentOperation opration = new TerminatedCustomersBillPaymentOperation())
                        {

                            returnParam = opration.OnlineBillsPayment(body.Alias, billPaymentData);
                            outParam.Add("returnParam", returnParam);
                            audit.NotifyOutputParameters(outParam, "", "OnlineBillsPayment");

                        }
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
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
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return SendResponse(returnParam, HttpStatusCode.OK);
                }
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

        [Route("OnlineConfirmBillsPayment")]
        [HttpPost]
        public ConfirmBillPaymentResponse OnlineConfirmBillsPayment(string Orderid, string Statusid)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Orderid", Orderid }, { "Statusid", Statusid } };

            ConfirmBillPaymentResponse returnParam = new ConfirmBillPaymentResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    LP.WSC.Core.Logs.Logs.Information(
                        string.Format("OnlineConfirmBillsPayment HTTP POST entry: Orderid={0}, Statusid={1}", Orderid ?? "(null)", Statusid ?? "(null)"),
                        "TerminatedCustomersBillPaymentController.OnlineConfirmBillsPayment");
                    using (TerminatedCustomersBillPaymentOperation opration = new TerminatedCustomersBillPaymentOperation())
                    {

                        returnParam = opration.OnlineConfirmBillsPayment(Orderid, Statusid);
                        if (returnParam?.Response != null)
                        {
                            LP.WSC.Core.Logs.Logs.Information(
                                string.Format("OnlineConfirmBillsPayment HTTP response: IsSuccess={0}, Code={1}, ErrorMessage={2}",
                                    returnParam.Response.IsSuccess, returnParam.Response.Code, returnParam.Response.ErrorMessage ?? ""),
                                "TerminatedCustomersBillPaymentController.OnlineConfirmBillsPayment");
                        }
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "OnlineConfirmBillsPayment");
                        //returnParam.Status = "2";
                        //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                        //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
                        //returnParam.Response.Code = 8;
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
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
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return SendResponse(returnParam, HttpStatusCode.OK);
                }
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


        [Route("OnlineillsPaymentApplePay")]
        [HttpPost]
        public ConfirmBillPaymentResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, BillPaymentData BillPaymentData)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "apple_data", apple_data }, { "apple_signature", apple_signature }, { "apple_transactionId", apple_transactionId }, { "apple_ephemeralPublicKey", apple_ephemeralPublicKey }, { "apple_publicKeyHash", apple_publicKeyHash }, { "apple_displayName", apple_displayName }, { "apple_network", apple_network }, { "apple_type", apple_type }, { "Apple_ApplicationData", Apple_ApplicationData }, { "BillPaymentData", BillPaymentData } };

            ConfirmBillPaymentResponse returnParam = new ConfirmBillPaymentResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminatedCustomersBillPaymentOperation opration = new TerminatedCustomersBillPaymentOperation())
                    {

                        var wrappedData = new LBillPaymentData { BillPaymentData = new[] { BillPaymentData } };
                        returnParam = opration.OnlineBillsPaymentApplePay(
                            apple_data, apple_signature, apple_transactionId,
                            apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName,
                            apple_network, apple_type, Apple_ApplicationData, wrappedData);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "OnlineillsPaymentApplePay");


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
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return SendResponse(returnParam, HttpStatusCode.OK);
                }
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

        [Route("SendBillViaEmail")]
        [HttpPost]
        public booleanResult SendBillViaEmail(string Email, string BillNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "BillNumber", BillNumber } };

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminatedCustomersBillPaymentOperation opration = new TerminatedCustomersBillPaymentOperation())
                    {

                        //returnParam = opration.OnlineOneOff(alias, RechargeData);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SendBillViaEmail");
                        //returnParam.Status = "2";
                        //returnParam.HTML_ANSWER = "https://sbcheckout.payfort.com/FortAPI/redirectionResponse/threeDsRedirectURL?token=141967tKypG4yVdZ2fzLN4dpiyDmJ3";
                        //returnParam.OrderID = "34332162247420203b61c632-ff1a-";
                        //returnParam.Response.Code = 8;
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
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
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return SendResponse(returnParam, HttpStatusCode.OK);
                }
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

        private static List<SecureLinkBillPaymentItem> CreateTestingSecureLinkBills()
        {
            return new List<SecureLinkBillPaymentItem>
            {
                new SecureLinkBillPaymentItem
                {
                    Msisdn = "966512345601",
                    Amount = 100m,
                    Status = "terminated",
                    ReceiptNumber = "DUMMY-RCPT-001",
                    NumberType = "Mobile",
                    MinAmount = 100m,
                    MaxAmount = 100m,
                    StatusDate = "15/01/2026"
                },
                new SecureLinkBillPaymentItem
                {
                    Msisdn = "966512345602",
                    Amount = 100m,
                    Status = "terminated",
                    ReceiptNumber = "DUMMY-RCPT-002",
                    NumberType = "HBB",
                    MinAmount = 100m,
                    MaxAmount = 100m,
                    StatusDate = "20/01/2026"
                },
                new SecureLinkBillPaymentItem
                {
                    Msisdn = "966598765430",
                    Amount = 100m,
                    Status = "terminated",
                    ReceiptNumber = "DUMMY-RCPT-003",
                    NumberType = "Mobile",
                    MinAmount = 100m,
                    MaxAmount = 100m,
                    StatusDate = "25/01/2026"
                }
            };
        }
    }
}
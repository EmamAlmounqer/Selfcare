using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.RechargeByVoucher;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.RechargeByVoucher.api.v2.Controllers
{
    [RoutePrefix("")]
    public class RechargeByVoucherController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-7055, "Voucher has already been used or not found.")]
        [APIResponse(-9052, "Refill not allowed.")]
        [APIResponse(-180, "Unknown Error.")]
        [APIResponse(-369, "Charge Activity Blocked.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("RechargeByVoucher")]
        [HttpPost]
        public RechargeByVoucherV2Response RechargeByVoucher(string voucherCode, string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("voucherCode", voucherCode);
            var outParam = new Dictionary<string, object>();
            RechargeByVoucherV2Response RechargeByVoucherResponseResponse = new RechargeByVoucherV2Response();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => RechargeByVoucherResponseResponse))
            {
                try
                {
                    using (RechargeByVoucherOperation rechargeByVoucherOperation = new RechargeByVoucherOperation())
                    {

                        RechargeByVoucherResponseResponse = rechargeByVoucherOperation.RechargeByVoucher(voucherCode, MSISDN);
                        outParam.Add("RechargeByVoucherResponseResponse", RechargeByVoucherResponseResponse);
                        audit.NotifyOutputParameters(outParam, "", "RechargeByVoucherV2");
                        //RechargeByVoucherResponseResponse.Wallet = null;
                        //RechargeByVoucherResponseResponse.Plan = new PlanObj()
                        //{
                        //    Value = 12000000,
                        //    Type = "DATA",
                        //    ValidityInDays = -1,
                        //    Unit = "GB",
                        //    ExpiryDate=null
                        //};
                        //RechargeByVoucherResponseResponse.Response.Code = 8;

                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = RechargeByVoucherResponseResponse.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = RechargeByVoucherResponseResponse.Response.Code;
                    faildresponse.ErrorMessage = RechargeByVoucherResponseResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = RechargeByVoucherResponseResponse.Response.Code;
                    faildresponse.ErrorMessage = RechargeByVoucherResponseResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = RechargeByVoucherResponseResponse.Response.Code;
                    faildresponse.ErrorMessage = RechargeByVoucherResponseResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return RechargeByVoucherResponseResponse;//
                }
                if (RechargeByVoucherResponseResponse.Response.Code == 8)
                    return SendResponse(RechargeByVoucherResponseResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = RechargeByVoucherResponseResponse.Response.Code;
                    faildresponse.ErrorMessage = RechargeByVoucherResponseResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return RechargeByVoucherResponseResponse;
                }
            }
        }
    }
}

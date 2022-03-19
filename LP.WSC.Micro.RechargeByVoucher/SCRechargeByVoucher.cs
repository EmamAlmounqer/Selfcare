using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.RechargeByVoucher;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.RechargeByVoucher
{
    public class SCRechargeByVoucher : ISCRechargeByVoucher, IRechargeByVoucher
    {

        public RechargeByVoucherResponse RechargeByVoucher(string voucherCode, string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("voucherCode", voucherCode);
            var outParam = new Dictionary<string, object>();
            RechargeByVoucherResponse RechargeByVoucherResponseResponse = new RechargeByVoucherResponse();
            using (Audit audit = new Audit(param, () => RechargeByVoucherResponseResponse))
            {
                try
                {
                    using (RechargeByVoucherOperation rechargeByVoucherOperation = new RechargeByVoucherOperation())
                    {
                        RechargeByVoucherResponseResponse= rechargeByVoucherOperation.RechargeByVoucher(voucherCode, MSISDN);
                        outParam.Add("RechargeByVoucherResponseResponse", RechargeByVoucherResponseResponse);
                        audit.NotifyOutputParameters(outParam, "", "RechargeByVoucher");
                        return RechargeByVoucherResponseResponse;
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return RechargeByVoucherResponseResponse;


                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return RechargeByVoucherResponseResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return RechargeByVoucherResponseResponse;
                }
                catch (FaultException ex)
                {
                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //   boolResult.response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return RechargeByVoucherResponseResponse;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    RechargeByVoucherResponseResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //     boolResult.response.ErrorMessage = ex.Message;

                    return RechargeByVoucherResponseResponse;//
                }
            }
        }

    }
}
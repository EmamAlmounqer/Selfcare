using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.UnFreeze;

namespace LP.WSC.Micro.UnFreeze
{
    public class SCUnFreezeAccount : ISCUnFreezeAccount, IUnFreezeAccount
    {
        public UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);

            var outParam = new Dictionary<string, object>();


            UnFreezeAccountResponse boolResult = new UnFreezeAccountResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (UnFreezeAccountOperation ChangeNumberOperation = new UnFreezeAccountOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "UnFreezeMyAccount");
                        return ChangeNumberOperation.UnFreezeMyAccount(MSISDN);

                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //   boolResult.response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //     boolResult.response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }
    }
}


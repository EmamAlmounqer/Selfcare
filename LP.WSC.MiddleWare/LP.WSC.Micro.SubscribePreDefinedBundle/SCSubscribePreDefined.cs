using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SubscribePreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.SubscribePreDefinedBundle
{
    public class SCSubscribePreDefined : ISubscribePreDefined, ISCSubscribePreDefined
    {
        public booleanResult SaveSelectedPreDefinedBundle(string ID)
        {
            var param = new Dictionary<string, object>();
            param.Add("ID", ID);
            var outParam = new Dictionary<string, object>();

            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (SubscribePreDefinedOperation subscribePlansOperation = new SubscribePreDefinedOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SaveSelectedDefinedBundle");
                        return subscribePlansOperation.SaveSelectedPreDefinedBundle(ID);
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

        public booleanResult SubscribePreDefinedBundle(string MSISDN, string ID)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("ID", ID);
            var outParam = new Dictionary<string, object>();
            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (SubscribePreDefinedOperation subscribePlansOperation = new SubscribePreDefinedOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubscribePreDefined");
                        return subscribePlansOperation.SubscribePreDefinedBundle(MSISDN, ID);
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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
                    return boolResult;//
                }
            }
        }
    }
}


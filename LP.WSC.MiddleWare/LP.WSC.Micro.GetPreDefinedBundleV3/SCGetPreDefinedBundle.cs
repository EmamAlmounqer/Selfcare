using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetPreDefinedBundleV3
{
    public class SCGetPreDefinedBundle : ISCGetPreDefinedBundleV3, IGetPreDefinedBundleV3
    {
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                      
                        getPreDefinedBundlesResponse= getPreDefinedBundleOperation.GetPreDefinedBundles(MSISDN);
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundles");
                        return getPreDefinedBundlesResponse;
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return getPreDefinedBundlesResponse;


                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return getPreDefinedBundlesResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return getPreDefinedBundlesResponse;
                }
                catch (FaultException ex)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return getPreDefinedBundlesResponse;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return getPreDefinedBundlesResponse;
                }
            }
        }

    }
}
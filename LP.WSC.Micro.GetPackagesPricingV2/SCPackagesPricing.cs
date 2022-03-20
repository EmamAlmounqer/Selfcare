using System;
using System.Collections.Generic;
using System.Linq;

using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.GetPackagesPricing;
using System.ServiceModel;

namespace LP.WSC.Micro.GetPackagesPricingV2
{
    public class SCPackagesPricing : ISCGetPackagesPricing, IGetPackagesPricing
    {
        public GetPackagesData GetPackagesPricing(string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {{ "MSISDN", MSISDN }};

            GetPackagesData returnParam = new GetPackagesData();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PackagesPricingOperation opration = new PackagesPricingOperation())
                    {
                        returnParam = opration.GetPackagesPricing(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPackagesPricing");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException )
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
    }
}
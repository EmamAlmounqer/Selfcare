using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.CustomerPreferences;


namespace LP.WSC.Micro.CustomerPreferences
{
    public class SCCustomerPreferences : ISCCustomerPreferences, ICustomerPreferences
    {
        public UpdateCustomerPreferencesResult UpdateCustomerPreferences(string MSISDN, List<preferences> preferences)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "preferences", preferences } };

            UpdateCustomerPreferencesResult returnParam = new UpdateCustomerPreferencesResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerPreferencesOperation opration = new CustomerPreferencesOperation())
                    {

                        returnParam = opration.UpdateCustomerPreferences(MSISDN, preferences);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateCustomerPreferences");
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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
        public GetCustomerPreferencesResult GetCustomerPreferences(string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            GetCustomerPreferencesResult returnParam = new GetCustomerPreferencesResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerPreferencesOperation opration = new CustomerPreferencesOperation())
                    {

                        returnParam = opration.GetCustomerPreferences(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCustomerPreferences");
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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
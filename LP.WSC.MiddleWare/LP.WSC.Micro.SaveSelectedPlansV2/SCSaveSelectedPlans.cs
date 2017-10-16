using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.SaveSelectedPlans;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.SaveSelectedPlansV2
{
    public class SCSaveSelectedPlans : ISCSaveSelectedPlansV2, ISaveSelectedPlansV2
    {
        public SavedPlanResponse GetSavedPlans()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            SavedPlanResponse returnParam = new SavedPlanResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (SaveSelectedPlansOperation opration = new SaveSelectedPlansOperation())
                    {
                        returnParam = opration.GetSavedPlans();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSavedPlans");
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
                catch (LoginIdExpireException)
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
        public SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "selectedSubscriptionTypeIDs", selectedSubscriptionTypeIDs } };

            SaveSelectedPlanResponse returnParam = new SaveSelectedPlanResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (SaveSelectedPlansOperation opration = new SaveSelectedPlansOperation())
                    {
                        returnParam = opration.SaveSelectedPlans(selectedSubscriptionTypeIDs);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SaveSelectedPlans");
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
                catch (LoginIdExpireException)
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
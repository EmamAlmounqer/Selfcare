using System;
using System.Collections.Generic;

using LP.WSC.Core.General;


using VMSA.Common.AuditLog;
using System.ServiceModel;
using LP.WSC.Micro.DataContract.PlanPause;

namespace LP.WSC.Micro.PlanPauseV2
{
    public class SCPlanPause : ISCPlanPause, IPlanPause
    {

        public booleanResult SchedulePausePlan(string autoResumePlanDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "autoResumePlanDate", autoResumePlanDate } };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PlanPauseOperation opration = new PlanPauseOperation())
                    {
                        returnParam = opration.SchedulePausePlan(autoResumePlanDate);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SchedulePausePlan");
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

        public ResumePausedPlanResponse ResumePausedPlan(string planIDs,string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planIDs", planIDs }, { "MSISDN", MSISDN } };

            ResumePausedPlanResponse returnParam = new ResumePausedPlanResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PlanPauseOperation opration = new PlanPauseOperation())
                    {
                        returnParam = opration.ResumePausedPlan(planIDs, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ResumePausedPlan");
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

        public booleanResult CancelSchedulePausePlan()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PlanPauseOperation opration = new PlanPauseOperation())
                    {
                        returnParam = opration.CancelSchedulePausePlan();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelSchedulePausePlan");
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
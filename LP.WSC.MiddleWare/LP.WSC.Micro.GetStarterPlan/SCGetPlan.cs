using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;

using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.GetStarterPlan;

namespace LP.WSC.Micro.GetStarterPlan
{
    public class SCGetPlan : IGetPlan, IGetPlanData
    {

        public PlanDataResponse GetPlanData()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {  };
  

            PlanDataResponse returnParam = new PlanDataResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlanOperation opration = new GetPlanOperation())
                    {
                        returnParam= opration.GetPlanData();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPlanData");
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
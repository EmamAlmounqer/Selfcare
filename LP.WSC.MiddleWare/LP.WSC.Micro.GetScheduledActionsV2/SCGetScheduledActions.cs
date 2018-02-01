using System;
using System.Collections.Generic;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using System.ServiceModel;
using LP.WSC.Micro.DataContact.ScheduledActions;

namespace LP.WSC.Micro.GetScheduledActionsV2
{
  
    public class SCGetScheduledActions : ISCGetScheduledActions, IGetScheduledActions
    {
        public ScheduledActions GetScheduledActions()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {  };
            ScheduledActions returnParam = new ScheduledActions();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetScheduledActionsOperation opration = new GetScheduledActionsOperation())
                    {
                        returnParam = opration.GetScheduledActions();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetScheduledActions");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return returnParam;
                }
                catch (Exception ex)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //          returnParam.Response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
    }
}
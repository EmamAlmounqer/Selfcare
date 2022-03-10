using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.GetPositionInQueue;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.GetPositionInQueue
{
    public class SCGetPositionInQueue : ISCGetPositionInQueue
    {

        public PositionInQueueResult GetPositionInQueue()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };


            PositionInQueueResult returnParam = new PositionInQueueResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPositionInQueueOperation opration = new GetPositionInQueueOperation())
                    {
                        returnParam = opration.GetPositionInQueue();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPositionInQueue");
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
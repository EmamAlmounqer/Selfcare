using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.GetQueueStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.GetQueueStatus
{

    public class SCGetQueueStatus : ISCGetQueueStatus
    {

        public GetQueueStatusResult GetQueueStatus(int queuelevel)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };


            GetQueueStatusResult returnParam = new GetQueueStatusResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetQueueStatusOperation opration = new GetQueueStatusOperation())
                    {
                        returnParam = opration.GetQueueStatus(queuelevel);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetQueueStatus");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.ToString());
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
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
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

    }
}
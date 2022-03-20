using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetQueueStatus;
using System;

namespace LP.WSC.Micro.NBO.GetQueueStatus
{
    public class GetQueueStatusOperation : OperationBase
    {
        public GetQueueStatusResult GetQueueStatus(int queuelevel)
        {
            GetQueueStatusResult result = new GetQueueStatusResult();
            GetQueueStatusActivities GetQueueStatusActivities = new GetQueueStatusActivities();
            int responseCode = 0;
            result = GetQueueStatusActivities.GetQueueStatus(queuelevel, out responseCode);
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            else if (responseCode == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;
        }
    }
}
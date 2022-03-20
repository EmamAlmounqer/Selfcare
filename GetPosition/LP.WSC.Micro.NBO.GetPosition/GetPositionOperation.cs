using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetPosition;
using System;

namespace LP.WSC.Micro.NBO.GetPosition
{
    public class GetPositionOperation : OperationBase
    {
        public GetPositionResult GetPosition(int regId)
        {
            GetPositionResult result = new GetPositionResult();
            GetPositionActivities getPositionActivities = new GetPositionActivities();
            int responseCode = 0;
            result = getPositionActivities.GetPosition(regId, out responseCode);
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            else if (responseCode == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 2)
            {
                result.Response = (new ValidationMsg())[ResponseCode.RegNotInQ0].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetPositionInQueue;

namespace LP.WSC.Micro.NBO.GetPositionInQueue
{
    public class GetPositionInQueueOperation : OperationBase
    {
        public PositionInQueueResult GetPositionInQueue()
        {
            PositionInQueueResult PositionInQueueResult = new PositionInQueueResult();
            GetQueuePositioning GetQueuePositioningObj = new GetQueuePositioning();
      
            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                PositionInQueueResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return PositionInQueueResult;
            }
            PositionInQueueResult = GetQueuePositioningObj.GetPositionInQueue(Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
            if (responseCode == 1)
                PositionInQueueResult.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            else if (responseCode == 2)
            {
                PositionInQueueResult.Response = (new ValidationMsg())[ResponseCode.RegNotInQ0].Result;
            }
            else if (responseCode == 0)
            {
                PositionInQueueResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                PositionInQueueResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            }
            return PositionInQueueResult;
        }


    }
}
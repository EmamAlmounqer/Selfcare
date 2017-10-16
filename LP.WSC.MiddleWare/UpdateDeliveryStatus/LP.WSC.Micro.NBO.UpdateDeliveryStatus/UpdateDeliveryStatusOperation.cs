using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.UpdateDeliveryStatus;
using System;

namespace LP.WSC.Micro.NBO.UpdateDeliveryStatus
{
    public class UpdateDeliveryStatusOperation : OperationBase
    {
        public booleanResult UpdateDeliveryStatus(int regId, BookingQueueStatus status)
        {
            booleanResult result = new booleanResult();
            UpdateDeliveryStatusActivities updateDeliveryStatusActivities = new UpdateDeliveryStatusActivities();
            int responseCode = -1;

            if (updateDeliveryStatusActivities.UpdateDeliveryStatus(regId, status, out responseCode))
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            }
            else if (responseCode == 2)
            {
                result.Response = (new ValidationMsg())[ResponseCode.RegNotInQ1].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;
        }
    }
}
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.AddToQueue;
using System;

namespace LP.WSC.Micro.NBO.AddToQueue
{
    public class AddToQueueOperation : OperationBase
    {
        public booleanResult AddToQueue(int regId, string MSISDN, string email)
        {
            booleanResult result = new booleanResult();
            AddToQueueActivities addToQueueActivities = new AddToQueueActivities();

            int responseCode = -1;
            if (addToQueueActivities.AddToQueue(regId, MSISDN, email, out responseCode))
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.RegExistInQ].Result;
            }
            else if (responseCode == 2) 
            {
                result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else  if (responseCode == 3)
            {
                result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else 
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;
        }
    }
}
using System;
using System.Collections.Generic;
using System.ServiceModel;

using LP.WSC.Core.General;

namespace LP.WSC.Micro.Recharge.Callback
{
    public class ScheduledRecharge : IScheduledRecharge
    {
        public void ScheduleRecharge(int thresholdID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "thresholdID", thresholdID } };
            LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult returnParam = new LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult();
            try
            {
                //TODO : create and call new method that do simply do a recharge but with option to specify the CC which might be parent or customer card.
                // we need to make sure to retrive the threshold record by id, make sure that it is active. 


                //if the threshold is active, schedule for next month.
                if (false)
                {
                    using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                    {
                        bool scheduleResponse = client.ScheduleRecharge(thresholdID, DateTime.Now.AddMonths(1)); //make the period configured based on the recharge type 
                                                                                                                 //TODO: log the response in the request context.
                    }
                }


            }
            catch (FaultException ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
            }
            catch (SessionTimeOutException stoe)
            {
                LP.WSC.Core.Logs.Logs.Error(stoe, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
            }
            catch (UnAuthorizedException e)
            {
                LP.WSC.Core.Logs.Logs.Error(e, null);
                returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
            }
            catch (LoginIdExpireException)
            {
                returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);

                returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ServiceModel;

using LP.WSC.Core.General;

namespace LP.WSC.Micro.Recharge.Callback
{
    public class ScheduledRecharge : IScheduledRecharge
    {
        public void Recharge(string msisdn, int rechargeTypeId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "msisdn", msisdn }, { "rechargeTypeId", rechargeTypeId } };
            LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult returnParam = new LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult();
            try
            {
                //TODO : create and call new method that do simply do a recharge but with option to specify the CC which might be parent or customer card.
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
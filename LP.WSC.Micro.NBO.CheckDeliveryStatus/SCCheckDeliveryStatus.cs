using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.NBO.CheckDeliveryStatus
{
    public class SCCheckDeliveryStatus : ISCCheckDeliveryStatus
    {
        /// <summary>
        /// to check delivery status
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="regId">registration Id</param>
        public void CheckStatus(string deliverybookingID, string regId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliverybookingID", deliverybookingID }, { "regId", regId } };
            CheckStatusResponse returnParam = new CheckStatusResponse();
            try
            {
                CheckDeliveryStatusOpreation opration = new CheckDeliveryStatusOpreation();
                returnParam = opration.CheckStatus(deliverybookingID, regId);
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

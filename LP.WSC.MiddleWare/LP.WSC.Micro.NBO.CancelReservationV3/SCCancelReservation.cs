using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.CancelReservationV3
{
    public class SCCancelReservation : ICancelReservationV3, ISCCancelReservationV3
    {
        /// <summary>
        /// to cancel initial reservation
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public booleanResult CancelReservation(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CancelReservationOperation opration = new CancelReservationOperation())
                    {
                        returnParam = opration.CancelReservation(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelReservation");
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                }
                return returnParam;
            }
        }
    }
}
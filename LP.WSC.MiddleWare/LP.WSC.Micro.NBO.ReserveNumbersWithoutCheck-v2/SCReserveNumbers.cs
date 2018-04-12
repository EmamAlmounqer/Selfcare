using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.ReserveNumbersWithoutCheck
{
    public class SCReserveNumbersWithoutCheck : ISCReserveNumbersWithoutCheck, IReserveNumbersWithoutCheck
    {
        /// <summary>
        /// to reserve new number to change
        /// </summary>
        /// <param name="MSISDN">pohne number</param>
        /// <returns></returns>
        public ReservationResponse ReservationWithoutCheck(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }};
            ReservationResponse returnParam = new ReservationResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersWithoutCheckOperation opration = new ReserveNumbersWithoutCheckOperation())
                    {
                        returnParam = opration.ReservationWithoutCheck(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReservationWithoutCheck");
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }   
                catch (LoginIdExpireException )
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }    
            }
        }

    }
}
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.CancelCommitReservation
{
    public class SCCancelCommitReservation : ISCCancelCommitReservation, ICancelCommitReservation
    {
        /// <summary>
        /// to cancel reservation for committed number
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <returns></returns>
        public booleanResult CancelCommitReservation(string bookingCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CancelCommitReservationOperation opration = new CancelCommitReservationOperation())
                    {

                        returnParam= opration.CancelCommitReservation(bookingCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelCommitReservation");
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
                }    return returnParam;
            }
        }

    }
}
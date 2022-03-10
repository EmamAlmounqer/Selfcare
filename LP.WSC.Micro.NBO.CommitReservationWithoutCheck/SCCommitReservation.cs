using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.CommitReservationWithoutCheck
{
    public class SCCommitReservationWithoutCheck : ISCCommitReservationWithoutCheck, ICommitResrevationWithoutCheck
    {
        /// <summary>
        /// to commit reservation for new number to change
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <returns></returns>
        public CommitResult commitReservationWithoutCheck(string bookingCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode}};
            CommitResult returnParam = new CommitResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CommitReservationOperation opration = new CommitReservationOperation())
                    {
                        returnParam = opration.commitReservationWithoutCheck(bookingCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "commitReservationWithoutCheck");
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
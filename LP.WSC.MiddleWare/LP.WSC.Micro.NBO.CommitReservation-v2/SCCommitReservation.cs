using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.CommitReservationV2
{
    public class SCCommitReservation : ISCCommitReservation,ICommitReservation
    {
        /// <summary>
        /// to commit reservation 
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <returns></returns>
        public CommitResult commitReservation(string bookingCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode } };
            CommitResult returnParam = new CommitResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CommitReservationOperation opration = new CommitReservationOperation())
                    {
                        returnParam= opration.commitReservation(bookingCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "commitReservation");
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
        /// <summary>
        /// commit reservation for MNP number
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <param name="externalNumber">number to Port In</param>
        /// <param name="Operator">the operator for external number</param>
        /// <returns></returns>
        public CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "bookingCode", bookingCode }, { "externalNumber", externalNumber }, { "Operator", Operator } };
            CommitResult returnParam = new CommitResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CommitReservationOperation opration = new CommitReservationOperation())
                    {
                        returnParam = opration.commitReservationForMNP(bookingCode, externalNumber, Operator);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "commitReservationForMNP");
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
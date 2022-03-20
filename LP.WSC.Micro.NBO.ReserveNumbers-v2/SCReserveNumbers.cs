using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.ReserveNumbers
{
    [CustomInspectorBehavior]
    public class SCReserveNumbers : ISCReserveNumbersV2,IReserveNumbersV2
    {
        /// <summary>
        /// initial reservation for phone number
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <param name="lang">language</param>
        /// <returns></returns>
        public ReservationResponse Reservation(string MSISDN, string lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            ReservationResponse returnParam = new ReservationResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {
                        returnParam= opration.Reservation(MSISDN,lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Reservation");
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
                catch (LoginIdExpireException)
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
        /// initial reservation for random number for MNp
        /// </summary>
        /// <param name="externalNumber">number to Port In</param>
        /// <param name="operatorId">the operator for external number</param>
        /// <param name="lang">language</param>
        /// <returns></returns>
        public ReservationRandomResponse ReserveRandomForMNP(string externalNumber, int operatorId, string lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "externalNumber", externalNumber },  { "operatorId", operatorId } };
            ReservationRandomResponse returnParam = new ReservationRandomResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {

                        returnParam = opration.ReserveRandomForMNP(externalNumber, operatorId, lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReserveRandomForMNP");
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
                catch (LoginIdExpireException)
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
        /// to extend the reservation period
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <param name="ExtendDays">number of days to extend</param>
        /// <returns></returns>
        public booleanResult ExtendReservations(string MSISDN,int ExtendDays)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            param.Add("ExtendDays", ExtendDays);
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {
                        return opration.ExtendReservations(MSISDN, ExtendDays);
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
                catch (LoginIdExpireException)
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
        /// to reserve random number 
        /// </summary>
        /// <returns></returns>
        public ReservationRandomDetailsResponse ReservRandomNumber()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {  };
            ReservationRandomDetailsResponse returnParam = new ReservationRandomDetailsResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ReserveNumbersOperation opration = new ReserveNumbersOperation())
                    {

                        returnParam = opration.ReservRandomNumber();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReservRandomNumber");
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
                catch (LoginIdExpireException)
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
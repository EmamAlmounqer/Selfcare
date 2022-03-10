using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.ReserveNumbers
{
    public class SCReserveNumbers : ISCReserveNumbers, IReserveNumbers
    {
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
#pragma warning disable CS0168 // Variable is declared but never used
                catch (LoginIdExpireException e)
#pragma warning restore CS0168 // Variable is declared but never used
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
#pragma warning disable CS0168 // Variable is declared but never used
                catch (LoginIdExpireException e)
#pragma warning restore CS0168 // Variable is declared but never used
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
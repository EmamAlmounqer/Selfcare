using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.GetBookedNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.GetBookedNumbers
{
    public class SCGetBookedNumbers : ISCGetBookedNumbers
    {
        public CommitedBookingNumbersResponse GetUserCommitedBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            

            CommitedBookingNumbersResponse returnParam = new CommitedBookingNumbersResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {

                        returnParam = opration.GetUserCommitedBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserCommitedBookingNumbers");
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

        public InitialBookingNumbersResponse GetUserInitialBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            InitialBookingNumbersResponse returnParam = new InitialBookingNumbersResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {
                 
                        returnParam= opration.GetUserInitialBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserInitialBookingNumbers");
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

        public IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();


            IsUserCommitedBookingNumbers returnParam = new IsUserCommitedBookingNumbers();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetBookedNumbersOperation opration = new GetBookedNumbersOperation())
                    {

                        returnParam = opration.IsUserCommitedBookingNumbers();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "IsUserCommitedBookingNumbers");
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
using System;
using System.Collections.Generic;

using LP.WSC.Core.General;

using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContact.Termination;
using System.ServiceModel;
using System.ServiceModel.Activation;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.TerminationV2
{
  
    public class SCTermination : ISCTermination, ITermination
    {
        public booleanResult CancelTermination()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminationOperation opration = new TerminationOperation())
                    {
                        returnParam = opration.CancelTermination();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelTermination");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return returnParam;
                }
                catch (Exception ex)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //          returnParam.Response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }

        public booleanResult ScheduleAccountTermination()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminationOperation opration = new TerminationOperation())
                    {
                        returnParam = opration.ScheduleAccountTermination();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ScheduleAccountTermination");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return returnParam;
                }
                catch (Exception ex)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //          returnParam.Response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }

        public booleanResult TerminationAccount()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {  };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminationOperation opration = new TerminationOperation())
                    {
                        returnParam = opration.TerminationAccount();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "TerminationAccount");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return returnParam;
                }
                catch (Exception ex)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //          returnParam.Response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }

        public booleanResult TerminationReason(string email, string reason)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "email", email }, { "reason", reason } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TerminationOperation opration = new TerminationOperation())
                    {
                        returnParam = opration.TerminationReason(email,reason);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "TerminationReason");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return returnParam;
                }
                catch (Exception ex)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //          returnParam.Response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
    }
}
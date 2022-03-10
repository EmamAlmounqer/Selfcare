using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.UpdateEmail;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.UpdateEmail
{
    public class SCUpdateEmail : ISCUpdateEmail, IUpdateEmail
    {
        /// <summary>
        /// to request update email
        /// </summary>
        /// <param name="newEmail">new enail address</param>
        /// <returns></returns>
        public booleanResult UpdateEmailRequest(string newEmail)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "newEmail", newEmail } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UpdateEmailOperation opration = new UpdateEmailOperation())
                    {
                        returnParam = opration.UpdateEmailRequest(newEmail);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateEmailRequest");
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
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
        /// <summary>
        ///  confirm update email request
        /// <param name="code">code to verify the user</param>
        /// <param name="oldEmail">old email address</param>
        /// <returns></returns>
        public booleanResult ConfirmUpdateEmail(string code, string oldEmail)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Code", code } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UpdateEmailOperation opration = new UpdateEmailOperation())
                    {
                        returnParam = opration.ConfirmUpdateEmail(code, oldEmail);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmUpdateEmail");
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
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// cancel update email request
        /// </summary>
        /// <param name="newEmail">new email address</param>
        /// <returns></returns>
        public booleanResult CancelEmailRequest(string newEmail)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "newEmail", newEmail } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UpdateEmailOperation opration = new UpdateEmailOperation())
                    {
                        returnParam = opration.CancelEmailRequest(newEmail);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelEmailRequest");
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
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
    }
}
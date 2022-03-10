using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetUserProfile;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetUserProfile
{
    public class SCGetUserProfile : ISCGetUserProfileV2,IGetUserProfileV2
    {
        /// <summary>
        /// to get user information
        /// </summary>
        /// <returns></returns>
        public LoginData GetUserProfile()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            LoginData returnParam = new LoginData();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUserProfileOperation opration = new GetUserProfileOperation())
                    {       
                        returnParam= opration.GetUserProfile();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserProfile");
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
        /// to get user flow status
        /// </summary>
        /// <returns></returns>
        public GetFlowStatusResponse GetFlowStatus()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();


            GetFlowStatusResponse returnParam = new GetFlowStatusResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUserProfileOperation opration = new GetUserProfileOperation())
                    {

                        returnParam = opration.GetFlowStatus();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetFlowStatus");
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

        public booleanResult SetFlowStatusFlag(string flagCode, bool value)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "FlagCode", flagCode }, { "Value", value } };


            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUserProfileOperation opration = new GetUserProfileOperation())
                    {

                        returnParam = opration.SetFlowStatusFlag(flagCode,value);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SetFlowStatusFlag");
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.RegisterCCWVerify
{
    public class SCRegisterCCWVerify : ISCRegisterCCWVerify_v2,IRegisterCCWVerify_v2
    {
        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS,string fortResponse)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS } , { "CustomerName", fortResponse } };

            RegisterCreditCardWithVerificationResults returnParam = new RegisterCreditCardWithVerificationResults();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {

                        returnParam = opration.RegisterCCWVerifyPayFort(ALIAS, fortResponse);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RegisterCCWVerify");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.ToString());
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status,string fortResponse)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {{ "orderId", orderId },{ "status", status }};

            ConfirmRegisterCreditCardWithVerificationResult returnParam = new ConfirmRegisterCreditCardWithVerificationResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {

                        returnParam = opration.ConfirmRegisterCreditCardWithVerificationPayFort(orderId, status, fortResponse);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmRegisterCCWVerify");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.ToString());
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ALIAS", ALIAS }, { "fortResponse", fortResponse }};

            CheckCCEligibilityResult returnParam = new CheckCCEligibilityResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (RegisterCCWVerifyOperation opration = new RegisterCCWVerifyOperation())
                    {

                        returnParam = opration.CheckCCEligibility(ALIAS, fortResponse);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckCCEligibility");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.ToString());
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
    }
}
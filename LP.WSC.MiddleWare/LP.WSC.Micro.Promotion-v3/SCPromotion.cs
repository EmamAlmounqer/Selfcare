using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Promotion;

namespace LP.WSC.Micro.PromotionV3
{
    public class SCPromotion : ISCPromotionV2, IPromotionV2
    {
        public ValidatePromoCode RedeemPromoCode(string promoCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "PromoCode", promoCode }};

            ValidatePromoCode returnParam = new ValidatePromoCode();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PromotionOperation opration = new PromotionOperation())
                    {
                        returnParam = opration.RedeemPromoCode(promoCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RedeemPromoCode");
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
                    return returnParam;
                }
            }
        }

        public ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "PromoCode", promoCode }, { "idNumber", idNumber } };

            ValidateAndReservePromoCodeResponse returnParam = new ValidateAndReservePromoCodeResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PromotionOperation opration = new PromotionOperation())
                    {
                        returnParam = opration.ValidateAndReservePromoCode(promoCode,idNumber);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ValidateAndReservePromoCode");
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
                    return returnParam;
                }
            }
        }

        public ValidatePromoCode ValidatePromoCode(string promoCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "PromoCode", promoCode } };

            ValidatePromoCode returnParam = new ValidatePromoCode();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PromotionOperation opration = new PromotionOperation())
                    {
                        returnParam = opration.ValidatePromoCode(promoCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ValidatePromoCode");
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
                    return returnParam;
                }
            }
        }
    }
}
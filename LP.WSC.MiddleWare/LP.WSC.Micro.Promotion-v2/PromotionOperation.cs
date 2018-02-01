using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;

using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;

namespace LP.WSC.Micro.PromotionV2
{
    public class PromotionOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private Promotion PromotionObj = new Promotion();

        public ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber)
        {
            ValidateAndReservePromoCodeResponse Response = new ValidateAndReservePromoCodeResponse();
            string Email = string.Empty;
            int code = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                int blockDurationInMin = 0;
                if (Core.Utilites.CommonUtilites.CheckIsBlocked(Convert.ToInt32(ClientContext.Instance["RegId"]), Core.Utilites.BusinessProcess.ValidateAndReservePromoCode, out blockDurationInMin))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Blocked].Result;
                    return Response;
                }
                string DeviceID = DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                Response.Promotion = PromotionObj.ValidateAndReservePromoCode(promoCode, idNumber, DeviceID, Convert.ToInt32(ClientContext.Instance["RegId"]), out code);

                if (code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else if (code == -1)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                    return Response;
                }
                else if (code == -2 || code == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;
                    return Response;
                }
                //else if (code == -3)
                //{
                //    Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;
                //    return Response;
                //}
                else if (code == -4)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Youalreadyusedthispromocode].Result;
                    return Response;
                }
                else if (code == -5)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Youhavetobeover21yearsoldtosignup].Result;
                    return Response;
                }
                else if (code == -6)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.YouneedavalidEmiratesIDtovalidatethepromocode].Result;
                    return Response;
                }
                else if (code == -7)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.ThisPromoIsNotCompatibleWithAppVersion].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public ValidatePromoCode RedeemPromoCode(string promoCode)
        {
            ValidatePromoCode Response = new ValidatePromoCode();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                Response.Promotion = promotion.RedeemPromoCode(promoCode, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }
        public ValidatePromoCode ValidatePromoCode(string promoCode)
        {
            ValidatePromoCode Response = new ValidatePromoCode();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                Response.Promotion = promotion.ValidatePromoCode(promoCode, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

    }
}
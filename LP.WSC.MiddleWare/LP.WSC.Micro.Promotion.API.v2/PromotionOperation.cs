using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;

using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.Promotion.API.v2
{
    public class PromotionOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private Promotion PromotionObj = new Promotion();

        //public ValidateAndReservePromoCodeResponseV5 ValidateAndReservePromoCode(string promoCode, string idNumber, string MSISDN)
        //{
        //    ValidateAndReservePromoCodeResponseV5 Response = new ValidateAndReservePromoCodeResponseV5();
        //    string Email = string.Empty;
        //    int code = 0;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]); 
        //        int blockDurationInMin = 0;
        //        if (Core.Utilites.CommonUtilites.CheckIsBlocked(RegID, Core.Utilites.BusinessProcess.ValidateAndReservePromoCode, out blockDurationInMin))
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.Blocked].Result;
        //            return Response;
        //        }
        //        string DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
        //        Response.Promotion = PromotionObj.ValidateAndReservePromoCode(promoCode, idNumber, DeviceID, RegID, out code);

        //        if (code == 0)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return Response;
        //        }
        //        else if (code == -1)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
        //            return Response;
        //        }
        //        else if (code == -2 || code == -3)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;
        //            return Response;
        //        }
        //        //else if (code == -3)
        //        //{
        //        //    Response.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;
        //        //    return Response;
        //        //}
        //        else if (code == -4)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.Youalreadyusedthispromocode].Result;
        //            return Response;
        //        }
        //        else if (code == -5)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.Youhavetobeover21yearsoldtosignup].Result;
        //            return Response;
        //        }
        //        else if (code == -6)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.YouneedavalidEmiratesIDtovalidatethepromocode].Result;
        //            return Response;
        //        }
        //        else
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //            return Response;
        //        }
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }

        //}

        public booleanResult RedeemPromoCode(string promoCode, string MSISDN)
        {
            booleanResult Response = new booleanResult();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = promotion.RedeemPromoCode(promoCode, RegID);
               // Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }
        public ValidatePromoCodeV5 ValidatePromoCode(string MSISDN, string promoCode)
        {
            ValidatePromoCodeV5 Response = new ValidatePromoCodeV5();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]); 
                Response.Promotion = promotion.ValidatePromoCode(promoCode, RegID, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public GetPromoResult Code(string MSISDN)
        {
            GetPromoResult Result = new GetPromoResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (BookedNumberDetails != null)
                {
                    PromoForLater UserPromoDetails = db.PromoForLater.FirstOrDefault(x => x.ID == BookedNumberDetails.ID && x.RegID == BookedNumberDetails.RegId);
                   
                    if (UserPromoDetails != null)
                    {
                        Result.PromoCode = UserPromoDetails.PromoCodeID.ToString();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                    return Result;
                }

            }

        }

        public booleanResult Code(string MSISDN, string Code)
        {
            booleanResult Result = new booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                Convert.ToInt16(Code);
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (BookedNumberDetails != null)
                {
                    PromoForLater UserPromoDetails = new PromoForLater()
                    {
                        BookedNumberID=BookedNumberDetails?.ID??0,
                        PromoCodeID = Convert.ToInt16(Code),
                        RegID = BookedNumberDetails?.RegId??0

                    };
                    db.PromoForLater.Add(UserPromoDetails);
                    db.SaveChanges();
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                    return Result;
                }

            }

        }


    }
}
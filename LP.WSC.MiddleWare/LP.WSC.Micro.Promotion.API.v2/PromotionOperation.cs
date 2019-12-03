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

        public booleanResult RedeemPromoCode(string MSISDN, string promoCode)
        {
            booleanResult Response = new booleanResult();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null)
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
        public ValidatePromoCodeV5 ValidatePromoCode(string MSISDN = null, string promoCode = null)
        {
            ValidatePromoCodeV5 Response = new ValidatePromoCodeV5();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null /*&& ClientContext.Instance["Email"] != null*/)
            {

                //promoCode = ClientContext.Instance["PromoCode"];
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = promotion.ValidatePromoCode(MSISDN, promoCode, RegID, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public GetPromoResult GetPromoCode(string MSISDN)
        {
            PromoCode PromoDetails = null;
            GetPromoResult Result = new GetPromoResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!string.IsNullOrWhiteSpace(MSISDN) && !MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails;
                if (ClientContext.Instance["MSISDN"] != null || MSISDN != null)
                {
                    BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true);
                    if (BookedNumberDetails == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        return Result;
                    }
                }

                PromoForLater UserPromoDetails = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(x => x.RegID == regId && x.IsReserved == true);
                if (UserPromoDetails != null)
                    PromoDetails = db.PromoCode.FirstOrDefault(x => x.ID == UserPromoDetails.PromoCodeID);
                else
                    Result.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;

                if (UserPromoDetails != null && PromoDetails != null)
                {
                    //Result.PromoCode = PromoDetails.Code;
                    //if (PromoDetails.MaxNumberOfUses == 0 || db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == PromoDetails.PromoID) + db.RedeemedPromotion.Count(z => z.PromoCodeID == PromoDetails.PromoID) < PromoDetails.MaxNumberOfUses)
                    //{
                    Result.PromoCode = PromoDetails.Code;
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;

                    //}
                    //else
                    //{
                    //    Result.PromoCode = string.Empty;
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    return Result;
                    //}


                }
                else
                {
                    Result.PromoCode = string.Empty;
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }

                // return Result;




            }

        }

        public booleanResult Code(string MSISDN, string Code)
        {
            Booked_Numbers BookedNumberDetails = new Booked_Numbers();
            booleanResult Result = new booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!string.IsNullOrWhiteSpace(MSISDN) && !MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true);
                    if (BookedNumberDetails == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        return Result;
                    }
                }

                PromoCode PromoDetails = db.PromoCode.FirstOrDefault(x => x.Code == Code);

                if (PromoDetails != null)
                {
                    if (db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == PromoDetails.ID) >= PromoDetails.MaxNumberOfUses && PromoDetails.MaxNumberOfUses != 0)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return Result;
                    }

                    PromoForLater IfHadpromo = db.PromoForLater.FirstOrDefault(x => x.RegID == regId);
                    foreach (var code in db.PromoForLater.Where(x => x.RegID == regId && x.PromoCodeID != PromoDetails.ID).ToList())
                    {
                        code.IsReserved = false;
                    }
                    if (IfHadpromo == null)
                    {
                        PromoForLater UserPromoDetails = new PromoForLater()
                        {
                            BookedNumberID = BookedNumberDetails?.ID ?? 0,
                            PromoCodeID = PromoDetails.ID,
                            IsReserved = true,
                            RegID = regId

                        };
                        db.PromoForLater.Add(UserPromoDetails);

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }
                    else
                    {
                        IfHadpromo.BookedNumberID = BookedNumberDetails?.ID ?? 0;
                        IfHadpromo.PromoCodeID = PromoDetails.ID;
                        IfHadpromo.RegID = regId;
                        IfHadpromo.IsReserved = true;

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }
                    db.SaveChanges();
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

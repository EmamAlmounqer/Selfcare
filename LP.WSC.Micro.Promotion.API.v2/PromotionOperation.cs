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
using LP.WSC.Core.POPlanServices;
//using LP.WSC.NobillCommunicator.VMNobillAPIs;
//using LP.WSC.NobillCommunicator;
using System.Data.SqlClient;
using LP.WSC.NobillCommunicator;
using System.Text.RegularExpressions;
using System.Globalization;

namespace LP.WSC.Micro.Promotion.API.v2
{
    public class PromotionOperation : OperationBase
    {
        private int DefaultProduct = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        private string adjustmenttypeForAutoTopUp = System.Configuration.ConfigurationManager.AppSettings["adjustmenttypeForAutoTopUp"];
        private string adjustmenttypeForTopUp = System.Configuration.ConfigurationManager.AppSettings["adjustmenttypeForTopUp"];
        private string Currency = System.Configuration.ConfigurationManager.AppSettings["Currency"];
        private string AppBonus_Credit = System.Configuration.ConfigurationManager.AppSettings["AppBonus_Credit"].ToString();
        private string STW_RO1 = System.Configuration.ConfigurationManager.AppSettings["STW_RO1"].ToString();
        private string TopupBonusAdjustmentReason = System.Configuration.ConfigurationManager.AppSettings["TopupBonusAdjustmentReason"].ToString();
        private string CashBackAdjustmentReason = System.Configuration.ConfigurationManager.AppSettings["CashBackAdjustmentReason"].ToString();
        private string TopupBonusPercent = System.Configuration.ConfigurationManager.AppSettings["TopupBonusPercent"].ToString();
        private string CashBackPercent = System.Configuration.ConfigurationManager.AppSettings["CashBackPercent"].ToString();
        private string STW_RO1additional_info = System.Configuration.ConfigurationManager.AppSettings["STW_RO1additional_info"].ToString();
        private int STW_RO1Amount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("STW_RO1Amount") ?? "1");
        private bool AllowedPreprodEvent = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AllowedPreprodEvent"]);
        private int ExpiryInDays = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryInDays"]);
        private int MGMExpiryPeriodInMin = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MGMExpiryPeriodInMin"]);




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
                Response = promotion.RedeemPromoCode(promoCode, RegID, MSISDN);
                // Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }
        public ValidatePromoCodeV5 ValidatePromoCode(bool Is5G = false, string MSISDN = null, string promoCode = null)
        {
            ValidatePromoCodeV5 Response = new ValidatePromoCodeV5();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null /*&& ClientContext.Instance["Email"] != null*/)
            {

                //promoCode = ClientContext.Instance["PromoCode"];
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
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
                PromoForLater UserPromoDetails = null;
                Booked_Numbers BookedNumberDetails;
                if (ClientContext.Instance["MSISDN"] != null || MSISDN != null)
                {
                    BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    if (BookedNumberDetails == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        return Result;
                    }
                    else
                    {
                        UserPromoDetails = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(x => x.RegID == regId && x.IsReserved == true && x.BookedNumberID == BookedNumberDetails.ID);
                    }
                }

                if (MSISDN == null)
                {
                    UserPromoDetails = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(x => x.RegID == regId && x.IsReserved == true);
                }


                if (UserPromoDetails != null)
                {
                    PromoDetails = db.PromoCode.FirstOrDefault(x => x.ID == UserPromoDetails.PromoCodeID);

                    if (PromoDetails.IsMGM == true && UserPromoDetails.ReservationTime != null)
                    {
                        if (UserPromoDetails.ExpiryTime <= DateTime.Now)
                        {
                            Result.PromoCode = string.Empty;
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                    }
                }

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
            int FatherRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!string.IsNullOrWhiteSpace(MSISDN) && !MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (BookedNumberDetails == null)
                    {
                        BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && /*x.RegId == regId &&*/ (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        if (BookedNumberDetails == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                            return Result;
                        }
                        else
                        {
                            regId = BookedNumberDetails.RegId ?? 0;
                        }
                    }
                }
                else
                {
                    BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                }

                PromoCode PromoDetails = db.PromoCode.Include("ExtraPromoCode").FirstOrDefault(x => x.Code == Code && x.ExpiryDate >= DateTime.Now);
                if (PromoDetails != null)
                {
                    if (db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == PromoDetails.ID) >= PromoDetails.MaxNumberOfUses && PromoDetails.MaxNumberOfUses != 0 && PromoDetails.MaxNumberOfUses != -1)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return Result;
                    }
                    var lstCustomerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).ToList();
                    bool isChildRedeemedPromotion = false;
                    //foreach (CustomerAgeRange oCustomerAgeRange in lstCustomerAgeRange)
                    //{
                    //    isChildRedeemedPromotion = db.RedeemedPromotion.Any(x => x.PromoCodeID == PromoDetails.ID && x.RegID == oCustomerAgeRange.SubRegId);
                    //}
                    //#1 add PromoForLater in case have CustomerAgeRange , put BookedNumberID from CustomerAgeRange
                    PromoForLater IfHadpromo = db.PromoForLater.FirstOrDefault(x => x.RegID == regId);
                    foreach (var code in db.PromoForLater.Where(x => x.RegID == regId && x.PromoCodeID != PromoDetails.ID).ToList())
                    {
                        var promocode = db.PromoCode.Include("ExtraPromoCode").FirstOrDefault(x => x.ID == code.PromoCodeID);
                        var oCustomersOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == regId && x.PromotionId == promocode.PromoID && x.PluginCode == promocode.PluginCode);
                        if (oCustomersOffers != null)
                        {
                            var lstExtraPromoCode = promocode.ExtraPromoCode.ToList();
                            foreach (ExtraPromoCode item in lstExtraPromoCode)
                            {
                                var oExtraCustomersOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == regId && x.PromotionId == item.PromoID && x.PluginCode == item.PluginCode);
                                if (oExtraCustomersOffers != null)
                                    db.CustomersOffers.Remove(oExtraCustomersOffers);
                            }
                            db.SaveChanges();
                            db.CustomersOffers.Remove(oCustomersOffers);
                            db.SaveChanges();
                        }
                        code.IsReserved = false;
                    }
                    if (IfHadpromo == null && !isChildRedeemedPromotion)
                    {
                        PromoForLater UserPromoDetails = new PromoForLater()
                        {
                            BookedNumberID = BookedNumberDetails?.ID ?? 0,
                            PromoCodeID = PromoDetails.ID,
                            IsReserved = true,
                            RegID = regId

                        };
                        if (PromoDetails != null && PromoDetails.IsMGM == true)
                        {
                            //UserPromoDetails.ReservationTime = DateTime.Now;
                            //UserPromoDetails.ExpiryTime = DateTime.Now.AddMinutes(MGMExpiryPeriodInMin);

                            try
                            {
                                NotificationEngine notification = new NotificationEngine();
                                List<EventParam> parameterList = new List<EventParam>();
                                parameterList = new List<EventParam>();
                                parameterList.Add(new EventParam() { Name = "MGMCode", Value = PromoDetails.Code });
                                notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                            }

                            catch (Exception e)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);

                            }
                        }
                        db.PromoForLater.Add(UserPromoDetails);

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }
                    else if (IfHadpromo != null && !isChildRedeemedPromotion)
                    {
                        //#2
                        IfHadpromo.BookedNumberID = BookedNumberDetails?.ID ?? 0;
                        IfHadpromo.PromoCodeID = PromoDetails.ID;
                        IfHadpromo.RegID = regId;
                        IfHadpromo.IsReserved = true;
                        if (PromoDetails != null && PromoDetails.IsMGM == true)
                        {
                            //IfHadpromo.ReservationTime = DateTime.Now;
                            //IfHadpromo.ExpiryTime = DateTime.Now.AddMinutes(MGMExpiryPeriodInMin);
                            try
                            {
                                NotificationEngine notification = new NotificationEngine();
                                List<EventParam> parameterList = new List<EventParam>();
                                parameterList = new List<EventParam>();
                                parameterList.Add(new EventParam() { Name = "MGMCode", Value = PromoDetails.Code });
                                notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                            }

                            catch (Exception e)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);

                            }
                        }

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;

                    }
                    db.SaveChanges();
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                    return Result;
                }

            }

        }

        public booleanResult RedeemEventPromotion(string EventName, string MSISDN, string Code)
        {
            booleanResult Response = new booleanResult();
            ResponseCode responseCode;
            if (ClientContext.Instance != null)
            {
                PromotionRequest promoRequest = new PromotionRequest();
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                if (Code != null)
                {

                    string[] strList = Code.Split('_');

                    List<string> PromoDetailsList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromoDetailsList.Add(strList[i].Trim());
                    }

                    using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                    {
                        client.RedeemPromotion(GetProductCodeByMSISDN(RegID, MSISDN), Convert.ToInt16(PromoDetailsList[0]), PromoDetailsList[1], MSISDN, null, null);
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    };


                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                    return Response;
                }



            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }
        }

        public List<AvailableEventsPromotionResponse> GetAvailableEventsPromotion(string EventName, string MSISDN, out ResponseResult ListResult)
        {
            List<AvailableEventsPromotionResponse> Response = new List<AvailableEventsPromotionResponse>();
            ResponseCode responseCode;

            LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionDetails[] _promotionDetails = null;
            if (ClientContext.Instance != null)
            {
                WSCEntities db = new WSCEntities();
                //List<AvailableEventsLookUps> availableEventsLookUps = db.AvailableEventsLookUps.Where(x => x.EventName.ToLower() == EventName.ToLower()).ToList();
                List<AvailableEventsLookUps> availableEventsLookUps = db.AvailableEventsLookUps/*.Include("AvailableEventParams")*/.Where(x => x.EventName.ToLower() == EventName.ToLower()).OrderByDescending(p => p.OrderId).ToList();
                if (availableEventsLookUps != null && availableEventsLookUps.Count > 0)
                {


                    int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    //--------------------------------------Number Detail -------------------------------------------

                    MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    Booked_Numbers numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == RegID);
                    if (numberDetails == null)
                    {
                        ListResult = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                    CustomerSubscriptionInfo currents = null;
                    Core.POPlanServices.ResultCode SREresultCode = new Core.POPlanServices.ResultCode();
                    List<int> serviceId = new List<int>();
                    //-----------------------------------------------------------------------------------------------
                    using (POPlanServices client = new POPlanServices())
                    {
                        currents = client.GetCustomerSubscriptionInfo(MSISDN, out SREresultCode);
                        serviceId = currents.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.CurrentServiceID).ToList();
                    }
                    if (availableEventsLookUps.Any(x => x.PromoNature == "CVM"))
                    {
                        using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                        {
                            _promotionDetails = client.GetCustomerPendingPromotions(MSISDN);
                        }
                    }
                    foreach (AvailableEventsLookUps Event in availableEventsLookUps)
                    {
                        if (Event.PromoNature == "Warba")
                        {
                            List<PromoCode> promocode = db.PromoCode.Include("ExtraPromoCode").ToList();
                            List<PromoForLater> promo = db.PromoForLater.Where(x => x.RegID == RegID && x.IsReserved == true).ToList();
                            if (promo != null && promo.Count > 0)
                            {
                                foreach (var _promo in promo)
                                {
                                    var promoDetails = promocode.FirstOrDefault(x => x.ID == _promo.PromoCodeID);
                                    var lstCustomerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == RegID).ToList();
                                    bool isChildRedeemedPromotion = false;
                                    foreach (CustomerAgeRange oCustomerAgeRange in lstCustomerAgeRange)
                                    {
                                        isChildRedeemedPromotion = db.RedeemedPromotion.Any(x => x.PromoCodeID == promoDetails.ID && x.RegID == oCustomerAgeRange.SubRegId);
                                    }
                                    if (!db.RedeemedPromotion.Any(x => x.PromoCodeID == promoDetails.ID && x.RegID == RegID) && !isChildRedeemedPromotion)
                                    {
                                        if (promoDetails != null && promoDetails.PluginCode == Event.plugincode && promoDetails.PromoID == Event.promoId)
                                        {
                                            using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                                            {
                                                POPlanServices POClient = new POPlanServices();
                                                var POProducts = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? "commitment");
                                                var ProductsCodes = POProducts.ConvertAll<int>(y => y.ProductCode);
                                                foreach (int ProductCode in ProductsCodes)
                                                {
                                                    bool IsAdded = false;
                                                    LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit _Promo = client.GetPromotionDetails(ProductCode, Event.promoId, Event.plugincode)?.PromotionBenefit;
                                                    if (_Promo != null)
                                                    {
                                                        _Promo.ExpiryDate = promoDetails.ExpiryDate;
                                                        AddEvent(Event, _Promo, Response);
                                                        IsAdded = true;
                                                    }

                                                    if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                                    {
                                                        foreach (var extra in promoDetails.ExtraPromoCode)
                                                        {
                                                            //Event.plugincode = extra.PluginCode;
                                                            //Event.promoId= extra.PromoID??0;
                                                            LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit _ExtraPromo = client.GetPromotionDetails(ProductCode, extra.PromoID ?? 0, extra.PluginCode)?.PromotionBenefit;
                                                            if (_ExtraPromo != null)
                                                            {
                                                                _ExtraPromo.ExpiryDate = promoDetails.ExpiryDate;
                                                                AddEvent(Event, _ExtraPromo, Response);
                                                                IsAdded = true;
                                                            }
                                                        }
                                                    }
                                                    if (IsAdded)
                                                        break;
                                                }

                                                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Response;
                                            }
                                        }
                                    }


                                }

                            }
                        }
                        else if (Event.PromoNature == "CVM")
                        {

                            if (_promotionDetails != null && _promotionDetails.Count() > 0)
                            {
                                foreach (var promodDetails in _promotionDetails)
                                {
                                    LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = promodDetails.PromotionBenefit;

                                    if (promo != null && promo.PromotionId == Event.promoId && Event.plugincode == promo.PluginCode && promo.IsAllowed /*&& promo.IsApplicable*/)
                                    {
                                        AddEvent(Event, promo, Response);

                                    }
                                }
                            }
                        }

                        else if ((Event.Type == "FreePlan" || Event.Type == "Discount") && Event.PromoNature != "CVM" && Event.PromoNature != "Warba")
                        {


                            using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                            {
                                LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = client.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);

                                if (promo != null && promo.IsAllowed && (promo.IsApplicable || Event.PromoNature == "5G"))
                                {
                                    AddEvent(Event, promo, Response);

                                }
                            }
                        }


                        else
                        {
                            AddEvent(Event, null, Response);
                        }

                    };
                    ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else
                {
                    ListResult = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                    return Response;
                }
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public void AddEvent(AvailableEventsLookUps Event, LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit Promotion, List<AvailableEventsPromotionResponse> Response)
        {
            Dictionary<string, string> PositiveParams = new Dictionary<string, string>();
            Dictionary<string, string> NegativeParams = new Dictionary<string, string>();
            string PromoDTO = null;

            if (Promotion != null && Promotion.PromotionDTO != null)
            {
                if (Promotion.PromotionDTO.Type == "AmountDiscount" || Promotion.PromotionDTO.Type == "PercentDiscount" || Promotion.PromotionDTO.Type == "VanityAmountDiscount" || Promotion.PromotionDTO.Type == "VanityPercentDiscount")
                    PromoDTO = /*"{\"Type\":" + '"' + Promotion.PromotionDTO.Type + '"' + ",\"DiscountAmount\":" +*/ Promotion.PromotionDTO.Value /*+ ",\"ExpiryDate\":" + '"' + Promotion.ExpiryDate.ToWSCFormat() + '"' + "}"*/;
                else
                    PromoDTO = Promotion.PromotionDTO.Value;
            }

            //foreach (AvailableEventParams Param in Event.AvailableEventParams)
            //{
            //    if (Param.IsPositiveAction)
            //        PositiveParams.Add(Param.ParamKey, Param.ParamValue);
            //    else
            //        NegativeParams.Add(Param.ParamKey, Param.ParamValue);
            //}


            AvailableEventsPromotionResponse AvEvents = new AvailableEventsPromotionResponse()
            {
                Type = Event.Type,
                DTO = PromoDTO,
                Code = Event.promoId.ToString() + '_' + Event.plugincode,
                MediaType = Event.MediaType,
                PositiveAction = Event.PositiveAction,
                NegativeAction = Event.NegativeAction,
                PositiveExtras = PositiveParams,
                NegativeExtras = NegativeParams,
                OrderID = Event.OrderId ?? 0
            };
            Response.Add(AvEvents);
        }

        public List<AvailableEventsResponse> AvailableEvents(string EventName, string MSISDN, out ResponseResult ListResult)
        {
            List<AvailableEventsResponse> Response = new List<AvailableEventsResponse>();
            ResponseCode responseCode;

            if (ClientContext.Instance != null)
            {
                //List<AvailableEventsLookUps_Preprod> availableEventsLookUps_Preprod = null;
                List<AvailableEventsLookUps> availableEventsLookUps = null;
                WSCEntities db = new WSCEntities();
                //if (AllowedPreprodEvent)
                //    availableEventsLookUps_Preprod = db.AvailableEventsLookUps_Preprod.Where(x => x.EventName.ToLower() == EventName.ToLower()).ToList();
                //else
                availableEventsLookUps = db.AvailableEventsLookUps.Where(x => x.EventName.ToLower() == EventName.ToLower()).ToList();

                //if (AllowedPreprodEvent)
                //{
                //    if (availableEventsLookUps_Preprod != null && availableEventsLookUps_Preprod.Count > 0)
                //    {


                //        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                //        //--------------------------------------Number Detail -------------------------------------------

                //        MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                //        Booked_Numbers numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == RegID);
                //        if (numberDetails == null)
                //        {
                //            ListResult = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                //            return Response;
                //        }
                //        CustomerSubscriptionInfo currents = null;
                //        Core.POPlanServices.ResultCode SREresultCode = new Core.POPlanServices.ResultCode();
                //        List<int> serviceId = new List<int>();
                //        //-----------------------------------------------------------------------------------------------
                //        using (POPlanServices client = new POPlanServices())
                //        {
                //            currents = client.GetCustomerSubscriptionInfoSREOnly(MSISDN, out SREresultCode); // use the ser one 
                //            if (currents.CustomerServices != null)
                //                serviceId = currents.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.CurrentServiceID).ToList();
                //            else
                //            {
                //                AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                {
                //                    Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                    DTO = new Dictionary<string, dynamic> { { "ContantType", null }, { "Status", SubscribtionStatus.NotEligible.ToString() }, { "PromoExpiryDate", null }, { "CurrentValidityInDays", 0 }, { "ExtensionValidityInDays", 0 } },
                //                    Code = null,
                //                    MediaType = null
                //                };
                //                Response.Add(AvEvents);
                //                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                //                return Response;
                //            }


                //            if (EventName == "cvmpromotion_content2xvalidity")
                //            {
                //                LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = new PromotionService.svc.PromotionBenefit();
                //                List<LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit> ListOfEvaluatePromo = new List<PromotionService.svc.PromotionBenefit>();
                //                //foreach (AvailableEventsLookUps_Preprod Event in availableEventsLookUps_Preprod)
                //                //{
                //                //    using (PromotionService.svc.PromotionServiceClient PromotionClient = new PromotionService.svc.PromotionServiceClient())
                //                //    {
                //                //        promo = PromotionClient.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);
                //                //        if (promo != null)
                //                //            ListOfEvaluatePromo.Add(promo);
                //                //    }
                //                //}


                //                if (ListOfEvaluatePromo != null && ListOfEvaluatePromo.Count > 0)
                //                {
                //                    LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit Eligablipromo = ListOfEvaluatePromo.FirstOrDefault(x => x.IsAllowed);
                //                    if (Eligablipromo != null)
                //                    {
                //                        //Activa Case 

                //                        var CurrentSubscription = currents.CustomerServices.FirstOrDefault(x => x.ServiceChargingType == eServiceChargingType.Promotion && x.ServiceCategory == eServiceCategory.Content);
                //                        if (CurrentSubscription != null)
                //                        {
                //                            AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                            {
                //                                Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                                DTO = new Dictionary<string, dynamic> { { "ContantType", CurrentSubscription.ServiceType }, { "Status", SubscribtionStatus.Active.ToString() }, { "PromoExpiryDate", Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() }, { "CurrentValidityInDays", CurrentSubscription.DurationInDays }, { "ExtensionValidityInDays", Eligablipromo.ExtensionPeriodInDays } },
                //                                Code = Eligablipromo.PromotionId + "_" + Eligablipromo.PluginCode,
                //                                MediaType = null
                //                            };
                //                            Response.Add(AvEvents);
                //                        }
                //                        else
                //                        {
                //                            Core.POPlanServices.ResultCode ExpiredResultCode = new Core.POPlanServices.ResultCode();
                //                            var freePlansServicesWithExpiredPromo = client.GetNextRenewablePlansPriceWithOptions(MSISDN, true, true, out ExpiredResultCode);
                //                            foreach (var freePlansService in freePlansServicesWithExpiredPromo.Promotions)
                //                            {

                //                                if (freePlansService.FreePlan != null && (freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString()))
                //                                {
                //                                    if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                //                                    { //InActive  Case 
                //                                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                                        {
                //                                            Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                                            DTO = new Dictionary<string, dynamic> { { "ContantType", freePlansService.FreePlan.Type }, { "Status", SubscribtionStatus.Inactive.ToString() }, { "PromoExpiryDate", Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() }, { "CurrentValidityInDays", freePlansService.FreePlan.PromotionDuration - freePlansService.ExtensionPeriodInDays }, { "ExtensionValidityInDays", freePlansService.ExtensionPeriodInDays } },
                //                                            Code = freePlansService.PromotionId + "_" + freePlansService.PluginCode,
                //                                            MediaType = null
                //                                        };
                //                                        Response.Add(AvEvents);
                //                                    }
                //                                    else if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.Expired && freePlansService.IsAllowed)
                //                                    {// Expired Case
                //                                        int ExtensionValidityInDays = 0;
                //                                        if (freePlansService.PluginCode == "3MonthsValidity")
                //                                            ExtensionValidityInDays = 90;
                //                                        else
                //                                            ExtensionValidityInDays = 180;
                //                                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                                        {
                //                                            Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                                            DTO = new Dictionary<string, dynamic> { { "ContantType", "" }, { "Status", SubscribtionStatus.Expired.ToString() }, { "PromoExpiryDate", Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() }, { "CurrentValidityInDays", 0 }, { "ExtensionValidityInDays", ExtensionValidityInDays } },
                //                                            Code = freePlansService.PromotionId + "_" + freePlansService.PluginCode,
                //                                            MediaType = null
                //                                        };
                //                                        Response.Add(AvEvents);
                //                                    }
                //                                }
                //                                else
                //                                {
                //                                    // Expired Case
                //                                    int ExtensionValidityInDays = 0;
                //                                    if (Eligablipromo.PluginCode == "3MonthsValidity")
                //                                        ExtensionValidityInDays = 90;
                //                                    else
                //                                        ExtensionValidityInDays = 180;
                //                                    AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                                    {
                //                                        Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                                        DTO = new Dictionary<string, dynamic> { { "ContantType", "" }, { "Status", SubscribtionStatus.Expired.ToString() }, { "PromoExpiryDate", Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() }, { "CurrentValidityInDays", 0 }, { "ExtensionValidityInDays", ExtensionValidityInDays } },
                //                                        Code = Eligablipromo.PromotionId + "_" + Eligablipromo.PluginCode,
                //                                        MediaType = null
                //                                    };
                //                                    Response.Add(AvEvents);
                //                                    break;
                //                                }
                //                            }
                //                        }
                //                    }
                //                    else
                //                    {
                //                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                        {
                //                            Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                            DTO = new Dictionary<string, dynamic> { { "ContantType", null }, { "Status", SubscribtionStatus.NotEligible.ToString() }, { "PromoExpiryDate", null }, { "CurrentValidityInDays", 0 }, { "ExtensionValidityInDays", 0 } },
                //                            Code = null,
                //                            MediaType = null
                //                        };
                //                        Response.Add(AvEvents);
                //                    }


                //                }
                //                else
                //                {
                //                    AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                    {
                //                        Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                        DTO = new Dictionary<string, dynamic> { { "ContantType", null }, { "Status", SubscribtionStatus.NotEligible.ToString() }, { "PromoExpiryDate", null }, { "CurrentValidityInDays", 0 }, { "ExtensionValidityInDays", 0 } },
                //                        Code = null,
                //                        MediaType = null
                //                    };
                //                    Response.Add(AvEvents);
                //                }

                //            }
                //            else if (EventName == "cvmpromotion_50off380plan")
                //            {
                //                foreach (AvailableEventsLookUps_Preprod Event in availableEventsLookUps_Preprod)
                //                {
                //                    using (PromotionService.svc.PromotionServiceClient client2 = new PromotionService.svc.PromotionServiceClient())
                //                    {
                //                        var promo = client2.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);

                //                        if (promo != null && promo.IsAllowed & promo.IsApplicable)
                //                        {
                //                            AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                            {
                //                                Type = availableEventsLookUps_Preprod.FirstOrDefault().Type,
                //                                DTO = new Dictionary<string, dynamic> { { "PlanPrice", promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PlanPrice")?.Value }, { "DiscountPercentage", promo.PromotionDTO?.Value }, { "Status", SubscribtionStatus.Active.ToString() }, { "PromoExpiryDate", Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "EndDate")?.Value).ToWSCFormat() }, { "PlanPriceWithDiscount", promo.DiscountAmount } },
                //                                Code = promo.PromotionId + "_" + promo.PluginCode,
                //                                MediaType = null
                //                            };
                //                            Response.Add(AvEvents);

                //                        }
                //                    }
                //                }
                //            }
                //            else
                //            {
                //                foreach (AvailableEventsLookUps_Preprod Event in availableEventsLookUps_Preprod)
                //                {
                //                    using (PromotionService.svc.PromotionServiceClient Serviceclient = new PromotionService.svc.PromotionServiceClient())
                //                    {
                //                        LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = Serviceclient.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);

                //                        if (promo != null && promo.IsAllowed & promo.IsApplicable)
                //                        {
                //                            AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                //                            {
                //                                Type = Event.Type,
                //                                DTO = new Dictionary<string, dynamic> { { "Key", "freeplan" }, { "value", promo.PromotionDTO?.Value } },
                //                                Code = promo.PromotionId.ToString() + '_' + promo.PluginCode,
                //                            };
                //                            Response.Add(AvEvents);

                //                        }
                //                    }
                //                }
                //            }


                //        }


                //        ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                //        return Response;
                //    }
                //    else
                //    {
                //        ListResult = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                //        return Response;
                //    }
                //}
                //else
                //{
                if (availableEventsLookUps != null && availableEventsLookUps.Count > 0)
                {


                    int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    //--------------------------------------Number Detail -------------------------------------------

                    MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    Booked_Numbers numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == RegID);
                    if (numberDetails == null)
                    {
                        ListResult = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                    CustomerSubscriptionInfo currents = null;
                    Core.POPlanServices.ResultCode SREresultCode = new Core.POPlanServices.ResultCode();
                    List<int> serviceId = new List<int>();
                    //-----------------------------------------------------------------------------------------------
                    using (POPlanServices client = new POPlanServices())
                    {
                        currents = client.GetCustomerSubscriptionInfoSREOnly(MSISDN, out SREresultCode); // use the ser one 
                        if (currents.CustomerServices != null)
                            serviceId = currents.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.CurrentServiceID).ToList();
                        else
                        {
                            AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                            {
                                Type = availableEventsLookUps.FirstOrDefault().Type,
                                DTO = "{ \"ContantType\": null, \"Status\": \"" + SubscribtionStatus.NotEligible.ToString() + "\", \"PromoExpiryDate\": null, \"CurrentValidityInDays\": 0, \"ExtensionValidityInDays\": 0 }",
                                Code = null,
                                MediaType = null
                            };
                            Response.Add(AvEvents);
                            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }


                        if (EventName == "cvmpromotion_content2xvalidity")
                        {
                            LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = new PromotionService.svc.PromotionBenefit();
                            List<LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit> ListOfEvaluatePromo = new List<PromotionService.svc.PromotionBenefit>();
                            foreach (AvailableEventsLookUps Event in availableEventsLookUps)
                            {
                                using (PromotionService.svc.PromotionServiceClient PromotionClient = new PromotionService.svc.PromotionServiceClient())
                                {
                                    promo = PromotionClient.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);
                                    if (promo != null)
                                        ListOfEvaluatePromo.Add(promo);
                                }
                            }


                            if (ListOfEvaluatePromo != null && ListOfEvaluatePromo.Count > 0)
                            {
                                LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit Eligablipromo = ListOfEvaluatePromo.FirstOrDefault(x => x.IsAllowed);
                                if (Eligablipromo != null)
                                {
                                    //Activa Case 

                                    var CurrentSubscription = currents.CustomerServices.FirstOrDefault(x => x.ServiceChargingType == eServiceChargingType.Promotion && x.ServiceCategory == eServiceCategory.Content);
                                    if (CurrentSubscription != null)
                                    {
                                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                        {
                                            Type = availableEventsLookUps.FirstOrDefault().Type,
                                            DTO = "{ \"ContantType\": \"" + CurrentSubscription.ServiceType + "\", \"Status\": \"" + SubscribtionStatus.Active.ToString() + "\", \"PromoExpiryDate\": \"" + Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() + "\", \"CurrentValidityInDays\": " + CurrentSubscription.DurationInDays + ", \"ExtensionValidityInDays\": " + Eligablipromo.ExtensionPeriodInDays + " }",
                                            Code = Eligablipromo.PromotionId + "_" + Eligablipromo.PluginCode,
                                            MediaType = null
                                        };
                                        Response.Add(AvEvents);
                                    }
                                    else
                                    {
                                        Core.POPlanServices.ResultCode ExpiredResultCode = new Core.POPlanServices.ResultCode();
                                        var freePlansServicesWithExpiredPromo = client.GetNextRenewablePlansPriceWithOptions(MSISDN, true, true, out ExpiredResultCode);
                                        foreach (var freePlansService in freePlansServicesWithExpiredPromo.Promotions)
                                        {

                                            if (freePlansService.FreePlan != null && (freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString()))
                                            {
                                                if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                                                { //InActive  Case 
                                                    AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                                    {
                                                        Type = availableEventsLookUps.FirstOrDefault().Type,
                                                        DTO = "{ \"ContantType\": \"" + freePlansService.FreePlan.Type + "\", \"Status\": \"" + SubscribtionStatus.Inactive.ToString() + "\", \"PromoExpiryDate\": \"" + Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() + "\", \"CurrentValidityInDays\": " + (freePlansService.FreePlan.PromotionDuration - freePlansService.ExtensionPeriodInDays) + ", \"ExtensionValidityInDays\": " + freePlansService.ExtensionPeriodInDays + " }",
                                                        Code = freePlansService.PromotionId + "_" + freePlansService.PluginCode,
                                                        MediaType = null
                                                    };
                                                    Response.Add(AvEvents);
                                                }
                                                else if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.Expired && freePlansService.IsAllowed)
                                                {// Expired Case
                                                    int ExtensionValidityInDays = 0;
                                                    if (freePlansService.PluginCode == "3MonthsValidity")
                                                        ExtensionValidityInDays = 90;
                                                    else
                                                        ExtensionValidityInDays = 180;
                                                    AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                                    {
                                                        Type = availableEventsLookUps.FirstOrDefault().Type,
                                                        DTO = "{ \"ContantType\": \"\", \"Status\": \"" + SubscribtionStatus.Expired.ToString() + "\", \"PromoExpiryDate\": \"" + Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() + "\", \"CurrentValidityInDays\": 0, \"ExtensionValidityInDays\": " + ExtensionValidityInDays + " }",
                                                        Code = freePlansService.PromotionId + "_" + freePlansService.PluginCode,
                                                        MediaType = null
                                                    };
                                                    Response.Add(AvEvents);
                                                }
                                            }
                                            else
                                            {
                                                // Expired Case
                                                int ExtensionValidityInDays = 0;
                                                if (Eligablipromo.PluginCode == "3MonthsValidity")
                                                    ExtensionValidityInDays = 90;
                                                else
                                                    ExtensionValidityInDays = 180;
                                                AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                                {
                                                    Type = availableEventsLookUps.FirstOrDefault().Type,
                                                    DTO = "{ \"ContantType\": \"\", \"Status\": \"" + SubscribtionStatus.Expired.ToString() + "\", \"PromoExpiryDate\": \"" + Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PromotionEndDate")?.Value).ToWSCFormat() + "\", \"CurrentValidityInDays\": 0, \"ExtensionValidityInDays\": " + ExtensionValidityInDays + " }",
                                                    Code = Eligablipromo.PromotionId + "_" + Eligablipromo.PluginCode,
                                                    MediaType = null
                                                };
                                                Response.Add(AvEvents);
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                    {
                                        Type = availableEventsLookUps.FirstOrDefault().Type,
                                        DTO = "{ \"ContantType\": null, \"Status\": \"" + SubscribtionStatus.NotEligible.ToString() + "\", \"PromoExpiryDate\": null, \"CurrentValidityInDays\": 0, \"ExtensionValidityInDays\": 0 }",
                                        Code = null,
                                        MediaType = null
                                    };
                                    Response.Add(AvEvents);
                                }


                            }
                            else
                            {
                                AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                {
                                    Type = availableEventsLookUps.FirstOrDefault().Type,
                                    DTO = "{ \"ContantType\": null, \"Status\": \"" + SubscribtionStatus.NotEligible.ToString() + "\", \"PromoExpiryDate\": null, \"CurrentValidityInDays\": 0, \"ExtensionValidityInDays\": 0 }",
                                    Code = null,
                                    MediaType = null
                                };
                                Response.Add(AvEvents);
                            }

                        }
                        else if (EventName == "cvmpromotion_50off380plan")
                        {
                            foreach (AvailableEventsLookUps Event in availableEventsLookUps)
                            {
                                using (PromotionService.svc.PromotionServiceClient client2 = new PromotionService.svc.PromotionServiceClient())
                                {
                                    var promo = client2.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);

                                    if (promo != null && promo.IsAllowed & promo.IsApplicable)
                                    {
                                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                        {
                                            Type = availableEventsLookUps.FirstOrDefault().Type,
                                            DTO = promo.PromotionDTO?.Value,//"{ \"PlanPrice\": \"" + (promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "PlanPrice")?.Value ?? "") + "\", \"DiscountPercentage\": \"" + (promo.PromotionDTO?.Value ?? "") + "\", \"Status\": \"" + SubscribtionStatus.Active.ToString() + "\", \"PromoExpiryDate\": \"" + Convert.ToDateTime(promo.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "EndDate")?.Value).ToWSCFormat() + "\", \"PlanPriceWithDiscount\": \"" + promo.DiscountAmount + "\" }",
                                            Code = promo.PromotionId + "_" + promo.PluginCode,
                                            MediaType = null
                                        };
                                        Response.Add(AvEvents);

                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (AvailableEventsLookUps Event in availableEventsLookUps)
                            {
                                using (PromotionService.svc.PromotionServiceClient Serviceclient = new PromotionService.svc.PromotionServiceClient())
                                {
                                    LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promo = Serviceclient.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), Event.promoId, Event.plugincode, MSISDN, serviceId.ToArray(), null);

                                    if (promo != null && promo.IsAllowed & promo.IsApplicable)
                                    {
                                        AvailableEventsResponse AvEvents = new AvailableEventsResponse()
                                        {
                                            Type = Event.Type,
                                            DTO = promo.PromotionDTO?.Value,
                                            Code = promo.PromotionId.ToString() + '_' + promo.PluginCode,
                                        };
                                        Response.Add(AvEvents);

                                    }
                                }
                            }
                        }


                    }


                    ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else
                {
                    ListResult = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                    return Response;
                }
                //}
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        //public RewardsHistoryRespons GetRewardsHistory(string MSISDN)
        //{
        //    int RegID = 0;
        //    try
        //    {
        //        RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    }
        //    catch
        //    {
        //        RegID = 0;
        //    }
        //    List<GetAdjustmentDetails_Result> PromoHistory = new List<GetAdjustmentDetails_Result>();
        //    RewardsHistoryRespons Response = new RewardsHistoryRespons();
        //    if (ClientContext.Instance != null && RegID != 0)
        //    {

        //        //----------------------------------------------Number details----------------------------------------------------------
        //        WSCEntities db = new WSCEntities();
        //        MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //        Booked_Numbers numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == RegID);
        //        if (numberDetails == null)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //            return Response;
        //        }
        //        //----------------------------------------------------------------------------------------------------------------------
        //        //MSISDN = "966570001122";
        //        //------------------------DWH Call---------------------------------------------------------------------------------------

        //        DateTime fromDateWH = DateTime.Now.AddMonths(-3);
        //        //DateTime fromDateWH = DateTime.Now;
        //        DateTime ToDateWH = DateTime.Now;

        //        /*System.Threading.Tasks.Task.Factory.StartNew(() => {*/
        //        using (DWHStagingDataEntities Ddb = new DWHStagingDataEntities()) { PromoHistory = Ddb.Database.SqlQuery<GetAdjustmentDetails_Result>("exec GetAdjustmentDetails @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", MSISDN), new SqlParameter("fromDate", fromDateWH), new SqlParameter("toDate", ToDateWH)).ToList(); } /*}*//*);*/
        //        // ------------------------DWH Call-------------------------------------------------------------------------------------- -

        //        // -------------------------------------------Nobill call------------------------------------------------------------ -
        //        DateTime toDateNobill = DateTime.Now;
        //        NobillCommunicator.UserAccountHistoryRequest request = new UserAccountHistoryRequest();
        //        request.MSISDN = MSISDN;
        //        request.fromDate = toDateNobill.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
        //        request.toDate = toDateNobill.AddHours(1);
        //        List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> finalData = NobilAccountHistory.GetTransactionsDataWithStaticCounterRecordIndexs(request).ToList();
        //        foreach (NobilAccountHistory.UserAccountHistory item in finalData)
        //        {
        //            if (item.eventTypeField == NobillCommunicator.eEventType.adjustments.ToString())
        //            {
        //                PromoHistory.Add(new GetAdjustmentDetails_Result() { additional_info = item.amountField, amount = !string.IsNullOrEmpty(item.amountField) ? Convert.ToDecimal(item.amountField) : 0, /*duration = Convert.ToInt32(item.durationField),*/ timestamp = Convert.ToDateTime(item.dateTimeOrdering), msisdn = item.phoneNumberField, internalreferenceid = item.InternalReferenceId/*, countertypename = item.CounterTypeName*/, adjustmenttype = item.adjustmentTypeField, adjustment_reason = item.adjustmentReasonField, accessmethod = item.TransactionGroupingKey });
        //            }
        //        }
        //        // --------------------------------------------------------------------------------------------------------------------------------------------------------
        //        // ------------------------------Reomve Dublicated------------------------------------------------------------------------
        //        PromoHistory = PromoHistory.DistinctBy(p => p.internalreferenceid).ToList();
        //        // ------------------------DWH Call-------------------------------------------------------------------------------------- -

        //        double totalAmount = 0;
        //        Response.Rewards = new List<Reward>();
        //        foreach (var promo in PromoHistory)
        //        {

        //            Reward reward = new Reward();

        //            if (promo.adjustment_reason == adjustmenttypeForAutoTopUp)
        //            {
        //                reward.Amount = Convert.ToDouble(promo.amount);
        //                reward.Datetime = promo.timestamp.ToWSCFormat();
        //                reward.Percentage = 15;
        //                reward.Type = "AutoTopUp";

        //                totalAmount += Convert.ToDouble(promo.amount);
        //                Response.Rewards.Add(reward);
        //            }
        //            else if (promo.adjustment_reason == "Counter added" && (promo.accessmethod == AppBonus_Credit || promo.accessmethod == STW_RO1 || promo.additional_info == "Counter of type AC.STW_RO1_24H added"))
        //            {
        //                reward.Amount = promo.additional_info == STW_RO1additional_info ? Convert.ToDouble(STW_RO1Amount) : Convert.ToDouble(promo.amount);
        //                reward.Datetime = promo.timestamp.ToWSCFormat();
        //                reward.Percentage = 0;
        //                reward.Type = promo.additional_info == STW_RO1additional_info || promo.accessmethod == STW_RO1 ? "Airtime" : "RepurchaseBonus";
        //                reward.ExpiryDate = Convert.ToDateTime(promo.timestamp).AddDays(1).ToWSCFormat();

        //                totalAmount += Convert.ToDouble(STW_RO1Amount);
        //                Response.Rewards.Add(reward);
        //            }
        //            else if (promo.adjustment_reason == adjustmenttypeForTopUp)
        //            {
        //                double IntAmount = 0;
        //                string Amount = promo.additional_info;
        //                String StrAmount = Regex.Match(Amount, @"\d+").Value;
        //                if (StrAmount == "0")
        //                {
        //                    Match Amountest = Regex.Match(Amount, "^.*([0-9]+\\.[0-9]+).*$");//Regex.Match(Amount, @"\d+").Value;
        //                    IntAmount = Convert.ToDouble(Amountest.Groups[1].Value, CultureInfo.InvariantCulture);
        //                }
        //                else
        //                {
        //                    IntAmount = Convert.ToDouble(StrAmount);
        //                }

        //                reward.Amount = Convert.ToDouble(IntAmount * 0.05);
        //                reward.Amount = Math.Round(reward.Amount, 2);
        //                reward.Datetime = promo.timestamp.ToWSCFormat();
        //                reward.Percentage = 5;
        //                reward.Type = "Topup";
        //                totalAmount += reward.Amount;
        //                Response.Rewards.Add(reward);
        //            }
        //            else if (promo.adjustment_reason == CashBackAdjustmentReason || promo.adjustment_reason == TopupBonusAdjustmentReason)
        //            {
        //                reward.Amount = Convert.ToDouble(promo.amount);
        //                reward.Datetime = promo.timestamp.ToWSCFormat();
        //                reward.Percentage = promo.adjustment_reason == CashBackAdjustmentReason ? Convert.ToDouble(CashBackPercent) : promo.adjustment_reason == TopupBonusAdjustmentReason ? Convert.ToDouble(TopupBonusPercent) : 0;
        //                reward.Type = promo.adjustment_reason;
        //                reward.ExpiryDate = Convert.ToDateTime(promo.timestamp).AddDays(ExpiryInDays).ToWSCFormat();

        //                totalAmount += Convert.ToDouble(promo.amount);
        //                Response.Rewards.Add(reward);
        //            }
        //        }
        //        totalAmount = Math.Round(totalAmount, 2);
        //        Response.TotalRewards = totalAmount;
        //        Response.Currency = Currency;
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Response;
        //    }
        //    else
        //    {

        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }

        //}

        public RewardsHistoryRespons GetRewardsHistory(string MSISDN)
        {
            int RegID = 0;
            try
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                RegID = 0;
            }
            List<GetAdjustmentDetails_Result> PromoHistory = new List<GetAdjustmentDetails_Result>();
            RewardsHistoryRespons Response = new RewardsHistoryRespons();
            if (ClientContext.Instance != null && RegID != 0)
            {

                //----------------------------------------------Number details----------------------------------------------------------
                WSCEntities db = new WSCEntities();
                MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                Booked_Numbers numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == RegID);
                if (numberDetails == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
                //----------------------------------------------------------------------------------------------------------------------
                //MSISDN = "966570001122";
                //------------------------DWH Call---------------------------------------------------------------------------------------

                DateTime fromDateWH = DateTime.Now.AddMonths(-3);
                //DateTime fromDateWH = DateTime.Now;
                DateTime ToDateWH = DateTime.Now;

                /*System.Threading.Tasks.Task.Factory.StartNew(() => {*/
                using (DWHStagingDataEntities Ddb = new DWHStagingDataEntities()) { PromoHistory = Ddb.Database.SqlQuery<GetAdjustmentDetails_Result>("exec GetAdjustmentDetails @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", MSISDN), new SqlParameter("fromDate", fromDateWH), new SqlParameter("toDate", ToDateWH)).ToList(); } /*}*//*);*/
                // ------------------------DWH Call-------------------------------------------------------------------------------------- -

                // -------------------------------------------Nobill call------------------------------------------------------------ -
                DateTime toDateNobill = DateTime.Now;
                NobillCommunicator.UserAccountHistoryRequest request = new UserAccountHistoryRequest();
                request.MSISDN = MSISDN;
                request.fromDate = toDateNobill.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
                request.toDate = toDateNobill.AddHours(1);
                List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> finalData = NobilAccountHistory.GetTransactionsDataWithStaticCounterRecordIndexs(request).ToList();
                foreach (NobilAccountHistory.UserAccountHistory item in finalData)
                {
                    if (item.eventTypeField == NobillCommunicator.eEventType.adjustments.ToString())
                    {
                        PromoHistory.Add(new GetAdjustmentDetails_Result() { additional_info = item.amountField, amount = !string.IsNullOrEmpty(item.amountField) ? Convert.ToDecimal(item.amountField) : 0, /*duration = Convert.ToInt32(item.durationField),*/ timestamp = Convert.ToDateTime(item.dateTimeOrdering), msisdn = item.phoneNumberField, internalreferenceid = item.InternalReferenceId/*, countertypename = item.CounterTypeName*/, adjustmenttype = item.adjustmentTypeField, adjustment_reason = item.adjustmentReasonField, accessmethod = item.TransactionGroupingKey });
                    }
                }
                // --------------------------------------------------------------------------------------------------------------------------------------------------------
                // ------------------------------Reomve Dublicated------------------------------------------------------------------------
                PromoHistory = PromoHistory.DistinctBy(p => p.internalreferenceid).ToList();
                // ------------------------DWH Call-------------------------------------------------------------------------------------- -

                double totalAmount = 0;
                Response.Rewards = new List<Reward>();
                foreach (var promo in PromoHistory)
                {

                    Reward reward = new Reward();

                    if (promo.adjustment_reason == adjustmenttypeForAutoTopUp)
                    {
                        reward.Amount = Convert.ToDouble(promo.amount);
                        reward.Datetime = promo.timestamp.ToWSCFormat();
                        reward.Percentage = 15;
                        reward.Type = "AutoTopUp";

                        totalAmount += Convert.ToDouble(promo.amount);
                        Response.Rewards.Add(reward);
                    }
                    else if (promo.adjustment_reason == "Counter added" && (promo.accessmethod == AppBonus_Credit || promo.accessmethod == STW_RO1 || promo.additional_info == "Counter of type AC.STW_RO1_24H added"))
                    {
                        reward.Amount = promo.additional_info == STW_RO1additional_info ? Convert.ToDouble(STW_RO1Amount) : Convert.ToDouble(promo.amount);
                        reward.Datetime = promo.timestamp.ToWSCFormat();
                        reward.Percentage = 0;
                        reward.Type = promo.additional_info == STW_RO1additional_info || promo.accessmethod == STW_RO1 ? "Airtime" : "RepurchaseBonus";
                        reward.ExpiryDate = Convert.ToDateTime(promo.timestamp).AddDays(1).ToWSCFormat();

                        totalAmount += Convert.ToDouble(STW_RO1Amount);
                        Response.Rewards.Add(reward);
                    }
                    else if (promo.adjustment_reason == adjustmenttypeForTopUp)
                    {
                        double IntAmount = 0;
                        string Amount = promo.additional_info;
                        String StrAmount = Regex.Match(Amount, @"\d+").Value;
                        if (StrAmount == "0")
                        {
                            Match Amountest = Regex.Match(Amount, "^.*([0-9]+\\.[0-9]+).*$");//Regex.Match(Amount, @"\d+").Value;
                            IntAmount = Convert.ToDouble(Amountest.Groups[1].Value, CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            IntAmount = Convert.ToDouble(StrAmount);
                        }

                        reward.Amount = Convert.ToDouble(IntAmount * 0.05);
                        reward.Amount = Math.Round(reward.Amount, 2);
                        reward.Datetime = promo.timestamp.ToWSCFormat();
                        reward.Percentage = 5;
                        reward.Type = "Topup";
                        totalAmount += reward.Amount;
                        Response.Rewards.Add(reward);
                    }
                    else if (promo.adjustment_reason == CashBackAdjustmentReason || promo.adjustment_reason == TopupBonusAdjustmentReason)
                    {
                        reward.Amount = Convert.ToDouble(promo.amount);
                        reward.Datetime = promo.timestamp.ToWSCFormat();
                        reward.Percentage = promo.adjustment_reason == CashBackAdjustmentReason ? Convert.ToDouble(CashBackPercent) : promo.adjustment_reason == TopupBonusAdjustmentReason ? Convert.ToDouble(TopupBonusPercent) : 0;
                        reward.Type = promo.adjustment_reason;
                        reward.ExpiryDate = Convert.ToDateTime(promo.timestamp).AddDays(ExpiryInDays).ToWSCFormat();

                        totalAmount += Convert.ToDouble(promo.amount);
                        Response.Rewards.Add(reward);
                    }
                }
                totalAmount = Math.Round(totalAmount, 2);
                Response.TotalRewards = totalAmount;
                Response.Currency = Currency;
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {

                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public booleanResult RedeemAdsPromoCode(string MSISDN, string AdsId)
        {
            booleanResult Response = new booleanResult();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                return promotion.RedeemAdsPromoCode(AdsId, RegID, MSISDN);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

    }
}
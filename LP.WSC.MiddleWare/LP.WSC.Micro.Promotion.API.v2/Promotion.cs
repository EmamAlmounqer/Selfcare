using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Integration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.Promotion.API.v2
{
    public class Promotion
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int LimitPromoCodeToEID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LimitPromoCodeToEID"));
        private bool ValidatePromoWithDevicesIdFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithDevicesIdFlag"));
        private bool ValidatePromoWithIdNumberFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithIdNumberFlag"));
        private int UnderAge = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UnderAge"));
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
        private string Validity = ConfigurationManager.AppSettings.Get("Validity") ?? "30";
        /// <summary>
        /// Validate And Reserve Promo Code
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="idNumber"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>

        /// <summary>
        /// Get Promotion Equation(PromotionType)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>



        /// <summary>
        /// RedeemPromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public booleanResult RedeemPromoCode(string promoCode, int regId, string MSISDN)
        {
            double orignalSize = 0;
            string orignalUnit = string.Empty;
            List<int> ServiceId = null;
            PromotionBenefit AddPromoresult = new PromotionBenefit();
            PromoCode promocode = null;
            Booked_Numbers bookednumber = null;
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            booleanResult Results = new booleanResult();
            PromotionV5 promotion = new PromotionV5();

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                }
                else
                {
                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) && x.IsPrimary == true);
                }

                if (bookednumber != null)
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promocode != null && promocode.PluginCode != null)
                    {
                        if ((promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1) && db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                            return Results;
                        }
                        bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == bookednumber.RegId && x.BookedNumberID == bookednumber.ID && x.PromoCodeID == promocode.ID);
                        if (!UserHadPromo)
                        {
                            using (POPlanServices client = new POPlanServices())
                            {
                                AddPromoresult = client.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, bookednumber.BookedNumber, ServiceId, out resultCode);
                                //-------------------------------------------Promo Details---------------------------------------------------
                                PromotionDetails PromoDetails = client.GetPromotionDetails(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, out resultCode);
                                string PromoID = PromoDetails.PromotionBenefit.PromotionDTO.Value;
                                string PromoSize = PromoID.Split(':')[4].Split(',')[0];
                                PromoSize = PromoSize.Replace("}", "");
                                string INTPromoSize = PromoSize;
                                string PromoType = PromoID.Split(':')[2].Split(',')[0];
                                PromoType = PromoType.Replace("\"", "");
                                //------------------------geting the Expiry Data for the Promo Code ---------------------------------
                                int PromoCurrentId = PromoDetails.PromotionBenefit.FreeServiceId;
                                CustomerSubscriptionInfo CustomerSubscriptionDetails = client.GetCustomerSubscriptionInfo(bookednumber.BookedNumber, out resultCode);
                                var promoSubscribtionDetails = CustomerSubscriptionDetails.CustomerServices.FirstOrDefault(x => x.CurrentServiceID == PromoCurrentId);

                                //-----------------------------------------------------------------------------------------------------------
                                if (resultCode.ErrorCode == "000")
                                {

                                    RedeemedPromotion UserPromoData = new RedeemedPromotion()
                                    {
                                        BookedNumberID = bookednumber.ID,
                                        RedumptionTime = DateTime.Now,
                                        RegID = bookednumber?.RegId ?? 0,
                                        PromoCodeID = promocode.ID
                                    };
                                    db.RedeemedPromotion.Add(UserPromoData);
                                    db.SaveChanges();

                                    //send A notification on case of succses 

                                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promoCode });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails?.ExpiresOn.ToString() ?? null });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                    HttpClientContext.Add("PromoRedeem", param);
                                    HttpClientContext.Add("ResponseCode", "Success");

                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                                else
                                {
                                    Results.Response.ErrorMessage = resultCode.Message;
                                    Results.Response.IsSuccess = false;
                                    Results.Response.SuccessMessage = "";
                                    Results.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + resultCode.Message + "ResponseCode=" + Convert.ToInt16(resultCode.ErrorCode), null);

                                    if (promoSubscribtionDetails != null)
                                    {
                                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promoCode });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                        HttpClientContext.Add("PromoRedeem", param);
                                        HttpClientContext.Add("ResponseCode", "Failed");
                                    }
                                    return Results;
                                }
                            }
                        }
                        else
                        {

                            Results.Response = (new ValidationMsg())[ResponseCode.PromoUsed].Result;
                            return Results;
                        }

                    }
                    else
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
            }
        }


        /// <summary>
        /// ValidatePromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public ValidatePromoCodeV5 ValidatePromoCode(string MSISDN, string promoCode, int regId, out ResponseCode responseCode)
        {
            PromotionBenefit promotionBenefit = new PromotionBenefit();
            PromoCode promocode = null;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers bookednumber = null;
            ValidatePromoCodeV5 promotion = new ValidatePromoCodeV5();
            string devicesId = (string)HttpClientContext.Get("Virgin-Device-Id");
            ReadCustomerResponse readCustomer = null;
            int result = 0;
            bool ShowNationalID = false; ;
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrWhiteSpace(promoCode))
                {

                    var UserPromoDetails = db.PromoForLater.FirstOrDefault(z => z.RegID == regId);
                    if (UserPromoDetails != null)
                    {
                        promocode = db.PromoCode.FirstOrDefault(x => x.ID == UserPromoDetails.PromoCodeID && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    }
                    else
                    {
                        responseCode = ResponseCode.NoPromoCode;
                        return promotion;
                    }
                }
                else
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                }

                if (promocode == null)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;
                    return promotion;
                }

                if (promocode.MaxNumberOfUses != 0 && db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;

                    return promotion;
                }
                if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    if (promocode.MaxNumberOfUses != 0)
                    {

                        responseCode = ResponseCode.PromoNotValidAnyMore;

                        return promotion;
                    }
                }

                if (promocode != null && promocode.PluginCode != null)
                {
                    if (MSISDN != null)
                    {
                        if (promocode.IsMGM != true)
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                        else
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                        if (bookednumber == null)
                        {
                            responseCode = ResponseCode.PhoneNumberNotFound;
                            return promotion;
                        }
                    }
                    using (POPlanServices client = new POPlanServices())
                    {
                        if (MSISDN != null && !string.IsNullOrEmpty(MSISDN) && promocode.IsMGM != true)
                        {
                            promotionBenefit = client.EvalutePromotion(client.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, out resultCode);
                        }
                        else
                        {
                            bool IsMGM = promocode.IsMGM ?? false;
                            if (IsMGM)
                            {
                                var currents = client.GetRecentMGMReferees(promocode.Booked_Numbers1.BookedNumber, out resultCode);
                                if (resultCode.ErrorCode == "000")
                                {
                                    if (currents.RefereeDetails != null)
                                    {
                                        PromotionDetails oPromotionDetails = currents.RefereeDetails.FirstOrDefault().Promotion;
                                        if (oPromotionDetails != null && oPromotionDetails.PromotionSubscription != null && oPromotionDetails.PromotionSubscription.PromotionDTO != null)
                                        {
                                            promotion.Type = oPromotionDetails.PromotionSubscription.PromotionDTO.Type;
                                            promotion.Value = Convert.ToInt32(oPromotionDetails.PromotionSubscription.PromotionDTO.Value);
                                            promotion.PromotionCategory = "MGM";
                                            promotion.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            responseCode = ResponseCode.Success;
                                            return promotion;
                                        }
                                        else
                                        {
                                            promotion.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            responseCode = ResponseCode.Success;
                                            return promotion;
                                        }
                                    }
                                    else
                                    {
                                        promotion.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        responseCode = ResponseCode.Success;
                                        return promotion;
                                    }
                                }
                                else
                                {
                                    promotion.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                    promotion.Response.IsSuccess = false;
                                    promotion.Response.ErrorMessage = resultCode.Message;
                                    promotion.Response.SuccessMessage = null;
                                    responseCode = ResponseCode.FAILED;
                                    return promotion;
                                }
                            }
                            UserSelectedPlan planDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                            if (planDetails != null)
                            {
                                List<int> servicesList = planDetails.SubscriptionTypeIDs.ToIntegerList();
                                promotionBenefit = client.EvalutePromotion(client.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, null, servicesList, out resultCode);
                            }
                            else
                            {
                                promotionBenefit = client.EvalutePromotion(client.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, null, null, out resultCode);
                            }

                        }

                        if (resultCode.ErrorCode == "000")
                        {
                            if (bookednumber != null)
                            {
                                promotion.Type = "PromoPlanId"/*promotionBenefit.PromotionDTO.Type*/;
                                string PromoID = promotionBenefit.PromotionDTO.Value;
                                string Promo = PromoID.Split(':')[1].Split(',')[0];
                                int IntPromo = Convert.ToInt16(Promo);
                                promotion.Value = IntPromo;
                            }
                            else
                            {
                                promotion.Type = promotionBenefit.PromotionDTO.Type;
                                promotion.Value = promotionBenefit.PromotionDTO.Value.Replace("_", "-");
                            }

                            responseCode = ResponseCode.Success;

                            return promotion;
                        }
                        else
                        {
                            responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                            return promotion;
                        }
                    }



                }
                else
                {
                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                    return promotion;
                }
            }
        }


        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }




    }
}
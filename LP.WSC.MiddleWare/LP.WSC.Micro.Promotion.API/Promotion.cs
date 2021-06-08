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


namespace LP.WSC.Micro.Promotion.API
{
    public class Promotion
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int LimitPromoCodeToEID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LimitPromoCodeToEID"));
        private bool ValidatePromoWithDevicesIdFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithDevicesIdFlag"));
        private int UnderAge = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UnderAge"));
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
        /// <summary>
        /// Validate And Reserve Promo Code
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="idNumber"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public LP.WSC.Micro.DataContract.Promotion.Promotion ValidateAndReservePromoCode(string promoCode, string idNumber, string devicesId, int regId, out int code)
        {
            Booked_Numbers bookednumber = null;
            PromoCode promocode = null;
            int result = -1;
            LP.WSC.Micro.DataContract.Promotion.Promotion promotion = new LP.WSC.Micro.DataContract.Promotion.Promotion();
            if (!string.IsNullOrEmpty(idNumber))
                idNumber = RemoveSpecialCharacters(idNumber);
            using (WSCEntities db = new WSCEntities())
            {
                bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                if (bookednumber != null)
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promocode != null && bookednumber.PromotionID == promocode.ID)
                    {
                        //promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
                        code = 0;
                        return promotion;
                    }

                    //if (promocode?.PromoDiscount?.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.RefererCode)
                    //{
                    //    if (!promocode.Registration.Any(x => x.IsActive && (x.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1) || !(x.IsPlanPaused == true && x.ScheduledActionDate < DateTime.Now))))
                    //    {
                    //        code = -2;
                    //        return promotion;
                    //    }
                    //}
                    if (promocode != null)
                    {
                        if (promocode.MaxNumberOfUses == -1)
                        {

                            if (bookednumber.PromotionID != null)
                            {
                                CancelPromotionEquation(Convert.ToInt32(bookednumber.PromotionID));
                                bookednumber.PromotionID = null;
                            }
                            //result = ValidatePromoWithIdNumber(idNumber, promoCode, devicesId, regId, (int)promocode?.PromoDiscount?.DiscountTypeID);
                            if (result != 0)
                            {
                                code = result;
                                return promotion;
                            }
                            bookednumber.PromotionID = promocode.ID;
                            bookednumber.IDNumber = idNumber;
                            db.SaveChanges();
                            //promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
                            code = 0;
                            return promotion;
                        }
                        else
                        {
                            int reservationcodecount = db.Booked_Numbers.Where(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || (x.ReservationStatus == (int)ReservationType.Termination && x.BookingStatus == 1)) && (x.PromotionID == promocode.ID)).Count();
                            if (reservationcodecount < promocode.MaxNumberOfUses)
                            {
                                if (bookednumber.PromotionID != null)
                                {
                                    CancelPromotionEquation(Convert.ToInt32(bookednumber.PromotionID));
                                    bookednumber.PromotionID = null;
                                }
                                //result = ValidatePromoWithIdNumber(idNumber, promoCode, devicesId, regId, (int)promocode?.PromoDiscount?.DiscountTypeID);
                                //if (result != 0)
                                //{
                                //    code = result;
                                //    return promotion;
                                //}
                                bookednumber.PromotionID = promocode.ID;
                                bookednumber.IDNumber = idNumber;
                                if (promocode.MaxNumberOfUses - reservationcodecount == 1)
                                {
                                    promocode.Status = 2;
                                }
                                //promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
                                db.SaveChanges();
                                code = 0;
                                return promotion;
                            }
                            else
                            {
                                code = -3;
                                return promotion;
                            }
                        }
                    }
                    else
                    {
                        code = -2;
                        return promotion;
                    }
                }
                else
                {
                    code = -1;
                    return promotion;
                }

            }

        }
        /// <summary>
        /// Get Promotion Equation(PromotionType)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>
        private LP.WSC.Micro.DataContract.Promotion.Promotion GetPromotionEquation(PromoDiscount promoDiscount, int regId)
        {
            Core.POPlanServices.ResultCode resultCode;
            PromotionBenefit promotionBenefit;
            LP.WSC.Micro.DataContract.Promotion.Promotion promotion = new LP.WSC.Micro.DataContract.Promotion.Promotion();
            Service service;
            switch (promoDiscount.DiscountTypeID)
            {
                case (int)DataContract.Promotion.PromoDiscountType.RefererCode:
                    service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
                    promotion.Type = promoDiscount.Name;
                    promotion.Value = service.InitialValue;
                    //promotion.Unit = service.Unit.ToString();
                    break;
                case (int)DataContract.Promotion.PromoDiscountType.Recurring:
                    service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
                    promotion.Type = promoDiscount.Name;
                    promotion.Value = service.InitialValue;
                    //promotion.Unit = service.Unit.ToString();
                    break;
                case (int)DataContract.Promotion.PromoDiscountType.Booster:
                    promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
                    promotion.Value = Convert.ToInt32(promoDiscount.PlanID);
                    break;
                case (int)DataContract.Promotion.PromoDiscountType.AmountDiscount:
                    using (POPlanServices client = new POPlanServices())
                    {
                        promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode);
                        if (promotionBenefit != null)
                        {
                            if (resultCode.ErrorCode == "000")
                            {
                                promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
                                promotion.Value = Convert.ToInt32(promotionBenefit.DiscountAmount);
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        }
                    }
                    break;
            }

            return promotion;
        }
        /// <summary>
        /// Cancel Promotion Equation
        /// </summary>
        /// <param name="PromoID"></param>
        /// <returns></returns>
        private bool CancelPromotionEquation(int PromoID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var promocode = db.PromoCode.FirstOrDefault(x => x.ID == PromoID && x.Status == 2);
                if (promocode != null)
                {
                    promocode.Status = 1;
                    db.SaveChanges();
                }
            }
            return true;
        }
        /// <summary>
        /// Validate Emirates ID Number Format
        /// </summary>
        /// <param name="idNumber"> ex: 784-1934-1234567-1</param>
        /// <returns></returns>
        ///
        private int ValidatePromoWithIdNumber(string idNumber, string promoCode, string devicesId, int regId, int discountTypeID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int age = 0;
                string DOB = "";
                int Count = 0;
                CAS_ServicesIntegration CAS_ServicesIntegrationObj = new CAS_ServicesIntegration();
                if (discountTypeID != (int)DataContract.Promotion.PromoDiscountType.AmountDiscount)
                {
                    return 0;//Success
                }
                if (!string.IsNullOrEmpty(idNumber))
                    idNumber = RemoveSpecialCharacters(idNumber);
                else
                {
                    return -6; //"FAILED ;
                }
                if (!ValidatePromoWithDevicesId(devicesId) || !ValidatePromoWithDevicesIdFlag)
                {
                    if (Regex.Match(idNumber.Trim(), @"^(784)([0-9]{12})").Success)
                    {
                        DOB = idNumber.Substring(3, 4);
                        age = DateTime.Now.Year - Convert.ToInt32(DOB);
                        if (age >= UnderAge)
                        {
                            Booked_Numbers IDNumberWithPromo = db.Booked_Numbers.FirstOrDefault(x => x.IDNumber == idNumber && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1) && x.PromotionID != null);
                            if (IDNumberWithPromo != null)
                            {
                                return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
                            }
                            Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.PromoCode.Code == promoCode && x.IDNumber == idNumber && x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1));
                            if (bookednumber == null)
                            {
                                var result = CAS_ServicesIntegrationObj.GetIDNumberActivatedSIMs(idNumber.Replace("-", "").Trim());
                                if (result.Code == "0")
                                {
                                    foreach (var item in result.ActivatedSIMs)
                                    {
                                        if (db.Booked_Numbers.Any(x => x.BookedNumber == item.MSISDN && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1) && x.PromotionID != null))
                                        {
                                            Count++;
                                            if (Count >= LimitPromoCodeToEID)
                                                return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
                                        }
                                    }
                                }
                                return 0;//Success
                            }
                            else
                            {
                                return -4; //"FAILED - This IDNumber Already Reserved same Promo";
                            }
                        }
                        else
                        {
                            return -5;// "FAILED - User Is Underage";
                        }
                    }
                    else
                    {
                        return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
                    }
                }
                else
                {
                    return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
                }
            }
        }
        /// <summary>
        /// Remove Special Characters
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string RemoveSpecialCharacters(string str)
        {
            return Regex.Replace(str, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);
        }
        /// <summary>
        /// Validate Promo With DevicesId
        /// </summary>
        /// <param name="devicesId"></param>
        /// <returns></returns>
        private bool ValidatePromoWithDevicesId(string devicesId)
        {
            bool result = true;
            using (WSCEntities db = new WSCEntities())
            {
                if (devicesId != null)
                    result = db.Booked_Numbers.Any(x => x.Registration.DeviceId == devicesId && x.PromotionID != null && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                else
                    return result;
            }
            return result;
        }
        /// <summary>
        /// RedeemPromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public LP.WSC.Micro.DataContract.Promotion.Promotion RedeemPromoCode(string promoCode, int regId, out ResponseCode responseCode)
        {
            PromoCode promocode = null;
            Booked_Numbers bookednumber = null;
            bool result = false;
            LP.WSC.Micro.DataContract.Promotion.Promotion promotion = new LP.WSC.Micro.DataContract.Promotion.Promotion();
            using (WSCEntities db = new WSCEntities())
            {
                bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                if (bookednumber != null)
                {
                    responseCode = ResponseCode.Success;
                    return promotion;
                    //promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now && x.PromoDiscount.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.Booster);
                    //if (promocode != null)
                    //{
                    //    promotion = ValidateCustomerPromotionEquation(bookednumber.BookedNumber, promocode.PromoDiscount, regId);
                    //    if (promotion != null) // todo check in PlanServiecs 
                    //    {
                    //        if (promocode.MaxNumberOfUses == -1)
                    //        {
                    //            db.PromotionHistory.Add(new PromotionHistory { CreationDate = DateTime.Now, PromoCodeID = promocode.ID, PromoDiscountID = promocode.PromoDiscount.ID, RegID = regId });
                    //            result = DirectSubscribeToServices(promotion, Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber, regId);
                    //            if (result)
                    //                responseCode = ResponseCode.Success;
                    //            else
                    //                responseCode = ResponseCode.FAILED;
                    //            db.SaveChanges();
                    //            return promotion;
                    //        }
                    //        else
                    //        {
                    //            int reservationcodecount = db.PromotionHistory.Where(x => x.PromoCodeID == promocode.ID).Count();
                    //            if (reservationcodecount < promocode.MaxNumberOfUses)
                    //            {
                    //                db.PromotionHistory.Add(new PromotionHistory { CreationDate = DateTime.Now, PromoCodeID = promocode.ID, PromoDiscountID = promocode.PromoDiscount.ID, RegID = regId });
                    //                result = DirectSubscribeToServices(promotion, Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber, regId);
                    //                if (result)
                    //                    responseCode = ResponseCode.Success;
                    //                else
                    //                    responseCode = ResponseCode.FAILED;

                    //                if (promocode.MaxNumberOfUses - reservationcodecount == 1)
                    //                {
                    //                    promocode.Status = 2;
                    //                }
                    //                db.SaveChanges();
                    //                return promotion;
                    //            }
                    //            else
                    //            {
                    //                responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                    //                return promotion;
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        responseCode = ResponseCode.CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle;
                    //        return promotion;
                    //    }

                    //}
                    //else
                    //{
                    //    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                    //    return promotion;
                    //}
                }
                else
                {
                    responseCode = ResponseCode.PhoneNumberNotFound;
                    return promotion;
                }
            }
        }
        /// <summary>
        /// ValidatePromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public LP.WSC.Micro.DataContract.Promotion.Promotion ValidatePromoCode(string promoCode, int regId, out ResponseCode responseCode)
        {
            PromoCode promocode = null;
            Booked_Numbers bookednumber = null;
            LP.WSC.Micro.DataContract.Promotion.Promotion promotion = new LP.WSC.Micro.DataContract.Promotion.Promotion();
            using (WSCEntities db = new WSCEntities())
            {
                promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                if (promocode != null)
                {
                    responseCode = ResponseCode.Success;
                    return promotion;

                    //if (promocode.PromoDiscount.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.Booster)
                    //{
                    //    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                    //    if (bookednumber != null)
                    //    {

                    //        promotion = ValidateCustomerPromotionEquation(bookednumber.BookedNumber, promocode.PromoDiscount, regId);
                    //        if (promotion != null)// todo check in PlanServiecs 
                    //        {
                    //            responseCode = ResponseCode.Success;
                    //            return promotion;
                    //        }
                    //        else
                    //        {
                    //            responseCode = ResponseCode.CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle;
                    //            return promotion;
                    //        }

                    //    }
                    //    else
                    //    {
                    //        responseCode = ResponseCode.PhoneNumberNotFound;
                    //        return promotion;
                    //    }
                    //}
                    //else
                    //{
                    //    responseCode = ResponseCode.Success;
                    //    return GetPromotionEquation(promocode.PromoDiscount, regId);
                    //}
                }
                else
                {
                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                    return promotion;
                }
            }

        }
        /// <summary>
        /// DirectSubscribeToServices
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planID"></param>
        /// <returns></returns>
        private bool DirectSubscribeToServices(LP.WSC.Micro.DataContract.Promotion.Promotion promotionDiscount, int equationId, string MSISDN, int regID)
        {
            Core.POPlanServices.ResultCode resultCode;

            using (WSCEntities db = new WSCEntities())
            {
                UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive);
                using (POPlanServices Client = new POPlanServices())
                {
                    var result = Client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { ProductCode = Client.GetProductCode(regID), CardId = userCreditCard.CreditID, MSISDN = MSISDN }, paymentMethod = Core.POPlanServices.ePaymentMethod.Unknown, ServiceIds = new List<int> { (int)promotionDiscount.Value }, Promotion = new PromotionRequest { PromotionId = equationId }, ProcessAction = eProcessAction.DirectSubscribe }, out resultCode);
                    if (resultCode.ErrorCode == "000")
                    {
                        db.BoostersHistory.Add(new BoostersHistory { BoostersID = promotionDiscount.Value.ToString(), DateTime = DateTime.Now, RegId = regID });
                        db.SaveChanges();
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Promotion-Subscribe", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        return false;
                    }

                }
            }
        }
        /// <summary>
        /// Validate Customer Promotion Equation(PromotionType) 
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>
        private LP.WSC.Micro.DataContract.Promotion.Promotion ValidateCustomerPromotionEquation(string MSISDN, PromoDiscount promoDiscount, int regId)
        {
            Core.POPlanServices.ResultCode resultCode;
            PromotionBenefit promotionBenefit;
            LP.WSC.Micro.DataContract.Promotion.Promotion promotion = null;
            using (POPlanServices client = new POPlanServices())
            {
                promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, MSISDN, new List<int> { Convert.ToInt32(promoDiscount.PlanID) }, out resultCode);
                if (resultCode.ErrorCode == "000" && promotionBenefit.IsAllowed)
                {
                    if (promoDiscount != null)
                    {
                        promotion = new DataContract.Promotion.Promotion { Type = promoDiscount.PromoDiscountType.DiscountType, Value = Convert.ToInt32(promoDiscount.PlanID) };
                    }
                }
            }
            return promotion;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private Service GetPlanById(int id)
        {
            List<Service> lservice;
            Core.POPlanServices.ResultCode result;
            Service service = new Service();
            using (POPlanServices client = new POPlanServices())
            {
                lservice = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { id } }, out result);
                if (result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    return lservice.FirstOrDefault(x => x.Id == id);
                }
            }
            return service;
        }
    }
}
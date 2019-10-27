//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using LP.WSC.Core.Utilites;
//using System.Text.RegularExpressions;
//using LP.WSC.DataAccess;
//using System.Configuration;
//using LP.WSC.Core.SessionsManagement;
//using VMSA.Common.ErrorHandling;
//using LP.WSC.Micro.DataContract.Promotion;
//using LP.WSC.Core.Integration;
//using LP.WSC.Core.General;
//using LP.WSC.Core.POPlanServices;
//using LP.WSC.Core.CRMIntegration;

//namespace LP.WSC.Micro.Promotion.API.v2
//{
//    public class Promotion
//    {
//        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
//        private int LimitPromoCodeToEID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LimitPromoCodeToEID"));
//        private bool ValidatePromoWithDevicesIdFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithDevicesIdFlag"));
//        private bool ValidatePromoWithIdNumberFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithIdNumberFlag"));
//        private int UnderAge = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UnderAge"));
//        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
//        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
//        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
//        private string Validity = ConfigurationManager.AppSettings.Get("Validity") ?? "30";
//        /// <summary>
//        /// Validate And Reserve Promo Code
//        /// </summary>
//        /// <param name="promoCode"></param>
//        /// <param name="idNumber"></param>
//        /// <param name="regId"></param>
//        /// <param name="code"></param>
//        /// <returns></returns>
//        public LP.WSC.Micro.DataContract.Promotion.PromotionV5 ValidateAndReservePromoCode(string promoCode, string idNumber, string devicesId, int regId, out int code)
//        {
//            Booked_Numbers bookednumber = null;
//            PromoCode promocode = null;
//            ReadCustomerResponse readCustomer = null;
//            int result = -1;
//            bool showEmiratesID = false; ;
//            LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5();
//            if (!string.IsNullOrEmpty(idNumber))
//                idNumber = RemoveSpecialCharacters(idNumber);
//            using (WSCEntities db = new WSCEntities())
//            {
//                bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
//                if (bookednumber != null)
//                {
//                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
//                    if (promocode != null && bookednumber.PromotionID == promocode.ID)
//                    {
//                        promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
//                        promotion.ShowId = showEmiratesID;
//                        code = 0;
//                        return promotion;
//                    }


//                    if (bookednumber.Registration != null && (bookednumber.Registration.CustomerID != null || bookednumber.Registration?.Registration2?.CustomerID != null))
//                    {
//                        readCustomer = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = bookednumber.Registration?.CustomerID ?? bookednumber.Registration.Registration2.AccountNumber });
//                    }
//                    if (promocode?.PromoDiscount?.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.RefererCode)
//                    {
//                        if (!promocode.Registration.Any(x => x.IsActive && (x.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1) || !(x.IsPlanPaused == true && x.ScheduledActionDate < DateTime.Now))))
//                        {
//                            code = -2;
//                            return promotion;
//                        }
//                    }
//                    if (promocode != null)
//                    {
//                        if (promocode.MaxNumberOfUses == -1)
//                        {

//                            if (bookednumber.PromotionID != null)
//                            {
//                                CancelPromotionEquation(Convert.ToInt32(bookednumber.PromotionID));
//                                bookednumber.PromotionID = null;
//                            }
//                            result = ValidatePromoWithIdNumber(idNumber, promoCode, devicesId, regId, promocode?.PromoDiscount, readCustomer, out showEmiratesID);
//                            if (result != 0)
//                            {
//                                code = result;
//                                return promotion;
//                            }
//                            bookednumber.PromotionID = promocode.ID;
//                            bookednumber.IDNumber = idNumber;
//                            db.SaveChanges();
//                            promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
//                            promotion.ShowId = showEmiratesID;
//                            code = 0;
//                            return promotion;
//                        }
//                        else
//                        {
//                            int reservationcodecount = db.Booked_Numbers.Where(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || (x.ReservationStatus == (int)ReservationType.Termination && x.BookingStatus == 1)) && (x.PromotionID == promocode.ID)).Count();
//                            if (reservationcodecount < promocode.MaxNumberOfUses)
//                            {
//                                if (bookednumber.PromotionID != null)
//                                {
//                                    CancelPromotionEquation(Convert.ToInt32(bookednumber.PromotionID));
//                                    bookednumber.PromotionID = null;
//                                }
//                                result = ValidatePromoWithIdNumber(idNumber, promoCode, devicesId, regId, promocode?.PromoDiscount, readCustomer, out showEmiratesID);
//                                if (result != 0)
//                                {
//                                    code = result;
//                                    return promotion;
//                                }
//                                bookednumber.PromotionID = promocode.ID;
//                                bookednumber.IDNumber = idNumber;
//                                if (promocode.MaxNumberOfUses - reservationcodecount == 1)
//                                {
//                                    promocode.Status = 2;
//                                }
//                                promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
//                                promotion.ShowId = showEmiratesID;
//                                db.SaveChanges();
//                                code = 0;
//                                return promotion;
//                            }
//                            else
//                            {
//                                code = -3;
//                                return promotion;
//                            }
//                        }
//                    }
//                    else
//                    {
//                        code = -2;
//                        return promotion;
//                    }
//                }
//                else
//                {
//                    code = -1;
//                    return promotion;
//                }

//            }

//        }
//        /// <summary>
//        /// Get Promotion Equation(PromotionType)
//        /// </summary>
//        /// <param name="equationId"></param>
//        /// <returns></returns>
//        private LP.WSC.Micro.DataContract.Promotion.PromotionV5 GetPromotionEquation(PromoDiscount promoDiscount, int regId)
//        {
//            Core.POPlanServices.ResultCode resultCode;
//            PromotionBenefit promotionBenefit;
//            LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5();
//            switch (promoDiscount.DiscountTypeID)
//            {
//                case (int)DataContract.Promotion.PromoDiscountType.RefererCode:
//                    promotion.Type = promoDiscount.Name;
//                    promotion.Category = ePromotionCategory.FreePlan.ToString();
//                    promotion.Plan = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
//                    promotion.ID = promoDiscount.ID;
//                    promotion.SchedulingType = eSchedulingType.None.ToString();
//                    promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                    break;
//                case (int)DataContract.Promotion.PromoDiscountType.Recurring:
//                    promotion.Type = promoDiscount.Name;
//                    promotion.Category = ePromotionCategory.FreePlan.ToString();
//                    promotion.Plan = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
//                    promotion.ID = promoDiscount.ID;
//                    promotion.SchedulingType = eSchedulingType.None.ToString();
//                    promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                    break;
//                case (int)DataContract.Promotion.PromoDiscountType.Booster:
//                    promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
//                    promotion.Category = ePromotionCategory.FreePlan.ToString();
//                    promotion.Plan = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
//                    promotion.ID = promoDiscount.ID;
//                    promotion.SchedulingType = eSchedulingType.None.ToString();
//                    promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                    break;
//                case (int)DataContract.Promotion.PromoDiscountType.AmountDiscount:
//                    using (POPlanServices client = new POPlanServices())
//                    {
//                        promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode, CommonUtilites.GetParentAccountNumber(regId));
//                        if (promotionBenefit != null)
//                        {
//                            if (resultCode.ErrorCode == "000")
//                            {
//                                promotion.Value = promotionBenefit.DiscountAmount;
//                                promotion.Type = promoDiscount.Name;
//                                promotion.Category = ePromotionCategory.AmountDiscount.ToString();
//                                promotion.ID = promoDiscount.ID;
//                                promotion.SchedulingType = eSchedulingType.None.ToString();
//                                promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                            }
//                        }
//                        else
//                        {
//                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
//                        }
//                    }
//                    break;

//                case (int)DataContract.Promotion.PromoDiscountType.CashBack:
//                    using (POPlanServices client = new POPlanServices())
//                    {
//                        promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode, CommonUtilites.GetParentAccountNumber(regId));
//                        if (promotionBenefit != null)
//                        {
//                            if (resultCode.ErrorCode == "000")
//                            {
//                                promotion.Value = promotionBenefit.CashBackAmount;
//                                promotion.Type = promoDiscount.Name;
//                                promotion.Category = ePromotionCategory.CashBack.ToString();
//                                promotion.ID = promoDiscount.ID;
//                                promotion.SchedulingType = eSchedulingType.None.ToString();
//                                promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                            }
//                        }
//                        else
//                        {
//                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
//                        }
//                    }
//                    break;

//                case (int)DataContract.Promotion.PromoDiscountType.PercentDiscount:
//                    using (POPlanServices client = new POPlanServices())
//                    {
//                        promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode, CommonUtilites.GetParentAccountNumber(regId));
//                        if (promotionBenefit != null)
//                        {
//                            if (resultCode.ErrorCode == "000")
//                            {
//                                promotion.Value = promotionBenefit.DiscountPercentage;
//                                promotion.Type = promoDiscount.Name;
//                                promotion.Category = ePromotionCategory.PercentDiscount.ToString();
//                                promotion.ID = promoDiscount.ID;
//                                promotion.SchedulingType = eSchedulingType.None.ToString();
//                                promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                            }
//                        }
//                        else
//                        {
//                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
//                        }
//                    }
//                    break;
//                default:
//                    promotion.Type = promoDiscount.Name;
//                    promotion.Category = ePromotionCategory.None.ToString();
//                    promotion.ID = promoDiscount.ID;
//                    promotion.SchedulingType = eSchedulingType.None.ToString();
//                    promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                    break;
//            }

//            return promotion;
//        }
//        /// <summary>
//        /// Cancel Promotion Equation
//        /// </summary>
//        /// <param name="PromoID"></param>
//        /// <returns></returns>
//        private bool CancelPromotionEquation(int PromoID)
//        {
//            using (WSCEntities db = new WSCEntities())
//            {
//                var promocode = db.PromoCode.FirstOrDefault(x => x.ID == PromoID && x.Status == 2);
//                if (promocode != null)
//                {
//                    promocode.Status = 1;
//                    db.SaveChanges();
//                }
//            }
//            return true;
//        }
//        /// <summary>
//        /// Validate Emirates ID Number Format
//        /// </summary>
//        /// <param name="idNumber"> ex: 784-1934-1234567-1</param>
//        /// <returns></returns>
//        ///
//        private int ValidatePromoWithIdNumber(string idNumber, string promoCode, string devicesId, int regId, PromoDiscount promoDiscount, ReadCustomerResponse readCustomer, out bool showEmiratesID)
//        {
//            using (WSCEntities db = new WSCEntities())
//            {
//                if ((bool)promoDiscount.ShowEmiratesID)
//                {
//                    int age = -1;
//                    string DOB = "";
//                    int Count = 0;
//                    string idType = string.Empty;
//                    showEmiratesID = (bool)promoDiscount.ShowEmiratesID;
//                    if (readCustomer.Data != null && readCustomer.Data.idnumber != null && readCustomer.Data?.idtype != null)
//                    {
//                        idNumber = readCustomer.Data.idnumber;
//                        idType = readCustomer.Data.idtype;
//                        age = CommonUtilites.GetAge(readCustomer.Data.birthdate);
//                        showEmiratesID = false;

//                    }
//                    else if (idNumber == "ValidateOnly")
//                    {
//                        return 0;//Success
//                    }
//                    CAS_ServicesIntegration CAS_ServicesIntegrationObj = new CAS_ServicesIntegration();
//                    if (!string.IsNullOrEmpty(idNumber))
//                        idNumber = RemoveSpecialCharacters(idNumber);
//                    else
//                    {
//                        return -6; //"FAILED ;
//                    }
//                    if (!ValidatePromoWithDevicesId(devicesId) || !ValidatePromoWithDevicesIdFlag)
//                    {
//                        //if (Regex.Match(idNumber.Trim(), @"^(784)([0-9]{12})").Success)
//                        //{
//                        //bool sikpCheckAge = false;
//                        //DOB = idNumber.Substring(3, 4);
//                        //age = DateTime.Now.Year - Convert.ToInt32(DOB);
//                        if (age >= UnderAge || age == -1)
//                        {
//                            Booked_Numbers IDNumberWithPromo = db.Booked_Numbers.FirstOrDefault(x => x.IDNumber == idNumber && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1) && x.PromotionID != null);
//                            if (IDNumberWithPromo != null)
//                            {
//                                return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
//                            }
//                            Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.PromoCode.Code == promoCode && x.IDNumber == idNumber && x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1));
//                            if (bookednumber == null)
//                            {
//                                var result = CAS_ServicesIntegrationObj.GetIDNumberActivatedSIMs(idNumber.Replace("-", "").Trim());
//                                if (result.Code == "0" && result.ActivatedSIMs.Count() > 0)
//                                {
//                                    foreach (var item in result.ActivatedSIMs)
//                                    {
//                                        if (db.Booked_Numbers.Any(x => x.BookedNumber == item.MSISDN && ((x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.BookingStatus == 1) && x.PromotionID != null))
//                                        {
//                                            Count++;
//                                            if (string.IsNullOrEmpty(idType))
//                                            {
//                                                if (Count >= LimitPromoCodeToEID)
//                                                    return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
//                                            }
//                                            else
//                                            {
//                                                switch (idType)
//                                                {
//                                                    case "emiratesid":
//                                                        if (promoDiscount.EmiratesID == 0 || Count >= promoDiscount.EmiratesID)
//                                                            return -6;
//                                                        break;
//                                                    case "gccid":
//                                                        if (promoDiscount.GCC == 0 || Count >= promoDiscount.GCC)
//                                                            return -6;
//                                                        break;
//                                                    case "passport":
//                                                        if (promoDiscount.Passport == 0 || Count >= promoDiscount.Passport)
//                                                            return -6;
//                                                        break;
//                                                    default:
//                                                        return -6;

//                                                }
//                                            }
//                                        }
//                                    }
//                                }
//                                else
//                                {
//                                    if (string.IsNullOrEmpty(idType))
//                                    {
//                                        if (Count >= LimitPromoCodeToEID)
//                                            return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
//                                    }
//                                    else
//                                    {
//                                        switch (idType)
//                                        {
//                                            case "emiratesid":
//                                                if (promoDiscount.EmiratesID == 0 || Count >= promoDiscount.EmiratesID)
//                                                    return -6;
//                                                break;
//                                            case "gccid":
//                                                if (promoDiscount.GCC == 0 || Count >= promoDiscount.GCC)
//                                                    return -6;
//                                                break;
//                                            case "passport":
//                                                if (promoDiscount.Passport == 0 || Count >= promoDiscount.Passport)
//                                                    return -6;
//                                                break;
//                                            default:
//                                                return -6;

//                                        }
//                                    }
//                                }
//                                return 0;//Success
//                            }
//                            else
//                            {
//                                return -4; //"FAILED - This IDNumber Already Reserved same Promo";
//                            }
//                        }
//                        else
//                        {
//                            return -5;// "FAILED - User Is Underage";
//                        }
//                    }
//                    else
//                    {
//                        return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
//                    }
//                    //}
//                    //else
//                    //{
//                    //    return -6; //"FAILED - You need a valid Emirates ID to validate the promo code.";
//                    //}
//                }
//                else
//                {
//                    showEmiratesID = false;
//                    return 0;//Success
//                }
//            }
//        }
//        /// <summary>
//        /// Remove Special Characters
//        /// </summary>
//        /// <param name="str"></param>
//        /// <returns></returns>
//        public static string RemoveSpecialCharacters(string str)
//        {
//            return Regex.Replace(str, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);
//        }
//        /// <summary>
//        /// Validate Promo With DevicesId
//        /// </summary>
//        /// <param name="devicesId"></param>
//        /// <returns></returns>
//        private bool ValidatePromoWithDevicesId(string devicesId)
//        {
//            bool result = true;
//            using (WSCEntities db = new WSCEntities())
//            {
//                if (devicesId != null)
//                    result = db.Booked_Numbers.Any(x => x.Registration.DeviceId == devicesId && x.PromotionID != null && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
//                else
//                    return result;
//            }
//            return result;
//        }
//        /// <summary>
//        /// RedeemPromoCode
//        /// </summary>
//        /// <param name="promoCode"></param>
//        /// <param name="regId"></param>
//        /// <param name="responseCode"></param>
//        /// <returns></returns>
//        public LP.WSC.Micro.DataContract.Promotion.PromotionV5 RedeemPromoCode(string promoCode, int regId, out ResponseCode responseCode)
//        {
//            PromoCode promocode = null;
//            Booked_Numbers bookednumber = null;
//            bool result = false;
//            LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5();
//            using (WSCEntities db = new WSCEntities())
//            {
//                bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
//                if (bookednumber != null)
//                {
//                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now && (x.PromoDiscount.EligibilityTypeID == (int)DataContract.Promotion.EligibilityType.AfterSales|| x.PromoDiscount.EligibilityTypeID == (int)DataContract.Promotion.EligibilityType.ALL));
//                    if (promocode != null)
//                    {
//                        promotion = ValidateCustomerPromotionEquation(bookednumber.BookedNumber, promocode.PromoDiscount, regId);
//                        if (promotion != null) // todo check in PlanServiecs 
//                        {
//                            if (promocode.MaxNumberOfUses == -1)
//                            {
//                                if (promocode.PromoDiscount.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.Booster)
//                                {
//                                    result = DirectSubscribeToServices(promotion, Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber, regId);
//                                }
//                                else
//                                {
//                                    result = AddPromotion(Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber);
//                                }

//                                if (result)
//                                {
//                                    responseCode = ResponseCode.Success;
//                                    db.PromotionHistory.Add(new PromotionHistory { CreationDate = DateTime.Now, PromoCodeID = promocode.ID, PromoDiscountID = promocode.PromoDiscount.ID, RegID = regId });
//                                }
//                                else
//                                    responseCode = ResponseCode.FAILED;
//                                db.SaveChanges();
//                                return promotion;
//                            }
//                            else
//                            {
//                                int reservationcodecount = db.PromotionHistory.Where(x => x.PromoCodeID == promocode.ID).Count();
//                                if (reservationcodecount < promocode.MaxNumberOfUses)
//                                {

//                                    if (promocode.PromoDiscount.DiscountTypeID == (int)DataContract.Promotion.PromoDiscountType.Booster)
//                                    {
//                                        result = DirectSubscribeToServices(promotion, Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber, regId);
//                                    }
//                                    else
//                                    {
//                                        result = AddPromotion(Convert.ToInt32(promocode.PromoDiscount.PricingEquationID), bookednumber.BookedNumber);
//                                    }

//                                    if (result)
//                                    {
//                                        responseCode = ResponseCode.Success;
//                                        db.PromotionHistory.Add(new PromotionHistory { CreationDate = DateTime.Now, PromoCodeID = promocode.ID, PromoDiscountID = promocode.PromoDiscount.ID, RegID = regId });
//                                    }
//                                    else
//                                        responseCode = ResponseCode.FAILED;

//                                    if (promocode.MaxNumberOfUses - reservationcodecount == 1)
//                                    {
//                                        promocode.Status = 2;
//                                    }
//                                    db.SaveChanges();
//                                    return promotion;
//                                }
//                                else
//                                {
//                                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
//                                    return promotion;
//                                }
//                            }
//                        }
//                        else
//                        {
//                            responseCode = ResponseCode.CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle;
//                            return promotion;
//                        }

//                    }
//                    else
//                    {
//                        responseCode = ResponseCode.PromoCodeNotExistOrExpired;
//                        return promotion;
//                    }
//                }
//                else
//                {
//                    responseCode = ResponseCode.PhoneNumberNotFound;
//                    return promotion;
//                }
//            }
//        }
//        /// <summary>
//        /// ValidatePromoCode
//        /// </summary>
//        /// <param name="promoCode"></param>
//        /// <param name="responseCode"></param>
//        /// <returns></returns>
//        public booleanResult ValidatePromoCode(string promoCode, int regId, out ResponseCode responseCode)
//        {
//            PromoCode promocode = null;
//            Booked_Numbers bookednumber = null;
//            booleanResult promotion = new booleanResult();
//            string devicesId = ClientContext.Instance["Virgin-Device-Id"];
//            ReadCustomerResponse readCustomer = null;
//            int result = 0;
//            bool showEmiratesID = false; ;
//            using (WSCEntities db = new WSCEntities())
//            {
//                promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
//                if (promocode != null)
//                {
//                    if (promocode.PromoDiscount.EligibilityTypeID == (int)EligibilityType.AfterSales)
//                    {
//                        bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
//                        if (bookednumber != null)
//                        {

//                            promotion = ValidateCustomerPromotionEquation(bookednumber.BookedNumber, promocode.PromoDiscount, regId);
//                            if (promotion.ID != 0)// todo check in PlanServiecs 
//                            {
//                                responseCode = ResponseCode.Success;
//                                return promotion;
//                            }
//                            else
//                            {
//                                responseCode = ResponseCode.CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle;
//                                return promotion;
//                            }

//                        }
//                        else
//                        {
//                            responseCode = ResponseCode.PhoneNumberNotFound;
//                            return promotion;
//                        }
//                    }
//                    else
//                    {

//                        responseCode = ResponseCode.Success;
//                        Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);


//                        if (registration != null && (registration.CustomerID != null || registration?.Registration2?.CustomerID != null))
//                        {
//                            readCustomer = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = registration?.CustomerID ?? registration.Registration2.CustomerID });
                             
//                        }
//                        result = ValidatePromoWithIdNumber("ValidateOnly", promoCode, devicesId, regId, promocode?.PromoDiscount, readCustomer, out showEmiratesID);
//                        if (result != 0)
//                        {
//                            if (result == -1)
//                            {
//                                responseCode = ResponseCode.NoReservedNumber;
//                                return promotion;

//                            }
//                            else if (result == -2 || result == -3)
//                            {
//                                responseCode = ResponseCode.PromoCodeNotExistOrExpired;
//                                return promotion;
//                            }
//                            else if (result == -4)
//                            {
//                                responseCode = ResponseCode.Youalreadyusedthispromocode;
//                                return promotion;
//                            }
//                            else if (result == -5)
//                            {
//                                responseCode = ResponseCode.Youhavetobeover21yearsoldtosignup;
//                                return promotion;

//                            }
//                            else if (result == -6)
//                            {
//                                responseCode = ResponseCode.YouneedavalidEmiratesIDtovalidatethepromocode;
//                                return promotion;
//                            }

//                        }
//                        promotion = GetPromotionEquation(promocode.PromoDiscount, regId);
//                        promotion.ShowId = showEmiratesID;
//                        return promotion;
//                    }
//                }
//                else
//                {
//                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
//                    return promotion;
//                }
//            }

//        }
//        /// <summary>
//        /// DirectSubscribeToServices
//        /// </summary>
//        /// <param name="MSISDN"></param>
//        /// <param name="planID"></param>
//        /// <returns></returns>
//        private bool DirectSubscribeToServices(LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotionDiscount, int equationId, string MSISDN, int regID)
//        {
//            Core.POPlanServices.ResultCode resultCode;

//            using (WSCEntities db = new WSCEntities())
//            {
//                // UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive);
//                using (POPlanServices Client = new POPlanServices())
//                {
//                    var result = Client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { ProductCode = Client.GetProductCode(regID), MSISDN = MSISDN }, paymentMethod = Core.POPlanServices.ePaymentMethod.Unknown, ServiceIds = new List<int> { (int)promotionDiscount.Plan.ID }, Promotion = new PromotionRequest { PromotionId = equationId }, ProcessAction = eProcessAction.DirectSubscribe }, out resultCode);
//                    if (resultCode.ErrorCode == "000")
//                    {
//                        return true;
//                    }
//                    else
//                    {
//                        LP.WSC.Core.Logs.Logs.IntegrationError("Promotion-Subscribe", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
//                        return false;
//                    }
//                }
//            }
//        }

//        private bool AddPromotion(int equationId, string MSISDN)
//        {
//            Core.POPlanServices.ResultCode resultCode;

//            using (WSCEntities db = new WSCEntities())
//            {
//                using (POPlanServices Client = new POPlanServices())
//                {
//                    var result = Client.AddPromotion(MSISDN, equationId, out resultCode);
//                    if (resultCode.ErrorCode == "000")
//                    {
//                        db.SaveChanges();
//                        return true;
//                    }
//                    else
//                    {
//                        LP.WSC.Core.Logs.Logs.IntegrationError("Promotion-Subscribe", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
//                        return false;
//                    }
//                }
//            }
//        }
//        /// <summary>
//        /// Validate Customer Promotion Equation(PromotionType) 
//        /// </summary>
//        /// <param name="equationId"></param>
//        /// <returns></returns>
//        private LP.WSC.Micro.DataContract.Promotion.PromotionV5 ValidateCustomerPromotionEquation(string MSISDN, PromoDiscount promoDiscount, int regId)
//        {
//            Core.POPlanServices.ResultCode resultCode;
//            PromotionBenefit promotionBenefit;
//            LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new DataContract.Promotion.PromotionV5();
//            using (POPlanServices client = new POPlanServices())
//            {
//                promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, MSISDN, new List<int> { Convert.ToInt32(promoDiscount?.PlanID) }, out resultCode, CommonUtilites.GetParentAccountNumber(regId));
//                if (resultCode.ErrorCode == "000")
//                {
//                    if (promoDiscount.PlanID != null)
//                    {
//                        if (promoDiscount != null && promotionBenefit.IsAllowed)
//                        {
//                            promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
//                            promotion.Category = ePromotionCategory.FreePlan.ToString();
//                            promotion.Plan = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
//                            promotion.ID = promoDiscount.ID;
//                            promotion.SchedulingType = eSchedulingType.None.ToString();
//                            promotion.ShowId = (bool)promoDiscount.ShowEmiratesID;
//                        }
//                    }
//                    else
//                    {
//                        promotion = GetCustomerPromotion(promotionBenefit);
//                    }
//                }
//            }
//            return promotion;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="id"></param>
//        /// <returns></returns>
//        private Plan GetPlanById(int id)
//        {
//            using (WSCEntities db = new WSCEntities())
//            {
//                Plan plan = new Plan();
//                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
//                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
//                using (POPlanServices client = new POPlanServices())
//                {
//                    var service = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { id } }, out resultCode)?.FirstOrDefault();
//                    if (service != null)
//                    {
//                        double orignalSize = 0;
//                        string orignalUnit = string.Empty;
//                        plan.Category = (int)service.ServiceCategory;
//                        plan.ID = service.Id;
//                        if (service.ServiceCategory != eServiceCategory.AddOn)
//                        {
//                            if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
//                            {
//                                orignalSize = GetSizeType(service.InitialValue).Size;
//                                orignalUnit = GetSizeType(service.InitialValue).Type;
//                            }
//                            plan.ID = service.Id;
//                            plan.Name = service.Name;
//                            plan.Price = service.Cost;
//                            plan.Type = ((int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString());
//                            plan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
//                            plan.Validity = service.DurationInDays == -1 ? Validity : plan.Validity = service.DurationInDays.ToString();
//                            plan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
//                            if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
//                            {
//                                plan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
//                            }
//                        }
//                    }

//                }

//                return plan;
//            }
//        }

//        #region---------UnitMaping-------------
//        private long ConvertMillisecondsToMinutes(double milliseconds)
//        {
//            return Convert.ToInt64(milliseconds);//Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(milliseconds).TotalSeconds));
//        }
//        private SizeType GetSizeType(double byteCount)
//        {
//            SizeType data = new SizeType() { Type = "GB", Size = 0 };
//            data.Size = byteCount;
//            data.Type = "bytes";
//            return data;
//        }
//        private string UnitMaping(eMeasurementUnit unit)
//        {
//            if (unit == eMeasurementUnit.MilliSeconds)
//            {
//                return "milliseconds";
//            }
//            else if (unit == eMeasurementUnit.SMSs)
//            {
//                return "sms";
//            }
//            else if (unit == eMeasurementUnit.BYTES)
//            {
//                return "bytes";
//            }
//            return string.Empty;
//        }
//        #endregion------------------------------



//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="scheduledCustomerPromotion"></param>
//        /// <returns></returns>
//        public LP.WSC.Micro.DataContract.Promotion.PromotionV5 GetCustomerPromotion(PromotionBenefit scheduledCustomerPromotion)
//        {
//            LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5();
//            if (scheduledCustomerPromotion != null)
//            {
//                ePromotionCategory category = GetPromtionCategory(scheduledCustomerPromotion);
//                switch (category)
//                {
//                    case ePromotionCategory.CashBack:
//                        promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5 { Category = category.ToString(), SchedulingType = eSchedulingType.None.ToString(), ID = scheduledCustomerPromotion.PromotionId, Type = scheduledCustomerPromotion.Name, Value = scheduledCustomerPromotion.CashBackAmount, StartDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), EndDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1)) };
//                        break;
//                    case ePromotionCategory.AmountDiscount:
//                        promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5 { Category = category.ToString(), SchedulingType = eSchedulingType.None.ToString(), ID = scheduledCustomerPromotion.PromotionId, Type = scheduledCustomerPromotion.Name, Value = scheduledCustomerPromotion.DiscountAmount, StartDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), EndDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1)) };
//                        break;
//                    case ePromotionCategory.PercentDiscount:
//                        promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5 { Category = category.ToString(), SchedulingType = eSchedulingType.None.ToString(), ID = scheduledCustomerPromotion.PromotionId, Type = scheduledCustomerPromotion.Name, Value = scheduledCustomerPromotion.DiscountPercentage, StartDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), EndDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1)) };
//                        break;
//                    case ePromotionCategory.FreePlan:
//                        Plan plan = GetPlanById(scheduledCustomerPromotion.FreeServiceId);
//                        if (plan?.Category == (int)eServiceCategory.AddOn)
//                        {
//                            promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5 { Category = eServiceCategory.AddOn.ToString(), SchedulingType = eSchedulingType.None.ToString(), ID = scheduledCustomerPromotion.PromotionId, Type = scheduledCustomerPromotion.Name, StartDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), EndDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", scheduledCustomerPromotion?.ExpiryDate) };
//                        }
//                        else
//                        {
//                            promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5 { Category = category.ToString(), SchedulingType = eSchedulingType.None.ToString(), ID = scheduledCustomerPromotion.PromotionId, Type = scheduledCustomerPromotion.Name, Plan = plan, StartDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), EndDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1)) };
//                        }
//                        break;
//                }
//            }
//            return promotion;
//        }


//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="promotionBenefit"></param>
//        /// <returns></returns>
//        private ePromotionCategory GetPromtionCategory(PromotionBenefit promotionBenefit)
//        {
//            if (!string.IsNullOrWhiteSpace(promotionBenefit.Category) && promotionBenefit.Category.ToLower().Trim().Contains(ePromotionCategory.CashBack.ToString().ToLower()))
//                return ePromotionCategory.CashBack;
//           else if (promotionBenefit.DiscountPercentage > 0)
//                return ePromotionCategory.PercentDiscount;
//            else if (promotionBenefit.DiscountAmount > 0)
//                return ePromotionCategory.AmountDiscount;
//            else if (promotionBenefit.FreeServiceId != 0)
//                return ePromotionCategory.FreePlan;
//            else
//                return ePromotionCategory.None;
//        }
//    }

//}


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
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.Promotion.API.v3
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
        private int MGMExpiryPeriodInMin = Convert.ToInt32(ConfigurationManager.AppSettings.Get("MGMExpiryPeriodInMin"));



        /// <summary>
        /// ValidatePromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<ValidatePromoCodeV5> ValidatePromoCode(bool Is5G, string MSISDN, string promoCode, int regId, out ResponseCode responseCode)
        {
            LP.WSC.Micro.Promotion.API.v3.PromotionService.svc.PromotionBenefit promotionBenefit = new LP.WSC.Micro.Promotion.API.v3.PromotionService.svc.PromotionBenefit();
            List<LP.WSC.Micro.Promotion.API.v3.PromotionService.svc.PromotionBenefit> ListOfpromotionBenefit = new List<LP.WSC.Micro.Promotion.API.v3.PromotionService.svc.PromotionBenefit>();
            PromoCode promocode = null;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers bookednumber = null;
            List<ValidatePromoCodeV5> promotion = new List<ValidatePromoCodeV5>();
            string devicesId = (string)HttpClientContext.Get("Virgin-Device-Id");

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
                    promocode = db.PromoCode.Include("ExtraPromoCode").FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                }

                if (promocode == null)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;
                    return promotion;
                }

                if ((promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1) && db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;

                    return promotion;
                }
                if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    if (promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1)
                    {

                        responseCode = ResponseCode.PromoNotValidAnyMore;

                        return promotion;
                    }
                }
                if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promocode.ID && x.RegID == regId))
                {
                    responseCode = ResponseCode.ThisPromoCodeIsAlreadyUsed;
                    return promotion;

                }
                var lstCustomerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).ToList();
                if (lstCustomerAgeRange != null)
                {
                    foreach (CustomerAgeRange oCustomerAgeRange in lstCustomerAgeRange)
                    {
                        if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promocode.ID && x.RegID == oCustomerAgeRange.SubRegId))
                        {
                            responseCode = ResponseCode.ThisPromoCodeIsAlreadyUsed;
                            return promotion;
                        }
                    }
                }
                if (promocode != null && promocode.PluginCode != null)
                {
                    if (MSISDN != null)
                    {
                        if (promocode.IsMGM != true)
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => /*x.RegId == regId &&*/ x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        else
                        {

                            var promoforlater = db.PromoForLater.FirstOrDefault(e => e.RegID == regId && e.PromoCodeID == promocode.ID);
                            if (promoforlater != null)
                            {
                                if (db.PromoCode.Any(x => x.ID == promoforlater.PromoCodeID && x.IsMGM == true))
                                {
                                    if (promoforlater.ExpiryTime != null && promoforlater.ExpiryTime <= DateTime.Now)
                                    {
                                        if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promoforlater.PromoCodeID && x.RegID == regId))
                                        {
                                            responseCode = ResponseCode.ThisCustomerAlreadyRedeemedMGMCode;
                                            return promotion;
                                        }
                                    }
                                    else
                                    {
                                        if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promoforlater.PromoCodeID && x.RegID == regId))
                                        {
                                            responseCode = ResponseCode.ThisCustomerAlreadyRedeemedMGMCode;
                                            return promotion;
                                        }

                                    }

                                }
                            }
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                            if (bookednumber != null && bookednumber.ID == promocode.BookedNumberId)
                            {
                                responseCode = ResponseCode.YouAlreadyGeneratedTheCode;
                                return promotion;
                            }
                        }
                        if (bookednumber == null)
                        {
                            responseCode = ResponseCode.PhoneNumberNotFound;
                            return promotion;
                        }
                    }
                    using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                    {
                        POPlanServices POclient = new POPlanServices();
                        if (MSISDN != null && !string.IsNullOrEmpty(MSISDN) && bookednumber.BookingStatus == 1 && promocode.IsMGM != true)
                        {
                            var CustomerSubscripthioninfo = POclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                            if (promocode.ExtraPromoCode != null && promocode.ExtraPromoCode.Count > 0)
                            {

                                if (resultCode.ErrorCode == "000" && CustomerSubscripthioninfo != null)
                                {
                                    List<CustomerService> promos = CustomerSubscripthioninfo.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.Promotion).ToList();

                                    foreach (var promo in promos)
                                    {
                                        if (promo.FreePlanSubscription != null && promo.FreePlanSubscription.PromotionId == promocode.PromoID)
                                        {
                                            responseCode = ResponseCode.YouAluradyhavethispromo;
                                            return promotion;
                                        }
                                    }
                                }
                                foreach (var ExtraPromo in promocode.ExtraPromoCode)
                                {
                                    if (resultCode.ErrorCode == "000" && CustomerSubscripthioninfo != null)
                                    {
                                        List<CustomerService> promos = CustomerSubscripthioninfo.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.Promotion).ToList();

                                        foreach (var promo in promos)
                                        {
                                            if (promo.FreePlanSubscription != null && promo.FreePlanSubscription.PromotionId == ExtraPromo.PromoID)
                                            {
                                                responseCode = ResponseCode.YouAluradyhavethispromo;
                                                return promotion;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, null);
                                if (resultCode.ErrorCode == "000" && CustomerSubscripthioninfo != null)
                                {
                                    List<CustomerService> promos = CustomerSubscripthioninfo.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.Promotion).ToList();

                                    foreach (var promo in promos)
                                    {
                                        if (promo.FreePlanSubscription != null && promo.FreePlanSubscription.PromotionId == promocode.PromoID)
                                        {
                                            responseCode = ResponseCode.YouAluradyhavethispromo;
                                            return promotion;
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            bool IsMGM = promocode.IsMGM ?? false;
                            if (IsMGM)
                            {
                                DateTime UserActivationDateTime = DateTime.MinValue;
                                SubscribtionData subscribtionDetails = null;
                                int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                                if (NobillResult == 0)
                                {
                                    string accountNumber = subscribtionDetails.account_number;
                                    ActivationService.GetClient Client = new ActivationService.GetClient();
                                    try
                                    {
                                        var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                        UserActivationDateTime = ActivationDetails.ActivationDate;
                                    }
                                    catch
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                        responseCode = ResponseCode.UnknownErrorFromNobil;
                                        return promotion;
                                    }
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + bookednumber.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                                    responseCode = ResponseCode.UnknownErrorFromNobil;
                                    return promotion;
                                }
                                int NoOfActiveDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays"));
                                if (!((DateTime.Now.AddDays(-NoOfActiveDays)) > UserActivationDateTime))
                                {
                                    if (UserActivationDateTime > DateTime.ParseExact(ConfigurationManager.AppSettings.Get("MGMDateOfUserActivation"), "yyyy-MM-dd HH:mm:ss,fff", System.Globalization.CultureInfo.InvariantCulture))
                                    {
                                        if (promocode.ExpiryDate > DateTime.Now)
                                        {
                                            ValidatePromoCodeV5 Promo = new ValidatePromoCodeV5();
                                            Promo.Type = ConfigurationManager.AppSettings.Get("MGMPromoType");
                                            Promo.Value = "";
                                            Promo.PromotionCategory = "MGM";
                                            promotion.Add(Promo);
                                            using (new OperationContextScope(client.InnerChannel))
                                            {
                                                Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                                                var generatorCustomer = db.Booked_Numbers.FirstOrDefault(x => x.ID == promocode.BookedNumberId);
                                                promotionDetails.Add("ReferrerMSISDN", generatorCustomer.BookedNumber);
                                                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                                promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, promotionDetails);
                                            }



                                            if (!promotionBenefit.IsApplicable)
                                            {
                                                responseCode = ResponseCode.TheMGMPromoReachedTheMax;
                                                //responseCode = ResponseCode.Success;
                                                return promotion;
                                            }
                                            else
                                            {

                                                responseCode = ResponseCode.Success;
                                                return promotion;
                                            }


                                        }
                                        else
                                        {
                                            responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                                            return promotion;
                                        }
                                    }
                                    else
                                    {
                                        responseCode = ResponseCode.TheUserActivationDateBeforeTheAllowedPeriod;
                                        return promotion;
                                    }
                                }
                                else
                                {

                                    responseCode = ResponseCode.MustBeActiveLessThanMonthAgo;
                                    return promotion;
                                }
                            }
                            if (string.IsNullOrWhiteSpace(MSISDN))
                            {
                                bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                if (bookednumber != null)
                                    MSISDN = bookednumber.BookedNumber;
                            }
                            UserSelectedPlan planDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);

                            if (planDetails != null && bookednumber.BookingStatus != 1 && promocode.Deeplink == null)
                            {
                                List<int> servicesList = planDetails.SubscriptionTypeIDs.ToIntegerList();
                                int[] ArServicesList = servicesList.ToArray();
                                if (promocode.ExtraPromoCode != null)
                                {

                                    promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, ArServicesList, null);
                                    ListOfpromotionBenefit.Add(promotionBenefit);
                                    foreach (var promo in promocode.ExtraPromoCode)
                                    {
                                        promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promo.PromoID), promo.PluginCode, MSISDN, ArServicesList, null);
                                        ListOfpromotionBenefit.Add(promotionBenefit);
                                    }
                                }
                                else
                                {
                                    promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, ArServicesList, null);
                                }
                            }
                            else
                            {
                                POPlanServices POClient = new POPlanServices();
                                List<Core.ExternalProductAPIs.Product> POProducts;
                                if (Is5G)
                                    POProducts = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["5GAttribute"] ?? "Regular5G");
                                else
                                    POProducts = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? "commitment");

                                var ProductsCodes = POProducts.ConvertAll<int>(y => y.ProductCode);
                                foreach (int ProductCode in ProductsCodes)
                                {
                                    bool IsAdded = false;
                                    if (promocode.ExtraPromoCode != null && promocode.ExtraPromoCode.Count() > 0)
                                    {
                                        //promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, null);
                                        promotionBenefit = client.GetPromotionDetails(ProductCode, Convert.ToInt16(promocode.PromoID), promocode.PluginCode)?.PromotionBenefit;
                                        ListOfpromotionBenefit.Add(promotionBenefit);
                                        foreach (var promo in promocode.ExtraPromoCode)
                                        {
                                            promotionBenefit = client.GetPromotionDetails(ProductCode, Convert.ToInt16(promo.PromoID), promo.PluginCode)?.PromotionBenefit;
                                            ListOfpromotionBenefit.Add(promotionBenefit);
                                            IsAdded = promotionBenefit != null;
                                        }
                                    }
                                    else
                                    {
                                        promotionBenefit = client.GetPromotionDetails(ProductCode, Convert.ToInt16(promocode.PromoID), promocode.PluginCode)?.PromotionBenefit;
                                        IsAdded = promotionBenefit != null;
                                    }
                                    if (IsAdded)
                                        break;
                                }
                            }

                        }

                        if (ListOfpromotionBenefit.Count > 0)
                        {
                            foreach (var _promotionBenefit in ListOfpromotionBenefit)
                            {
                                if (_promotionBenefit != null && _promotionBenefit.IsApplicable == true)
                                {
                                    bool _IsPromotion = true;
                                    OffersDetail Offers = db.OffersDetail.FirstOrDefault(x => x.PromotionId == _promotionBenefit.PromotionId);
                                    if (Offers != null)
                                    {
                                        _IsPromotion = false;
                                    }
                                    if (bookednumber != null && bookednumber.BookingStatus == 1)
                                    {
                                        ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                        _Promo.Type = "PromoPlanId"/*promotionBenefit.PromotionDTO.Type*/;
                                        string PromoID = _promotionBenefit.PromotionDTO.Value;
                                        string Promo = "0";
                                        try
                                        {
                                            Promo = PromoID.Split(':')[1].Split(',')[0];
                                        }
                                        catch (Exception e)
                                        {
                                            Promo = PromoID;
                                        }
                                        int IntPromo = Convert.ToInt16(Promo);
                                        _Promo.Value = IntPromo;
                                        _Promo.ExpiryDate = promocode.ExpiryDate.ToWSCFormat();
                                        _Promo.Code = _promotionBenefit.PromotionId + "_" + _promotionBenefit.PluginCode;

                                        promotion.Add(_Promo);
                                    }
                                    else
                                    {
                                        if (_promotionBenefit.PromotionDTO != null)
                                        {

                                            ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                            _Promo.Type = _promotionBenefit?.PromotionDTO.Type;
                                            _Promo.Value = _promotionBenefit.PromotionDTO.Value.Replace("_", "-");
                                            _Promo.ExpiryDate = promocode.ExpiryDate.ToWSCFormat();
                                            _Promo.Code = _promotionBenefit.PromotionId + "_" + _promotionBenefit.PluginCode;
                                            promotion.Add(_Promo);
                                        }
                                        else
                                        {
                                            ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                            _Promo.Type = "FreePlan";
                                            _Promo.Value = null;
                                            promotion.Add(_Promo);
                                        }

                                    }
                                }
                            }
                        }
                        else if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                        {
                            bool _IsPromotion = true;
                            OffersDetail Offers = db.OffersDetail.FirstOrDefault(x => x.PromotionId == promotionBenefit.PromotionId);
                            if (Offers != null)
                            {
                                _IsPromotion = false;
                            }
                            if (bookednumber != null && bookednumber.BookingStatus == 1)
                            {
                                ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                _Promo.Type = "PromoPlanId"/*promotionBenefit.PromotionDTO.Type*/;
                                string PromoID = promotionBenefit.PromotionDTO.Value;
                                string Promo = "0";
                                try
                                {
                                    Promo = PromoID.Split(':')[1].Split(',')[0];
                                }
                                catch (Exception e)
                                {
                                    Promo = PromoID;
                                }
                                int IntPromo = Convert.ToInt16(Promo);
                                _Promo.Value = IntPromo;
                                promotion.Add(_Promo);
                            }
                            else
                            {
                                if (promotionBenefit.PromotionDTO != null)
                                {

                                    ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                    _Promo.Type = promotionBenefit?.PromotionDTO.Type;
                                    _Promo.Value = promotionBenefit.PromotionDTO.Value.Replace("_", "-");
                                    _Promo.Code = promotionBenefit.PromotionId + "_" + promotionBenefit.PluginCode;
                                    _Promo.ExpiryDate = promocode.ExpiryDate.ToWSCFormat();

                                    promotion.Add(_Promo);
                                }
                                else
                                {
                                    ValidatePromoCodeV5 _Promo = new ValidatePromoCodeV5();
                                    _Promo.Type = "FreePlan";
                                    _Promo.Value = null;
                                    promotion.Add(_Promo);
                                }

                            }



                            responseCode = ResponseCode.Success;

                            return promotion;
                        }
                        else
                        {
                            responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                            return promotion;
                        }

                        responseCode = ResponseCode.Success;
                        return promotion;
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

        public int GetProductCodeByRegid(int regId)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Registration rege = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (rege != null && rege.ProductCode != null)
                    return Convert.ToInt32(rege.ProductCode);
                else
                    return DefaultProduct;
            }

        }


        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }

        }



    }
}
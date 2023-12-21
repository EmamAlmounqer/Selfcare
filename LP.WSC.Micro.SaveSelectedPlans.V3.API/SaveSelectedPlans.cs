using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Core.POPlanServices;
using System.Text.RegularExpressions;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;

namespace LP.WSC.Micro.SaveSelectedPlans.API
{

    public class SaveSelectedPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string IsProductB = System.Configuration.ConfigurationManager.AppSettings["IsProductB"];
        private int NumberPlansCanBeSelectedFromUser = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberPlansCanBeSelectedFromUser"]);
        private int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private Boolean IsVanityWithPromo = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsVanityWithPromo"]);
        private Boolean ReplaceSubscriptionTypeIDsWith50 = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ReplaceSubscriptionTypeIDsWith50"]);
        private Decimal VATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);


        /// Save User Selected Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="selectedSubscriptionTypeIDs"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public SaveSelectedPlanResponse SaveUserSelectedPlans(int RegID, string selectedSubscriptionTypeIDs, string PromotionCodes, out int responseCode)
        {
            bool DiscountFlag = false;
            SaveSelectedPlanResponse saveSelectedPlanResponse = new SaveSelectedPlanResponse();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool vanityCheckResult = false;
            bool promoWithSocialCheckResult = false;

            //vanityCheckResult = ValidateTheSelectedPlanWithTheNumberVanity(selectedSubscriptionTypeIDs, RegID);
            //if (vanityCheckResult != true)
            //{
            //    responseCode = 7;
            //    return saveSelectedPlanResponse;
            //}
            //promoWithSocialCheckResult = ValidateTheSelectedSocialPlanWithPromo(selectedSubscriptionTypeIDs, RegID);
            //if (promoWithSocialCheckResult != true)
            //{
            //    responseCode = 8;
            //    return saveSelectedPlanResponse;
            //}
            if (RegID != 0)
            {
                if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                {
                    responseCode = 1;
                    return saveSelectedPlanResponse;
                }

                if (selectedSubscriptionTypeIDs.Split(',').Count() != NumberPlansCanBeSelectedFromUser)
                {
                    responseCode = 5;
                    LP.WSC.Core.Logs.Logs.Error(null, string.Format("Invalid Number Of selectedSubscriptionTypeIDs regId={0},Plans={1},deviceId={2}", RegID.ToString(), selectedSubscriptionTypeIDs, deviceId));
                    return saveSelectedPlanResponse;
                }

                if (ReplaceSubscriptionTypeIDsWith50)
                {
                    if (selectedSubscriptionTypeIDs != null)
                    {
                        if (selectedSubscriptionTypeIDs == "0,10" || selectedSubscriptionTypeIDs == "10,0")
                        {
                            selectedSubscriptionTypeIDs = "50,10";
                        }
                    }
                }
                using (WSCEntities db = new WSCEntities())
                {
                    int bookedNumberId;
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.ReservationStatus == 1);
                    if (bookednumber == null)
                    {
                        bookedNumberId = 0;
                    }
                    else
                    {
                        bookedNumberId = bookednumber.ID;
                    }
                    string StrRegID = RegID.ToString();
                    if (RegID != 0)
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == StrRegID);
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.RegId == StrRegID).ToList());
                        }
                    }
                    else
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == "0");
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.DeviceId == deviceId).ToList());
                        }
                    }
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        DiscountFlag = true;
                    }
                    if (RegID != 0)
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == RegID);
                        if (userOldPlan != null)
                        {
                            if (userOldPlan.ServicePaymentId == null)
                            {
                                userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                userOldPlan.IsDiscounted = DiscountFlag;
                                userOldPlan.CreationDate = DateTime.Now;
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    userOldPlan.DeviceId = deviceId;
                                }
                                userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                                userOldPlan.PromotionIDs = PromotionCodes;
                            }
                            else
                            {
                                responseCode = 6;
                                return saveSelectedPlanResponse;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                UserSelectedPlan userOldPlanBydeviceId = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == 0);
                                if (userOldPlanBydeviceId != null)
                                {
                                    userOldPlanBydeviceId.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                    userOldPlanBydeviceId.IsDiscounted = DiscountFlag;
                                    userOldPlanBydeviceId.CreationDate = DateTime.Now;
                                    userOldPlanBydeviceId.RegId = RegID;
                                    userOldPlanBydeviceId.IsProductB = Convert.ToBoolean(IsProductB);
                                    userOldPlan.PromotionIDs = PromotionCodes;
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = DiscountFlag,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        RegId = RegID,
                                        IsProductB = Convert.ToBoolean(IsProductB),
                                        BookedNumberId = bookedNumberId,

                                    };
                                    if (!string.IsNullOrEmpty(deviceId))
                                    {
                                        UserSelectedPlanobj.DeviceId = deviceId;
                                    }
                                    UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                }

                            }
                            else
                            {
                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = RegID,
                                    IsProductB = Convert.ToBoolean(IsProductB),
                                    BookedNumberId = bookednumber.ID,
                                };
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    UserSelectedPlanobj.DeviceId = deviceId;
                                }
                                UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                            }
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else if (!string.IsNullOrEmpty(deviceId))
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == -1);
                        if (userOldPlan != null)
                        {
                            userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                            userOldPlan.IsDiscounted = DiscountFlag;
                            userOldPlan.CreationDate = DateTime.Now;
                            userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                            userOldPlan.PromotionIDs = PromotionCodes;

                        }
                        else
                        {
                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                            {
                                CreationDate = DateTime.Now,
                                IsDiscounted = DiscountFlag,
                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                RegId = -1,
                                DeviceId = deviceId,
                                IsProductB = Convert.ToBoolean(IsProductB),
                                BookedNumberId = bookednumber.ID,
                                //ProductCode = productCode


                            };
                            UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else
                    {
                        responseCode = 3;
                        return saveSelectedPlanResponse;
                    }
                    //if (responseCode == 0)
                    //{
                    //    string BookedNumber = string.Empty;
                    //    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    //    if (number != null)
                    //    {
                    //        BookedNumber = number.BookedNumber;
                    //        HttpClientContext.Add("BookedNumber", BookedNumber);
                    //        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                    //        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = number.Registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                    //    }
                    //}

                    if (!string.IsNullOrEmpty(deviceId))
                        HttpClientContext.Add("uniqueDeviceId", deviceId);
                    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                        param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
                    return saveSelectedPlanResponse;
                }
            }
            else
            {
                responseCode = 9;
                return saveSelectedPlanResponse;
            }
        }
        /// <summary>
        /// Get Saved Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<SavedPlan> GetSavedPlans(int RegID, bool isIncludePromotion, out int responseCode)
        {
            List<int> planID;
            var userSelectedPlan = new UserSelectedPlan();
            string SRegID = RegID.ToString();
            var UserSelectedBundle = new UserSelectedBundle();
            //isPlansPaid = false;
            SubscriptionType SubscriptionTypeobj = new SubscriptionType();
            SavedPlan result = new SavedPlan();
            result.Promotion = null;
            PlanPrice planprice = null;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            string planCode = "";
            if (RegID == 0 && string.IsNullOrWhiteSpace(deviceId))
            {
                responseCode = 3;
                return new List<SavedPlan>();
            }

            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
                if (registration != null && !string.IsNullOrEmpty(registration.ProductCode))
                    result.ProductCode = registration.ProductCode;
                userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
                UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == SRegID);
                //isPlansPaid = db.ServicePayment.Any(x => x.ID == userSelectedPlan.ServicePaymentId && x.PaymentStatus ==  (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed && x.IsConfirmed == true);

                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));

                if (userSelectedPlan != null /*&& userSelectedPlan.IsPlanPaid==false*/)
                {
                    result.Plans = new List<SubscriptionType>();
                    result.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID);
                    string IsSelected = "true";
                    using (POPlanServices Client = new POPlanServices())
                    {
                        var productCode = Client.GetProductCode(RegID);
                        DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
                        ResultCode priceResultCode;
                        //planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, isIncludePromotion, out priceResultCode);

                        List<OfferListOb> OffersList = new List<OfferListOb>();
                        //if (EnablePreProdOffers)
                        //{
                        //    List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                        //    List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.ToList();

                        //    foreach (var Offer in DBOffer)
                        //    {
                        //        OfferListOb ObOffer = new OfferListOb()
                        //        {
                        //            Id = Offer.Id,
                        //            PromotionId = Offer.PromotionId,
                        //            PluginCode = Offer.PluginCode,
                        //            OfferType = Offer.OfferType,
                        //            NavigationKey = Offer.NavigationKey,
                        //            PreRequisite = Offer.PreRequisite,
                        //            GroupName = Offer.GroupName,
                        //            IsAdvertising = Offer.IsAdvertising
                        //        };
                        //        OffersList.Add(ObOffer);
                        //    }

                        //    foreach (var Offer in DBOffer_preprod)
                        //    {
                        //        OfferListOb ObOffer = new OfferListOb()
                        //        {
                        //            Id = Offer.Id,
                        //            PromotionId = Offer.PromotionId,
                        //            PluginCode = Offer.PluginCode,
                        //            OfferType = Offer.OfferType,
                        //            NavigationKey = Offer.NavigationKey,
                        //            PreRequisite = Offer.PreRequisite,
                        //            GroupName = Offer.GroupName,
                        //            IsAdvertising = Offer.IsAdvertising
                        //        };
                        //        OffersList.Add(ObOffer);
                        //    }

                        //}
                        //else
                        //{
                            List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        //}






                        List<PromoCode> PromoCodes = db.PromoCode.ToList();
                        List<CustomersOffers> ApplayedOffer = null;
                        //if (bookednumber != null)
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID /*&& x.BookedNumberId == bookednumber.ID*/).ToList();

                        List<PromoForLater> BTLPromotion = db.PromoForLater.Where(x => x.RegID == RegID /*&& x.BookedNumberID == bookednumber.ID*/ && x.IsReserved == true).ToList();
                        if ((ApplayedOffer != null && ApplayedOffer.Count > 0) /*|| (BTLPromotion != null && BTLPromotion.Count > 0)*/)
                        {
                            Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                            ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true);
                            List<PromotionRequest> Promotions = new List<PromotionRequest>();
                            if ((ApplayedOffer != null && ApplayedOffer.Count > 0))
                            {
                                foreach (var promo in ApplayedOffer)
                                {
                                    OfferListOb Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == promo.PromotionId && (x.PluginCode != null && x.PluginCode == promo.PluginCode));

                                    PromoCode Promodetails = PromoCodes.FirstOrDefault(x => x.PromoID == promo.PromotionId && x.ExpiryDate > DateTime.Now && (x.PluginCode != null && x.PluginCode == promo.PluginCode));
                                    var PoPromo = new PromotionRequest();
                                    if (Offerdetails != null)
                                    {

                                        PoPromo.PluginCode = Offerdetails.PluginCode;
                                        PoPromo.PromotionId = Offerdetails.PromotionId;
                                    }
                                    else if (Promodetails != null)
                                    {

                                        PoPromo.PluginCode = Promodetails.PluginCode;
                                        PoPromo.PromotionId = Promodetails.PromoID;
                                    }

                                    if (simDetails != null && simDetails.IsESIM == true)
                                    {
                                        _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                    }
                                    else
                                    {
                                        _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                    }
                                    PoPromo.PromotionDetails = _PromotionDetails;
                                    Promotions.Add(PoPromo);
                                }
                            }


                            //if (BTLPromotion != null && BTLPromotion.Count > 0)
                            //{
                            //    foreach (var BTLpromo in BTLPromotion)
                            //    {
                            //        PromotionRequest poPromo = new PromotionRequest();
                            //        var PromoDetails = PromoCodes.FirstOrDefault(x => x.ID == BTLpromo.PromoCodeID && x.ExpiryDate > DateTime.Now);
                            //        if (PromoDetails != null && !Promotions.Any(x => x.PromotionId == PromoDetails.PromoID && x.PluginCode == PromoDetails.PluginCode))
                            //        {
                            //            poPromo.PromotionId = PromoDetails.PromoID;
                            //            poPromo.PluginCode = PromoDetails.PluginCode;
                            //            Promotions.Add(poPromo);
                            //        }
                            //        if (PromoDetails.ExtraPromoCode != null)
                            //        {
                            //            foreach (var extra in PromoDetails.ExtraPromoCode)
                            //            {
                            //                PromotionRequest ExtrapoPromo = new PromotionRequest();
                            //                if (PromoDetails.ExtraPromoCode.Count() > 0 && !Promotions.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                            //                {
                            //                    ExtrapoPromo.PromotionId = extra.PromoID ?? 0;
                            //                    ExtrapoPromo.PluginCode = extra.PluginCode;
                            //                    Promotions.Add(ExtrapoPromo);
                            //                }
                            //            }
                            //        }
                            //    }
                            //}

                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotions = Promotions }, isIncludePromotion, out priceResultCode);
                        }
                        else
                        {
                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, isIncludePromotion, out priceResultCode);
                        }
                        // var lstPromotionDTOs = planprice.Promotions.FirstOrDefault(p => p.PromotionDTO != null);


                        if (priceResultCode.ErrorCode == "000")
                        {
                            try
                            {
                                List<int> ServiceIds = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                                ResultCode resultCode;
                                var PredefinedPlanService = Client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = null, ServiceIds = ServiceIds }, out resultCode);
                                if (PredefinedPlanService != null && PredefinedPlanService.Count > 0)
                                {
                                    planCode = PredefinedPlanService.Select(x => x.PredefinedPlanNameEn).FirstOrDefault();
                                }
                            }
                            catch
                            {

                            };

                            if (userSelectedPlan.IsPlanPaid || (userSelectedPlan.PromotionId != null && userSelectedPlan.PromotionId != 0 && bookednumber != null && bookednumber.VanityLevelId != 0 && userSelectedPlan.PromotionId == bookednumber.VanityLevels.PromotionID))
                            {
                                result.DiscountedPrice = 0;
                                result.DiscountPercentage = 0;
                                result.DiscountValue = 0;
                                result.OriginalPrice = 0;
                                result.OriginalPriceVATExc = 0;
                                result.VATPercentage = 0;
                                result.DiscountedPriceVATExc = 0;
                                result.PriceDetails = null;
                                result.PlanCode = null;

                                result.PlanCode = planCode;

                            }
                            else
                            {


                                result.DiscountedPrice = (float)planprice.NetCost;
                                result.DiscountPercentage = (float)planprice.DiscountPercent;
                                result.DiscountValue = (float)planprice.PromotionDiscountAmount;
                                result.OriginalPrice = (float)planprice.NetCost + (float)planprice.PromotionDiscountAmount;
                                result.OriginalPriceVATExc = (decimal)planprice.NetCostVATExc + (decimal)planprice.PromotionDiscountAmount;
                                result.VATPercentage = VATPercent;//planprice.VATPercentage??;
                                result.DiscountedPriceVATExc = planprice.NetCostVATExc;
                                result.MonthlyNetCost = (float)planprice.MonthlyNetCost;
                                result.PriceDetails = planprice.PriceDetails == null ? null : planprice.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                result.PlanCode = planCode;
                            }






                            result.PlanPromotions = new List<Promotions>();
                            if (planprice.Promotions != null && planprice.Promotions.Count > 0)
                            {
                                result.PlanPromotions = new List<Promotions>();
                                planprice.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {

                                        if (!string.IsNullOrEmpty(userSelectedPlan.PromotionIDs))
                                        {

                                            List<string> promolist = (userSelectedPlan.PromotionIDs.ToStringList());
                                            if (ApplayedOffer != null && ApplayedOffer.Count == 1)
                                            {
                                                foreach (var offer in ApplayedOffer)
                                                {
                                                    string offre = (offer.PromotionId.ToString() + '_' + offer.PluginCode);
                                                    if (!(userSelectedPlan.PromotionIDs.Contains(offre)))
                                                        promolist.Add(offre);
                                                }
                                            }

                                            List<string> PluginCodes = new List<string>();
                                            foreach (string promo in promolist)
                                            {
                                                string[] strList = promo.Split('_');

                                                List<string> PromoDetailsList = new List<string>();
                                                for (int i = 0; i < strList.Length; i++)
                                                {
                                                    PromoDetailsList.Add(strList[i].Trim());
                                                }
                                                PluginCodes.Add(PromoDetailsList[1]);


                                            }

                                            if (p.FreePlan != null && p.FreePlan.IsOptional && (PluginCodes.Contains(p.PluginCode) || string.IsNullOrEmpty(PluginCodes.FirstOrDefault()) || p.PluginCode == null))
                                            {

                                                if (promolist.Contains(p.PromotionId + "_" + p.PluginCode))
                                                {
                                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                                }
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                            }


                                            if (result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                                            {
                                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                                if (_offersDetail != null)
                                                    result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                                            }


                                        }
                                        else if (ApplayedOffer != null && ApplayedOffer.Count == 1)
                                        {

                                            var PromoDetails = OffersList.FirstOrDefault(x => x.PromotionId == ApplayedOffer.FirstOrDefault().PromotionId);
                                            if (PromoDetails != null)
                                            {
                                                if (p.FreePlan != null && p.FreePlan.IsOptional && (string.IsNullOrEmpty(PromoDetails.PluginCode) || (!string.IsNullOrEmpty(p.PluginCode) && PromoDetails.PluginCode.Contains(p.PluginCode)) || p.PluginCode == null) && PromoDetails.PromotionId == p.PromotionId)
                                                {
                                                    //if(!userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                    //{
                                                    //    IsSelected = "false";
                                                    //}
                                                    //else
                                                    //{
                                                    //    IsSelected = "true";
                                                    //}
                                                    //if (userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                    //{
                                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                                    //}
                                                    if (userSelectedPlan.PromotionIDs == null)
                                                        userSelectedPlan.PromotionIDs = PromoDetails.PromotionId + "_" + PromoDetails.PluginCode;
                                                    db.SaveChanges();
                                                }
                                                else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                                {
                                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                                }

                                                if (result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                                                {
                                                    OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                                    if (_offersDetail != null)
                                                        result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                                                }

                                            }
                                        }
                                        else
                                        {
                                            IsSelected = "false";
                                            if (p.FreePlan != null && !p.FreePlan.IsOptional /*&& isIncludePromotion == false*/)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                            }
                                            //else
                                            //{
                                            //    IsSelected = false.ToString();
                                            //    if (p.FreePlan != null)
                                            //        result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",") + "IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                            //}
                                        }

                                    }
                                });
                            }

                            var PromoForLater = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(z => z.RegID == RegID);
                            if (PromoForLater != null)
                            {
                                List<int> serviceId = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                                var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                                ResultCode responseResult;
                                using (PromotionService.PromotionServiceClient proClient = new PromotionService.PromotionServiceClient())
                                {
                                    int[] ArServicesList = serviceId.ToArray();

                                    LP.WSC.Micro.SaveSelectedPlans.API.PromotionService.PromotionBenefit benefit = proClient.EvaluatePromotion(productCode, promoCode.PromoID, promoCode.PluginCode, null, ArServicesList, null);
                                    if (benefit != null && benefit.IsApplicable && !result.PlanPromotions.Any(x => x.PromotionCode == benefit.PromotionId + "_" + benefit.PluginCode))
                                    {
                                        if (benefit.PromotionDTO != null && !promoCode.PluginCode.ToLower().Contains("warba"))
                                            result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
                                        else if (promoCode.PluginCode.ToLower().Contains("merchant"))
                                            result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = "FreePlan", Value = null, PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });

                                        else if (promoCode.PluginCode.ToLower().Contains("warba") && ApplayedOffer != null && ApplayedOffer.Count > 0 && ApplayedOffer.Any(x => x.PromotionId == benefit.PromotionId && x.PluginCode == benefit.PluginCode))
                                            result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
                                    }
                                    else if (promoCode.ExtraPromoCode != null && promoCode.ExtraPromoCode.Count > 0)
                                    {
                                        PromotionBenefit ExtraBenefit = null;
                                        foreach (ExtraPromoCode item in promoCode.ExtraPromoCode)
                                        {
                                            ResultCode ExtraresponseResult;
                                            ExtraBenefit = new PromotionBenefit();
                                            ExtraBenefit = Client.EvalutePromotion(productCode, (int)item.PromoID, item.PluginCode, null, serviceId, out ExtraresponseResult);
                                            if (ExtraresponseResult.ErrorCode == "000" && ExtraBenefit != null && ExtraBenefit.PromotionDTO != null && !item.PluginCode.ToLower().Contains("warba"))
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = ExtraBenefit.PromotionDTO.Type, Value = ExtraBenefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = ExtraBenefit.PromotionId + "_" + ExtraBenefit.PluginCode });
                                            else if (item.PluginCode.ToLower().Contains("warba") && ApplayedOffer != null && ApplayedOffer.Count > 0 && ApplayedOffer.Any(x => x.PromotionId == ExtraBenefit.PromotionId && x.PluginCode == ExtraBenefit.PluginCode))
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = ExtraBenefit.PromotionDTO.Type, Value = ExtraBenefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = ExtraBenefit.PromotionId + "_" + ExtraBenefit.PluginCode });
                                        }
                                    }

                                    //else
                                    //{
                                    //    result.PlanPromotions.First(x => x.PromotionCode == benefit.PromotionId + "_" + benefit.PluginCode).IsPromoCode = true;
                                    //}
                                }

                            }


                        }

                    }
                    result.ID = "0";
                    result.IsBundle = false;
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;


                }
                else if (UserSelectedBundle != null)
                {

                    result.Plans = new List<SubscriptionType>();
                    var savebundle = GetPreDefinedBundles(null, UserSelectedBundle.IsDiscounted);
                    var selectedBundle = savebundle.FirstOrDefault(x => x.ID == int.Parse(UserSelectedBundle.BundleID));
                    result.Plans = new List<SubscriptionType>();
                    string response = string.Empty;
                    foreach (var item in selectedBundle.Plan)
                    {
                        var AvailablePlans = GetAvailablePlans(Plan_Type, out response).AvailablePlans.First(p => p.Name == item.Name);
                        SubscriptionTypeobj = new SubscriptionType();
                        SubscriptionTypeobj.Name = item.Name;
                        SubscriptionTypeobj.Type = item.Type;
                        SubscriptionTypeobj.Value = item.Value;
                        SubscriptionTypeobj.Unit = item.Unit;
                        SubscriptionTypeobj.Validity = "N/A";
                        SubscriptionTypeobj.Price = AvailablePlans.Price;
                        SubscriptionTypeobj.ID = AvailablePlans.ID;
                        result.Plans.Add(SubscriptionTypeobj);
                    }
                    result.OriginalPrice = float.Parse(selectedBundle.OriginalPrice.ToString());
                    result.DiscountValue = float.Parse(selectedBundle.DiscountValue.ToString());
                    result.DiscountPercentage = float.Parse(selectedBundle.DiscountPercentage.ToString());
                    result.DiscountedPrice = float.Parse(selectedBundle.DiscountedPrice.ToString());
                    result.ID = selectedBundle.ID.ToString();
                    result.IsBundle = true;
                    //if (bookednumber != null && bookednumber.PromotionID != null)
                    //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;
                }

                else
                {
                    result.Plans = new List<SubscriptionType>();
                    result.PlanPromotions = new List<Promotions>();
                    POPlanServices Client = new POPlanServices();
                    var PromoForLater = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(z => z.RegID == RegID);
                    if (PromoForLater != null)
                    {
                        //List<int> serviceId = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                        var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                        ResultCode responseResult;
                        using (PromotionService.PromotionServiceClient proClient = new PromotionService.PromotionServiceClient())
                        {
                            //int[] ArServicesList = serviceId.ToArray();
                            try
                            {
                                LP.WSC.Micro.SaveSelectedPlans.API.PromotionService.PromotionBenefit benefit = proClient.EvaluatePromotion(1, promoCode.PromoID, promoCode.PluginCode, null, null, null);

                                if (benefit != null && benefit.IsApplicable && !result.PlanPromotions.Any(x => x.PromotionCode == benefit.PromotionId + "_" + benefit.PluginCode))
                                {
                                    if (benefit.PromotionDTO != null && !promoCode.PluginCode.ToLower().Contains("Warba"))
                                        result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
                                    else if (promoCode.PluginCode.ToLower().Contains("merchant"))
                                        result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = "FreePlan", Value = null, PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
                                }
                            }
                            catch (Exception e) { }

                            //else
                            //{
                            //    result.PlanPromotions.First(x => x.PromotionCode == benefit.PromotionId + "_" + benefit.PluginCode).IsPromoCode = true;
                            //}
                        }

                    }

                    //Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = "Selected Plan", customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                    responseCode = 0;
                    SavedPlans.Add(result);
                    return SavedPlans;
                }
            }

        }

        //public List<SavedPlan> GetSavedPlansByMSISDN(int RegID, out int responseCode)
        //{
        //    List<int> planID;
        //    var userSelectedPlan = new UserSelectedPlan();
        //    string SRegID = RegID.ToString();
        //    var UserSelectedBundle = new UserSelectedBundle();
        //    //isPlansPaid = false;
        //    SubscriptionType SubscriptionTypeobj = new SubscriptionType();
        //    SavedPlan result = new SavedPlan();
        //    result.Promotion = null;
        //    PlanPrice planprice = null;
        //    List<SavedPlan> SavedPlans = new List<SavedPlan>();
        //    string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
        //    if (RegID == 0 && string.IsNullOrWhiteSpace(deviceId))
        //    {
        //        responseCode = 3;
        //        return new List<SavedPlan>();
        //    }

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
        //        if (registration != null && !string.IsNullOrEmpty(registration.ProductCode))
        //            result.ProductCode = registration.ProductCode;
        //        userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
        //        UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == SRegID);
        //        //isPlansPaid = db.ServicePayment.Any(x => x.ID == userSelectedPlan.ServicePaymentId && x.PaymentStatus ==  (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed && x.IsConfirmed == true);

        //        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
        //        if (bookednumber != null && bookednumber.PromotionID != null)
        //            result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
        //        if (userSelectedPlan != null)
        //        {
        //            result.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID);

        //            using (POPlanServices Client = new POPlanServices())
        //            {
        //                DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
        //                ResultCode priceResultCode;
        //                planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = Client.GetProductCode(RegID), MSISDN = bookednumber.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, out priceResultCode);
        //                // var lstPromotionDTOs = planprice.Promotions.FirstOrDefault(p => p.PromotionDTO != null);

        //                if (priceResultCode.ErrorCode == "000")
        //                {
        //                    result.DiscountedPrice = (float)planprice.NetCost;
        //                    result.DiscountPercentage = (float)planprice.DiscountPercent;
        //                    result.DiscountValue = (float)planprice.DiscountAmount;
        //                    result.OriginalPrice = (float)planprice.NetCost;
        //                    result.OriginalPriceVATExc = planprice.NetCostVATExc;
        //                    result.VATPercentage = planprice.VATPercentage;
        //                    result.DiscountedPriceVATExc = planprice.NetCostVATExc;


        //                    if (planprice.Promotions != null && planprice.Promotions.Count > 0)
        //                    {
        //                        result.PlanPromotions = new List<Promotions>();
        //                        planprice.Promotions.ForEach(p =>
        //                        {
        //                            if (p.PromotionDTO != null)

        //                            {
        //                                result.PlanPromotions.Add(new Promotions() { Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-") });
        //                            }
        //                        });
        //                    }

        //                }

        //            }
        //            result.ID = "0";
        //            result.IsBundle = false;
        //            SavedPlans.Add(result);
        //            responseCode = 0;
        //            return SavedPlans;


        //        }
        //        else if (UserSelectedBundle != null)
        //        {
        //            var savebundle = GetPreDefinedBundles(null, UserSelectedBundle.IsDiscounted);
        //            var selectedBundle = savebundle.FirstOrDefault(x => x.ID == int.Parse(UserSelectedBundle.BundleID));
        //            result.Plans = new List<SubscriptionType>();
        //            string response = string.Empty;
        //            foreach (var item in selectedBundle.Plan)
        //            {
        //                var AvailablePlans = GetAvailablePlans(Plan_Type, out response).AvailablePlans.First(p => p.Name == item.Name);
        //                SubscriptionTypeobj = new SubscriptionType();
        //                SubscriptionTypeobj.Name = item.Name;
        //                SubscriptionTypeobj.Type = item.Type;
        //                SubscriptionTypeobj.Value = item.Value;
        //                SubscriptionTypeobj.Unit = item.Unit;
        //                SubscriptionTypeobj.Validity = "N/A";
        //                SubscriptionTypeobj.Price = AvailablePlans.Price;
        //                SubscriptionTypeobj.ID = AvailablePlans.ID;
        //                result.Plans.Add(SubscriptionTypeobj);
        //            }
        //            result.OriginalPrice = float.Parse(selectedBundle.OriginalPrice.ToString());
        //            result.DiscountValue = float.Parse(selectedBundle.DiscountValue.ToString());
        //            result.DiscountPercentage = float.Parse(selectedBundle.DiscountPercentage.ToString());
        //            result.DiscountedPrice = float.Parse(selectedBundle.DiscountedPrice.ToString());
        //            result.ID = selectedBundle.ID.ToString();
        //            result.IsBundle = true;

        //            if (bookednumber != null && bookednumber.PromotionID != null)
        //                result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
        //            SavedPlans.Add(result);
        //            responseCode = 0;
        //            return SavedPlans;
        //        }

        //        else
        //        {
        //            responseCode = 0;
        //            SavedPlans.Add(result);
        //            return SavedPlans;
        //        }
        //    }

        //}
        #region-----------------AvailablePlans----------------------
        /// <summary>
        /// Get Available
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="planID"></param>
        /// <returns></returns>
        public List<SubscriptionType> GetAvailable(string ServiceIds, out List<int> planID)
        {
            string responseCode = null;
            List<int> ListIDs = ServiceIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            planID = new List<int>();
            List<SubscriptionType> plans = new List<SubscriptionType>();
            using (WSCEntities db = new WSCEntities())
            {
                var AvailablePlans = GetAvailablePlans(ServiceIds, out responseCode);
                foreach (int planTypeID in ListIDs)
                {
                    foreach (var item in AvailablePlans.AvailablePlans)
                    {
                        if (item.ID == planTypeID)
                        {
                            planID.Add(item.ID);
                            plans.Add(new SubscriptionType
                            {
                                Name = item.Name,
                                Type = item.Type,
                                Unit = item.Unit,
                                ID = item.ID,
                                Price = item.Price,
                                Validity = item.Validity,
                                Value = item.Value,
                                ChargingType = item.ChargingType,
                                IsChangeBase = false,
                                SubscriptionID = 0,
                                PlanValidity = item.PlanValidity
                            });
                        }

                    }
                }

            }

            return plans;
        }
        /// <summary>
        /// GetAvailablePlans
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansResponse GetAvailablePlans(string ServiceIds, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
            if (string.IsNullOrEmpty(ServiceIds) || ServiceIds.StartsWith(",") || !(Regex.Match(ServiceIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(ServiceIds.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = ServiceIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            using (WSCEntities db = new WSCEntities())
            {
                List<int> serviceTypeIds = Plan_Type.ToIntegerList();
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => serviceTypeIds.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {

                    AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ListIDs }, out resultCode);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    foreach (Service service in AvailableService)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                        {
                            orignalSize = GetSizeType(service.InitialValue).Size;
                            orignalUnit = GetSizeType(service.InitialValue).Type;
                        }
                        PurchasablePlan purchasablePlan = new PurchasablePlan();
                        purchasablePlan.ID = service.Id;
                        purchasablePlan.Name = service.Name;
                        purchasablePlan.Price = (float)service.Cost;
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        purchasablePlan.PlanValidity = service.DurationInDays;
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        purchasablePlan.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new DataContract.GetPlans.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                return result;
            }
        }
        #endregion
        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="free_balance_flag"></param>
        /// <returns></returns>
        public List<PreDefinedBundle> GetPreDefinedBundles(string MSISDN, bool? free_balance_flag)
        {
            return new List<PreDefinedBundle>();
        }
        /// <summary>
        /// CRMFlowStatusSavePlan: update CRM status
        /// </summary>
        /// <param name="RegID"></param>
        /// <returns></returns>
        public string CRMFlowStatusSavePlan(int RegID)
        {
            int code = 0;
            string packagedetails = "";
            bool isPlansPaid = false;
            var saveplan = GetSavedPlans(RegID, false, out code);
            if (saveplan != null)
            {
                foreach (var items in saveplan)
                {
                    foreach (var item in items.Plans)
                    {
                        packagedetails = packagedetails + "ID:" + item.ID + " Name:" + item.Name + " Price:" + item.Price + " Type:" + item.Type + Environment.NewLine;
                    }
                }
            }
            return packagedetails;
        }
        /// <summary>
        /// Get Packages Pricing
        /// </summary>
        /// <returns></returns>
        //public List<PlanPrice> GetPackagesPricing(int regId)
        //{
        //    using (POPlanServices client = new POPlanServices())
        //    {
        //        Core.POPlanServices.ResultCode Result;
        //        List<PlanPrice> packagePriceTables;

        //        packagePriceTables = client.GetPackagePriceList(client.GetProductCode(regId), out Result);
        //        if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
        //        {
        //            return packagePriceTables;
        //        }
        //        return null;
        //    }
        //}
        #region-------------------Converter-------------------------------
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
        #endregion
        /// <summary>
        /// Get Promotion Equation(Type,Value)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>
        //private DataContract.SaveSelectedPlansV3.Promotion GetPromotionEquation(PromoDiscount promoDiscount, int regId)
        //{

        //    PromotionBenefit promotionBenefit = null;
        //    ResultCode resultCode;
        //    Service service;
        //    DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
        //    switch (promoDiscount.DiscountTypeID)
        //    {
        //        case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.RefererCode:
        //            service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
        //            promotion.Type = promoDiscount.Name;
        //            promotion.Value = service.InitialValue;
        //            promotion.Unit = service.Unit.ToString();
        //            break;
        //        case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.Recurring:
        //            service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
        //            promotion.Type = promoDiscount.Name;
        //            promotion.Value = service.InitialValue;
        //            promotion.Unit = service.Unit.ToString();
        //            break;
        //        case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.AmountDiscount:

        //            using (POPlanServices client = new POPlanServices())
        //            {
        //                promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, null, null, out resultCode);
        //                if (promotionBenefit != null)
        //                {
        //                    if (resultCode.ErrorCode == "000")
        //                    {
        //                        promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
        //                        promotion.Value = Convert.ToInt32(promotionBenefit.DiscountAmount);
        //                    }
        //                }
        //                else
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //                }
        //            }
        //            break;

        //    }
        //    return promotion;
        //}
        /// <summary>
        /// Validate The Selected Plan With The Number Vanity
        /// </summary>
        /// <param name="planIds"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        private bool ValidateTheSelectedPlanWithTheNumberVanity(string planIds, int regId)
        {
            bool result = false;
            ResultCode resultCode = new ResultCode();
            using (WSCEntities db = new WSCEntities())
            {
                if (regId == 0)
                {
                    return true;
                }
                else
                {
                    List<Service> availableServices = null;
                    Booked_Numbers bookedNumber;
                    if (!db.Booked_Numbers.Any(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    else
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    if (bookedNumber == null)
                    {
                        return true;
                    }
                    else
                    {
                        using (POPlanServices client = new POPlanServices())
                        {
                            availableServices = client.GetServices(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
                            if (resultCode.ErrorCode == "000")
                            {

                                var planResult = planIds.ToIntegerList().Except(availableServices.Select(x => x.Id).ToList());
                                if (planResult.Count() == 0 || (planResult.Count() == 1 && planResult.Any(x => x.Equals(UpSellingBoosterIds))))
                                {
                                    result = true;
                                }


                            }
                        }
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// Validate The Selected Social Plan With Promo
        /// </summary>
        /// <param name="userselectedplan"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        //private bool ValidateTheSelectedSocialPlanWithPromo(string userselectedplan, int regId)
        //{
        //    bool result = true;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<Service> availableServices;
        //        ResultCode resultCode = new ResultCode();
        //        List<int> planIds = new List<int>();
        //        Booked_Numbers bookednumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.BookingExpiryDate >= DateTime.Now);
        //        if (userselectedplan != null)
        //        {
        //            using (POPlanServices client = new POPlanServices())
        //            {
        //                if (bookednumber != null && bookednumber.PromotionID != null && bookednumber.PromoCode.PromoDiscount.DiscountTypeID == (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.AmountDiscount)
        //                {
        //                    availableServices = client.GetServices(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
        //                    if (resultCode.ErrorCode == "000")
        //                    {
        //                        planIds = userselectedplan.ToIntegerList();
        //                        bool IsSocial = false;
        //                        foreach (int planId in planIds)
        //                        {
        //                            Service service = availableServices.FirstOrDefault(p => p.Id == planId);
        //                            if (service != null && service.ServiceType == eServiceType.DATA_SOCIAL)
        //                            {
        //                                IsSocial = true;
        //                                break;
        //                            }
        //                        }
        //                        if (IsSocial)
        //                        {
        //                            bookednumber.PromotionID = null;
        //                            bookednumber.IDNumber = null;
        //                            db.SaveChanges();
        //                            result = false;
        //                        }
        //                    }

        //                }
        //            }
        //        }
        //    }
        //    return result;

        //}

        private Service GetPlanById(int id)
        {
            List<Service> lservice;
            ResultCode result;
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

        public List<DataContract.SaveSelectedPlansV3.BookedNumber> GetNumberDetails(int RegId, out List<SubscriptionType> promotions, out bool isPlanPaid)
        {
            bool IsEsim;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<DataContract.SaveSelectedPlansV3.BookedNumber> response = new List<DataContract.SaveSelectedPlansV3.BookedNumber>();

            VanityLevels vanity = new VanityLevels();
            //VanityLevelsWithNoPromo vanityWithNoPromo = new VanityLevelsWithNoPromo();

            List<SubscriptionType> plans = new List<SubscriptionType>();

            using (WSCEntities context = new WSCEntities())
            {
                //POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                numbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commitToChangeNumber) && (x.BookingExpiryDate > DateTime.Now || x.BookingExpiryDate == null)).ToList<Booked_Numbers>();
                if (context.UserSelectedPlan.Any(p => p.RegId == RegId && ((p.ServicePaymentId != null && p.ServicePaymentId != 0) || (p.IsPlanPaid))) /*|| Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(numbers.FirstOrDefault()?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value)*/)
                    isPlanPaid = true;
                else
                    isPlanPaid = false;

                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();


                foreach (Booked_Numbers number in numbers)
                {
                    DataContract.SaveSelectedPlansV3.BookedNumber bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber();

                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    IsEsim = context.ESimDetails.Any(x => x.BookedNumberID == number.ID && x.RegID == number.RegId && x.IsESIM == true && x.IsValid == true);
                    bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber()
                    {
                        MSISDN = number.BookedNumber,
                        VanityLevelID = vanity.VanityID,
                        Cateogry = vanity.VanitLevel,
                        Price = vanity.Price,
                        DiscountedPrice = VanityDiscountedPriceCalculation(RegId, vanity, Convert.ToInt16(number.ProductCode), vanity.Price),
                        PriceWithoutPlan = vanity.PriceWithoutPlan,
                        SimPrice = IsEsim ? decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]) : vanity.PriceWithoutPlan - vanity.Price,
                        IsMNP = number.IsMNP,
                        IsEsim = IsEsim,
                        IsNumberPaid = ((number.ServicePaymentId != null && number.ServicePaymentId != 0 && number.ServicePayment.IsConfirmed == true) || number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber),
                    };

                    if (isPlanPaid /*&& number.VanityLevelId != 0*/ && number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial)
                    {
                        if (context.UserSelectedPlan.Any(p => p.RegId == RegId && ((p.ServicePaymentId != null && p.ServicePaymentId != 0))) && number.ServicePaymentId != null)
                            isPlanPaid = true;

                        //else isPlanPaid = false;
                    }
                    if (vanity.PromotionID != 0)
                    {
                        using (POPlanServices planServices = new POPlanServices())
                        {
                            ResultCode code = new ResultCode();
                            List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, Promotion = new PromotionRequest { PromotionId = vanity.PromotionID, PromotionDetails = new Dictionary<string, string> { { "VanityLevelID", vanity.Id.ToString() } }, } }, out code);
                            if (services != null && services.Count > 0)
                            {
                                string validty = null;
                                if (services[0].Promotions.Count > 0)
                                    validty = services[0]?.Promotions[0]?.RenewablePackage?.TotalRenewals.ToString() + " " + (services[0]?.DurationInDays == 30 ? "Month" : "Day");

                                foreach (Service service in services)
                                {

                                    SubscriptionType promotion = new SubscriptionType();
                                    string unit = "";
                                    int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                    promotion.ID = service.Id;
                                    promotion.Price = float.Parse(service.Cost.ToString());
                                    promotion.SubscriptionID = service.Id;
                                    promotion.Validity = validty;
                                    promotion.IsChangeBase = false;
                                    promotion.Name = service.Name;
                                    promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                    promotion.Unit = unit;
                                    promotion.Value = value;
                                    promotion.ChargingType = service.ChargingType.ToString();
                                    promotion.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    plans.Add(promotion);
                                    //}
                                }
                            }
                        }
                    }



                    response.Add(bookedNumber);


                }

                if (numbers.Count() == 0)
                {
                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == 0).FirstOrDefault();
                    DataContract.SaveSelectedPlansV3.BookedNumber bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber()
                    {
                        MSISDN = null,
                        VanityLevelID = vanity.VanityID,
                        Cateogry = vanity.VanitLevel,
                        Price = vanity.Price,
                        PriceWithoutPlan = vanity.PriceWithoutPlan,
                        SimPrice = vanity.PriceWithoutPlan - vanity.Price,
                        IsMNP = false
                    };
                    response.Add(bookedNumber);
                }


            }
            promotions = plans;
            return response;
        }

        public List<DataContract.SaveSelectedPlansV3.BookedNumber> GetNumberDetailsByMSISDN(int RegId, out List<SubscriptionType> promotions, out bool isPlanPaid)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<DataContract.SaveSelectedPlansV3.BookedNumber> response = new List<DataContract.SaveSelectedPlansV3.BookedNumber>();

            VanityLevels vanity = new VanityLevels();

            List<SubscriptionType> plans = new List<SubscriptionType>();

            using (WSCEntities context = new WSCEntities())
            {
                //POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                numbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit) && (x.BookingExpiryDate > DateTime.Now || x.BookingExpiryDate == null)).ToList<Booked_Numbers>();
                if (context.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) /*|| Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(numbers.FirstOrDefault()?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value)*/)
                    isPlanPaid = true;
                else
                    isPlanPaid = false;

                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();


                foreach (Booked_Numbers number in numbers)
                {

                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    DataContract.SaveSelectedPlansV3.BookedNumber bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber()
                    {
                        MSISDN = number.BookedNumber,
                        VanityLevelID = vanity.VanityID,
                        Cateogry = vanity.VanitLevel,
                        Price = vanity.Price,
                        PriceWithoutPlan = vanity.PriceWithoutPlan,
                        SimPrice = vanity.PriceWithoutPlan - vanity.Price,
                        IsMNP = number.IsMNP
                    };

                    if (vanity.PromotionID != 0)
                    {
                        using (POPlanServices planServices = new POPlanServices())
                        {
                            ResultCode code = new ResultCode();
                            List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, Promotion = new PromotionRequest { PromotionId = vanity.PromotionID, PromotionDetails = new Dictionary<string, string> { { "VanityLevelID", vanity.Id.ToString() } }, } }, out code);
                            if (services != null && services.Count > 0)
                            {
                                string validty = services[0].Promotions[0].RenewablePackage.TotalRenewals.ToString() + " " + (services[0].DurationInDays == 30 ? "Month" : "Day");
                                foreach (Service service in services)
                                {

                                    SubscriptionType promotion = new SubscriptionType();
                                    string unit = "";
                                    int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                    promotion.ID = service.Id;
                                    promotion.Price = float.Parse(service.Cost.ToString());
                                    promotion.SubscriptionID = service.Id;
                                    promotion.Validity = validty;
                                    promotion.IsChangeBase = false;
                                    promotion.Name = service.Name;
                                    promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                    promotion.Unit = unit;
                                    promotion.Value = value;
                                    promotion.ChargingType = service.ChargingType.ToString();
                                    promotion.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    plans.Add(promotion);
                                    //}
                                }
                            }
                        }
                    }

                    //foreach (VanityLevelPromotions promo in vanity.VanityLevelPromotions)
                    //{
                    //    SubscriptionType plan = new SubscriptionType();
                    //    plan.ID = promo.ID;
                    //    plan.Name = promo.Name;
                    //    plan.Price = float.Parse(promo.Price.ToString());
                    //    plan.Type = promo.Type;
                    //    plan.Unit = promo.Unit;
                    //    plan.Validity = promo.Validity;
                    //    plan.Value = double.Parse(promo.Value);
                    //    plan.ChargingType = promo.ChargingType;
                    //    plan.SubscriptionID = promo.SubscriptionID;
                    //    plans.Add(plan);
                    //}

                    response.Add(bookedNumber);
                    //};

                }

            }
            promotions = plans;
            return response;
        }

        private int ConverterByUnit(eMeasurementUnit unit, double size, out string Unit)
        {
            int data = 0;
            Unit = "";
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                data = Convert.ToInt32(TimeSpan.FromMilliseconds(size).TotalMinutes);
                Unit = "MINUTE";
                return data;
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                data = 0;
                Unit = "SMS";
                return data;

            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                //if (size >= 1073741824.0)
                //{
                data = Convert.ToInt32(size / 1073741824.0);
                Unit = "GB";
                //}
                //else if (size >= 1048576.0)
                //{
                //    data = String.Format("{0:0000}", size / 1048576.0) + " MB";
                //}
                //else if (size >= 1024.0)
                //{
                //    data = String.Format("{0:##.##}", size / 1024.0) + " KB";
                //}
                //else if (size > 0 && size < 1024.0)
                //{
                //    data = size.ToString() + " BYTES";
                //}

            }
            return data;
        }


        public decimal VanityDiscountedPriceCalculation(int regId, VanityLevels vanity, int ProductCode, decimal VanityPrice)
        {

            PromotionService.PromotionBenefit promotionBenefit = new PromotionService.PromotionBenefit();
            WSCEntities db = new WSCEntities();
            Dictionary<string, string> _promotionDetails = new Dictionary<string, string>();
            _promotionDetails.Add("VanityLevel", vanity.Id.ToString());
            List<PromoForLater> UserSelectedPromos = db.PromoForLater.Where(x => x.RegID == regId).ToList();
            List<CustomersOffers> UserSelectedOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
            List<PromoCode> AvPromoCode = db.PromoCode.Where(x => x.ExpiryDate > DateTime.Now).ToList();
            List<CustomersOffers> lstCustomersOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                foreach (var promo in UserSelectedPromos)
                {
                    PromoCode promoDetails = AvPromoCode.FirstOrDefault(x => x.ID == promo.PromoCodeID);
                    if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0 /*&& UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode)*/)
                    {
                        if (lstCustomersOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                            {
                                if (promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                {
                                    return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                                else if (promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                {
                                    return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                            }
                        }

                        foreach (var extra in promoDetails.ExtraPromoCode)
                        {
                            if (lstCustomersOffers.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                            {
                                promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(extra.PromoID), extra.PluginCode, null, null, _promotionDetails);
                                if (promotionBenefit != null && promotionBenefit.IsAllowed == true && UserSelectedOffers.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                                {
                                    if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                    {
                                        return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                    }
                                    else if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                    {
                                        return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lstCustomersOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true /*&& UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode)*/)
                            {
                                if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                {
                                    return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                                else if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                {
                                    return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                            }
                        }
                    }
                }
            }

            return VanityPrice;

        }

    }
}

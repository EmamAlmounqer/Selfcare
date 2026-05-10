using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;
using System.Web.Mvc;

namespace LP.WSC.Micro.GetPreDefinedBundle.v3.API
{
    public class GetPreDefinedBundle
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string _excludedPredefinedPlansIds = ConfigurationManager.AppSettings.Get("ExcludedPredefinedPlansIds");
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private readonly bool _disablePromoForLaterChecking = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["DisablePromoForLaterChecking"]);
        //private string _PlanCode = ConfigurationManager.AppSettings.Get("PlanCode");
        //private bool AllowPlanCodeChange = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("AllowPlanCodeChange"));
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();

        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN">optional</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN, int regId, out string responseCode)
        {
            responseCode = "000";
            List<PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            getPreDefinedBundlesResponse.GetPreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;

                using (POPlanServices client = new POPlanServices())
                {
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        OffersDetail list = db.OffersDetail.FirstOrDefault(x => x.OfferType == "ESIM_DOUBLE_DATA");
                        if (list != null)
                        {
                            Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                            ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                            if (simDetails != null && simDetails.IsESIM == true)
                            {
                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                            }
                            else
                            {
                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                            }
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId), Promotion = new PromotionRequest { PromotionId = list.PromotionId, PluginCode = list.PluginCode, PromotionDetails = _PromotionDetails } }, out resultCode);
                        }
                        else
                        {
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
                        }

                        responseCode = resultCode.ErrorCode;
                    }
                }

                if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds))
                {
                    List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p)).ToList();
                    if (excludedPredefinedPlansIds.Count > 0)
                    {
                        PredefinedPlanService = PredefinedPlanService.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                    }
                }

                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    foreach (PredefinedPlan service in PredefinedPlanService)
                    {
                        plans = new List<PreDefinedPlan>();
                        foreach (Service plan in service.ServiceList)
                        {
                            double orignalSize = 0;
                            string orignalUnit = string.Empty;
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                            {
                                orignalSize = GetSizeType(plan.InitialValue).Size;
                                orignalUnit = GetSizeType(plan.InitialValue).Type;
                            }
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                            }
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                PlanID = (int)plan.Id
                            });

                        }
                        getPreDefinedBundlesResponse.GetPreDefinedBundle.Add(
                        new PreDefinedBundle()
                        {
                            IsPopular = service.IsPopular,
                            DiscountedPrice = service.PlanPrice.NetCost,
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = service.PlanPrice.TotalCost,
                            DiscountValue = service.PlanPrice.DiscountAmount,
                            DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                            OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,

                            VATPercentage = service.PlanPrice.VATPercentage,
                            Plan = plans
                        });
                    }
                }


                return getPreDefinedBundlesResponse;
            }
        }
        /// <summary>
        /// Convert Milli seconds To Minutes
        /// </summary>
        /// <param name="milliseconds"></param>
        /// <returns></returns>
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
        /// <summary>
        /// GetSizeType
        /// </summary>
        /// <param name="byteCount"></param>
        /// <returns></returns>
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        /// <summary>
        /// Unit Maping
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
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

        public List<GetPreDefinedBundlesByProductCodeV3> GetPreDefinedBundlesByProductCodeAsync(string productCodes, int regId, string MSISDN, string plugins, bool IsEligibleForMviva, bool IsMvivaTab, out string responseCode)
        {
            string responseCode1 = "000";
            List<GetPreDefinedBundlesByProductCodeV3> PreDefinedBundlesByProductCode = new List<GetPreDefinedBundlesByProductCodeV3>();

            foreach (var item in productCodes.Split(','))
            {
                PreDefinedBundlesByProductCode.Add(GetPreDefinedBundlesByProductCode(int.Parse(item), regId, MSISDN, plugins, IsEligibleForMviva, IsMvivaTab, out responseCode1));
            }
            responseCode = responseCode1;
            return PreDefinedBundlesByProductCode;
        }




        //public GetUpsellingPlan GetUpsellingPlan(string productCodes, int regId, string MSISDN, out string responseCode)
        //{
        //    string responseCode1 = "000";
        //    GetUpsellingPlan oGetUpsellingPlan = new GetUpsellingPlan();
        //    oGetUpsellingPlan.Plan = GetUpsellingPlan(regId, MSISDN, out responseCode1);
        //    responseCode = responseCode1;
        //    return oGetUpsellingPlan;
        //}


        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN">optional</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetPreDefinedBundlesByProductCodeV3 GetPreDefinedBundlesByProductCode(int productCode, int regId, string MSISDN, string plugins, bool IsEligibleForMviva, bool IsMvivaTab, out string responseCode1)
        {
            Booked_Numbers NumberDetails = null;
            int Channel = 1;
            responseCode1 = "000";
            string MVIVAOffersResponse = "";
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesByProductCodeV3 getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeV3();
            getPreDefinedBundlesResponse.PreDefinedBundle = new List<PreDefinedBundleV3>();
            List<PreDefinedPlan> plans = null;
            List<PackagePromotion> Promotion = null;

            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService2 = new List<PredefinedPlan>();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------Check If the MSISDN Active Or Not ------------------------------
                if (MSISDN != null)
                {
                    NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (NumberDetails != null && NumberDetails.BookingStatus == 1)
                    {
                        if (IsEligibleForMviva)
                        {
                            int nResponseCode = 0;
                            var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage, out nResponseCode);
                            if (mVivaOffersReponse == null)
                                MVIVAOffersResponse = string.Empty;
                            else
                                MVIVAOffersResponse = mVivaOffersReponse.Content;
                        }
                        Channel = 4;
                    }
                    else
                    {
                        Channel = 1;
                    }

                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                List<Core.ExternalProductAPIs.Country> CountriesWithOperators = new List<Core.ExternalProductAPIs.Country>();
                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode ResultCode;
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
                    CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCode, out ResultCode);
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = (!string.IsNullOrEmpty(MSISDN) && !string.IsNullOrWhiteSpace(MSISDN)) ? MSISDN : null, ChannelID = Channel }, out resultCode);
                        responseCode1 = resultCode.ErrorCode;
                    }
                    else
                    {
                        List<OfferListOb> OffersList = new List<OfferListOb>();
                        if (EnablePreProdOffers)
                        {
                            List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                            List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.ToList();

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

                            foreach (var Offer in DBOffer_preprod)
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

                        }
                        else
                        {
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
                        }
                        List<PromoCode> BTLList = db.PromoCode.ToList();
                        //if (list != null)
                        //{
                        CustomerAgeRange PendingNumberDetails = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regId);
                        if (PendingNumberDetails == null || NumberDetails != null)
                        {
                            int PromotionId = 0;
                            string PluginCode = null;

                            List<CustomersOffers> ApplayedOffer = null;
                            List<PromoForLater> BTLPromotion = null;
                            if (NumberDetails != null)
                            {
                                List<PromotionRequest> Promotions = new List<PromotionRequest>();
                                Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                                ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && x.BookedNumberID == NumberDetails.ID);
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == NumberDetails.ID).ToList();
                                BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == NumberDetails.ID && x.IsReserved == true).ToList();
                                if ((ApplayedOffer != null && ApplayedOffer.Count > 0)/* || BTLPromotion != null && BTLPromotion.Count > 1*/ && (_disablePromoForLaterChecking || (BTLPromotion != null && BTLPromotion.Count > 1)))
                                {
                                    if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                                    {
                                        foreach (var offer in ApplayedOffer)
                                        {
                                            PromotionRequest poPromo = new PromotionRequest();
                                            OfferListOb Offerdetails;
                                            if (offer.PluginCode != null)
                                                Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId && x.PluginCode == offer.PluginCode);
                                            else
                                                Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId);
                                            if (Offerdetails != null)
                                            {
                                                poPromo.PromotionId = Offerdetails.PromotionId;
                                                poPromo.PluginCode = Offerdetails.PluginCode;
                                            }
                                            else
                                            {
                                                var PromoDetails = BTLList.FirstOrDefault(x => x.PromoID == offer.PromotionId && x.ExpiryDate > DateTime.Now && x.PluginCode == offer.PluginCode);
                                                if (PromoDetails != null)
                                                {
                                                    poPromo.PromotionId = PromoDetails.PromoID;
                                                    poPromo.PluginCode = PromoDetails.PluginCode;
                                                }
                                            }

                                            if (simDetails != null && simDetails.IsESIM == true)
                                            {
                                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                            }
                                            else
                                            {
                                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };

                                            }
                                            poPromo.PromotionDetails = _PromotionDetails;
                                            Promotions.Add(poPromo);
                                        }
                                    }

                                    //if (BTLPromotion != null && BTLPromotion.Count > 0)
                                    //{
                                    //    foreach (var BTLpromo in BTLPromotion)
                                    //    {
                                    //        PromotionRequest poPromo = new PromotionRequest();
                                    //        var PromoDetails = BTLList.FirstOrDefault(x => x.ID == BTLpromo.PromoCodeID && x.ExpiryDate > DateTime.Now);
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
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = MSISDN, Promotions = Promotions }, out resultCode);
                                    responseCode1 = resultCode.ErrorCode;

                                }
                                else
                                {
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = MSISDN, Promotion = null }, out resultCode);
                                    responseCode1 = resultCode.ErrorCode;
                                }

                            }
                            else
                            {
                                List<PromotionRequest> Promotions = new List<PromotionRequest>();
                                Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                                ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
                                BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.IsReserved == true).ToList();
                                if (ApplayedOffer != null && ApplayedOffer.Count > 0 /*|| BTLPromotion != null && BTLPromotion.Count > 0*/)
                                //if ((ApplayedOffer != null && ApplayedOffer.Count > 0)/* || BTLPromotion != null && BTLPromotion.Count > 1*/ && (_disablePromoForLaterChecking || (BTLPromotion != null && BTLPromotion.Count > 1)))
                                {
                                    if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                                    {
                                        foreach (var offer in ApplayedOffer)
                                        {
                                            PromotionRequest poPromo = new PromotionRequest();
                                            OfferListOb Offerdetails;
                                            if (offer.PluginCode != null)
                                                Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId && x.PluginCode == offer.PluginCode);
                                            else
                                                Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId);
                                            if (Offerdetails != null)
                                            {
                                                poPromo.PromotionId = Offerdetails.PromotionId;
                                                poPromo.PluginCode = Offerdetails.PluginCode;
                                            }
                                            else
                                            {
                                                var PromoDetails = BTLList.FirstOrDefault(x => x.PromoID == offer.PromotionId && x.ExpiryDate > DateTime.Now && x.PluginCode == offer.PluginCode);
                                                if (PromoDetails != null)
                                                {
                                                    poPromo.PromotionId = PromoDetails.PromoID;
                                                    poPromo.PluginCode = PromoDetails.PluginCode;
                                                }
                                            }

                                            if (simDetails != null && simDetails.IsESIM == true)
                                            {
                                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                            }
                                            else
                                            {
                                                _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };

                                            }
                                            poPromo.PromotionDetails = _PromotionDetails;
                                            Promotions.Add(poPromo);
                                        }
                                    }
                                    //if (BTLPromotion != null && BTLPromotion.Count > 0)
                                    //{
                                    //    foreach (var BTLpromo in BTLPromotion)
                                    //    {
                                    //        PromotionRequest poPromo = new PromotionRequest();
                                    //        var PromoDetails = BTLList.FirstOrDefault(x => x.ID == BTLpromo.PromoCodeID && x.ExpiryDate > DateTime.Now);
                                    //        if (PromoDetails != null && !Promotions.Any(x => x.PromotionId == PromoDetails.PromoID && x.PluginCode == PromoDetails.PluginCode))
                                    //        {
                                    //            poPromo.PromotionId = PromoDetails.PromoID;
                                    //            poPromo.PluginCode = PromoDetails.PluginCode;
                                    //            Promotions.Add(poPromo);
                                    //        }
                                    //        if (PromoDetails!=null && PromoDetails.ExtraPromoCode != null && PromoDetails.ExtraPromoCode.Count>0)
                                    //        {

                                    //            foreach (var extra in PromoDetails.ExtraPromoCode)
                                    //            {
                                    //                PromotionRequest ExtrapoPromo = new PromotionRequest();
                                    //                if (PromoDetails.ExtraPromoCode.Count() > 0 && !Promotions.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                                    //                {
                                    //                    ExtrapoPromo.PromotionId = extra.PromoID??0;
                                    //                    ExtrapoPromo.PluginCode = extra.PluginCode;
                                    //                    Promotions.Add(ExtrapoPromo);
                                    //                }
                                    //            }
                                    //        }
                                    //    }

                                    //}

                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions/*Promotion = new PromotionRequest { PromotionId = PromotionId, PluginCode = PluginCode, PromotionDetails = _PromotionDetails } */}, out resultCode);
                                    responseCode1 = resultCode.ErrorCode;

                                }
                                else
                                {
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotion = null }, out resultCode);
                                    responseCode1 = resultCode.ErrorCode;
                                }
                            }


                        }
                        else
                        {
                            Dictionary<string, string> Filter = new Dictionary<string, string>();
                            Filter["IsChild"] = "true";
                            List<PromotionRequest> Promotions = new List<PromotionRequest>();
                            List<CustomersOffers> ApplayedOffer = null;
                            List<PromoForLater> BTLPromotion = null;
                            Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                            if (PendingNumberDetails != null)
                            {

                                POPlanServices POClient = new POPlanServices();

                                var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                                var productcodes = POFamilyProdact.ConvertAll<int>(y => y.ProductCode);

                                ESimDetails simDetails = new ESimDetails();

                                if (productcodes.Contains(productCode))
                                {
                                    ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == PendingNumberDetails.SubRegId).ToList();
                                    simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingNumberDetails.SubRegId && x.IsValid == true && x.BookedNumberID == null);
                                    BTLPromotion = db.PromoForLater.Where(x => x.RegID == PendingNumberDetails.SubRegId).ToList();
                                }
                                else
                                {
                                    var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);
                                    bool CheckBookedNumber = oBooked_Numbers != null;
                                    if (CheckBookedNumber)
                                    {
                                        ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == oBooked_Numbers.ID).ToList();
                                        simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingNumberDetails.MainRegId && x.IsValid == true && x.BookedNumberID == oBooked_Numbers.ID);
                                        BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == oBooked_Numbers.ID).ToList();
                                    }
                                    else
                                    {
                                        ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == PendingNumberDetails.SubRegId && x.BookedNumberId == null).ToList();
                                        simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingNumberDetails.MainRegId && x.IsValid == true && x.BookedNumberID == null);
                                        BTLPromotion = db.PromoForLater.Where(x => x.RegID == PendingNumberDetails.SubRegId && x.BookedNumberID == null).ToList();
                                    }
                                }
                                if (simDetails != null && simDetails.IsESIM == true)
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                }
                                else
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                }
                            }
                            else
                            {
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == PendingNumberDetails.BookedNumberId).ToList();
                                ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && x.BookedNumberID == PendingNumberDetails.BookedNumberId);
                                if (simDetails != null && simDetails.IsESIM == true)
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                }
                                else
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                }
                            }
                            if (ApplayedOffer != null && ApplayedOffer.Count > 0 /*|| (BTLPromotion != null && BTLPromotion.Count > 0)*/)
                            // if ((ApplayedOffer != null && ApplayedOffer.Count > 0)/* || BTLPromotion != null && BTLPromotion.Count > 1*/ && (_disablePromoForLaterChecking || (BTLPromotion != null && BTLPromotion.Count > 1)))
                            {
                                if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                                {
                                    foreach (var offer in ApplayedOffer)
                                    {
                                        PromotionRequest poPromo = new PromotionRequest();

                                        OfferListOb OfferDetails;
                                        if (offer.PluginCode != null)
                                            OfferDetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId && x.PluginCode == offer.PluginCode);
                                        else
                                            OfferDetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId);
                                        //var OfferDetails = OffersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId && x.PluginCode == offer.PluginCode && x.PluginCode == offer.PluginCode);
                                        if (OfferDetails != null)
                                        {
                                            poPromo.PromotionId = OfferDetails.PromotionId;
                                            poPromo.PluginCode = OfferDetails.PluginCode;
                                        }
                                        else
                                        {
                                            var PromoDetails = BTLList.FirstOrDefault(x => x.PromoID == offer.PromotionId && x.ExpiryDate > DateTime.Now && x.PluginCode == offer.PluginCode && x.PluginCode == offer.PluginCode);
                                            if (PromoDetails != null)
                                            {
                                                poPromo.PromotionId = PromoDetails.PromoID;
                                                poPromo.PluginCode = PromoDetails.PluginCode;
                                            }
                                        }
                                        poPromo.PromotionDetails = _PromotionDetails;
                                        Promotions.Add(poPromo);

                                    }

                                }
                                //if (BTLPromotion != null && BTLPromotion.Count > 0)
                                //{
                                //    foreach (var BTLpromo in BTLPromotion)
                                //    {
                                //        PromotionRequest poPromo = new PromotionRequest();
                                //        var PromoDetails = BTLList.FirstOrDefault(x => x.ID == BTLpromo.PromoCodeID && x.ExpiryDate > DateTime.Now);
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
                                //                    ExtrapoPromo.PromotionId = extra.PromoID??0;
                                //                    ExtrapoPromo.PluginCode = extra.PluginCode;
                                //                    Promotions.Add(ExtrapoPromo);
                                //                }
                                //            }
                                //        }
                                //    }
                                //}


                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions, Filters = Filter  /*Promotion = new PromotionRequest { PromotionId = OfferDetails.PromotionId, PluginCode = OfferDetails.PluginCode, PromotionDetails = _PromotionDetails }*/ }, out resultCode);
                                responseCode1 = resultCode.ErrorCode;
                            }
                            else
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotion = null, Filters = Filter }, out resultCode);
                                responseCode1 = resultCode.ErrorCode;
                            }
                        }

                    }
                }

                if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds))
                {
                    List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p)).ToList();
                    if (excludedPredefinedPlansIds.Count > 0)
                    {
                        PredefinedPlanService = PredefinedPlanService.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                    }
                }

                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    POPlanServices POclient = new POPlanServices();
                    var productDetails = POclient.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ProductId = productCode.ToString() });

                    string _simType = "both";
                    var eligiblityrules = productDetails.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == "eligiblityrules");
                    if (eligiblityrules != null)
                    {
                        _simType = eligiblityrules.Value.Replace("{\"SimType\":\"", "").Replace("\"}", "");
                        if (_simType == "ESim,physicalSim")
                            _simType = "both";
                    }


                    if (!IsEligibleForMviva && IsMvivaTab)
                        PredefinedPlanService = PredefinedPlanService.Where(x => x.IsHotOffer).ToList();


                    foreach (PredefinedPlan service in PredefinedPlanService)
                    {
                        plans = new List<PreDefinedPlan>();

                        foreach (Service plan in service.ServiceList)
                        {
                            double orignalSize = 0;
                            string orignalUnit = string.Empty;
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                            {
                                orignalSize = GetSizeType(plan.InitialValue).Size;
                                orignalUnit = GetSizeType(plan.InitialValue).Type;
                            }
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                            }
                            List<string> _countries = new List<string>();
                            if (plan.ZoneIds.Count > 0)
                            {

                                foreach (int Zones in plan.ZoneIds)
                                {

                                    string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                    _countries.Add(_CountryCodeISO3);
                                }
                            }
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.SMS_INT || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_IN_ROM || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_FLEXI) ? plan.InitialValue : string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                PlanID = (int)plan.Id,
                                ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType),
                                Validity = plan.DurationInDays,
                                Countries = _countries



                            });
                        }

                        Promotion = new List<PackagePromotion>();

                        if (service.PlanPrice.Promotions != null && service.PlanPrice.Promotions.Count > 0)
                        {

                            service.PlanPrice.Promotions.ForEach(p =>
                            {
                                if (p.IsAllowed && p.PromotionDTO != null)
                                {
                                    Promotion.Add(new PackagePromotion()
                                    {
                                        Type = p.PromotionDTO?.Type,
                                        Value = p.PromotionDTO?.Value == null ? null : p.PromotionDTO.Value.Replace("_", "-"),
                                        PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                        IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                        Validity = Convert.ToInt16(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value),
                                        ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0,
                                        CustomerPromotionDurationCurrentCycle = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "CustomerPromotionDurationCurrentCycle")?.Value ?? "0"),
                                        RemainingCycleOfGetThirdFree = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "RemainingCycleOfGetThirdFree")?.Value ?? "0")
                                    });
                                }
                                else if (p.IsAllowed && p.PluginCode != null && p.PluginCode.ToLower().Contains("merchant"))
                                {
                                    Promotion.Add(new PackagePromotion()
                                    {

                                        Type = null,
                                        Value = null,
                                        PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                        IsMetrics = false,

                                    });
                                }
                            });

                            if (Promotion.FirstOrDefault(x => x.PromotionCode == "36_") != null)
                            {
                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 36);
                                if (_offersDetail != null)
                                    Promotion.FirstOrDefault(x => x.PromotionCode == "36_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;


                                //else if(EnablePreProdOffers)
                                //{
                                //    OffersDetail_preprod _offersDetail_pred = db.OffersDetail_preprod.FirstOrDefault(x => x.PromotionId == 36);
                                //    if(_offersDetail_pred!=null)
                                //        Promotion.FirstOrDefault(x => x.PromotionCode == "36_").PromotionCode = _offersDetail_pred.PromotionId + "_" + _offersDetail_pred.PluginCode;
                                //}

                            }

                            if (Promotion.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                            {
                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                if (_offersDetail != null)
                                    Promotion.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                            }


                        }

                        string Ids = string.Join(",", service.ServiceList.Select(x => x.Id).ToList());
                        MVIVAblueStrips mVIVAblueStrips = new MVIVAblueStrips();
                        if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                        {
                            PelatroWrapper oPelatroWrapper = new PelatroWrapper();
                            string FilterResponse = oPelatroWrapper.FilterMVIVAOffers(MVIVAOffersResponse, Ids);
                            AddCVMBonuses(FilterResponse, Promotion, mVIVAblueStrips);
                        }


                        getPreDefinedBundlesResponse.PreDefinedBundle.Add(
                        new PreDefinedBundleV3()
                        {
                            IsPopular = service.IsPopular,
                            ////DiscountedPrice = service.PlanPrice.NetCost,
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            ////Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount),
                            DiscountedPrice = service.PlanPrice.NetCost, //((service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) - service.PlanPrice.PromotionDiscountAmount),
                            DiscountValue = service.PlanPrice.PromotionDiscountAmount,
                            DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                            OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,
                            VATPercentage = service.PlanPrice.VATPercentage,
                            Plan = plans,
                            Promotions = Promotion,
                            PaymentFrequency = "Monthly",//service.ServiceList.Select(x=>x.p)
                            PlanCode = service.PredefinedPlanNameEn,
                            MonthlyNetCost = service.PlanPrice.MonthlyNetCost,
                            MonthlyDiscountedPrice = service.PlanPrice.NetCost / service.PlanPrice.CommitmentPeriod,
                            simType = _simType,
                            MonthlyDiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            DiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            //    PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            PlanCardPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                            OriginalPriceVATIncl = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                            MVIVAblueStrip = mVIVAblueStrips.MVIVAblueStrip,
                            MVIVAblueStrip2 = mVIVAblueStrips.MVIVAblueStrip2,
                            MVIVAblueStrip3 = mVIVAblueStrips.MVIVAblueStrip3,
                            MVIVAblueStripIconsUrl1 = mVIVAblueStrips.MVIVAblueStripIconsUrl1,
                            MVIVAblueStripIconsUrl2 = mVIVAblueStrips.MVIVAblueStripIconsUrl2,
                            MVIVAblueStripIconsUrl3 = mVIVAblueStrips.MVIVAblueStripIconsUrl3,
                            MVIVAnavigationId5 = mVIVAblueStrips.MVIVAnavigationId5,
                            MVIVAofferEndDate = mVIVAblueStrips.MVIVAofferEndDate,
                            MVIVAofferStartDate = mVIVAblueStrips.MVIVAofferStartDate,
                            FeatureAttributes = LP.WSC.Core.General.TransformFeatures.ParseFeatureAttribute(service.PlanPrice.FeatureAttributes)
                        });
                    }

                    //Add hidden BTL plan for eligible customers
                    if (plugins != null)
                    {
                        List<PluginInfo> Listofplugins = plugins.Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries)
                                                          .Select(x =>
                                                          {
                                                              var parts = x.Split(',');
                                                              return new PluginInfo
                                                              {
                                                                  PluginId = int.Parse(parts[0].Trim()),
                                                                  PluginCode = parts[1].Trim()
                                                              };
                                                          })
                                                         .ToList();

                        foreach (var plugin in Listofplugins)
                        {
                            int[] Serviceid = new int[0];

                            LP.WSC.Micro.GetPreDefinedBundle.V3.API.PromotionService.PromotionBenefit results = new LP.WSC.Micro.GetPreDefinedBundle.V3.API.PromotionService.PromotionBenefit();
                            using (LP.WSC.Micro.GetPreDefinedBundle.V3.API.PromotionService.PromotionServiceClient promoClient = new LP.WSC.Micro.GetPreDefinedBundle.V3.API.PromotionService.PromotionServiceClient())
                            {
                                results = promoClient.HasPromotion(productCode, plugin.PluginId, plugin.PluginCode, MSISDN, Serviceid, null);

                                if (results != null && results.ExtraPromotionDetails != null)
                                {
                                    LP.WSC.Micro.GetPreDefinedBundle.V3.API.PromotionService.PromotionDTO[] dTOs = results.ExtraPromotionDetails;
                                    if (dTOs.FirstOrDefault(x => x.Type == "AllowedPackages") != null)
                                    {
                                        string raw = dTOs.FirstOrDefault(x => x.Type == "AllowedPackages").Value;

                                        List<int> serviceIds = new List<int>();

                                        if (!string.IsNullOrWhiteSpace(raw))
                                        {
                                            // remove outer [ ] brackets
                                            raw = raw.Trim();

                                            // remove all [ ] so we only have numbers and commas
                                            raw = raw.Replace("[", "").Replace("]", "");

                                            // split by comma and parse numbers
                                            serviceIds = raw
                                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                .Select(x => int.Parse(x.Trim()))
                                                .ToList();
                                        }

                                        using (POPlanServices client = new POPlanServices())
                                        {
                                            if (serviceIds.Count > 0)
                                            {
                                                string Planserviceid = string.Join(",", serviceIds);

                                                List<int> intPServicesID = Planserviceid.ToIntegerList();

                                                LP.WSC.Core.POPlanServices.PredefinedPlan BTLPredefinedPlanService = null;
                                                BTLPredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = intPServicesID, PackageTypeID = 1, ChannelID = 99 }, out resultCode).FirstOrDefault();


                                                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && BTLPredefinedPlanService != null)
                                                {


                                                    plans = new List<PreDefinedPlan>();

                                                    foreach (Service plan in BTLPredefinedPlanService.ServiceList)
                                                    {
                                                        double orignalSize = 0;
                                                        string orignalUnit = string.Empty;
                                                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                                        {
                                                            orignalSize = GetSizeType(plan.InitialValue).Size;
                                                            orignalUnit = GetSizeType(plan.InitialValue).Type;
                                                        }
                                                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                                        {
                                                            orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                                                        }
                                                        plans.Add(new PreDefinedPlan()
                                                        {
                                                            Name = plan.Name,
                                                            Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                                            PlanID = (int)plan.Id,
                                                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType),
                                                            Validity = plan.DurationInDays,


                                                        });


                                                    }



                                                    if (BTLPredefinedPlanService.PlanPrice.Promotions != null && BTLPredefinedPlanService.PlanPrice.Promotions.Count > 0)
                                                    {
                                                        Promotion = new List<PackagePromotion>();
                                                        BTLPredefinedPlanService.PlanPrice.Promotions.ForEach(p =>
                                                        {
                                                            if (p.PromotionDTO != null)
                                                            {
                                                                Promotion.Add(new PackagePromotion()
                                                                {
                                                                    Type = p.PromotionDTO.Type,
                                                                    Value = p.PromotionDTO.Value.Replace("_", "-"),
                                                                    PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                                                    IsMetrics = false,
                                                                    CustomerPromotionDurationCurrentCycle = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "CustomerPromotionDurationCurrentCycle")?.Value ?? "0"),
                                                                    RemainingCycleOfGetThirdFree = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "RemainingCycleOfGetThirdFree")?.Value ?? "0"),


                                                                });
                                                            }
                                                        });

                                                    }



                                                    PreDefinedBundleV3 oPreDefinedBundleV3 = new PreDefinedBundleV3()
                                                    {
                                                        IsPopular = BTLPredefinedPlanService.IsPopular,
                                                        DiscountedPrice = BTLPredefinedPlanService.PlanPrice.NetCost,
                                                        DiscountPercentage = BTLPredefinedPlanService.PlanPrice.DiscountPercent,
                                                        ID = BTLPredefinedPlanService.Id,
                                                        Name = BTLPredefinedPlanService.PredefinedPlanNameEn,

                                                        OriginalPrice = BTLPredefinedPlanService.PlanPrice.TotalCost,
                                                        DiscountValue = BTLPredefinedPlanService.PlanPrice.DiscountAmount,
                                                        DiscountedPriceVATExc = BTLPredefinedPlanService.PlanPrice.NetCostVATExc,
                                                        OriginalPriceVATExc = BTLPredefinedPlanService.PlanPrice.TotalCostVATExc,
                                                        VATPercentage = BTLPredefinedPlanService.PlanPrice.VATPercentage,
                                                        Plan = plans,
                                                        Promotions = Promotion,
                                                        PaymentFrequency = "Monthly",//service.ServiceList.Select(x=>x.p)
                                                        PlanCode = BTLPredefinedPlanService.PredefinedPlanNameEn,
                                                        MonthlyNetCost = BTLPredefinedPlanService.PlanPrice.MonthlyNetCost,
                                                        MonthlyDiscountedPrice = BTLPredefinedPlanService.PlanPrice.NetCost / BTLPredefinedPlanService.PlanPrice.CommitmentPeriod,
                                                        simType = _simType,
                                                        MonthlyDiscountedPriceVATIncl = BTLPredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * BTLPredefinedPlanService.PlanPrice.NetCost)),
                                                        DiscountedPriceVATIncl = BTLPredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * BTLPredefinedPlanService.PlanPrice.NetCost)),
                                                        PlanCardDiscountedPrice = BTLPredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * BTLPredefinedPlanService.PlanPrice.NetCost)),
                                                        //    PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                                                        PlanCardPrice = (BTLPredefinedPlanService.PlanPrice.TotalCost - BTLPredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (BTLPredefinedPlanService.PlanPrice.TotalCost - BTLPredefinedPlanService.PlanPrice.DiscountAmount))),
                                                        OriginalPriceVATIncl = (BTLPredefinedPlanService.PlanPrice.TotalCost - BTLPredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (BTLPredefinedPlanService.PlanPrice.TotalCost - BTLPredefinedPlanService.PlanPrice.DiscountAmount))),
                                                    };
                                                    getPreDefinedBundlesResponse.PreDefinedBundle.Add(oPreDefinedBundleV3);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            getPreDefinedBundlesResponse.ProductCode = productCode;
            return getPreDefinedBundlesResponse;
        }

        public PreDefinedBundleV3 GetUpsellingPlan(int productCode, int regId, string MSISDN, out string responseCode)
        {
            Booked_Numbers NumberDetails = null;
            int Channel = 4;
            responseCode = "000";
            LP.WSC.Core.POPlanServices.PredefinedPlan PredefinedPlanService = null;
            PreDefinedBundleV3 oPreDefinedBundleV3 = new PreDefinedBundleV3();
            List<PreDefinedPlan> plans = null;
            List<PackagePromotion> Promotion = null;

            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService2 = new List<PredefinedPlan>();
            using (WSCEntities db = new WSCEntities())
            {
                NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (NumberDetails == null)
                {
                    responseCode = "-2";
                    return oPreDefinedBundleV3;
                }

                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {

                    PredefinedPlanService = client.GetCustomerUpsellPredefinedPlan(MSISDN, out resultCode);
                    responseCode = resultCode.ErrorCode;

                }



                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && PredefinedPlanService != null)
                {


                    plans = new List<PreDefinedPlan>();

                    foreach (Service plan in PredefinedPlanService.ServiceList)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                        {
                            orignalSize = GetSizeType(plan.InitialValue).Size;
                            orignalUnit = GetSizeType(plan.InitialValue).Type;
                        }
                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                        }
                        plans.Add(new PreDefinedPlan()
                        {
                            Name = plan.Name,
                            Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                            PlanID = (int)plan.Id,
                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType)

                        });


                    }



                    if (PredefinedPlanService.PlanPrice.Promotions != null && PredefinedPlanService.PlanPrice.Promotions.Count > 0)
                    {
                        Promotion = new List<PackagePromotion>();
                        PredefinedPlanService.PlanPrice.Promotions.ForEach(p =>
                        {
                            if (p.PromotionDTO != null)
                            {
                                Promotion.Add(new PackagePromotion()
                                {

                                    Type = p.PromotionDTO.Type,
                                    Value = p.PromotionDTO.Value.Replace("_", "-"),
                                    PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                    IsMetrics = false

                                });
                            }
                        });

                    }



                    oPreDefinedBundleV3 = new PreDefinedBundleV3()
                    {
                        IsPopular = PredefinedPlanService.IsPopular,
                        DiscountedPrice = PredefinedPlanService.PlanPrice.NetCost,
                        DiscountPercentage = PredefinedPlanService.PlanPrice.DiscountPercent,
                        ID = PredefinedPlanService.Id,
                        Name = PredefinedPlanService.PredefinedPlanNameEn,

                        OriginalPrice = PredefinedPlanService.PlanPrice.TotalCost,
                        DiscountValue = PredefinedPlanService.PlanPrice.DiscountAmount,
                        DiscountedPriceVATExc = PredefinedPlanService.PlanPrice.NetCostVATExc,
                        OriginalPriceVATExc = PredefinedPlanService.PlanPrice.TotalCostVATExc,
                        VATPercentage = PredefinedPlanService.PlanPrice.VATPercentage,
                        Plan = plans,
                        Promotions = Promotion,
                        PaymentFrequency = "Monthly",//service.ServiceList.Select(x=>x.p)
                        PlanCode = PredefinedPlanService.PredefinedPlanNameEn,
                        PlanCardDiscountedPrice = PredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * PredefinedPlanService.PlanPrice.NetCost)),
                        
                        PlanCardPrice = (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount))),
                        OriginalPriceVATIncl = (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount))),
                      
                    };

                }
                return oPreDefinedBundleV3;
            }
        }



        public List<GetPreDefinedBundlesByProductCodeV3> PreDefinedByID(int productCode, int regId, string MSISDN, string SeviceIds, bool IsEligibleForMviva, out string responseCode)
        {
            Booked_Numbers NumberDetails = null;
            int Channel = 4;
            responseCode = "000";
            string MVIVAOffersResponse = "";
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            LP.WSC.Core.POPlanServices.PredefinedPlan PredefinedPlanService = null;
            List<GetPreDefinedBundlesByProductCodeV3> ListOfPreDefinedBundleV3 = new List<GetPreDefinedBundlesByProductCodeV3>();
            GetPreDefinedBundlesByProductCodeV3 OfPreDefinedBundleV3 = new GetPreDefinedBundlesByProductCodeV3();
            OfPreDefinedBundleV3.PreDefinedBundle = new List<PreDefinedBundleV3>();
            List<PreDefinedPlan> plans = null;
            List<PackagePromotion> Promotion = null;

            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService2 = new List<PredefinedPlan>();
            using (WSCEntities db = new WSCEntities())
            {
                NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (NumberDetails == null)
                {
                    responseCode = "-2";
                    return ListOfPreDefinedBundleV3;
                }
                if (IsEligibleForMviva)
                {
                    int nResponseCode = 0;
                    var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage, out nResponseCode);
                    if (mVivaOffersReponse == null)
                        MVIVAOffersResponse = string.Empty;
                    else
                        MVIVAOffersResponse = mVivaOffersReponse.Content;
                }
                List<int> ServicesIDs = SeviceIds.ToIntegerList();
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = ServicesIDs, PackageTypeID = 1, ChannelID = 99 }, out resultCode).FirstOrDefault();
                    responseCode = resultCode.ErrorCode;
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && PredefinedPlanService != null)
                {
                    plans = new List<PreDefinedPlan>();

                    foreach (Service plan in PredefinedPlanService.ServiceList)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                        {
                            orignalSize = GetSizeType(plan.InitialValue).Size;
                            orignalUnit = GetSizeType(plan.InitialValue).Type;
                        }
                        if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                        }
                        plans.Add(new PreDefinedPlan()
                        {
                            Name = plan.Name,
                            Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                            PlanID = (int)plan.Id,
                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType)

                        });
                    }

                    if (PredefinedPlanService.PlanPrice.Promotions != null && PredefinedPlanService.PlanPrice.Promotions.Count > 0)
                    {
                        Promotion = new List<PackagePromotion>();
                        PredefinedPlanService.PlanPrice.Promotions.ForEach(p =>
                        {
                            if (p.PromotionDTO != null)
                            {
                                Promotion.Add(new PackagePromotion()
                                {

                                    Type = p.PromotionDTO.Type,
                                    Value = p.PromotionDTO.Value.Replace("_", "-"),
                                    PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                    IsMetrics = false

                                });
                            }
                        });

                    }

                    MVIVAblueStrips mVIVAblueStrips = new MVIVAblueStrips();
                    if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                    {
                        PelatroWrapper oPelatroWrapper = new PelatroWrapper();
                        string FilterResponse = oPelatroWrapper.FilterMVIVAOffers(MVIVAOffersResponse, SeviceIds);
                        AddCVMBonuses(FilterResponse, Promotion, mVIVAblueStrips);
                    }
                    PreDefinedBundleV3 oPreDefinedBundleV3 = new PreDefinedBundleV3()
                    {
                        IsPopular = PredefinedPlanService.IsPopular,
                        DiscountPercentage = PredefinedPlanService.PlanPrice.DiscountPercent,
                        ID = PredefinedPlanService.Id,
                        Name = PredefinedPlanService.PredefinedPlanNameEn,
                        OriginalPrice = (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount),
                        DiscountedPrice = PredefinedPlanService.PlanPrice.NetCost,
                        DiscountValue = PredefinedPlanService.PlanPrice.PromotionDiscountAmount,
                        DiscountedPriceVATExc = PredefinedPlanService.PlanPrice.NetCostVATExc,
                        OriginalPriceVATExc = PredefinedPlanService.PlanPrice.TotalCostVATExc,
                        VATPercentage = PredefinedPlanService.PlanPrice.VATPercentage,
                        Plan = plans,
                        Promotions = Promotion,
                        PaymentFrequency = "Monthly",
                        PlanCode = PredefinedPlanService.PredefinedPlanNameEn,
                        MonthlyNetCost = PredefinedPlanService.PlanPrice.MonthlyNetCost,
                        MonthlyDiscountedPrice = PredefinedPlanService.PlanPrice.NetCost / PredefinedPlanService.PlanPrice.CommitmentPeriod,
                        MonthlyDiscountedPriceVATIncl = PredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * PredefinedPlanService.PlanPrice.NetCost)),
                        DiscountedPriceVATIncl = PredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * PredefinedPlanService.PlanPrice.NetCost)),
                        PlanCardDiscountedPrice = PredefinedPlanService.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * PredefinedPlanService.PlanPrice.NetCost)),
                        PlanCardPrice = (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount))),
                        OriginalPriceVATIncl = (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (PredefinedPlanService.PlanPrice.TotalCost - PredefinedPlanService.PlanPrice.DiscountAmount))),
                        MVIVAblueStrip = mVIVAblueStrips.MVIVAblueStrip,
                        MVIVAblueStrip2 = mVIVAblueStrips.MVIVAblueStrip2,
                        MVIVAblueStrip3 = mVIVAblueStrips.MVIVAblueStrip3,
                        MVIVAblueStripIconsUrl1 = mVIVAblueStrips.MVIVAblueStripIconsUrl1,
                        MVIVAblueStripIconsUrl2 = mVIVAblueStrips.MVIVAblueStripIconsUrl2,
                        MVIVAblueStripIconsUrl3 = mVIVAblueStrips.MVIVAblueStripIconsUrl3,
                        MVIVAnavigationId5 = mVIVAblueStrips.MVIVAnavigationId5,
                        MVIVAofferEndDate = mVIVAblueStrips.MVIVAofferEndDate,
                        MVIVAofferStartDate = mVIVAblueStrips.MVIVAofferStartDate
                    };
                    OfPreDefinedBundleV3.PreDefinedBundle.Add(oPreDefinedBundleV3);
                    OfPreDefinedBundleV3.ProductCode = productCode;

                    ListOfPreDefinedBundleV3.Add(OfPreDefinedBundleV3);

                }
                return ListOfPreDefinedBundleV3;
            }
        }

        public static PackagePromotion FromBonusItem(BonusItem json)
        {
            PelatroWrapper oPelatroWrapper = new PelatroWrapper();
            var packagePromotion = new PackagePromotion
            {
                Type = "CVMFreePlan",
                Value = oPelatroWrapper.MappPromotions(json).Replace("_", "-"),
                PromotionCode = "CVMPromotion",
                IsMetrics = false,
            };
            return packagePromotion;
        }


        private static void ProcessBonusJson(string json, List<PackagePromotion> servicesList)
        {
            if (string.IsNullOrWhiteSpace(json)) return;
            json = json.Replace('“', '"').Replace('”', '"');
            try
            {
                if (json.Trim().StartsWith("["))
                {
                    var bonuses = JsonConvert.DeserializeObject<List<BonusItem>>(json);
                    foreach (var bonus in bonuses)
                    {
                        servicesList.Add(FromBonusItem(bonus));
                    }
                }
                else
                {
                    var bonus = JsonConvert.DeserializeObject<BonusItem>(json);
                    servicesList.Add(FromBonusItem(bonus));
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void AddCVMBonuses(string MVIVAOffersResponse, List<PackagePromotion> lstPackagePromotion, MVIVAblueStrips mVIVAblueStrips)
        {
            try
            {
                if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                {
                    var root = JsonConvert.DeserializeObject<RootObject>(MVIVAOffersResponse);

                    var allServices = new List<PackagePromotion>();
                    string offerStartDate = root.mVivaOffers.offers.FirstOrDefault()?.offerStartDate ?? "";
                    string offerEndDate = root.mVivaOffers.offers.FirstOrDefault()?.offerEndDate ?? "";
                    foreach (var offer in root.mVivaOffers.offers)
                    {
                        if (offer.channels?.primaryMessage?.Count == 0) continue;

                        var message = offer.channels.primaryMessage[0].message;
                        mVIVAblueStrips.MVIVAblueStrip = message.blueStrip1 ?? "";
                        mVIVAblueStrips.MVIVAblueStrip2 = message.blueStrip2 ?? "";
                        mVIVAblueStrips.MVIVAblueStrip3 = message.blueStrip3 ?? "";
                        mVIVAblueStrips.MVIVAblueStripIconsUrl1 = message.blueStripIconsUrl1 ?? "";
                        mVIVAblueStrips.MVIVAblueStripIconsUrl2 = message.blueStripIconsUrl2 ?? "";
                        mVIVAblueStrips.MVIVAblueStripIconsUrl3 = message.blueStripIconsUrl3 ?? "";
                        mVIVAblueStrips.MVIVAofferStartDate = offerStartDate;
                        mVIVAblueStrips.MVIVAofferEndDate = offerEndDate;
                        mVIVAblueStrips.MVIVAnavigationId5 = message.navigationId5 ?? "";
                        // Process bonusContentDescription
                        ProcessBonusJson(message.bonusContentDescription, allServices);

                        // Process bonusAllowanceDataSocialData
                        ProcessBonusJson(message.bonusAllowanceDataSocialData, allServices);

                        // Process bonusAllowanceMin
                        ProcessBonusJson(message.bonusAllowanceMin, allServices);

                        ProcessBonusJson(message.bonusAllowanceDiscount, allServices);

                    }
                    if (allServices.Count > 0)
                        lstPackagePromotion.AddRange(allServices);

                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("AddCVMBonuses", "Error: " + ex.Message);
            }
        }


    }
}
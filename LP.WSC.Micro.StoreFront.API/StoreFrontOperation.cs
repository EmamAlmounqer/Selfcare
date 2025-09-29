using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.StoreFront.API.StoreFrontReference;
using LP.WSC.Micro.StoreFront.DataContract;
using Newtonsoft.Json;
using RestSharp;
using ServiceStack;
using ServiceStack.Text;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using System.Web;
using WebGrease.Css.Extensions;
using GetSubCategoryByIdResponse = LP.WSC.Micro.StoreFront.API.StoreFrontReference.GetSubCategoryByIdResponse;
using MainCategory = LP.WSC.Micro.StoreFront.DataContract.MainCategory;

namespace LP.WSC.Micro.StoreFront.API
{/// <summary>
 /// 
 /// </summary>
    public class StoreFrontOperation : OperationBase
    {
        #region Keys
        private static readonly string systemName = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("System.Name")) ? "SelfCare" : ConfigurationManager.AppSettings.Get("System.Name");
        private static readonly bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private readonly string _excludedPredefinedPlansIds = ConfigurationManager.AppSettings.Get("ExcludedPredefinedPlansIds");
        private readonly bool _allowToChangeProductCode = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("AllowToChangeProductCode"));
        private readonly string _familyProcess = ConfigurationManager.AppSettings.Get("FamilyProcess");
        private static readonly string _familyEndpoint = ConfigurationManager.AppSettings.Get("Family.V1.URL");
        private readonly bool _enableStartFamilyOnboardingCall = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableStartFamilyOnboardingCall"));
        private readonly string _familyAttributes = ConfigurationManager.AppSettings.Get("FamilyAttributes");
        private readonly string _customerTagName = ConfigurationManager.AppSettings.Get("CustomerTagName");
        private readonly string _regularAttributes = ConfigurationManager.AppSettings.Get("RegularAttributes");
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
        #endregion

        // 1- Getting vanity details for current customer by RegID if StoreFrontTree contains any number card
        // 2- Getting PredefinedPlans for each product if StoreFrontTree contains any predefined card
        // 3- Calling GetAvailableNumbers if StoreFrontTree contains any number card
        // 4- Calculate count of numbers should be fetched for each vanity 
        // 5- Calling GetAvailableNumbers for each vanity
        // 6- GetExtraDetails for each card

        private bool isFamily = false;
        #region Calling Predefined Service
        // getting all productcodes in store front tree and calling predefined service for each of them
        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForHomePageCards(int regId, GetWebHomePageCardsResponse tree, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).ToList();

            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
            {
                var result = await CallPredefinedService(regId, item, IsEligibleForMviva);
                results.Add(result);
                return result;
            }).ToList();

            var results2 = await Task.WhenAll(tasks);

            return results;
        }
        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForChangePlansCards(int regId, GetChangePlanCardsResponse tree, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).ToList();

            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
            {
                var result = await CallPredefinedService(regId, item, IsEligibleForMviva);
                results.Add(result);
                return result;
            }).ToList();

            var results2 = await Task.WhenAll(tasks);

            return results;
        }

        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForPrepaidPlansCards(int regId, GetPrepaidPlanCardsResponse tree, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).ToList();

            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
            {
                var result = await CallPredefinedService(regId, item, IsEligibleForMviva);
                results.Add(result);
                return result;
            }).ToList();

            var results2 = await Task.WhenAll(tasks);

            return results;
        }
        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForPostpaidPlansCards(int regId, GetPostpaidPlanCardsResponse tree, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).ToList();

            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
            {
                var result = await CallPredefinedService(regId, item, IsEligibleForMviva);
                results.Add(result);
                return result;
            }).ToList();

            var results2 = await Task.WhenAll(tasks);

            return results;
        }
        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForCategory(int regId, StoreFrontTreeResponse tree, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.MainCategory.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)))).Distinct().ToList();

            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
           {
               var plans = await CallPredefinedService(regId, item, IsEligibleForMviva);
               results.Add(plans);
               return plans;
           }).ToList();
            var result = await Task.WhenAll(tasks);

            return results;
        }

        private async Task<List<GetPreDefinedBundlesByProductCodeV3>> GetPredefinedPlansListByProductCodesForSubCategory(int regId, GetSubCategoryByIdResponse subData, int predefinedTypeId, bool IsEligibleForMviva)
        {
            List<int> productCodes = new List<int>();
            productCodes = subData.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == predefinedTypeId)).Where(b => b.ProductCode > 0).Select(b => b.ProductCode).Distinct().ToList();
            List<GetPreDefinedBundlesByProductCodeV3> results = new List<GetPreDefinedBundlesByProductCodeV3>();
            var tasks = productCodes.Select(async item =>
           {
               var plans = await CallPredefinedService(regId, item, IsEligibleForMviva);
               results.Add(plans);
               return plans;
           }).ToList();
            var result = await Task.WhenAll(tasks);

            return results;
        }


        private async Task<GetPreDefinedBundlesByProductCodeV3> CallPredefinedService(int regId, int productCode, bool IsEligibleForMviva = false)
        {
            string theProcess = HttpClientContext.Get("Virgin-Process");

            bool isFamilyProcess = !string.IsNullOrEmpty(theProcess) && theProcess.ToLower() == _familyProcess.ToLower() ? true : false;
            string MVIVAOffersResponse = "";
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            Booked_Numbers NumberDetails = null;
            string MSISDN = null;
            int Channel = 1;
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesByProductCodeV3 getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeV3();
            getPreDefinedBundlesResponse.PreDefinedBundle = new List<PreDefinedBundleV3>();
            List<PreDefinedPlan> plans = null;
            List<PackagePromotion> Promotion = null;

            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService2 = new List<PredefinedPlan>();
            using (WSCEntities db = new WSCEntities())
            {
                // get msisdv
                NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.IsPrimary && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                //-----------------------Check If the MSISDN Active Or Not ------------------------------
                if (NumberDetails != null && NumberDetails.BookedNumber != null && NumberDetails.BookingStatus == 1)
                {
                    MSISDN = NumberDetails.BookedNumber;
                    if (IsEligibleForMviva)
                    {
                        int nResponseCode = 0;
                        var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage,out nResponseCode);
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
                // is primary equal to true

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
                        //if (PendingNumberDetails == null && NumberDetails != null)
                        if (!isFamilyProcess)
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
                                if ((ApplayedOffer != null && ApplayedOffer.Count > 0) /*|| BTLPromotion != null && BTLPromotion.Count > 1*/)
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
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = MSISDN, Promotions = Promotions }, out resultCode);

                                }
                                else
                                {
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = MSISDN, Promotion = null }, out resultCode);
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
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions/*Promotion = new PromotionRequest { PromotionId = PromotionId, PluginCode = PluginCode, PromotionDetails = _PromotionDetails } */}, out resultCode);
                                }
                                else
                                {
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotion = null }, out resultCode);
                                    // var virgin150 = JsonConvert.SerializeObject(PredefinedPlanService.Where(x => x.PredefinedPlanNameEn == "Virgin150").FirstOrDefault());
                                    // var virgin200 = JsonConvert.SerializeObject(PredefinedPlanService.Where(x => x.PredefinedPlanNameEn == "Virgin200").FirstOrDefault());

                                }
                            }
                        }
                        else
                        {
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
                                int childProductCode = PendingNumberDetails.Booked_Numbers != null ? Convert.ToInt16(PendingNumberDetails.Booked_Numbers.ProductCode) : 0;
                                if (productcodes.Contains(productCode) || productcodes.Contains(childProductCode))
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
                            else// ??
                            {
                                if (PendingNumberDetails != null)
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
                            }
                            if (ApplayedOffer != null && ApplayedOffer.Count > 0 /*|| (BTLPromotion != null && BTLPromotion.Count > 0)*/)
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
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions /*Promotion = new PromotionRequest { PromotionId = OfferDetails.PromotionId, PluginCode = OfferDetails.PluginCode, PromotionDetails = _PromotionDetails }*/ }, out resultCode);
                            }
                            else
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotion = null }, out resultCode);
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
                                Validity = plan.DurationInDays

                            });


                        }

                        Promotion = new List<PackagePromotion>();

                        if (service.PlanPrice.Promotions != null && service.PlanPrice.Promotions.Count > 0)
                        {

                            service.PlanPrice.Promotions.ForEach(p =>
                            {
                                if (p.PromotionDTO != null)
                                {
                                    Promotion.Add(new PackagePromotion()
                                    {
                                        Type = p.PromotionDTO?.Type,
                                        Value = p.PromotionDTO?.Value == null ? null : p.PromotionDTO.Value.Replace("_", "-"),
                                        PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                        IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                        Validity = Convert.ToInt16(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value),
                                        ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0
                                    });
                                }
                                else if (p.PluginCode != null && p.PluginCode.ToLower().Contains("merchant"))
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
                            }

                            if (Promotion.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                            {
                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                if (_offersDetail != null)
                                    Promotion.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                            }
                        }

                        string Ids = string.Join(",", service.ServiceList.Select(x => x.Id).ToList());

                        if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                        {
                            PelatroWrapper oPelatroWrapper = new PelatroWrapper();
                            string FilterResponse = oPelatroWrapper.FilterMVIVAOffers(MVIVAOffersResponse, Ids);
                            AddCVMBonuses(FilterResponse, Promotion);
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
                            // PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            PlanCardPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                            OriginalPriceVATIncl = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount)))



                        });
                    }
                    getPreDefinedBundlesResponse.ProductCode = productCode;
                }

                //if(AllowPlanCodeChange && MSISDN == null)
                //{
                //    getPreDefinedBundlesResponse.PreDefinedBundle.ForEach(x => x.PlanCode = x.PlanCode + _PlanCode);
                //}
                return getPreDefinedBundlesResponse;
            }
        }

        public static PackagePromotion FromBonusItem(string json)
        {
            PelatroWrapper oPelatroWrapper = new PelatroWrapper();
            var packagePromotion = new PackagePromotion
            {
                Type = "FreePlan",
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
                        servicesList.Add(FromBonusItem(json));
                    }
                }
                else
                {
                    var bonus = JsonConvert.DeserializeObject<BonusItem>(json);
                    servicesList.Add(FromBonusItem(json));
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void AddCVMBonuses(string MVIVAOffersResponse, List<PackagePromotion> lstPackagePromotion)
        {
            try
            {
                if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                {
                    var root = JsonConvert.DeserializeObject<RootObject>(MVIVAOffersResponse);

                    var allServices = new List<PackagePromotion>();
                    string blueStrip = "";
                    string blueStrip2 = "";
                    string blueStripIconsUrl1 = "";
                    string blueStripIconsUrl2 = "";
                    string offerStartDate = root.mVivaOffers.offers.FirstOrDefault()?.offerStartDate ?? "";
                    string offerEndDate = root.mVivaOffers.offers.FirstOrDefault()?.offerEndDate ?? "";
                    string navigationId5 = "";
                    foreach (var offer in root.mVivaOffers.offers)
                    {
                        if (offer.channels?.primaryMessage?.Count == 0) continue;

                        var message = offer.channels.primaryMessage[0].message;
                        blueStrip = message.blueStrip1;
                        blueStrip2 = message.blueStrip2;
                        blueStripIconsUrl1 = message.blueStripIconsUrl1;
                        blueStripIconsUrl2 = message.blueStripIconsUrl2;
                        navigationId5 = message.navigationId5;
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

                    //PackDetailsResponseObj.MVIVAblueStrip = blueStrip ?? "";
                    //PackDetailsResponseObj.MVIVAblueStrip2 = blueStrip2 ?? "";
                    //PackDetailsResponseObj.MVIVAblueStripIconsUrl1 = blueStripIconsUrl1 ?? "";
                    //PackDetailsResponseObj.MVIVAblueStripIconsUrl2 = blueStripIconsUrl2 ?? "";
                    //PackDetailsResponseObj.MVIVAofferStartDate = offerStartDate;
                    //PackDetailsResponseObj.MVIVAofferEndDate = offerEndDate;
                    //PackDetailsResponseObj.MVIVAnavigationId5 = navigationId5 ?? "";
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("AddCVMBonuses", "Error: " + ex.Message);
            }
        }
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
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
        public class SizeType
        {
            public string Type { set; get; }
            public double Size { set; get; }
        }
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        private static string GetSimType(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                if (bookedNumber != null)
                {
                    ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && x.BookedNumberID == bookedNumber.ID);

                    if (simDetails != null && simDetails.IsESIM == true)
                        return "esim";
                    else
                        return "Normal";
                }
                return null;
            }
        }
        #endregion

        #region Calling AvaialableNumbers Service and VanityDetails Service
        /// <param name="vanity">represents vanity level (0,1,2,3,4,5)</param>
        /// <param name="count">represents count of numbers should be fetched</param>
        private async Task<AvailableNumbersWithVanityLevelResponse> GetAvailableNumbersByVanityAndNumberOfCards(int vanity, int count)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            response.AvailableNumbers = NumberManagerObj.GetAvailableNumbers(count, vanity.ToString()).OrderByDescending(x => x.VanityLevel).Select(m => new AvailableNumbersWithVanityLevel() { MSISDN = m.phoneNumber, VanityLevel = m.VanityLevel }).ToList();
            return response;
        }

        // calling vanity details for customer
        private VanityDetailsResponse GetVanityDetails(int regId)
        {
            VanityDetailsResponse VanityDetailsResponseForCategory = new VanityDetailsResponse();
            VanityDetailsResponseForCategory.VanityDetailsDataContracts = VanityManager.GetVanityDetails(regId).Select(vanityData => new VanityDetailsData()
            {
                Name = vanityData.Name,
                Price = vanityData.Price,
                Commitment = vanityData.Commitment,
                VanityID = vanityData.VanityID,
                Plans = vanityData.Plans,
                Vanity_Name = vanityData.Vanity_Name,
                Discountprice = vanityData.Discountprice,
                Promotions = vanityData.Promotions,
                DiscountPercentage = vanityData.Discountprice > 0 ? Math.Round((((vanityData.Price - vanityData.Discountprice) * 100) / vanityData.Price), 2) : 0,
                DiscountAmount = vanityData.Discountprice > 0 && vanityData.Price > 0 ? Math.Round((vanityData.Price - vanityData.Discountprice), 2) : 0,
            }).ToList();
            return VanityDetailsResponseForCategory;
        }

        //calculate count of numbers should be fetched for each vanity depend on number of cards
        private async Task<List<AvaiableNumbersWithDetails>> GetAvailableNumbersAndVanityDetailsForCategory(int regId, StoreFrontTreeResponse tree, int numberCardTypeId, VanityDetailsResponse vanityDetails)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = tree.MainCategory.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)))).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Ids = tree.MainCategory.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x).Select(m => m.Id)))).ToList(),
                Vanity = x,
                NumberOfCards = tree.MainCategory.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)))).Count(),
            }).ToList();

            List<AvaiableNumbersWithDetails> details = new List<AvaiableNumbersWithDetails>();
            //// calling GetAvailableNumbers service for each vanity with number of cards
            var tasks = numberOfCardsForEachVanity.Select(async item =>
            {
                var result = await GetNumbers(item, vanityDetails);
                details.Add(result);
            }).ToList();

            //foreach(var number in numberOfCardsForEachVanity)
            //{
            //    var result = await GetNumbers(number, vanityDetails);
            //    details.Add(result);
            //}
            //RepeatDirection:
            //if(Parallel.ForEach(numberOfCardsForEachVanity, item => { details.Add(GetNumbers(item, vanityDetails).Result); }).IsCompleted == false);

            await Task.WhenAll(tasks);
            return details;
        }
        private async Task<List<AvaiableNumbersWithDetails>> GetAvailableNumbersAndVanityDetailsForSubCategory(int regId, GetSubCategoryByIdResponse subResponse, int numberCardTypeId, VanityDetailsResponse vanityDetails)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = subResponse.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Ids = subResponse.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x).Select(m => m.Id)).ToList(),
                Vanity = x,
                NumberOfCards = subResponse.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)).Count(),
            }).ToList();

            List<AvaiableNumbersWithDetails> details = new List<AvaiableNumbersWithDetails>();
            //// calling GetAvailableNumbers service for each vanity with number of cards
            var tasks = numberOfCardsForEachVanity.Select(async item =>
            {
                var result = await GetNumbers(item, vanityDetails);
                details.Add(result);
            }).ToList();

            await Task.WhenAll(tasks);
            return details;
        }
        private async Task<AvaiableNumbersWithDetails> GetNumbers(VanityNumbers item, VanityDetailsResponse vanityDetails)
        {
            AvaiableNumbersWithDetails withDetails = new AvaiableNumbersWithDetails();
            var result = GetAvailableNumbersByVanityAndNumberOfCards(item.Vanity, item.NumberOfCards);
        repeat:
            if (result.IsCompleted == false) goto repeat;

            withDetails.Vanity = item.Vanity;
            int index = 0;
            List<AvaiableNumbersForCards> lst = new List<AvaiableNumbersForCards>();

            foreach (var m in result.Result.AvailableNumbers)
            {
                AvaiableNumbersForCards avaiable = new AvaiableNumbersForCards
                {
                    Number = m.MSISDN,
                    Vanity = m.VanityLevel,
                    CardId = item.Ids[index]
                };
                lst.Add(avaiable); index++;
            }
            withDetails.avaiables = lst;
            withDetails.Details = result.Result.AvailableNumbers.Any(r => r.VanityLevel == item.Vanity) ? vanityDetails : null;

            var dataForExtraDetails = vanityDetails.VanityDetailsDataContracts.Where(x => x.VanityID == item.Vanity).FirstOrDefault();
            //   withDetails.ExtraDetails = GetExtraDetailsForNumber(dataForExtraDetails.VanityID, dataForExtraDetails.Price, dataForExtraDetails.Discountprice);
            withDetails.ExtraDetails = JsonConvert.SerializeObject(vanityDetails.VanityDetailsDataContracts.Where(x => x.VanityID == item.Vanity).FirstOrDefault());

            return withDetails;
        }
        private string GetExtraDetailsForNumber(int vanity, decimal price, decimal discountPrice)
        {
            return JsonConvert.SerializeObject(new ExtraDetails()
            {
                Vanity = vanity,
                OriginalPrice = price,
                DiscountedPrice = discountPrice,// price after discount
                DiscountPercentage = discountPrice > 0 ? (100 * discountPrice) / price : 0,
                DiscountAmount = discountPrice > 0 && price > 0 ? (price - (discountPrice * ((100 * discountPrice) / price))) : 0,
            });
        }

        // Select one number of avaialable list that linked with carddetail
        private string GetNumberByVanity(int vanity, int cardId, List<AvaiableNumbersWithDetails> numbersData)
        {
            string number = String.Empty;
            try
            {
                var numbersWithDetails = numbersData != null && numbersData.Count() > 0 ? numbersData.Where(num => num.Vanity == vanity).FirstOrDefault() : null;
                if (numbersWithDetails != null)
                {
                    AvaiableNumbersForCards numbersForCards = numbersWithDetails.avaiables.Where(x => x.CardId == cardId && x.Vanity == vanity).FirstOrDefault();
                    number = numbersForCards != null ? numbersForCards.Number : string.Empty;
                    // numbersData.Where(x => x.Vanity == vanity).FirstOrDefault().avaiables.Remove(numbersForCards);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Information(ex.Message + ex.StackTrace, "store");
            }
            return number;
        }


        #region GetExtraDetails for each card
        private string GetExtraDetails(int CardTypeId, string planName, int vanity, int productCode, List<GetPreDefinedBundlesByProductCodeV3> predefinedPlanList, List<AvaiableNumbersWithDetails> numbersData)
        {
            string details = null;
            try
            {
                if (CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner || CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner)
                {
                    if (!string.IsNullOrEmpty(planName) && predefinedPlanList != null && predefinedPlanList.Where(x => x.ProductCode == productCode) != null)
                    {
                        details = JsonConvert.SerializeObject(predefinedPlanList.Where(x => x.ProductCode == productCode).FirstOrDefault().PreDefinedBundle.Where(x => x.Name == planName));
                        details = details.Remove(0, 1);
                        details = details.Remove(details.Length - 1, 1);
                    }
                }
                else if (CardTypeId == (int)FriendiCardTypes.NumbersBanner || CardTypeId == (int)VirginCardTypes.NumbersBanner && numbersData != null && numbersData.Count() > 0 && numbersData.Where(van => van.Vanity == vanity) != null && numbersData.Where(van => van.Vanity == vanity).FirstOrDefault() != null)
                {
                    details = numbersData.Where(van => van.Vanity == vanity).FirstOrDefault().ExtraDetails;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Information(ex.Message + ex.StackTrace, "SF.GetExtraDetails");
                return details;
            }
            return details;
        }
        #endregion
        #region parallel invoke
        async Task<(List<GetPreDefinedBundlesByProductCodeV3>, List<AvaiableNumbersWithDetails>)> ParallelInvokeAsync(int RegId, StoreFrontTreeResponse storeFrontTreeResponse, int predefindType, int numberCardTypeId, bool pre, bool num, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {
            var task1 = GetPredefinedPlansListByProductCodesForCategory(RegId, storeFrontTreeResponse, predefindType, (bool)IsEligibleForMviva);
            var task2 = GetAvailableNumbersAndVanityDetailsForCategory(RegId, storeFrontTreeResponse, numberCardTypeId, vanityDetails);

            await Task.WhenAll(task1, task2);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;
            List<AvaiableNumbersWithDetails> numbersData;

            predefinedResult = await task1;
            numbersData = await task2;

            return (predefinedResult, numbersData);
        }
        async Task<(List<GetPreDefinedBundlesByProductCodeV3>, List<AvaiableNumbersWithDetails>)> ParallelInvokeForSubCategoryAsync(int RegId, GetSubCategoryByIdResponse subResponse, int predefindType, int numberCardTypeId, bool pre, bool num, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {
            var task1 = GetPredefinedPlansListByProductCodesForSubCategory(RegId, subResponse, predefindType, (bool)IsEligibleForMviva);
            var task2 = GetAvailableNumbersAndVanityDetailsForSubCategory(RegId, subResponse, numberCardTypeId, vanityDetails);


            await Task.WhenAll(task1);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;
            List<AvaiableNumbersWithDetails> numbersData;

            predefinedResult = await task1;
            numbersData = await task2;

            return (predefinedResult, numbersData);
        }
        async Task<List<GetPreDefinedBundlesByProductCodeV3>> ParallelInvokeForHomePageWebCardsAsync(int RegId, GetWebHomePageCardsResponse homePageCardsResponse, int numberCardTypeId, bool pre, bool num, int predefindType, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {

            var task1 = GetPredefinedPlansListByProductCodesForHomePageCards(RegId, homePageCardsResponse, predefindType, (bool)IsEligibleForMviva);

            await Task.WhenAll(task1);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;

            predefinedResult = task1.Result;

            return (predefinedResult);

        }
        async Task<List<GetPreDefinedBundlesByProductCodeV3>> ParallelInvokeForChangePlanCardsAsync(int RegId, int predefinedTypeId, GetChangePlanCardsResponse getChangePlan, int numberCardTypeId, bool pre, bool num, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {

            var task1 = GetPredefinedPlansListByProductCodesForChangePlansCards(RegId, getChangePlan, predefinedTypeId, (bool)IsEligibleForMviva);

            await Task.WhenAll(task1);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;

            predefinedResult = task1.Result;

            return (predefinedResult);
        }
        async Task<List<GetPreDefinedBundlesByProductCodeV3>> ParallelInvokeForPrepaidPlanCardsAsync(int RegId, int predefinedTypeId, GetPrepaidPlanCardsResponse getPrrpaidPlan, int numberCardTypeId, bool pre, bool num, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {

            var task1 = GetPredefinedPlansListByProductCodesForPrepaidPlansCards(RegId, getPrrpaidPlan, predefinedTypeId, (bool)IsEligibleForMviva);

            await Task.WhenAll(task1);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;

            predefinedResult = task1.Result;

            return (predefinedResult);
        }
        async Task<List<GetPreDefinedBundlesByProductCodeV3>> ParallelInvokeForPostpaidpaidPlanCardsAsync(int RegId, int predefinedTypeId, GetPostpaidPlanCardsResponse getPrrpaidPlan, int numberCardTypeId, bool pre, bool num, VanityDetailsResponse vanityDetails, bool? IsEligibleForMviva = false)
        {

            var task1 = GetPredefinedPlansListByProductCodesForPostpaidPlansCards(RegId, getPrrpaidPlan, predefinedTypeId, (bool)IsEligibleForMviva);

            await Task.WhenAll(task1);

            List<GetPreDefinedBundlesByProductCodeV3> predefinedResult;

            predefinedResult = task1.Result;

            return (predefinedResult);
        }

        #endregion

        #endregion

        #region Check if the user has active account in SelfCare
        private bool CheckCustomerActiveAccountInSelfCare(int regId)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                //Registration customerRegistration = db.Registration.Where(x => x.ID == regId && !string.IsNullOrEmpty(x.Email) && !string.IsNullOrEmpty(x.Password)).FirstOrDefault();
                //if (customerRegistration != null)
                //    result = true;
                Booked_Numbers booked_Number = db.Booked_Numbers.Where(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == 3).FirstNonDefault();
                if (booked_Number != null)
                    result = true;
            }
            return result;
        }
        #endregion

        async Task StartFamilyOnboarding()
        {
            IRestResponse response = null;
            try
            {
                RestClient client = new RestClient(_familyEndpoint);
                RestRequest request = new RestRequest(_familyEndpoint, RestSharp.Method.POST);
                request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                request.AddHeader("Channelid", HttpClientContext.Get("Channelid"));
                request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                response = client.Execute(request);
                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("StartFamilyOnboarding", $"Failed to call the API. Status code: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("StartFamilyOnboarding", $"Status code: {response.StatusCode}, StatusMessage: {response.ErrorMessage}");
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public CategoryListResponse CategoryList(string msisdn, bool IsEligibleForMviva)
        {
            CategoryListResponse response = new CategoryListResponse();

            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            // check brand
            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");
            string process = HttpClientContext.Get("Virgin-Process");
            string customerIDType;

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            isFamily = !string.IsNullOrEmpty(process) && process.ToLower() == _familyProcess.ToLower() ? true : false;
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;

            // calling start family onboarding
            if (_enableStartFamilyOnboardingCall && isFamily && string.IsNullOrEmpty(msisdn))
                StartFamilyOnboarding().GetResult();

            // determine the process to manage the visibiity
            int visibilityType = (int)VisibilityTypesForCards.Onboarding;
            // determine the process
            if (!isFamily && string.IsNullOrEmpty(msisdn))
                visibilityType = (int)VisibilityTypesForCards.Onboarding;
            else if (!isFamily && !string.IsNullOrEmpty(msisdn))
                visibilityType = (int)VisibilityTypesForCards.LoggedInUsers;
            else if (isFamily && string.IsNullOrEmpty(msisdn))
                visibilityType = (int)VisibilityTypesForCards.FamilyOnboarding;
            else if (string.IsNullOrEmpty(msisdn))
                visibilityType = (int)VisibilityTypesForCards.LoggedInUsers;


            using (WSCEntities db = new WSCEntities())
            {
                // check if the current user has an account in SelfCare
                bool isCustomerHasActiveAccount = CheckCustomerActiveAccountInSelfCare(RegId);

                var customerEligibilityId = db.Registration.Where(x => x.ID == RegId).FirstOrDefault().CustomerEligibililtyID;
                var customerEligibility = db.CustomerEligibililty.Where(x => x.ID == customerEligibilityId).FirstOrDefault();

                customerIDType = isCustomerHasActiveAccount ? customerEligibility?.IDType : "";
                customerIDType = string.IsNullOrEmpty(customerIDType) ? string.Empty : customerIDType;

                // determine the product codes depend on the process
                if (isFamily)
                {
                    CustomerAgeRange dummyChild = db.CustomerAgeRange.Where(x => x.MainRegId == RegId && x.TagName == _customerTagName).OrderByDescending(x => x.CreationDate).FirstOrDefault();
                    if (dummyChild != null) isFamily = false;
                    else
                    {// means he created an account
                        CustomerAgeRange customerAge = db.CustomerAgeRange.Where(x => x.MainRegId == RegId).OrderByDescending(x => x.CreationDate).FirstOrDefault();

                        // same account
                        if (customerAge != null && customerAge.SubRegId == RegId)
                            isFamily = false;
                        else
                            isFamily = true;
                    }
                }
                int newCode = 0;
                bool isChangePlanProcess = false;
                List<Booked_Numbers> bookedNum = null;
                if (string.IsNullOrEmpty(msisdn) && !isFamily) // normal onboarding
                {
                    isChangePlanProcess = false;
                }
                else if (string.IsNullOrEmpty(msisdn) && isFamily) // family onboarding
                {
                    isChangePlanProcess = false;
                }
                else if (!string.IsNullOrEmpty(msisdn)) // change plan for parent
                {
                    // allow change plan for prepaid and postpaid
                    bookedNum = db.Booked_Numbers.Where(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
                    if (bookedNum != null && bookedNum.Count() > 0)
                        newCode = Convert.ToInt16(bookedNum.FirstNonDefault().ProductCode);
                }
                string productCodeList = string.Empty;
                if (newCode > 0)
                    productCodeList = GetEligibleProductCodeList(newCode, channel);
                else
                    productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);

                // calling StoreFront to get the tree content
                List<DataContract.MainCategory> mainList = new List<DataContract.MainCategory>();
                StoreFrontTreeResponse storeFrontTreeResponse = new StoreFrontTreeResponse();
                using (var client = new StoreFrontServicesClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                        storeFrontTreeResponse = client.GetStoreFrontTree(brandId, productCodeList, visibilityType, customerIDType, !isCustomerHasActiveAccount);
                        if (storeFrontTreeResponse.Response.Code == -811)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                            return response;
                        }
                    }
                }
                if (!storeFrontTreeResponse.Response.IsSuccess)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return response;
                }

            //int userProductCode = 0;
            //bool isChangePlanFlow = false;

            //if (isFamily || _allowToChangeProductCode) goto StartMapping;
            //List<Booked_Numbers> booked = null;
            //if (string.IsNullOrEmpty(msisdn)) // normal onboarding
            //    booked = db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
            //else if (!string.IsNullOrEmpty(msisdn)) // change plan for child
            //    booked = db.Booked_Numbers.Where(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
            //else if (string.IsNullOrEmpty(msisdn)) // change plan for parent
            //{
            //    // allow change plan for prepaid and postpaid
            //    booked = db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
            //    if (booked != null && booked.Count() > 0)
            //        userProductCode = Convert.ToInt16(booked.FirstNonDefault().ProductCode);
            //}

            //if (booked != null && booked.Count() > 0)
            //    userProductCode = Convert.ToInt16(booked.FirstOrDefault().ProductCode);

            //if (userProductCode > 0)
            //{
            //    isChangePlanFlow = true;
            //    var idToBeDeleted = storeFrontTreeResponse.MainCategory.Where(x => x.DisplayInChangePlan).SelectMany(x => x.SubCategoryList).SelectMany(x => x.Cards).SelectMany(v => v.CardList).Where(u => u.ProductCode > 0 && u.ProductCode != userProductCode).Select(q => q.Id).ToList();
            //    if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
            //    {
            //        foreach (var cards in storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList).SelectMany(x => x.Cards))
            //        {
            //            cards.CardList = cards.CardList.Where(card => !idToBeDeleted.Contains(card.Id)).ToArray();
            //        }
            //        foreach (var sub in storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList))
            //        {
            //            sub.Cards = sub.Cards.Where(card => card.CardList.Count() != 0).ToArray();
            //        }
            //        foreach (var main in storeFrontTreeResponse.MainCategory)
            //        {
            //            main.SubCategoryList = main.SubCategoryList.Where(x => x.Cards.Count() != 0).ToArray();
            //        }
            //    }
            //}


            //      }
            StartMapping:
                //if (!isChangePlanFlow)
                //{
                //    var idToBeDeleted = storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList).SelectMany(x => x.Cards).SelectMany(v => v.CardList).Where(u => u.ProductCode > 0 && !productCodeList.Contains(u.ProductCode)).Select(q => q.Id).ToList();
                //    if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
                //    {
                //        foreach (var cards in storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList).SelectMany(x => x.Cards))
                //        {
                //            cards.CardList = cards.CardList.Where(card => !idToBeDeleted.Contains(card.Id)).ToArray();
                //        }
                //        foreach (var sub in storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList))
                //        {
                //            sub.Cards = sub.Cards.Where(card => card.CardList.Count() != 0).ToArray();
                //        }
                //        foreach (var main in storeFrontTreeResponse.MainCategory)
                //        {
                //            main.SubCategoryList = main.SubCategoryList.Where(x => x.Cards.Count() != 0).ToArray();
                //        }
                //    }
                //}
                int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
                int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

                bool isTreeHasNumberCard = (storeFrontTreeResponse.MainCategory.Any(x => x.SubCategoryList.Any(y => y.Cards.Any(d => d.CardList.Any(v => v.CardTypeId == numberCardTypeId)))));
                bool isTreeHasPlanCard = storeFrontTreeResponse.MainCategory.Any(x => x.SubCategoryList.Any(y => y.Cards.Any(d => d.CardList.Any(v => v.CardTypeId == preCardTypeId))));

                VanityDetailsResponse detailsResponse = new VanityDetailsResponse();
                if (isTreeHasNumberCard)
                    detailsResponse = GetVanityDetails(RegId);

                var result = ParallelInvokeAsync(RegId, storeFrontTreeResponse, preCardTypeId, numberCardTypeId, isTreeHasPlanCard, isTreeHasNumberCard, detailsResponse, IsEligibleForMviva);
                var data = JsonConvert.SerializeObject(storeFrontTreeResponse.MainCategory);
                response.MainCategoryList = JsonConvert.DeserializeObject<List<MainCategory>>(data);

                var treeCardDetails = storeFrontTreeResponse.MainCategory.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards).SelectMany(v => v.CardList));

                response.MainCategoryList.SelectMany(x => x.SubCategoryList.Where(v => v.Cards.Any(c => c.CardList.Any(q => q.Type == FriendiCardTypes.NumbersBanner.ToString())))).ForEach(y => y.Vanity = treeCardDetails.Where(n => y.Cards.SelectMany(e => e.CardList).Any(l => l.Id == n.Id)).FirstOrDefault().Vanity);


                foreach (var detail in treeCardDetails)
                {
                    if (detail.CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner || detail.CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner)
                    {
                        response.MainCategoryList.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards).SelectMany(b => b.CardList)).Where(p => p.Id == detail.Id).ForEach(q => q.ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result.Item1, result.Result.Item2));
                    }
                    if (detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner)
                    {
                        //response.MainCategoryList.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards).SelectMany(b => b.CardList)).Where(p => p.Id == detail.Id).FirstOrDefault().ExtraDetails = JsonConvert.SerializeObject(detailsResponse.VanityDetailsDataContracts.Where(x => x.VanityID == detail.Vanity).FirstOrDefault());

                        response.MainCategoryList.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards).SelectMany(b => b.CardList)).Where(p => p.Id == detail.Id).FirstOrDefault().ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result.Item1, result.Result.Item2);
                        response.MainCategoryList.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards).SelectMany(b => b.CardList)).Where(p => p.Id == detail.Id).FirstOrDefault().Number = GetNumberByVanity(detail.Vanity, detail.Id, result.Result.Item2);
                    }
                }
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// /
        /// </summary>
        public HomePageCardsResponse HomePageCards(bool IsEligibleForMviva)
        {
            HomePageCardsResponse response = new HomePageCardsResponse();

            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;

            GetWebHomePageCardsResponse cardsResponse = new GetWebHomePageCardsResponse();
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    cardsResponse = client.GetWebHomePageCards(brandId);
                    if (cardsResponse.Response.Code == -811)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                        return response;
                    }
                }
            }
            if (!cardsResponse.Response.IsSuccess)
            {
                response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return response;
            }
            if (cardsResponse.Cards.Count() == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
            bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

            VanityDetailsResponse detailsResponse = new VanityDetailsResponse();
            if (isThereNumberCard)
                detailsResponse = GetVanityDetails(RegId);

            var result = ParallelInvokeForHomePageWebCardsAsync(RegId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, preCardTypeId, detailsResponse);

            return new HomePageCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                HomePageCards = cardsResponse.Cards.Select(card => new DataContract.Card()
                {
                    Order = card.Order,
                    Shape = card.Shape,
                    CardList = card.CardList.Select(detail => new CardDetails()
                    {
                        Id = detail.Id,
                        CTA = detail.CTA,
                        Description1 = detail.Description1,
                        Description2 = detail.Description2,
                        ImageKey = detail.ImageKey,
                        BannerBackgroundColor = detail.BannerBackgroundColor,
                        ImageSize = detail.ImageSize,
                        PlanName = detail.PlanName,
                        eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                        ProductCode = detail.ProductCode,
                        Title = detail.Title,
                        PlanType = detail.PlanType,
                        //  Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity, detail.Id, result.Result.Item2) : null,
                        Order = detail.Order,
                        WebImage = detail.WebImage,
                        Type = detail.CardType,
                        SimType = GetSimType(RegId),
                        Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                        DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                        ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result, null),
                    }).ToList()
                }).ToList()
            };

        }
        /// <summary>
        /// will call only by app for now, but will swprnd on channel and brand
        /// </summary>
        /// <returns></returns>
        public ChangePlanCardsResponse ChangePlanCards(string msisdn, bool IsEligibleForMviva)
        {
            ChangePlanCardsResponse response = new ChangePlanCardsResponse();

            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;

            int code = 0;
            using (WSCEntities db = new WSCEntities())
            {
                // allow change plan for prepaid and postpaid
                var booked = db.Booked_Numbers.Where(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
                if (booked != null && booked.Count() > 0)
                    code = Convert.ToInt16(booked.FirstNonDefault().ProductCode);

                string productCodeList = string.Empty;
                if (code > 0)
                    productCodeList = GetEligibleProductCodeList(code, channel);

                GetChangePlanCardsResponse cardsResponse = new GetChangePlanCardsResponse();
                // calling StoreFront to get tree
                using (var client = new StoreFrontServicesClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                        cardsResponse = client.GetChangePlanCards(brandId);
                        if (cardsResponse.Response.Code == -811)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                            return response;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(productCodeList))
                {
                    var idToBeDeleted = cardsResponse.Cards.SelectMany(v => v.CardList).Where(a => a.ProductCode > 0 && a.ProductCode != code).Select(x => x.CardId).ToList();
                    if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
                    {
                        foreach (var card in cardsResponse.Cards)
                        {
                            card.CardList = card.CardList.Where(element => !idToBeDeleted.Contains(element.CardId)).ToArray();
                        }
                        cardsResponse.Cards = cardsResponse.Cards.Where(x => x.CardList.Count() > 0).ToArray();
                    }
                }

                if (cardsResponse.Cards == null || (cardsResponse.Cards != null && cardsResponse.Cards.Count() == 0))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }

                int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
                int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

                bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
                bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

                VanityDetailsResponse detailsResponse = new VanityDetailsResponse();
                if (isThereNumberCard)
                    detailsResponse = GetVanityDetails(RegId);

                var result = ParallelInvokeForChangePlanCardsAsync(RegId, preCardTypeId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, detailsResponse, IsEligibleForMviva);

                return new ChangePlanCardsResponse()
                {
                    Response = (new ValidationMsg())[ResponseCode.Success].Result,
                    Cards = cardsResponse.Cards.OrderBy(x => x.Order).Select(card => new DataContract.Card()
                    {
                        Shape = card.Shape,
                        Order = card.Order,
                        CardList = card.CardList.OrderBy(x => x.Order).Select(detail => new CardDetails()
                        {
                            Id = detail.Id,
                            CTA = detail.CTA,
                            Description1 = detail.Description1,
                            Description2 = detail.Description2,
                            ImageKey = detail.ImageKey,
                            BannerBackgroundColor = detail.BannerBackgroundColor,
                            ImageSize = detail.ImageSize,
                            PlanName = detail.PlanName,
                            eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                            ProductCode = detail.ProductCode,
                            Title = detail.Title,
                            PlanType = detail.PlanType,
                            //Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity, detail.Id, result.Result.Item2) : null,
                            Order = detail.Order,
                            WebImage = detail.WebImage,
                            Type = detail.CardType,
                            SimType = GetSimType(RegId),
                            Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                            DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                            ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result, null),
                        }).ToList()
                    }).ToList()
                };
            }
        }
        private string GetEligibleProductCodeList(bool isFamily, int regId, string brand)
        {

            List<int> list = new List<int>();
            string SimType = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                var eSim = db.ESimDetails.FirstOrDefault(x => x.RegID == regId);
                if (eSim != null && Convert.ToInt32(eSim.IsValid) == 1)
                {
                    SimType = (Convert.ToInt32(eSim.IsESIM) == 1) ? "esim" : "sim";
                }
                else
                {
                    SimType = null;
                }
                List<string> attributes = isFamily ? _familyAttributes.ToStringList() : _regularAttributes.ToStringList();
                foreach (var attribute in attributes)
                {
                    Core.ExternalProductAPIs.CustomerParameters Customer = new Core.ExternalProductAPIs.CustomerParameters();
                    Customer.ExtraData = new Dictionary<string, string>();
                    Customer.ExtraData.Add("Process", attribute);
                    Customer.ExtraData.Add("SimType", SimType);
                    Customer.ExtraData.Add("Brand", brand);

                    using (POPlanServices client = new POPlanServices())
                    {
                        list.AddRange(client.SelectProducts(Customer).Select(x => x.ProductCode).ToList());

                    }
                }
            }
            return String.Join(",", list);
        }
        // allow changing between postpaid and pre paid
        private string GetEligibleProductCodeList(int productCode, string channel)
        {
            string result = String.Empty;
            EligibleProductCodesResponse eligibleProductCodesResponse = new EligibleProductCodesResponse();

            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    eligibleProductCodesResponse = client.EligibleProductCodes(productCode);
                    result = eligibleProductCodesResponse.Codes.ToString();
                }
            }
            return result;
        }
        public DataContract.GetSubCategoryByIdResponse GetSubCategoryById(int id, string msisdn, bool IsEligibleForMviva)
        {
            DataContract.GetSubCategoryByIdResponse response = new DataContract.GetSubCategoryByIdResponse();

            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");
            string process = HttpClientContext.Get("Virgin-Process");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            isFamily = process != null && process.ToLower() == _familyProcess ? true : false;

            using (WSCEntities db = new WSCEntities())
            {
                // determine the process to cintrol the visibiity
                int visibilityType = (int)VisibilityTypesForCards.Onboarding;
                // determine the process
                if (!isFamily && string.IsNullOrEmpty(msisdn))
                    visibilityType = (int)VisibilityTypesForCards.Onboarding;
                else if (isFamily)
                    visibilityType = (int)VisibilityTypesForCards.FamilyOnboarding;
                else if (!string.IsNullOrEmpty(msisdn) && !isFamily)
                    visibilityType = (int)VisibilityTypesForCards.LoggedInUsers;

                if (isFamily)
                {
                    CustomerAgeRange dummyChild = db.CustomerAgeRange.Where(x => x.MainRegId == RegId && x.TagName == _customerTagName).OrderByDescending(x => x.CreationDate).FirstOrDefault();
                    if (dummyChild != null) isFamily = false;
                    else
                    {// means he created an account
                        CustomerAgeRange customerAge = db.CustomerAgeRange.Where(x => x.MainRegId == RegId).OrderByDescending(x => x.CreationDate).FirstOrDefault();

                        // same account
                        if (customerAge != null && customerAge.SubRegId == RegId)
                            isFamily = false;
                        else
                            isFamily = true;
                    }
                }
                int newCode = 0;
                bool isChangePlanProcess = false;
                List<Booked_Numbers> bookedNum = null;
                if (string.IsNullOrEmpty(msisdn) && !isFamily) // normal onboarding
                    isChangePlanProcess = false;
                else if (string.IsNullOrEmpty(msisdn) && isFamily) // family onboarding
                    isChangePlanProcess = false;
                else if (!string.IsNullOrEmpty(msisdn)) // change plan for parent
                {
                    // allow change plan for prepaid and postpaid
                    bookedNum = db.Booked_Numbers.Where(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1).ToList();
                    if (bookedNum != null && bookedNum.Count() > 0)
                        newCode = Convert.ToInt16(bookedNum.FirstNonDefault().ProductCode);
                }
                string productCodeList = string.Empty;
                if (newCode > 0)
                    productCodeList = GetEligibleProductCodeList(newCode, channel);
                else
                    productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);


                //bool isChangePlanFlow = false;
                //string productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);
                API.StoreFrontReference.GetSubCategoryByIdResponse subResponse = new API.StoreFrontReference.GetSubCategoryByIdResponse();
                // calling StoreFront to get tree
                using (var client = new StoreFrontServicesClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                        subResponse = client.GetSubCategoryById(id, productCodeList, visibilityType);
                        if (subResponse.Response.Code == -811)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                            return response;
                        }
                    }
                }
            //if (!isFamily && !_allowToChangeProductCode)
            //{
            //    int userProductCode = 0;

            //        if (isFamily) goto StartMapping;
            //        Booked_Numbers booked = null;
            //        if (string.IsNullOrEmpty(msisdn)) // normal onboarding
            //            booked = db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault();
            //        else if (!string.IsNullOrEmpty(msisdn)) // change plan for child
            //            booked = db.Booked_Numbers.Where(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault();
            //        else if (string.IsNullOrEmpty(msisdn)) // change plan for parent
            //            booked = db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault();
            //        if (booked != null)
            //            userProductCode = Convert.ToInt16(booked.ProductCode);
            //        //if (userProductCode > 0)
            //        //{
            //        //    isChangePlanFlow = true;
            //        //    var idToBeDeleted = subResponse.Cards.SelectMany(v => v.CardList).Where(a => a.ProductCode > 0 && a.ProductCode != userProductCode).Select(q => q.Id).ToList();
            //        //    if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
            //        //    {
            //        //        foreach (var cards in subResponse.Cards)
            //        //        {
            //        //            cards.CardList = cards.CardList.Where(card => !idToBeDeleted.Contains(card.Id)).ToArray();
            //        //        }
            //        //        subResponse.Cards = subResponse.Cards.Where(x => x.CardList.Count() > 0).ToArray();
            //        //    }
            //        //}
            //}
            StartMapping:
                //if (!isChangePlanFlow)
                //{
                //    var idToBeDeleted = subResponse.Cards.SelectMany(v => v.CardList).Where(a => a.ProductCode > 0 && !productCodeList.Contains(a.ProductCode)).Select(q => q.Id).ToList();
                //    if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
                //    {
                //        foreach (var cards in subResponse.Cards)
                //        {
                //            cards.CardList = cards.CardList.Where(card => !idToBeDeleted.Contains(card.Id)).ToArray();
                //        }
                //        subResponse.Cards = subResponse.Cards.Where(x => x.CardList.Count() > 0).ToArray();
                //    }
                //}
                int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
                int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

                bool isThereNumberCard = subResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
                bool isTherePredefinedCard = subResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

                int? vanity = null;
                VanityDetailsResponse detailsResponse = new VanityDetailsResponse();
                if (isThereNumberCard)
                    detailsResponse = GetVanityDetails(RegId);

                var result = ParallelInvokeForSubCategoryAsync(RegId, subResponse, preCardTypeId, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, detailsResponse, IsEligibleForMviva);
                var data = JsonConvert.SerializeObject(subResponse);
                response = JsonConvert.DeserializeObject<DataContract.GetSubCategoryByIdResponse>(data);

                var treeCardDetails = subResponse.Cards.SelectMany(x => x.CardList);

                foreach (var detail in treeCardDetails)
                {
                    if (detail.CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner || detail.CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner)
                    {
                        response.Cards.SelectMany(b => b.CardList).Where(p => p.Id == detail.Id).ForEach(q => q.ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result.Item1, result.Result.Item2));
                    }
                    if (detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner)
                    {
                        vanity = detail.Vanity;
                        response.Cards.SelectMany(x => x.CardList).Where(p => p.Id == detail.Id).FirstOrDefault().ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result.Item1, result.Result.Item2);
                        response.Cards.SelectMany(x => x.CardList).Where(p => p.Id == detail.Id).FirstOrDefault().Number = GetNumberByVanity(detail.Vanity, detail.Id, result.Result.Item2);
                    }
                }
                response.Vanity = vanity;
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return response;
        }

        public PrepaidPlansExplorerResponse PrepaidPlanCards(bool IsEligibleForMviva)
        {
            PrepaidPlansExplorerResponse response = new PrepaidPlansExplorerResponse();

            int RegId = -1;
            bool isFamily = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");
            string process = HttpClientContext.Get("Virgin-Process");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            isFamily = !string.IsNullOrEmpty(process) && process.ToLower() == _familyProcess.ToLower() ? true : false;

            string productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);

            GetPrepaidPlanCardsResponse cardsResponse = new GetPrepaidPlanCardsResponse();
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    cardsResponse = client.GetPrepaidPlans(brandId, productCodeList);
                    if (cardsResponse.Response.Code == -811)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                        return response;
                    }
                }
            }
            if (cardsResponse.Cards == null || (cardsResponse.Cards != null && cardsResponse.Cards.Count() == 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }

            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
            bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

            //if (isTherePredefinedCard)
            //{
            //   string productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);
            //    //var idToBeDeleted = cardsResponse.Cards.SelectMany(v => v.CardList).Where(u => u.ProductCode > 0 && !productCodeList.Contains(u.ProductCode)).Select(q => q.ProductCode).ToList();
            //    //if (idToBeDeleted != null && idToBeDeleted.Count() > 0)
            //    //{
            //    //    foreach (var cards in cardsResponse.Cards)
            //    //    {
            //    //        cards.CardList = cards.CardList.Where(card => !idToBeDeleted.Contains(card.ProductCode)).ToArray();
            //    //    }
            //    //    cardsResponse.Cards = cardsResponse.Cards.Where(x => x.CardList.Count() > 0).ToArray();
            //    //}
            //}
            var result = ParallelInvokeForPrepaidPlanCardsAsync(RegId, preCardTypeId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, null, IsEligibleForMviva);

            return new PrepaidPlansExplorerResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                Cards = cardsResponse.Cards.OrderBy(x => x.Order).Select(card => new DataContract.Card()
                {
                    Shape = card.Shape,
                    Order = card.Order,
                    CardList = card.CardList.OrderBy(x => x.Order).Select(detail => new CardDetails()
                    {
                        Id = detail.Id,
                        CTA = detail.CTA,
                        Description1 = detail.Description1,
                        Description2 = detail.Description2,
                        ImageKey = detail.ImageKey,
                        BannerBackgroundColor = detail.BannerBackgroundColor,
                        ImageSize = detail.ImageSize,
                        PlanName = detail.PlanName,
                        eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                        ProductCode = detail.ProductCode,
                        Title = detail.Title,
                        PlanType = detail.PlanType,
                        Order = detail.Order,
                        WebImage = detail.WebImage,
                        Type = detail.CardType,
                        SimType = GetSimType(RegId),
                        Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                        DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                        ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result, null),
                    }).ToList()
                }).ToList()
            };
        }


        public PostpaidPlansExplorerResponse PostpaidPlanCards(bool IsEligibleForMviva)
        {
            PostpaidPlansExplorerResponse response = new PostpaidPlansExplorerResponse();

            int RegId = -1;
            bool isFamily = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            string channel = HttpClientContext.Get("ChannelID");
            string process = HttpClientContext.Get("Virgin-Process");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            isFamily = !string.IsNullOrEmpty(process) && process.ToLower() == _familyProcess.ToLower() ? true : false;

            string productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);

            GetPostpaidPlanCardsResponse cardsResponse = new GetPostpaidPlanCardsResponse();
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    cardsResponse = client.GetPostpaidPlans(brandId, productCodeList);
                    if (cardsResponse.Response.Code == -811)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                        return response;
                    }
                }
            }
            if (cardsResponse.Cards == null || (cardsResponse.Cards != null && cardsResponse.Cards.Count() == 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }

            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
            bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

            var result = ParallelInvokeForPostpaidpaidPlanCardsAsync(RegId, preCardTypeId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, null, IsEligibleForMviva);

            return new PostpaidPlansExplorerResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                Cards = cardsResponse.Cards.OrderBy(x => x.Order).Select(card => new DataContract.Card()
                {
                    Shape = card.Shape,
                    Order = card.Order,
                    CardList = card.CardList.OrderBy(x => x.Order).Select(detail => new CardDetails()
                    {
                        Id = detail.Id,
                        CTA = detail.CTA,
                        Description1 = detail.Description1,
                        Description2 = detail.Description2,
                        ImageKey = detail.ImageKey,
                        BannerBackgroundColor = detail.BannerBackgroundColor,
                        ImageSize = detail.ImageSize,
                        PlanName = detail.PlanName,
                        eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                        ProductCode = detail.ProductCode,
                        Title = detail.Title,
                        PlanType = detail.PlanType,
                        Order = detail.Order,
                        WebImage = detail.WebImage,
                        Type = detail.CardType,
                        SimType = GetSimType(RegId),
                        Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                        DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                        ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode, result.Result, null),
                    }).ToList()
                }).ToList()
            };
        }


        public BannersResponse GetBannersList()
        {
            BannersResponse response = new BannersResponse();

            GetBannersResponse bannersResponse = new GetBannersResponse();
            string channel = HttpClientContext.Get("ChannelID");
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    bannersResponse = client.GetBannersList();
                    if (bannersResponse.Response.Code == -811)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                        return response;
                    }
                }
            }

            response = new BannersResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                BannerList = bannersResponse.BannerList.Select(x => new DataContract.BannerDTO()
                {
                    UID = x.UID,
                    Action = x.Action,
                    Extras = GetBannerDetails(x.Extras)
                }).ToList()
            };
            return response;
        }

        public DataContract.BannerDetailsDTO GetBannerDetails(LP.WSC.Micro.StoreFront.API.StoreFrontReference.BannerDetailsDTO extras)
        {
            DataContract.BannerDetailsDTO data = new DataContract.BannerDetailsDTO();
            data.ValidTill = extras.ValidTill;
            data.CampaignId = extras.CampaignId;
            data.HighlightColor = extras.HighlightColor;
            data.ReferralBonus = extras.ReferralBonus;
            data.Limit = extras.Limit;
            data.TermsUrl = extras.TermsUrl;
            data.Category = extras.Category;
            data.Tag = extras.Tag;
            data.AvailableFrom = extras.AvailableFrom;

            return data;
        }           

        public static string GetHeaderValue(string key)
        {
            if (HttpContext.Current != null)
            {
                string headerValue = (HttpContext.Current.Items[key] != null ? HttpContext.Current.Items[key] : "").ToString();
                if (headerValue == null || headerValue == "")
                    headerValue = (HttpContext.Current.Request.Headers[key] != null ? HttpContext.Current.Request.Headers[key] : "").ToString();
                return headerValue;
            }
            else
                return "";
        }      

        public BrowsePlansResponse GetBrowsePlanList()
        {
            BrowsePlansResponse response = new BrowsePlansResponse();

            GetBrowsePlansResponse browsePlansResponse = new GetBrowsePlansResponse();
            string channel = HttpClientContext.Get("ChannelID");
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    browsePlansResponse = client.GetBrowsePlansList();
                    if (browsePlansResponse.Response.Code == -811)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                        return response;
                    }
                }
            }

            response = new BrowsePlansResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                BrowsePlanList = browsePlansResponse.BrowsePlanList.Select(x => new DataContract.PlanData()
                {                   
                    ProductCode = int.Parse(x.ProductCode),
                    PlanCardPrice = x.Price
                }).ToList()
            };
            return response;
        }

        private GetPopularPlansResponse GetPopularPlansConfig()
        {
            GetPopularPlansResponse configResponse = new GetPopularPlansResponse();
            string channel = HttpClientContext.Get("ChannelID");
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    configResponse = client.GetPopularPlansList();                   
                }
            }
            return configResponse;
        }

        public PopularPlansResponse GetPopularPlans(string MSISDN)
        {
            PopularPlans bundles = new PopularPlans();
            PopularPlansResponse response = new PopularPlansResponse();

            GetPopularPlansResponse configResponse = GetPopularPlansConfig();


            if (configResponse.Response.Code == -811)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }

            int RegId = -1;
            bool isFamily = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            string brand = GetHeaderValue("Virgin-Brand");            
            string process = GetHeaderValue("Virgin-Process");

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            isFamily = !string.IsNullOrEmpty(process) && process.ToLower() == _familyProcess.ToLower() ? true : false;

            string productCodeList = GetEligibleProductCodeList(isFamily, RegId, brand);
            
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            bundles = GetPreDefinedBundlesByProductCode(productCodeList, RegId, MSISDN, out responseCode);
            response = GetPopularPlansResponse(bundles, configResponse);

            if (responseCode == "-1")
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (response != null && responseCode == "000")
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return response;
        }

        private PopularPlansResponse GetPopularPlansResponse(PopularPlans bundles, GetPopularPlansResponse configResponse)
        {
            PopularPlansResponse response = new PopularPlansResponse();
            List<PreDefinedBundleV4> preDefinedBundleList = new List<PreDefinedBundleV4>();
                       
            // For each configured plan, match with predefined bundles
            foreach (var configuredPopularPlan in configResponse.PopularPlanList)
            {
                var matchingBundles = bundles.PreDefinedBundle
                    .Where(b =>
                        b.ProductCode == int.Parse(configuredPopularPlan.ProductCode) &&
                        b.PlanCode == configuredPopularPlan.PlanCode &&
                        b.ID == configuredPopularPlan.BundleId
                    )
                    .Select(b => new PreDefinedBundleV4
                    { 
                    DiscountedPrice = b.DiscountedPrice,
                    DiscountedPriceVATExc = b.DiscountedPriceVATExc,
                    DiscountedPriceVATIncl = b.DiscountedPriceVATIncl,
                    DiscountPercentage = b.DiscountPercentage,
                    DiscountValue = b.DiscountValue,
                    ID = b.ID,
                    IsPopular = b.IsPopular,
                    MonthlyDiscountedPrice = b.MonthlyDiscountedPrice,
                    MonthlyDiscountedPriceVATIncl = b.MonthlyDiscountedPriceVATIncl,
                    MonthlyNetCost = b.MonthlyNetCost,
                    Name = b.Name,
                    OriginalPrice = b.OriginalPrice,
                    OriginalPriceVATExc = b.OriginalPriceVATExc,
                    OriginalPriceVATIncl = b.OriginalPriceVATIncl,
                    PackTag = configuredPopularPlan.PackTag,
                    PaymentFrequency = b.PaymentFrequency,
                    Plan = b.Plan
                            .Where(p => configuredPopularPlan.Plans
                                .Any(cp => cp.PlanID == p.PlanID))
                            .ToList(),
                    PlanCardDiscountedPrice = b.PlanCardDiscountedPrice,
                    PlanCardPrice = b.PlanCardPrice,
                    PlanCode = b.PlanCode,
                    ProductCode = b.ProductCode,
                    Promotions = b.Promotions,
                    simType = b.simType,
                    VATPercentage = b.VATPercentage
                    })
                    .ToList();


                preDefinedBundleList.AddRange(matchingBundles);
            }

            response.PreDefinedBundle = preDefinedBundleList;
            return response;
        }

        public PopularPlans GetPreDefinedBundlesByProductCode(string productCodes, int regId, string MSISDN, out string responseCode)
        {
            string responseCode1 = "000";
            PopularPlans response = new PopularPlans();
            List<PreDefinedBundleV4> list = new List<PreDefinedBundleV4>();

            foreach (var item in productCodes.Split(','))
            {
                list.AddRange(GetPreDefinedBundlesByProductCode(int.Parse(item), regId, MSISDN, out responseCode1));
            }
            responseCode = responseCode1;
            response.PreDefinedBundle = list;
            return response;
        }

        public List<PreDefinedBundleV4> GetPreDefinedBundlesByProductCode(int productCode, int regId, string MSISDN, out string responseCode1)
        {
            Booked_Numbers NumberDetails = null;
            int Channel = 1;
            responseCode1 = "000";
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService = null;
            List<PreDefinedBundleV4> getPreDefinedBundlesResponse = new List<PreDefinedBundleV4>();
            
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
                        Channel = 4;
                    }
                    else
                    {
                        Channel = 1;
                    }

                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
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
                        CustomerAgeRange PendingNumberDetails = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regId);
                        if (PendingNumberDetails == null || NumberDetails != null)
                        {
                            List<CustomersOffers> ApplayedOffer = null;
                            List<PromoForLater> BTLPromotion = null;
                            if (NumberDetails != null)
                            {
                                List<PromotionRequest> Promotions = new List<PromotionRequest>();
                                Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                                ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && x.BookedNumberID == NumberDetails.ID);
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == NumberDetails.ID).ToList();
                                BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == NumberDetails.ID && x.IsReserved == true).ToList();
                                if ((ApplayedOffer != null && ApplayedOffer.Count > 0))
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
                                if (ApplayedOffer != null && ApplayedOffer.Count > 0)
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
                                        ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == null).ToList();
                                        simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingNumberDetails.MainRegId && x.IsValid == true && x.BookedNumberID == null);
                                        BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == null).ToList();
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

                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions /*Promotion = new PromotionRequest { PromotionId = OfferDetails.PromotionId, PluginCode = OfferDetails.PluginCode, PromotionDetails = _PromotionDetails }*/ }, out resultCode);
                                responseCode1 = resultCode.ErrorCode;
                            }
                            else
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotion = null }, out resultCode);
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
                                PlanID = (int)plan.Id,
                                ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType),
                                Validity = plan.DurationInDays,
                                SocialChannels = ConvertSocialChannels(plan.SocialChannels)
                            });
                        }

                        Promotion = new List<PackagePromotion>();

                        if (service.PlanPrice.Promotions != null && service.PlanPrice.Promotions.Count > 0)
                        {

                            service.PlanPrice.Promotions.ForEach(p =>
                            {
                                if (p.PromotionDTO != null)
                                {
                                    Promotion.Add(new PackagePromotion()
                                    {
                                        Type = p.PromotionDTO?.Type,
                                        Value = p.PromotionDTO?.Value == null ? null : p.PromotionDTO.Value.Replace("_", "-"),
                                        PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                        IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                        Validity = Convert.ToInt16(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value),
                                        ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0
                                    });
                                }
                                else if (p.PluginCode != null && p.PluginCode.ToLower().Contains("merchant"))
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
                            }

                            if (Promotion.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                            {
                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                if (_offersDetail != null)
                                    Promotion.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                            }
                        }

                        getPreDefinedBundlesResponse.Add(
                        new PreDefinedBundleV4()
                        {
                            IsPopular = service.IsPopular,
                            //DiscountedPrice = service.PlanPrice.NetCost,
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            //Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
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
                            ProductCode = productCode
                        });
                    }                    
                }

                return getPreDefinedBundlesResponse;
            }
        }

        private List<SocialChannels> ConvertSocialChannels(List<LP.WSC.Core.POPlanServices.SocialChannel> socialChannels)
        {
            List<SocialChannels> list = new List<SocialChannels>();
            foreach (var sc in socialChannels) 
            {
                SocialChannels item = new SocialChannels();
                item.Code = sc.Code;
                item.IsLimited = sc.IsLimited;

                list.Add(item);
            }
            return list;
        }
    }
}
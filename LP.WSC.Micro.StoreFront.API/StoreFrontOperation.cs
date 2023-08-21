using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.StoreFront.API.StoreFrontReference;
using LP.WSC.Micro.StoreFront.DataContract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using System.Threading.Tasks;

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
        #endregion

        // 1- Getting vanity details for current customer by RegID if StoreFrontTree contains any number card
        // 2- Getting PredefinedPlans for each product if StoreFrontTree contains any predefined card
        // 3- Calling GetAvailableNumbers if StoreFrontTree contains any number card
        // 4- Calculate count of numbers should be fetched for each vanity 
        // 5- Calling GetAvailableNumbers for each vanity
        // 6- GetExtraDetails for each card

        // contains vanity details for current customer
         VanityDetailsResponse VanityDetailsResponseForCategory = new VanityDetailsResponse();
         VanityDetailsResponse VanityDetailsResponseForHomeCards = new VanityDetailsResponse();
        VanityDetailsResponse VanityDetailsResponseForChangePlanCards = new VanityDetailsResponse();

        // contains list of avaialable numbers, vanity, vanity details, CardDetailIdList and extra details for each vanity
          List<AvaiableNumbersWithDetails> numbersDataForCategory = new List<AvaiableNumbersWithDetails>();
          List<AvaiableNumbersWithDetails> numbersDataForHomeCards = new List<AvaiableNumbersWithDetails>();
          List<AvaiableNumbersWithDetails> numbersDataForChangePlanCards = new List<AvaiableNumbersWithDetails>();

        // contains list of predefined plans for each product code
         List<GetPreDefinedBundlesByProductCodeV3> predefinedPlanListForCategory = new List<GetPreDefinedBundlesByProductCodeV3>();
         List<GetPreDefinedBundlesByProductCodeV3> predefinedPlanListForHomeCards = new List<GetPreDefinedBundlesByProductCodeV3>();
         List<GetPreDefinedBundlesByProductCodeV3> predefinedPlanListForChangePlanCards = new List<GetPreDefinedBundlesByProductCodeV3>();

        #region Calling Predefined Service
        private async Task<bool> GetPredefinedPlansListByProductCodesForHomePageCards(int regId, GetWebHomePageCardsResponse tree, int predefinedTypeId)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).ToList();

        checkPlans:
            if (Parallel.ForEach(productCodes, item => CallPredefinedServiceForHomeCards(regId, item)).IsCompleted == false)
            {
                goto checkPlans;
            }
            return true;
        }
        private async Task<bool> GetPredefinedPlansListByProductCodesForChangePlansCards(int regId, GetChangePlanCardsResponse tree, int predefinedTypeId)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.Cards.SelectMany(x => x.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)).Distinct().ToList();

        checkPlans:
            if (Parallel.ForEach(productCodes, item => CallPredefinedServiceForChangePlanCards(regId, item)).IsCompleted == false)
            {
                goto checkPlans;
            }
            return true;
        }

        // getting all productcodes in store front tree and calling predefined service for each of them
        private async Task<bool> GetPredefinedPlansListByProductCodesForCategory(int regId, StoreFrontTreeResponse tree, int predefinedTypeId)
        {
            List<int> productCodes = new List<int>();
            productCodes = tree.List.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == predefinedTypeId).Where(n => n.ProductCode > 0).Select(v => v.ProductCode)))).Distinct().ToList();

        checkPlans:
            if (Parallel.ForEach(productCodes, item => CallPredefinedServiceForCategory(regId, item)).IsCompleted == false)
            {
                goto checkPlans;
            }
            return true;
        }
        private async Task<GetPreDefinedBundlesByProductCodeV3> CallPredefinedServiceForCategory(int regId, int productCode)
        {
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
                    Channel = 4;
                }
                else
                {
                    Channel = 1;
                }
                // is primary equal to true

                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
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
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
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
                            simType = _simType

                        });
                    }
                    getPreDefinedBundlesResponse.ProductCode = productCode;
                }

                //if(AllowPlanCodeChange && MSISDN == null)
                //{
                //    getPreDefinedBundlesResponse.PreDefinedBundle.ForEach(x => x.PlanCode = x.PlanCode + _PlanCode);
                //}
                predefinedPlanListForCategory.Add(getPreDefinedBundlesResponse);
                return getPreDefinedBundlesResponse;
            }
        }
        private async Task<GetPreDefinedBundlesByProductCodeV3> CallPredefinedServiceForHomeCards(int regId, int productCode)
        {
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
                    Channel = 4;
                }
                else
                {
                    Channel = 1;
                }
                // is primary equal to true

                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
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
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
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
                            simType = _simType

                        });
                    }
                    getPreDefinedBundlesResponse.ProductCode = productCode;
                }

                //if(AllowPlanCodeChange && MSISDN == null)
                //{
                //    getPreDefinedBundlesResponse.PreDefinedBundle.ForEach(x => x.PlanCode = x.PlanCode + _PlanCode);
                //}
                predefinedPlanListForHomeCards.Add(getPreDefinedBundlesResponse);
                return getPreDefinedBundlesResponse;
            }
        }
        private async Task<GetPreDefinedBundlesByProductCodeV3> CallPredefinedServiceForChangePlanCards(int regId, int productCode)
        {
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
                    Channel = 4;
                }
                else
                {
                    Channel = 1;
                }
                // is primary equal to true

                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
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
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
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
                            simType = _simType

                        });
                    }
                    getPreDefinedBundlesResponse.ProductCode = productCode;
                }

                //if(AllowPlanCodeChange && MSISDN == null)
                //{
                //    getPreDefinedBundlesResponse.PreDefinedBundle.ForEach(x => x.PlanCode = x.PlanCode + _PlanCode);
                //}
                predefinedPlanListForChangePlanCards.Add(getPreDefinedBundlesResponse);
                return getPreDefinedBundlesResponse;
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
        private async Task<AvailableNumbersWithVanityLevelResponse> GetAvailableNumbersByVanityAndNumberOfCardsForCategory(int vanity, int count)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            response.AvailableNumbers = NumberManagerObj.GetAvailableNumbers(count, vanity.ToString()).OrderByDescending(x => x.VanityLevel).Select(m => new AvailableNumbersWithVanityLevel() { MSISDN = m.phoneNumber, VanityLevel = m.VanityLevel }).ToList();
            return response;
        }
        private async Task<AvailableNumbersWithVanityLevelResponse> GetAvailableNumbersByVanityAndNumberOfCardsForHomeCards(int vanity, int count)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            response.AvailableNumbers = NumberManagerObj.GetAvailableNumbers(count, vanity.ToString()).OrderByDescending(x => x.VanityLevel).Select(m => new AvailableNumbersWithVanityLevel() { MSISDN = m.phoneNumber, VanityLevel = m.VanityLevel }).ToList();
            return response;
        }
        private async Task<AvailableNumbersWithVanityLevelResponse> GetAvailableNumbersByVanityAndNumberOfCardsForChangePlanCards(int vanity, int count)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            response.AvailableNumbers = NumberManagerObj.GetAvailableNumbers(count, vanity.ToString()).OrderByDescending(x => x.VanityLevel).Select(m => new AvailableNumbersWithVanityLevel() { MSISDN = m.phoneNumber, VanityLevel = m.VanityLevel }).ToList();
            return response;
        }
        // calling vanity details for customer
        private VanityDetailsResponse GetVanityDetailsForCategory(int regId)
        {
            VanityDetailsResponseForCategory.VanityDetailsDataContracts = VanityManager.GetVanityDetails(regId).Select(vanityData => new VanityDetailsData()
            {
                Name = vanityData.Name,
                Price = vanityData.Price,
                Commitment = vanityData.Commitment,
                VanityID = vanityData.VanityID,
                Plans = vanityData.Plans,
                Vanity_Name = vanityData.Vanity_Name,
                Discountprice = vanityData.Discountprice,
                Promotions = vanityData.Promotions
            }).ToList();
            return VanityDetailsResponseForCategory;
        }
        private VanityDetailsResponse GetVanityDetailsForHomeCards(int regId)
        {
            VanityDetailsResponseForHomeCards.VanityDetailsDataContracts = VanityManager.GetVanityDetails(regId).Select(vanityData => new VanityDetailsData()
            {
                Name = vanityData.Name,
                Price = vanityData.Price,
                Commitment = vanityData.Commitment,
                VanityID = vanityData.VanityID,
                Plans = vanityData.Plans,
                Vanity_Name = vanityData.Vanity_Name,
                Discountprice = vanityData.Discountprice,
                Promotions = vanityData.Promotions
            }).ToList();
            return VanityDetailsResponseForHomeCards;
        }
        private VanityDetailsResponse GetVanityDetailsForChangePlanCards(int regId)
        {
            VanityDetailsResponseForChangePlanCards.VanityDetailsDataContracts = VanityManager.GetVanityDetails(regId).Select(vanityData => new VanityDetailsData()
            {
                Name = vanityData.Name,
                Price = vanityData.Price,
                Commitment = vanityData.Commitment,
                VanityID = vanityData.VanityID,
                Plans = vanityData.Plans,
                Vanity_Name = vanityData.Vanity_Name,
                Discountprice = vanityData.Discountprice,
                Promotions = vanityData.Promotions
            }).ToList();
            return VanityDetailsResponseForChangePlanCards;
        }

        //calculate count of numbers should be fetched for each vanity depend on number of cards
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForCategory(int regId, StoreFrontTreeResponse tree, int numberCardTypeId)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = tree.List.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)))).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Ids = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x).Select(m => m.Id)))).ToList(),
                Vanity = x,
                NumberOfCards = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)))).Count(),
            }).ToList();

        // calling GetAvailableNumbers service for each vanity with number of cards
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbersForCategory(item, VanityDetailsResponseForCategory)
            ).IsCompleted == false)
            {
                goto checkNumbers;
            }
            return true;
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForHomeCards(int regId, StoreFrontTreeResponse tree, int numberCardTypeId)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = tree.List.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)))).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Ids = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x).Select(m => m.Id)))).ToList(),
                Vanity = x,
                NumberOfCards = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)))).Count(),
            }).ToList();

        // calling GetAvailableNumbers service for each vanity with number of cards
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbersForHomeCards(item, VanityDetailsResponseForHomeCards)
            ).IsCompleted == false)
            {
                goto checkNumbers;
            }
            return true;
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForChangePlanCards(int regId, StoreFrontTreeResponse tree, int numberCardTypeId)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = tree.List.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)))).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Ids = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x).Select(m => m.Id)))).ToList(),
                Vanity = x,
                NumberOfCards = tree.List.SelectMany(p => p.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)))).Count(),
            }).ToList();

        // calling GetAvailableNumbers service for each vanity with number of cards
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbersForChangePlanCards(item, VanityDetailsResponseForChangePlanCards)
            ).IsCompleted == false)
            {
                goto checkNumbers;
            }
            return true;
        }
        private async Task GetNumbersForCategory(VanityNumbers item, VanityDetailsResponse vanityDetails)
        {
            AvaiableNumbersWithDetails withDetails = new AvaiableNumbersWithDetails();
            var result = Task.Run(async () => await GetAvailableNumbersByVanityAndNumberOfCardsForCategory(item.Vanity, item.NumberOfCards));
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
            withDetails.ExtraDetails = GetExtraDetailsForNumber(dataForExtraDetails.VanityID, dataForExtraDetails.Price, dataForExtraDetails.Discountprice);

            numbersDataForCategory.Add(withDetails);
        }
        private void GetNumbersForHomeCards(VanityNumbers item, VanityDetailsResponse vanityDetails)
        {
            AvaiableNumbersWithDetails withDetails = new AvaiableNumbersWithDetails();
            var result = Task.Run(async () => await GetAvailableNumbersByVanityAndNumberOfCardsForHomeCards(item.Vanity, item.NumberOfCards));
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
            withDetails.ExtraDetails = GetExtraDetailsForNumber(dataForExtraDetails.VanityID, dataForExtraDetails.Price, dataForExtraDetails.Discountprice);

            numbersDataForHomeCards.Add(withDetails);
        }
        private void GetNumbersForChangePlanCards(VanityNumbers item, VanityDetailsResponse vanityDetails)
        {
            AvaiableNumbersWithDetails withDetails = new AvaiableNumbersWithDetails();
            var result = Task.Run(async () => await GetAvailableNumbersByVanityAndNumberOfCardsForChangePlanCards(item.Vanity, item.NumberOfCards));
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
            withDetails.ExtraDetails = GetExtraDetailsForNumber(dataForExtraDetails.VanityID, dataForExtraDetails.Price, dataForExtraDetails.Discountprice);

            numbersDataForChangePlanCards.Add(withDetails);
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
        private string GetNumberByVanity(int vanity, int cardId)
        {
            string number = String.Empty;
            try
            {
                var numbersWithDetails = numbersDataForCategory != null && numbersDataForCategory.Count() > 0 ? numbersDataForCategory.Where(num => num.Vanity == vanity).FirstOrDefault() : null;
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
        private string GetExtraDetailsForCategory(int CardTypeId, string planName, int vanity, int productCode)
        {
            string details = null;
            try
            {
                if (CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner || CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner)
                {
                    if (!string.IsNullOrEmpty(planName) && predefinedPlanListForCategory != null && predefinedPlanListForCategory.Where(x => x.ProductCode == productCode) != null)
                    {
                        details = JsonConvert.SerializeObject(predefinedPlanListForCategory.Where(x => x.ProductCode == productCode).FirstOrDefault().PreDefinedBundle.Where(x => x.Name == planName));
                        details = details.Remove(0, 1);
                        details = details.Remove(details.Length - 1, 1);
                    }
                }
                else if (CardTypeId == (int)FriendiCardTypes.NumbersBanner || CardTypeId == (int)VirginCardTypes.NumbersBanner && numbersDataForCategory != null && numbersDataForCategory.Count() > 0 && numbersDataForCategory.Where(van => van.Vanity == vanity) != null && numbersDataForCategory.Where(van => van.Vanity == vanity).FirstOrDefault() != null)
                {
                    details = numbersDataForCategory.Where(van => van.Vanity == vanity).FirstOrDefault().ExtraDetails;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Information(ex.Message + ex.StackTrace, "SF.GetExtraDetails");
                return details;
            }
            return details;
        }
        private string GetExtraDetailsForHomeCards(int CardTypeId, string planName, int vanity, int productCode)
        {
            string details = null;
            try
            {
                if (CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner || CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner)
                {
                    if (!string.IsNullOrEmpty(planName) && predefinedPlanListForHomeCards != null && predefinedPlanListForHomeCards.Where(x => x.ProductCode == productCode) != null)
                    {
                        details = JsonConvert.SerializeObject(predefinedPlanListForHomeCards.Where(x => x.ProductCode == productCode).FirstOrDefault().PreDefinedBundle.Where(x => x.Name == planName));
                        details = details.Remove(0, 1);
                        details = details.Remove(details.Length - 1, 1);
                    }
                }
                else if (CardTypeId == (int)FriendiCardTypes.NumbersBanner || CardTypeId == (int)VirginCardTypes.NumbersBanner && numbersDataForHomeCards != null && numbersDataForHomeCards.Count() > 0 && numbersDataForHomeCards.Where(van => van.Vanity == vanity) != null && numbersDataForHomeCards.Where(van => van.Vanity == vanity).FirstOrDefault() != null)
                {
                    details = numbersDataForHomeCards.Where(van => van.Vanity == vanity).FirstOrDefault().ExtraDetails;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Information(ex.Message + ex.StackTrace, "SF.GetExtraDetails");
                return details;
            }
            return details;
        }
        private string GetExtraDetailsForChangePlanCards(int CardTypeId, string planName, int vanity, int productCode)
        {
            string details = null;
            try
            {
                if (CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner || CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner)
                {
                    if (!string.IsNullOrEmpty(planName) && predefinedPlanListForChangePlanCards != null && predefinedPlanListForChangePlanCards.Where(x => x.ProductCode == productCode) != null)
                    {
                        details = JsonConvert.SerializeObject(predefinedPlanListForChangePlanCards.Where(x => x.ProductCode == productCode).FirstOrDefault().PreDefinedBundle.Where(x => x.Name == planName));
                        details = details.Remove(0, 1);
                        details = details.Remove(details.Length - 1, 1);
                    }
                }
                else if (CardTypeId == (int)FriendiCardTypes.NumbersBanner || CardTypeId == (int)VirginCardTypes.NumbersBanner && numbersDataForChangePlanCards != null && numbersDataForChangePlanCards.Count() > 0 && numbersDataForChangePlanCards.Where(van => van.Vanity == vanity) != null && numbersDataForChangePlanCards.Where(van => van.Vanity == vanity).FirstOrDefault() != null)
                {
                    details = numbersDataForChangePlanCards.Where(van => van.Vanity == vanity).FirstOrDefault().ExtraDetails;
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

        async Task ParallelInvokeAsync(int RegId, StoreFrontTreeResponse storeFrontTreeResponse, int predefindType, int numberCardTypeId, bool pre, bool num)
        {
            Task plans, numbers;
            plans = this.GetPredefinedPlansListByProductCodesForCategory(RegId, storeFrontTreeResponse, predefindType);
            numbers = this.GetAvailableNumbersAndVanityDetailsForCategory(RegId, storeFrontTreeResponse, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        async Task ParallelInvokeForHomePageWebCardsAsync(int RegId, GetWebHomePageCardsResponse homePageCardsResponse, int numberCardTypeId, bool pre, bool num, int predefindType)
        {
            Task plans, numbers;
            plans = this.GetPredefinedPlansListByProductCodesForHomePageCards(RegId, homePageCardsResponse, predefindType);
            numbers = this.GetAvailableNumbersAndVanityDetailsForHomePageWebCards(RegId, homePageCardsResponse, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForHomePageWebCards(int regId, GetWebHomePageCardsResponse cards, int numberCardTypeId)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = cards.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Vanity = x,
                NumberOfCards = cards.Cards.Select(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)).Count(),
            }).ToList();

        // calling avaialble and vanity details
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
            GetNumbersForHomeCards(item, VanityDetailsResponseForHomeCards)
            ).IsCompleted == false)
            {
                goto checkNumbers;
            }
            return true;
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        public CategoryListResponse CategoryList()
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

            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";
            else if (brand != null && brand.ToLower() == "virgin") brand = "Virgin";
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            // Data not in cache, fetch from API and cache it

            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            // calling StoreFront to get tree
            StoreFrontTreeResponse storeFrontTreeResponse = new StoreFrontTreeResponse();
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    storeFrontTreeResponse = client.GetStoreFrontTree(brandId);
                    stopwatch.Stop();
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
            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isTreeHasNumberCard = (storeFrontTreeResponse.List.Any(x => x.SubCategoryList.Any(y => y.Cards.Any(d => d.CardList.Any(v => v.CardTypeId == numberCardTypeId)))));
            bool isTreeHasPlanCard = storeFrontTreeResponse.List.Any(x => x.SubCategoryList.Any(y => y.Cards.Any(d => d.CardList.Any(v => v.CardTypeId == preCardTypeId))));

            if (isTreeHasNumberCard)
                GetVanityDetailsForCategory(RegId);
            ParallelInvokeAsync(RegId, storeFrontTreeResponse, preCardTypeId, numberCardTypeId, isTreeHasPlanCard, isTreeHasNumberCard);
          //  Task.Run(async () => await ParallelInvokeAsync(RegId, storeFrontTreeResponse, preCardTypeId, numberCardTypeId, isTreeHasPlanCard, isTreeHasNumberCard));

            List<DataContract.MainCategory> mainList = new List<DataContract.MainCategory>();
            Parallel.ForEach(storeFrontTreeResponse.List.OrderBy(x => x.Order), main =>
              {
                  mainList.Add(new DataContract.MainCategory()
                  {
                      Id = main.Id,
                      Name = main.Name,
                      Order = main.Order,
                      DeepLink = main.DeeplLink,
                      NameKey = main.NameKey,
                      NameColor = main.NameColor,
                      Icon = main.Icon,
                      SubCategoryList = main.SubCategoryList.AsParallel().OrderBy(sub => sub.Order).Select(sub => new DataContract.SubCategory()
                      {
                          Id = sub.Id,
                          Name = sub.Name,
                          NameKey = sub.NameKey,
                          NameColor = sub.NameColor,
                          Order = sub.Order,
                          CTA = sub.CTA,
                          CTA_Title = sub.CTA_Title,
                          Description = sub.Description,
                          DescriptionKey = sub.DescriptionKey,
                          DescriptionColor = sub.DescriptionColor,
                          Vanity = sub.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId)) ? sub.Cards.Where(p => p.CardList.Any(y => y.CardTypeId == numberCardTypeId)).FirstOrDefault().CardList.FirstOrDefault().Vanity : (int?)null,
                          Cards = sub.Cards.AsParallel().OrderBy(card => card.Order).Select(card => new DataContract.Card()
                          {
                              Id = card.Id,
                              Order = card.Order,
                              Shape = card.CardShape,
                              CardList = card.CardList.AsParallel().OrderBy(de => de.Order).Select(detail => new CardDetails()
                              {
                                  Id = detail.Id,
                                  CTA = detail.CTA,
                                  CTA_Title = detail.CTA_Title,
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
                                  Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity, detail.Id) : null,
                                  Order = detail.Order,
                                  WebImage = detail.WebImage,
                                  Type = detail.Type,
                                  SimType = GetSimType(RegId),
                                  Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                                  DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                                  ExtraDetails = GetExtraDetailsForCategory(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode),
                              }).ToList()
                          }).ToList()
                      }).ToList()
                  });
              });
            response.MainCategoryList = mainList.OrderBy(x => x.Order).ToList();
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }


        /// <summary>
        /// /
        /// </summary>
        public HomePageCardsResponse HomePageCards()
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

            if (isThereNumberCard)
                GetVanityDetailsForHomeCards(RegId);

         //   Task.Run(async () => await ParallelInvokeForHomePageWebCardsAsync(RegId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, preCardTypeId));
            ParallelInvokeForHomePageWebCardsAsync(RegId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard, preCardTypeId);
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
                        CTA_Title = detail.CTA_Title,
                        BannerBackgroundColor = detail.BannerBackgroundColor,
                        ImageSize = detail.ImageSize,
                        PlanName = detail.PlanName,
                        eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                        ProductCode = detail.ProductCode,
                        Title = detail.Title,
                        PlanType = detail.PlanType,
                        Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity, detail.Id) : null,
                        Order = detail.Order,
                        WebImage = detail.WebImage,
                        Type = detail.CardType,
                        SimType = GetSimType(RegId),
                        Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                        DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                        ExtraDetails = GetExtraDetailsForHomeCards(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode),
                    }).ToList()
                }).ToList()
            };

        }
        async Task ParallelInvokeForChangePlanCardsAsync(int RegId, int predefinedTypeId, GetChangePlanCardsResponse getChangePlan, int numberCardTypeId, bool pre, bool num)
        {
            Task plans, numbers;
            plans = this.GetPredefinedPlansListByProductCodesForChangePlansCards(RegId, getChangePlan, predefinedTypeId);
            numbers = this.GetAvailableNumbersAndVanityDetailsForChangePlanCards(RegId, getChangePlan, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForChangePlanCards(int regId, GetChangePlanCardsResponse cards, int numberCardTypeId)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = cards.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)).Distinct().ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Vanity = x,
                NumberOfCards = cards.Cards.Select(d => d.CardList.Where(v => v.CardTypeId == numberCardTypeId && v.Vanity == x)).Count(),
            }).ToList();

        // calling avaialble and vanity details
        //var vanityDetails = GetVanityDetails(regId);
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbersForChangePlanCards(item, VanityDetailsResponseForChangePlanCards)
            ).IsCompleted == false)
            {
                goto checkNumbers;
            }
            // calling GetAvailableNumbers service for each vanity with number of cards

            //Parallel.ForEach(numberOfCardsForEachVanity, item =>
            //await GetNumbers(item, VanityDetailsResponse)
            //);

            return true;
        }
        /// <summary>
        /// will call only by app for now, but will swprnd on channel and brand
        /// </summary>
        /// <returns></returns>
        public ChangePlanCardsResponse ChangePlanCards()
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
            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
            bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

            if (isThereNumberCard)
                GetVanityDetailsForChangePlanCards(RegId);

            // Task.Run(async () => await ParallelInvokeForChangePlanCardsAsync(RegId, preCardTypeId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard));
            ParallelInvokeForChangePlanCardsAsync(RegId, preCardTypeId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard);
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
                        CTA_Title = detail.CTA_Title,
                        BannerBackgroundColor=detail.BannerBackgroundColor,
                        ImageSize = detail.ImageSize,
                        PlanName = detail.PlanName,
                        eSIM = detail.eSIM.HasValue ? detail.eSIM.Value : (bool?)null,
                        ProductCode = detail.ProductCode,
                        Title = detail.Title,
                        PlanType = detail.PlanType,
                        Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity, detail.Id) : null,
                        Order = detail.Order,
                        WebImage = detail.WebImage,
                        Type = detail.CardType,
                        SimType = GetSimType(RegId),
                        Offers = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.AsParallel().Select(offer => offer).ToList() : null,
                        DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.AsParallel().Select(service => new Details() { Name = service }).ToList() : null,
                        ExtraDetails = GetExtraDetailsForChangePlanCards(detail.CardTypeId, detail.PlanName, detail.Vanity, detail.ProductCode),
                    }).ToList()
                }).ToList()
            };
        }


    }
}
using LP.Core.Utilities.DataHelper;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using LP.WSC.Micro.GetPreDefinedBundle.V6.API.StoreFrontService;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;


namespace LP.WSC.Micro.GetPreDefinedBundle.V6.API
{
    public class GetPreDefinedBundleOperation : OperationBase
    {
        private static readonly string systemName = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("System.Name")) ? "SelfCare" : ConfigurationManager.AppSettings.Get("System.Name");
        private static readonly bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private readonly string _excludedPredefinedPlansIds = ConfigurationManager.AppSettings.Get("ExcludedPredefinedPlansIds");
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
        private readonly string _familyAttributes = ConfigurationManager.AppSettings.Get("FamilyAttributes");
        private readonly string _regularAttributes = ConfigurationManager.AppSettings.Get("RegularAttributes");
        private readonly string _familyProcess = "family";// ConfigurationManager.AppSettings.Get("FamilyProcess");
        private readonly string SERVICETYPE_DATA = "DATA";
        private readonly string SERVICETYPE_VOICE = "VOICE";

        public PreDefinedBundleResponse GetPreDefinedBundlesByProductCode(PlansRequest request)
        {
            PreDefinedBundleResponse response = new PreDefinedBundleResponse();
            PreDefinedBundleResponse bundles = new PreDefinedBundleResponse();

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

            string brand = HttpClientContext.Get("Virgin-Brand");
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
            string responseCode = "-1";
            if (request == null)
                request = new PlansRequest();
            bundles = GetPreDefinedBundlesByProductCode(productCodeList, RegId, request.MSISDN, out responseCode);
            response = GetPreDefinedBundleResponse(bundles, configResponse);

            if (request.Filters != null && request.Filters.Any())
                response = PrepareAndApplyFilters(request, response);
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

        public PreDefinedBundleResponse GetPreDefinedBundlesByProductCode(string productCodes, int regId, string MSISDN, out string responseCode)
        {
            var response = new PreDefinedBundleResponse
            {
                PreDefinedBundles = new List<GetPreDefinedBundlesByProductCodeV4>()
            };

            responseCode = "000"; // Default success code
            if (string.IsNullOrWhiteSpace(productCodes))
                return response;

            foreach (var code in productCodes.Split(','))
            {
                if (int.TryParse(code.Trim(), out int productCode))
                {
                    string currentResponseCode;
                    var bundle = new GetPreDefinedBundlesByProductCodeV4
                    {
                        ProductCode = productCode,
                        PreDefinedBundle = GetPreDefinedBundlesByProductCode(productCode, regId, MSISDN, out currentResponseCode)
                    };

                    response.PreDefinedBundles.Add(bundle);

                    if (currentResponseCode != "000")
                    {
                        responseCode = currentResponseCode;
                    }
                }
            }

            return response;
        }

        private PreDefinedBundleResponse GetPreDefinedBundleResponse(PreDefinedBundleResponse bundles, GetPopularPlansResponse configResponse)
        {
            var response = new PreDefinedBundleResponse
            {
                PreDefinedBundles = new List<GetPreDefinedBundlesByProductCodeV4>()
            };

            foreach (var bundleGroup in bundles.PreDefinedBundles)
            {
                var filteredBundles = new List<PreDefinedBundleV4>();

                foreach (var bundle in bundleGroup.PreDefinedBundle)
                {
                    // Try to find a matching configured popular plan
                    var matchedPlan = configResponse.PopularPlanList.FirstOrDefault(configured =>
                        bundle.ProductCode == int.Parse(configured.ProductCode) &&
                        bundle.PlanCode == configured.PlanCode &&
                        bundle.ID == configured.BundleId
                    );

                    filteredBundles.Add(new PreDefinedBundleV4
                    {
                        DiscountedPrice = bundle.DiscountedPrice,
                        DiscountedPriceVATExc = bundle.DiscountedPriceVATExc,
                        DiscountedPriceVATIncl = bundle.DiscountedPriceVATIncl,
                        DiscountPercentage = bundle.DiscountPercentage,
                        DiscountValue = bundle.DiscountValue,
                        ID = bundle.ID,
                        IsPopular = bundle.IsPopular,
                        MonthlyDiscountedPrice = bundle.MonthlyDiscountedPrice,
                        MonthlyDiscountedPriceVATIncl = bundle.MonthlyDiscountedPriceVATIncl,
                        MonthlyNetCost = bundle.MonthlyNetCost,
                        Name = bundle.Name,
                        OriginalPrice = bundle.OriginalPrice,
                        OriginalPriceVATExc = bundle.OriginalPriceVATExc,
                        OriginalPriceVATIncl = bundle.OriginalPriceVATIncl,
                        PackTag = matchedPlan?.PackTag ?? "",
                        PaymentFrequency = bundle.PaymentFrequency,
                        Plan = bundle.Plan,
                        PlanCardDiscountedPrice = bundle.PlanCardDiscountedPrice,
                        PlanCardPrice = bundle.PlanCardPrice,
                        PlanCode = bundle.PlanCode,
                        ProductCode = bundle.ProductCode,
                        Promotions = bundle.Promotions,
                        simType = bundle.simType,
                        VATPercentage = bundle.VATPercentage
                    });
                }

                response.PreDefinedBundles.Add(new GetPreDefinedBundlesByProductCodeV4
                {
                    ProductCode = bundleGroup.ProductCode,
                    PreDefinedBundle = filteredBundles
                });
            }

            return response;
        }

        public List<PreDefinedBundleV4> GetPreDefinedBundlesByProductCode(int productCode, int regId, string MSISDN, out string responseCode1)
        {
            Booked_Numbers NumberDetails = null;
            int Channel = 1;
            responseCode1 = "000";
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService = null;
            List<PreDefinedBundleV4> getPreDefinedBundlesResponse = new List<PreDefinedBundleV4>();
            List<Core.ExternalProductAPIs.Country> countriesWithOperators = new List<Core.ExternalProductAPIs.Country>();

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
                    countriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCode, out resultCode);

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
                                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions }, out resultCode);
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
                            if (ApplayedOffer != null && ApplayedOffer.Count > 0)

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

                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions }, out resultCode);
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
                    var eligiblityrules = productDetails.ProductAttributes?
                                            .FirstOrDefault(x => x.Key != null && x.Key.Equals("eligiblityrules", StringComparison.OrdinalIgnoreCase));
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
                            double originalSize = 0;
                            string orignalUnit = string.Empty;

                            if (plan.InitialValue == -1) originalSize = -1;
                            if (IsPlanType((int)plan.ServiceType, SERVICETYPE_DATA))
                            {
                                originalSize = GetSizeType(plan.InitialValue).Size;
                                orignalUnit = GetSizeType(plan.InitialValue).Type;
                            }
                            else if (IsPlanType((int)plan.ServiceType, SERVICETYPE_VOICE))
                            {
                                originalSize = ConvertToInt(plan.InitialValue);

                            }
                            else
                            {
                                originalSize = plan.InitialValue;
                            }
                            List<string> _countries = new List<string>();

                            if (plan.ZoneIds.Count > 0)
                            {

                                foreach (int Zones in plan.ZoneIds)
                                {
                                    string _CountryCodeISO3 = countriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                    _countries.Add(_CountryCodeISO3);
                                }
                            }
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = originalSize,
                                PlanID = (int)plan.Id,
                                ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType),
                                Validity = plan.DurationInDays,
                                SocialChannels = ConvertSocialChannels(plan.SocialChannels),
                                Countries = _countries
                            });
                        }

                        Promotion = new List<PackagePromotion>();

                        if (service.PlanPrice.Promotions != null && service.PlanPrice.Promotions.Count > 0)
                        {

                            service.PlanPrice.Promotions.ForEach(p =>
                            {
                                if (p.PromotionDTO != null)
                                {
                                    if (p.PromotionDTO.Value != null)
                                    {
                                        try
                                        {
                                            PromotionDtoValue dto = JsonConvert.DeserializeObject<PromotionDtoValue>(p.PromotionDTO.Value);
                                            if (dto.Type.Equals(eServiceType.DATA_SOCIAL.ToString()))
                                            {
                                                if (service.Code.ToLower().StartsWith("baqah"))
                                                {
                                                    dto.SocialChannels = GetSocialChannelsForBaqah();
                                                    p.PromotionDTO.Value = JsonConvert.SerializeObject(dto);
                                                }
                                                else
                                                {
                                                    using (var client = new POPlanServices())
                                                    {
                                                        var request = new ServiceRequest { ServiceIds = new List<int> { dto.ID } };
                                                        var services = client.GetServices(request, out var responseCode);

                                                        bool isSuccessful = responseCode.ErrorCode == "000";
                                                        var data = services.FirstOrDefault();

                                                        if (isSuccessful && data?.SocialChannels?.Any() == true)
                                                        {
                                                            dto.SocialChannels = ConvertSocialChannels(data.SocialChannels);
                                                            p.PromotionDTO.Value = JsonConvert.SerializeObject(dto);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Core.Logs.Logs.Error(ex, ex.Message);
                                        }
                                    }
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
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            OriginalPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount),
                            DiscountedPrice = service.PlanPrice.NetCost,

                            DiscountValue = service.PlanPrice.PromotionDiscountAmount,
                            DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                            OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,
                            VATPercentage = service.PlanPrice.VATPercentage,
                            Plan = plans,
                            Promotions = Promotion,
                            PaymentFrequency = "Monthly",
                            PlanCode = service.PredefinedPlanNameEn,
                            MonthlyNetCost = service.PlanPrice.MonthlyNetCost,
                            MonthlyDiscountedPrice = service.PlanPrice.NetCost / service.PlanPrice.CommitmentPeriod,
                            simType = _simType,
                            ProductCode = productCode,
                            MonthlyDiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            DiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                            PlanCardPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                            OriginalPriceVATIncl = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount)))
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

        private PreDefinedBundleResponse PrepareAndApplyFilters(PlansRequest request, PreDefinedBundleResponse bundles)
        {
            var filteredResponse = new PreDefinedBundleResponse
            {
                PreDefinedBundles = new List<GetPreDefinedBundlesByProductCodeV4>()
            };

            if (bundles?.PreDefinedBundles == null || !bundles.PreDefinedBundles.Any())
                return filteredResponse;

            var filters = request?.Filters;

            //Prepaid bundles Filters applied
            double prePaidMinutesMaxValue = 0;
            double prePaidDataMaxValue = 0;
            decimal prePaidPriceMaxValue = 0;
            var prepaidFilters = filters.FirstOrDefault(b => b.ProductCode == 1);
            var prepaidBundles = bundles.PreDefinedBundles.FirstOrDefault(b => b.ProductCode == 1).PreDefinedBundle;
            var filteredPrepaidBundles = ApplyFilters(prepaidFilters, prepaidBundles, out prePaidMinutesMaxValue, out prePaidDataMaxValue, out prePaidPriceMaxValue);

            filteredResponse.PreDefinedBundles.Add(new GetPreDefinedBundlesByProductCodeV4
            {
                ProductCode = 1,
                PreDefinedBundle = filteredPrepaidBundles
            });

            //Postpaid bundles Filters applied
            double postPaidMinutesMaxValue = 0;
            double postPaidDataMaxValue = 0;
            decimal postPaidPriceMaxValue = 0;
            var postpaidFilters = filters.FirstOrDefault(b => b.ProductCode == 10);
            var postpaidBundles = bundles.PreDefinedBundles.FirstOrDefault(b => b.ProductCode == 10).PreDefinedBundle;
            var filteredPostpaidBundles = ApplyFilters(postpaidFilters, postpaidBundles, out postPaidMinutesMaxValue, out postPaidDataMaxValue, out postPaidPriceMaxValue);

            filteredResponse.PreDefinedBundles.Add(new GetPreDefinedBundlesByProductCodeV4
            {
                ProductCode = 10,
                PreDefinedBundle = filteredPostpaidBundles
            });

            //Internet bundles Filters applied
            double internetMinutesMaxValue = 0;
            double internetDataMaxValue = 0;
            decimal internetPriceMaxValue = 0;
            var internetFilters = filters.FirstOrDefault(b => b.ProductCode == 8);
            var internetBundles = bundles.PreDefinedBundles.FirstOrDefault(b => b.ProductCode == 8).PreDefinedBundle;
            var filteredInternetBundles = ApplyFilters(internetFilters, internetBundles, out internetMinutesMaxValue, out internetDataMaxValue, out internetPriceMaxValue);

            filteredInternetBundles = filteredInternetBundles
                .OrderBy(b => b.MonthlyDiscountedPrice != 0m && b.MonthlyDiscountedPrice > 0m ? b.MonthlyDiscountedPrice : (b.PlanCardDiscountedPrice != 0m && b.PlanCardDiscountedPrice > 0m ? b.PlanCardDiscountedPrice : b.OriginalPrice))
                .ToList();

            filteredResponse.PreDefinedBundles.Add(new GetPreDefinedBundlesByProductCodeV4
            {
                ProductCode = 8,
                PreDefinedBundle = filteredInternetBundles
            });

            UpdatePlanFilterLimits(
                prePaidMinutesMaxValue,
                prePaidDataMaxValue,
                prePaidPriceMaxValue,
                postPaidMinutesMaxValue,
                postPaidDataMaxValue,
                postPaidPriceMaxValue,
                internetMinutesMaxValue,
                internetDataMaxValue,
                internetPriceMaxValue
            );

            return filteredResponse;
        }

        private List<PreDefinedBundleV4> ApplyFilters(PlanFilter filters, List<PreDefinedBundleV4> preDefinedBundles, out double minutesMaxValue, out double dataMaxValue, out decimal priceMaxValue)
        {

            var priceFilter = filters != null ? filters.RangeBars.Where(r => r.Type.ToLower().Equals("price")).FirstOrDefault() : null;
            var dataFilter = filters != null ? filters.RangeBars.Where(r => r.Type.ToLower().Equals("data")).FirstOrDefault() : null;
            var minutesFilter = filters != null ? filters.RangeBars.Where(r => r.Type.ToLower().Equals("minutes")).FirstOrDefault() : null;

            var filteredBundles = new List<PreDefinedBundleV4>();
            priceMaxValue = 0;
            minutesMaxValue = 0;
            dataMaxValue = 0;
            foreach (var bundle in preDefinedBundles)
            {
                // ----- 1. Price Filter -----
                bool isPriceMatch = true;
                if (priceMaxValue < bundle.PlanCardPrice) priceMaxValue = bundle.PlanCardPrice;
                if (priceFilter != null)
                {
                    isPriceMatch &= bundle.PlanCardPrice >= priceFilter.MinValue;
                    if (!priceFilter.IsUnlimited)
                        isPriceMatch &= bundle.PlanCardPrice <= priceFilter.MaxValue;
                }
                var voicePlansList = bundle.Plan.Where(x => x.Type.ToLower().Contains("voice"));
                minutesMaxValue = voicePlansList.Count() > 0 ? voicePlansList.Max(x => x.Value) : 0;
                minutesMaxValue = minutesMaxValue > 0 ? PlanDataHelper.ConvertMilliSecondsToMinutes(minutesMaxValue) : 60;
                var dataPlansList = bundle.Plan.Where(x => x.Type.ToLower().Contains("data"));
                dataMaxValue = dataPlansList.Count() > 0 ? dataPlansList.Max(x => x.Value) : 0;
                dataMaxValue = dataMaxValue > 0 ? PlanDataHelper.ConvertBytesToGB(dataMaxValue) : 100;

                // ----- 2. Other Filter -----
                var matchingPlans = GetMatchingPlans(bundle, minutesFilter, dataFilter, filters);


                if (matchingPlans != null && isPriceMatch)
                {
                    var bundleCopy = new PreDefinedBundleV4
                    {
                        ID = bundle.ID,
                        Name = bundle.Name,
                        IsPopular = bundle.IsPopular,
                        OriginalPrice = bundle.OriginalPrice,
                        DiscountPercentage = bundle.DiscountPercentage,
                        DiscountedPrice = bundle.DiscountedPrice,
                        DiscountValue = bundle.DiscountValue,
                        VATPercentage = bundle.VATPercentage,
                        DiscountedPriceVATExc = bundle.DiscountedPriceVATExc,
                        OriginalPriceVATExc = bundle.OriginalPriceVATExc,
                        PaymentFrequency = bundle.PaymentFrequency,
                        PlanCode = bundle.PlanCode,
                        Promotions = bundle.Promotions,
                        MonthlyNetCost = bundle.MonthlyNetCost,
                        MonthlyDiscountedPrice = bundle.MonthlyDiscountedPrice,
                        simType = bundle.simType,
                        MonthlyDiscountedPriceVATIncl = bundle.MonthlyDiscountedPriceVATIncl,
                        DiscountedPriceVATIncl = bundle.DiscountedPriceVATIncl,
                        PlanCardPrice = bundle.PlanCardPrice,
                        PlanCardDiscountedPrice = bundle.PlanCardDiscountedPrice,
                        OriginalPriceVATIncl = bundle.OriginalPriceVATIncl,
                        PackTag = bundle.PackTag,
                        ProductCode = bundle.ProductCode,
                        Plan = matchingPlans
                    };

                    filteredBundles.Add(bundleCopy);
                }
            }

            return filteredBundles;
        }

        public List<PreDefinedPlan> GetMatchingPlans(PreDefinedBundleV4 bundle, RangeBar minutesFilter, RangeBar dataFilter, PlanFilter filters)
        {
            var plans = bundle.Plan ?? new List<PreDefinedPlan>();
            var matchingPlans = new List<PreDefinedPlan>();

            foreach (var plan in plans)
            {
                string type = plan.Type?.ToLower() ?? string.Empty;


                // ----- Minutes Filter -----
                if (minutesFilter != null && type.Contains("voice"))
                {
                    var minutesValue = plan.Value;
                    if (minutesValue != -1) // -1 = unlimited
                    {
                        minutesValue = PlanDataHelper.ConvertMilliSecondsToMinutes(plan.Value);
                        if (minutesValue < minutesFilter.MinValue)
                            return null;
                    }

                    if ((minutesValue == -1 || minutesValue > minutesFilter.MaxValue) && !minutesFilter.IsUnlimited)
                        return null;

                }

                // ----- Data Filter -----
                if (dataFilter != null && type.Contains("data"))
                {
                    var dataValue = plan.Value;

                    if (dataValue != -1) // -1 = unlimited
                    {
                        dataValue = PlanDataHelper.ConvertBytesToGB(plan.Value);
                        if (dataValue < (double)dataFilter.MinValue)
                            return null;
                    }
                    if ((dataValue == -1 || dataValue > (double)dataFilter.MaxValue) && !dataFilter.IsUnlimited)
                        return null;
                }

                // ----- Validity Filter -----
                var validityFilter = filters?.Validity;

                if (validityFilter != null && validityFilter.Count > 0 && !validityFilter.Contains("all"))
                {
                    string planValidity = plan.Validity.ToString();

                    bool isMonthlyPlan = planValidity == "28" || planValidity == "30";
                    bool filterHasMonthly =
                        validityFilter.Contains("28") || validityFilter.Contains("30");

                    if (isMonthlyPlan)
                    {
                        if (!filterHasMonthly)
                            return null;
                    }
                    else
                    {
                        if (!validityFilter.Contains(planValidity))
                            return null;
                    }
                }

                matchingPlans.Add(plan);
            }

            return matchingPlans;
        }

        public void UpdatePlanFilterLimits(
            double prePaidMinutesMaxValue = 0,
            double prePaidDataMaxValue = 0,
            decimal prePaidPriceMaxValue = 0,
            double postPaidMinutesMaxValue = 0,
            double postPaidDataMaxValue = 0,
            decimal postPaidPriceMaxValue = 0,
            double internetMinutesMaxValue = 0,
            double internetDataMaxValue = 0,
            decimal internetPriceMaxValue = 0)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var isModified = false;
                var prePaidPlanRangeBarsJson = GetFiltersJson(prePaidPriceMaxValue, prePaidDataMaxValue, prePaidMinutesMaxValue, false);
                var postPaidPlanRangeBarsJson = GetFiltersJson(postPaidPriceMaxValue, postPaidDataMaxValue, postPaidMinutesMaxValue, false);
                var internetPlanRangeBarsJson = GetFiltersJson(internetPriceMaxValue, internetDataMaxValue, internetMinutesMaxValue, true);

                var prePaidPlanConfig = db.PlanFiltersConfiguration.FirstOrDefault(x => x.ProductCode == "1");
                var postPaidPlanConfig = db.PlanFiltersConfiguration.FirstOrDefault(x => x.ProductCode == "10");
                var internetPlanConfig = db.PlanFiltersConfiguration.FirstOrDefault(x => x.ProductCode == "8");

                if (prePaidPlanConfig.RangeBars != prePaidPlanRangeBarsJson ||
                    postPaidPlanConfig.RangeBars != postPaidPlanRangeBarsJson ||
                    internetPlanConfig.RangeBars != internetPlanRangeBarsJson)
                    isModified = true;

                if (isModified)
                {
                    prePaidPlanConfig.RangeBars = prePaidPlanRangeBarsJson;
                    postPaidPlanConfig.RangeBars = postPaidPlanRangeBarsJson;
                    internetPlanConfig.RangeBars = internetPlanRangeBarsJson;

                    db.SaveChanges();
                }
            }
        }

        private long ConvertToInt(double milliseconds)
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
        public string GetFiltersJson(decimal priceMaxValue, double dataMaxValue, double minutesMaxValue, bool areInternetPlans)
        {
            var rangeBars = new List<RangeBar>
            {
                new RangeBar
                {
                    Id = 1,
                    Type = "price",
                    MinValue = 0,
                    MaxValue = (int) priceMaxValue,
                    IsUnlimited = false
                },
                new RangeBar
                {
                    Id = 3,
                    Type = "data",
                    MinValue = 0,
                    MaxValue = (int) dataMaxValue,
                    IsUnlimited = true
                }

            };
            if (!areInternetPlans)
            {
                rangeBars.Add(
                    new RangeBar
                    {
                        Id = 2,
                        Type = "minutes",
                        MinValue = 0,
                        MaxValue = (int)minutesMaxValue,
                        IsUnlimited = true
                    });
            }

            return JsonConvert.SerializeObject(rangeBars);
        }

        private bool IsPlanType(int serviceType, string type)
        {
            if (Enum.IsDefined(typeof(LP.WSC.Core.Utilites.PlanType), serviceType))
            {
                LP.WSC.Core.Utilites.PlanType planType = (LP.WSC.Core.Utilites.PlanType)serviceType;
                return planType.ToString().IndexOf(type, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        private List<DataContract.GetPreDefinedBundle.SocialChannels> GetSocialChannelsForBaqah()
        {
            string socialChannelsConfig = ConfigurationManager.AppSettings["BaqahSocialChannels"];

            if (string.IsNullOrWhiteSpace(socialChannelsConfig))
                return new List<DataContract.GetPreDefinedBundle.SocialChannels>();

            var channelCodes = socialChannelsConfig
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(c => c.Trim())
                                .ToList();

            // Build the list dynamically
            var socialChannels = channelCodes.Select(code => new DataContract.GetPreDefinedBundle.SocialChannels
            {
                Code = code,
                IsLimited = false
            }).ToList();

            return socialChannels;
        }
    }
}


using LP.Core.Utilities.DataHelper;
using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using LP.WSC.Micro.GetPreDefinedBundle.V6.API.StoreFrontService;
using LP.WSC.Micro.GetPreDefinedBundle.V6.API.Utils;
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

        public static Dictionary<string, List<CodeItem>> TransformFeatureAttributes(Dictionary<string, string> attributes)
        {
            var result = new Dictionary<string, List<CodeItem>>();

            foreach (var attr in attributes)
            {
                // Convert key to PascalCase (RestrictedSocialMedia)
                var formattedKey = string.Concat(
                    attr.Key.ToLower()
                        .Split('_')
                        .Select(x => char.ToUpper(x[0]) + x.Substring(1))
                );

                var values = attr.Value
                    .Split(',', (char)StringSplitOptions.RemoveEmptyEntries)
                    .Select(v => new CodeItem { Code = v.Trim() })
                    .ToList();

                result[formattedKey] = values;
            }

            return result;
        }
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
            string responseCode = "-1";
            if (request == null)
                request = new PlansRequest();

            string productCodeList = string.IsNullOrWhiteSpace(request.productCode) ? GetEligibleProductCodeList(isFamily, RegId, brand) : request.productCode;

            bundles = GetPreDefinedBundlesByProductCode(productCodeList, RegId, request.MSISDN, request.IsEligibleForMviva, request.Plugins, out responseCode);
            response = GetPreDefinedBundleResponse(bundles, configResponse);

            if (request.Filters != null && request.Filters.Any())
                response = PrepareAndApplyFilters(request, response);

            for (int i = 0; i < response.PreDefinedBundles.Count; i++)
            {
                response.PreDefinedBundles[i].PreDefinedBundle = PredefinedBundleUtil.SortBundles(response.PreDefinedBundles[i].PreDefinedBundle);
            }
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

        public PreDefinedBundleResponse GetPreDefinedBundlesByProductCode(string productCodes, int regId, string MSISDN, bool isEligibleForMviva, string plugins, out string responseCode)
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
                        PreDefinedBundle = GetPreDefinedBundlesByProductCode(productCode, regId, MSISDN, isEligibleForMviva, plugins, out currentResponseCode)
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
                        VATPercentage = bundle.VATPercentage,
                        HighlightService = bundle.HighlightService,
                        MVIVAblueStrip = bundle.MVIVAblueStrip,
                        MVIVAblueStrip2 = bundle.MVIVAblueStrip2,
                        MVIVAblueStrip3 = bundle.MVIVAblueStrip3,
                        MVIVAblueStripIconsUrl1 = bundle.MVIVAblueStripIconsUrl1,
                        MVIVAblueStripIconsUrl2 = bundle.MVIVAblueStripIconsUrl2,
                        MVIVAblueStripIconsUrl3 = bundle.MVIVAblueStripIconsUrl3,
                        MVIVAnavigationId5 = bundle.MVIVAnavigationId5,
                        MVIVAofferEndDate = bundle.MVIVAofferEndDate,
                        MVIVAofferStartDate = bundle.MVIVAofferStartDate,
                        FeatureAttributes = bundle.FeatureAttributes,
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

        public List<PreDefinedBundleV4> GetPreDefinedBundlesByProductCode(int productCode, int regId, string MSISDN, bool IsEligibleForMviva, string plugins, out string responseCode1)
        {
            Booked_Numbers numberDetails = null;
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            int channel = 1;
            responseCode1 = "000";
            string MVIVAOffersResponse = "";
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> predefinedPlansPOResponse = null;
            List<PreDefinedBundleV4> getPreDefinedBundlesResponse = new List<PreDefinedBundleV4>();
            List<Core.ExternalProductAPIs.Country> countriesWithOperators = new List<Core.ExternalProductAPIs.Country>();

            List<PreDefinedPlan> plans = new List<PreDefinedPlan>();
            List<PackagePromotion> Promotion = null;

            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------Check If the MSISDN Active Or Not ------------------------------
                if (MSISDN != null)
                {
                    numberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (numberDetails != null && numberDetails.BookingStatus == 1)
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
                        channel = 4;
                    }
                    else
                        channel = 1;
                }

                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
                    countriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCode, out resultCode);

                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag.ToLower() == "true")
                    {
                        ServiceRequest serviceRequest = new ServiceRequest
                        {
                            ProductCode = productCode,
                            MSISDN = !string.IsNullOrWhiteSpace(MSISDN) ? MSISDN : null, ChannelID = channel
                        };
                        predefinedPlansPOResponse = client.GetPredefinedPlans(serviceRequest, out resultCode);
                        responseCode1 = resultCode.ErrorCode;
                    }
                    else
                    {
                        List<OfferListOb> offersList = new List<OfferListOb>();
                        List<OffersDetail> offerDetails = db.OffersDetail.ToList();

                        foreach (var offer in offerDetails)
                        {
                            offersList.Add(new OfferListOb()
                            {
                                Id = offer.Id,
                                PromotionId = offer.PromotionId,
                                PluginCode = offer.PluginCode,
                                OfferType = offer.OfferType,
                                NavigationKey = offer.NavigationKey,
                                PreRequisite = offer.PreRequisite,
                                GroupName = offer.GroupName,
                                IsAdvertising = offer.IsAdvertising
                            });
                        }
                        if (EnablePreProdOffers)
                        {
                            List<OffersDetail_preprod> offerdetailsPreprod = db.OffersDetail_preprod.ToList();

                            foreach (var offer in offerdetailsPreprod)
                            {
                                offersList.Add(new OfferListOb()
                                {
                                    Id = offer.Id,
                                    PromotionId = offer.PromotionId,
                                    PluginCode = offer.PluginCode,
                                    OfferType = offer.OfferType,
                                    NavigationKey = offer.NavigationKey,
                                    PreRequisite = offer.PreRequisite,
                                    GroupName = offer.GroupName,
                                    IsAdvertising = offer.IsAdvertising
                                });
                            }
                        }
                        List<PromoCode> BTLList = db.PromoCode.ToList();
                        CustomerAgeRange pendingNumberDetails = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regId);
                        List<CustomersOffers> appliedOffers = new List<CustomersOffers>();
                        List<PromoForLater> BTLPromotion = new List<PromoForLater>();
                        ESimDetails simDetails = null;

                        if (numberDetails != null)
                        {
                            simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && x.BookedNumberID == numberDetails.ID);
                            appliedOffers = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == numberDetails.ID).ToList();
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == numberDetails.ID && x.IsReserved == true).ToList();
                        }
                        else if (pendingNumberDetails != null)
                        {
                            var familyProducts = client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                            var productcodes = familyProducts.ConvertAll<int>(y => y.ProductCode);

                            if (productcodes.Contains(productCode))
                            {
                                appliedOffers = db.CustomersOffers.Where(x => x.RegId == pendingNumberDetails.SubRegId).ToList();
                                simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingNumberDetails.SubRegId && x.IsValid == true && x.BookedNumberID == null);
                                BTLPromotion = db.PromoForLater.Where(x => x.RegID == pendingNumberDetails.SubRegId).ToList();
                            }
                            else
                            {
                                var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);
                                bool CheckBookedNumber = oBooked_Numbers != null;
                                if (CheckBookedNumber)
                                {
                                    appliedOffers = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == oBooked_Numbers.ID).ToList();
                                    simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingNumberDetails.MainRegId && x.IsValid == true && x.BookedNumberID == oBooked_Numbers.ID);
                                    BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == oBooked_Numbers.ID).ToList();
                                }
                                else
                                {
                                    appliedOffers = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == null).ToList();
                                    simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingNumberDetails.MainRegId && x.IsValid == true && x.BookedNumberID == null);
                                    BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == null).ToList();
                                }
                            }
                        }
                        else
                        {
                            simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                            appliedOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.IsReserved == true).ToList();
                        }

                        List<PromotionRequest> Promotions = new List<PromotionRequest>();
                        Dictionary<string, string> simType = new Dictionary<string, string>();

                        foreach (var offer in appliedOffers)
                        {
                            PromotionRequest promotionRequest = new PromotionRequest();
                            OfferListOb Offerdetails;
                            if (offer.PluginCode != null)
                                Offerdetails = offersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId && x.PluginCode == offer.PluginCode);
                            else
                                Offerdetails = offersList.FirstOrDefault(x => x.PromotionId == offer.PromotionId);
                            if (Offerdetails != null)
                            {
                                promotionRequest.PromotionId = Offerdetails.PromotionId;
                                promotionRequest.PluginCode = Offerdetails.PluginCode;
                            }
                            else
                            {
                                var PromoDetails = BTLList.FirstOrDefault(x => x.PromoID == offer.PromotionId && x.ExpiryDate > DateTime.Now && x.PluginCode == offer.PluginCode);
                                if (PromoDetails != null)
                                {
                                    promotionRequest.PromotionId = PromoDetails.PromoID;
                                    promotionRequest.PluginCode = PromoDetails.PluginCode;
                                }
                            }

                            if (simDetails != null && simDetails.IsESIM == true)
                                simType["SimType"] = "esim";
                            else
                                simType["SimType"] = "Normal";

                            promotionRequest.PromotionDetails = simType;
                            Promotions.Add(promotionRequest);
                            simType.Clear();
                        }
                        if (Promotions.Count < 1)
                            Promotions = null;

                        ServiceRequest serviceRequest = new ServiceRequest();
                        serviceRequest.ProductCode = productCode;
                        serviceRequest.Promotions = Promotions;

                        if (!string.IsNullOrWhiteSpace(MSISDN))
                            serviceRequest.MSISDN = MSISDN;

                        predefinedPlansPOResponse = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, MSISDN = MSISDN, Promotions = Promotions }, out resultCode);
                        responseCode1 = resultCode.ErrorCode;

                    }
                }

                if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds))
                {
                    List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p)).ToList();
                    if (excludedPredefinedPlansIds.Count > 0)
                    {
                        predefinedPlansPOResponse = predefinedPlansPOResponse.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                    }
                }
                if (resultCode.MessageDetails != POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    return getPreDefinedBundlesResponse;

                Core.ExternalProductAPIs.Product productDetails;
                using (POPlanServices POclient = new POPlanServices())
                    productDetails = POclient.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ProductId = productCode.ToString() });

                string _simType = "both";
                var eligiblityrules = productDetails.ProductAttributes?
                    .FirstOrDefault(x => x.Key != null && x.Key.Equals("eligiblityrules", StringComparison.OrdinalIgnoreCase));
                if (eligiblityrules != null)
                {
                    _simType = eligiblityrules.Value.Replace("{\"SimType\":\"", "").Replace("\"}", "");
                    if (_simType == "ESim,physicalSim")
                        _simType = "both";
                }

                foreach (PredefinedPlan service in predefinedPlansPOResponse)
                {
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
                        foreach (var p in service.PlanPrice.Promotions)
                        {
                            if (p.PromotionDTO == null)
                            {
                                if (p.PluginCode?.ToLower().Contains("merchant") == true)
                                {
                                    Promotion.Add(new PackagePromotion
                                    {
                                        Type = null,
                                        Value = null,
                                        PromotionCode = $"{p.PromotionId}_{p.PluginCode}",
                                        IsMetrics = false
                                    });
                                }

                                continue;
                            }
                            if (string.IsNullOrEmpty(p.PromotionDTO.Value))
                                continue;

                            try
                            {
                                var dto = JsonConvert.DeserializeObject<PromotionDtoValue>(p.PromotionDTO.Value);

                                if (dto.Type.Equals(eServiceType.DATA_SOCIAL.ToString()))
                                {
                                    if (service.Code.StartsWith("baqah", StringComparison.OrdinalIgnoreCase))
                                    {
                                        dto.SocialChannels = GetSocialChannelsForBaqah();
                                    }
                                    else
                                    {
                                        using (var client = new POPlanServices())
                                        {
                                            var request = new ServiceRequest { ServiceIds = new List<int> { dto.ID } };
                                            var services = client.GetServices(request, out var responseCode);
                                            var isSuccessful = responseCode.ErrorCode == "000";
                                            var data = services.FirstOrDefault();

                                            if (isSuccessful && data?.SocialChannels?.Any() == true)
                                                dto.SocialChannels = ConvertSocialChannels(data.SocialChannels);
                                        }
                                    }

                                    p.PromotionDTO.Value = JsonConvert.SerializeObject(dto);
                                }
                            }
                            catch (Exception ex)
                            {
                                Core.Logs.Logs.Error(ex, ex.Message);
                            }

                            Promotion.Add(new PackagePromotion
                            {
                                Type = p.PromotionDTO?.Type,
                                Value = p.PromotionDTO?.Value?.Replace("_", "-"),
                                PromotionCode = $"{p.PromotionId}_{p.PluginCode}",
                                IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                Validity = Convert.ToInt16(
                                    p.ExtraPromotionDetails?
                                     .FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value
                                ),
                                ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0
                            });
                        };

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
                    MVIVAblueStrips mVIVAblueStrips = new MVIVAblueStrips();
                    if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                    {
                        PelatroWrapper oPelatroWrapper = new PelatroWrapper();
                        string FilterResponse = oPelatroWrapper.FilterMVIVAOffers(MVIVAOffersResponse, Ids);
                        AddCVMBonuses(FilterResponse, Promotion, mVIVAblueStrips);
                    }

                    var predefinedBundle = new PreDefinedBundleV4()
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
                        Plan = plans.ToList(),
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
                        FeatureAttributes = TransformFeatureAttributes(service.PlanPrice.FeatureAttributes)
                    };
                    predefinedBundle.HighlightService = PredefinedBundleUtil.GetHighlightService(predefinedBundle);
                    getPreDefinedBundlesResponse.Add(predefinedBundle);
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

                            Core.PromotionService.PromotionBenefit results = new Core.PromotionService.PromotionBenefit();
                            using (Core.PromotionService.PromotionServiceClient promoClient = new Core.PromotionService.PromotionServiceClient())
                            {
                                results = promoClient.HasPromotion(productCode, plugin.PluginId, plugin.PluginCode, MSISDN, Serviceid, null);

                                if (results != null && results.ExtraPromotionDetails != null)
                                {
                                    Core.PromotionService.PromotionDTO[] dTOs = results.ExtraPromotionDetails;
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
                                                    PreDefinedBundleV4 oPreDefinedBundleV4 = new PreDefinedBundleV4()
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
                                                    getPreDefinedBundlesResponse.Add(oPreDefinedBundleV4);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    plans.Clear();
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
                    Id = 2,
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
                        Id = 3,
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
                LP.WSC.Core.Logs.Logs.IntegrationError("ProcessBonusJson", "Error: " + ex.Message);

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

        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
    }
}


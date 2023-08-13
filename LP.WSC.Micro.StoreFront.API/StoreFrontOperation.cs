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
using System.Linq;
using LP.WSC.Micro.StoreFront.API;
using System.Threading.Tasks;
using System.Threading;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Web.UI.WebControls;
using LP.WSC.NobillCommunicator.NumberManagementCalls;

namespace LP.WSC.Micro.StoreFront.API
{/// <summary>
/// 
/// </summary>
    public class StoreFrontOperation : OperationBase
    {
        #region Keys
        private static string systemName = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("System.Name")) ? "SelfCare" : ConfigurationManager.AppSettings.Get("System.Name");
        private static bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        #endregion

        // 1- Getting vanity details for current customer by RegID if StoreFrontTree contains any number card
        // 2- Calling PredefinedService if StoreFrontTree contains any predefined card
        // 3- Calling GetAvailableNumbers if StoreFrontTree contains any number card
        // 4- Calculate count of numbers should be fetched for each vanity 
        // 5- Calling GetAvailableNumbers for each vanity
        // 6- GetExtraDetails for each card

        // contains vanity details for current customer
        VanityDetailsResponse VanityDetailsResponse = new VanityDetailsResponse();

        // contains list of avaialable number, vanity, vanity details and extra details for each of them
        List<AvaiableNumbersWithDetails> numbersData = new List<AvaiableNumbersWithDetails>();

        // contains list of predefined plans
        List<PredefinedPlan> PredefinedPlanService = null;

        #region Calling Predefined Service
        private async Task<List<PredefinedPlan>> CallPredefinedService(int regId)
        {
            //   string simType = GetSimType(regId);

            //ResultCode resultCode;
            //using (POPlanServices client = new POPlanServices())
            //{
            //    PredefinedPlanService= client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
            //    return PredefinedPlanService;
            //}
            #region

            using (WSCEntities db = new WSCEntities())
            {
                using (POPlanServices client = new POPlanServices())
                {
                    int productCode = client.GetProductCode(regId);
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
                        OffersList = DBOffer.Select(x => new OfferListOb()
                        {
                            Id = x.Id,
                            PromotionId = x.PromotionId,
                            PluginCode = x.PluginCode,
                            OfferType = x.OfferType,
                            NavigationKey = x.NavigationKey,
                            PreRequisite = x.PreRequisite,
                            GroupName = x.GroupName,
                            IsAdvertising = x.IsAdvertising

                        }).ToList();

                        #region
                        //foreach (var Offer in DBOffer)
                        //{
                        //    OfferListOb ObOffer = new OfferListOb()
                        //    {
                        //        Id = Offer.Id,
                        //        PromotionId = Offer.PromotionId,
                        //        PluginCode = Offer.PluginCode,
                        //        OfferType = Offer.OfferType,
                        //        NavigationKey = Offer.NavigationKey,
                        //        PreRequisite = Offer.PreRequisite,
                        //        GroupName = Offer.GroupName,
                        //        IsAdvertising = Offer.IsAdvertising
                        //    };
                        //    OffersList.Add(ObOffer);
                        //}
                        #endregion
                    }
                    List<PromoCode> BTLList = db.PromoCode.ToList();

                    List<PromotionRequest> Promotions = new List<PromotionRequest>();
                    List<CustomersOffers> ApplayedOffer = null;
                    List<PromoForLater> BTLPromotion = null;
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

                    }
                    ResultCode resultCode;
                    PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, Promotions = Promotions/*Promotion = new PromotionRequest { PromotionId = PromotionId, PluginCode = PluginCode, PromotionDetails = _PromotionDetails } */}, out resultCode);

                    return PredefinedPlanService;
                    //   string simType = GetSimType(regId);


                    //using (POPlanServices client = new POPlanServices())
                    //    return client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId), Promotions = Promotions }, out resultCode);
                    // }
                    //     }
                    #endregion

                }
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
            VanityDetailsResponse.VanityDetailsDataContracts = VanityManager.GetVanityDetails(regId).Select(vanityData => new VanityDetailsData()
            {
                Name = vanityData.Name,
                Price = vanityData.Price,
                Commitment = vanityData.Commitment,
                VanityID = vanityData.VanityID,
                Plans = vanityData.Plans,
                Vanity_Name = vanityData.Vanity_Name,
                Discountprice = vanityData.Discountprice,
                Promotions = vanityData.Promotions
            }).ToList(); ;

            return VanityDetailsResponse;
        }

        //1- calculate count of numbers should be fetched for each vanity depend on number of cards
        private async Task<bool> GetAvailableNumbersAndVanityDetails(int regId, StoreFrontTreeResponse tree, int numberCardTypeId)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = tree.List.SelectMany(x => x.SubCategoryList.SelectMany(y => y.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)))).ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Vanity = x,
                NumberOfCards = tree.List.SelectMany(s => s.SubCategoryList.SelectMany(y => y.Cards.Select(d => d.CardList.Where(v => v.Vanity == x)))).Count(),
            }).ToList();

        // calling avaialble and vanity details
        //var vanityDetails = GetVanityDetails(regId);
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbers(item, VanityDetailsResponse)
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
        // 2- calling numbers services
        private void GetNumbers(VanityNumbers item, VanityDetailsResponse vanityDetails)
        {
            AvaiableNumbersWithDetails withDetails = new AvaiableNumbersWithDetails();
            // var result = await GetAvailableNumbersByVanityAndNumberOfCards(item.Vanity, item.NumberOfCards);
            var result = Task.Run(async () => await GetAvailableNumbersByVanityAndNumberOfCards(item.Vanity, item.NumberOfCards));
        repeat:
            if (result.IsCompleted == false) goto repeat;
            withDetails.Vanity = item.Vanity;
            withDetails.avaiables = result.Result.AvailableNumbers.Select(c => new AvaiableNumbersForCards() { Number = c.MSISDN, Vanity = c.VanityLevel }).ToList();
            withDetails.Details = result.Result.AvailableNumbers.Any(r => r.VanityLevel == item.Vanity) ? vanityDetails : null;
            var dataForExtraDetails = vanityDetails.VanityDetailsDataContracts.Where(x => x.VanityID == item.Vanity).FirstOrDefault();
            withDetails.ExtraDetails = GetExtraDetailsForNumber(dataForExtraDetails.VanityID, dataForExtraDetails.Price, dataForExtraDetails.Discountprice);
            numbersData.Add(withDetails);
        }
        // 4- Get extra details for each card number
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
        // 5- Select one number of avaialable list and after use it in any card, remove it from the list
        private string GetNumberByVanity(int vanity)
        {
            string number = String.Empty;
            try
            {
                var numbersWithDetails = numbersData != null && numbersData.Count() > 0 && numbersData.Where(num => num.Vanity == vanity) != null && numbersData.Where(num => num.Vanity == vanity).FirstOrDefault() != null ? numbersData.Where(num => num.Vanity == vanity).FirstOrDefault() : null;
                if (numbersWithDetails != null)
                {
                    List<AvaiableNumbersForCards> numbersForCards = numbersWithDetails.avaiables;
                    number = numbersForCards != null && numbersForCards.Count() > 0 && numbersForCards.FirstOrDefault() != null && numbersForCards.FirstOrDefault().Number != null ? numbersForCards.FirstOrDefault().Number : string.Empty;
                    AvaiableNumbersForCards avaiableNumbers = numbersForCards.FirstOrDefault();
                    numbersData.Where(num => num.Vanity == vanity).FirstOrDefault().avaiables.Remove(avaiableNumbers);
                }
            }
            catch (Exception ex)
            {

                LP.WSC.Core.Logs.Logs.Information(ex.Message + ex.StackTrace, "store");
            }

            return number;
        }
        #endregion

        #region GetExtraDetails for each card
        private string GetExtraDetails(int CardTypeId, string planName, int vanity)
        {
            string details = null;
            try
            {
                if (CardTypeId == (int)FriendiCardTypes.PredefinedPlanBanner || CardTypeId == (int)VirginCardTypes.PredefinedPlanBanner)
                {
                    if (PredefinedPlanService != null)
                        details = JsonConvert.SerializeObject(PredefinedPlanService.Where(x => x.PredefinedPlanNameEn == planName));
                }
                else
                {
                    if (numbersData != null && numbersData.Count() > 0 && numbersData.Where(van => van.Vanity == vanity) != null && numbersData.Where(van => van.Vanity == vanity).FirstOrDefault() != null)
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

        async Task ParallelInvokeAsync(int RegId, StoreFrontTreeResponse storeFrontTreeResponse, int numberCardTypeId, bool pre, bool num)
        {
            Task plans, numbers;
            plans = this.CallPredefinedService(RegId);
            numbers = this.GetAvailableNumbersAndVanityDetails(RegId, storeFrontTreeResponse, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        async Task ParallelInvokeForHomePageWebCardsAsync(int RegId, GetWebHomePageCardsResponse homePageCardsResponse, int numberCardTypeId, bool pre, bool num)
        {
            Task plans, numbers;
            plans = this.CallPredefinedService(RegId);
            numbers = this.GetAvailableNumbersAndVanityDetailsForHomePageWebCards(RegId, homePageCardsResponse, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForHomePageWebCards(int regId, GetWebHomePageCardsResponse cards, int numberCardTypeId)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = cards.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)).ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Vanity = x,
                NumberOfCards = cards.Cards.Select(d => d.CardList.Where(v => v.Vanity == x)).Count(),
            }).ToList();

        // calling avaialble and vanity details
        //var vanityDetails = GetVanityDetails(regId);
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbers(item, VanityDetailsResponse)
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
            int brandId = Brands.Virgin.ToString() == brand ? (int)Brands.Virgin : (int)Brands.Friendi;
            // calling StoreFront to get tree
            StoreFrontTreeResponse storeFrontTreeResponse = new StoreFrontTreeResponse();
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    storeFrontTreeResponse = client.GetStoreFrontTree(brandId);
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

            bool GetNumbers = default;

            if (isTreeHasNumberCard)
                GetVanityDetails(RegId);


            // var task = Task.Run(async () => await ParallelInvokeAsync(RegId, storeFrontTreeResponse, numberCardTypeId, isTreeHasPlanCard, isTreeHasNumberCard));

            ParallelInvokeAsync(RegId, storeFrontTreeResponse, numberCardTypeId, isTreeHasPlanCard, isTreeHasNumberCard);

            //Parallel.Invoke(
            //        () => PredefinedPlanService = storeFrontTreeResponse.List.Any(x => x.SubCategoryList.Any(y => y.Cards.Any(d => d.CardList.Any(v => v.CardTypeId == preCardTypeId)))) ? CallPredefinedService(RegId) : new List<PredefinedPlan>(),
            //        () => GetNumbers = isTreeHasNumberCard ? GetAvailableNumbersAndVanityDetails(RegId, storeFrontTreeResponse, numberCardTypeId) : default
            //    );


            response.MainCategoryList = storeFrontTreeResponse.List.OrderBy(mainOrder => mainOrder.Order).Select(main => new DataContract.MainCategory()
            {
                Name = main.Name,
                Order = main.Order,
                DeepLink = main.DeeplLink,
                SubCategoryList = main.SubCategoryList.OrderBy(sub => sub.Order).Select(sub => new DataContract.SubCategory()
                {
                    Name = sub.Name,
                    Order = sub.Order,
                    CTA = sub.CTA,
                    Cards = sub.Cards.OrderBy(card => card.Order).Select(card => new DataContract.Card()
                    {
                        Order = card.Order,
                        Shape = card.CardShape,
                        CardList = card.CardList.OrderBy(de => de.Order).Select(detail => new CardDetails()
                        {
                            CTA = detail.CTA,
                            Description1 = detail.Description1,
                            Description2 = detail.Description2,
                            ImageSize = detail.ImageSize,
                            PlanName = detail.PlanName,
                            ProductCode = detail.ProductCode,
                            Title = detail.Title,
                            PlanType = detail.PlanType,
                            Number = detail.CardTypeId == (int)FriendiCardTypes.NumbersBanner || detail.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(detail.Vanity) : null,
                            Order = detail.Order,
                            WebImage = detail.WebImage,
                            Type = detail.Type,
                            SimType = GetSimType(RegId),
                            DigitalServices = detail.NameListForDigitalServices != null && detail.NameListForDigitalServices.Count() > 0 ? detail.NameListForDigitalServices?.Select(service => new Details() { Name = service }).ToList() : null,
                            ExtraDetails = GetExtraDetails(detail.CardTypeId, detail.PlanName, detail.Vanity),
                        }).ToList()
                    }).ToList()
                }).ToList()
            }).ToList();


            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;


            #region extra details for numbers
            //ExtraDetails extraForNumber = new ExtraDetails()
            //{
            //    Vanity = 0,
            //    OriginalPrice = 0,
            //    DiscountedPrice = 0,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,
            //};
            //ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            //{
            //    Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
            //    GBs = new Mesurment() { Value = 85899345920, Unit = "bytes" },
            //    SubscriptionPeriod = 30,
            //    OriginalPrice = 215,
            //    DiscountedPrice = 215,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,
            //    OfferDetails = new List<Details>
            //     {
            //            new Details(){  Name="Multi3M50Discount"},
            //     }
            //};
            //ExtraDetails extraForNumber2 = new ExtraDetails()
            //{
            //    Vanity = 0,
            //    OriginalPrice = 0,
            //    DiscountedPrice = 0,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,
            //};
            //ExtraDetails extraForValueNumber = new ExtraDetails()
            //{
            //    Vanity = 1,
            //    OriginalPrice = 80,
            //    DiscountedPrice = 40,
            //    DiscountPercentage = 50,
            //    DiscountAmount = 40,

            //};
            //ExtraDetails extraForRareNumber = new ExtraDetails()
            //{
            //    Vanity = 2,
            //    OriginalPrice = 400,
            //    DiscountedPrice = 0,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,

            //};
            //ExtraDetails extraForLegendaryNumber = new ExtraDetails()
            //{
            //    Vanity = 4,
            //    OriginalPrice = 200,
            //    DiscountedPrice = 0,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,

            //};
            //ExtraDetails extraForExoticNumber = new ExtraDetails()
            //{
            //    Vanity = 4,
            //    OriginalPrice = 2000,
            //    DiscountedPrice = 0,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,

            //};
            #endregion

            #region stubs v1


            //return new CategoryListResponse()
            //{
            //    Response = (new ValidationMsg())[ResponseCode.Success].Result,

            //    //    MainCategoryList = new List<MainCategory>()
            //    //    {
            //    //         new MainCategory(){
            //    //          Name = "Plans",
            //    //          Order=1,

            //    //          SubCategoryList=new List<SubCategory>()
            //    //          {
            //    //              // SliderBanner ( DefaultBanner + Predefined plan banner) + VerticalCard(PredefinedPlanBanner) + VerticalCard(CustomizedPlanBanner) + HorizontalCard(CustomizedPlanBanner)
            //    //              new SubCategory(){

            //    //                  Name="Handpicked plans for you",
            //    //                  //Description=String.Empty,
            //    //                  Order=1,
            //    //                  CTA="CTA",
            //    //                  Cards=new List<Card>()
            //    //                  {

            //    //                     new Card()
            //    //                      {
            //    //                          Order=1,
            //    //                          Shape="SliderBanner",

            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="CustomizedPlanBanner",
            //    //                                  ImageSize="Small",//??
            //    //                                  Title="Create your plan",
            //    //                                  Description1 = "lorem ipsum is simply dummy text for printing and typesetting industry.",
            //    //                                  Order=1,
            //    //                                  CTA="Create your plan",
            //    //                              },
            //    //                               new CardDetails()
            //    //                              {
            //    //                                  //general values for store front
            //    //                                  Type="PredefinedPlanBanner",// store front
            //    //                                  PlanName="Super215New",//store front
            //    //                                  ImageSize="Small",
            //    //                                  WebImage =true,
            //    //                                  DigitalServices=new List<Details>//sf
            //    //                                  {
            //    //                                         new Details(){  Name="Anghami"},
            //    //                                         new Details(){  Name="OSN"},
            //    //                                         new Details(){  Name="StarzPlay"},

            //    //                                     },
            //    //                                    Order=2,//sf
            //    //                                    CTA="PredefinedSpecificPlan",
            //    //                                     EsimType="",
            //    //                                     ProductCode=1,
            //    //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //    //                              }

            //    //                          }
            //    //                      },
            //    //                     // VerticalCard(PredefinedPlanBanner)
            //    //                     new Card()
            //    //                      {
            //    //                          Order =2,
            //    //                          Shape="VerticalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  //general values for store front
            //    //                                  Type="PredefinedPlanBanner",// store front
            //    //                                  PlanName="Super215New",//store front
            //    //                                  ImageSize="Small",
            //    //                                  WebImage =true,
            //    //                                  DigitalServices=new List<Details>//sf
            //    //                                  {
            //    //                                         new Details(){  Name="Anghami"},
            //    //                                         new Details(){  Name="OSN"},
            //    //                                         new Details(){  Name="StarzPlay"},

            //    //                                  },
            //    //                                  Order=1,//sf
            //    //                                  CTA="PredefinedSpecificPlan",
            //    //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //    //                              }

            //    //                          }
            //    //                     },   
            //    //                     // VerticalCard(PredefinedPlanBanner)
            //    //                     new Card()
            //    //                      {
            //    //                          Order=3,
            //    //                          Shape="VerticalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  //general values for store front
            //    //                                  Type="CustomizedPlanBanner",// store front
            //    //                                  Title="Create your custom plan",
            //    //                                  Description1="Create your custom plan",
            //    //                                  //Description2="",
            //    //                                  Order=1,

            //    //                              }

            //    //                          }
            //    //                      },
            //    //                   // HorizontalCard(CustomizedPlanBanner)

            //    //                            new Card()
            //    //                      {
            //    //                          Order=4,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  //general values for store front
            //    //                                  Type="CustomizedPlanBanner",// store front
            //    //                                  Title="Create your custom plan",
            //    //                                  Description1="Create your custom plan",
            //    //                                  Description2="Create your custom plan",
            //    //                                  Order=1,

            //    //                              }

            //    //                          }

            //    //}
            //    //                   },
            //    //              },
            //    //              // HorizontalCard ( PredefinedPlanBanner)
            //    //              new SubCategory()
            //    //              {
            //    //                  Name="E-SIM - only plans",
            //    //                  //Description=String.Empty,
            //    //                  Order=2,
            //    //                   CTA="CTA",
            //    //                  Cards=new List<Card>()
            //    //                  {
            //    //                      new Card()
            //    //                      {
            //    //                          Order = 1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  //general values for store front
            //    //                                  Type="PredefinedPlanBanner",// store front
            //    //                                  PlanName="Super215New",//store front
            //    //                                  ImageSize="Small",
            //    //                                  WebImage =true,

            //    //                                     DigitalServices=new List<Details>//sf
            //    //                                  {
            //    //                                         new Details(){  Name="Anghami"},
            //    //                                         new Details(){  Name="OSN"},
            //    //                                         new Details(){  Name="StarzPlay"},

            //    //                                     },
            //    //                                     EsimType="",
            //    //                                     ProductCode=1,
            //    //                                    Order=1,//sf
            //    //                                    CTA="PredefinedSpecificPlan",
            //    //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //    //                              }
            //    //                      },

            //    //                      },


            //    //                   },
            //    //              }
            //    //          },

            //    //          },
            //    //          new MainCategory(){
            //    //          Name = "Numbers",
            //    //          Order=2,

            //    //           SubCategoryList=new List<SubCategory>()
            //    //          {
            //    //              // SwipeCard + DefaultBanner
            //    //              new SubCategory()
            //    //              {
            //    //                 // Name= String.Empty,
            //    //                 // Description=String.Empty,
            //    //                  CTA="CTA",
            //    //                  Order=1,

            //    //                  Cards=new List<Card>()
            //    //                  {
            //    //                       new Card()
            //    //                      {
            //    //                          Order=1,
            //    //                          Shape="SwipeCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="DefaultBanner",
            //    //                                  ImageSize="Small",
            //    //                                  Description1 = "Bring your own number",
            //    //                                  Order=1,
            //    //                                  CTA="Select number"
            //    //                              },
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="DefaultBanner",
            //    //                                  ImageSize="Small",
            //    //                                  Title="Generate number",
            //    //                                  Description1 = "we will pick fancy number only for you",
            //    //                                  Order=2,
            //    //                                  CTA="Generate number"

            //    //                              },
            //    //                            // offers banners

            //    //                          }
            //    //                      }
            //    //                       ,



            //    //                      }
            //    //               },
            //    //              //Basic Numbers HorizontalCard + NumberBanner + DefaultBanner
            //    //              new SubCategory(){

            //    //                  Name="Basic Numbers",
            //    //                  //Description=String.Empty,
            //    //                  Order = 2,
            //    //                  CTA="CTA",
            //    //                  Cards =new List<Card>()
            //    //                 {
            //    //                      new Card()
            //    //                      {
            //    //                          Order=1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Basic Number",
            //    //                                  Number = "0575676523",
            //    //                                  Order=1,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForNumber),
            //    //                                  CTA="confirmation pop-up",
            //    //                              }
            //    //                          }
            //    //                      },
            //    //                       new Card()
            //    //                      {
            //    //                          Order=2,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {

            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Basic Number",
            //    //                                  Number = "0575676523",
            //    //                                  Order=2,
            //    //                                                                                CTA="confirmation pop-up",

            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForNumber)

            //    //                              }

            //    //                          }
            //    //                      },
            //    //                        new Card()
            //    //                      {
            //    //                          Order=3,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="DefaultBanner",
            //    //                                  ImageSize="Large",
            //    //                                  Title="0575676523",
            //    //                                  Description1 = "we picked this fancy number only for you. Hope you like it.",
            //    //                                  Order=3,
            //    //                                  CTA = "Select number"


            //    //                              }

            //    //                          }
            //    //                        }
            //    //                  },
            //    //              },
            //    //              //Value Numbers HorizontalCard + NumberBanner
            //    //              new SubCategory()
            //    //              {
            //    //                  Name="Value Numbers",
            //    //                  Description="Get 1 month 4GB & 50min Free (worth 140 SR)",
            //    //                  CTA="CTA",
            //    //                  Order=3,

            //    //                  Cards=new List<Card>()
            //    //                  {

            //    //                        new Card()
            //    //                      {
            //    //                            Order=1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Value Number",
            //    //                                  Number = "0575438877",
            //    //                                  Order=1,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
            //    //                                  CTA="confirmation pop-up",

            //    //                              }
            //    //                          }

            //    //                      },
            //    //                           new Card()
            //    //                      {
            //    //                          Order =2,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Value Number",
            //    //                                  Number = "0575438877",
            //    //                                  Order=2,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
            //    //                                  CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                           },

            //    //                      }
            //    //               },
            //    //              //Value Numbers HorizontalCard + NumberBanner 
            //    //              new SubCategory()
            //    //              {
            //    //                  Name="Rare Numbers",
            //    //                  Description="Get 2 month 40 GB & 50min Free (worth 212 SR)",
            //    //                  Order=4,

            //    //                  CTA="CTA",

            //    //                  Cards=new List<Card>()
            //    //                  {

            //    //                        new Card()
            //    //                      {
            //    //                            Order=1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Rare Number",
            //    //                                  Number = "0575676556",
            //    //                                  Order=1,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
            //    //                                  CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                      }
            //    //                        ,
            //    //                         new Card()
            //    //                      {Order = 2,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {

            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Rare Number",
            //    //                                  Number = "0575676556",
            //    //                                  Order=2,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
            //    //                                                                                CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                      }
            //    //                        ,
            //    //                      }
            //    //               },
            //    //              //Legendary Numbers HorizontalCard + NumberBanner
            //    //              new SubCategory()
            //    //              {
            //    //                  Name="Legendary Numbers",
            //    //                  Description="Get 3 month 40 GB & 50min Free (worth 318 SR)",
            //    //                  Order=5,
            //    //                   CTA="CTA",

            //    //                  Cards=new List<Card>()
            //    //                  {

            //    //                        new Card()
            //    //                      {Order = 1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Legendary Number",
            //    //                                  Number = "0575438877",
            //    //                                  Order=1,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //    //                                  CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                      }
            //    //                        ,
            //    //                           new Card()
            //    //                      {Order = 2,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {

            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Legendary Number",
            //    //                                  Number = "0575438877",
            //    //                                  Order=2,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //    //                                  CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                      }
            //    //                        ,
            //    //                      }
            //    //               },
            //    //               //Exotic Numbers HorizontalCard + NumberBanner
            //    //              new SubCategory()
            //    //              {
            //    //                  Name="Exotic Numbers",
            //    //                  Description="Get 3 month 6 GB & 120min Free (worth 379 SR)",
            //    //                  Order=6,
            //    //                                                CTA="CTA",

            //    //                  Cards=new List<Card>()
            //    //                  {

            //    //                        new Card()
            //    //                      { Order = 1,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {
            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Exotic Number",
            //    //                                  Number = "0575585555",
            //    //                                  Order=1,
            //    //                                  CTA="confirmation pop-up",
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForExoticNumber)
            //    //                              },


            //    //                          }
            //    //                      }
            //    //                        ,
            //    //                           new Card()
            //    //                      {Order = 2,
            //    //                          Shape="HorizontalCard",
            //    //                          CardList=new List<CardDetails>
            //    //                          {

            //    //                              new CardDetails()
            //    //                              {
            //    //                                  Type="NumberBanner",
            //    //                                  Title="Exotic Number",
            //    //                                  Number = "0575585555",
            //    //                                  Order=2,
            //    //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //    //                                                                                CTA="confirmation pop-up",

            //    //                              }

            //    //                          }
            //    //                      }
            //    //                        ,

            //    //                      }
            //    //               },
            //    //          }
            //    //       },
            //    //    }
            //};
            #endregion
            #region stubs
            //return new CategoryListResponse()
            //{
            //    Response = (new ValidationMsg())[ResponseCode.Success].Result,

            //    MainCategoryList = new List<MainCategory>()
            //    {
            //         new MainCategory(){
            //          Name = "Plans",
            //          Order=1,

            //          SubCategoryList=new List<SubCategory>()
            //          {
            //              // SliderBanner ( DefaultBanner + Predefined plan banner) + VerticalCard(PredefinedPlanBanner) + VerticalCard(CustomizedPlanBanner) + HorizontalCard(CustomizedPlanBanner)
            //              new SubCategory(){

            //                  Name="Handpicked plans for you",
            //                  //Description=String.Empty,
            //                  Order=1,
            //                  CTA="CTA",
            //                  Cards=new List<Card>()
            //                  {

            //                     new Card()
            //                      {
            //                          Order=1,
            //                          Shape="SliderBanner",

            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="CustomizedPlanBanner",
            //                                  ImageSize="Small",//??
            //                                  Title="Create your plan",
            //                                  Description1 = "lorem ipsum is simply dummy text for printing and typesetting industry.",
            //                                  Order=1,
            //                                  CTA="Create your plan",
            //                              },
            //                               new CardDetails()
            //                              {
            //                                  //general values for store front
            //                                  Type="PredefinedPlanBanner",// store front
            //                                  PlanName="Super215New",//store front
            //                                  ImageSize="Small",
            //                                  WebImage =true,
            //                                  DigitalServices=new List<Details>//sf
            //                                  {
            //                                         new Details(){  Name="Anghami"},
            //                                         new Details(){  Name="OSN"},
            //                                         new Details(){  Name="StarzPlay"},

            //                                     },
            //                                    Order=2,//sf
            //                                    CTA="PredefinedSpecificPlan",
            //                                     EsimType="",
            //                                     ProductCode=1,
            //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //                              }

            //                          }
            //                      },
            //                     // VerticalCard(PredefinedPlanBanner)
            //                     new Card()
            //                      {
            //                          Order =2,
            //                          Shape="VerticalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  //general values for store front
            //                                  Type="PredefinedPlanBanner",// store front
            //                                  PlanName="Super215New",//store front
            //                                  ImageSize="Small",
            //                                  WebImage =true,
            //                                  DigitalServices=new List<Details>//sf
            //                                  {
            //                                         new Details(){  Name="Anghami"},
            //                                         new Details(){  Name="OSN"},
            //                                         new Details(){  Name="StarzPlay"},

            //                                  },
            //                                  Order=1,//sf
            //                                  CTA="PredefinedSpecificPlan",
            //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //                              }

            //                          }
            //                     },   
            //                     // VerticalCard(PredefinedPlanBanner)
            //                     new Card()
            //                      {
            //                          Order=3,
            //                          Shape="VerticalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  //general values for store front
            //                                  Type="CustomizedPlanBanner",// store front
            //                                  Title="Create your custom plan",
            //                                  Description1="Create your custom plan",
            //                                  //Description2="",
            //                                  Order=1,

            //                              }

            //                          }
            //                      },
            //                   // HorizontalCard(CustomizedPlanBanner)

            //                            new Card()
            //                      {
            //                          Order=4,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  //general values for store front
            //                                  Type="CustomizedPlanBanner",// store front
            //                                  Title="Create your custom plan",
            //                                  Description1="Create your custom plan",
            //                                  Description2="Create your custom plan",
            //                                  Order=1,

            //                              }

            //                          }

            //}
            //                   },
            //              },
            //              // HorizontalCard ( PredefinedPlanBanner)
            //              new SubCategory()
            //              {
            //                  Name="E-SIM - only plans",
            //                  //Description=String.Empty,
            //                  Order=2,
            //                   CTA="CTA",
            //                  Cards=new List<Card>()
            //                  {
            //                      new Card()
            //                      {
            //                          Order = 1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  //general values for store front
            //                                  Type="PredefinedPlanBanner",// store front
            //                                  PlanName="Super215New",//store front
            //                                  ImageSize="Small",
            //                                  WebImage =true,

            //                                     DigitalServices=new List<Details>//sf
            //                                  {
            //                                         new Details(){  Name="Anghami"},
            //                                         new Details(){  Name="OSN"},
            //                                         new Details(){  Name="StarzPlay"},

            //                                     },
            //                                     EsimType="",
            //                                     ProductCode=1,
            //                                    Order=1,//sf
            //                                    CTA="PredefinedSpecificPlan",
            //                                    ExtraDetails=JsonConvert.SerializeObject(PredefinedPlanService.Where(x=>x.PredefinedPlanNameEn=="Super215New")),

            //                              }
            //                      },

            //                      },


            //                   },
            //              }
            //          },

            //          },
            //          new MainCategory(){
            //          Name = "Numbers",
            //          Order=2,

            //           SubCategoryList=new List<SubCategory>()
            //          {
            //              // SwipeCard + DefaultBanner
            //              new SubCategory()
            //              {
            //                 // Name= String.Empty,
            //                 // Description=String.Empty,
            //                  CTA="CTA",
            //                  Order=1,

            //                  Cards=new List<Card>()
            //                  {
            //                       new Card()
            //                      {
            //                          Order=1,
            //                          Shape="SwipeCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="DefaultBanner",
            //                                  ImageSize="Small",
            //                                  Description1 = "Bring your own number",
            //                                  Order=1,
            //                                  CTA="Select number"
            //                              },
            //                              new CardDetails()
            //                              {
            //                                  Type="DefaultBanner",
            //                                  ImageSize="Small",
            //                                  Title="Generate number",
            //                                  Description1 = "we will pick fancy number only for you",
            //                                  Order=2,
            //                                  CTA="Generate number"

            //                              },
            //                            // offers banners

            //                          }
            //                      }
            //                       ,



            //                      }
            //               },
            //              //Basic Numbers HorizontalCard + NumberBanner + DefaultBanner
            //              new SubCategory(){

            //                  Name="Basic Numbers",
            //                  //Description=String.Empty,
            //                  Order = 2,
            //                  CTA="CTA",
            //                  Cards =new List<Card>()
            //                 {
            //                      new Card()
            //                      {
            //                          Order=1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Basic Number",
            //                                  Number = "0575676523",
            //                                  Order=1,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForNumber),
            //                                  CTA="confirmation pop-up",
            //                              }
            //                          }
            //                      },
            //                       new Card()
            //                      {
            //                          Order=2,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {

            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Basic Number",
            //                                  Number = "0575676523",
            //                                  Order=2,
            //                                                                                CTA="confirmation pop-up",

            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForNumber)

            //                              }

            //                          }
            //                      },
            //                        new Card()
            //                      {
            //                          Order=3,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="DefaultBanner",
            //                                  ImageSize="Large",
            //                                  Title="0575676523",
            //                                  Description1 = "we picked this fancy number only for you. Hope you like it.",
            //                                  Order=3,
            //                                  CTA = "Select number"


            //                              }

            //                          }
            //                        }
            //                  },
            //              },
            //              //Value Numbers HorizontalCard + NumberBanner
            //              new SubCategory()
            //              {
            //                  Name="Value Numbers",
            //                  Description="Get 1 month 4GB & 50min Free (worth 140 SR)",
            //                  CTA="CTA",
            //                  Order=3,

            //                  Cards=new List<Card>()
            //                  {

            //                        new Card()
            //                      {
            //                            Order=1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Value Number",
            //                                  Number = "0575438877",
            //                                  Order=1,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
            //                                  CTA="confirmation pop-up",

            //                              }
            //                          }

            //                      },
            //                           new Card()
            //                      {
            //                          Order =2,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Value Number",
            //                                  Number = "0575438877",
            //                                  Order=2,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
            //                                  CTA="confirmation pop-up",

            //                              }

            //                          }
            //                           },

            //                      }
            //               },
            //              //Value Numbers HorizontalCard + NumberBanner 
            //              new SubCategory()
            //              {
            //                  Name="Rare Numbers",
            //                  Description="Get 2 month 40 GB & 50min Free (worth 212 SR)",
            //                  Order=4,

            //                  CTA="CTA",

            //                  Cards=new List<Card>()
            //                  {

            //                        new Card()
            //                      {
            //                            Order=1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Rare Number",
            //                                  Number = "0575676556",
            //                                  Order=1,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
            //                                  CTA="confirmation pop-up",

            //                              }

            //                          }
            //                      }
            //                        ,
            //                         new Card()
            //                      {Order = 2,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {

            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Rare Number",
            //                                  Number = "0575676556",
            //                                  Order=2,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
            //                                                                                CTA="confirmation pop-up",

            //                              }

            //                          }
            //                      }
            //                        ,
            //                      }
            //               },
            //              //Legendary Numbers HorizontalCard + NumberBanner
            //              new SubCategory()
            //              {
            //                  Name="Legendary Numbers",
            //                  Description="Get 3 month 40 GB & 50min Free (worth 318 SR)",
            //                  Order=5,
            //                   CTA="CTA",

            //                  Cards=new List<Card>()
            //                  {

            //                        new Card()
            //                      {Order = 1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Legendary Number",
            //                                  Number = "0575438877",
            //                                  Order=1,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //                                  CTA="confirmation pop-up",

            //                              }

            //                          }
            //                      }
            //                        ,
            //                           new Card()
            //                      {Order = 2,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {

            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Legendary Number",
            //                                  Number = "0575438877",
            //                                  Order=2,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //                                  CTA="confirmation pop-up",

            //                              }

            //                          }
            //                      }
            //                        ,
            //                      }
            //               },
            //               //Exotic Numbers HorizontalCard + NumberBanner
            //              new SubCategory()
            //              {
            //                  Name="Exotic Numbers",
            //                  Description="Get 3 month 6 GB & 120min Free (worth 379 SR)",
            //                  Order=6,
            //                                                CTA="CTA",

            //                  Cards=new List<Card>()
            //                  {

            //                        new Card()
            //                      { Order = 1,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {
            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Exotic Number",
            //                                  Number = "0575585555",
            //                                  Order=1,
            //                                  CTA="confirmation pop-up",
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForExoticNumber)
            //                              },


            //                          }
            //                      }
            //                        ,
            //                           new Card()
            //                      {Order = 2,
            //                          Shape="HorizontalCard",
            //                          CardList=new List<CardDetails>
            //                          {

            //                              new CardDetails()
            //                              {
            //                                  Type="NumberBanner",
            //                                  Title="Exotic Number",
            //                                  Number = "0575585555",
            //                                  Order=2,
            //                                  ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
            //                                                                                CTA="confirmation pop-up",

            //                              }

            //                          }
            //                      }
            //                        ,

            //                      }
            //               },
            //          }
            //       },
            //    }
            //};
            #endregion
        }
        private string GetSimType(int regId)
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
            int preCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.PredefinedPlanBanner : (int)FriendiCardTypes.PredefinedPlanBanner;
            int numberCardTypeId = brandId == (int)Brands.Virgin ? (int)VirginCardTypes.NumbersBanner : (int)FriendiCardTypes.NumbersBanner;

            bool isThereNumberCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == numberCardTypeId));
            bool isTherePredefinedCard = cardsResponse.Cards.Any(x => x.CardList.Any(y => y.CardTypeId == preCardTypeId));

            bool GetNumbers = default;

            if (isThereNumberCard)
                GetVanityDetails(RegId);

            ParallelInvokeForHomePageWebCardsAsync(RegId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard);

            return new HomePageCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                HomePageCards = cardsResponse.Cards.Select(card => new DataContract.Card()
                {
                    Shape = card.Shape,
                    Order = card.Order,
                    CardList = card.CardList.Select(data => new CardDetails()
                    {
                        CTA = string.IsNullOrEmpty(data.CTA) ? null : data.CTA,
                        Description1 = String.IsNullOrEmpty(data.Description1) ? null : data.Description1,
                        Description2 = String.IsNullOrEmpty(data.Description2) ? null : data.Description2,
                        ImageSize = String.IsNullOrEmpty(data.ImageSize) ? null : data.ImageSize,
                        PlanName = String.IsNullOrEmpty(data.PlanName) ? null : data.PlanName,
                        ProductCode = data.ProductCode,
                        Title = String.IsNullOrEmpty(data.Title) ? null : data.Title,
                        PlanType = String.IsNullOrEmpty(data.PlanType) ? null : data.PlanType,
                        Number = data.CardTypeId == (int)FriendiCardTypes.NumbersBanner || data.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(data.Vanity) : null,
                        WebImage = data.WebImage,
                        Type = data.CardType,
                        SimType = GetSimType(RegId),
                        DigitalServices = data.NameListForDigitalServices?.Select(service => new Details() { Name = service }).ToList(),
                        ExtraDetails = GetExtraDetails(data.CardTypeId, data.PlanName, data.Vanity),
                    }).ToList()
                }).ToList()
            };

            #region stub
            //ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            //{
            //    Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
            //    GBs = new Mesurment() { Value = 85899345920, Unit = "milliseconds" },
            //    SubscriptionPeriod = 30,
            //    OriginalPrice = 215,
            //    DiscountedPrice = 215,
            //    DiscountPercentage = 0,
            //    DiscountAmount = 0,
            //    OfferDetails = new List<Details>
            //     {
            //            new Details(){  Name="Multi3M50Discount"},

            //     }


            //};
            //return new HomePageCardsResponse()
            //{
            //    Response = (new ValidationMsg())[ResponseCode.Success].Result,

            //    HomePageCards = new List<DataContract.Card>()
            //    {
            //        // HorizontalCard(PredefinedPlanBanner)
            //          new DataContract.Card()
            //          {
            //              Order =1,
            //              Shape="HorizontalCard",
            //              CardList=new List<CardDetails>
            //              {
            //                  new CardDetails()
            //                  {
            //                      //general values for store front
            //                      Type="PredefinedPlanBanner",// store front
            //                      PlanName="Super215New",//store front
            //                      ImageSize="Small",
            //                      WebImage =true,
            //                         DigitalServices=new List<Details>//sf
            //                      {
            //                             new Details(){  Name="Anghami"},
            //                             new Details(){  Name="OSN"},
            //                             new Details(){  Name="StarzPlay"},

            //                         },
            //                        Order=1,//sf
            //                        CTA="PredefinedSpecificPlan",
            //                        ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

            //                  }

            //              },
            //          },
            //        // SingleBanner(DefaultBanner)
            //          new DataContract.Card()
            //           {
            //               Order=2,
            //               Shape="HorizontalCard",
            //               CardList=new List<CardDetails>
            //               {
            //                   new CardDetails()
            //                   {
            //                       Type="DefaultBanner",
            //                       ImageSize="Large",
            //                       Title="Explore all plans",
            //                       Description1 = "Choose any plan you want for your number.",
            //                       CTA="Explore plans",
            //                       Order=1,
            //                   }

            //               }
            //    }
            //    }
            //};

            #endregion
        }
        async Task ParallelInvokeForChangePlanCardsAsync(int RegId, GetChangePlanCardsResponse getChangePlan, int numberCardTypeId, bool pre, bool num)
        {
            Task plans, numbers;
            plans = this.CallPredefinedService(RegId);
            numbers = this.GetAvailableNumbersAndVanityDetailsForChangePlanCards(RegId, getChangePlan, numberCardTypeId);

            await Task.WhenAll(pre ? plans : null, num ? numbers : null);
        }
        private async Task<bool> GetAvailableNumbersAndVanityDetailsForChangePlanCards(int regId, GetChangePlanCardsResponse cards, int numberCardTypeId)
        {
            List<VanityNumbers> numberOfCardsForEachVanity = new List<VanityNumbers>();
            var vanityList = cards.Cards.SelectMany(d => d.CardList.Where(b => b.CardTypeId == numberCardTypeId).Select(v => v.Vanity)).ToList();
            numberOfCardsForEachVanity = vanityList.Select(x => new VanityNumbers()
            {
                Vanity = x,
                NumberOfCards = cards.Cards.Select(d => d.CardList.Where(v => v.Vanity == x)).Count(),
            }).ToList();

        // calling avaialble and vanity details
        //var vanityDetails = GetVanityDetails(regId);
        checkNumbers:
            if (Parallel.ForEach(numberOfCardsForEachVanity, item =>
             GetNumbers(item, VanityDetailsResponse)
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
                GetVanityDetails(RegId);

            ParallelInvokeForChangePlanCardsAsync(RegId, cardsResponse, numberCardTypeId, isTherePredefinedCard, isThereNumberCard);

            return new ChangePlanCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                Cards = cardsResponse.Cards.Select(card => new DataContract.Card()
                {
                    Shape = card.Shape,
                    Order = card.Order,
                    CardList = card.CardList.Select(data => new CardDetails()
                    {
                        CTA = string.IsNullOrEmpty(data.CTA) ? null : data.CTA,
                        Description1 = String.IsNullOrEmpty(data.Description1) ? null : data.Description1,
                        Description2 = String.IsNullOrEmpty(data.Description2) ? null : data.Description2,
                        ImageSize = String.IsNullOrEmpty(data.ImageSize) ? null : data.ImageSize,
                        PlanName = String.IsNullOrEmpty(data.PlanName) ? null : data.PlanName,
                        ProductCode = data.ProductCode,
                        Title = String.IsNullOrEmpty(data.Title) ? null : data.Title,
                        PlanType = String.IsNullOrEmpty(data.PlanType) ? null : data.PlanType,
                        Number = data.CardTypeId == (int)FriendiCardTypes.NumbersBanner || data.CardTypeId == (int)VirginCardTypes.NumbersBanner ? GetNumberByVanity(data.Vanity) : null,
                        WebImage = data.WebImage,
                        Type = data.CardType,
                        SimType = GetSimType(RegId),
                        DigitalServices = data.NameListForDigitalServices?.Select(service => new Details() { Name = service }).ToList(),
                        ExtraDetails = GetExtraDetails(data.CardTypeId, data.PlanName, data.Vanity),
                    }).ToList()
                }).ToList()
            };
            #region Stub
            ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            {
                Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
                GBs = new Mesurment() { Value = 85899345920, Unit = "milliseconds" },
                SubscriptionPeriod = 30,
                OriginalPrice = 215,
                DiscountedPrice = 215,
                DiscountPercentage = 0,
                DiscountAmount = 0,
                OfferDetails = new List<Details>
                 {
                        new Details(){  Name="Multi3M50Discount"},

                 }


            };
            return new ChangePlanCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,

                Cards = new List<DataContract.Card>()
                                {
                                     new DataContract.Card()
                                                  {
                                                      Order =1,
                                                      Shape="HorizontalCard",
                                                      CardList=new List<CardDetails>
                                                      {
                                                          new CardDetails()
                                                          {
                                                              //general values for store front
                                                              Type="PredefinedPlanBanner",// store front
                                                              PlanName="Super215New",//store front
                                                              ImageSize="Small",
                                                              WebImage =true,
                                                                 DigitalServices=new List<Details>//sf
                                                              {
                                                                     new Details(){  Name="Anghami"},
                                                                     new Details(){  Name="OSN"},
                                                                     new Details(){  Name="StarzPlay"},

                                                                 },
                                                                Order=1,//sf
                                                                CTA="PredefinedSpecificPlan",
                                                                ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                                                          }

                                                      }
                                },
                                     new DataContract.Card()
                                                  {
                                                      Order=2,
                                                      Shape="HorizontalCard",
                                                      CardList=new List<CardDetails>
                                                      {
                                                          new CardDetails()
                                                          {
                                                              //general values for store front
                                                              Type="CustomizedPlanBanner",// store front
                                                              Title="Create your custom plan",
                                                              Description1="Create your custom plan",
                                                              Description2="Create your custom plan",
                                                              Order=1,

                                                          }

                                                      }

                            }
                }
            };
            #endregion
        }
    }
}
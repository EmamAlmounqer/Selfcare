using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.FamilyExtras.DataContract;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.Family.Cart.V3
{
    public class Cart
    {
        private string AddOnExpiryDate = ConfigurationManager.AppSettings["AddOnExpiryDate"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string FamilyESIMPrice = ConfigurationManager.AppSettings.Get("FamilyESIMPrice");
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];


        public List<FamilySimCard> GetNumberDetails(int RegId, string UIProcess, out bool isPlanPaid)
        {
            int responseCode = 0;
            string IOTProdactCode = string.Empty;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<FamilySimCard> response = new List<FamilySimCard>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            VanityLevels vanity = new VanityLevels();
            Threshold threshold = new Threshold();
            List<string> productcodes = new List<string>();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            int SubRegID = 0;
            using (WSCEntities context = new WSCEntities())
            {
                using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    CustomerAgeRange oCustomerAgeRange = context.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == RegId);
                    if (UIProcess.Contains(','))
                    {

                        List<string> ProcessList = UIProcess.Split(',').ToList();

                        foreach (var Process in ProcessList)
                        {
                            if (Process.ToLower() == "family")
                            {
                                string ProductsCategory = oCustomerAgeRange.MainRegId == oCustomerAgeRange.SubRegId ? System.Configuration.ConfigurationManager.AppSettings["productAttribute"] : System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"];
                                POPlanServices POClient = new POPlanServices();
                                var POFamilyProdact = POClient.GetProductsByCategory(ProductsCategory);
                                var PO5GProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["5GAttribute"]);
                                productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                productcodes.AddRange(PO5GProdact.ConvertAll<string>(y => y.ProductCode.ToString()));

                                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == Process.ToLower());
                            }
                            else
                            {
                                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == Process.ToLower());
                                IOTProdactCode = product.ProductCode.ToString();
                                productcodes.Add(product.ProductCode.ToString());
                            }
                        }


                    }
                    else
                    {
                        Dictionary<string, string> processDic = new Dictionary<string, string>();
                        processDic.Add("OnBoardingSubflowName", UIProcess);
                        if (UIProcess.ToLower() == "family")
                        {


                            //if (oCustomerAgeRange != null)
                            //    ProductsCategory = oCustomerAgeRange.MainRegId == oCustomerAgeRange.SubRegId ? System.Configuration.ConfigurationManager.AppSettings["productAttribute"] : System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"];

                            if (oCustomerAgeRange != null && RegId == oCustomerAgeRange.SubRegId) // same email
                            {
                                string ProductsCategory = System.Configuration.ConfigurationManager.AppSettings["productAttribute"];
                                string Products5GCategory = System.Configuration.ConfigurationManager.AppSettings["5GAttribute"];
                                string RegularPostpaidCategory = System.Configuration.ConfigurationManager.AppSettings["RegularPostPaid"];
                                string RegularHBBCategory = System.Configuration.ConfigurationManager.AppSettings["RegularHBB"];

                                POPlanServices POClient = new POPlanServices();
                                var POFamilyProdact = POClient.GetProductsByCategory(ProductsCategory);
                                var PO5GProdact = POClient.GetProductsByCategory(Products5GCategory);
                                var POPostpaidProdact = POClient.GetProductsByCategory(RegularPostpaidCategory);
                                var POHBBProdact = POClient.GetProductsByCategory(RegularHBBCategory);

                                productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                productcodes.AddRange(PO5GProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                productcodes.AddRange(POPostpaidProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                productcodes.AddRange(POHBBProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                            }
                            else // different email
                            {
                                string familyCategory = System.Configuration.ConfigurationManager.AppSettings["productAttribute"];
                                string family5GCategory = System.Configuration.ConfigurationManager.AppSettings["Family5G"];
                                string familyPostpaidCategory = System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"];

                                POPlanServices POClient = new POPlanServices();
                                var familyProdact = POClient.GetProductsByCategory(familyCategory);
                                var family5GProdact = POClient.GetProductsByCategory(family5GCategory);
                                var familyPostpaidProdact = POClient.GetProductsByCategory(familyPostpaidCategory);

                                productcodes = familyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                productcodes.AddRange(family5GProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                productcodes.AddRange(familyPostpaidProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                            }

                        }
                        else
                        {
                            product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                            IOTProdactCode = product.ProductCode.ToString();
                            productcodes.Add(product.ProductCode.ToString());
                        }
                    }
                }

                Registration userReg = context.Registration.Where(reg => reg.ID == RegId && reg.IsActive == true).FirstOrDefault();
                var numbersForOwner = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(x.ProductCode)).ToList<Booked_Numbers>();
                CustomerAgeRange _subAccount = context.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == RegId);
                UserSelectedPlan SelectedPlan = null;
                if (_subAccount != null)
                {
                    SubRegID = (int)_subAccount.SubRegId;
                    SelectedPlan = context.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == _subAccount.SubRegId);
                }
                else
                {
                    SelectedPlan = context.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == RegId);
                }

                isPlanPaid = (SelectedPlan != null && SelectedPlan.ServicePaymentId != null && SelectedPlan.ServicePaymentId > 0 && Convert.ToBoolean(SelectedPlan.ServicePayment.IsConfirmed));
                if (numbersForOwner.Count > 0)
                {
                    numbers.AddRange(numbersForOwner);
                }
                List<int> numbersforAccess = context.Access.Where(z => z.RegID == RegId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (numbersforAccess.Count > 0)
                {
                    numbersWitheAcces = context.Booked_Numbers/*.Include("Registration")*/.Where(y => numbersforAccess.Contains(y.ID) && ((y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber) && productcodes.Contains(y.ProductCode)) && y.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
                    if (numbersWitheAcces.Count > 0)
                    {
                        numbers.AddRange(numbersWitheAcces);
                    }
                }
                foreach (Booked_Numbers number in numbers)
                {
                    var Access = context.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1);
                    threshold = context.Threshold.FirstOrDefault(x => x.BookedNumberID == number.ID && x.IsActive == 1);
                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    UserSelectedAddOns userAddon = new UserSelectedAddOns();
                    UserSelectedAddOnsDetails userAddonDetails = null;
                    userAddon = context.UserSelectedAddOns.FirstOrDefault(x => x.RegID == number.RegId && x.ProcessID == 2 && number.ID == x.BookedNumberId);
                    if (userAddon != null)
                    {
                        userAddonDetails = context.UserSelectedAddOnsDetails.FirstOrDefault(x => x.UserSelectedAddOnID == userAddon.ID);
                    }
                    FamilySimCard bookedNumber = new FamilySimCard();
                    if (Access != null)
                    {
                        bookedNumber.Name = Access.TagName;
                    }
                    else
                    {
                        bookedNumber.Name = number.TagName;
                    }
                    //get selected plan for the number , if no selected plans , get default plans based on productcode
                    bookedNumber.SavedPlans = GetPlans(number, number.ProductCode, out responseCode);
                    bookedNumber.Extras = null;//GetExtras(number, number.ProductCode, out responseCode);
                    isPlanPaid = bookedNumber.SavedPlans.Any(x => x.IsPlanPaid);
                    //if isPaid is true , the SimPrice must = 0 and DevicePrice = 0 //isPaid it true if ESimDetails.IsValid = true where BookedNumberID = number.ID
                    bool isPaid = context.ESimDetails.Any(x => (x.IsValid == true && x.BookedNumberID == number.ID) || (x.IsESIM == true && x.BookedNumberID == number.ID && x.IsValid == true));
                    bool IsEsim = context.ESimDetails.Any(x => x.IsESIM == true && x.BookedNumberID == number.ID && x.IsValid == true);
                    bookedNumber.SimPrice = isPaid ? 0 : decimal.Parse(ConfigurationManager.AppSettings["FamilySIMPrice"]);
                    if (IsEsim) bookedNumber.SimPrice = decimal.Parse(ConfigurationManager.AppSettings["FamilyESIMPrice"]);

                    bookedNumber.IsEsim = IsEsim;
                    bookedNumber.MSISDN = number.BookedNumber;
                    bookedNumber.BookingCode = number.NumberBookingCode;
                    bookedNumber.VanityId = vanity.VanityID;
                    bookedNumber.IsMNP = number.IsMNP;
                    bookedNumber.IsNumberPaid = number.ServicePaymentId != null && number.ServicePaymentId > 0;
                    bookedNumber.ProductCategory = UIProcess;
                    if (IOTProdactCode != string.Empty && number.ProductCode == IOTProdactCode)
                    {
                        bookedNumber.DeviceToken = userReg.TrackingToken;
                        bookedNumber.DevicePrice = isPaid ? 0 : (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0);
                    }

                    //if (number != null && number.RegId == RegId && product != null && !(product?.ProductAttributes?.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree") != null ? bool.Parse(product?.ProductAttributes?.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree").Value) : false) && vanity.Price == 0)
                    //{
                    //    bookedNumber.NumberPrice = vanity.PriceWithoutPlan;
                    //}
                    //else if (number != null && number.RegId != RegId && product != null && !(product?.ProductAttributes?.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product?.ProductAttributes?.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanity.Price == 0)
                    //{
                    //    bookedNumber.NumberPrice = vanity.PriceWithoutPlan;
                    //}
                    //else
                    //{
                    bookedNumber.NumberPrice = vanity.Price;
                    bookedNumber.NumberDiscountedPrice = VanityDiscountedPriceCalculation(SubRegID != 0 ? SubRegID : userReg.ID, vanity, number, vanity.Price);
                    //}
                    if (userAddonDetails != null && threshold != null)
                    {
                        bookedNumber.IsMonthlyTopup = true;
                        bookedNumber.Allowance = Convert.ToDecimal(userAddonDetails.Value);
                        bookedNumber.total = bookedNumber.NumberDiscountedPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                        bookedNumber.totalWithoutDisc = bookedNumber.NumberPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                    }
                    else if (userAddonDetails != null || Convert.ToBoolean(ConfigurationManager.AppSettings["IsKWT"]))
                    {
                        bookedNumber.IsMonthlyTopup = false;
                        bookedNumber.Allowance = Convert.ToDecimal(userAddonDetails?.Value);
                        bookedNumber.total = bookedNumber.NumberDiscountedPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;

                        bookedNumber.totalWithoutDisc = bookedNumber.NumberPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                    }
                    else
                    {
                        bookedNumber.IsMonthlyTopup = false;
                        bookedNumber.Allowance = 0;
                        if (IsEsim)
                        {/****/
                            bookedNumber.total = bookedNumber.SimPrice + bookedNumber.DevicePrice + bookedNumber.NumberDiscountedPrice;
                            bookedNumber.totalWithoutDisc = bookedNumber.SimPrice + bookedNumber.DevicePrice + bookedNumber.NumberPrice;
                        }
                        else
                        {
                            bookedNumber.total = bookedNumber.NumberDiscountedPrice + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                            bookedNumber.totalWithoutDisc = bookedNumber.NumberPrice + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                        }


                    }
                    //DateTime ModifyBookingExpiryDate = (DateTime)number.BookingExpiryDate;
                    //ModifyBookingExpiryDate = Intervalfun(AddOnExpiryDate, (DateTime)number.BookingExpiryDate);
                    //if (number.BookingExpiryDate > DateTime.Now && ModifyBookingExpiryDate > DateTime.Now)
                    //{
                    //    var dbExpiryDateFornumbers = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == number.BookedNumber && x.ReservationStatus == 1 && x.ID == number.ID);

                    //    dbExpiryDateFornumbers.BookingExpiryDate = ModifyBookingExpiryDate;
                    //    context.SaveChanges();
                    //}
                    response.Add(bookedNumber);
                }
            }
            return response;
        }

        private DateTime Intervalfun(string resarvationPeriod, DateTime ExpiryDate)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = ExpiryDate;
            ExpiryreservationDate = ExpiryDate.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        //private List<SavedPlan> GetPlans(Booked_Numbers Number, string ProductCode)
        //{
        //    WSCEntities context = new WSCEntities();
        //    //check user Select plan 
        //    List<int> ListIDs = new List<int>();
        //    UserSelectedPlan PlanDetails = context.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == Number.ID && x.RegId == Number.RegId);
        //    if (PlanDetails != null)
        //    {
        //        ListIDs = PlanDetails.SubscriptionTypeIDs.ToIntegerList();
        //    }

        //    int RenewalPolicyServiceTypesCounter = 0;
        //    ExternalProductAPIsClient ProductClinet = new ExternalProductAPIsClient();
        //    LP.WSC.Core.ExternalProductAPIs.Product ProductDtails = ProductClinet.GetProductDetailsByCode(int.Parse(ProductCode));
        //    foreach (var renewalPolicy in ProductDtails.RenewalPolicy)
        //    {
        //        RenewalPolicyServiceTypesCounter = renewalPolicy.RenewalPolicyServiceTypes.Count();
        //    }
        //    ResultCode resultCode = null;
        //    List<Core.POPlanServices.Service> plans = null;
        //    using (POPlanServices client1 = new POPlanServices())
        //    {

        //        //MSISDN = Number.BookedNumber.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + Number.BookedNumber;
        //        if (PlanDetails != null)
        //        {
        //            plans = client1.GetServices(new ServiceRequest { ServiceIds = ListIDs }, out resultCode);
        //        }
        //        else
        //        {
        //            plans = client1.GetServices(new ServiceRequest { MSISDN = Number.BookedNumber, ServiceTypes = null, ProductCode = int.Parse(ProductCode) }, out resultCode);
        //        }


        //        //if (plans.Count == 0)
        //        //{
        //        //	plans = client1.GetServices(new ServiceRequest { ServiceTypes = null, ProductCode = int.Parse(ProductCode) }, out resultCode);
        //        //}
        //        if (RenewalPolicyServiceTypesCounter != plans.Count)
        //        {
        //            plans = new List<Core.POPlanServices.Service>();
        //        }
        //        plans.RemoveAll(x => x.ServiceType == LP.WSC.Core.POPlanServices.eServiceType.SERVICE_CHARGE);
        //    }
        //    ////List<int> ListIDs = new List<int>();
        //    //if (ListIDs.Count == 0)
        //    //{
        //        foreach (var plan in plans)
        //        {
        //            ListIDs.Add((int)(plan.ServiceType));
        //        }
        //    //}
        //    ListIDs = ListIDs.Distinct().ToList();

        //    List<LP.WSC.DataAccess.PlanType> plantypes = context.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
        //    return plans.Select(x => new SimPlan
        //    {
        //        AdjustmentReason = x.AdjustmentReason,
        //        AllowMultiple = x.AllowMultiple,
        //        ChargingType = x.ChargingType,
        //        Cost = x.Cost,
        //        CostVATExc = x.CostVATExc,
        //        CounterId = x.CounterId,
        //        CounterTypeName = x.CounterTypeName,
        //        CountryCode = x.CountryCode,
        //        Currency = x.Currency,
        //        CustomerServiceName = x.CustomerServiceName,
        //        DurationInDays = x.DurationInDays,
        //        EventId = x.EventId,
        //        ExtensionData = x.ExtensionData,
        //        GLCode = x.GLCode,
        //        Id = x.Id,
        //        InitialValue = x.InitialValue,
        //        INStructure = x.INStructure,
        //        IsActive = x.IsActive,
        //        Name = x.Name,
        //        Promotions = x.Promotions,
        //        RoamingRateType = x.RoamingRateType,
        //        ServiceCategory = x.ServiceCategory,
        //        ServiceType = (int)x.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)x.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)x.ServiceType).Name.ToString() : x.ServiceType.ToString(),
        //        Unit = Enum.GetName(typeof(Core.ExternalProductAPIs.eMeasurementUnit), x.Unit),
        //        UnlimitedPresentation = x.UnlimitedPresentation,
        //        USSDCode = x.USSDCode,
        //        VATPercentage = x.VATPercentage,
        //        VisibilityRole = x.VisibilityRole,
        //        ZoneId = x.ZoneId,
        //        ZoneIds = x.ZoneIds,
        //        ZoneName = x.ZoneName,
        //        Zones = x.Zones
        //    }).ToList();
        //}

        public List<SavedPlan> GetPlans(Booked_Numbers Number, string ProductCode, out int responseCode)
        {
            List<int> planID;
            var userSelectedPlan = new UserSelectedPlan();
            int RegID = Number.RegId ?? 0;
            string SRegID = Number.RegId.ToString();
            var UserSelectedBundle = new UserSelectedBundle();
            //isPlansPaid = false;
            SubscriptionType SubscriptionTypeobj = new SubscriptionType();
            SavedPlan result = new SavedPlan();
            result.Promotion = null;
            PlanPrice planprice = null;
            string Channelid = (string)HttpClientContext.Get("ChannelID");
            string planCode = string.Empty;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            if (RegID == 0 && string.IsNullOrWhiteSpace(deviceId))
            {
                responseCode = 3;
                return new List<SavedPlan>();
            }

            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
                if (registration != null && !string.IsNullOrEmpty(registration.ProductCode))
                    result.ProductCode = Number.ProductCode;

                userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID && x.BookedNumberId == Number.ID);
                UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == SRegID);
                //isPlansPaid = db.ServicePayment.Any(x => x.ID == userSelectedPlan.ServicePaymentId && x.PaymentStatus ==  (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed && x.IsConfirmed == true);

                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                //if (bookednumber != null && bookednumber.PromotionID != null)
                //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                if (userSelectedPlan != null /*&& userSelectedPlan.IsPlanPaid==false*/)
                {
                    result.IsPlanPaid = userSelectedPlan.ServicePaymentId != null && userSelectedPlan.ServicePaymentId > 0 && Convert.ToBoolean(userSelectedPlan.ServicePayment.IsConfirmed);
                    result.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID);
                    string IsSelected = "true";
                    using (POPlanServices Client = new POPlanServices())
                    {
                        var productCode = Client.GetProductCode(RegID);
                        Promotion promotion = new Promotion();
                        ResultCode priceResultCode;

                        //List<OffersDetail_preprod> list = db.OffersDetail_preprod.ToList();
                        List<PromoCode> PromoCodes = db.PromoCode.ToList();
                        List<CustomersOffers> ApplayedOffer = null;
                        List<PromoForLater> BTLPromotion = null;
                        List<PromotionRequest> Promotions = new List<PromotionRequest>();
                        if (bookednumber != null)
                        {
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID && (x.BookedNumberId == bookednumber.ID || x.BookedNumberId == null)).ToList();
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == RegID && x.BookedNumberID == bookednumber.ID && x.IsReserved == true).ToList();
                            productCode = Convert.ToInt16(bookednumber.ProductCode);

                        }


                        if ((ApplayedOffer != null && ApplayedOffer.Count > 0)/*|| (BTLPromotion!=null && BTLPromotion.Count>0)*/)
                        {
                            Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                            ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true && x.BookedNumberID == bookednumber.ID);
                            if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                            {
                                foreach (var promo in ApplayedOffer)
                                {
                                    //OffersDetail_preprod Offerdetails = list.FirstOrDefault(x => x.PromotionId == promo.PromotionId && x.PluginCode == promo.PluginCode);



                                    PromoCode Promodetails = PromoCodes.FirstOrDefault(x => x.PromoID == promo.PromotionId && x.ExpiryDate > DateTime.Now && x.PluginCode == promo.PluginCode);
                                    var PoPromo = new PromotionRequest();
                                    //if (Offerdetails != null)
                                    //{



                                    //    PoPromo.PluginCode = Offerdetails.PluginCode;
                                    //    PoPromo.PromotionId = Offerdetails.PromotionId;
                                    //}
                                    if (Promodetails != null)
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

                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }/*, Promotion = new PromotionRequest { PromotionId = Offerdetails.PromotionId, PluginCode = Offerdetails.PluginCode, PromotionDetails = _PromotionDetails } */, Promotions = Promotions }, true, out priceResultCode);
                        }
                        else
                        {
                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, true, out priceResultCode);
                        }

                        //planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, true, out priceResultCode);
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
                                result.FeatureAttributes = LP.WSC.Core.General.TransformFeatures.ParseFeatureAttribute(PredefinedPlanService.Select(x => x.PlanPrice).FirstOrDefault().FeatureAttributes);
                            }
                            catch
                            {

                            }
                            ;

                            result.DiscountedPrice = (float)planprice.NetCost;
                            result.DiscountPercentage = (float)planprice.DiscountPercent;
                            result.DiscountValue = (float)planprice.PromotionDiscountAmount;
                            result.OriginalPrice = (float)planprice.NetCostVATExc + (float)planprice.PromotionDiscountAmount;
                            result.OriginalPriceVATExc = (decimal)planprice.NetCostVATExc + (decimal)planprice.PromotionDiscountAmount;
                            result.VATPercentage = planprice.VATPercentage;
                            result.DiscountedPriceVATExc = planprice.NetCostVATExc;
                            result.MonthlyNetCost = (float)planprice.MonthlyNetCost;
                            result.PlanCode = planCode;

                            result.PlanPromotions = new List<Promotions>();
                            if (planprice.Promotions != null && planprice.Promotions.Count > 0)
                            {
                                result.PlanPromotions = new List<Promotions>();
                                planprice.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {
                                        if (userSelectedPlan.PromotionIDs != null)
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
                                            //List<string> promolist = (userSelectedPlan.PromotionIDs.ToStringList());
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
                                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                }
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                            }
                                            else if (p.FreePlan != null && (!p.FreePlan.IsOptional || ApplayedOffer.FirstOrDefault(x => x.PromotionId == p.PromotionId) != null))
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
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

                                            //var PromoDetails = list.FirstOrDefault(x => x.PromotionId == ApplayedOffer.FirstOrDefault().PromotionId);
                                            //if (PromoDetails != null)
                                            //{
                                            //    if (p.FreePlan != null && p.FreePlan.IsOptional && (string.IsNullOrEmpty(PromoDetails.PluginCode) || (!string.IsNullOrEmpty(p.PluginCode) && PromoDetails.PluginCode.Contains(p.PluginCode)) || p.PluginCode == null) && PromoDetails.PromotionId == p.PromotionId)
                                            //    {
                                            //        //if(!userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                            //        //{
                                            //        //    IsSelected = "false";
                                            //        //}
                                            //        //else
                                            //        //{
                                            //        //    IsSelected = "true";
                                            //        //}
                                            //        //if (userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                            //        //{
                                            //        result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                            //        //}
                                            //        if (userSelectedPlan.PromotionIDs == null)
                                            //            userSelectedPlan.PromotionIDs = PromoDetails.PromotionId + "_" + PromoDetails.PluginCode;
                                            //        db.SaveChanges();
                                            //    }
                                            //    else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            //    {
                                            //        result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 });
                                            //    }

                                            //    if (result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                                            //    {
                                            //        OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                            //        if (_offersDetail != null)
                                            //            result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                                            //    }

                                            //}
                                        }
                                        else
                                        {
                                            IsSelected = "false";
                                            if (p.FreePlan != null && !p.FreePlan.IsOptional /*&& isIncludePromotion == false*/)
                                            {


                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":true", "") + "\"IsSelected\":" + IsSelected +/* ",\"promotionDuration\":" +""  + */"}", PromotionCode = p.PromotionId + "_" + p.PluginCode });


                                                //else
                                                //{
                                                //    IsSelected = false.ToString();
                                                //    if (p.FreePlan != null)
                                                //        result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",") + "IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                //}
                                            }


                                            if (result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                                            {
                                                OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                                if (_offersDetail != null)
                                                    result.PlanPromotions.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                                            }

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
                                PromotionBenefit benefit = Client.EvalutePromotion(productCode, promoCode.PromoID, promoCode.PluginCode, null, serviceId, out responseResult);
                                if (responseResult.ErrorCode == "000" && benefit != null && benefit.PromotionDTO != null && !promoCode.PluginCode.ToLower().Contains("warba"))
                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
                                else if (promoCode.PluginCode.ToLower().Contains("warba") && ApplayedOffer != null && ApplayedOffer.Count > 0 && ApplayedOffer.Any(x => x.PromotionId == benefit.PromotionId && x.PluginCode == benefit.PluginCode))
                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-"), PromotionCode = benefit.PromotionId + "_" + benefit.PluginCode });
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
                    result.IsPlanPaid = false;
                    //if (bookednumber != null && bookednumber.PromotionID != null)
                    //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;
                }

                else
                {
                    result.PlanPromotions = new List<Promotions>();
                    POPlanServices Client = new POPlanServices();
                    var PromoForLater = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(z => z.RegID == RegID);
                    if (PromoForLater != null)
                    {
                        var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                        ResultCode responseResult;
                        PromotionBenefit benefit = Client.EvalutePromotion(Client.GetProductCode(RegID), promoCode.PromoID, promoCode.PluginCode, null, null, out responseResult);
                        if (responseResult.ErrorCode == "000")
                            result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-") });
                    }
                    responseCode = 0;
                    SavedPlans.Add(result);
                    return SavedPlans;
                }
            }

        }
        public List<Extra> GetExtras(Booked_Numbers Number, string ProductCode, out int responseCode)
        {
            List<Extra> CartExtras = new List<Extra>();
            string DeviceID = string.Empty;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
            {
                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
            }
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseFamilyExtras"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["SummaryURL"], Method.GET);
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddHeader("Channelid", (string)HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            request.AddHeader("Virgin-Device-Id", DeviceID);
            request.AddParameter("MSISDN", Number.BookedNumber, ParameterType.QueryString);

            response = client.Execute(request);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                responseCode = 0;
                CartExtras = null;
                return CartExtras;
            }

            var cartResponse = JsonConvert.DeserializeObject<FamilySummaryResult>(response.Content);
            List<FamilyExtra> ExtrasList = cartResponse.Extras;
            Extra _extras;
            if (ExtrasList != null && ExtrasList.Count > 0)
            {
                foreach (var Extra in ExtrasList)
                {
                    _extras = new Extra()
                    {
                        Type = Extra.Type,
                        Value = Extra.Value,
                        DaysOfTrailLeft = Extra.DaysOfTrailLeft,
                        Ispaid = Extra.Ispaid,
                        Price = Extra.Price,
                    };
                    CartExtras.Add(_extras);
                }
            }

            responseCode = 0;
            return CartExtras;
        }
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
                                PlanValidity = item.planValidity,
                                Countries = item.Countries
                            });
                        }

                    }
                }

            }

            return plans;
        }


        public List<PreDefinedBundle> GetPreDefinedBundles(string MSISDN, bool? free_balance_flag)
        {
            return new List<PreDefinedBundle>();
        }

        public AvailablePlansResponse GetAvailablePlans(string ServiceIds, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Core.POPlanServices.Service> AvailableService = null;

            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = new List<Core.ExternalProductAPIs.Country>();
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
                    CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, 1, out resultCode);

                    AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ListIDs }, out resultCode);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    foreach (Core.POPlanServices.Service service in AvailableService)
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
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        purchasablePlan.planValidity = service.DurationInDays;

                        List<string> _countries = new List<string>();
                        if (service.ZoneIds.Count > 0)
                        {

                            foreach (int Zones in service.ZoneIds)
                            {

                                string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                _countries.Add(_CountryCodeISO3);
                            }
                        }
                        purchasablePlan.Countries = _countries;
                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                return result;
            }
        }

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
        private string UnitMaping(Core.POPlanServices.eMeasurementUnit unit)
        {
            if (unit == Core.POPlanServices.eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == Core.POPlanServices.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == Core.POPlanServices.eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
        #endregion


        public decimal VanityDiscountedPriceCalculation(int regId, VanityLevels vanity, Booked_Numbers number, decimal VanityPrice)
        {

            PromotionService.PromotionBenefit promotionBenefit = new PromotionService.PromotionBenefit();
            WSCEntities db = new WSCEntities();
            Dictionary<string, string> _promotionDetails = new Dictionary<string, string>();
            _promotionDetails.Add("VanityLevel", vanity.Id.ToString());
            List<PromoForLater> UserSelectedPromos = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == number.ID && x.IsReserved == true).ToList();
            List<CustomersOffers> UserSelectedOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
            List<PromoCode> AvPromoCode = db.PromoCode.Where(x => x.ExpiryDate > DateTime.Now).ToList();
            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                foreach (var promo in UserSelectedPromos)
                {

                    PromoCode promoDetails = AvPromoCode.FirstOrDefault(x => x.ID == promo.PromoCodeID);
                    if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0 /*&& UserSelectedOffers.Any(x => x.PluginCode == promoDetails.PluginCode && x.PromotionId == promoDetails.PromoID)*/)
                    {
                        if (UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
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
                            if (UserSelectedOffers.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                            {
                                promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(extra.PromoID), extra.PluginCode, null, null, _promotionDetails);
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
                        }
                    }
                    else
                    {
                        if (UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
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
                    }
                }
            }

            return vanity.Price;

        }
    }
}
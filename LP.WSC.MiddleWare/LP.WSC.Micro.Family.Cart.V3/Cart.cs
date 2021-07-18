using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Cart;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.Family.Cart.V3
{
    public class Cart
    {
        private string AddOnExpiryDate = ConfigurationManager.AppSettings["AddOnExpiryDate"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string FamilyESIMPrice = ConfigurationManager.AppSettings.Get("FamilyESIMPrice");


        public List<FamilySimCard> GetNumberDetails(int RegId, string UIProcess)
        {
            string IOTProdactCode = string.Empty;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<FamilySimCard> response = new List<FamilySimCard>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            VanityLevels vanity = new VanityLevels();
            Threshold threshold = new Threshold();
            List<string> productcodes = new List<string>();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                if (UIProcess.Contains(','))
                {

                    List<string> ProcessList = UIProcess.Split(',').ToList();

                    foreach (var Process in ProcessList)
                    {
                        if (Process.ToLower() == "family")
                        {
                            product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == "family");
                            productcodes = new List<string> { "1", "2" };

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
                        product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == "family");
                        productcodes = new List<string> { "1", "2" };
                    }
                    else
                    {
                        product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                        IOTProdactCode = product.ProductCode.ToString();
                        productcodes.Add(product.ProductCode.ToString());
                    }
                }
            }

            using (WSCEntities context = new WSCEntities())
            {
                Registration userReg = context.Registration.Where(reg => reg.ID == RegId && reg.IsActive == true).FirstOrDefault();
                var numbersForOwner = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(x.ProductCode)).ToList<Booked_Numbers>();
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
                    bookedNumber.Plans = GetPlans(number, number.ProductCode);
                    //if isPaid is true , the SimPrice must = 0 and DevicePrice = 0 //isPaid it true if ESimDetails.IsValid = true where BookedNumberID = number.ID
                    bool isPaid = context.ESimDetails.Any(x => (x.IsValid == true && x.BookedNumberID == number.ID) || (x.IsESIM == true && x.BookedNumberID == number.ID && x.IsValid == true));
                    bool IsEsim = context.ESimDetails.Any(x => x.IsESIM == true && x.BookedNumberID == number.ID && x.IsValid == true);
                    bookedNumber.SimPrice = isPaid ? 0 : decimal.Parse(ConfigurationManager.AppSettings["FamilySIMPrice"]);
                    if (IsEsim) bookedNumber.SimPrice = decimal.Parse(ConfigurationManager.AppSettings["FamilyESIMPrice"]);
                    bookedNumber.IsEsim = IsEsim;
                    bookedNumber.MSISDN = number.BookedNumber;
                    bookedNumber.BookingCode = number.NumberBookingCode;
                    bookedNumber.VanityId = vanity.VanityID;
                    bookedNumber.ProductCategory = UIProcess;
                    if (IOTProdactCode != string.Empty && number.ProductCode == IOTProdactCode)
                    {
                        bookedNumber.DeviceToken = userReg.TrackingToken;
                        bookedNumber.DevicePrice = isPaid ? 0 : (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0);
                    }

                    if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanity.Price == 0)
                    {
                        bookedNumber.NumberPrice = vanity.PriceWithoutPlan;
                    }
                    else
                    {
                        bookedNumber.NumberPrice = vanity.Price;
                    }
                    if (userAddonDetails != null && threshold != null)
                    {
                        bookedNumber.IsMonthlyTopup = true;
                        bookedNumber.Allowance = Convert.ToDecimal(userAddonDetails.Value);
                        bookedNumber.total = bookedNumber.NumberPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                    }
                    else if (userAddonDetails != null)
                    {
                        bookedNumber.IsMonthlyTopup = false;
                        bookedNumber.Allowance = Convert.ToDecimal(userAddonDetails.Value);
                        bookedNumber.total = bookedNumber.NumberPrice + bookedNumber.Allowance + bookedNumber.DevicePrice + bookedNumber.SimPrice;
                    }
                    else
                    {
                        bookedNumber.IsMonthlyTopup = false;
                        bookedNumber.Allowance = 0;
                        if (IsEsim) bookedNumber.total = bookedNumber.SimPrice + bookedNumber.DevicePrice + 0;
                        else bookedNumber.total = bookedNumber.NumberPrice + bookedNumber.DevicePrice + 0;

                    }
                    DateTime ModifyBookingExpiryDate = (DateTime)number.BookingExpiryDate;
                    ModifyBookingExpiryDate = Intervalfun(AddOnExpiryDate, (DateTime)number.BookingExpiryDate);
                    if (number.BookingExpiryDate > DateTime.Now && ModifyBookingExpiryDate > DateTime.Now)
                    {
                        var dbExpiryDateFornumbers = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == number.BookedNumber && x.ReservationStatus == 1 && x.ID == number.ID);

                        dbExpiryDateFornumbers.BookingExpiryDate = ModifyBookingExpiryDate;
                        context.SaveChanges();
                    }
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

        private List<SimPlan> GetPlans(Booked_Numbers Number, string ProductCode)
        {
            WSCEntities context = new WSCEntities();
            //check user Select plan 
            List<int> ListIDs = new List<int>();
            UserSelectedPlan PlanDetails = context.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == Number.ID && x.RegId == Number.RegId);
            if (PlanDetails != null)
            {
                ListIDs = PlanDetails.SubscriptionTypeIDs.ToIntegerList();
            }

            int RenewalPolicyServiceTypesCounter = 0;
            ExternalProductAPIsClient ProductClinet = new ExternalProductAPIsClient();
            LP.WSC.Core.ExternalProductAPIs.Product ProductDtails = ProductClinet.GetProductDetailsByCode(int.Parse(ProductCode));
            foreach (var renewalPolicy in ProductDtails.RenewalPolicy)
            {
                RenewalPolicyServiceTypesCounter = renewalPolicy.RenewalPolicyServiceTypes.Count();
            }
            ResultCode resultCode = null;
            List<Core.POPlanServices.Service> plans = null;
            using (POPlanServices client1 = new POPlanServices())
            {

                //MSISDN = Number.BookedNumber.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + Number.BookedNumber;
                if (PlanDetails != null)
                {
                    plans = client1.GetServices(new ServiceRequest { ServiceIds = ListIDs }, out resultCode);
                }
                else
                {
                    plans = client1.GetServices(new ServiceRequest { MSISDN = Number.BookedNumber, ServiceTypes = null, ProductCode = int.Parse(ProductCode) }, out resultCode);
                }


                //if (plans.Count == 0)
                //{
                //	plans = client1.GetServices(new ServiceRequest { ServiceTypes = null, ProductCode = int.Parse(ProductCode) }, out resultCode);
                //}
                if (RenewalPolicyServiceTypesCounter != plans.Count)
                {
                    plans = new List<Core.POPlanServices.Service>();
                }
                plans.RemoveAll(x => x.ServiceType == LP.WSC.Core.POPlanServices.eServiceType.SERVICE_CHARGE);
            }
            ////List<int> ListIDs = new List<int>();
            //if (ListIDs.Count == 0)
            //{
                foreach (var plan in plans)
                {
                    ListIDs.Add((int)(plan.ServiceType));
                }
            //}
            ListIDs = ListIDs.Distinct().ToList();

            List<LP.WSC.DataAccess.PlanType> plantypes = context.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
            return plans.Select(x => new SimPlan
            {
                AdjustmentReason = x.AdjustmentReason,
                AllowMultiple = x.AllowMultiple,
                ChargingType = x.ChargingType,
                Cost = x.Cost,
                CostVATExc = x.CostVATExc,
                CounterId = x.CounterId,
                CounterTypeName = x.CounterTypeName,
                CountryCode = x.CountryCode,
                Currency = x.Currency,
                CustomerServiceName = x.CustomerServiceName,
                DurationInDays = x.DurationInDays,
                EventId = x.EventId,
                ExtensionData = x.ExtensionData,
                GLCode = x.GLCode,
                Id = x.Id,
                InitialValue = x.InitialValue,
                INStructure = x.INStructure,
                IsActive = x.IsActive,
                Name = x.Name,
                Promotions = x.Promotions,
                RoamingRateType = x.RoamingRateType,
                ServiceCategory = x.ServiceCategory,
                ServiceType = (int)x.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)x.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)x.ServiceType).Name.ToString() : x.ServiceType.ToString(),
                Unit = Enum.GetName(typeof(Core.ExternalProductAPIs.eMeasurementUnit), x.Unit),
                UnlimitedPresentation = x.UnlimitedPresentation,
                USSDCode = x.USSDCode,
                VATPercentage = x.VATPercentage,
                VisibilityRole = x.VisibilityRole,
                ZoneId = x.ZoneId,
                ZoneIds = x.ZoneIds,
                ZoneName = x.ZoneName,
                Zones = x.Zones
            }).ToList();
        }
    }
}
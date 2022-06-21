using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using System.Configuration;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.Family.Cart.V2
{
    public class Cart
    {
        private string AddOnExpiryDate = ConfigurationManager.AppSettings["AddOnExpiryDate"];
        public List<FamilySimCard> GetNumberDetails(int RegId, string UIProcess)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<FamilySimCard> response = new List<FamilySimCard>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            VanityLevels vanity = new VanityLevels();
            Threshold threshold = new Threshold();
            List<string> productcodes = new List<string>();

            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                Dictionary<string, string> processDic = new Dictionary<string, string>();
                processDic.Add("OnBoardingSubflowName", UIProcess);




                if (UIProcess.ToLower() == "family")
                {
                    POPlanServices POClient = new POPlanServices();
                    var POProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                    productcodes = POProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                    product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == "family");
                    productcodes = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8" };
                }
                else
                {
                    product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                    productcodes.Add(product.ProductCode.ToString());
                }

                //product = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters() { ExtraData = processDic }).FirstOrDefault();
                //client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters() { /*ExtraData = processDic */}).Where(p=>p.ProductAttributes.Where(pt=> pt.Key == "UIProductCategory" & )),
            }

            using (WSCEntities context = new WSCEntities())
            {
                Registration userReg = context.Registration.Where(reg => reg.ID == RegId && reg.IsActive == true).FirstOrDefault();
                // var numbersCheck = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.BookingStatus == 1 && productcodes.Contains(x.ProductCode)).ToList<Booked_Numbers>();
                //if (numbersCheck.Count > 0)
                //{
                var numbersForOwner = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(x.ProductCode)).ToList<Booked_Numbers>();
                if (numbersForOwner.Count > 0)
                {
                    numbers.AddRange(numbersForOwner);
                }
                List<int> numbersforAccess = context.Access.Where(z => z.RegID == RegId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (numbersforAccess.Count > 0)
                {
                    numbersWitheAcces = context.Booked_Numbers.Include("Registration").Where(y => numbersforAccess.Contains(y.ID) && ((y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber) && productcodes.Contains(y.ProductCode)) && y.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
                    if (numbersWitheAcces.Count > 0)
                    {
                        numbers.AddRange(numbersWitheAcces);
                    }
                }
                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();
                foreach (Booked_Numbers number in numbers)
                {
                    var Access = context.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1);

                    threshold = context.Threshold.FirstOrDefault(x => x.BookedNumberID == number.ID);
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
                    bool FreeSim = context.ESimDetails.Any(x=>x.RegID == number.RegId && x.BookedNumberID == number.ID && (x.IsValid==true || x.IsESIM==true));
                    bookedNumber.SimPrice = FreeSim?0:decimal.Parse(ConfigurationManager.AppSettings["FamilySIMPrice"]);//vanity.PriceWithoutPlan;
                    bookedNumber.MSISDN = number.BookedNumber;
                    bookedNumber.BookingCode = number.NumberBookingCode;
                    bookedNumber.VanityId = vanity.VanityID;
                    bookedNumber.ProductCategory = UIProcess;
                    bookedNumber.DeviceToken = userReg.TrackingToken;
                    bookedNumber.DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0);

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
                        bookedNumber.total = bookedNumber.NumberPrice + bookedNumber.DevicePrice + 0;
                    }

                    //DateTime expiryAfterAddSicificTime = (DateTime)number.BookingExpiryDate;
                    //expiryAfterAddSicificTime.AddMinutes(AddOnExpireDate);
                    DateTime ModifyBookingExpiryDate = (DateTime)number.BookingExpiryDate;
                    ModifyBookingExpiryDate = Intervalfun(AddOnExpiryDate, (DateTime)number.BookingExpiryDate);
                    if (number.BookingExpiryDate > DateTime.Now && ModifyBookingExpiryDate > DateTime.Now)
                    {
                        var dbExpiryDateFornumbers = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == number.BookedNumber && x.ReservationStatus == 1 && x.ID == number.ID);

                        dbExpiryDateFornumbers.BookingExpiryDate = ModifyBookingExpiryDate;
                        context.SaveChanges();
                    }

                    response.Add(bookedNumber);
                    //};

                }
                //}
                //else
                //{
                //    response = null;
                //}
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


    }
}

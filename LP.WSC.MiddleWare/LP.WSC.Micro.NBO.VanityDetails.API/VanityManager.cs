using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;
using System.Configuration;

namespace LP.WSC.Micro.NBO.VanityDetails.API
{
    public class VanityManager
    {
        private static Boolean IsVanityWithPromo = Convert.ToBoolean(ConfigurationManager.AppSettings["IsVanityWithPromo"]);
        internal List<VanityDetailsData> GetVanityDetails()
        {
            List<VanityDetailsData> result = new List<VanityDetailsData>();
            List<VanityLevels> levels = new List<VanityLevels>();
            List<VanityLevelsWithNoPromo> levelsWithNoProm = new List<VanityLevelsWithNoPromo>();
            using (WSCEntities db = new WSCEntities())
            {
                if (IsVanityWithPromo)
                {
                    levels = db.VanityLevels.Include("VanityLevelPromotions").OrderBy(p => p.Ordinal).ToList();
                    foreach (VanityLevels level in levels)
                    {
                        VanityDetailsData vanity = new VanityDetailsData();

                        vanity.Commitment = level.CommitmentPeriod;
                        vanity.Price = level.Price;
                        vanity.Name = level.VanitLevel;
                        vanity.VanityID = level.Id;
                        vanity.Vanity_Name = level.Description;

                        if (level.PromotionID != 0)
                        {
                            using (POPlanServices planServices = new POPlanServices())
                            {
                                ResultCode code = new ResultCode();
                                List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, Promotion = new PromotionRequest { PromotionId = level.PromotionID, PromotionDetails = new Dictionary<string, string> { { "VanityLevelID", level.Id.ToString() } }, } }, out code);
                                if (services != null && services.Count > 0)
                                {
                                    string validty = services[0].Promotions[0].RenewablePackage.TotalRenewals.ToString() + " " + (services[0].DurationInDays == 30 ? "Month" : "Day");
                                    foreach (Service service in services)
                                    {

                                        VanityPlansDetails promotion = new VanityPlansDetails();
                                        string unit = "";
                                        int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                        promotion.ID = service.Id;
                                        promotion.Price = level.Price;
                                        promotion.SubscriptionID = service.Id;
                                        promotion.Validity = validty;
                                        promotion.IsChangeBase = false;
                                        promotion.Name = service.Name;
                                        promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                        promotion.Unit = unit;
                                        promotion.Value = value;
                                        promotion.ChargingType = service.ChargingType.ToString();

                                        vanity.Plans.Add(promotion);
                                        //}
                                    }
                                }
                            }
                        }
                        //foreach (VanityLevelPromotions promo in level.VanityLevelPromotions)
                        //{
                        //    VanityPlansDetails promotion = new VanityPlansDetails();

                        //    promotion.ID = promo.ID;
                        //    promotion.Price = promo.Price;
                        //    promotion.SubscriptionID = promo.SubscriptionID;
                        //    promotion.Validity = promo.Validity;
                        //    promotion.IsChangeBase = promo.IsChangeBase;
                        //    promotion.Name = promo.Name;
                        //    promotion.Type = promo.Type;
                        //    promotion.Unit = promo.Unit;
                        //    promotion.Value = int.Parse(promo.Value);
                        //    promotion.ChargingType = promo.ChargingType;

                        //    vanity.Plans.Add(promotion);
                        //}
                        result.Add(vanity);
                    }
                }
                else
                {
                    levelsWithNoProm = db.VanityLevelsWithNoPromo.OrderBy(p => p.Ordinal).ToList();
                    foreach (VanityLevelsWithNoPromo level in levelsWithNoProm)
                    {
                        VanityDetailsData vanity = new VanityDetailsData();

                        vanity.Commitment = level.CommitmentPeriod;
                        vanity.Price = level.Price;
                        vanity.Name = level.VanitLevel;
                        vanity.VanityID = level.Id;
                        vanity.Vanity_Name = level.Description;

                        if (level.PromotionID != 0)
                        {
                            using (POPlanServices planServices = new POPlanServices())
                            {
                                ResultCode code = new ResultCode();
                                List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, Promotion = new PromotionRequest { PromotionId = level.PromotionID, PromotionDetails = new Dictionary<string, string> { { "VanityLevelID", level.Id.ToString() } }, } }, out code);
                                if (services != null && services.Count > 0)
                                {
                                    string validty = services[0].Promotions[0].RenewablePackage.TotalRenewals.ToString() + " " + (services[0].DurationInDays == 30 ? "Month" : "Day");
                                    foreach (Service service in services)
                                    {

                                        VanityPlansDetails promotion = new VanityPlansDetails();
                                        string unit = "";
                                        int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                        promotion.ID = service.Id;
                                        promotion.Price = level.Price;
                                        promotion.SubscriptionID = service.Id;
                                        promotion.Validity = validty;
                                        promotion.IsChangeBase = false;
                                        promotion.Name = service.Name;
                                        promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                        promotion.Unit = unit;
                                        promotion.Value = value;
                                        promotion.ChargingType = service.ChargingType.ToString();

                                        vanity.Plans.Add(promotion);
                                        //}
                                    }
                                }
                            }
                        }
                        
                        result.Add(vanity);
                    }

                }
            }
            //List<VanityDetailsData> result = new List<VanityDetailsData>();
            //VanityDetailsData vanityFree = new VanityDetailsData();
            //VanityPlansDetails planFree = new VanityPlansDetails();

            //planFree.ID = 0;
            //planFree.Price = 0;
            //planFree.SubscriptionID = 14;
            //planFree.Validity = "1 month";
            //planFree.IsChangeBase = true;
            //planFree.Name = "";
            //planFree.Type = "Data";
            //planFree.Unit = "GB";
            //planFree.Value = 0;


            //vanityFree.Plans.Add(planFree);

            //vanityFree.Commitment = "";
            //vanityFree.Price = 0;
            //vanityFree.Name = "Free";
            //vanityFree.VanityID = 1;
            //result.Add(vanityFree);

            //VanityDetailsData vanityRare = new VanityDetailsData();
            //VanityPlansDetails planRare = new VanityPlansDetails();

            //planRare.ID = 0;
            //planRare.Price = 0;
            //planRare.SubscriptionID = 11;
            //planRare.Validity = "1 month";
            //planRare.IsChangeBase = true;
            //planRare.Name = "Bandelha 4 GB";
            //planRare.Type = "DATA";
            //planRare.Unit = "GB";
            //planRare.Value = 4;
            //planRare.ChargingType = "RenewableBundle";


            //VanityPlansDetails planRare_Copy = new VanityPlansDetails();
            //planRare_Copy.ID = 1;
            //planRare_Copy.Price = 0;
            //planRare_Copy.SubscriptionID = 11;
            //planRare_Copy.Validity = "1 month";
            //planRare_Copy.IsChangeBase = true;
            //planRare_Copy.Name = "Bandelha 4 Local Minutes";
            //planRare_Copy.Type = "VOICE-LCL";
            //planRare_Copy.Unit = "Minute";
            //planRare_Copy.Value = 20;
            //planRare_Copy.ChargingType = "RenewableBundle";

            //vanityRare.Commitment = "Free 3 Months";
            //vanityRare.Price = 400;
            //vanityRare.Name = "Rare";
            //vanityRare.VanityID = 2;






            //vanityRare.Plans.Add(planRare);
            //vanityRare.Plans.Add(planRare_Copy);

            //result.Add(vanityRare);




            //VanityDetailsData vanityLegendary = new VanityDetailsData();
            //VanityPlansDetails planLegendary = new VanityPlansDetails();

            //planLegendary.ID = 0;
            //planLegendary.Price = 0;
            //planLegendary.SubscriptionID = 12;
            //planLegendary.Validity = "2 month";
            //planLegendary.IsChangeBase = true;
            //planLegendary.Name = "Bandelha 6 GB";
            //planLegendary.Type = "DATA";
            //planLegendary.Unit = "GB";
            //planLegendary.Value = 6;
            //planLegendary.ChargingType = "RenewableBundle";


            //VanityPlansDetails planLegendary_Copy = new VanityPlansDetails();
            //planLegendary_Copy.ID = 0;
            //planLegendary_Copy.Price = 0;
            //planLegendary_Copy.SubscriptionID = 12;
            //planLegendary_Copy.Validity = "2 month";
            //planLegendary_Copy.IsChangeBase = true;
            //planLegendary_Copy.Name = "Bandelha 6 Local Minutess";
            //planLegendary_Copy.Type = "VOICE-LCL";
            //planLegendary_Copy.Unit = "MINUTE";
            //planLegendary_Copy.Value = 50;
            //planLegendary_Copy.ChargingType = "RenewableBundle";



            //vanityLegendary.Commitment = "Free 3 Months";
            //vanityLegendary.Price = 1000;
            //vanityLegendary.Name = "Legendary";
            //vanityLegendary.VanityID = 3;
            //vanityLegendary.Plans.Add(planLegendary);
            //vanityLegendary.Plans.Add(planLegendary_Copy);

            //result.Add(vanityLegendary);

            //VanityDetailsData vanityExotic = new VanityDetailsData();
            //VanityPlansDetails planExotic = new VanityPlansDetails();

            //planExotic.ID = 0;
            //planExotic.Price = 0;
            //planExotic.SubscriptionID = 13;
            //planExotic.Validity = "3 month";
            //planExotic.IsChangeBase = true;
            //planExotic.Name = "Bandelha 10 GB";
            //planExotic.Type = "DATA";
            //planExotic.Unit = "GB";
            //planExotic.Value = 10;
            //planExotic.ChargingType = "RenewableBundle";

            //VanityPlansDetails planExotic_Copy = new VanityPlansDetails();
            //planExotic_Copy.ID = 0;
            //planExotic_Copy.Price = 0;
            //planExotic_Copy.SubscriptionID = 13;
            //planExotic_Copy.Validity = "3 month";
            //planExotic_Copy.IsChangeBase = true;
            //planExotic_Copy.Name = "Bandelha 10 Local Minutes";
            //planExotic_Copy.Type = "VOICE-LCL";
            //planExotic_Copy.Unit = "MINUTE";
            //planExotic_Copy.Value = 100;
            //planExotic_Copy.ChargingType = "RenewableBundle";

            //vanityExotic.Commitment = "Free 3 Months";
            //vanityExotic.Price = 2000;
            //vanityExotic.Name = "Exotic";
            //vanityExotic.VanityID = 4;
            //vanityExotic.Plans.Add(planExotic);
            //vanityExotic.Plans.Add(planExotic_Copy);
            //result.Add(vanityExotic);



            return result;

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

    }
}
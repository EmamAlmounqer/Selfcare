using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.NBO.VanityDetails.API
{
    public class VanityManager
    {
        private static string VanityVersion = ConfigurationManager.AppSettings["VanityVersion"];
        internal List<VanityDetailsData> GetVanityDetails(int regId)
        {
            PromotionService.PromotionBenefit promotionBenefit = new PromotionService.PromotionBenefit();
            List<PromotionService.PromotionBenefit> ListOfpromotionsBenefit = new List<PromotionService.PromotionBenefit>();
            List<VanityDetailsData> result = new List<VanityDetailsData>();
            List<VanityLevels> levels = new List<VanityLevels>();
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                levels = db.VanityLevels.Include("VanityLevelPromotions").Where(z => (z.Version == VanityVersion || z.Version == null) && z.IsActive == true).OrderBy(p => p.Ordinal).ToList();
                foreach (VanityLevels level in levels)
                {
                    VanityDetailsData vanity = new VanityDetailsData();

                    vanity.Commitment = level.CommitmentPeriod;
                    vanity.Price = level.Price;
                    vanity.Name = level.VanitLevel;
                    vanity.VanityID = level.VanityID;
                    vanity.Vanity_Name = level.Description;

                    if (level.PromotionID != 0)
                    {
                        using (POPlanServices planServices = new POPlanServices())
                        {

                            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                            {
                                PromotionService.PromotionDetails promotionDetails = client.GetPromotionDetailsWithFilters(1, level.PromotionID, new Dictionary<string, string> { { "VanityLevelID", level.Id.ToString() } });

                                if (promotionDetails != null)
                                {
                                    vanity.Commitment = promotionDetails.PromotionBenefit.RenewablePackage.TotalRenewals.ToString();

                                    var POProdact = planServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);
                                    int _ProductCode = POProdact.FirstOrDefault().ProductCode;

                                    ResultCode code = new ResultCode();
                                    List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = _ProductCode, ServiceIds = new List<int>(promotionDetails.PromotionBenefit.RenewablePackage.ServiceIDs) }, out code);
                                    if (services != null && services.Count > 0)
                                    {

                                        string validty = promotionDetails.PromotionBenefit.RenewablePackage.TotalRenewals.ToString() + " " + (services[0].DurationInDays == 30 ? "Month" : "Day");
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
                                        }
                                    }
                                }
                            }
                        }

                        result.Add(vanity);
                    }
                    else
                    {
                        if (regId != 0)
                        {
                            var oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regId);
                            regId = oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : regId;
                            Dictionary<string, string> _promotionDetails = new Dictionary<string, string>();
                            _promotionDetails.Add("VanityLevel", level.VanityID.ToString());
                            List<PromoForLater> UserSelectedPromos = db.PromoForLater.Where(x => x.RegID == regId).ToList();
                            List<RedeemedPromotion> redeemedPromotions = db.RedeemedPromotion.Where(x => x.RegID == regId).ToList();
                            List<PromoCode> AvPromoCode = db.PromoCode.Where(x => x.ExpiryDate > DateTime.Now).ToList();

                            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                            {
                                foreach (var promo in UserSelectedPromos)
                                {
                                    RedeemedPromotion redemeed = null;
                                    if (redeemedPromotions != null)
                                    {
                                        redemeed = redeemedPromotions.FirstOrDefault(x => x.PromoCodeID == promo.PromoCodeID);
                                    }
                                    if (redemeed == null)
                                    {

                                        PromoCode promoDetails = AvPromoCode.FirstOrDefault(x => x.ID == promo.PromoCodeID);

                                        if (promoDetails != null && promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                        {
                                            try
                                            {
                                                promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(registration.ProductCode), Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                                            }
                                            catch (Exception e)
                                            {

                                            }
                                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                            {
                                                if (promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                                {
                                                    vanity.Discountprice = vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                    vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                }
                                                else if (promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                                {
                                                    vanity.Discountprice = vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                    vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                }
                                            }

                                            foreach (var extra in promoDetails.ExtraPromoCode)
                                            {
                                                try
                                                {
                                                    promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(registration.ProductCode), Convert.ToInt16(extra.PromoID), extra.PluginCode, null, null, _promotionDetails);
                                                }
                                                catch (Exception e) { }
                                                if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                                {
                                                    if (promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                                    {
                                                        vanity.Discountprice = vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                        vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                    }
                                                    else if (promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                                    {
                                                        vanity.Discountprice = vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                        vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                    }
                                                }
                                            }


                                        }



                                        else
                                        {
                                            try
                                            {
                                                promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(registration.ProductCode), Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                                            }
                                            catch (Exception e) { };

                                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                            {
                                                if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                                {
                                                    vanity.Discountprice = vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                    vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                }
                                                else if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                                {
                                                    vanity.Discountprice = vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));
                                                    vanity.Promotions = new List<PackagePromotion>()
                                            {
                                                new PackagePromotion()
                                                {
                                                    Type=promotionBenefit.PromotionDTO.Type,
                                                    Value=promotionBenefit.PromotionDTO.Value
                                                }
                                            };
                                                }
                                            }

                                        }
                                    }
                                }
                            }



                        }
                        result.Add(vanity);
                    }
                }

            }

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
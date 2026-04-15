using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;

// Simplified Tygo plans business logic - fetches plans directly from POPlanServices without database dependencies

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string _excludedPredefinedPlansIds = ConfigurationManager.AppSettings.Get("ExcludedPredefinedPlansIds");
        // VAT percentage read from web.config (value is percentage, e.g., 15 for 15%)
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]) / 100m;
        private int _promotionId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromotionID"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();


        /// <summary>
        /// Get predefined bundles for specific product codes - simplified version without database hits
        /// </summary>
        /// <param name="productCodes">Comma-separated product codes or single product code</param>
        /// <param name="MSISDN">MSISDN parameter (optional)</param>
        /// <param name="responseCode">Response code</param>
        /// <returns>Predefined bundles for the product codes</returns>
        public GetTygoPreDefinedBundlesByProductCode GetPreDefinedBundlesByProductCode(string productCodes, string MSISDN, out string responseCode)
        {
            responseCode = "000";
            
            // Parse and validate product code
            int productCode;
            if (!int.TryParse(productCodes.Trim(), out productCode))
            {
                responseCode = "-101"; // Invalid product code format
                return new GetTygoPreDefinedBundlesByProductCode 
                { 
                    ProductCode = 0, 
                    PreDefinedBundle = new List<TygoPreDefinedBundle>() 
                };
            }
            
            // Business rule: Only allow product code == 1
            if (productCode != 1)
            {
                responseCode = "-100"; // Invalid product code
                return new GetTygoPreDefinedBundlesByProductCode 
                { 
                    ProductCode = productCode, 
                    PreDefinedBundle = new List<TygoPreDefinedBundle>() 
                };
            }

            GetTygoPreDefinedBundlesByProductCode getPreDefinedBundlesResponse = new GetTygoPreDefinedBundlesByProductCode();
            getPreDefinedBundlesResponse.PreDefinedBundle = new List<TygoPreDefinedBundle>();
            getPreDefinedBundlesResponse.ProductCode = productCode;

            List<PredefinedPlan> PredefinedPlanService = null;
            ResultCode resultCode;

            // Direct call to POPlanServices without database dependencies
            using (POPlanServices client = new POPlanServices())
            {
                PromotionRequest promotionRequest = new PromotionRequest();
                promotionRequest.PromotionId = _promotionId;               

                // Simple service request with product code and optional MSISDN
                ServiceRequest serviceRequest = new ServiceRequest
                {
                    ProductCode = productCode,                   
                    ChannelID = 5, // Channel -> Tygo
                    Promotion = promotionRequest
                };

                PredefinedPlanService = client.GetPredefinedPlans(serviceRequest, out resultCode);
                responseCode = resultCode.ErrorCode;
            }

            // Filter excluded plans if configured
            if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds) && PredefinedPlanService != null)
            {
                List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p.Trim())).ToList();
                if (excludedPredefinedPlansIds.Count > 0)
                {
                    PredefinedPlanService = PredefinedPlanService.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                }
            }

            // Process successful response
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && PredefinedPlanService != null)
            {
                foreach (PredefinedPlan service in PredefinedPlanService)
                {
                    List<TygoPreDefinedPlan> plans = new List<TygoPreDefinedPlan>();

                    // Process each service in the plan
                    foreach (Service plan in service.ServiceList)
                    {
                        var socialChannels = new List<SocialChannels>();
                        double originalSize = 0;
                        string originalUnit = string.Empty;

                        // Check for Voice/Minutes - VOICE_LCL and VOICE_FLEXI both use MilliSeconds
                        if ((plan.ServiceType == eServiceType.VOICE_LCL || plan.ServiceType == eServiceType.VOICE_FLEXI) &&
                            plan.Unit == eMeasurementUnit.MilliSeconds)
                        {
                            if (plan.InitialValue != -1)
                            {
                                originalSize = (int)plan.InitialValue / 60000;
                            }
                            else
                            {
                                originalSize = plan.InitialValue;  // -1 = unlimited
                            }
                            originalUnit = "Minutes";
                        }

                        // Check for SMS
                        // SMS = minutes time * 2
                        if (plan.ServiceType == eServiceType.SMS_LCL &&
                            plan.Unit == eMeasurementUnit.SMSs)
                        {
                            originalSize = ((int)plan.InitialValue / 60000) * 2;
                            originalUnit = "SMSs";                            
                        }

                        // Check for Data

                        if (plan.ServiceType == eServiceType.DATA &&
                            plan.Unit == eMeasurementUnit.BYTES)
                        {
                            // Convert bytes to MBs
                            if (plan.InitialValue != -1)
                            {
                                originalSize = (int)((plan.InitialValue / 1024.0) / 1024.0);
                            }
                            else
                            {
                                originalSize = plan.InitialValue;
                            }
                            originalUnit = "MBs";
                        }

                        if (plan.ServiceType == eServiceType.DATA_SOCIAL &&
                           plan.Unit == eMeasurementUnit.BYTES)
                        {
                            if (plan.InitialValue != -1)
                            {
                                originalSize = (int)((plan.InitialValue / 1024.0) / 1024.0);                                
                            }
                            else
                            {
                                originalSize = plan.InitialValue;
                            }
                            originalUnit = "MBs";
                            socialChannels.AddRange(ConvertSocialChannels(plan.SocialChannels));
                        }

                        plans.Add(new TygoPreDefinedPlan()
                        {
                            Name = plan.Name,
                            Type = plan.ServiceType.ToString(),
                            Unit = string.IsNullOrEmpty(originalUnit) ? UnitMapping(plan.Unit) : originalUnit,
                            Value = string.IsNullOrEmpty(originalSize.ToString()) ? plan.InitialValue : originalSize,
                            PlanID = (int)plan.Id,
                            ChargingType = plan.ChargingType.ToString(),
                            Validity = plan.DurationInDays,
                            Countries = new List<string>(), // Simplified - no country lookup
                            SocialChannels = socialChannels
                        });
                    }

                    // Calculate prices using formula: (PriceWithoutVAT - DiscountAmount) + VAT%
                    // PriceWithoutVAT = TotalCostVATExc
                    decimal priceWithoutVAT = (decimal)service.PlanPrice.NetCost + (decimal)service.PlanPrice.TotalPromotionDiscountAmount;
                    decimal discountAmount = (decimal)service.PlanPrice.TotalPromotionDiscountAmount;
                    decimal priceAfterDiscount = (decimal)service.PlanPrice.NetCost;
                    decimal vatAmountOnDiscounted = Math.Round(priceAfterDiscount * _vATPercent, 2);
                    decimal vatAmountOnOriginal = Math.Round(priceWithoutVAT * _vATPercent, 2);
                    decimal totalPriceWithVAT = priceAfterDiscount + vatAmountOnDiscounted;
                    decimal priceWithVATExcDiscount = priceWithoutVAT + vatAmountOnOriginal;

                    // Calculate monthly prices
                    int commitmentPeriod = service.PlanPrice.CommitmentPeriod > 0 ? service.PlanPrice.CommitmentPeriod : 1;
                    decimal monthlyPriceAfterDiscount = priceAfterDiscount / commitmentPeriod;
                    decimal monthlyVATAmount = Math.Round(monthlyPriceAfterDiscount * _vATPercent, 2);
                    decimal monthlyPriceWithVAT = monthlyPriceAfterDiscount + monthlyVATAmount;

                    // Create the bundle response with simplified pricing
                    getPreDefinedBundlesResponse.PreDefinedBundle.Add(new TygoPreDefinedBundle()
                    {
                        IsPopular = service.IsPopular,
                        ID = service.Id,
                        Name = service.PredefinedPlanNameEn,
                        OriginalPrice = service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount,
                        DiscountedPrice = service.PlanPrice.NetCost,
                        DiscountPercentage = priceWithoutVAT > 0 && discountAmount > 0
                                            ? Math.Round((discountAmount / priceWithoutVAT) * 100, 2) : 0,
                        DiscountValue = service.PlanPrice.TotalPromotionDiscountAmount,
                        DiscountedPriceVATExc = priceAfterDiscount, // Price after discount, excluding VAT
                        OriginalPriceVATExc = priceWithoutVAT,
                        VATPercentage = (decimal)(_vATPercent * 100), // VAT percentage from config
                        Plan = plans,
                        Promotions = new List<TygoPackagePromotion>(), // Simplified - no promotions
                        PaymentFrequency = "Monthly",
                        PlanCode = service.PredefinedPlanNameEn,
                        MonthlyNetCost = service.PlanPrice.MonthlyNetCost,
                        MonthlyDiscountedPrice = monthlyPriceAfterDiscount,
                        simType = "both", // Simplified - support both SIM types
                        // Calculate VAT-inclusive prices using formula: (PriceWithoutVAT - DiscountAmount) + VAT%
                        MonthlyDiscountedPriceVATIncl = monthlyPriceWithVAT,
                        DiscountedPriceVATIncl = totalPriceWithVAT,
                        PlanCardDiscountedPrice = totalPriceWithVAT,
                        PlanCardPrice = totalPriceWithVAT,
                        OriginalPriceVATIncl = (priceWithoutVAT - discountAmount) * (1 + _vATPercent),
                        PriceWithVATExcDiscount = priceWithVATExcDiscount,
                    });
                }
            }

            return getPreDefinedBundlesResponse;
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

        /// <summary>
        /// Simple unit mapping helper method
        /// </summary>
        /// <param name="unit">Measurement unit</param>
        /// <returns>Mapped unit string</returns>
        private string UnitMapping(eMeasurementUnit unit)
        {
            switch (unit)
            {
                case eMeasurementUnit.MilliSeconds:
                    return "milliseconds";
                case eMeasurementUnit.SMSs:
                    return "sms";
                case eMeasurementUnit.BYTES:
                    return "bytes";
                default:
                    return string.Empty;
            }
        }
    }
}
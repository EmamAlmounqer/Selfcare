using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPackagesPricing;
using LP.WSC.Core.POPlanServices;


namespace LP.WSC.Micro.GetPackagesPricing.V2.API
{
    public class PackagesPricing
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        /// <summary>
        /// Get Packages Pricing Table
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ProductCodesList"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<GetPackagesByProductCodesData> GetPackagesPricing(string MSISDN, List<int> ProductCodesList, int regId, bool isIncludePromotion, out string responseCode)
        {
            List<GetPackagesByProductCodesData> result = new List<GetPackagesByProductCodesData>();
            responseCode = "-1";
            using (POPlanServices client = new POPlanServices())
            {
                List<PlanPricePerProduct> packagePriceTables;
                ResultCode Result;
                packagePriceTables = client.GetPackagePriceListByProductCodes(ProductCodesList, isIncludePromotion, out Result);


                if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    responseCode = "0";
                    foreach (PlanPricePerProduct item in packagePriceTables)
                    {
                        GetPackagesByProductCodesData product = new GetPackagesByProductCodesData();
                        product.PackagesPricingTable = new List<PackagesPricingTable>();
                        product.ProductCode = item.ProductCode;
                        foreach (PlanPrice plan in item.PlanPrices)
                        {
                            List<PromotionDTO> lstPromotionDTOs = plan.Promotions.Where(p => p.PromotionDTO != null).Select(x => x.PromotionDTO).ToList();
                            List<PromotionBenefit> lstPromotion = plan.Promotions.Where(p => p.PromotionDTO != null).ToList();
                            product.PackagesPricingTable.Add(new PackagesPricingTable()
                            {
                                Plans = plan.ServiceIds,
                                Price = plan.NetCost,
                                VATPercentage = plan.VATPercentage,
                                DiscountedPriceVATExc = plan.NetCostVATExc,
                                OriginalPriceVATExc = plan.TotalCostVATExc,
                                CommitmentPeriod = plan.CommitmentPeriod,

                                Promotions = lstPromotionDTOs.Select(promo => new PackagePromotion()
                                {
                                    Value = promo.Value.Replace("_", "-"),
                                    Type = promo.Type,
                                    PromotionCode = plan.Promotions.FirstOrDefault(x => x.PromotionDTO != null && x.PromotionDTO.Value == promo.Value).PromotionId.ToString() + "_" + plan.Promotions.FirstOrDefault(x => x.PromotionDTO != null && x.PromotionDTO.Value == promo.Value).PluginCode
                                }).ToList(),

                            });
                        }
                        result.Add(product);
                    }


                }

                return result;
            }
        }
    }
}
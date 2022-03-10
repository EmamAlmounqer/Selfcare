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


namespace LP.WSC.Micro.GetPackagesPricing.API
{
    public class PackagesPricing
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        /// <summary>
        /// Get Packages Pricing Table
        /// </summary>
        /// <param name="MSISDN">971585003220</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetPackagesData GetPackagesPricing(string MSISDN, int regId, bool isIncludePromotion, out string responseCode)
        {
            GetPackagesData result = new GetPackagesData();
            responseCode = "-1";
            using (POPlanServices client = new POPlanServices())
            {
                List<PlanPrice> packagePriceTables;
                ResultCode Result;
                packagePriceTables = client.GetPackagePriceList(client.GetProductCode(regId), isIncludePromotion, out Result);
                if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    result.PackagesPricingTable = new List<PackagesPricingTable>();
                    responseCode = "0";
                    foreach (PlanPrice item in packagePriceTables)
                    {
                        List<PromotionDTO> lstPromotionDTOs = item.Promotions.Where(p => p.PromotionDTO != null).Select(x => x.PromotionDTO).ToList();
                        List<PromotionBenefit> lstPromotion = item.Promotions.Where(p => p.PromotionDTO != null).ToList();
                        result.PackagesPricingTable.Add(new PackagesPricingTable()
                        {
                            Plans = item.ServiceIds,
                            Price = item.NetCost,
                            VATPercentage = item.VATPercentage,
                            DiscountedPriceVATExc = item.NetCostVATExc,
                            OriginalPriceVATExc = item.TotalCostVATExc,

                            Promotions = lstPromotionDTOs.Select(promo => new PackagePromotion()
                            {
                                Value = promo.Value.Replace("_", "-"),
                                Type = promo.Type,
                                PromotionCode=item.Promotions.FirstOrDefault(x=> x.PromotionDTO != null && x.PromotionDTO.Value == promo.Value).PromotionId.ToString()+"_"+ item.Promotions.FirstOrDefault(x => x.PromotionDTO != null && x.PromotionDTO.Value == promo.Value).PluginCode
                            }).ToList(),
                            
                        });

                      
                        //List<PromotionDTO> lstPromotionDTOs = planPrice.Promotions.Where(p => p.PromotionDTO != null).Select(x => x.PromotionDTO).ToList();

                        //if (lstPromotionDTOs != null && lstPromotionDTOs.Count > 0)
                        //{
                        //    result.Promotions = new List<PackagePromotion>();
                        //    lstPromotionDTOs.ForEach(p => result.Promotions.Add(new PackagePromotion() { Type = p.Type, Value = p.Value }));

                        //}

                    }
                }
                return result;
            }
        }
    }
}
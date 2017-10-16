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
namespace LP.WSC.Micro.GetPackagesPricing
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
        public GetPackagesData GetPackagesPricing(string MSISDN, out string responseCode)
        {
            GetPackagesData result = new GetPackagesData();
            responseCode = "-1";
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                List<PlanServices.PackagePrice> packagePriceTables;
                VMSA.Common.ErrorHandling.ResultCode Result = client.GetPackagePrices(MSISDN, out packagePriceTables);
                if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    result.PackagesPricingTable = new List<PackagesPricingTable>();
                    responseCode = "0";
                    foreach (PlanServices.PackagePrice item in packagePriceTables)
                    {
                        result.PackagesPricingTable.Add(new PackagesPricingTable() { Plans = item.PlanIds, Price = item.Price });
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePrices", "ErrorCode="+Result.ErrorCode+ ",Message=" + Result.Message + ",MessageDetails=" + Result.MessageDetails);
                }
            }
            return result;
        }  
    }
}
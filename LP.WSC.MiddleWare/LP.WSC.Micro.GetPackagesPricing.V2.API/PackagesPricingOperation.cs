using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPackagesPricing;

namespace LP.WSC.Micro.GetPackagesPricing.V2.API
{
    public class PackagesPricingOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public List<GetPackagesByProductCodesData> GetPackagesPricing(string MSISDN,string productCodes, out ResponseResult ListResult,bool isIncludePromotion = false)
        {
            List<GetPackagesByProductCodesData> Result = new List<GetPackagesByProductCodesData>();

            int RegId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            PackagesPricing PackagesPricingObj = new PackagesPricing();
            string responseCode = "-1";
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

            List<int> ProductCodesList = productCodes.Split(',').Select(int.Parse).ToList();

            Result = PackagesPricingObj.GetPackagesPricing(MSISDN, ProductCodesList, RegId, isIncludePromotion, out responseCode);
            if (Result != null)
            {
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPackagesPricing;

namespace LP.WSC.Micro.GetPackagesPricing.API
{
    public class PackagesPricingOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public GetPackagesData GetPackagesPricing(string MSISDN, bool isIncludePromotion = false)
        {
            GetPackagesData Response = new GetPackagesData();

            int RegId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            PackagesPricing PackagesPricingObj = new PackagesPricing();
            string responseCode = "-1";
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

            Response = PackagesPricingObj.GetPackagesPricing(MSISDN, RegId, isIncludePromotion, out responseCode,);
            if (Response != null)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }
        }
    }
}
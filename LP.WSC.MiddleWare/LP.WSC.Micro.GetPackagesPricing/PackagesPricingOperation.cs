using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPackagesPricing;

namespace LP.WSC.Micro.GetPackagesPricing
{
    public class PackagesPricingOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public GetPackagesData GetPackagesPricing(string MSISDN)
        {
            GetPackagesData Response = new GetPackagesData();

            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
        
            PackagesPricing PackagesPricingObj = new PackagesPricing();
            string responseCode="-1";
            if(!string.IsNullOrEmpty(MSISDN))
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

            Response = PackagesPricingObj.GetPackagesPricing(MSISDN, out responseCode);
            if (Response != null)
              Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
         else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
    }
}
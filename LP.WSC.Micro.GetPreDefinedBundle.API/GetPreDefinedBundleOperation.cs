using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;


namespace LP.WSC.Micro.GetPreDefinedBundle.API
{
    public class GetPreDefinedBundleOperation : OperationBase
    {
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN)
        {
            GetPreDefinedBundlesResponse Response = new GetPreDefinedBundlesResponse();
            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            string responseCode = "-1";
            Response = GetPreDefinedBundleObj.GetPreDefinedBundles(MSISDN, RegId, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }



        public GetPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(string productCodes ,string MSISDN)
        {
            //List<int> zonesIds_int = zonesIds.ConvertAll(int.Parse);
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            GetPreDefinedBundlesByProductCodeResponse Response = new GetPreDefinedBundlesByProductCodeResponse();
            int RegId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            Response.PreDefinedBundles = GetPreDefinedBundleObj.GetPreDefinedBundlesByProductCodeAsync(productCodes, RegId, MSISDN, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
            Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public List<PlanFilter> GetPlanFilters()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var planConfigs = db.PlanFiltersConfiguration.ToList();
                
                if (planConfigs == null || !planConfigs.Any())
                {
                    return new List<PlanFilter>();
                }

                var result = new List<PlanFilter>();

                foreach (var p in planConfigs)
                {
                    int code = 0;
                    if (!string.IsNullOrWhiteSpace(p.ProductCode))
                    {
                        int.TryParse(p.ProductCode.Trim(), out code);
                    }

                    var planFilter = new PlanFilter
                    {
                        ProductCode = code,
                        Validity = string.IsNullOrEmpty(p.Validity)
                            ? new List<string>()
                            : JsonConvert.DeserializeObject<List<string>>(p.Validity),
                        RangeBars = string.IsNullOrEmpty(p.RangeBars)
                            ? new List<RangeBar>()
                            : JsonConvert.DeserializeObject<List<RangeBar>>(p.RangeBars)
                    };

                    result.Add(planFilter);
                }

                return result;
            }
        }

        public List<PlanBanner> GetPlanBanners()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var planBannersConfigs = db.PlanBannersConfiguration.ToList();

                if (planBannersConfigs == null || !planBannersConfigs.Any())
                {
                    return new List<PlanBanner>();
                }

                var result = new List<PlanBanner>();

                foreach (var p in planBannersConfigs)
                {
                    var planBanner = new PlanBanner
                    {
                        UID = p.UId,
                        Action = p.CTA,                        
                        Extras = string.IsNullOrEmpty(p.Extras)
                            ? new BannerDetails()
                            : JsonConvert.DeserializeObject<BannerDetails>(p.Extras)
                    };

                    result.Add(planBanner);
                }

                return result;
            }
        }
    }
}
   

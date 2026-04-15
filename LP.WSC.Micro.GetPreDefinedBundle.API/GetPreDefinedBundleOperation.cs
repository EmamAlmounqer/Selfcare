using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.ExternalProductAPIs;
using Service = LP.WSC.Core.POPlanServices.Service;
using PredefinedPlan = LP.WSC.Core.POPlanServices.PredefinedPlan;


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

        /// <summary>
        /// Gets plan filters. For Virgin (or when productCode not in Friendi list): reads from DB (PlanFiltersConfiguration).
        /// For Friendi product code: derives filters in-memory from SRE (GetPredefinedPlans + GetServices + GetCountriesWithOperators).
        /// When productCode is omitted and PlanFilters_ProductCodes is set, returns filters for each code in that list (Friendi from SRE, others from DB).
        /// </summary>
        public List<PlanFilter> GetPlanFilters(string productCode = null)
        {
            var friendiProductCodes = GetFriendiProductCodes();

            if (!string.IsNullOrWhiteSpace(productCode))
            {
                int productCodeInt = 0;
                int.TryParse(productCode.Trim(), out productCodeInt);
                bool isFriendi = friendiProductCodes.Contains(productCode.Trim(), StringComparer.OrdinalIgnoreCase);
                if (isFriendi && productCodeInt != 0)
                    return GetPlanFiltersFromAvailablePacks(productCodeInt);
                var fromDb = GetPlanFiltersFromDb();
                if (productCodeInt != 0)
                    return fromDb.Where(f => f.ProductCode == productCodeInt).ToList();
                return fromDb;
            }

            var productCodesConfig = GetPlanFiltersProductCodes();
            if (productCodesConfig != null && productCodesConfig.Count > 0)
            {
                var result = new List<PlanFilter>();
                var dbFilters = GetPlanFiltersFromDb();
                foreach (var codeStr in productCodesConfig)
                {
                    int code = 0;
                    if (!int.TryParse(codeStr?.Trim(), out code) || code == 0) continue;
                    bool isFriendi = friendiProductCodes.Contains(codeStr.Trim(), StringComparer.OrdinalIgnoreCase);
                    if (isFriendi)
                    {
                        var friendiFilters = GetPlanFiltersFromAvailablePacks(code);
                        if (friendiFilters != null && friendiFilters.Count > 0)
                            result.AddRange(friendiFilters);
                    }
                    else
                    {
                        var match = dbFilters.FirstOrDefault(f => f.ProductCode == code);
                        if (match != null)
                            result.Add(match);
                    }
                }
                if (result.Count > 0)
                    return result;
            }

            return GetPlanFiltersFromDb();
        }

        private static List<string> GetPlanFiltersProductCodes()
        {
            var config = ConfigurationManager.AppSettings["PlanFilters_ProductCodes"];
            if (string.IsNullOrWhiteSpace(config)) return new List<string>();
            return config.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
        }

        private static List<string> GetFriendiProductCodes()
        {
            var config = ConfigurationManager.AppSettings["PlanFilters_FriendiProductCodes"];
            if (string.IsNullOrWhiteSpace(config)) return new List<string>();
            return config.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
        }

        private List<PlanFilter> GetPlanFiltersFromAvailablePacks(int productCode)
        {
            var availablePacks = PlanFiltersFromSRE.GetAvailablePacksFromSRE(productCode);
            if (availablePacks == null)
                return new List<PlanFilter>();

            var result = new List<PlanFilter>();
            var packTypes = new[]
            {
                new { Key = "combo", Packs = availablePacks.ComboPacks },
                new { Key = "data", Packs = availablePacks.DataPacks },
                new { Key = "minutes", Packs = availablePacks.CallPacks }
            };

            foreach (var pt in packTypes)
            {
                var packs = pt.Packs ?? new List<PackForFilter>();
                var bounds = PlanFiltersFromSRE.ComputeFilterBoundsFromPacks(packs);
                if (bounds == null)
                    bounds = new FilterBoundsResult();

                result.Add(BuildPlanFilterFromBounds(productCode, bounds, pt.Key));
            }

            return result;
        }

        private static PlanFilter BuildPlanFilterFromBounds(int productCode, FilterBoundsResult bounds, string packType)
        {
            return new PlanFilter
            {
                ProductCode = productCode,
                PackType = packType,
                Validity = (bounds.ValidityDays ?? new List<double>()).Select(d => d.ToString()).ToList(),
                CallingDestinations = bounds.Countries ?? new List<string>(),
                RangeBars = new List<RangeBar>
                {
                    new RangeBar
                    {
                        Id = 1,
                        Type = "price",
                        MinValue = bounds.MinPrice,
                        MaxValue = bounds.MaxPrice > bounds.MinPrice ? bounds.MaxPrice : bounds.MinPrice + 1,
                        IsUnlimited = false
                    },
                    new RangeBar
                    {
                        Id = 2,
                        Type = "Data",
                        MinValue = bounds.MinDataGB,
                        MaxValue = bounds.MaxDataGB > bounds.MinDataGB ? bounds.MaxDataGB : bounds.MinDataGB + 1,
                        IsUnlimited = bounds.HasUnlimitedData
                    },
                    new RangeBar
                    {
                        Id = 3,
                        Type = "minutes",
                        MinValue = bounds.MinMinutes,
                        MaxValue = bounds.MaxMinutes > bounds.MinMinutes ? bounds.MaxMinutes : bounds.MinMinutes + 1,
                        IsUnlimited = bounds.HasUnlimitedMinutes
                    }
                }
            };
        }

        private List<PlanFilter> GetPlanFiltersFromDb()
        {
            var result = new List<PlanFilter>();
            using (WSCEntities db = new WSCEntities())
            {
                var planConfigs = db.PlanFiltersConfiguration.ToList();
                if (planConfigs == null || !planConfigs.Any())
                    return result;

                foreach (var p in planConfigs)
                {
                    int code = 0;
                    if (!string.IsNullOrWhiteSpace(p.ProductCode))
                        int.TryParse(p.ProductCode.Trim(), out code);

                    var planFilter = new PlanFilter
                    {
                        ProductCode = code,
                        Validity = string.IsNullOrEmpty(p.Validity)
                            ? new List<string>()
                            : JsonConvert.DeserializeObject<List<string>>(p.Validity),
                        RangeBars = string.IsNullOrEmpty(p.RangeBars)
                            ? new List<RangeBar>()
                            : JsonConvert.DeserializeObject<List<RangeBar>>(p.RangeBars),
                        CallingDestinations = new List<string>(),
                        PackType = null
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
   

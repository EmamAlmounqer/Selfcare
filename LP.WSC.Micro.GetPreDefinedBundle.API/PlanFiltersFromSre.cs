using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.Utilites;
using Service = LP.WSC.Core.POPlanServices.Service;
using PredefinedPlan = LP.WSC.Core.POPlanServices.PredefinedPlan;
using eMeasurementUnit = LP.WSC.Core.POPlanServices.eMeasurementUnit;

namespace LP.WSC.Micro.GetPreDefinedBundle.API
{
    /// <summary>
    /// Result of computing filter bounds from SRE plans/services. Used by PlanFilters for Friendi.
    /// </summary>
    internal class FilterBoundsResult
    {
        public int MinPrice { get; set; }
        public int MaxPrice { get; set; }
        public int MinDataGB { get; set; }
        public int MaxDataGB { get; set; }
        public bool HasUnlimitedData { get; set; }
        public int MinMinutes { get; set; }
        public int MaxMinutes { get; set; }
        public bool HasUnlimitedMinutes { get; set; }
        public List<double> ValidityDays { get; set; }
        public List<string> Countries { get; set; }
    }

    /// <summary>
    /// One "pack" for filter computation. Mirrors AvailablePacks v8: each combo plan or standalone service becomes one pack;
    /// we then compute min/max from all packs (same as GetPlans.ComputeFilterBoundsFromPacks).
    /// </summary>
    internal class PackForFilter
    {
        public decimal Price { get; set; }
        public double ValidityInDays { get; set; }
        public decimal DataGB { get; set; }  // -1 = unlimited
        public decimal Minutes { get; set; } // -1 = unlimited
        public List<string> Countries { get; set; }
    }

    /// <summary>
    /// Combined response of combo, data, and call packs from SRE. Same structure as GetPlansOperation.AvailablePacks
    /// when fetchAll: three separate lists returned in a single response, then filters are computed from all of them.
    /// </summary>
    internal class AvailablePacksFromSREResult
    {
        public List<PackForFilter> ComboPacks { get; set; }
        public List<PackForFilter> DataPacks { get; set; }
        public List<PackForFilter> CallPacks { get; set; }
    }

    /// <summary>
    /// Derives plan filter bounds from SRE (GetPredefinedPlans, GetServices, GetCountriesWithOperators)
    /// without depending on GetPlans v8. Aligns with GetPlans data/call service types and unit conversion.
    /// </summary>
    internal static class PlanFiltersFromSRE
    {
        private const string DefaultComboServiceTypes = "3,1,13,4,10,30,32,29";
        private const string DefaultDataServiceTypes = "3,10,30";
        private const string DefaultCallServiceTypes = "1,13,4,29,32";

        /// <summary>ServiceChargingType list used by GetPlans for Friendi/product 5 to get all bundle types.</summary>
        private static readonly List<eServiceChargingType> DefaultServiceChargingTypes = new List<eServiceChargingType>
        {
            eServiceChargingType.RenewableBundle,
            eServiceChargingType.NonRenewableBundle,
            eServiceChargingType.StandaloneRenewable
        };

        /// <summary>Broader list including Promotion - used for product 5 / Friendi so SRE returns plans and services.</summary>
        private static readonly List<eServiceChargingType> FriendiServiceChargingTypes = new List<eServiceChargingType>
        {
            eServiceChargingType.RenewableBundle,
            eServiceChargingType.NonRenewableBundle,
            eServiceChargingType.Promotion,
            eServiceChargingType.StandaloneRenewable
        };

        private static HashSet<int> GetDataServiceTypeIds()
        {
            var config = ConfigurationManager.AppSettings["AvailablePacks_DataServiceTypes"] ?? DefaultDataServiceTypes;
            return ParseIdSet(config, DefaultDataServiceTypes);
        }

        private static HashSet<int> GetCallServiceTypeIds()
        {
            var config = ConfigurationManager.AppSettings["AvailablePacks_CallServiceTypes"] ?? DefaultCallServiceTypes;
            return ParseIdSet(config, DefaultCallServiceTypes);
        }

        private static List<int> GetComboServiceTypeIdsList()
        {
            var config = ConfigurationManager.AppSettings["AvailablePacks_ComboServiceTypes"] ?? DefaultComboServiceTypes;
            var set = ParseIdSet(config, DefaultComboServiceTypes);
            return set == null || set.Count == 0 ? DefaultComboServiceTypes.Split(',').Select(s => int.Parse(s.Trim())).ToList() : set.ToList();
        }

        /// <summary>Same as GetPlans.AvailablePacks: when list contains DATA or DATA_SOCIAL, include both so SRE returns same services.</summary>
        private static List<int> ExpandDataServiceTypesList(List<int> listIds)
        {
            if (listIds == null) return new List<int>();
            var list = new List<int>(listIds);
            if (list.Contains((int)PlanType.DATA) || list.Contains((int)PlanType.DATA_SOCIAL))
            {
                list.Add((int)PlanType.DATA_SOCIAL);
                list.Add((int)PlanType.DATA);
            }
            return list.Distinct().ToList();
        }

        private static HashSet<int> ParseIdSet(string value, string fallback)
        {
            var source = !string.IsNullOrWhiteSpace(value) ? value : fallback;
            var set = new HashSet<int>();
            foreach (var part in source.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int id;
                if (int.TryParse(part.Trim(), out id))
                    set.Add(id);
            }
            if (set.Count == 0 && !string.IsNullOrWhiteSpace(fallback))
            {
                foreach (var part in fallback.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int id;
                    if (int.TryParse(part.Trim(), out id))
                        set.Add(id);
                }
            }
            return set;
        }

        /// <summary>Pack type for combo (7). Same config as GetPlans: AvailablePacks_PackTypeCombo. Used only for GetPredefinedPlans when product is not Friendi. GetPlans does not pass pack type to GetServices.</summary>
        private static int? GetPackTypeComboConfig()
        {
            var val = ConfigurationManager.AppSettings["AvailablePacks_PackTypeCombo"];
            if (string.IsNullOrWhiteSpace(val)) return null;
            int id;
            if (int.TryParse(val.Trim(), out id) && id > 0) return id;
            return null;
        }

        private static bool IsFriendiProduct(int productCode)
        {
            var config = ConfigurationManager.AppSettings["PlanFilters_FriendiProductCodes"];
            if (string.IsNullOrWhiteSpace(config)) return (productCode == 5);
            var codes = config.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
            return productCode == 5 || codes.Contains(productCode.ToString(), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Same as GetPlansOperation.AvailablePacks when fetchAll: retrieves combo, data, and call packs from SRE separately,
        /// then returns them in a single combined response. After this, call ComputeFilterBoundsFromAvailablePacks to get min/max filters.
        /// </summary>
        public static AvailablePacksFromSREResult GetAvailablePacksFromSRE(int productCode)
        {
            var dataServiceTypeIds = GetDataServiceTypeIds();
            var callServiceTypeIds = GetCallServiceTypeIds();
            // Match GetPlans: expand data list to include both DATA and DATA_SOCIAL when either is present
            var dataListIds = ExpandDataServiceTypesList(dataServiceTypeIds.ToList());
            var callListIds = callServiceTypeIds.ToList();
            var comboListIds = GetComboServiceTypeIdsList();
            var isFriendi = IsFriendiProduct(productCode);
            var chargingTypes = isFriendi ? FriendiServiceChargingTypes : DefaultServiceChargingTypes;
            var result = new AvailablePacksFromSREResult
            {
                ComboPacks = new List<PackForFilter>(),
                DataPacks = new List<PackForFilter>(),
                CallPacks = new List<PackForFilter>()
            };

            try
            {
                Trace.WriteLine(string.Format("[PlanFilters] GetAvailablePacksFromSRE productCode={0} isFriendi={1} comboListIds={2} dataListIds={3} callListIds={4}",
                    productCode, isFriendi, comboListIds != null ? comboListIds.Count : 0, dataListIds != null ? dataListIds.Count : 0, callListIds != null ? callListIds.Count : 0));

                using (var client = new POPlanServices())
                {
                    ResultCode resultCode;
                    var countriesWithOperators = client.GetCountriesWithOperators(LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCode, out resultCode) ?? new List<Country>();
                    Trace.WriteLine(string.Format("[PlanFilters] GetCountriesWithOperators resultCode={0} countriesCount={1}", resultCode != null ? resultCode.ErrorCode + " " + (resultCode.MessageDetails ?? "") : "null", countriesWithOperators != null ? countriesWithOperators.Count : 0));

                    // 1) COMBO: GetPredefinedPlans – match GetPlans.AvailablePacks exactly. For Friendi (e.g. product 5) when filter is null GetPlans uses ProductCode + ChannelID only (no PackageTypeID), so we do the same.
                    var predefinedRequest = new ServiceRequest
                    {
                        ProductCode = productCode,
                        ChannelID = 1
                    };
                    var packTypeCombo = GetPackTypeComboConfig();
                    if (packTypeCombo.HasValue && !isFriendi)
                        predefinedRequest.PackageTypeID = packTypeCombo.Value;
                    // For Friendi do not set PackageTypeID so SRE returns same plans as AvailablePacks v8 (filter=null path).

                    var predefinedPlans = client.GetPredefinedPlans(predefinedRequest, out resultCode);
                    Trace.WriteLine(string.Format("[PlanFilters] GetPredefinedPlans resultCode={0} plansCount={1} PackageTypeID={2}",
                        resultCode != null ? resultCode.ErrorCode + " " + (resultCode.MessageDetails ?? "") : "null", predefinedPlans != null ? predefinedPlans.Count : 0, predefinedRequest.PackageTypeID));
                    if (predefinedPlans != null)
                    {
                        foreach (var plan in predefinedPlans)
                            AddPackFromPredefinedPlan(plan, countriesWithOperators, dataServiceTypeIds, callServiceTypeIds, result.ComboPacks);
                    }
                    var comboCountBefore = result.ComboPacks.Count;
                    AddPacksFromServices(client, productCode, comboListIds, chargingTypes, countriesWithOperators, dataServiceTypeIds, callServiceTypeIds, result.ComboPacks, "Combo");
                    Trace.WriteLine(string.Format("[PlanFilters] AddPacksFromServices Combo packsAdded={0}", result.ComboPacks.Count - comboCountBefore));

                    // 2) DATA: same as AvailablePacks(..., DATA_SERVICE_TYPES, PACK_TYPE_SINGLE) – GetServices(data types)
                    AddPacksFromServices(client, productCode, dataListIds, chargingTypes, countriesWithOperators, dataServiceTypeIds, callServiceTypeIds, result.DataPacks, "Data");
                    // 3) CALL: same as AvailablePacks(..., CALL_SERVICE_TYPES, PACK_TYPE_SINGLE) – GetServices(call types)
                    AddPacksFromServices(client, productCode, callListIds, chargingTypes, countriesWithOperators, dataServiceTypeIds, callServiceTypeIds, result.CallPacks, "Call");

                    Trace.WriteLine(string.Format("[PlanFilters] GetAvailablePacksFromSRE done ComboPacks={0} DataPacks={1} CallPacks={2}",
                        result.ComboPacks != null ? result.ComboPacks.Count : 0, result.DataPacks != null ? result.DataPacks.Count : 0, result.CallPacks != null ? result.CallPacks.Count : 0));
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(string.Format("[PlanFilters] GetAvailablePacksFromSRE exception: {0}", ex));
                return null;
            }

            return result;
        }

        /// <summary>
        /// Computes filter bounds (min/max price, data, minutes, validity, calling destinations) from the combined
        /// combo + data + call packs. Call this after GetAvailablePacksFromSRE.
        /// </summary>
        public static FilterBoundsResult ComputeFilterBoundsFromAvailablePacks(AvailablePacksFromSREResult availablePacks)
        {
            if (availablePacks == null) return null;
            var allPacks = new List<PackForFilter>();
            if (availablePacks.ComboPacks != null) allPacks.AddRange(availablePacks.ComboPacks);
            if (availablePacks.DataPacks != null) allPacks.AddRange(availablePacks.DataPacks);
            if (availablePacks.CallPacks != null) allPacks.AddRange(availablePacks.CallPacks);
            return ComputeFilterBoundsFromPacks(allPacks);
        }

        /// <summary>
        /// Convenience: fetch all packs from SRE then compute filter bounds. Equivalent to GetAvailablePacksFromSRE then ComputeFilterBoundsFromAvailablePacks.
        /// </summary>
        public static FilterBoundsResult ComputeFilterBoundsFromSRE(int productCode)
        {
            var availablePacks = GetAvailablePacksFromSRE(productCode);
            return ComputeFilterBoundsFromAvailablePacks(availablePacks);
        }

        /// <summary>
        /// One predefined plan (combo) → one pack. Same data as GetPlans when building availablePacks from PredefinedPlan.
        /// </summary>
        private static void AddPackFromPredefinedPlan(PredefinedPlan plan, List<Country> countriesWithOperators,
            HashSet<int> dataServiceTypeIds, HashSet<int> callServiceTypeIds, List<PackForFilter> allPacks)
        {
            if (plan?.ServiceList == null) return;
            decimal price = plan.PlanPrice != null ? plan.PlanPrice.NetCost : 0;
            if (price <= 0 && plan.ServiceList.Count > 0)
                price = plan.ServiceList.Sum(s => s != null ? s.Cost : 0);
            int validity = plan.ServiceList.Select(s => s.DurationInDays).FirstOrDefault();
            var countries = GetCountriesFromServices(plan.ServiceList, countriesWithOperators);
            decimal dataGb = GetTotalDataInGBFromServices(plan.ServiceList, dataServiceTypeIds);
            decimal minutes = GetTotalCallMinutesFromServices(plan.ServiceList, callServiceTypeIds);
            allPacks.Add(new PackForFilter
            {
                Price = price,
                ValidityInDays = validity,
                DataGB = dataGb,
                Minutes = minutes,
                Countries = countries
            });
        }

        /// <summary>
        /// GetServices(serviceTypeIds) → one pack per service. Include all ChargingTypes (including Promotion) so filter bounds get data when SRE returns only promotions.
        /// </summary>
        private static void AddPacksFromServices(POPlanServices client, int productCode, List<int> serviceTypeIds,
            List<eServiceChargingType> chargingTypes, List<Country> countriesWithOperators,
            HashSet<int> dataServiceTypeIds, HashSet<int> callServiceTypeIds, List<PackForFilter> allPacks, string source = null)
        {
            if (serviceTypeIds == null || serviceTypeIds.Count == 0) return;
            ResultCode resultCode;
            var availableServices = client.GetServices(new ServiceRequest
            {
                ServiceTypes = serviceTypeIds,
                ProductCode = productCode,
                ServiceChargingType = chargingTypes ?? DefaultServiceChargingTypes
            }, out resultCode);
            if (!string.IsNullOrEmpty(source))
                Trace.WriteLine(string.Format("[PlanFilters] GetServices({0}) resultCode={1} servicesCount={2} serviceTypeIds={3}",
                    source, resultCode != null ? resultCode.ErrorCode + " " + (resultCode.MessageDetails ?? "") : "null", availableServices != null ? availableServices.Count : 0, string.Join(",", serviceTypeIds ?? new List<int>())));
            if (availableServices == null) return;
            foreach (var svc in availableServices)
            {
                if (svc == null) continue;
                decimal dataGb = 0;
                decimal minutes = 0;
                if (dataServiceTypeIds != null && dataServiceTypeIds.Contains((int)svc.ServiceType))
                    dataGb = ServiceDataToGB(svc);
                if (callServiceTypeIds != null && callServiceTypeIds.Contains((int)svc.ServiceType))
                    minutes = ServiceMinutes(svc);
                allPacks.Add(new PackForFilter
                {
                    Price = svc.Cost,
                    ValidityInDays = svc.DurationInDays,
                    DataGB = dataGb,
                    Minutes = minutes,
                    Countries = GetCountriesFromService(svc, countriesWithOperators)
                });
            }
        }

        /// <summary>
        /// Compute min/max price, data, minutes, validity days, and calling destinations from a list of packs. Same logic as GetPlans.ComputeFilterBoundsFromPacks. Public so callers can compute bounds per pack type (combo, data, call).
        /// </summary>
        public static FilterBoundsResult ComputeFilterBoundsFromPacks(List<PackForFilter> packs)
        {
            var result = new FilterBoundsResult();
            if (packs == null || packs.Count == 0)
                return result;

            var prices = new List<decimal>();
            var dataGbList = new List<decimal>();
            var minutesList = new List<decimal>();
            var validityDaysSet = new HashSet<double>();
            var countriesSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasUnlimitedData = false;
            bool hasUnlimitedMinutes = false;

            foreach (var pack in packs)
            {
                if (pack == null) continue;
                if (pack.Price > 0)
                    prices.Add(pack.Price);
                if (pack.ValidityInDays > 0)
                    validityDaysSet.Add(pack.ValidityInDays);
                if (pack.Countries != null)
                    foreach (var c in pack.Countries)
                        if (!string.IsNullOrWhiteSpace(c))
                            countriesSet.Add(c.Trim());
                if (pack.DataGB < 0)
                    hasUnlimitedData = true;
                else if (pack.DataGB > 0)
                    dataGbList.Add(pack.DataGB);
                if (pack.Minutes < 0)
                    hasUnlimitedMinutes = true;
                else if (pack.Minutes > 0)
                    minutesList.Add(pack.Minutes);
            }

            result.MinPrice = prices.Count > 0 ? (int)prices.Min() : 0;
            result.MaxPrice = prices.Count > 0 ? (int)Math.Ceiling(prices.Max()) : 0;
            result.MinDataGB = dataGbList.Count > 0 ? (int)dataGbList.Min() : 0;
            result.MaxDataGB = dataGbList.Count > 0 ? (int)Math.Ceiling(dataGbList.Max()) : 0;
            result.HasUnlimitedData = hasUnlimitedData;
            result.MinMinutes = minutesList.Count > 0 ? (int)minutesList.Min() : 0;
            result.MaxMinutes = minutesList.Count > 0 ? (int)Math.Ceiling(minutesList.Max()) : 0;
            result.HasUnlimitedMinutes = hasUnlimitedMinutes;
            result.ValidityDays = validityDaysSet.OrderBy(x => x).ToList();
            result.Countries = countriesSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            return result;
        }

        private static List<string> GetCountriesFromServices(IEnumerable<Service> services, List<Country> countriesWithOperators)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (services == null || countriesWithOperators == null) return new List<string>();
            foreach (var s in services)
                AddCountriesFromService(s, countriesWithOperators, set);
            return set.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static List<string> GetCountriesFromService(Service s, List<Country> countriesWithOperators)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (s?.ZoneIds == null || countriesWithOperators == null) return new List<string>();
            AddCountriesFromService(s, countriesWithOperators, set);
            return set.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static void AddCountriesFromServices(IEnumerable<Service> services, List<Country> countriesWithOperators, HashSet<string> countriesSet)
        {
            if (services == null || countriesWithOperators == null) return;
            foreach (var s in services)
                AddCountriesFromService(s, countriesWithOperators, countriesSet);
        }

        private static void AddCountriesFromService(Service s, List<Country> countriesWithOperators, HashSet<string> countriesSet)
        {
            if (s?.ZoneIds == null || countriesWithOperators == null) return;
            foreach (int zoneId in s.ZoneIds)
            {
                foreach (var c in countriesWithOperators.Where(x => x.ZoneIds != null && x.ZoneIds.Contains(zoneId)))
                {
                    if (!string.IsNullOrWhiteSpace(c.CountryCodeISO3))
                        countriesSet.Add(c.CountryCodeISO3.Trim());
                }
            }
        }

        private static decimal GetTotalDataInGBFromServices(IEnumerable<Service> services, HashSet<int> dataServiceTypeIds)
        {
            if (services == null) return 0;
            decimal totalBytes = 0;
            foreach (var s in services)
            {
                if (s == null) continue;
                if (dataServiceTypeIds == null || !dataServiceTypeIds.Contains((int)s.ServiceType)) continue;
                long val = s.InitialValue;
                if (val < 0) return -1;
                totalBytes += BytesFromService(s);
            }
            return totalBytes / (1024m * 1024m * 1024m);
        }

        private static decimal GetTotalCallMinutesFromServices(IEnumerable<Service> services, HashSet<int> callServiceTypeIds)
        {
            if (services == null) return 0;
            decimal totalMs = 0;
            foreach (var s in services)
            {
                if (s == null) continue;
                if (callServiceTypeIds == null || !callServiceTypeIds.Contains((int)s.ServiceType)) continue;
                long val = s.InitialValue;
                if (val < 0) return -1;
                totalMs += MinutesToMilliseconds(s);
            }
            return totalMs / 60000m;
        }

        private static decimal ServiceDataToGB(Service s)
        {
            if (s == null) return 0;
            if (s.InitialValue < 0) return -1;
            decimal bytes = BytesFromService(s);
            return bytes / (1024m * 1024m * 1024m);
        }

        private static decimal BytesFromService(Service s)
        {
            if (s == null) return 0;
            long v = s.InitialValue;
            switch (s.Unit)
            {
                case eMeasurementUnit.BYTES:
                    return v;
                default:
                    return v; // assume bytes when unknown for data
            }
        }

        private static decimal ServiceMinutes(Service s)
        {
            if (s == null) return 0;
            if (s.InitialValue < 0) return -1;
            decimal ms = MinutesToMilliseconds(s);
            return ms / 60000m;
        }

        private static decimal MinutesToMilliseconds(Service s)
        {
            if (s == null) return 0;
            decimal v = s.InitialValue;
            switch (s.Unit)
            {
                case eMeasurementUnit.MilliSeconds:
                    return v;
                case eMeasurementUnit.Seconds:
                    return v * 1000m;
                case eMeasurementUnit.Minutes:
                    return v * 60000m;
                default:
                    return v;
            }
        }
    }
}

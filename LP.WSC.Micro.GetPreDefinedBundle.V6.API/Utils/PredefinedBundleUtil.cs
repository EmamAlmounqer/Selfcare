using LP.WSC.Core.POPlanServices;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.GetPreDefinedBundle.V6.API.Utils
{
    public static class PredefinedBundleUtil
    {
        private static readonly Dictionary<string, int> PackTagOrder = new Dictionary<string, int>()
        {
            { "indemand", 1 },
            { "mostpopular", 2 },
            { "recommended", 3 }
        };

        private static readonly Dictionary<string, int> PrepaidServicesOrder = new Dictionary<string, int>()
        {
            { eServiceType.DATA.ToString(), 1 },
            { eServiceType.VOICE_FLEXI.ToString().Replace("_", "-"), 2 },
            { eServiceType.VOICE_LCL.ToString().Replace("_", "-"), 3 },
            { eServiceType.DATA_SOCIAL.ToString().Replace("_", "-"), 4 }
        };

        private static readonly Dictionary<string, int> PostpaidServicesOrder = new Dictionary<string, int>()
        {
            { eServiceType.DATA.ToString(), 1 },
            { eServiceType.DATA_SOCIAL.ToString().Replace("_", "-"), 2 },
            { eServiceType.VOICE_LCL.ToString().Replace("_", "-"), 3 },
            { eServiceType.VOICE_IN_ROM.ToString().Replace("_", "-"), 4 },
            { eServiceType.VOICE_OUT_ROM.ToString().Replace("_", "-"), 5 },
            { eServiceType.SMS_LCL.ToString().Replace("_", "-"), 6 }
        };

        private static readonly Dictionary<string, int> InternetServicesOrder = new Dictionary<string, int>()
        {
            { eServiceType.DATA.ToString(), 1 },
            { eServiceType.DATA_SOCIAL.ToString(), 2 }
        };

        public static List<PreDefinedBundleV4> SortBundles(List<PreDefinedBundleV4> bundles)
        {
            if (bundles == null || bundles.Count == 0)
                return bundles;

            var withPackTag = bundles
                .Where(b => !string.IsNullOrWhiteSpace(b.PackTag) && PackTagOrder.ContainsKey(b.PackTag.ToLower()))
                .OrderBy(b => PackTagOrder[b.PackTag.ToLower()])
                .ThenBy(b => b.Name)
                .Select(b =>
                {
                    b.Plan = SortPlans(b.Plan, GetServiceOrderDictionary(b.ProductCode));
                    return b;
                })
                .ToList();

            var withoutPackTag = bundles
                .Where(b => string.IsNullOrWhiteSpace(b.PackTag) || !PackTagOrder.ContainsKey(b.PackTag.ToLower()))
                .Select(b =>
                {
                    b.Plan = SortPlans(b.Plan, GetServiceOrderDictionary(b.ProductCode));
                    return b;
                })
                .ToList();

            return withPackTag.Concat(withoutPackTag).ToList();
        }

        public static List<PreDefinedPlan> SortPlans(List<PreDefinedPlan> plans, Dictionary<string, int> serviceOrder)
        {
            if (plans == null || plans.Count == 0)
                return plans;

            if (serviceOrder == null)
                serviceOrder = new Dictionary<string, int>();
            return plans
                .OrderBy(p => serviceOrder.ContainsKey(p.Type?.ToUpper())
                    ? serviceOrder[p.Type.ToUpper()]
                    : int.MaxValue)
                .ToList();
        }

        public static string GetHighlightService(PreDefinedBundleV4 bundle)
        {
            if (bundle?.Plan == null || !bundle.Plan.Any())
                return string.Empty;

            if (bundle.Plan.Any(p =>
                p.Type.Equals(eServiceType.VOICE_FLEXI.ToString().Replace("_", "-"), StringComparison.OrdinalIgnoreCase)))
            {
                return eServiceType.VOICE_FLEXI.ToString().Replace("_", "-");
            }

            if (bundle.Plan.Any(p =>
                p.Type.Equals(eServiceType.DATA.ToString(), StringComparison.OrdinalIgnoreCase)))
            {
                return eServiceType.DATA.ToString();
            }

            var serviceOrder = GetServiceOrderDictionary(bundle.ProductCode);
            if (serviceOrder == null || serviceOrder.Count == 0)
                return string.Empty;

            var availableServices = bundle.Plan
                .Select(p => p.Type)
                .Where(type => serviceOrder.ContainsKey(type))
                .ToList();

            if (!availableServices.Any())
                return string.Empty;

            var highlightType = availableServices
                .OrderBy(type => serviceOrder[type])
                .First();

            return highlightType.Replace("_", "-");
        }

        private static Dictionary<string, int> GetServiceOrderDictionary(int productCode)
        {
            switch (productCode)
            {
                case 1:
                    return PrepaidServicesOrder;
                case 10:
                    return PostpaidServicesOrder;
                case 8:
                case 9:
                    return InternetServicesOrder;
                default:
                    return PrepaidServicesOrder;
            }
        }
    }
}
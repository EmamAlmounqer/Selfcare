using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Core.General
{
    /// <summary>
    /// Maps PO <see cref="eServiceType"/> to FE PackageType tokens (DATA, Mix, VOICE-LCL, etc.).
    /// Combo/mixed selections resolve to Mix.
    /// </summary>
    public static class PackageTypeResolver
    {
        public const string Mix = "Mix";

        /// <summary>
        /// Resolves PackageType for Confirmation/SavedPlans from bundle flags, predefined mix, and PO services.
        /// Multiple distinct package types are comma-separated without spaces (e.g. DATA,DATA-SOCIAL).
        /// </summary>
        /// <param name="planTypeStringsFallback">When PO returns no services, map from saved plan line-item Type strings (catalogue / PlanType name).</param>
        public static string Resolve(bool isBundle, bool hasPredefinedMultiService, IEnumerable<Service> services, IEnumerable<string> planTypeStringsFallback = null)
        {
            if (isBundle || hasPredefinedMultiService)
                return Mix;

            var tokens = new HashSet<string>(StringComparer.Ordinal);
            AppendTokensFromServices(services, tokens);

            if (tokens.Count == 0)
                AppendTokensFromPlanTypeStrings(planTypeStringsFallback, tokens);

            if (tokens.Count == 0)
                return string.Empty;

            if (IsMixedDataAndVoice(tokens))
                return Mix;

            return string.Join(",", tokens.OrderBy(t => t, StringComparer.Ordinal));
        }

        private static void AppendTokensFromServices(IEnumerable<Service> services, HashSet<string> tokens)
        {
            if (services == null)
                return;
            var list = services as IList<Service> ?? services.ToList();
            foreach (var s in list)
            {
                var mapped = CanonicalPackageToken(MapServiceType(s.ServiceType));
                if (!string.IsNullOrEmpty(mapped))
                    tokens.Add(mapped);
            }
        }

        private static void AppendTokensFromPlanTypeStrings(IEnumerable<string> planTypeStringsFallback, HashSet<string> tokens)
        {
            if (planTypeStringsFallback == null)
                return;
            foreach (var raw in planTypeStringsFallback)
            {
                if (string.IsNullOrWhiteSpace(raw))
                    continue;
                if (TryMapPlanTypeDisplayString(raw, out var token) && !string.IsNullOrEmpty(token))
                    tokens.Add(token);
            }
        }

        /// <summary>
        /// Parses DB/catalogue type strings (enum names or PlanType.Name) into PackageType tokens.
        /// </summary>
        internal static bool TryMapPlanTypeDisplayString(string raw, out string token)
        {
            token = null;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            if (string.Equals(raw.Trim(), "Mix", StringComparison.OrdinalIgnoreCase))
            {
                token = Mix;
                return true;
            }

            var compact = raw.Trim().Replace(" ", "").Replace("-", "_");
            if (string.IsNullOrEmpty(compact))
                return false;

            if (Enum.TryParse(compact, true, out eServiceType st))
            {
                token = CanonicalPackageToken(MapServiceType(st));
                return !string.IsNullOrEmpty(token);
            }

            // Some DB Name values may omit underscore (e.g. "DATASOCIAL")
            foreach (var value in Enum.GetNames(typeof(eServiceType)))
            {
                if (string.Equals(value, compact, StringComparison.OrdinalIgnoreCase))
                {
                    if (Enum.TryParse(value, false, out eServiceType parsed))
                    {
                        token = CanonicalPackageToken(MapServiceType(parsed));
                        return !string.IsNullOrEmpty(token);
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Maps one PO service type to the canonical FE PackageType token.
        /// </summary>
        public static string MapServiceType(eServiceType serviceType)
        {
            switch (serviceType)
            {
                case eServiceType.DATA:
                    return "DATA";
                case eServiceType.DATA_SOCIAL:
                    return "DATA-SOCIAL";
                case eServiceType.DATA_CAPPED:
                    return "DATA-CAPPED";
                case eServiceType.DATA_ROM:
                    return "DATA-ROM";
                case eServiceType.VOICE_LCL:
                    return "VOICE-LCL";
                case eServiceType.VOICE_INT:
                    return "VOICE-INT";
                case eServiceType.VOICE_ON_NET:
                    return "VOICE-ON-NET";
                case eServiceType.VOICE_FLEXI:
                    return "VOICE-FLEXI";
                case eServiceType.VOICE_CAPPED:
                    return "VOICE-CAPPED";
                case eServiceType.VOICE_IN_ROM:
                    return "VOICE-IN-ROM";
                case eServiceType.VOICE_OUT_ROM:
                    return "VOICE-OUT-ROM";
                case eServiceType.VOICE_OUT_ROM_LOCAL:
                    return "VOICE-OUT-ROM-LOCAL";
                case eServiceType.VOICE_OUT_ROM_HOME:
                    return "VOICE-OUT-ROM-HOME";
                case eServiceType.VOICE_OUT_ROM_INT:
                    return "VOICE-OUT-ROM-INT";
                case eServiceType.VOICE_INT_OFF_PEAK:
                    return "VOICE-INT-OFF-PEAK";
                case eServiceType.SMS_LCL:
                    return "SMS-LCL";
                case eServiceType.SMS_INT:
                    return "SMS-INT";
                case eServiceType.SMS_ROM:
                    return "SMS-ROM";
                case eServiceType.SMS_INT_OFF_PEAK:
                    return "SMS-INT-OFF-PEAK";
                case eServiceType.LineValidity:
                    return "LineValidity";
                default:
                    return CanonicalPackageToken(serviceType.ToString().Replace('_', '-'));
            }
        }

        /// <summary>Normalizes catalogue/PO strings so mix variants always become <see cref="Mix"/>.</summary>
        private static string CanonicalPackageToken(string mapped)
        {
            if (string.IsNullOrEmpty(mapped))
                return mapped;
            return string.Equals(mapped.Trim(), "Mix", StringComparison.OrdinalIgnoreCase)
                ? Mix
                : mapped;
        }

        private static readonly HashSet<string> DataTokens = new HashSet<string>(StringComparer.Ordinal)
        {
            "DATA", "DATA-SOCIAL", "DATA-CAPPED", "DATA-ROM"
        };

        private static readonly HashSet<string> VoiceTokens = new HashSet<string>(StringComparer.Ordinal)
        {
            "VOICE-LCL", "VOICE-INT", "VOICE-ON-NET", "VOICE-FLEXI", "VOICE-CAPPED",
            "VOICE-IN-ROM", "VOICE-OUT-ROM", "VOICE-OUT-ROM-LOCAL", "VOICE-OUT-ROM-HOME", "VOICE-OUT-ROM-INT",
            "VOICE-INT-OFF-PEAK"
        };

        private static bool IsMixedDataAndVoice(HashSet<string> tokens)
        {
            bool hasData = tokens.Any(t => DataTokens.Contains(t));
            bool hasVoice = tokens.Any(t => VoiceTokens.Contains(t));
            return hasData && hasVoice;
        }
    }
}

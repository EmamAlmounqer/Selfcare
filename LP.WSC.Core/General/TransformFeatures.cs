using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public static class TransformFeatures
    {
        private static string _excludedKeys = string.Empty;

        static TransformFeatures()
        {
            _excludedKeys = ConfigurationManager.AppSettings["ExcludedFeatures"]?? string.Empty;
        }

        public static Dictionary<string, object> TransformFeatureAttributes(Dictionary<string, string> attributes)
        {
            if (attributes == null || attributes.Count() == 0) return null;
            var result = new Dictionary<string, object>();

            foreach (var attr in attributes)
            {
                var formattedKey = attr.Key;

                // If the key should remain as is
                if (_excludedKeys.Contains(formattedKey))
                {
                    result[formattedKey] = attr.Value;
                    continue;
                }

                // Split comma-separated values and convert to CodeItem
                var values = attr.Value?
                    .Split(',', (char)StringSplitOptions.RemoveEmptyEntries)
                    .Select(v => new CodeItem { Code = v.Trim() })
                    .ToList() ?? new List<CodeItem>();

                result[formattedKey] = values;
            }

            return result;
        }

        public class CodeItem
        {
            public string Code { get; set; }
        }
    }
}

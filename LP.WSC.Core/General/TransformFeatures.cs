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
        public class FeatureAttribute
        {
            public string Type { get; set; }
            public List<FeatureValue> List { get; set; }
        }

        public class FeatureValue
        {
            public string Value { get; set; }
        }

        public static List<FeatureAttribute> ParseFeatureAttribute(Dictionary<string, string> featureDict)
        {
            if (featureDict == null || !featureDict.Any()) return null;

            var result = new List<FeatureAttribute>();

            foreach (var kvp in featureDict)
            {
                var type = kvp.Key;
                var valuesCsv = kvp.Value;

                if (string.IsNullOrEmpty(valuesCsv))
                    continue;

                var values = valuesCsv
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(v => new FeatureValue { Value = v.Trim() })
                    .ToList();

                result.Add(new FeatureAttribute
                {
                    Type = type,
                    List = values
                });
            }

            return result;
        }
    }
}

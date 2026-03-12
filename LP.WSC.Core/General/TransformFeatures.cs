using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public static class TransformFeatures
    {
        public static Dictionary<string, List<CodeItem>> TransformFeatureAttributes(Dictionary<string, string> attributes)
        {
            var result = new Dictionary<string, List<CodeItem>>();

            foreach (var attr in attributes)
            {
                var formattedKey = attr.Key;

                // Split comma-separated values and trim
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

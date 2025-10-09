using System.Text.RegularExpressions;

namespace LP.Core.Utilities.DataHelper
{
    public static class PlanDataHelper
    {
        public static double? ExtractDataFromName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            var match = Regex.Match(name, @"(\d+(\.\d+)?)\s*GB", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                double result;
                if (double.TryParse(match.Groups[1].Value, out result))
                    return result;
            }

            return null;
        }

        public static int? ExtractMinutesFromName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            // Match patterns like "250Min" or "1KMin" or "2KMin"
            var match = Regex.Match(name, @"(\d+)(K)?\s*Min", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                int baseValue;
                if (int.TryParse(match.Groups[1].Value, out baseValue))
                {
                    // If "K" is present, multiply by 1000
                    if (match.Groups[2].Success)
                        baseValue *= 1000;

                    return baseValue;
                }
            }

            return null;
        }
    }
}

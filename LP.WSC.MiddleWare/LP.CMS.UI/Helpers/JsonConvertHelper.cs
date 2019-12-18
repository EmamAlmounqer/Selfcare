using System.Collections.Generic;

namespace LP.CMS.UI.Helpers
{
    public static class JsonConvertHelper
    {
        public static Newtonsoft.Json.JsonSerializerSettings ConvertSettings
        {
            get
            {
                return new Newtonsoft.Json.JsonSerializerSettings { NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore };
            }
        }

        public static List<T> GetModifiedList<T>(string dirtyRecords)
        {
            List<T> result = new System.Collections.Generic.List<T>();
            if (!string.IsNullOrEmpty(dirtyRecords))
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<T>>(dirtyRecords, JsonConvertHelper.ConvertSettings);
            }
            return result;
        }
    }
}
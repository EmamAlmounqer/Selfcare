using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;

namespace LP.CMS.UI.Helpers
{
    public class CustomJsonResult : JsonResult
    {
        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;
            if (response.ContentType != "application/pdf") response.ContentType = "application/json";
            if (ContentEncoding != null) response.ContentEncoding = ContentEncoding;
            if (Data != null)
            {
                //by using ( Formatting = Formatting.Indented ) date format will be as:
                //IE/firefox/chrome// "2013-11-20T00:00:00"
                JsonTextWriter writer = new JsonTextWriter(response.Output) { Formatting = Formatting.Indented };
                JsonSerializer serializer = JsonSerializer.Create(new JsonSerializerSettings());
                serializer.Serialize(writer, Data);
                writer.Flush();
            }
        }
    }
}
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class VMAuth : AuthorizationFilterAttribute
    {
        private static readonly string _clientId = ConfigurationManager.AppSettings["ClientId"];
        private static readonly string _appId = ConfigurationManager.AppSettings["AppId"];
        private static readonly string _appKey = ConfigurationManager.AppSettings["AppKey"];
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var request = actionContext.Request;
            var routeTemplate = actionContext.Request.RequestUri.AbsolutePath;

            // Skip authentication for Swagger endpoints
            if (routeTemplate.Contains("/swagger") || routeTemplate.Contains("/Swagger"))
            {
                return;
            }

            var clientId = request.Headers.TryGetValues("client-id", out var clientIdValue)
                ? request.Headers.GetValues("client-id").FirstOrDefault()
                : null;

            var appId = request.Headers.Contains("app-id")
                ? request.Headers.GetValues("app-id").FirstOrDefault()
                : null;

            var appKey = request.Headers.Contains("app-key")
                ? request.Headers.GetValues("app-key").FirstOrDefault()
                : null;

            var deviceId = request.Headers.Contains("device-Id")
              ? request.Headers.GetValues("device-Id").FirstOrDefault()
              : null;

            if (clientId != _clientId ||
                appId != _appId ||
                  appKey != _appKey ||
                deviceId == null)
            {
                actionContext.Response = request.CreateResponse(
                    HttpStatusCode.Unauthorized,
                    new { Message = "Missing or invalid headers" });
            }
        }
    }
}
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using LP.WSC.Micro.DataContact.Tygo.V1;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class VMAuth : AuthorizationFilterAttribute
    {
        // Check environment variable first, then fallback to web.config
        string _scAppKey = Environment.GetEnvironmentVariable("TYGO_SC_APP_KEY") 
            ?? ConfigurationManager.AppSettings["ScAppKey"];
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var request = actionContext.Request;
            var routeTemplate = actionContext.Request.RequestUri.AbsolutePath;

            // Skip authentication for Swagger endpoints
            if (routeTemplate.Contains("/swagger") || routeTemplate.Contains("/Swagger"))
            {
                return;
            }

            // Get sc-app-key header
            var scAppKey = request.Headers.Contains("sc-app-key")
                ? request.Headers.GetValues("sc-app-key").FirstOrDefault()
                : null;

            // Validate sc-app-key header
            if (string.IsNullOrEmpty(scAppKey) || scAppKey != _scAppKey)
            {
                var errorResponse = StandardApiResponse<object>.Error(-401, "Missing or invalid sc-app-key header.");
                actionContext.Response = request.CreateResponse(HttpStatusCode.Unauthorized, errorResponse);
                return;
            }

            // Check if this is the GetPlans endpoint
            var routeData = actionContext.RequestContext.RouteData;

            // Safely get controller and action from route data (may not exist with attribute routing)
            string controller = null;
            string action = null;
            if (routeData.Values.ContainsKey("controller"))
            {
                controller = routeData.Values["controller"]?.ToString();
            }
            if (routeData.Values.ContainsKey("action"))
            {
                action = routeData.Values["action"]?.ToString();
            }

            // For GetPlans endpoint, device-id is optional
            bool isGetPlansEndpoint = routeTemplate.Contains("/Plans") || 
                                    routeTemplate.Contains("/api/Plans") ||
                                    (controller == "Tygo" && action == "GetPlans");

            var deviceId = request.Headers.Contains("device-Id")
              ? request.Headers.GetValues("device-Id").FirstOrDefault()
              : null;

            // For non-GetPlans endpoints, device-id is still required
            if (!isGetPlansEndpoint && deviceId == null)
            {
                var errorResponse = StandardApiResponse<object>.Error(-401, "Missing device-Id header");
                actionContext.Response = request.CreateResponse(HttpStatusCode.Unauthorized, errorResponse);
                return;
            }
        }
    }
}

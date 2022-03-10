using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace LP.WSC.Micro.GetScheduledActions.API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                 name: "DefaultApi",
                 routeTemplate: "{id}",
                 defaults: new
                 {
                     controller = "GetScheduledActions",
                     id = RouteParameter.Optional
                 }
             );
        }
    }
}

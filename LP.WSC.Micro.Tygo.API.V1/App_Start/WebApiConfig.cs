using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();

            // Add custom auth filter before endpoints
         
            config.Routes.MapHttpRoute(
                  name: "DefaultApi",
                  routeTemplate: "{id}",
                  defaults: new
                  {
                      controller = "Tygo",
                      id = RouteParameter.Optional
                  }
              );

            config.Filters.Add(new VMAuth());
        }
    }
}

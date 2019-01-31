using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace LP.WSC.Micro.DataContract.NBO.DeliveryInformation.API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            //Web API routes
                config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
            name: "DefaultApi",
            routeTemplate: "api/{controller}/{route}/{id}",
            defaults: new { id = RouteParameter.Optional }
        );

            //config.Routes.MapHttpRoute(
            //     name: "DefaultApi",
            //     routeTemplate: "{id}",
            //     defaults: new
            //     {
            //         controller = "DeliveryInformation",
            //         id = RouteParameter.Optional
            //     }
            // );
        }
    }
}

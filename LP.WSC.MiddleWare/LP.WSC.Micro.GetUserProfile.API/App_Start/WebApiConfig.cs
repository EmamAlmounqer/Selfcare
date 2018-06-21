using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace LP.WSC.Micro.GetUserProfile.API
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
                routeTemplate: "{action}/{id}",
                defaults: new
                {
                    //controller = "GetUserProfile",
                    //action = RouteParameter.,
                    controller = "GetUserProfile",
                    id = RouteParameter.Optional
                }
                
            );

            // config.Routes.MapHttpRoute(
            //    name: "DefaultApi1",
            //    routeTemplate: "{id}",
            //    defaults: new
            //    {
            //        controller = "GetUserProfile",
            //        action = "FlowStatus",
            //        id = RouteParameter.Optional
            //    }

            //);
        }
    }
}

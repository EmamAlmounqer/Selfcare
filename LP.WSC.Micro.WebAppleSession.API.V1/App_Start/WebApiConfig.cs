using System.Web.Http;

namespace LP.WSC.Micro.WebAppleSession.API.V1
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
					controller = "Register",
					id = RouteParameter.Optional
				}
			);
		}
	}
}
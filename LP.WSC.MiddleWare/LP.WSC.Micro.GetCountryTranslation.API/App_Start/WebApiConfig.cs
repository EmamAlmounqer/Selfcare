using System.Web.Http;

namespace LP.WSC.Micro.GetCountryTranslation.API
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
				routeTemplate: "api/{controller}/{id}",
				defaults: new
				{
					controller = "GetCountryTranslation",
					id = RouteParameter.Optional
				}
			);
		}
	}
}
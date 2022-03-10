using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Micro.GetCountryTranslation.API
{
	public class WebApiApplication : System.Web.HttpApplication
	{
		protected void Application_Start()
		{
			AreaRegistration.RegisterAllAreas();
			GlobalConfiguration.Configure(WebApiConfig.Register);
		}
	}
}
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Micro.WebAppleSession.API.V1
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
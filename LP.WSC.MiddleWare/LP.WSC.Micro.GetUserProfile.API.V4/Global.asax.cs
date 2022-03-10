using System.Web.Http;

namespace LP.WSC.Micro.GetUserProfile.API.V4
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}

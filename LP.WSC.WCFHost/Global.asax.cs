using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace LP.WSC.WCFHost
{
    public class Global : System.Web.HttpApplication
    {

        private void RegisterRoutes(RouteCollection routes)
        {
            RouteTable.Routes.Add(new ServiceRoute("WSCAPI", new WebServiceHostFactory(), typeof(LP.WSC.BusinessServices.WCFAPI.WCFWSCAPI)));
        }
        protected void Application_Start(object sender, EventArgs e)
        {
              RegisterRoutes(RouteTable.Routes);
        }

        protected void Session_Start(object sender, EventArgs e)
        {


        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}
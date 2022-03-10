using System.Web.Mvc;

namespace LP.CMS.UI.Areas.MvcElmahDashboard
{
    public class MvcElmahDashboardAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "MvcElmahDashboard";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                name: "MvcElmahDashboard_default2",
                url: "Elmah2/{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new string[] { "LP.CMS.UI.Areas.MvcElmahDashboard.Controllers" }
            );
            context.MapRoute(
               name: "MvcElmahDashboard_default",
               url: "Trace/{controller}/{action}/{id}",
               defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
               namespaces: new string[] { "LP.CMS.UI.Areas.MvcElmahDashboard.Controllers" }
           );
        }
    }
}
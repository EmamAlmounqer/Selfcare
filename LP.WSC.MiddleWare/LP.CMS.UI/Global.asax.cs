using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace LP.CMS.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            LP.CMS.UI.RequiredAttributeAdapter.SelfRegister();
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(CMSFloatRangeAttribute), typeof(RangeAttributeAdapter));
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(CMSCustomRangeAttribute), typeof(RangeAttributeAdapter));
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(CMSIntegerRangeAttribute), typeof(RangeAttributeAdapter));
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(StringLengthAttribute), typeof(StringLengthAttributeAdapter));

            ClientDataTypeModelValidatorProvider.ResourceClassKey = "AppSettings";
            DefaultModelBinder.ResourceClassKey = "AppSettings";

            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new CustomViewEngine());

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            //var langCookie = HttpContext.Current.Request.Cookies["lang"];
            //string cultureName = (langCookie != null ? langCookie.Value : "ar");
            string cultureName = "en";
            // Set the Culture based on a route, a cookie or the browser settings,
            // or default value if something went wrong
            var cultureInfo = new System.Globalization.CultureInfo(cultureName);
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-GB");
            System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            //if (langCookie == null)
            //{
            //    langCookie = new HttpCookie("lang", cultureInfo.TwoLetterISOLanguageName) { HttpOnly = false };
            //    Response.AppendCookie(langCookie);
            //}
        }

        protected void Application_BeginRequest()
        {
            HttpContext.Current.Items["_EntityContext"] = RequestDBContext.Initialize();
        }

        protected void Application_EndRequest()
        {
            RequestDBContext.Dispose(HttpContext.Current.Items["_EntityContext"]);
        }
    }
}
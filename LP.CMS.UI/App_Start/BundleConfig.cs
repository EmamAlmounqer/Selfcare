using System.Web;
using System.Web.Optimization;

namespace LP.CMS.UI
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/Content/ArStyle").IncludeDirectory("~/Content/css/ar", "*.css"));

            bundles.Add(new StyleBundle("~/Content/EnStyle").IncludeDirectory("~/Content/css/en", "*.css"));
        }
    }
}

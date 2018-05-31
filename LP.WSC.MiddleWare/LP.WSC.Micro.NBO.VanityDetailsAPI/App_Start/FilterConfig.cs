using System.Web;
using System.Web.Mvc;

namespace LP.WSC.Micro.NBO.VanityDetailsAPI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

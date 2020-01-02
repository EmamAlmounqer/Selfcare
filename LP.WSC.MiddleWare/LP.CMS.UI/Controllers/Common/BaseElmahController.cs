using System.Web.Mvc;
using System.Web.Routing;

namespace LP.CMS.UI.Controllers
{
    public class BaseElmahController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (CurrentAdmin.Info == null)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "Elmah2" }, { "action", "Index" } });
            }
            else
            {
                base.OnActionExecuting(filterContext);
            }
        }
    }
}
using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace LP.CMS.UI.Controllers
{
    public class BaseController : Controller
    {
        protected override JsonResult Json(object data, string contentType, System.Text.Encoding contentEncoding, JsonRequestBehavior behavior)
        {
            return new Helpers.CustomJsonResult()
            {
                Data = data,
                ContentType = contentType,
                ContentEncoding = contentEncoding,
                JsonRequestBehavior = behavior,
                MaxJsonLength = Int32.MaxValue
            };
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (CurrentUser.Info == null)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "Login" }, { "action", "Index" } });
            }
            else
            {
                base.OnActionExecuting(filterContext);
            }
        }

        public JsonResult UpdateResponse(string entityName, CMSError error)
        {
            return Json(CMSError.SaveResponse(entityName, error), JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteResponse(string entityName, CMSError error)
        {
            return Json(CMSError.DeleteResponse(entityName, error), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertResponse(string entityName, CMSError error, object Data = null)
        {
            error = CMSError.SaveResponse(entityName, error);
            if (error.Success) error.Data = Data;
            return Json(error, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AlreadyDeleted(string entityName = "")
        {
            return Json(CMSError.AlreadyDeleted(entityName), JsonRequestBehavior.AllowGet);
        }
    }
}
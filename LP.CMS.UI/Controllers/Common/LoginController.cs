using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LP.CMS.UI.Controllers
{
    public class LoginController : Controller
    {
        public ActionResult Index()
        {
            if(CurrentUser.Info != null) return RedirectToAction("Index", "Main");
            return View();
        }

        public JsonResult DoLogin(string u, string p)
        {
            string error = null;string language = "en";
            int AdminUserID = LoginService.ApplicationUserLogin(u, p, out error,out language);
            if (string.IsNullOrEmpty(error) && AdminUserID > 0)
            {
                var cookie = new HttpCookie("cmsUserName", u) { HttpOnly = false };
                Response.AppendCookie(cookie);
                var langCookie = new HttpCookie("lang", language) { HttpOnly = false };
                Response.AppendCookie(langCookie);
                return Json("success", JsonRequestBehavior.AllowGet);
            }
            return Json(error);
        }
    }
}
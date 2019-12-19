using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace LP.CMS.UI.Controllers
{
	public class MainController : BaseController
	{
		public ActionResult Index()
		{
			return View(new List<object>());
		}

		public ActionResult Logout()
		{
			this.Session["CMSUserSession"] = null;
			var cookie = Request.Cookies["cmsUserName"];
			if (cookie != null)
			{
				cookie = new HttpCookie("cmsUserName", "") { HttpOnly = false };
				Response.AppendCookie(cookie);
			}
			return RedirectToAction("Index", "Login");
		}

		public ActionResult About()
		{
			ViewBag.Message = "Your application description page.";

			return View();
		}

		public ActionResult Contact()
		{
			ViewBag.Message = "Your contact page.";

			return View();
		}
	}
}
using System;
using System.Web;

namespace LP.CMS.UI
{
	public static class LoginService
	{
		public static int ApplicationUserLogin(string loginID, string password, out string error, out string language)
		{
			error = string.Empty; language = string.Empty;
			try
			{
				if (loginID != "admin" || password != "admin") { error = "NoUser"; return 0; }
				string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.UserHostAddress;
				CurrentUser UserData = new CurrentUser();
				UserData.LoginID = loginID;
				UserData.Name = "Administrator";
				HttpContext.Current.Session["CMSUserSession"] = UserData;
				System.Web.Security.FormsAuthentication.SetAuthCookie((loginID), createPersistentCookie: false);
				return 1;
			}
			catch (Exception ex) { error = ex.Message; return 0; }
		}
	}
}
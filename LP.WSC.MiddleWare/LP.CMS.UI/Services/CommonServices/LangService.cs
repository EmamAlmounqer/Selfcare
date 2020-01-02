using System.Web;

namespace LP.CMS.UI
{
	public static class LangService
	{
		public static bool IsArabic { get { return System.Globalization.CultureInfo.CurrentUICulture.Name.Contains("ar"); } }

		public static string GetLanguageFromCookie()
		{
			var langCookie = HttpContext.Current.Request.Cookies["lang"];
			string lang = langCookie != null ? langCookie.Value : "en";
			if (string.IsNullOrEmpty(lang)) lang = "en";
			return lang;
		}
	}
}
using System.Web;

namespace LP.CMS.UI
{
    public class CurrentUser
    {
        public string LoginID { get; set; }
        public string Name { get; set; }

        public static CurrentUser Info
        {
            get
            {
                if (HttpContext.Current == null) return null;
                if (HttpContext.Current.Session == null) return null;
                return (CurrentUser)HttpContext.Current.Session["CMSUserSession"];
            }
        }
        public static string UserNameForSignalR
        {
            get
            {
                if (HttpContext.Current == null) return string.Empty;
                if (HttpContext.Current.Request == null) return string.Empty;
                var cookie = HttpContext.Current.Request.Cookies["cmsUserName"];
                return cookie != null ? cookie.Value.ToString() : string.Empty;
            }
        }

    }
}
using System.Web;

namespace LP.CMS.UI
{
    public class CurrentAdmin
    {
        public int AdminID { get; set; }
        public string LoginID { get; set; }
        public string Name { get; set; }
        public static CurrentAdmin Info { get { return (CurrentAdmin)HttpContext.Current.Session["CMSAdminSession"]; } }
    }
}
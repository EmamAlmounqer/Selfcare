
using LP.WSC.DataAccess;
using System.Web;

namespace LP.CMS.UI
{
    public class RequestDBContext
    {
        public static object Initialize()
        {
            return new ContentManagementEntities();
        }

        public static void Dispose(object dbContext)
        {
            if (dbContext != null)
            {
                ((ContentManagementEntities)dbContext).Dispose();
            }
        }

        public static ContentManagementEntities DBContext
        {
            get
            {
                if (HttpContext.Current == null) return new ContentManagementEntities();
                object context = HttpContext.Current.Items["_EntityContext"];
                if (context == null) return new ContentManagementEntities();
                return context as ContentManagementEntities;
            }
        }
    }
}
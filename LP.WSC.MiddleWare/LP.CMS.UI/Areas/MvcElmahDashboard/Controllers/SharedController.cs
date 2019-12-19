using System.Web.Mvc;

namespace LP.CMS.UI.Areas.MvcElmahDashboard.Controllers
{
    public class SharedController : LP.CMS.UI.Controllers.BaseElmahController
    {
        protected override void HandleUnknownAction(string actionName)
        {
            this.View(actionName).ExecuteResult(this.ControllerContext);
        }
    }
}
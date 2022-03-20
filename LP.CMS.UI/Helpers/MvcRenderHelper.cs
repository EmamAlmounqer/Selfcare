using System.Linq;
using System.Web.Mvc;

namespace LP.CMS.UI
{
    public class CustomRender { public string HTML { get; set; } public string TabName { get; set; } }

    public static class MvcRenderHelper
    {
        public static CustomRender CustomRenderView(this Controller controller, string viewFileName, object model = null)
        {
            if (string.IsNullOrEmpty(viewFileName)) return null;
            controller.ViewData.Model = model;
            using (var sw = new System.IO.StringWriter())
            {
                string screenCode = string.Empty; string tabName = string.Empty;
                System.Reflection.MethodInfo currentMethod = controller.GetType().GetMethods().Where(x => x.Name == viewFileName).FirstOrDefault();
                //if (currentMethod != null && currentMethod.GetCustomAttributes(typeof(AuditAttribute), true).Count() > 0)
                //{
                //    screenCode = ((AuditAttribute)currentMethod.GetCustomAttributes(typeof(AuditAttribute), true)[0]).FormCode;
                //}
                //if (!string.IsNullOrEmpty(screenCode))
                //{
                //    tabName = DC<UIForm>.Query(x => x.FormCode == screenCode).Select(x => LangService.IsArabic ? x.FormNameA : x.FormNameE).FirstOrDefault();
                //}
                ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewFileName);
                var viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);
                viewResult.View.Render(viewContext, sw);
                string renderedHTML = sw.GetStringBuilder().ToString();
                //if (viewFileName != "About" && viewFileName != "Help")
                //    renderedHTML = renderedHTML + "<FormLogs>" + AuditHelper.GetFormActivityLogsAsString() + "</FormLogs>";
                return new CustomRender { HTML = renderedHTML, TabName = tabName };
            }
        }
    }
}
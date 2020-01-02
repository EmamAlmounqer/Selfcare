using System.Web.Mvc;

namespace LP.CMS.UI
{
    public class CustomView : IView
    {
        private readonly string _name;
        public IView InnerView { get; private set; }

        public CustomView(IView innerView, string name)
        {
            InnerView = innerView;
            _name = name;
        }

        public void Render(ViewContext viewContext, System.IO.TextWriter writer)
        {
            InnerView.Render(viewContext, writer);
        }
    }

    public class CustomViewEngine : IViewEngine
    {
        private string[] ViewSearchLocations = new string[] { "~/Views/{1}/{0}.cshtml", "~/Views/Shared/{0}.cshtml" };

        private string[] PartialSearchLocations = new string[] {
            "~/Views/{1}/{0}.cshtml",
            "~/Views/Shared/{0}.cshtml"
        };

        public IViewEngine BaseViewEngine { get; private set; }

        public CustomViewEngine()
        {
            RazorViewEngine engine = new RazorViewEngine();
            engine.ViewLocationCache = new DefaultViewLocationCache(System.TimeSpan.FromHours(24));
            engine.ViewLocationFormats = ViewSearchLocations;
            engine.PartialViewLocationFormats = PartialSearchLocations;
            BaseViewEngine = engine;
        }

        public ViewEngineResult FindPartialView(ControllerContext controllerContext, string partialViewName, bool useCache)
        {
            var result = BaseViewEngine.FindPartialView(controllerContext, partialViewName, useCache);
            if (result.View != null) return new ViewEngineResult(new CustomView(result.View, partialViewName), this);
            return result;
        }

        public ViewEngineResult FindView(ControllerContext controllerContext, string viewName, string masterName, bool useCache)
        {
            var result = BaseViewEngine.FindView(controllerContext, viewName, masterName, useCache);
            if (result.View != null) return new ViewEngineResult(new CustomView(result.View, viewName), this);
            return result;
        }

        public void ReleaseView(ControllerContext controllerContext, IView view)
        {
            CustomView tracingView = (CustomView)view;
            BaseViewEngine.ReleaseView(controllerContext, tracingView.InnerView);
        }
    }
}
using LP.CMS.UI.Areas.MvcElmahDashboard.Code;
using LP.CMS.UI.Areas.MvcElmahDashboard.Models.Logs;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LP.CMS.UI.Areas.MvcElmahDashboard.Controllers
{
    public class LogsController : LP.CMS.UI.Controllers.BaseElmahController
    {
        private static RequeueCache<string, ActionResult> ExternalRequestsCache = new RequeueCache<string, ActionResult>(256);

        private static dynamic UserAgentInfoProvider = new ExternalServiceConfig(ConfigurationManager.AppSettings["MvcElmahDashboardUserAgentInfoProvider"]);

        private static dynamic RemoteAddressInfoProvider = new ExternalServiceConfig(ConfigurationManager.AppSettings["MvcElmahDashboardRemoteAddressInfoProvider"]);

        #region Infrastructure

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Apply culture:
            if (!String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["MvcElmahDashboardCulture"]))
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(ConfigurationManager.AppSettings["MvcElmahDashboardCulture"]);
            }

            base.OnActionExecuting(filterContext);
        }

        #endregion

        public ActionResult Index(int? offset, int? length)
        {
            using (var context = new ElmahDashboardContext())
            {
                var model = new IndexModel();
                model.Applications = context.ListApplications().ToArray();
                model.Hosts = context.ListHosts().ToArray();
                model.Sources = context.ListSource().ToArray();
                model.Types = context.ListTypes().ToArray();
                model.Users = context.ListUsers().ToArray();
                model.StatusCodes = context.ListStatusCodes().ToArray();
                return View(model);
            }
        }

        public ActionResult Items(int? offset, int? length, string application, string host, string source, string type, string search, string MessageSearch, string SeqSearch, string DateSearch, string TimeSearch, string user, string statusCode, int? truncValueLength)
        {
            string hours = "0";
            string minutes = "0";
            string[] s = TimeSearch.IfNullOrWhiteSpace("").Split(':');
            if (s.Length > 0) hours = s[0].IfNullOrWhiteSpace("0");
            if (s.Length > 1) minutes = s[1].IfNullOrWhiteSpace("0");
            int i = 0;
            DateTime d = DateTime.SpecifyKind(new DateTime(2000, 1, 1, (int.TryParse(hours, out i) ? int.Parse(hours) : 0) % 24, (int.TryParse(minutes, out i) ? int.Parse(minutes) : 0) % 60, 0), DateTimeKind.Local);
            d = TimeZoneInfo.ConvertTimeToUtc(d);
            string hoursUTC = d.Hour.ToString();
            string minutesUTC = d.Minute.ToString();
            // if (minutesUTC == "0") hoursUTC =(int.Parse(hoursUTC) + 1).ToString();
            using (var context = new ElmahDashboardContext())
            {
                var where = "([Application] LIKE @p0) AND ([Host] LIKE @p1) AND ([Source] LIKE @p2) AND ([Type] LIKE @p3) AND ([AllXml] LIKE @p4) AND ([User] LIKE @p5) AND ([User] LIKE @p5) AND (CAST(  StatusCode as nvarchar(100)) like @p6 ) AND ([Message] LIKE @p7) AND ([Sequence] <= case when @p8 = 0 then [Sequence] else @p8 end)   AND (DATEADD(dd, 0, DATEDIFF(dd, 0, TimeUtc)) <= case when @p9 = '' then [TimeUtc] else @p9 end) ";
                if (type == "Non-Trace")
                    where = "([Application] LIKE @p0) AND ([Host] LIKE @p1) AND ([Source] LIKE @p2) AND ([Type] not LIKE '%Trace%' ) AND ([AllXml] LIKE @p4) AND ([User] LIKE @p5) AND ([User] LIKE @p5) AND (CAST(  StatusCode as nvarchar(100)) like @p6 AND ([Message] LIKE @p7) AND (DATEADD(dd, 0, DATEDIFF(dd, 0, TimeUtc)) <= case when @p9 = '' then [TimeUtc] else @p9 end) AND ([Sequence] <= case when @p8 = 0 then [Sequence] else @p8 end) ) ";
                if (type == "Non-Trace-Info")
                    where = "([Application] LIKE @p0) AND ([Host] LIKE @p1) AND ([Source] LIKE @p2) AND ( [Type] not LIKE ('%Trace%') AND [Type] not LIKE ('%Info%') ) AND ([AllXml] LIKE @p4) AND ([User] LIKE @p5) AND ([User] LIKE @p5) AND (CAST(  StatusCode as nvarchar(100)) like @p6 ) AND ([Message] LIKE @p7) AND (DATEADD(dd, 0, DATEDIFF(dd, 0, TimeUtc)) <= case when @p9 = '' then [TimeUtc] else @p9 end) AND ([Sequence] <= case when @p8 = 0 then [Sequence] else @p8 end) ";
                where += " and DATEPART(HOUR, TimeUtc) <= case when @p10 =0 then DATEPART(HOUR, TimeUtc) else @p10 end and DATEPART(MINUTE, TimeUtc) <= case when @p11 =0 then DATEPART(MINUTE, TimeUtc) else @p11 end ";

                var parameters = new object[] { application.IfNullOrWhiteSpace("%"), host.IfNullOrWhiteSpace("%"), source.IfNullOrWhiteSpace("%"), "%" + type + "%", "%" + search + "%", "%" + user + "%", statusCode.IfNullOrWhiteSpace("%"), "%" + MessageSearch + "%", SeqSearch.IfNullOrWhiteSpace("0"), DateSearch.IfNullOrWhiteSpace(""), hoursUTC.IfNullOrWhiteSpace("0"), minutesUTC.IfNullOrWhiteSpace("0") };
                var orderBy = (String)null;
                var model = new ItemsModel();
                model.Items = context.ListErrors(offset ?? 0, length ?? 10, where, orderBy, false, parameters).ToArray();
                if (truncValueLength.HasValue)
                {
                    foreach (var item in model.Items)
                    {
                        if (item.Type != null && item.Type.Length > truncValueLength)
                            item.Type = item.Type.Substring(0, truncValueLength.Value) + "...";
                        if (item.Source != null && item.Source.Length > truncValueLength)
                            item.Source = item.Source.Substring(0, truncValueLength.Value) + "...";
                        if (item.Message != null && item.Message.Length > truncValueLength)
                            item.Message = item.Message.Substring(0, truncValueLength.Value) + "...";
                    }
                }
                return View("ItemsPart", model);
            }
        }

        public ActionResult Details(DetailsModel model)
        {
            model.UserAgentInfoProvider = UserAgentInfoProvider;
            model.RemoteAddressInfoProvider = RemoteAddressInfoProvider;
            return View(model);
        }

        public ActionResult ItemDetails(Guid id)
        {
            using (var context = new ElmahDashboardContext())
            {
                var model = new ItemDetailsModel();
                model.Item = context.GetError(id);
                model.UserAgentInfoProvider = UserAgentInfoProvider;
                model.RemoteAddressInfoProvider = RemoteAddressInfoProvider;

                return View("ItemDetailsPart", model);
            }
        }

        public ActionResult NextItemDetails(PrevNextRequest input)
        {
            using (var context = new ElmahDashboardContext())
            {
                var where = "([Application] LIKE @p0) AND ([Host] LIKE @p1) AND ([Source] LIKE @p2) AND ([Type] LIKE @p3) AND ([AllXml] LIKE @p4) AND ([Sequence] > @p5)";
                var parameters = new object[] { input.Application.IfNullOrWhiteSpace("%"), input.Host.IfNullOrWhiteSpace("%"), input.Source.IfNullOrWhiteSpace("%"), input.Type.IfNullOrWhiteSpace("%"), "%" + input.Search + "%", input.Sequence };
                var orderBy = "[Sequence] ASC";

                var model = new ItemDetailsModel();
                model.Item = context.ListErrors(0, 1, where, orderBy, true, parameters).SingleOrDefault();
                model.UserAgentInfoProvider = UserAgentInfoProvider;
                model.RemoteAddressInfoProvider = RemoteAddressInfoProvider;

                if (model.Item != null)
                    return View("ItemDetailsPart", model);
                else
                    return this.HttpNotFound();
            }
        }

        public ActionResult PreviousItemDetails(PrevNextRequest input)
        {
            using (var context = new ElmahDashboardContext())
            {
                var where = "([Application] LIKE @p0) AND ([Host] LIKE @p1) AND ([Source] LIKE @p2) AND ([Type] LIKE @p3) AND ([AllXml] LIKE @p4) AND ([Sequence] < @p5)";
                var parameters = new object[] { input.Application.IfNullOrWhiteSpace("%"), input.Host.IfNullOrWhiteSpace("%"), input.Source.IfNullOrWhiteSpace("%"), input.Type.IfNullOrWhiteSpace("%"), "%" + input.Search + "%", input.Sequence };
                var orderBy = "[Sequence] DESC";

                var model = new ItemDetailsModel();
                model.Item = context.ListErrors(0, 1, where, orderBy, true, parameters).SingleOrDefault();
                model.UserAgentInfoProvider = UserAgentInfoProvider;
                model.RemoteAddressInfoProvider = RemoteAddressInfoProvider;

                if (model.Item != null)
                    return View("ItemDetailsPart", model);
                else
                    return this.HttpNotFound();
            }
        }

        public ActionResult AllXml(Guid id)
        {
            using (var context = new ElmahDashboardContext())
            {
                var item = context.GetError(id);

                Response.ContentType = "text/xml";
                Response.ContentEncoding = Encoding.UTF8;
                return Content(item.AllXml.ToString());
            }
        }

        //[HttpGet]
        public ActionResult UserAgentInfo(string id)
        {
            var url = (string)UserAgentInfoProvider.ServiceUrl;
            if (!String.IsNullOrWhiteSpace(url))
            {
                url = url.Replace("{value}", Server.UrlEncode(id));
                return DelegateJsonRequest(url, true);
            }
            else
            {
                return HttpNotFound();
            }
        }

        //[HttpGet]
        public ActionResult RemoteHostInfo(string id)
        {
            var url = (string)RemoteAddressInfoProvider.ServiceUrl;
            if (!String.IsNullOrWhiteSpace(url))
            {
                url = url.Replace("{value}", Server.UrlEncode(id));
                return DelegateJsonRequest(url, true);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [NonAction]
        private ActionResult DelegateJsonRequest(string url, bool allowCaching)
        {
            if (allowCaching)
            {
                var result = (ActionResult)null;
                if (ExternalRequestsCache.TryGet(url, out result))
                {
                    return result;
                }
            }

            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Timeout = 10000;
            using (var resp = req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream()))
            {
                var data = reader.ReadToEnd();
                var result = Content(data, "application/json", Encoding.UTF8);
                if (allowCaching) ExternalRequestsCache.Set(url, result);
                return result;
            }
        }

        /// <summary>
        /// Used to handle scripts and styles requests.
        /// </summary>
        protected override void HandleUnknownAction(string actionName)
        {
            this.View(actionName).ExecuteResult(this.ControllerContext);
        }
    }
}
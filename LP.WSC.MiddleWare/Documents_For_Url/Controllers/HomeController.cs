using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Runtime;
namespace Documents_For_Url.Controllers
{
    
    public class HomeController : Controller
    {
        public class DocumentationDetails1
        {
            public string Module { get; set; }
            public string Microservice { get; set; }
            public string Version { get; set; }
            public string APIs { get; set; }
            public string Description { get; set; }
            public string URL { get; set; }
        }
        protected List<DocumentationDetails1> urls;
        // GET: DocumentationPages
        public VMWSCEntities db = new VMWSCEntities();
      
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Employees(int? CompanyID)
        {
            List<DocumentationDetails1> list = new List<DocumentationDetails1> ();
            using (VMWSCEntities dc = new VMWSCEntities())
            {
             var list1 = db.DocumentationPages.OrderBy(x => x.Module).ToList();
            }
            return View(list.ToList());

            //urls = db.DocumentationPages.AsEnumerable().GroupBy(p => new
            //{ microService = p.Microservice, version = p.Version, module = p.Module }).Select(g => new DocumentationDetails1
            //{ Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() }).ToList();
            //return View(urls.ToList());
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
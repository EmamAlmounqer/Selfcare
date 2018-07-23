using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Runtime;
using Documents_For_Url.Models;

namespace Documents_For_Url.Controllers
{

    public class HomeController : Controller
    {
        protected List<DocumentationDetails1> urls;
        // GET: DocumentationPages
        public VMWSCEntities db = new VMWSCEntities();

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DocumentationDetails(string Version)
        {
            List<DocumentationDetails1> list = new List<DocumentationDetails1>();

            urls = db.DocumentationPages.AsEnumerable().GroupBy(p => new
            { module = p.Module, microService = p.Microservice, version = p.Version }).Select(g => new DocumentationDetails1
            { Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() }).OrderBy(l => l.Module).ThenBy(x => x.Microservice).ThenBy(x => x.APIs).ToList();
            return View(urls);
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Documents_For_Url;
using System.Runtime;




namespace Documents_For_Url.Controllers
{
   
    public class DocumentationDetails
    {
        public string Module { get; set; }
        public string Microservice { get; set; }
        public string Version { get; set; }
        public string APIs { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
    }
    public class DocumentationPagesController : Controller
    {
        protected List<DocumentationDetails> urls;
        // GET: DocumentationPages
        public VMWSCEntities db = new VMWSCEntities();
        //public class Result
        //{
        //    public int ID { get; set; }
        //    public string Module { get; set; }
        //    public Nullable<int> Module_Ordinal { get; set; }
        //    public string Microservice { get; set; }
        //    public Nullable<int> Microservice_Ordinal { get; set; }
        //    public string Version { get; set; }
        //    public string API { get; set; }
        //    public Nullable<int> API_Ordinal { get; set; }
        //    public string Description { get; set; }
        //    public string URL { get; set; }
        //}
        //// GET: DocumentationPages
        //public ActionResult Index()
        ////{



        ////    urls = db.DocumentationPages.AsEnumerable().GroupBy(p => new
        ////    { microService = p.Microservice, version = p.Version, module = p.Module }).Select(g => new DocumentationDetails
        ////    { Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() }).ToList();


        ////    return View(urls);
       
        //}

        //[HttpGet]
        //public ActionResult Modules([DataSourceRequest] DataSourceRequest request)
        //{
        //    urls = db.DocumentationPages.AsEnumerable().GroupBy(p => new
        //    { microService = p.Microservice, version = p.Version, module = p.Module }).Select(g => new DocumentationDetails
        //    { Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() }).ToList();

        //    return Json(urls.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}
        //[HttpGet]
        //public ActionResult Versions(string Module, [DataSourceRequest] DataSourceRequest request)
        //{
        //    //var URLs = (System.Collections.Generic.IEnumerable<DocumentationDetails>)db.DocumentationPages.AsEnumerable().GroupBy(p => new
        //    //{ microService = p.Microservice, version = p.Version, module = p.Module }).Select(g => new DocumentationDetails
        //    //{ Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() });

        //    return Json(urls.Where(m => m.Module == Module).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}
        //[HttpGet]
        //public ActionResult URLs(string Module, string Version, [DataSourceRequest] DataSourceRequest request)
        //{
        //    //var URLs = (System.Collections.Generic.IEnumerable<DocumentationDetails>)db.DocumentationPages.AsEnumerable().GroupBy(p => new
        //    //{ microService = p.Microservice, version = p.Version, module = p.Module }).Select(g => new DocumentationDetails
        //    //{ Module = g.Key.module, Microservice = g.Key.microService, Version = g.Key.version, Description = g.Select(desc => desc.Description).FirstOrDefault(), URL = g.Select(ur => ur.URL).FirstOrDefault(), APIs = string.Join(",", g.Select(kvp => kvp.API)).AsEnumerable().ToString() });

        //    return Json(urls.Where(m => m.Module == Module && m.Version == Version).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DocumentationPage documentationPage = db.DocumentationPages.Find(id);
            if (documentationPage == null)
            {
                return HttpNotFound();
            }
            return View(documentationPage);
        }

        // GET: DocumentationPages/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DocumentationPages/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Module,Module_Ordinal,Microservice,Microservice_Ordinal,Version,API,API_Ordinal,Description,URL")] DocumentationPage documentationPage)
        {
            if (ModelState.IsValid)
            {
                db.DocumentationPages.Add(documentationPage);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(documentationPage);
        }

        // GET: DocumentationPages/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DocumentationPage documentationPage = db.DocumentationPages.Find(id);
            if (documentationPage == null)
            {
                return HttpNotFound();
            }
            return View(documentationPage);
        }

        // POST: DocumentationPages/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Module,Module_Ordinal,Microservice,Microservice_Ordinal,Version,API,API_Ordinal,Description,URL")] DocumentationPage documentationPage)
        {
            if (ModelState.IsValid)
            {
                db.Entry(documentationPage).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(documentationPage);
        }

        // GET: DocumentationPages/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DocumentationPage documentationPage = db.DocumentationPages.Find(id);
            if (documentationPage == null)
            {
                return HttpNotFound();
            }
            return View(documentationPage);
        }

        // POST: DocumentationPages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DocumentationPage documentationPage = db.DocumentationPages.Find(id);
            db.DocumentationPages.Remove(documentationPage);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

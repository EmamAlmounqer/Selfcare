using chart_logs.Models;
using LP.WSC.DataAccess;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace chart_logs.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
          
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {

            int numberOfCalls1;
            string dateTime1;
            WSCEntities db = new WSCEntities();

            string Sdate = "2020-01-01 00:00:0";
            DateTime date = Convert.ToDateTime(Sdate);

            List<MethodTrace> data = db.MethodTrace.Where(x => x.Timestamp > date).ToList<MethodTrace>();
            int Firstday = data.Where(x => x.Timestamp > date && x.Timestamp < date.AddDays(1)).Count();
            int Sacondday = data.Where(x => x.Timestamp > date.AddDays(1) && x.Timestamp < date.AddDays(2)).Count();
            int therdday = data.Where(x => x.Timestamp > date.AddDays(2) && x.Timestamp < date.AddDays(3)).Count();
            int fourday = data.Where(x => x.Timestamp > date.AddDays(3) && x.Timestamp < date.AddDays(4)).Count();

            //ViewBag.Message = "Your contact page.";
            //List<DataPoint> dataPoints = new List<DataPoint>{
            //    new DataPoint(Firstday,Sdate ),
            //    new DataPoint(Sacondday, date.AddDays(1).ToString()),
            //    new DataPoint(therdday, date.AddDays(2).ToString()),
            //    new DataPoint(fourday, date.AddDays(3).ToString()),

            //};

            List<DataPoint> dataPoints = new List<DataPoint>{
                new DataPoint(1, Firstday ),
                new DataPoint(2, Sacondday),
                new DataPoint(3, therdday),
                new DataPoint(4, fourday),

            };

            ViewBag.DataPoints = JsonConvert.SerializeObject(dataPoints);
            return View();
        }
    }
}
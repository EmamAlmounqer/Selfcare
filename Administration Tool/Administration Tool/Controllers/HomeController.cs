using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Administration_Tool.Models;
using AdminTool.Models;

namespace Administration_Tool.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Queue()
        {
            ViewBag.Message = "Modify specifc user to bump-up in queue,View users in the queue.";

            return View();
        }

        public ActionResult Settings()
        {
            ViewBag.Message = "Modify the working mechanism that relates queuing APIs.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        #region Queue

        [HttpGet]
        public ActionResult Search(string email)
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {

                List<UserTable> userTable = new List<UserTable>();
                UserTable user = new UserTable();
                Registration registration = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
                List<Registration> AllUsers = db.Booked_Numbers.Where(p =>
                       p.ReservationStatus == 3 &&
                       p.BookingStatus == 0 &&
                       p.Registration.IsActive &&
                       p.Registration.WeightDeliveryQueue > 0)
                       .OrderBy(p => p.CommitReservationTime)
                       .OrderByDescending(p => p.Registration.WeightDeliveryQueue)

                       .Select(p => p.Registration).ToList();
                if (registration != null)
                {
                    int position = AllUsers.IndexOf(registration);//the index started from Zero;
                    //we must determine the index to check if is this from top
                    List<Settings> settings = db.Settings.Where(p => p.CategoryID == (int)settingsCategory.QueuingSettings).ToList();
                    int QueueStartFrom = Convert.ToInt32(settings.FirstOrDefault(p => p.ID == (int)AdminTool.Models.settings.QueueStartFrom).Value);
                    int CountOfHaveTopPositionInQueue = Convert.ToInt32(settings.FirstOrDefault(p => p.ID == (int)AdminTool.Models.settings.CountOfHaveTopPositionInQueue).Value);
                    Registration[,] arr = new Registration[Convert.ToInt32(CountOfHaveTopPositionInQueue), (int)Math.Ceiling((double)AllUsers.Count / (double)CountOfHaveTopPositionInQueue)];

                    int i = 0;
                    int j = 0;
                    foreach (Registration item in AllUsers)
                    {
                        arr[i, j] = item;
                        if ((i + 1) == arr.GetLength(0))
                        {
                            j++;
                            i = 0;
                        }
                        else
                        {
                            i++;
                        }

                    }
                    int index = -1;
                    for (int k = 0; k < arr.GetLength(0); k++)
                    {
                        for (int l = 0; l < arr.GetLength(1); l++)
                        {
                            if (arr[k, l] == registration)
                            {
                                index = l;
                                break;
                            }
                        }
                    }

                    user.Position = (index + Convert.ToInt32(QueueStartFrom)).ToString();
                    user.Email = registration.Email;
                    user.ID = registration.ID;
                    user.Order = registration.WeightDeliveryQueue.ToString();
                    userTable.Add(user);
                }
                return Json(userTable, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public ActionResult GetSocialshareType()
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {
                List<SocialshareType> socialshareType = new List<SocialshareType>();

                List<Settings> settings = db.Settings.Where(p => p.CategoryID == 2).ToList();
                foreach (Settings item in settings)
                {
                    socialshareType.Add(new SocialshareType { ID = item.ID, Name = item.Name.Replace("SharingWeight", "") + " : " + item.Value, Weight = item.Value.ToString() });
                }
                return Json(socialshareType, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult BumpUp(int SocialSharingType, int regId)
        {

            using (VMWSCEntities db = new VMWSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                Settings SharingType = db.Settings.FirstOrDefault(p => p.CategoryID == 2 && p.ID == SocialSharingType);
                if (SharingType != null)
                {
                    //(LP.WSC.Core.Utilites.settings)Enum.ToObject(typeof( LP.WSC.Core.Utilites.settings),SocialSharingType);
                    user.WeightDeliveryQueue += Convert.ToInt32(SharingType.Value);
                    var socialqueuehistory = new SocialQueueHistory
                    {
                        RegID = regId,
                        SocialSharingType = SocialSharingType,
                        CreationDate = DateTime.Now
                    };
                    db.SocialQueueHistory.Add(socialqueuehistory);
                    db.SaveChanges();
                }
            }
            return Json(true, JsonRequestBehavior.DenyGet);
        }

        [HttpGet]
        public ActionResult Getusers(int count)
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {
                List<UserTable> userTable = new List<UserTable>();
                List<Registration> AllUsers = db.Booked_Numbers.Where(p =>
                       p.ReservationStatus == 3 &&
                       p.BookingStatus == 0 &&
                       p.Registration.IsActive &&
                       p.Registration.WeightDeliveryQueue > 0)
                       .OrderBy(p => p.CommitReservationTime)
                       .OrderByDescending(p => p.Registration.WeightDeliveryQueue)
                       .Select(p => p.Registration).Take(count).ToList();
                //we must determine the index to check if is this from top
                List<Settings> settings = db.Settings.Where(p => p.CategoryID == (int)settingsCategory.QueuingSettings).ToList();
                int QueueStartFrom = Convert.ToInt32(settings.FirstOrDefault(p => p.ID == (int)AdminTool.Models.settings.QueueStartFrom).Value);
                int CountOfHaveTopPositionInQueue = Convert.ToInt32(settings.FirstOrDefault(p => p.ID == (int)AdminTool.Models.settings.CountOfHaveTopPositionInQueue).Value);
                foreach (Registration item in AllUsers)
                {
                    UserTable user = new UserTable();
                    Registration[,] arr = new Registration[Convert.ToInt32(CountOfHaveTopPositionInQueue), (int)Math.Ceiling((double)AllUsers.Count / (double)CountOfHaveTopPositionInQueue)];
                    int i = 0;
                    int j = 0;
                    foreach (Registration reg in AllUsers)
                    {
                        arr[i, j] = reg;
                        if ((i + 1) == arr.GetLength(0))
                        {
                            j++;
                            i = 0;
                        }
                        else
                        {
                            i++;
                        }
                    }
                    int index = -1;
                    for (int k = 0; k < arr.GetLength(0); k++)
                    {
                        for (int l = 0; l < arr.GetLength(1); l++)
                        {
                            if (arr[k, l] == item)
                            {
                                index = l;
                                break;
                            }
                        }
                    }
                    user.Position = (index + Convert.ToInt32(QueueStartFrom)).ToString();
                    user.Email = item.Email;
                    user.ID = item.ID;
                    user.Order = item.WeightDeliveryQueue.ToString();
                    userTable.Add(user);
                }
                return Json(userTable, JsonRequestBehavior.AllowGet);
            }

        }

        #endregion Queue

        #region QueueSettings

        [HttpGet]
        public ActionResult GetQueueSettings()
        {
            settingsObj settingsobj = new settingsObj();
            using (VMWSCEntities db = new VMWSCEntities())
            {
                var setting = db.Settings.Where(x => x.CategoryID == (int)settingsCategory.QueuingSettings).ToList();
                settingsobj.IsEnableQueuing = setting.FirstOrDefault(x => x.ID == (int)settings.IsEnableQueuing).Value;
                settingsobj.CountOfHave = setting.FirstOrDefault(x => x.ID == (int)settings.CountOfHaveTopPositionInQueue).Value;
                settingsobj.QueueStartFrom = setting.FirstOrDefault(x => x.ID == (int)settings.QueueStartFrom).Value;

            }

            return Json(settingsobj, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateSettings(string changevalue, int typeofsettings)
        {

            using (VMWSCEntities db = new VMWSCEntities())
            {
                var setting = db.Settings.FirstOrDefault(x => x.ID == typeofsettings);
                setting.Value = changevalue.ToUpper();
                db.SaveChanges();
            }

            return Json("true", JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult getsocialval(int Id)
        {
            int ID = 0;
            using (VMWSCEntities db = new VMWSCEntities())
            {
                var setting = db.Settings.FirstOrDefault(x => x.ID == Id);
                ID = Convert.ToInt16(setting.Value);

            }

            return Json(ID, JsonRequestBehavior.AllowGet);
        }
        #endregion QueueSettings

        #region StarterPlan

        [HttpGet]
        public ActionResult GetStarterPlan()
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {
                List<StarterPlanResponse> starterPlanResponse = new List<StarterPlanResponse>();
                List<StarterPlan> starterPlan = db.StarterPlan.ToList();
                foreach (StarterPlan item in starterPlan)
                {
                    starterPlanResponse.Add(new StarterPlanResponse
                    {
                        ID = item.ID,
                        PlanName = item.PlanName,
                        Value = item.Value,
                        PlanType = item.PlanType,
                        Unit = item.Unit,
                        Validity = item.Validity,
                        Price = float.Parse(item.Price)
                    });
                }
                return Json(starterPlanResponse, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public ActionResult GetStarterPlanByID(int ID)
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {
                StarterPlanResponse starterPlan = new StarterPlanResponse();
                var item = db.StarterPlan.FirstOrDefault(x => x.ID == ID);

                starterPlan.ID = item.ID;
                starterPlan.PlanName = item.PlanName;
                starterPlan.Value = item.Value;
                starterPlan.PlanType = item.PlanType;
                starterPlan.Unit = item.Unit;
                starterPlan.Validity = item.Validity;
                starterPlan.Price = float.Parse(item.Price);

                return Json(starterPlan, JsonRequestBehavior.AllowGet);

            }

            #endregion StarterPlan
        }

        [HttpPost]
        public ActionResult UpdateStarterPlan(int ID, string PlanName, string Value, string PlanType, string Unit, string Validity, string Price)
        {
            using (VMWSCEntities db = new VMWSCEntities())
            {
                var item = db.StarterPlan.FirstOrDefault(x => x.ID == ID);

                item.PlanName = PlanName;
                item.Value = Value;
                item.PlanType = PlanType;
                item.Unit = Unit;
                item.Validity = Validity;
                item.Price = Price;
                db.SaveChanges();
                return Json(true, JsonRequestBehavior.AllowGet);

            }


        }
    }
}

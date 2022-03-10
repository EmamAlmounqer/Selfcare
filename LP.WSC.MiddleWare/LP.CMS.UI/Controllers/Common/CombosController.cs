//
//using System.Collections.Generic;
//using System.Linq;
//using System.Web.Mvc;

//namespace LP.CMS.UI.Controllers.Common
//{
//	public class ComboFields
//	{
//		public int Value { get; set; }
//		public string Text { get; set; }
//		public int AssignedCount { get; set; }
//	}

//	public class CombosController : BaseController
//	{
//		public const int topN = 20;

//		public ActionResult Teacher(string text)
//		{
//			IQueryable<Teacher> query = DC<Teacher>.Query(x => x.SchoolID == CurrentUser.Info.SchoolID);
//			if (!string.IsNullOrEmpty(text)) query = query.Where(x => x.TeacherName.ToLower().Contains(text.ToLower()));

//			List<object> comboList = query.OrderBy(y => y.TeacherName).Take(topN).Select(a => new
//			{
//				Value = a.TeacherID,
//				Text = a.TeacherName
//			}).ToList<object>();
//			return Json(comboList, JsonRequestBehavior.AllowGet);
//		}

//		public ActionResult Section(string text)
//		{
//			IQueryable<Section> query = DC<Section>.Query(x => x.Grade.SchoolID == CurrentUser.Info.SchoolID);
//			if (!string.IsNullOrEmpty(text)) query = query.Where(x => x.SectionName.ToLower().Contains(text.ToLower()) || x.Grade.GradeName.ToLower().Contains(text.ToLower()));

//			List<object> comboList = query.OrderBy(y => y.Grade.OrderID).ThenBy(x => x.SectionName).Take(topN).Select(a => new
//			{
//				Value = a.SectionId,
//				Text = a.Grade.GradeName + " - " + a.SectionName
//			}).ToList<object>();
//			return Json(comboList, JsonRequestBehavior.AllowGet);
//		}

//		public ActionResult WeekDay(string text)
//		{
//			IQueryable<WeekDay> query = DC<WeekDay>.Query(x => x.SchoolID == CurrentUser.Info.SchoolID && x.IsHoliday == false);
//			if (!string.IsNullOrEmpty(text)) query = query.Where(x => x.NameAr.ToLower().Contains(text.ToLower()));

//			List<object> comboList = query.OrderBy(y => y.NameAr).Take(topN).Select(a => new
//			{
//				Value = a.WeekDayID,
//				Text = a.NameAr
//			}).ToList<object>();
//			return Json(comboList, JsonRequestBehavior.AllowGet);
//		}

//		public ActionResult SchoolMaterial(string text)
//		{
//			List<int> teacherMaterialIDs = DC<TeacherMaterial>.Query(x => x.Teacher.SchoolID == CurrentUser.Info.SchoolID).Select(x => x.MaterialID).Distinct().ToList();
//			IQueryable<Material> query = DC<Material>.Query(x => teacherMaterialIDs.Contains(x.MaterialID));
//			if (LangService.IsArabic)
//			{
//				if (!string.IsNullOrEmpty(text))
//				{
//					query = query.Where(x => x.ArabicName.ToLower().Contains(text.ToLower()));
//				}
//				List<object> comboList = query.OrderBy(y => y.ArabicName).Distinct().Take(topN).Select(a => new
//				{
//					Value = a.MaterialID,
//					Text = a.ArabicName
//				}).ToList<object>();
//				return Json(comboList, JsonRequestBehavior.AllowGet);
//			}
//			else
//			{
//				if (!string.IsNullOrEmpty(text))
//				{
//					query = query.Where(x => x.EnglishName.ToLower().Contains(text.ToLower()));
//				}

//				List<object> comboList = query.OrderBy(y => y.EnglishName).Distinct().Take(topN).Select(a => new
//				{
//					Value = a.MaterialID,
//					Text = a.EnglishName
//				}).ToList<object>();
//				return Json(comboList, JsonRequestBehavior.AllowGet);
//			}
//		}

//		public ActionResult SectionWithAssigned(string text, string excluded, int mid, int tid)
//		{
//			IQueryable<Section> query = DC<Section>.Query(x => x.Grade.SchoolID == CurrentUser.Info.SchoolID);
//			//if (!string.IsNullOrEmpty(excluded))
//			//{
//			//    List<int> excludedIDs = excluded.Split(',').Select(int.Parse).ToList();
//			//    query = query.Where(x => !excludedIDs.Contains(x.SectionId));
//			//}
//			List<int> alreadyassignedIDs1 = DC<Lesson>.Query(x => x.Teacher.SchoolID == CurrentUser.Info.SchoolID && x.MaterialID == mid).Select(x => x.SectionId).ToList();
//			List<int> alreadyassignedIDs2 = DC<Lesson>.Query(x => x.TeacherId == tid && x.MaterialID == mid).Select(x => x.SectionId).ToList();
//			List<int> alreadyassignedIDs = alreadyassignedIDs2.Union(alreadyassignedIDs1).ToList();
//			if (alreadyassignedIDs.Count > 0) query = query.Where(x => !alreadyassignedIDs.Contains(x.SectionId));

//			if (!string.IsNullOrEmpty(text)) query = query.Where(x => x.SectionName.ToLower().Contains(text.ToLower()) || x.Grade.GradeName.ToLower().Contains(text.ToLower()));

//			List<object> comboList = query.OrderBy(y => y.Grade.OrderID).ThenBy(x => x.SectionName).Take(topN).Select(a => new ComboFields
//			{
//				Value = a.SectionId,
//				Text = a.Grade.GradeName + " - " + a.SectionName,
//				AssignedCount = a.Lessons.Sum(x => x.LessonsCount)
//			}).ToList<object>();
//			return Json(comboList, JsonRequestBehavior.AllowGet);
//		}

//		public ActionResult GetSectionaToBeAssigned(string excluded, int mid, int tid)
//		{
//			IQueryable<Section> query = DC<Section>.Query(x => x.Grade.SchoolID == CurrentUser.Info.SchoolID);
//			List<int> alreadyassignedIDs1 = DC<Lesson>.Query(x => x.Teacher.SchoolID == CurrentUser.Info.SchoolID && x.MaterialID == mid).Select(x => x.SectionId).ToList();
//			List<int> alreadyassignedIDs2 = DC<Lesson>.Query(x => x.TeacherId == tid && x.MaterialID == mid).Select(x => x.SectionId).ToList();
//			List<int> alreadyassignedIDs = alreadyassignedIDs2.Union(alreadyassignedIDs1).ToList();
//			if (alreadyassignedIDs.Count > 0) query = query.Where(x => !alreadyassignedIDs.Contains(x.SectionId));
//			List<ComboFields> comboList = query.OrderBy(y => y.Grade.OrderID).ThenBy(x => x.SectionName).Select(a => new ComboFields
//			{
//				Value = a.SectionId,
//				Text = a.Grade.GradeName + " - " + a.SectionName,
//				AssignedCount = a.Lessons.Select(x=> x.LessonsCount).DefaultIfEmpty(0).Sum(x => x)
//			}).ToList();
//			int maxSec = SectionService.MaxSectionLessonsCount;
//			comboList = comboList.Where(x => x.AssignedCount < maxSec).ToList();
//			return Json(comboList, JsonRequestBehavior.AllowGet);
//		}

//		//public ActionResult MaterialWithAssigned(string text)
//		//{
//		//    IQueryable<Material> query = DC<Material>.Query();
//		//    if (!string.IsNullOrEmpty(text))
//		//    {
//		//        query = LangService.IsArabic ? query.Where(x => x.ArabicName.ToLower().Contains(text.ToLower())) : query.Where(x => x.EnglishName.ToLower().Contains(text.ToLower()));
//		//    }

//		//    List<object> comboList = query.OrderBy(y => LangService.IsArabic ? y.ArabicName : y.EnglishName).Take(topN).Select(a => new
//		//    {
//		//        Value = a.MaterialID,
//		//        Text = LangService.IsArabic ? a.ArabicName : a.EnglishName,
//		//        AssignedCount = a.Lessons.Where(x => x.Teacher.SchoolID == CurrentUser.Info.SchoolID).Sum(x => x.LessonsCount)
//		//    }).ToList<object>();
//		//    return Json(comboList, JsonRequestBehavior.AllowGet);
//		//}
//	}
//}
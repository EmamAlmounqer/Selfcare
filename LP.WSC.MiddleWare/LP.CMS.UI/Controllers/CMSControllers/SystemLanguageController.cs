//using Kendo.Mvc.Extensions;
//using Kendo.Mvc.UI;
//using LP.WSC.DataAccess;
//using System.Linq;
//using System.Web.Mvc;

//namespace LP.CMS.UI.Controllers
//{
//	public class SystemLanguageController : BaseController
//	{
//		public ActionResult Index()
//		{
//			return View();
//		}

//		public ActionResult SystemLanguageGridRead([DataSourceRequest] DataSourceRequest request)
//		{
//			IQueryable<SystemLanguageModel> query = DC<SystemLanguage>.Query().Select(a => new SystemLanguageModel
//			{
//				LanguageID = a.LanguageID,
//				LanguageCode = a.LanguageCode,
//				LanguageName = a.LanguageName
//			});
//			return Json(query.ToDataSourceResult(request));
//		}

//		public ActionResult SystemLanguageGridCreate([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
//		{
//			if (DC<SystemLanguage>.Query(x => x.LanguageName == model.LanguageName).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("LanguageName"));
//			}
//			if (DC<SystemLanguage>.Query(x => x.LanguageCode == model.LanguageCode).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("LanguageCode"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				SystemLanguage entity = new SystemLanguage();
//				entity.LanguageCode = model.LanguageCode;
//				entity.LanguageName = model.LanguageName;
//				DC<SystemLanguage>.Insert(entity, out error);
//				model.LanguageID = entity.LanguageID;
//				if (error != null) ModelState.AddModelError("Error", error.Msg);
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}

//		public ActionResult SystemLanguageGridDestroy([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
//		{
//			SystemLanguage entity = DC<SystemLanguage>.GetByID(x => x.LanguageID == model.LanguageID);
//			if (entity == null) return Json(CMSError.AlreadyDeletedMsg("Language"));
//			CMSError error = null; DC<SystemLanguage>.Delete(entity, out error);
//			if (error == null) return Json("success"); return Json(error.Msg);
//		}

//		public ActionResult SystemLanguageGridUpdate([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
//		{
//			if (DC<SystemLanguage>.Query(x => x.LanguageName == model.LanguageName && x.LanguageID != model.LanguageID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("LanguageName"));
//			}
//			if (DC<SystemLanguage>.Query(x => x.LanguageCode == model.LanguageCode && x.LanguageID != model.LanguageID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("LanguageCode"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				SystemLanguage entity = DC<SystemLanguage>.GetByID(x => x.LanguageID == model.LanguageID);
//				if (entity == null)
//				{
//					ModelState.AddModelError("Error", CMSError.AlreadyDeletedMsg("Language"));
//				}
//				else
//				{
//					entity.LanguageCode = model.LanguageCode;
//					entity.LanguageName = model.LanguageName;
//					DC<SystemLanguage>.Update(entity, out error);
//					if (error != null) ModelState.AddModelError("Error", error.Msg);
//				}
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}
//	}
//}
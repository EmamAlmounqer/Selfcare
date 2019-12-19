using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using LP.WSC.DataAccess;
using System.Linq;
using System.Web.Mvc;

namespace LP.CMS.UI.Controllers
{
	public class SystemLanguageController : BaseController
	{
		public ActionResult Index()
		{
			return View();
		}

		public ActionResult SystemLanguageGridRead([DataSourceRequest] DataSourceRequest request)
		{
			IQueryable<SystemLanguageModel> query = DC<SystemLanguage>.Query().Select(a => new SystemLanguageModel
			{
				LanguageID = a.LanguageID,
				LanguageCode = a.LanguageCode,
				LanguageName = a.LanguageName
			});
			return Json(query.ToDataSourceResult(request));
		}

		public ActionResult SystemLanguageGridCreate([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
		{
			if (DC<SystemLanguage>.Query(x => x.LanguageName == model.LanguageName).Any())
			{
				return Json(CMSError.FieldExistsError("LanguageName"));
			}
			if (DC<SystemLanguage>.Query(x => x.LanguageCode == model.LanguageCode).Any())
			{
				return Json(CMSError.FieldExistsError("LanguageCode"));
			}
			CMSError error = null;
			SystemLanguage entity = new SystemLanguage();
			entity.LanguageCode = model.LanguageCode;
			entity.LanguageName = model.LanguageName;
			DC<SystemLanguage>.Insert(entity, out error);
			if (error != null) return Json(error);
			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
		}

		public ActionResult SystemLanguageGridDestroy([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
		{
			SystemLanguage entity = DC<SystemLanguage>.GetByID(x => x.LanguageID == model.LanguageID);
			if (entity == null)
			{
				return Json(CMSError.AlreadyDeleted("Language"));
			}
			CMSError error = null;
			DC<SystemLanguage>.Delete(entity, out error);
			if (error == null) return Json("success");
			return Json(error);
		}

		public ActionResult SystemLanguageGridUpdate([DataSourceRequest] DataSourceRequest request, SystemLanguageModel model)
		{
			if (DC<SystemLanguage>.Query(x => x.LanguageName == model.LanguageName && x.LanguageID != model.LanguageID).Any())
			{
				return Json(CMSError.FieldExistsError("LanguageName"));
			}
			if (DC<SystemLanguage>.Query(x => x.LanguageCode == model.LanguageCode && x.LanguageID != model.LanguageID).Any())
			{
				return Json(CMSError.FieldExistsError("LanguageCode"));
			}
			CMSError error = null;
			SystemLanguage entity = DC<SystemLanguage>.GetByID(x => x.LanguageID == model.LanguageID);
			if (entity == null) return Json(CMSError.AlreadyDeleted("Language"));
			entity.LanguageCode = model.LanguageCode;
			entity.LanguageName = model.LanguageName;
			DC<SystemLanguage>.Update(entity, out error);
			if (error != null) return Json(error);
			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
		}
	}
}
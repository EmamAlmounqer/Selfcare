using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using LP.WSC.DataAccess;
using System.Linq;
using System.Web.Mvc;

namespace LP.CMS.UI.Controllers
{
	public class CountryListController : BaseController
	{
		public ActionResult Index()
		{
			return View();
		}

		public ActionResult CountryListGridRead([DataSourceRequest] DataSourceRequest request)
		{
			IQueryable<CountryListModel> query = DC<CountryList>.Query().Select(a => new CountryListModel
			{
				CountryID = a.CountryID,
				CountryCode = a.CountryCode,
				CountryISO2 = a.CountryISO2,
				CountryISO3 = a.CountryISO3,
				CountryName = a.CountryName
			});
			return Json(query.ToDataSourceResult(request));
		}

		public ActionResult CountryDictionaryGridRead([DataSourceRequest] DataSourceRequest request, int ID)
		{
			IQueryable<CountryDictionaryModel> query = DC<CountryDictionary>.Query(x => x.CountryID == ID).Select(a => new CountryDictionaryModel
			{
				ID = a.ID,
				Language = a.SystemLanguage.LanguageName,
				LocalizedName = a.LocalizedName
			});
			return Json(query.ToDataSourceResult(request));
		}

		public ActionResult CountryListGridCreate([DataSourceRequest] DataSourceRequest request, CountryListModel model)
		{
			if (DC<CountryList>.Query(x => x.CountryName == model.CountryName).Any())
			{
				return Json(CMSError.FieldExistsError("CountryName"));
			}
			if (DC<CountryList>.Query(x => x.CountryISO3 == model.CountryISO3).Any())
			{
				return Json(CMSError.FieldExistsError("CountryISO3"));
			}
			if (DC<CountryList>.Query(x => x.CountryISO2 == model.CountryISO2).Any())
			{
				return Json(CMSError.FieldExistsError("CountryISO2"));
			}
			if (DC<CountryList>.Query(x => x.CountryCode == model.CountryCode).Any())
			{
				return Json(CMSError.FieldExistsError("CountryCode"));
			}
			CMSError error = null;
			CountryList entity = new CountryList();
			entity.CountryCode = model.CountryCode;
			entity.CountryISO3 = model.CountryISO3;
			entity.CountryISO2 = model.CountryISO2;
			entity.CountryName = model.CountryName;
			DC<CountryList>.Insert(entity, out error);
			if (error != null) return Json(error);
			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
		}

		public ActionResult CountryListGridDestroy([DataSourceRequest] DataSourceRequest request, CountryListModel model)
		{
			CountryList entity = DC<CountryList>.GetByID(x => x.CountryID == model.CountryID);
			if (entity == null)
			{
				return Json(CMSError.AlreadyDeleted("Country"));
			}
			CMSError error = null;
			DC<CountryList>.Delete(entity, out error);
			if (error == null) return Json("success");
			return Json(error);
		}

		public ActionResult CountryListGridUpdate([DataSourceRequest] DataSourceRequest request, CountryListModel model)
		{
			if (DC<CountryList>.Query(x => x.CountryName == model.CountryName && x.CountryID != model.CountryID).Any())
			{
				return Json(CMSError.FieldExistsError("CountryName"));
			}
			if (DC<CountryList>.Query(x => x.CountryISO3 == model.CountryISO3 && x.CountryID != model.CountryID).Any())
			{
				return Json(CMSError.FieldExistsError("CountryISO3"));
			}
			if (DC<CountryList>.Query(x => x.CountryISO2 == model.CountryISO2 && x.CountryID != model.CountryID).Any())
			{
				return Json(CMSError.FieldExistsError("CountryISO2"));
			}
			if (DC<CountryList>.Query(x => x.CountryCode == model.CountryCode && x.CountryID != model.CountryID).Any())
			{
				return Json(CMSError.FieldExistsError("CountryCode"));
			}
			CMSError error = null;
			CountryList entity = DC<CountryList>.GetByID(x => x.CountryID == model.CountryID);
			if (entity == null) return Json(CMSError.AlreadyDeleted("Country"));
			entity.CountryCode = model.CountryCode;
			entity.CountryISO3 = model.CountryISO3;
			entity.CountryISO2 = model.CountryISO2;
			entity.CountryName = model.CountryName;
			DC<CountryList>.Update(entity, out error);
			if (error != null) return Json(error);
			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
		}
	}
}
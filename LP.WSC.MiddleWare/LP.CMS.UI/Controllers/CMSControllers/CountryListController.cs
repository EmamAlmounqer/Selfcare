//using Kendo.Mvc.Extensions;
//using Kendo.Mvc.UI;
//using LP.WSC.DataAccess;
//using System.Linq;
//using System.Web.Mvc;

//namespace LP.CMS.UI.Controllers
//{
//	public class CountryListController : BaseController
//	{
//		public ActionResult Index()
//		{
//			return View();
//		}

//		public ActionResult CountryListGridRead([DataSourceRequest] DataSourceRequest request)
//		{
//			IQueryable<CountryListModel> query = DC<CountryList>.Query().Select(a => new CountryListModel
//			{
//				CountryID = a.CountryID,
//				CountryCode = a.CountryCode,
//				CountryISO2 = a.CountryISO2,
//				CountryISO3 = a.CountryISO3,
//				CountryName = a.CountryName
//			});
//			return Json(query.ToDataSourceResult(request));
//		}

//		public ActionResult CountryListGridCreate([DataSourceRequest] DataSourceRequest request, CountryListModel model)
//		{
//			if (DC<CountryList>.Query(x => x.CountryName == model.CountryName).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryName"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryISO3 == model.CountryISO3).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryISO3"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryISO2 == model.CountryISO2).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryISO2"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryCode == model.CountryCode).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryCode"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				CountryList entity = new CountryList();
//				entity.CountryCode = model.CountryCode;
//				entity.CountryISO3 = model.CountryISO3;
//				entity.CountryISO2 = model.CountryISO2;
//				entity.CountryName = model.CountryName;
//				DC<CountryList>.Insert(entity, out error);
//				model.CountryID = entity.CountryID;
//				if (error != null) ModelState.AddModelError("Error", error.Msg);
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}

//		public ActionResult CountryListGridDestroy([DataSourceRequest] DataSourceRequest request, CountryListModel model)
//		{
//			CountryList entity = DC<CountryList>.GetByID(x => x.CountryID == model.CountryID);
//			if (entity == null) return Json(CMSError.AlreadyDeletedMsg("Country"));
//			CMSError error = null; DC<CountryList>.Delete(entity, out error);
//			if (error == null) return Json("success"); return Json(error.Msg);
//		}

//		public ActionResult CountryListGridUpdate([DataSourceRequest] DataSourceRequest request, CountryListModel model)
//		{
//			if (DC<CountryList>.Query(x => x.CountryName == model.CountryName && x.CountryID != model.CountryID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryName"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryISO3 == model.CountryISO3 && x.CountryID != model.CountryID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryISO3"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryISO2 == model.CountryISO2 && x.CountryID != model.CountryID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryISO2"));
//			}
//			if (DC<CountryList>.Query(x => x.CountryCode == model.CountryCode && x.CountryID != model.CountryID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("CountryCode"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				CountryList entity = DC<CountryList>.GetByID(x => x.CountryID == model.CountryID);
//				if (entity == null)
//				{
//					ModelState.AddModelError("Error", CMSError.AlreadyDeletedMsg("Country"));
//				}
//				else
//				{
//					entity.CountryCode = model.CountryCode;
//					entity.CountryISO3 = model.CountryISO3;
//					entity.CountryISO2 = model.CountryISO2;
//					entity.CountryName = model.CountryName;
//					DC<CountryList>.Update(entity, out error);
//					if (error != null) ModelState.AddModelError("Error", error.Msg);
//				}
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}

//		public ActionResult CountryDictionaryGridRead([DataSourceRequest] DataSourceRequest request, int countryID)
//		{
//			IQueryable<CountryDictionaryModel> query = DC<CountryDictionary>.Query(x => x.CountryID == countryID)
//			.Select(a => new CountryDictionaryModel
//			{
//				ID = a.ID,
//				LanguageID = a.LanguageID,
//				LocalizedName = a.LocalizedName
//			});
//			return Json(query.ToDataSourceResult(request));
//		}

//		public ActionResult CountryDictionaryGridCreate([DataSourceRequest] DataSourceRequest request, CountryDictionaryModel model)
//		{
//			if (DC<CountryDictionary>.Query(x => x.LanguageID == model.LanguageID && x.CountryID == model.CountryID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("Language"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				CountryDictionary entity = new CountryDictionary();
//				entity.LanguageID = model.LanguageID;
//				entity.CountryID = model.CountryID;
//				entity.LocalizedName = model.LocalizedName;
//				DC<CountryDictionary>.Insert(entity, out error);
//				if (error != null) ModelState.AddModelError("Error", error.Msg);
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}

//		public ActionResult CountryDictionaryGridUpdate([DataSourceRequest] DataSourceRequest request, CountryDictionaryModel model)
//		{
//			if (DC<CountryDictionary>.Query(x => x.ID != model.ID && x.LanguageID == model.LanguageID).Any())
//			{
//				ModelState.AddModelError("Error", CMSError.FieldExistsErrorMsg("Language"));
//			}
//			if (ModelState.IsValid)
//			{
//				CMSError error = null;
//				CountryDictionary entity = DC<CountryDictionary>.GetByID(x => x.ID == model.ID);
//				if (entity == null)
//				{
//					ModelState.AddModelError("Error", CMSError.AlreadyDeletedMsg());
//				}
//				else
//				{
//					entity.LanguageID = model.LanguageID;
//					entity.LocalizedName = model.LocalizedName;
//					DC<CountryDictionary>.Update(entity, out error);
//					if (error != null) ModelState.AddModelError("Error", error.Msg);
//				}
//			}
//			return Json(new[] { model }.ToDataSourceResult(request, ModelState));
//		}

//		public ActionResult CountryDictionaryGridDestroy([DataSourceRequest] DataSourceRequest request, CountryDictionaryModel model)
//		{
//			CountryDictionary entity = DC<CountryDictionary>.GetByID(x => x.ID == model.ID);
//			if (entity == null) return Json(CMSError.AlreadyDeletedMsg("CountryDictionary"));
//			CMSError error = null; DC<CountryDictionary>.Delete(entity, out error);
//			if (error == null) return Json("success"); return Json(error.Msg);
//		}
//	}
//}
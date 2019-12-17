using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetCountryTranslation;
using System.Linq;

namespace LP.WSC.Micro.GetCountryTranslation.API
{
	public class GetCountryTranslationOperation : OperationBase
	{
		public GetCountryTranslationResponse GetCountryTranslation(string iso3, string language)
		{
			GetCountryTranslationResponse result = new GetCountryTranslationResponse();
			if (string.IsNullOrEmpty(iso3))
			{
				result.Response = (new ValidationMsg())[ResponseCode.InvalidISO3].Result;
				return result;
			}
			using (ContentManagementEntities db = new ContentManagementEntities())
			{
				string LocalizedName = db.CountryDictionaries.Where(x => x.CountryList.CountryISO3.ToLower() == iso3.ToLower()
				&& x.SystemLanguage.LanguageCode.ToLower() == language.ToLower()).Select(x => x.LocalizedName).FirstOrDefault();
				if (string.IsNullOrEmpty(LocalizedName))
				{
					LocalizedName = db.CountryLists.Where(x => x.CountryISO3.ToLower() == iso3.ToLower()).Select(x => x.CountryName).FirstOrDefault();
				}
				if (!string.IsNullOrEmpty(LocalizedName))
				{
					result.LocalizedName = LocalizedName;
					result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
				}
				else
				{
					result.Response = (new ValidationMsg())[ResponseCode.Notfoundanydata].Result;
				}
			}
			return result;
		}
	}
}
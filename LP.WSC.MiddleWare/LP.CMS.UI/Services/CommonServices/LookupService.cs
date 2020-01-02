using LP.WSC.DataAccess;
using System.Collections.Generic;
using System.Linq;

namespace LP.CMS.UI
{
	public class LookupService
	{
		public static object[] SystemLanguages
		{
			get
			{
				return DC<SystemLanguage>.Query().OrderBy(x => x.LanguageName).Select(a => new
				{
					Value = a.LanguageID,
					Text = a.LanguageName
				}).ToArray<object>();
			}
		}

		public static object[] Colors
		{
			get
			{
				List<object> list = new List<object>();
				list.Add(new { Value = "White", Text = (LangService.IsArabic ? "ابيض" : "White") });
				list.Add(new { Value = "Red", Text = (LangService.IsArabic ? "احمر" : "Red") });
				list.Add(new { Value = "Blue", Text = (LangService.IsArabic ? "ازرق" : "Blue") });
				list.Add(new { Value = "Black", Text = (LangService.IsArabic ? "اسود" : "Black") });
				list.Add(new { Value = "Yellow", Text = (LangService.IsArabic ? "اصفر" : "Yellow") });
				list.Add(new { Value = "Orange", Text = (LangService.IsArabic ? "برتقالي" : "Orange") });
				list.Add(new { Value = "Green", Text = (LangService.IsArabic ? "اخضر" : "Green") });
				list.Add(new { Value = "Gray", Text = (LangService.IsArabic ? "رمادي" : "Gray") });
				return list.ToArray();
			}
		}
	}
}
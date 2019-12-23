namespace LP.CMS.UI
{
	public class CountryDictionaryModel
	{
		[DisplayName("ID")]
		public int ID { get; set; }

		[DisplayName("CountryID")]
		public int CountryID { get; set; }

		[DisplayName("LanguageID")]
		public int LanguageID { get; set; }

		[DisplayName("Language")]
		public string Language { get; set; }

		[Required]
		[StringLength(150)]
		[DisplayName("LocalizedName")]
		public string LocalizedName { get; set; }
	}
}
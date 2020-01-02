namespace LP.CMS.UI
{
	public class SystemLanguageModel
	{
		[DisplayName("LanguageID")]
		public int LanguageID { get; set; }

		[Required]
		[StringLength(2)]
		[DisplayName("LanguageCode")]
		public string LanguageCode { get; set; }

		[Required]
		[StringLength(50)]
		[DisplayName("LanguageName")]
		public string LanguageName { get; set; }
	}
}
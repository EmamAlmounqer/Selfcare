namespace LP.CMS.UI
{
	public class CountryListModel
	{
		[DisplayName("CountryID")]
		public int CountryID { get; set; }

		[Required]
		[DisplayName("CountryCode")]
		public string CountryCode { get; set; }

		[Required]
		[DisplayName("CountryName")]
		public string CountryName { get; set; }

		[Required]
		[DisplayName("CountryISO3")]
		public string CountryISO3 { get; set; }

		[Required]
		[DisplayName("CountryISO2")]
		public string CountryISO2 { get; set; }
	}
}
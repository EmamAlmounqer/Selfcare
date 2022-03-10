namespace LP.CMS.UI
{
	public class CountryListModel
	{
		[DisplayName("CountryID")]
		public int CountryID { get; set; }

		[Required]
		[StringLength(10)]
		[DisplayName("CountryCode")]
		public string CountryCode { get; set; }

		[Required]
		[StringLength(100)]
		[DisplayName("CountryName")]
		public string CountryName { get; set; }

		[Required]
		[StringLength(3)]
		[DisplayName("CountryISO3")]
		public string CountryISO3 { get; set; }

		[Required]
		[StringLength(2)]
		[DisplayName("CountryISO2")]
		public string CountryISO2 { get; set; }
	}
}
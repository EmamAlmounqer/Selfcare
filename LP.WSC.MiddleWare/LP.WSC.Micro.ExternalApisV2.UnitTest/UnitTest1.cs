using LP.WSC.Micro.DataContact.ExternalApis;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LP.WSC.Micro.ExternalApisV2.UnitTest
{
	[TestClass]
	public class UnitTest1
	{
		[TestMethod]
		public void SavePromoCodesTestMethod()
		{
			List<PromoCodeEditModel> promoCodes = new List<PromoCodeEditModel>();
			promoCodes.Add(new PromoCodeEditModel { StatusID=2, Code = "HAdfLgA2", PluginCode = "GB_1G_144", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			//promoCodes.Add(new PromoCodeEditModel { Code = "osama2", PluginCode = "osama2", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			//promoCodes.Add(new PromoCodeEditModel { Code = "osama3", PluginCode = "osama3", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			//promoCodes.Add(new PromoCodeEditModel { Code = "osama4", PluginCode = "osama4", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			//promoCodes.Add(new PromoCodeEditModel { Code = "osama1", PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			SavePromoCodesResponse returnParam = ExternalApisOperation.SavePromoCodes(promoCodes);
		}

		[TestMethod]
		public void SearchPromoCodesTestMethod()
		{
			//List<Tuple<int?, string>> plugins, int? numberOfUses, string code, int pageSize, int pageIndex
			List<Tuple<int?, string>> plugins = new List<Tuple<int?, string>>();
			plugins.Add(new Tuple<int?, string>(12, "PC_200Min"));
			//plugins.Add(new Tuple<int?, string>(13, ""));
			//plugins.Add(new Tuple<int?, string>(15, "PC_2GB"));
			//plugins.Add(new Tuple<int?, string>(15, ""));
			var returnParam = ExternalApisOperation.SearchPromoCodes(plugins, null, "", 0, 0,"id_asc");
			int x = 0;
		}
	}
}
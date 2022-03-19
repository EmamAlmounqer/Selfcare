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
			for (int i = 1; i <= 5000; i++)
			{
				promoCodes.Add(new PromoCodeEditModel { StatusID = 1, Code = "13022020Code" + i.ToString(), PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			}
			SavePromoCodesResponse returnParam = ExternalApisOperation.SavePromoCodes(promoCodes);
			int sssssss = 0;
		}

		[TestMethod]
		public void SearchPromoCodesTestMethod()
		{
			//List<Tuple<int?, string>> plugins, int? numberOfUses, string code, int pageSize, int pageIndex
			List<Tuple<int?, string>> plugins = new List<Tuple<int?, string>>();
			plugins.Add(new Tuple<int?, string>(12, ""));
			//plugins.Add(new Tuple<int?, string>(13, ""));
			//plugins.Add(new Tuple<int?, string>(15, "PC_2GB"));
			//plugins.Add(new Tuple<int?, string>(15, ""));
			var returnParam = ExternalApisOperation.SearchPromoCodes(plugins, null,"",2, 0,"id_asc",null,null,true);
			int x = 0;
		}

		[TestMethod]
		public void GetPromoCodeByIDTestMethod()
		{
			var returnParam = ExternalApisOperation.GetPromoCodeByID(11);
			int x = 0;
		}
	}
}
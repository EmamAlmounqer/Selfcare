using LP.WSC.Micro.DataContact.ExternalApis;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace LP.WSC.Micro.ExternalApisV2.UnitTest
{
	[TestClass]
	public class UnitTest1
	{
		[TestMethod]
		public void SavePromoCodesTestMethod()
		{
			List<PromoCodeModel> promoCodes = new List<PromoCodeModel>();
			promoCodes.Add(new PromoCodeModel { Code = "osama1", PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12, StatusID = 1 });
			promoCodes.Add(new PromoCodeModel { Code = "osama2", PluginCode = "osama2", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12, StatusID = 1 });
			promoCodes.Add(new PromoCodeModel { Code = "osama3", PluginCode = "osama3", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12, StatusID = 1 });
			promoCodes.Add(new PromoCodeModel { Code = "osama4", PluginCode = "osama4", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12, StatusID = 1 });
			promoCodes.Add(new PromoCodeModel { Code = "osama1", PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12, StatusID = 1 });
			ExternalApisOperation opration = new ExternalApisOperation();
			SavePromoCodesResponse returnParam = opration.SavePromoCodes(promoCodes);
			int dddd = 0;
		}
	}
}
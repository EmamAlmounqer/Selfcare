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
			List<PromoCodeEditModel> promoCodes = new List<PromoCodeEditModel>();
			promoCodes.Add(new PromoCodeEditModel { Code = "osama1", PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			promoCodes.Add(new PromoCodeEditModel { Code = "osama2", PluginCode = "osama2", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			promoCodes.Add(new PromoCodeEditModel { Code = "osama3", PluginCode = "osama3", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			promoCodes.Add(new PromoCodeEditModel { Code = "osama4", PluginCode = "osama4", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			promoCodes.Add(new PromoCodeEditModel { Code = "osama1", PluginCode = "osama1", ExpiryDate = System.DateTime.Now, NumberOfUses = 0, PluginID = 12 });
			ExternalApisOperation opration = new ExternalApisOperation();
			SavePromoCodesResponse returnParam = opration.SavePromoCodes(promoCodes);
		}
	}
}
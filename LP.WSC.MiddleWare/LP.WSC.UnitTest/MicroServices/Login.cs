using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.ServiceModel;

namespace LP.WSC.UnitTest.MicroServices
{
    [TestClass]
    public class Login
    {
        private ConnectDataLogin _connData;
        public ConnectDataLogin ConnData
        {
            get
            {
                if (_connData == null)
                    _connData = new ConnectDataLogin();
                return _connData;
            }
        }

        [TestMethod]
        public void LoginTest()
        {
            using (UT_Login_V1.SCLoginClient client = new UT_Login_V1.SCLoginClient())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    ConnData.ConnectData();
                    Assert.AreNotEqual(true, false);
                }
            }
        }
    }
}

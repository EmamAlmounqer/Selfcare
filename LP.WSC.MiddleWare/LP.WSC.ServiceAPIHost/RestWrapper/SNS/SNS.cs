using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.SNS;

namespace LP.WSC.ServiceAPIHost.RestWrapper.SNS
{
    public class _SNS : ISNS
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ISNS";

        private Service<LP.WSC.Micro.DataContract.SNS.ISCSNS> service;
        public _SNS()
        {
            service = new Service<LP.WSC.Micro.DataContract.SNS.ISCSNS>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds, string customerName)
        {
            SaveCustomerSelectionResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.SaveCustomerSelection(email,number,planIds,customerName);
            });
            return returnData;
        }



    }
}
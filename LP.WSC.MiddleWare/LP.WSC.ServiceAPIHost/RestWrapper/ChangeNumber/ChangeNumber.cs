using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.ChangeNumber;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ChangeNumber
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _ChangeNumber: IChangeNumber
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IChangeNumber";

        private Service<LP.WSC.Micro.DataContract.ChangeNumber.IChangeNumber> service;
        public _ChangeNumber()
        {
            service = new Service<LP.WSC.Micro.DataContract.ChangeNumber.IChangeNumber>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public booleanResult ChangeNumber(string oldnumber, string newnumber)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangeNumber(oldnumber,newnumber);
            });
            return returnData;
        }

        public booleanResult MNPChangeNumber(string oldnumber,string externalNumber, int @operator, Signature signature)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.MNPChangeNumber(oldnumber,externalNumber, @operator, signature);
            });
            return returnData;
        }
    }
}
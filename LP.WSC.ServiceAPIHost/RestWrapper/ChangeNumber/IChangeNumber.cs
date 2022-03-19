using LP.WSC.Micro.DataContract.ChangeNumber;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ChangeNumber
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ChangeNumber/V1")]
    interface IChangeNumber
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangeNumber?oldnumber={oldnumber}&newnumber={newnumber}")]
        booleanResult ChangeNumber(string oldnumber, string newnumber);

        [OperationContract()]
        [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "MNPChangeNumber?oldnumber={oldnumber}&externalNumber={externalNumber}&operator={operator}")]
        booleanResult MNPChangeNumber(string oldnumber,string externalNumber, int @operator, Signature signature);
    }
}

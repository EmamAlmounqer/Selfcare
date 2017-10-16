using LP.WSC.Micro.DataContract.SNS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;

namespace LP.WSC.ServiceAPIHost.RestWrapper.SNS
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SNS/V1")]
    interface ISNS
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveCustomerSelection?email={email}&number={number}&planIds={planIds}&customerName={customerName}")]
        SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds, string customerName);
    }
}

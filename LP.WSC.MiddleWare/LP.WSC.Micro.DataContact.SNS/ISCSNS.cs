using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.SNS
{
    [ServiceContract]
    public interface ISCSNS
    {
        [OperationContract]
        SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds, string customerName);
    }


    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SNS/V1")]
    public interface ISNS
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveCustomerSelection?email={email}&number={number}&planIds={planIds}&customerName={customerName}")]
        SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds,string customerName);
    }
}

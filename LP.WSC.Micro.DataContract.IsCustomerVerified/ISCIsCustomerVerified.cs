using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.IsCustomerVerified
{
    [ServiceContract]
    public interface ISCIsCustomerVerified
    {
        [OperationContract]
        CheckCustomerVerifiedResponse CheckCustomerVerified();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CustomerVerified/V1")]
    public interface ICustomerVerified
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckCustomerVerified")]
        CheckCustomerVerifiedResponse CheckCustomerVerified();
    }
}

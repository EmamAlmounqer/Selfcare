using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Customer
{
    [ServiceContract]
    public interface ISCCustomer
    {
        [OperationContract]
        SaveVATDetailsResponse SaveVATDetails(string companyName,string companyAddress, string taxRegistrationNumber);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CustomerVerified/V1")]
    public interface ICustomer
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveVATDetails?companyName={companyName}&companyAddress={companyAddress}&taxRegistrationNumber={taxRegistrationNumber}")]
        SaveVATDetailsResponse SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber);
    }


  
}

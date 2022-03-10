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

        [OperationContract]
        CustomerPromotionsResponse GetCustomerPromotions(string MSISDN);


        [OperationContract]
        CustomerNumbersResponse GetCustomerNumbers();

        [OperationContract]
        TerminatedAccountMSISDNResponse GetTerminatedAccountMSISDN(string email);

        [OperationContract]
        SaveCustomerProductResponse SaveCustomerProduct(string productCode);

        [OperationContract]
        GetCustomerSavedProductResponse GetCustomerSavedProduct();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CustomerVerified/V1")]
    public interface ICustomer
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveVATDetails?companyName={companyName}&companyAddress={companyAddress}&taxRegistrationNumber={taxRegistrationNumber}")]
        SaveVATDetailsResponse SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCustomerPromotions?MSISDN={MSISDN}")]
         CustomerPromotionsResponse GetCustomerPromotions(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCustomerNumbers")]
        CustomerNumbersResponse GetCustomerNumbers();


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetTerminatedAccountMSISDN?email={email}")]
        TerminatedAccountMSISDNResponse GetTerminatedAccountMSISDN(string email);



        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveCustomerProduct?productCode={productCode}")]
        SaveCustomerProductResponse SaveCustomerProduct(string productCode);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCustomerSavedProduct")]
        GetCustomerSavedProductResponse GetCustomerSavedProduct();

    }


  
}

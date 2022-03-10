using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.CustomerPreferences
{
    [ServiceContract]
    public interface ISCCustomerPreferences
    {
        [OperationContract]
        UpdateCustomerPreferencesResult UpdateCustomerPreferences(string MSISDN,List<preferences> preferences);
        [OperationContract]
        GetCustomerPreferencesResult GetCustomerPreferences(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/NotificationPermission/V1")]
    public interface ICustomerPreferences
    {
        [OperationContract()]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UpdateCustomerPreferences?MSISDN={MSISDN}")]
        UpdateCustomerPreferencesResult UpdateCustomerPreferences(string MSISDN, List<preferences> preferences);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCustomerPreferences?MSISDN={MSISDN}")]
        GetCustomerPreferencesResult GetCustomerPreferences(string MSISDN);


    }




}

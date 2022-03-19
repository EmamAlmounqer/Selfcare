using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using LP.WSC.DataContracts.ResponseDataContract;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IRestBundleManagement : IHasModelStateService
    {
            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "GetAvailableBundles")]
           AvailableBundlesResponse GetAvailableBundles();

            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "GetCurrentBundles")]
            CurrentBundlesResponse   GetCurrentBundles();

            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "Subscribe?subscriptionTypeID={subscriptionTypeID}&lang={lang}")]
            booleanResult Subscribe(int subscriptionTypeID, string lang);

            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "StopService?subscriptionID={subscriptionID}&lang={lang}")]//Unsubscribe
            booleanResult StopService(int subscriptionID, string lang); //Unsubscribe

            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "DowngradeBundles?currentSubscriptionID={currentSubscriptionID}&newSubscriptionTypeID={newSubscriptionTypeID}&lang={lang}")]
            booleanResult DowngradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang);

            [FaultContract(typeof(ValidationFault))]
            [OperationContract]
            [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                 UriTemplate = "UpgradeBundles?currentSubscriptionID={currentSubscriptionID}&newSubscriptionTypeID={newSubscriptionTypeID}&lang={lang}")]
            booleanResult UpgradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang);
         
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using LP.WSC.DataContracts.ResponseDataContract;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts
{
   [ServiceContract]
    public interface IBundleManagement : IHasModelStateService
    {
       [FaultContract(typeof(ValidationFault))]
       [OperationContract]
       [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
       AvailableBundlesResponse GetAvailableBundles();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
       CurrentBundlesResponse GetCurrentBundles();


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult Subscribe(int subscriptionTypeID, string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult StopService(int subscriptionID, string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult DowngradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpgradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang);

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.SaveSelectedPlans
{
    [ServiceContract]
    public interface ISCSaveSelectedPlans
    {
        [OperationContract]
        SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs);
        [OperationContract]
        SavedPlanResponse GetSavedPlans();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SaveSelectedPlans/V1")]
    public interface ISaveSelectedPlans
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveSelectedPlans?selectedSubscriptionTypeIDs={selectedSubscriptionTypeIDs}")]
        SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
          ResponseFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetSavedPlans")]
        SavedPlanResponse GetSavedPlans();
    }

    [ServiceContract]
    public interface ISCSaveSelectedPlansV2
    {
        [OperationContract]
        SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs);
        [OperationContract]
        SavedPlanResponse GetSavedPlans();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SaveSelectedPlans/V2")]
    public interface ISaveSelectedPlansV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveSelectedPlans?selectedSubscriptionTypeIDs={selectedSubscriptionTypeIDs}")]
        SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
          ResponseFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetSavedPlans")]
        SavedPlanResponse GetSavedPlans();
    }

}

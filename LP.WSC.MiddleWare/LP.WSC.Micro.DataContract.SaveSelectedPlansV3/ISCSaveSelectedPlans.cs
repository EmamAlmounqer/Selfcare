using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.SaveSelectedPlansV3
{
    [ServiceContract]
    public interface ISCSaveSelectedPlans
    {
        [OperationContract]
        SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs);
        [OperationContract]
        SavedPlanResponse GetSavedPlans();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SaveSelectedPlans/V3")]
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
}

using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.SaveSelectedPlans;

namespace LP.WSC.ServiceAPIHost.RestWrapper.SaveSelectedPlans
{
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
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.GetStarterPlan;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetPlanData
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlanData/V1")]
    interface IGetPlanData
    {
       
       
            [OperationContract()]
            [WebInvoke(Method = "GET",
                 ResponseFormat = WebMessageFormat.Json,
                 BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPlanData")]
              PlanDataResponse GetPlanData();
        
    }
}

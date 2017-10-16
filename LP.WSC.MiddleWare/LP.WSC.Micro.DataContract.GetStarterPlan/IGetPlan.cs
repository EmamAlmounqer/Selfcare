using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;


namespace LP.WSC.Micro.DataContract.GetStarterPlan
{

     [ServiceContract]
    public interface IGetPlan
    {
         [OperationContract]
         PlanDataResponse GetPlanData();
         
    }
     [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlanData/V1")]
     public interface IGetPlanData
     {
         [OperationContract()]
         [WebInvoke(Method = "GET",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPlanData")]
         PlanDataResponse GetPlanData();
     }
}

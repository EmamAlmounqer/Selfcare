using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.GetPlans;

namespace LP.WSC.Micro.DataContract.GetRoamingPlans
{
    [ServiceContract]
    public interface ISCGetRoamingPlans
    {
        [OperationContract]
        RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract]
        CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetRoamingDataPlans/V1")]
   public interface IRoamingPlans
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRoamingDataPlans")]
        RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentRoamingDataPlans?MSISDN={MSISDN}")]
        CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }
}

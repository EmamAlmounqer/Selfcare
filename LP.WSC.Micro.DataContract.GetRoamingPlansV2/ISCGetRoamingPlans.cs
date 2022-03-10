using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;


namespace LP.WSC.Micro.DataContract.GetRoamingPlansV2
{
    [ServiceContract]
    public interface ISCGetRoamingPlans
    {
        [OperationContract]
        RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract]
        CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetRoamingDataPlans/V2")]
     public interface IRoamingPlansV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRoamingDataPlans")]
        Micro.DataContract.GetRoamingPlansV2.RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentRoamingDataPlans?MSISDN={MSISDN}")]
        LP.WSC.Micro.DataContract.GetRoamingPlansV2.CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }


    [ServiceContract]
    public interface ISCGetRoamingPlansV3
    {
        [OperationContract]
        RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract]
        CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetRoamingDataPlans/V2")]
    public interface IRoamingPlansV3
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRoamingDataPlans")]
        Micro.DataContract.GetRoamingPlansV2.RomaingRatingResponse GetRoamingDataPlans();
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentRoamingDataPlans?MSISDN={MSISDN}")]
        LP.WSC.Micro.DataContract.GetRoamingPlansV2.CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN);
    }
}

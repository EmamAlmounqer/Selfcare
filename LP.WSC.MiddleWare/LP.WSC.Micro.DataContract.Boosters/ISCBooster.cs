using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.Boosters
{
    [ServiceContract]
    public interface ISCBooster
    {
      [OperationContract]
      GetBoostersResponse GetBoosters(string MSISDN, string serviceType);
      [OperationContract]
      GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceTypes);
      [OperationContract]
      SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planID);
      [OperationContract]
      ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Boosters/V1")]
    public interface IBooster
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetBoosters?MSISDN={MSISDN}&serviceType={serviceType}")]
        GetBoostersResponse GetBoosters(string MSISDN, string serviceType);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRecommendedBooster?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SubscribeBooster?MSISDN={MSISDN}&planID={planID}")]
        SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planID);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ServiceTypesLowBalanceLevels?MSISDN={MSISDN}")]
        ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN);


    }

    [ServiceContract]
    public interface ISCBoosterV2
    {
        [OperationContract]
        GetBoostersResponse GetBoosters(string MSISDN, string serviceType);
        [OperationContract]
        GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceTypes);
        [OperationContract]
        SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planID);
        [OperationContract]
        ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN);
        [OperationContract]
        GetUpSellingBoosterResponse GetUpSellingBooster(string MSISDN);
        [OperationContract]
        GetBoostersResponse GetBoosterByIDs(string planIds);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Boosters/V1")]
    public interface IBoosterV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetBoosters?MSISDN={MSISDN}&serviceType={serviceType}")]
        GetBoostersResponse GetBoosters(string MSISDN, string serviceType);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRecommendedBooster?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SubscribeBooster?MSISDN={MSISDN}&planID={planID}")]
        SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planID);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ServiceTypesLowBalanceLevels?MSISDN={MSISDN}")]
        ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUpSellingBooster?MSISDN={MSISDN}")]
        GetUpSellingBoosterResponse GetUpSellingBooster(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetBoosterByIDs?planIds={planIds}")]
        GetBoostersResponse GetBoosterByIDs(string planIds);
    }
}

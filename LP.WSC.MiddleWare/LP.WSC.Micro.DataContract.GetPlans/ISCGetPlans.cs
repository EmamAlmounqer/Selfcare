using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetPlans
{
    [ServiceContract]
    public interface ISCGetPlans
    {
        [OperationContract]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);
        [OperationContract]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes);
        [OperationContract]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);
        [OperationContract]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlans/V1")]
    public interface IGetPlans
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentPlans?MSISDN={MSISDN}")]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlans?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPackagePrice?MSISDN={MSISDN}&subscriptionTypeIDs={subscriptionTypeIDs}")]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlansWithBundles?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);
    }


    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlans/V2")]
    public interface IGetPlansV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentPlans?MSISDN={MSISDN}")]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlans?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPackagePrice?MSISDN={MSISDN}&subscriptionTypeIDs={subscriptionTypeIDs}")]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlansWithBundles?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);
    }

    [ServiceContract]
    public interface ISCGetPlansV3
    {
        [OperationContract]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);
        [OperationContract]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes);
        [OperationContract]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);
        [OperationContract]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);
        [OperationContract]
        NextPlansRenewal GetNextPlanRenewal(string MSISDN);
        [OperationContract]
        IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlansV3/V3")]
    public interface IGetPlansV3
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentPlans?MSISDN={MSISDN}")]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlans?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPackagePrice?MSISDN={MSISDN}&subscriptionTypeIDs={subscriptionTypeIDs}")]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlansWithBundles?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetNextPlanRenewal?MSISDN={MSISDN}")]
        NextPlansRenewal GetNextPlanRenewal(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsEligibleForDoublingDataOffer?MSISDN={MSISDN}")]
        IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN);

    }


    [ServiceContract]
    public interface ISCGetPlansV4
    {
        [OperationContract]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);
        [OperationContract]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes, bool IncludeVanityPlan);
        [OperationContract]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);
        [OperationContract]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);
        [OperationContract]
        NextPlansRenewal GetNextPlanRenewal(string MSISDN);
        [OperationContract]
        IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN);
        [OperationContract]
        AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool IncludeVanityPlan);
        [OperationContract]
        RecommendedPlansResponse GetRecommendedPlans(string MSISDN);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlansV4/V4")]
    public interface IGetPlansV4
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentPlans?MSISDN={MSISDN}")]
        CurrentPlansResponse GetCurrentPlans(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlans?MSISDN={MSISDN}&serviceTypes={serviceTypes}&IncludeVanityPlan={IncludeVanityPlan}")]
        AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes, bool IncludeVanityPlan);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPackagePrice?MSISDN={MSISDN}&subscriptionTypeIDs={subscriptionTypeIDs}")]
        PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlansWithBundles?MSISDN={MSISDN}&serviceTypes={serviceTypes}")]
        AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetNextPlanRenewal?MSISDN={MSISDN}")]
        NextPlansRenewal GetNextPlanRenewal(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsEligibleForDoublingDataOffer?MSISDN={MSISDN}")]
        IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailablePlansByProductCode?productCodes={productCodes}&serviceTypes={serviceTypes}&IncludeVanityPlan={IncludeVanityPlan}")]
        AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool IncludeVanityPlan);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRecommendedPlans?MSISDN={MSISDN}")]
        RecommendedPlansResponse GetRecommendedPlans(string MSISDN);

    }


}

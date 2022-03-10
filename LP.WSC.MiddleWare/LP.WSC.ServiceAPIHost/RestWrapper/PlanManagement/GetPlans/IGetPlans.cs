using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;
using LP.WSC.Micro.DataContract.GetPlans;



namespace LP.WSC.ServiceAPIHost.RestWrapper.GetPlans
{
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

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlans/V3")]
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

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlans/V4")]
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

}

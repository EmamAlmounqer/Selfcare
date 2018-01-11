using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.SubscribePlans;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetPlans
{
    public class _GetPlans : IGetPlans
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPlans";

        private Service<ISCGetPlans> service;
        public _GetPlans()
        {

            service = new Service<ISCGetPlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CurrentPlansResponse GetCurrentPlans(string MSISDN)
        {
            CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentPlans(MSISDN);
            });
            return returnData;
        }

        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes)
        {
            AvailablePlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlans(MSISDN,serviceTypes);
            });
            return returnData;
        }

        public PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs)
        {
            PackagePriceResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
            });
            return returnData;
        }

        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes)
        {
            AvailablePlansWithBundlesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
            });
            return returnData;
        }
    }

    public class _GetPlansV2 : IGetPlansV2
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPlansV2";

        private Service<ISCGetPlans> service;
        public _GetPlansV2()
        {

            service = new Service<ISCGetPlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CurrentPlansResponse GetCurrentPlans(string MSISDN)
        {
            CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentPlans(MSISDN);
            });
            return returnData;
        }

        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes)
        {
            AvailablePlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlans(MSISDN, serviceTypes);
            });
            return returnData;
        }

        public PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs)
        {
            PackagePriceResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
            });
            return returnData;
        }

        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes)
        {
            AvailablePlansWithBundlesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
            });
            return returnData;
        }

    }

    public class _GetPlansV3 : IGetPlansV3
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPlansV3";

        private Service<ISCGetPlansV3> service;
        public _GetPlansV3()
        {

            service = new Service<ISCGetPlansV3>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CurrentPlansResponse GetCurrentPlans(string MSISDN)
        {
            CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentPlans(MSISDN);
            });
            return returnData;
        }

        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes)
        {
            AvailablePlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlans(MSISDN, serviceTypes);
            });
            return returnData;
        }

        public PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs)
        {
            PackagePriceResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
            });
            return returnData;
        }

        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes)
        {
            AvailablePlansWithBundlesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
            });
            return returnData;
        }

        public NextPlansRenewal GetNextPlanRenewal(string MSISDN)
        {
            NextPlansRenewal returnData = null;
            service.Use(client =>
            {
                returnData = client.GetNextPlanRenewal(MSISDN);
            });
            return returnData;
        }

        public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN)
        {
            IsEligibleForDoublingDataOffer returnData = null;
            service.Use(client =>
            {
                returnData = client.IsEligibleForDoublingDataOffer(MSISDN);
            });
            return returnData;
        }
    }

    public class _GetPlansV4 : IGetPlansV4
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPlansV4";

        private Service<ISCGetPlansV4> service;
        public _GetPlansV4()
        {

            service = new Service<ISCGetPlansV4>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CurrentPlansResponse GetCurrentPlans(string MSISDN)
        {
            CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentPlans(MSISDN);
            });
            return returnData;
        }

        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes,bool includeVanityPlan)
        {
            AvailablePlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlans(MSISDN, serviceTypes, includeVanityPlan);
            });
            return returnData;
        }

        public PackagePriceResponse GetPackagePrice(string MSISDN, string subscriptionTypeIDs)
        {
            PackagePriceResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
            });
            return returnData;
        }

        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes)
        {
            AvailablePlansWithBundlesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
            });
            return returnData;
        }

        public NextPlansRenewal GetNextPlanRenewal(string MSISDN)
        {
            NextPlansRenewal returnData = null;
            service.Use(client =>
            {
                returnData = client.GetNextPlanRenewal(MSISDN);
            });
            return returnData;
        }

        public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN)
        {
            IsEligibleForDoublingDataOffer returnData = null;
            service.Use(client =>
            {
                returnData = client.IsEligibleForDoublingDataOffer(MSISDN);
            });
            return returnData;
        }

        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes)
        {
            throw new NotImplementedException();
        }
    }

}
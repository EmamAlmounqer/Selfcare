using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.GetRoamingPlans;
using LP.WSC.Micro.DataContract.GetRoamingPlansV2;


namespace LP.WSC.ServiceAPIHost.RestWrapper.RoamingPlans
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _RoamingPlans : IRoamingPlans
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRoamingPlans";

        private Service<Micro.DataContract.GetRoamingPlans.ISCGetRoamingPlans> service;
        public _RoamingPlans()
        {
            service = new Service<Micro.DataContract.GetRoamingPlans.ISCGetRoamingPlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public Micro.DataContract.GetRoamingPlans.RomaingRatingResponse GetRoamingDataPlans()
        {
            Micro.DataContract.GetRoamingPlans.RomaingRatingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetRoamingDataPlans();
            });
            return returnData;
        }
        public Micro.DataContract.GetPlans.CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN)
        {
            Micro.DataContract.GetPlans.CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentRoamingDataPlans(MSISDN);
            });
            return returnData;
        }
    }


    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _RoamingPlansV2 : IRoamingPlansV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRoamingPlansV2";

        private Service<Micro.DataContract.GetRoamingPlansV2.ISCGetRoamingPlans> service;
        public _RoamingPlansV2()
        {
            service = new Service<Micro.DataContract.GetRoamingPlansV2.ISCGetRoamingPlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public Micro.DataContract.GetRoamingPlansV2.RomaingRatingResponse GetRoamingDataPlans()
        {
            Micro.DataContract.GetRoamingPlansV2.RomaingRatingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetRoamingDataPlans();
            });
            return returnData;
        }
        public CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN)
        {
            CurrentPlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentRoamingDataPlans(MSISDN);
            });
            return returnData;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.SaveSelectedPlans;


namespace LP.WSC.ServiceAPIHost.RestWrapper.SaveSelectedPlans
{
    public class _SaveSelectedPlans : ISaveSelectedPlans
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ISaveSelectedPlans";

        private Service<ISCSaveSelectedPlans> service;
        public _SaveSelectedPlans()
        {
            service = new Service<ISCSaveSelectedPlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public SavedPlanResponse GetSavedPlans()
        {
            SavedPlanResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSavedPlans();
            });
            return returnData;
        }

        SaveSelectedPlanResponse ISaveSelectedPlans.SaveSelectedPlans(string selectedSubscriptionTypeIDs)
        {
            SaveSelectedPlanResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.SaveSelectedPlans(selectedSubscriptionTypeIDs);
            });
            return returnData;

        }
    }
}
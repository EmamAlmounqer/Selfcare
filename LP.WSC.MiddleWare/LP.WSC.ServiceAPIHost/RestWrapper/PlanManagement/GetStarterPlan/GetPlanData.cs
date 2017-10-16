using LP.WSC.Micro.DataContract.GetStarterPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetPlanData
{
    public class _GetPlanData : IGetPlanData
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPlanData";

        private Service<IGetPlan> service;
        public _GetPlanData()
        {
            service = new Service<IGetPlan>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public PlanDataResponse GetPlanData()
        {
            PlanDataResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPlanData();
            });
            return returnData;
        }
    }
}
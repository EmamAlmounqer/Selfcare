using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.GetStarterPlan;

namespace LP.WSC.Micro.GetStarterPlan
{
    public class GetPlanOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public PlanDataResponse GetPlanData()
        {

            PlanDataResponse result = new PlanDataResponse();

            GetPlan getplan = new GetPlan();
            bool response;
            result.result = getplan.GetPlanData(out response);

            if (response == true)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.GetPlans.API
{
    public class GetPlansOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];



        public availablePacksResponse AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort)
        {
            availablePacksResponse Response = new availablePacksResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response.Packs = getPlansObj.AvailablePacks(MSISDN, producCodes, ServiceTypes, packType, filter, sort, regId, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan, string MSISDN, bool Is5G, bool isIncludePromotion)
        {
            AvailablePlansByProductCodeResponse Response = new AvailablePlansByProductCodeResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else if (ClientContext.Instance != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response.AvailablePlansWithPackagesPricing = getPlansObj.GetAvailablePlansByProductCodeAsync(productCodes, includeVanityPlan, regId, serviceTypes, MSISDN, Is5G, isIncludePromotion, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;

        }

        public EnableOPTinResponse OPTinCustomer(string MSISDN)
        {
            EnableOPTinResponse Response = new EnableOPTinResponse();
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans oGetPlans = new GetPlans();
            string responseCode = "-1";
            Response = oGetPlans.OPTinCustomer(MSISDN, regId, out responseCode);
            if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

    }
}
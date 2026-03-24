using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace LP.WSC.Micro.GetPreDefinedBundle.v3.API
{
    public class GetPreDefinedBundleOperation : OperationBase
    {
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN)
        {
            GetPreDefinedBundlesResponse Response = new GetPreDefinedBundlesResponse();
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            string responseCode = ApiConstants.SRE_Response.InvalidServiceTypesFormat;
            Response = GetPreDefinedBundleObj.GetPreDefinedBundles(MSISDN, regId, out responseCode);
            if (responseCode == ApiConstants.SRE_Response.InvalidServiceTypesFormat)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }

            if (Response != null && responseCode == ApiConstants.SRE_Response.Successful)
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return Response;
        }


        public GetPreDefinedBundlesByProductCodeV3Response GetPreDefinedBundlesByProductCode(string productCodes, string MSISDN, string plugins,bool IsEligibleForMviva, bool IsMvivaTab)
        {
            //List<int> zonesIds_int = zonesIds.ConvertAll(int.Parse);
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            GetPreDefinedBundlesByProductCodeV3Response Response = new GetPreDefinedBundlesByProductCodeV3Response();
            int regId = -1;
            string responseCode = ApiConstants.SRE_Response.InvalidServiceTypesFormat;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            Response.PreDefinedBundles = GetPreDefinedBundleObj.GetPreDefinedBundlesByProductCodeAsync(productCodes, regId, MSISDN, plugins, IsEligibleForMviva, IsMvivaTab, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return Response;
        }


        public GetUpsellingPlanResponse Upselling(int productCodes, string MSISDN)
        {
            //List<int> zonesIds_int = zonesIds.ConvertAll(int.Parse);
            GetPreDefinedBundle oGetPreDefinedBundle = new GetPreDefinedBundle();
            GetUpsellingPlanResponse oGetUpsellingPlanResponse = new GetUpsellingPlanResponse();
            int regId = -1;
            string responseCode = ApiConstants.SRE_Response.InvalidServiceTypesFormat;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            else
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oGetUpsellingPlanResponse;
            }
            oGetUpsellingPlanResponse.ProductCode = productCodes;
            oGetUpsellingPlanResponse.Plan = oGetPreDefinedBundle.GetUpsellingPlan(productCodes, regId, MSISDN, out responseCode);
            if (responseCode == ApiConstants.SRE_Response.InvalidServiceTypesFormat)
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (responseCode == ApiConstants.SRE_Response.PhoneNumberNotFound)
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            if (oGetUpsellingPlanResponse != null && responseCode == ApiConstants.SRE_Response.Successful)
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return oGetUpsellingPlanResponse;
        }




        public GetPreDefinedBundlesByProductCodeV3Response PreDefinedByID(int productCode, string MSISDN, string SeviceIds, bool IsEligibleForMviva)
        {
            //List<int> zonesIds_int = zonesIds.ConvertAll(int.Parse);
            GetPreDefinedBundle oGetPreDefinedBundle = new GetPreDefinedBundle();
            GetPreDefinedBundlesByProductCodeV3Response oGetUpsellingPlanResponse = new GetPreDefinedBundlesByProductCodeV3Response();
            int regId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            else
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oGetUpsellingPlanResponse;
            }

            oGetUpsellingPlanResponse.PreDefinedBundles = oGetPreDefinedBundle.PreDefinedByID(productCode, regId,MSISDN, SeviceIds, IsEligibleForMviva, out responseCode);
            if (responseCode == ApiConstants.SRE_Response.InvalidServiceTypesFormat)
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (responseCode == ApiConstants.SRE_Response.PhoneNumberNotFound)
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            if (oGetUpsellingPlanResponse != null && responseCode == ApiConstants.SRE_Response.Successful)
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return oGetUpsellingPlanResponse;
        }
    }
}


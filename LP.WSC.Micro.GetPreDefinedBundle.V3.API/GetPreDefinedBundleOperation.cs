using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;


namespace LP.WSC.Micro.GetPreDefinedBundle.v3.API
{
    public class GetPreDefinedBundleOperation : OperationBase
    {
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN)
        {
            GetPreDefinedBundlesResponse Response = new GetPreDefinedBundlesResponse();
            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            string responseCode = "-1";
            Response = GetPreDefinedBundleObj.GetPreDefinedBundles(MSISDN, RegId, out responseCode);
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


        public GetPreDefinedBundlesByProductCodeV3Response GetPreDefinedBundlesByProductCode(string productCodes, string MSISDN, string plugins,bool IsEligibleForMviva, bool IsMvivaTab)
        {
            //List<int> zonesIds_int = zonesIds.ConvertAll(int.Parse);
            GetPreDefinedBundle GetPreDefinedBundleObj = new GetPreDefinedBundle();
            GetPreDefinedBundlesByProductCodeV3Response Response = new GetPreDefinedBundlesByProductCodeV3Response();
            int RegId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            Response.PreDefinedBundles = GetPreDefinedBundleObj.GetPreDefinedBundlesByProductCodeAsync(productCodes, RegId, MSISDN, plugins, IsEligibleForMviva, IsMvivaTab, out responseCode);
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
            int nRegId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                nRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            else
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oGetUpsellingPlanResponse;
            }
            oGetUpsellingPlanResponse.ProductCode = productCodes;
            oGetUpsellingPlanResponse.Plan = oGetPreDefinedBundle.GetUpsellingPlan(productCodes, nRegId, MSISDN, out responseCode);
            if (responseCode == "-1")
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (responseCode == "-2")
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            if (oGetUpsellingPlanResponse != null && responseCode == "000")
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
            int nRegId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                nRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            else
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oGetUpsellingPlanResponse;
            }

            oGetUpsellingPlanResponse.PreDefinedBundles = oGetPreDefinedBundle.PreDefinedByID(productCode, nRegId,MSISDN, SeviceIds, IsEligibleForMviva, out responseCode);
            if (responseCode == "-1")
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (responseCode == "-2")
            {
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            if (oGetUpsellingPlanResponse != null && responseCode == "000")
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                oGetUpsellingPlanResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return oGetUpsellingPlanResponse;
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;


namespace LP.WSC.Micro.GetPreDefinedBundle.v4.API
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



        public GetPreDefinedBundlesByProductCodeV3Response GetPreDefinedBundlesByProductCode(string productCodes,string MSISDN,string PromotionCodes)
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
            Response.PreDefinedBundles = GetPreDefinedBundleObj.GetPreDefinedBundlesByProductCodeAsync(productCodes, RegId, MSISDN, PromotionCodes, out responseCode);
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
    }
}
   

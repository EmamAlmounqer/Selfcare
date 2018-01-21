using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;

namespace LP.WSC.Micro.GetPreDefinedBundleV3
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
            if (responseCode == "1000")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
    }
}
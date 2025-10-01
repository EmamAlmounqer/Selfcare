using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// The class will include operation logic related to Tygo plans to orchestrate logic between controller and business layer in the future.

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoPlansOperation : OperationBase
    {
        public GetTygoPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(string productCodes)
        {
            GetTygoPreDefinedBundlesByProductCodeResponse Response = new GetTygoPreDefinedBundlesByProductCodeResponse();
            TygoPlans TygoPlansObj = new TygoPlans();

            int RegId = -1;
            string responseCode = "-1";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            Response.PreDefinedBundles = TygoPlansObj.GetPreDefinedBundlesByProductCodeAsync(productCodes, out responseCode);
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
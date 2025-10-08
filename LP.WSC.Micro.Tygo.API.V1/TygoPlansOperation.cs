using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// The class will include operation logic related to Tygo plans to orchestrate logic between controller and business layer in the future.

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoPlansOperation : IDisposable
    {
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        public GetTygoPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(string productCodes, string MSISDN = null)
        {
            GetTygoPreDefinedBundlesByProductCodeResponse Response = new GetTygoPreDefinedBundlesByProductCodeResponse();
            TygoPlans TygoPlansObj = new TygoPlans();

            string responseCode = "-1";
          
            var singleBundle = TygoPlansObj.GetPreDefinedBundlesByProductCode(productCodes, MSISDN, out responseCode);
            Response.PreDefinedBundles = new List<GetTygoPreDefinedBundlesByProductCode> { singleBundle };
            
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            else if (responseCode == "-100")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                Response.Response.ErrorMessage = "Only product code 1 is supported";
            }
            else if (responseCode == "000")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
    }
}
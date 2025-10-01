using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// The class will include business logic related to Tygo plans in the future.

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoPlans
    {
        public List<GetTygoPreDefinedBundlesByProductCode> GetPreDefinedBundlesByProductCodeAsync(string productCodes, out string responseCode)
        {
            responseCode = "000";
            return new List<GetTygoPreDefinedBundlesByProductCode>();
        }
    }
}
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LP.WSC.Micro.NBO.VanityDetailsAPI;


namespace LP.WSC.Micro.NBO.VanityDetailsAPI.Controllers
{
    [RoutePrefix("VanityDetails")]
    public class VanityDetailsController : ApiControllerMaster
    {

        // GET: VanityDetails
        public VanityDetailsDataContracts GetVanityDetails()
        {
            VanityDetailsDataContracts result = new VanityDetailsDataContracts();

            return result;
        }
    }
}
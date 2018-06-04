using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.NBO.VanityDetails.API
{
    public class VanityManager
    {
        #region Internal Methods

        internal List<VanityDetailsData> GetVanityDetails()
        {
            List<VanityDetailsData> result = new List<VanityDetailsData>();

            VanityDetailsData vanityDetail = new VanityDetailsData();
            VanityPlansDetails plan = new VanityPlansDetails();

            plan.ID = 0;
            plan.Price = 0;
            plan.SubscriptionID = 0;
            plan.Validity = "str";
            plan.IsChangeBase = true;
            plan.Name = "str";
            plan.Type = "str";
            plan.Unit = "str";
            plan.Value = 0;

            vanityDetail.Commitment = "str";
            vanityDetail.Price = 0;
            vanityDetail.Name = "str";
            vanityDetail.VanityID = 0;
            vanityDetail.Plans.Add(plan);

            result.Add(vanityDetail);
            result.Add(vanityDetail);
            result.Add(vanityDetail);

            return result;

        }

        #endregion Internal Methods

    }
}
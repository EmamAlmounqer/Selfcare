using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.NBO.VanityDetails.API
{
    public class VanityManager
    {

        internal List<VanityDetailsData> GetVanityDetails()
        {
            List<VanityDetailsData> result = new List<VanityDetailsData>();
            VanityDetailsData vanityFree = new VanityDetailsData();
            //VanityPlansDetails planFree = new VanityPlansDetails();

            //planFree.ID = 0;
            //planFree.Price = 0;
            //planFree.SubscriptionID = 14;
            //planFree.Validity = "1 month";
            //planFree.IsChangeBase = true;
            //planFree.Name = "";
            //planFree.Type = "Data";
            //planFree.Unit = "GB";
            //planFree.Value = 0;

            vanityFree.Commitment = "";
            vanityFree.Price = 0;
            vanityFree.Name = "Free";
            vanityFree.VanityID = 1;
            //vanityFree.Plans.Add(planFree);

            result.Add(vanityFree);

            VanityDetailsData vanityRare = new VanityDetailsData();
            VanityPlansDetails planRare = new VanityPlansDetails();

            planRare.ID = 0;
            planRare.Price = 255;
            planRare.SubscriptionID = 11;
            planRare.Validity = "1 month";
            planRare.IsChangeBase = true;
            planRare.Name = "Bandelha 4 GB";
            planRare.Type = "Data";
            planRare.Unit = "GB";
            planRare.Value = 0;

            vanityRare.Commitment = "Free 3 Months";
            vanityRare.Price = 400;
            vanityRare.Name = "Rare";
            vanityRare.VanityID = 2;
            vanityRare.Plans.Add(planRare);

            result.Add(vanityRare);


            VanityDetailsData vanityLegendary = new VanityDetailsData();
            VanityPlansDetails planLegendary = new VanityPlansDetails();

            planLegendary.ID = 0;
            planLegendary.Price = 355;
            planLegendary.SubscriptionID = 12;
            planLegendary.Validity = "2 month";
            planLegendary.IsChangeBase = true;
            planLegendary.Name = "Bandelha 6 GB";
            planLegendary.Type = "Data";
            planLegendary.Unit = "GB";
            planLegendary.Value = 0;

            vanityLegendary.Commitment = "Free 3 Months";
            vanityLegendary.Price = 1000;
            vanityLegendary.Name = "Legendary";
            vanityLegendary.VanityID = 3;
            vanityLegendary.Plans.Add(planLegendary);

            result.Add(vanityLegendary);

            VanityDetailsData vanityExotic = new VanityDetailsData();
            VanityPlansDetails planExotic = new VanityPlansDetails();

            planExotic.ID = 0;
            planExotic.Price = 455;
            planExotic.SubscriptionID = 13;
            planExotic.Validity = "3 month";
            planExotic.IsChangeBase = true;
            planExotic.Name = "Bandelha 10 GB";
            planExotic.Type = "Data";
            planExotic.Unit = "GB";
            planExotic.Value = 0;

            vanityExotic.Commitment = "Free 3 Months";
            vanityExotic.Price = 2000;
            vanityExotic.Name = "Exotic";
            vanityExotic.VanityID = 4;
            vanityExotic.Plans.Add(planExotic);

            result.Add(vanityExotic);

            

            return result;

        }

    }
}
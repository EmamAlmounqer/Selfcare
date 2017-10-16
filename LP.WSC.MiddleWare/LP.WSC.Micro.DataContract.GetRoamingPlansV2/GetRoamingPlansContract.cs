using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.GetRoamingPlansV2
{


    public class RegionsandCountries
    {
        public string Countries { get; set; }
        public string RegionName { get; set; }
        public int? RegionID { get; set; }
    }

    public class Regions
    {
        public List<string> Countries { get; set; }
        public Region Region { get; set; }
    }
    public class Region
    {
        public string RegionName { get; set; }
        public int? RegionID { get; set; }
    }
    public class RomaingPlan
    {
        public int ID { get; set; }
        public float Price { get; set; }
        public int SubscriptionID { get; set; }
        public string Validity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public double Value { get; set; }
        public Region Region { get; set; }


    }

    public class RomaingRatingResponse: ReturnResponse
    {
        public List<Regions> Regions { get; set; }
        public List<RomaingPlan> RomaingPlans { get; set; }
    }



    public class CurrentPlan
    {
        public string ExpiryDate { get; set; }
        public Region Region { get; set; }
        public double Remaining { get; set; }
        public string RemainingUnit { get; set; }
        public int ID { get; set; }
        public float Price { get; set; }
        public int SubscriptionID { get; set; }
        public string Validity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public double Value { get; set; }
        public bool IsActive { get; set; }
    }

    public class CurrentPlansResponse: ReturnResponse
    {
        public List<CurrentPlan> CurrentPlans { get; set; }
    }


    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

}

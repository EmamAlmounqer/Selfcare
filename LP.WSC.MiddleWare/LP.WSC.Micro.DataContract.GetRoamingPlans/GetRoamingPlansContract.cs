using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;

namespace LP.WSC.Micro.DataContract.GetRoamingPlans
{
    //[Serializable]
    //[DataContract]
    //public class Plan
    //{
    //    [DataMember]
    //    public string Name { get; set; }
    //    [DataMember]
    //    public string Type { get; set; }
    //    [DataMember]
    //    public double Value { get; set; }
    //    [DataMember]
    //    public string Unit { get; set; }
    //}
    //[Serializable]
    //[DataContract]
    //public class PurchasablePlan : Plan
    //{
    //    [DataMember]
    //    public float Price { get; set; }
    //    [DataMember]
    //    public string Validity { get; set; }
    //    [DataMember]
    //    public int ID { set; get; }
    //}
    [Serializable]
    [DataContract]
    public class RomaingRatingResponse : ReturnResponse
    {
        [DataMember]
        public List<Region> Region { set; get; }
        [DataMember]
        public List<PurchasablePlan> RomaingPlans { set; get; }

        public RomaingRatingResponse()
        {
            Region = new List<Region>();
            RomaingPlans = new List<PurchasablePlan>();
        }
    }
    [Serializable]
    [DataContract]
    public class Region
    {
        [DataMember]
        public int RegionID { get; set; }
        [DataMember]
        public string RegionName { get; set; }
        [DataMember]
        public List<PlanPrices> PlanPrices { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }

        public Region()
        {
            PlanPrices = new List<PlanPrices>();
            Countries = new List<string>();
        }
    }
    [Serializable]
    [DataContract]
    public class PlanPrices
    {
        [DataMember]
        public int PlanID { set; get; }
        [DataMember]
        public decimal Price { set; get; }
    }
   

    //[Serializable]
    //[DataContract]
    //public class RomaingPlan
    //{
    //    public List<PurchasablePlan> RomaingPlans;
    //    public RomaingPlan()
    //    {
    //        RomaingPlans = new List<PurchasablePlan>();
    //    }
    //}
}

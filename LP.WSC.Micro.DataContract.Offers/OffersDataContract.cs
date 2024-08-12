using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Offers
{
    [Serializable]
    [DataContract]
    public class OffersListResponse : ReturnResponse
    {
        [DataMember]
        public List<Offer> Offers { set; get; }
    }


    [Serializable]
    [DataContract]
    public class Offer 
    {
        [DataMember]
        public  string PromotionId  { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public decimal Value { set; get; }

        [DataMember]
        public string NavigationKey { set; get; }

        [DataMember]
        public bool IsApplied { set; get; }

        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public string OfferType { set; get; }

        [DataMember]
        public bool IsOfferRemovable { set; get; }

        [DataMember]
        public string GroupName { set; get; }

        [DataMember]
        public double PromotionDuration { set; get; }

        [DataMember]
        public bool IsAdvertising { set; get; } // For ATL 

        [DataMember]
        public string PromoCode { set; get; }

        [DataMember]
        public int VanityId { set; get; }

        [DataMember]
        public int eligiblePlanIds { set; get; }

        [DataMember]
        public int [][] PlanIds { set; get; }

    }






    [Serializable]
    [DataContract]
    public class ApplyOfferResponse : ReturnResponse
    {
       
    }

    [Serializable]
    [DataContract]
    public class RemoveOfferResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class OfferListOb 
    {

        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int PromotionId { get; set; }
        [DataMember]
        public string PluginCode { get; set; }
        [DataMember]
        public string OfferType { get; set; }
        [DataMember]
        public string NavigationKey { get; set; }
        [DataMember]
        public string PreRequisite { get; set; }
        [DataMember]
        public string GroupName { get; set; }
        [DataMember]
        public Nullable<bool> IsAdvertising { get; set; }
    }
}

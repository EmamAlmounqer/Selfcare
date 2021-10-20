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
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.VanityDetails
{
    [Serializable]
    [DataContract]
    public class VanityDetailsData
    {
        #region Public Constructors

        public VanityDetailsData()
        {
            Plans = new List<VanityPlansDetails>();

        }

        #endregion Public Constructors

        #region Public Properties

        [DataMember]
        public string Commitment { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public List<VanityPlansDetails> Plans { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public decimal Discountprice { get; set; }

        [DataMember]
        public int VanityID { get; set; }

        [DataMember]
        public string Vanity_Name { get; set; }

        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }

        #endregion Public Properties
    }

    [Serializable]
    [DataContract]
    public class VanityDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<VanityDetailsData> VanityDetailsDataContracts { set; get; }

        public VanityDetailsResponse()
           : base()
        {
            VanityDetailsDataContracts = new List<VanityDetailsData>();
        }

    }

    [Serializable]
    [DataContract]
    public class VanityPlansDetails
    {

        #region Public Properties

        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public decimal Discountprice { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public string Validity { get; set; }

        [DataMember]
        public int Value { get; set; }

        [DataMember]
        public string ChargingType { get; set; }

        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }

        #endregion Public Properties

    }

    [Serializable]
    [DataContract]
    public class PackagePromotion
    {
        [DataMember] public string Type { get; set; }
        [DataMember] public string Value { get; set; }
        [DataMember] public string PromoDTO { get; set; }
        [DataMember] public string PromotionCode { get; set; }
        [DataMember] public int ExtendedValidity { get; set; }

    }
}
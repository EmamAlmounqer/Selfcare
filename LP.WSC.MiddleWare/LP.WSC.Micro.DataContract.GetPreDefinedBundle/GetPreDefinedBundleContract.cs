using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContract.GetPreDefinedBundle
{
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesResponse : ReturnResponse
    {
        [DataMember]
        public List<PreDefinedBundle> GetPreDefinedBundle { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCode> PreDefinedBundles { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCode
    {
        [DataMember]
        public List<PreDefinedBundle> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PreDefinedBundle
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountPercentage { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PreDefinedPlan
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public int PlanID { get; set; }
        [DataMember]
        public string ChargingType { get; set; }
    }
    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

}


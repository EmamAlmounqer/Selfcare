using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.Cart
{
    [Serializable]
    [DataContract]
    public class CartSummary : ReturnResponse
    {
        [DataMember]
        public List<FamilySimCard> SimCards { set; get; }

        [DataMember]
        public CartTotal Payment { set; get; }
    }

    public class FamilySimCard
    {
        [DataMember]
        public List<Core.POPlanServices.Service> Plans { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public decimal NumberPrice { set; get; }

        [DataMember]
        public decimal Allowance { set; get; }

        [DataMember]
        public decimal total { set; get; }

        [DataMember]
        public bool IsMonthlyTopup { set; get; }

        [DataMember]
        public int VanityId { set; get; }

        [DataMember]
        public string BookingCode { set; get; }

        [DataMember]
        public string ProductCategory { set; get; }

        [DataMember]
        public decimal DevicePrice { set; get; }

        [DataMember]
        public string DeviceToken { set; get; }

        [DataMember]
        public decimal SimPrice { set; get; }
    }

    public class CartTotal
    {
        [DataMember]
        public decimal PaymnetAmount { set; get; }

        [DataMember]
        public decimal VatAmount { set; get; }

        [DataMember]
        public decimal TotalVatIncluded { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubscriptionType
    {
        [DataMember]
        public int ID { set; get; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public float Price { get; set; }

        [DataMember]
        public string Validity { get; set; }

        [DataMember]
        public double Value { get; set; }

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string ChargingType { get; set; }
    }

    //[Serializable]
    //[DataContract]
    //public class BookedNumber
    //{
    //    [DataMember]
    //    public string MSISDN { set; get; }
    //    [DataMember]
    //    public int VanityLevelID { set; get; }
    //    [DataMember]
    //    public string Cateogry { set; get; }
    //    [DataMember]
    //    public decimal Price { set; get; }

    //    public decimal PriceWithoutPlan { set; get; }

    //}

    //[Serializable]
    //[DataContract]
    //public class FamilyPendingReservationRsponse : ReturnResponse
    //{
    //    [DataMember]
    //    public List<FamilyBookedNumber> ListResult { set; get; }

    //}

    [Serializable]
    [DataContract]
    public class  FamilyBookedNumber /*: ReturnResponse*/
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public int Status { set; get; }

        [DataMember]
        public string IMSI { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }

        [DataMember]
        public bool IsSimAttached { set; get; }

        [DataMember]
        public bool IsDelivered { set; get; }

        [DataMember]
        public bool IsPaid { set; get; }

        [DataMember]
        public int VanityLevelId { set; get; }

        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public bool isMain { set; get; }

        [DataMember]
        public bool IsMNP { set; get; }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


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
}

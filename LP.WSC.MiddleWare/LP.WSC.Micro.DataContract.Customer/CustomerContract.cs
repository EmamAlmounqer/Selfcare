using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.Customer
{
    [Serializable]
    [DataContract]
    public class SaveVATDetailsResponse : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CustomerPromotionsResponse : ReturnResponse
    {
        [DataMember]
        public List<Promotion> Promotions { get; set; }
    }



    [Serializable]
    [DataContract]
    public class TerminatedAccountMSISDNResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string Status { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SaveCustomerProductResponse : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CustomerNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<string> Numbers { get; set; }

        public CustomerNumbersResponse() : base()
        {
            Numbers = new List<string>();
        }
    }

    [Serializable]
    [DataContract]
    public class Promotion
    {
        [DataMember]
        public string Category { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public int Priority { get; set; }

    }

    [Serializable]
    [DataContract]
    public enum NumberStatus
    {
        [EnumMember]
        Owned = 1,
        [EnumMember]
        Available = 2,
        [EnumMember]
        NotAvailable = 3
    }

}

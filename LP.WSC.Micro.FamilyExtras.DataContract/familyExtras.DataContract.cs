using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.FamilyExtras.DataContract
{
    [Serializable]
    [DataContract]
    public class FamilySelectionRequest
    {
        [DataMember]
        public FamilyExtra[] Extras { get; set; }
    }


    [Serializable]
    [DataContract]
    public class FamilySelectionResult : LP.WSC.Core.General.ReturnResponse
    {
        [DataMember]
        public List<FamilyExtra> Extras { get; set; }

    }


    [Serializable]
    [DataContract]
    public class FamilyPaymentResult : LP.WSC.Core.General.ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }


    [Serializable]
    [DataContract]
    public class FamilySummaryResult : LP.WSC.Core.General.ReturnResponse
    {
        [DataMember] public List<FamilyExtra> Extras { get; set; }
        [DataMember] public decimal TotalCost { get { return VATAmount + CostVATex; } set { } }
        [DataMember] public decimal VATAmount { get; set; }
        [DataMember] public decimal CostVATex { get; set; }

    }

    [Serializable]
    [DataContract]
    public class ListResult : LP.WSC.Core.General.ReturnResponse
    {
        [DataMember]
        public List<FamilyExtra> Extras { get; set; }
    }
    [Serializable]
    [DataContract]
    public class FamilyExtra
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public bool Ispaid { get; set; }
        [DataMember]
        public double DaysOfTrailLeft { get; set; }


    }

    [Serializable]
    [DataContract]
    public class booleanResult : LP.WSC.Core.General.ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.SimReplacement
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ReplacmentSimActivationResponse : ReturnResponse
    {
        [DataMember]
        public string smdp_url { get; set; }
    }

    [DataContract]
    [Serializable]
    public class SummaryResponse : ReturnResponse
    {
        [DataMember]
        public decimal Price { set; get; }

        [DataMember]
        public bool isPaid { get; set; }

    }


    [DataContract]
    [Serializable]
    public class Payment : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public string PAYPAL_REDIRECT_URL { get; set; }

        [DataMember]
        public string Note { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UserIdentity : ReturnResponse
    {
        [DataMember]
        public bool IsValid { get; set; }
        [DataMember]
        public string AbsherToken { get; set; }
    }

    public enum RechargServiceStatus
    {
        Initial = 1,
        Waitingpaymentconfirmation = 2,
        Confirmcharged = 3,
        Failed = 4,
        PaidNotCharged = 5,
    }

    public enum ereplacementOperation
    {
        SIM,
        eSIM
    }


}

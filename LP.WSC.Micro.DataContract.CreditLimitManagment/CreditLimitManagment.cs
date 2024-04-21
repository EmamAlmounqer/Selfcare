using LP.WSC.Core;
using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.CreditLimitManagment
{
    [Serializable]
    [DataContract]
    public class CreditLimitDetailsResult : ReturnResponse
    {
        [DataMember]
        public decimal DefaultCreditLimitAmount { get; set; }

        [DataMember]
        public decimal AdditionalPaidAmount { get; set; }

        [DataMember]
        public decimal AdditionalNonPaidAmount { get; set; }
        [DataMember]

        public decimal RemainingCreditLimit { get; set; }

        [DataMember]
        public decimal ConsumedCreditLimitAmount { get; set; }


    }



    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }



    [DataContract]
    [Serializable]
    public class PaymentOneTimeResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }
}


using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Carbon
{
   

        [Serializable]
        [DataContract]
        public class CarbonDetailsResponse : ReturnResponse
        {
            [DataMember]
            public decimal Cost { get; set; }
            [DataMember]
            public string Status { get; set; }
        }

        [Serializable]
        [DataContract]
        public class SetCarbonResponse : ReturnResponse
        {

        }

        [Serializable]
        [DataContract]
        public class DeleteCarbonResponse : ReturnResponse
        {

        }

    public enum eSurchargeTypes
    {
        [DataMember]
        Carbon = 1,
        [DataMember]
        VAT = 2,
    }
    [DataContract]
    public enum eSurchargeStatus
    {
        [DataMember]
        Active = 1,
        [DataMember]
        Disabled = 2,
        [DataMember]
        NotSet = 3,
    }
}


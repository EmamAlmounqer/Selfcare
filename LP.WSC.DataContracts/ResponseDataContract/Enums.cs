using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.DataContracts
{

    [Serializable]
    [DataContract]
    public enum SocialMediaType
    {
      [EnumMember]
        facebook = 1,
        [EnumMember]
        google = 2
    }

    [Serializable]
    [DataContract]
    public enum MonitoredProcesses
    {
        [EnumMember]
        resetPassword = 1,
        [EnumMember]
        changePassword = 2,
        [EnumMember]
        login =3
    }


    //[DataContract]
    //public enum eEventSubCategory
    //{

    //    [DataMember]
    //    Undefined,

    //    [DataMember]
    //    Outgoing,

    //    [DataMember]
    //    Forwarding,

    //    [DataMember]
    //    Received,

    //    [DataMember]
    //    Transferred,

    //    [DataMember]
    //    Incoming,
    //}

    //[DataContract]
    //public enum eEventType
    //{

    //    [DataMember]
    //    Undefined,

    //    [DataMember]
    //    All,

    //    [DataMember]
    //    Call,

    //    [DataMember]
    //    SMS,

    //    [DataMember]
    //    Data,

    //    [DataMember]
    //    Recharge,

    //    [DataMember]
    //    CreditTransfer,

    //    [DataMember]
    //    Adjustments,

    //    [DataMember]
    //    Events,

    //    [DataMember]
    //    CreditDecitCardRecharge,
    //}

}

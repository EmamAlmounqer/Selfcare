using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Tygo.V1
{

    [Serializable]
    [DataContract]
    public class AvailableNumbers
    {
        [DataMember]
        public string PhoneNumber { set; get; }
        [DataMember]
        public int VanityLevel { set; get; }

    }

    [Serializable]
    [DataContract]
    public class AvailableNumbersWithVanityLevel
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public int VanityLevel { set; get; }
    }

    [Serializable]
    [DataContract]
    public class AvailableNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<string> ListResult { set; get; }
        public AvailableNumbersResponse()
            : base()
        {
            ListResult = new List<string>();
        }
    }
    [Serializable]
    [DataContract]
    public class AvailableNumbersWithVanityLevelResponse : ReturnResponse
    {
        [DataMember]
        public List<AvailableNumbersWithVanityLevel> AvailableNumbers { set; get; }
        public AvailableNumbersWithVanityLevelResponse()
            : base()
        {
            AvailableNumbers = new List<AvailableNumbersWithVanityLevel>();
        }
    }



    [Serializable]
    [DataContract]
    public class ReserveNumberResponse : ReturnResponse
    {
        [DataMember]
        public string BookingCode { set; get; }

        [DataMember]
        public string ReservationDate { set; get; }

    }


    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

}

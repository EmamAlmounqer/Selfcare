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
        public string PhoneNumber { get; set; }
        [DataMember]
        public int VanityLevel { get; set; }

    }

    [Serializable]
    [DataContract]
    public class AvailableNumbersWithVanityLevel
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public int VanityLevel { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AvailableNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<string> ListResult { get; set; }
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
        public List<AvailableNumbersWithVanityLevel> AvailableNumbers { get; set; }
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
        public string BookingCode { get; set; }

        [DataMember]
        public string ReservationDate { get; set; }

    }


    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        
        [DataMember]
        public string Message { get; set; }
        
        [DataMember]
        public string MSISDN { get; set; }
    }

    #region Standard Response Models

    [Serializable]
    [DataContract]
    public class AvailableNumbersStandardResponse
    {
        [DataMember]
        public string number { get; set; }

        [DataMember]
        public VanityStandardResponse vanity { get; set; }
    }

    [Serializable]
    [DataContract]
    public class VanityStandardResponse
    {
        [DataMember]
        public int id { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ReserveNumberStandardResponse
    {
        [DataMember]
        public string identifier { get; set; }

        [DataMember]
        public string reservationId { get; set; }

        [DataMember]
        public string source { get; set; }

        [DataMember]
        public DateTime expiresAt { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UnreserveNumberStandardResponse
    {
        [DataMember]
        public bool isSuccess { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ExtendReservationStandardResponse
    {
        [DataMember]
        public bool isSuccess { get; set; }
    }

    #endregion

}

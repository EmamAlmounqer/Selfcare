using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.NBO.AvailableNumbers
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public class AvailableNumbers
    {
        [DataMember]
        public string phoneNumber { set; get; }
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
            AvailableNumbers = new List<NBO.AvailableNumbers.AvailableNumbersWithVanityLevel>();
        }
    }
}

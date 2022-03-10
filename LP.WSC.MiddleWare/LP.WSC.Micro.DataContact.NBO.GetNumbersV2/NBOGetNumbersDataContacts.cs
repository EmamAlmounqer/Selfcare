using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.NBO.GetNumbersV2
{
    [Serializable]
    [DataContract]
    public class AvailableNumbers
    {
        [DataMember]
        public string phoneNumber { set; get; }
        [DataMember]
        public string price { set; get; }
        [DataMember]
        public string DeliveryFees { set; get; }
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
    public class SearchNumbersWithVanityLevelResponse : ReturnResponse
    {
        [DataMember]
        public AvailableNumbersWithVanityLevel AvailableNumber { get; set; }
        [DataMember]
        public bool IsRecommendedNumber { get; set; }
        [DataMember]
        public List<AvailableNumbersWithVanityLevel> ListResult { set; get; }
        public SearchNumbersWithVanityLevelResponse()
            : base()
        {
            ListResult = new List<AvailableNumbersWithVanityLevel>();
            AvailableNumber = new AvailableNumbersWithVanityLevel ();
        }

    }
}

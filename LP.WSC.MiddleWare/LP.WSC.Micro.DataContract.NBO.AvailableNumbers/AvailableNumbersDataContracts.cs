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
}

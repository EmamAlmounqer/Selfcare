using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.MarketingAds
{
    [Serializable]
    [DataContract]
    public class GetStatusResponse : ReturnResponse
    {
        [DataMember]
        public bool AllowedExternalCall { set; get; }
        [DataMember]
        public bool AllowedInternalCall { set; get; }

    }

    [Serializable]
    [DataContract]
    public class PostStatusResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class StatusRequest
    {
        [DataMember]
        public string phoneNumber { set; get; }
        [DataMember]
        public bool allow { set; get; }
        [DataMember]
        public string consestType { set; get; }


    }



    [Serializable]
    [DataContract]
    public class ApitStatusRequest
    {
        [DataMember]
        public bool allow { get; set; }
        [DataMember]
        public string channel { get; set; }
        [DataMember]
        public string consestType { get; set; }
        [DataMember]
        public string phoneNumber { get; set; }
    }



    public class CallRegistryServicesList
    {
        public string consestType { get; set; }
        public bool allow { get; set; }
    }

    public class Root
    {
        public List<CallRegistryServicesList> callRegistryServicesList { get; set; }
    }
}

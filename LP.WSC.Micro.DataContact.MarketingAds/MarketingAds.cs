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
        public bool external_call { set; get; }
        [DataMember]
        public bool internal_call { set; get; }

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
        public bool consestType { set; get; }


    }


}

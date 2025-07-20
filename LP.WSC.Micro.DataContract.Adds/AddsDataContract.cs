using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Ads
{
    [Serializable]
    [DataContract]
    public class DismissAdSResponse : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class GetAdSResponse : ReturnResponse
    {
        //[DataMember]
        //public List<Ads> ads { set; get; }
        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetAdS
    {
        //[DataMember]
        //public List<Ads> ads { set; get; }
        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }

        [DataMember]
        public string DTO { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Ads
    {

        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }


    }


    [Serializable]
    [DataContract]
    public class GetListOfAdSResponse : ReturnResponse
    {
      
        [DataMember]
        public List<GetAdS> ListOfAds { set; get; }

    }


    [DataContract]
    [Serializable]
    public class GetTWTBannerRequest
    {
        public string msisdn { get; set; }
        public string transactionID { get; set; }
        public string transactionTimestamp { get; set; }
        public string language { get; set; }

    }
}

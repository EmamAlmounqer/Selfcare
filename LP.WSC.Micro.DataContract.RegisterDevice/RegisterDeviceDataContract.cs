using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;


namespace LP.WSC.Micro.DataContract.RegisterDevice
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UserDevice : ReturnResponse
    {
        [DataMember]
        public string DeviceID { set; get; }
        [DataMember]
        public string Token { set; get; }
        [DataMember]
        public string Email { set; get; }
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string ChannelID { set; get; }
        [DataMember]
        public List<Channel> ChannelPermissions { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Channel 
    {
        [DataMember]
        public int ChannelID { set; get; }
        [DataMember]
        public string ChannelName { set; get; }

    }


    [Serializable]
    [DataContract]
    public enum ParamID
    {
        [EnumMember]
        DeviceID = 1,
        [EnumMember]
        Token = 2,
        [EnumMember]
        Email = 3,
        [EnumMember]
        MSISDN = 4


    }

    [Serializable]
    [DataContract]
    public enum TypeIDs
    {
        [EnumMember]
        Push = 1,
        [EnumMember]
        Inbox = 2,
        [EnumMember]
        Email = 3,
        [EnumMember]
        SMS = 4,

    }

    [Serializable]
    [DataContract]
    public class DeviceDetails
    {
        
        [DataMember]
        public string adid { get; set; }
        [DataMember]
        public string IDFA { get; set; }
        [DataMember]
        public string IDFV { get; set; }
        [DataMember]
        public string gps_adid { get; set; }
        [DataMember]
        public string android_id { get; set; }
    }


    [Serializable]
    [DataContract]
    public class DeviceDetailsV2
    {

        [DataMember]
        public string adid { get; set; }
        [DataMember]
        public string IDFA { get; set; }
        [DataMember]
        public string IDFV { get; set; }
        [DataMember]
        public string gps_adid { get; set; }
        [DataMember]
        public string android_id { get; set; }
        [DataMember]
        public bool tracking_consent { get; set; }

        [DataMember]
        public string adjust_data { get; set; }

        [DataMember]
        public string app_version { get; set; }


    }


}

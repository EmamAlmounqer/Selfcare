using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Notification
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }

    [DataContract]
    public class NotificationParam
    {
        [DataMember]
        public NotificationParamdata NotificationParamdata { get; set; }
    }

    [DataContract]
    public class NotificationParamdata
    {

        public NotificationParamdata()
        {
            notificationParams = new List<NotificationParameter>();
            userIdentifier = new UserIdentifier();

        }

        [DataMember]
        public string uniqueSystemRegId { get; set; }
        [DataMember]
        public string eventID { get; set; }
        [DataMember]
        public string sendAfter { get; set; }
        [DataMember]
        public string lang { get; set; }
        [DataMember]
        public string OneTime { get; set; }
        [DataMember]
        public string ModuleName { get; set; }
        [DataMember]
        public string uniqueDeviceId { get; set; }
        [DataMember]
        public List<NotificationParameter> notificationParams { get; set; }
        [DataMember]
        public UserIdentifier userIdentifier { get; set; }
    }
    [DataContract]
    public class UserIdentifier
    {
        [DataMember]
        public string identifier { get; set; }
        [DataMember]
        public UserIdentifierType identifierType { get; set; }

    }
    [DataContract]
    public enum UserIdentifierType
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
    [DataContract]
    public class NotificationParameter
    {
        public NotificationParameter()
        {
            Value = new List<string>();
        }

        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public List<string> Value { get; set; }
    }

    public class ModelEvent
    {
        public int ID { get; set; }

        public string EventName { get; set; }

        public List<ModelMessageParam> MessageParams { get; set; }
    }
    public class ModelMessageParam
    {
        public int ID { get; set; }

        public string Name { get; set; }
    }


}

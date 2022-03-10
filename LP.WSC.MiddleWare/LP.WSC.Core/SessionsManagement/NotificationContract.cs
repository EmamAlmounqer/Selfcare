using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.NotificationContract
{


    [DataContract]
    public class PostEventData
    {
        public PostEventData()
        {
            EventParam = new List<EventParam>();
        }
        [DataMember]
        public List<EventParam> EventParam { get; set; }
    }

    public class EventParam
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Value { get; set; }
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.InAppChat
{
    [Serializable]
    [DataContract]
    public class InAppChatData
    {
        [DataMember]
        public string chatSessionId { get; set; }
        [DataMember]
        public string userID { get; set; }
        [DataMember]
        public int msgIndex { get; set; }
        [DataMember]
        public DateTime nextRefreshTimestamp { get; set; }
        [DataMember]
        public string email { get; set; }
        [DataMember]
        public string secureKey { get; set; }
        [DataMember]
        public string alias { get; set; } 

    }

    [Serializable]
    [DataContract]
    public class RequestChatResponse : ReturnResponse
    {
        [DataMember]
        public int statusCode { get; set; }
        [DataMember]
        public string alias { get; set; }
        [DataMember]
        public string userId { get; set; }
        [DataMember]
        public string secureKey { get; set; }
        [DataMember]
        public List<Message> messages { get; set; }
        [DataMember]
        public string chatId { get; set; }
        [DataMember]
        public bool chatEnded { get; set; }
        [DataMember]
        public int nextPosition { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Message
    {
        [DataMember]
        public From from { get; set; }
        [DataMember]
        public int index { get; set; }
        [DataMember]
        public string type { get; set; }
        [DataMember]
        public long utcTime { get; set; }
        [DataMember]
        public string text { get; set; }
    }

    [Serializable]
    [DataContract]
    public class From
    {
        [DataMember]
        public string nickname { get; set; }
        [DataMember]
        public int participantId { get; set; }
        [DataMember]
        public string type { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RefreshChatResponse : ReturnResponse
    {
        [DataMember]
        public List<Message> messages { get; set; }
        [DataMember]
        public bool chatEnded { get; set; }
        [DataMember]
        public int statusCode { get; set; }
        [DataMember]
        public string alias { get; set; }
        [DataMember]
        public string securekey { get; set; }
        [DataMember]
        public string userId { get; set; }
        [DataMember]
        public string tenantName { get; set; }
        [DataMember]
        public int nextPosition { get; set; }
        [DataMember]
        public string chatId { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DisconnectResponse: ReturnResponse
    {
        [DataMember]
        public List<Message> messages{ get; set; }
        [DataMember]
        public bool? chatEnded { get; set; }
        [DataMember]
        public int statusCode { get; set; }
        [DataMember]
        public string alias { get; set; }
        [DataMember]
        public string secureKey { get; set; }
        [DataMember]
        public string userId { get; set; }
    }

    public enum TranscriptPosition
    {
        noMessages = 0,
        allMessage=1,
        allMessagesStartingFrom2ndMessage=2
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using Newtonsoft.Json;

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
    public class RequestAgentAvailabilityResponse : ReturnResponse
    {
        [DataMember]
        public int time { get; set; }
        [DataMember]
        public int wt { get; set; }
        [DataMember]
        public int calls { get; set; }
        [DataMember]
        public int wcalls { get; set; }
        [DataMember]
        public int pos { get; set; }
        [DataMember]
        public int wpos { get; set; }
        [DataMember]
        public decimal aqt { get; set; }
        [DataMember]
        public decimal ewt { get; set; }
        [DataMember]
        public int hit { get; set; }


        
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
    public class UserData
    {
        [DataMember]
        [JsonProperty("file-Id")]
        public string fileId { get; set; }
        [DataMember]
        public long msisdn { get; set; }
        [DataMember]
        public string screen { get; set; }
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
        public string secureKey { get; set; }
        [DataMember]
        public string userId { get; set; }
        [DataMember]
        public string tenantName { get; set; }
        [DataMember]
        public int nextPosition { get; set; }
        [DataMember]
        public string chatId { get; set; }
        [DataMember]
        public UserData userData { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DisconnectResponse : ReturnResponse
    {
        [DataMember]
        public List<Message> messages { get; set; }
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

    [Serializable]
    [DataContract]
    public class State
    {
        [DataMember]
        public string Objects { get; set; }
        [DataMember]
        public string Category { get; set; }

        [DataMember]
        public string MainMask { get; set; }
        [DataMember]
        public string Subject { get; set; }

    }

    public enum TranscriptPosition
    {
        noMessages = 0,
        allMessage = 1,
        allMessagesStartingFrom2ndMessage = 2
    }

}

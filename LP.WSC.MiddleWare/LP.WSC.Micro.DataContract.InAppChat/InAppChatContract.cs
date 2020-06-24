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
        public string ChatSessionId { get; set; }
        [DataMember]
        public string UserID { get; set; }
        [DataMember]
        public int MsgIndex { get; set; }
        [DataMember]
        public int TranscriptPostion { get; set; }
        [DataMember]
        public DateTime NextRefreshTimestamp { get; set; }
        [DataMember]
        public int RegId { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string SecureKey { get; set; }
        [DataMember]
        public string Alias { get; set; } 
        [DataMember]
        public bool ChatEnded { get; set; }

    }

    [Serializable]
    [DataContract]
    public class RequestChatResponse : ReturnResponse
    {
        [DataMember]
        public int StatusCode { get; set; }
        [DataMember]
        public string Alias { get; set; }
        [DataMember]
        public string UserId { get; set; }
        [DataMember]
        public string SecureKey { get; set; }
        [DataMember]
        public List<Message> Messages { get; set; }
        [DataMember]
        public string chatId { get; set; }
        [DataMember]
        public bool ChatEnded { get; set; }
        [DataMember]
        public int NextPosition { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Message
    {
        [DataMember]
        public From From { get; set; }
        [DataMember]
        public int Index { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string UtcTime { get; set; }
    }

    [Serializable]
    [DataContract]
    public class From
    {
        [DataMember]
        public string Nickname { get; set; }
        [DataMember]
        public int ParticipantId { get; set; }
        [DataMember]
        public string Type { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RefreshChatResponse : ReturnResponse
    {
        [DataMember]
        public List<Message> Messages { get; set; }
        [DataMember]
        public bool ChatEnded { get; set; }
        [DataMember]
        public int StatusCode { get; set; }
        [DataMember]
        public string Alias { get; set; }
        [DataMember]
        public string Securekey { get; set; }
        [DataMember]
        public string userId { get; set; }
        [DataMember]
        public string TenantName { get; set; }
        [DataMember]
        public int NextPosition { get; set; }
        [DataMember]
        public string ChatId { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DisconnectResponse: ReturnResponse
    {
        [DataMember]
        public List<Message> Messages{ get; set; }
        [DataMember]
        public bool? ChatEnded { get; set; }
        [DataMember]
        public int StatusCode { get; set; }
        [DataMember]
        public string Alias { get; set; }
        [DataMember]
        public string SecureKey { get; set; }
        [DataMember]
        public string UserId { get; set; }
    }

    public enum TranscriptPosition
    {
        noMessages = 0,
        allMessage=1,
        allMessagesStartingFrom2ndMessage=2
    }

}

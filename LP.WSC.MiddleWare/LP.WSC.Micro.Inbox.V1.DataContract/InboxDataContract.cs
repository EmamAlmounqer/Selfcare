using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.Inbox.DataContract
{

    [Serializable]
    [DataContract]
    public class MessagesSummaryResponse : ReturnResponse
    {
        [DataMember]
        public int unread { get; set; }
        
        [DataMember]
        public List<Message> Messages { get; set; }

    }

    [Serializable]
    [DataContract]
    public class MessagesDetailsResponse : ReturnResponse
    {
        [DataMember]
        public string MessagesHTML { get; set; }

    }

    public class deleteMessagesResponse : ReturnResponse
    {

    }
   
    public class Message
    {
        [DataMember]
        public int  messageId { get; set; }

        [DataMember]
        public string Title { get; set; }

        [DataMember]
        public DateTime Date { get; set; }

        [DataMember]
        public string Summary { get; set; }

        [DataMember]
        public bool isRead { get; set; }

    }
    [Serializable]
    [DataContract]
    public class MessagesStatusCountResponse : ReturnResponse
    {
        [DataMember]
        public List<MessagesStatusCount> StatusCount { get; set; }
    }
    [Serializable]
    [DataContract]
    public class MessagesStatusCount
    {
        [DataMember]
        public int Count { get; set; }
        [DataMember]
        public int StatusId { get; set; }
        [DataMember]
        public string StatusName { get; set; }

    }
    [Serializable]
    [DataContract]
    public class MessageDetails : ReturnResponse
    {
        [DataMember]
        public int MessageID { set; get; }
        [DataMember]
        public string Title { set; get; }
        [DataMember]
        public string Description { set; get; }
        [DataMember]
        public int StatusId { get; set; }
        [DataMember]
        public string StatusName { get; set; }
        [DataMember]
        public string Date { set; get; }
        [DataMember]
        public string Body { set; get; }
        [DataMember]
        public string Image { set; get; }
        [DataMember]
        public bool IsPopup { set; get; }

    }
    public enum InboxMessagesStatus
    {
        All=1,
        Read=2,
        Seen=3,
        Unseen=4
    }
    public enum InboxMessagesAction
    {
        MarkAsRead,
        Delete,
        Seen,
        MarkAllAsRead,
        DeleteAll
    }
}

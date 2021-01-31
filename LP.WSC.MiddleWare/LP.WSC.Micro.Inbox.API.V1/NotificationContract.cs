using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationContract
    {

        public class UpdateCustomerPreferencesRequest
        {

            public List<string> DeviceId { get; set; }
            public List<string> AndroidToken { get; set; }
            public List<string> IOSToken { get; set; }
            public List<string> MSISDN { get; set; }
            public string Email { get; set; }
            public bool PushIsEnable { get; set; }
            public bool InAppIsEnable { get; set; }
            public bool SMSIsEnable { get; set; }
            public bool EmailIsEnable { get; set; }
            public string OperationType { get; set; }
            public string ExternalMSISDN { get; set; }
        }

        public class UpdateCustomerPreferencesResponse
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }
    }

    #region InboxClasses

    public enum InboxMessagesStatus
    {
        All,
        Read,
        Seen,
        Unseen
    }
    public enum InboxMessagesAction
    {
        MarkAsRead,
        Delete,
        Seen
    }
    [DataContract]
    public class InboxMessagesCategory
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string category { get; set; }
    }
    [DataContract]
    public class InboxMessagesCount
    {
        [DataMember]
        public List<MessagesStatusCount> StatusCount { get; set; }
    }
    [DataContract]
    public class MessagesStatusCount
    {
        [DataMember]
        public int count { get; set; }
        [DataMember]
        public int statusId { get; set; }
        [DataMember]
        public string Strstatus { get; set; }
    }
    [DataContract]
    public class InboxMessagesList
    {
        [DataMember]
        public List<InboxMessage> messages { get; set; }
        [DataMember]
        public string categoryName { get; set; }
        [DataMember]
        public int categoryId { get; set; }

    }
    [DataContract]
    public class InboxMessage
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string title_en { get; set; }
        [DataMember]
        public string title_ar { get; set; }
        [DataMember]
        public string image_en { get; set; }
        [DataMember]
        public string image_ar { get; set; }
        [DataMember]
        public string message_Body_en { get; set; }
        [DataMember]
        public string message_Body_ar { get; set; }
        [DataMember]
        public string description_ar { get; set; }
        [DataMember]
        public string description_en { get; set; }
        [DataMember]
        public string Strstatus { get; set; }
        [DataMember]
        public int statusId { get; set; }
        [DataMember]
        public DateTime? update_Date { get; set; }
        [DataMember]
        public DateTime? sent_Date { get; set; }
        [DataMember]
        public bool? is_popup { get; set; }
        [DataMember]
        public string categoryName { get; set; }
        [DataMember]
        public int categoryId { get; set; }
       
    }

    #endregion InboxClasses


    public class UserTagResponse
    {
        public int tagID { get; set; }
        public string attribute { get; set; }
        public bool isEnabled { get; set; }
    }


    public class BaseNEResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }


    public class ManageUserTagsResponse
    {
        public string EventSource { get; set; }
        public int TagID { get; set; }
        public string Attribute { get; set; }
        public bool Enable { get; set; }
        public bool WaitResponse { get; set; }
    }

public enum eUserTagsAttribute
    {
        DO_NOT_SEND_NOTIFICATION=1,

    }






}


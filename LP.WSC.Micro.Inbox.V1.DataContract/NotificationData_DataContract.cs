using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.Inbox.V1.DataContract
{
    [Serializable]
    [DataContract]
    public class NotificationData : ReturnResponse
    {
        [DataMember]
        public List<Message> Messages { get; set; }
        [DataMember]
        public string categoryName { get; set; }

        [DataMember]
        public int categoryId { get; set; }
  

    }
    [Serializable]
    [DataContract]
    public class Message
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
        public DateTime update_Date { get; set; }

        [DataMember]
        public string sent_Date { get; set; }

        [DataMember]
        public bool is_popup { get; set; }

        [DataMember]
        public string categoryName { get; set; }

        [DataMember]
        public int categoryId { get; set; }

    }
}

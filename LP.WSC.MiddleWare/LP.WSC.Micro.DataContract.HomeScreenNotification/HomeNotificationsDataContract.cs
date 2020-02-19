using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.HomeNotifications
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class HomeNotificationsList : ReturnResponse
    {
        [DataMember]
        public List<HomeNotification> HomeNotifications { set; get; }
    }

    [Serializable]
    [DataContract]
    public class HomeNotification
    {
        [DataMember]
        public int NotificationID { set; get; }
        [DataMember]
        public int Priority { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Title { set; get; }
        [DataMember]
        public string SubTitle { set; get; }
        [DataMember]
        public string OtherText { set; get; }
        [DataMember]
        public string IconDownloadLink { set; get; }
        [DataMember]
        public Boolean IsDismissible { set; get; }
        [DataMember]
        public string StartDate { set; get; }
        [DataMember]
        public List<HomeNotificationButtons> Buttons { set; get; }
        
    }

    [Serializable]
    [DataContract]
    public class PresentationType
    {
        [DataMember]
        public string Category { set; get; }
        [DataMember]
        public string TemplateID { set; get; }
    }


    [Serializable]
    [DataContract]
    public class HomeNotificationButtons
    {
        [DataMember]
        public string Text { set; get; }
        [DataMember]
        public string Action { set; get; }
        [DataMember]
        public string Screen { set; get; }
        [DataMember]
        public Dictionary<string, string> ActionParams { set; get; }

    }


    public class HomeNotificationRequest
    {
        [DataMember]
        public string Email { set; get; }
        [DataMember]
        public DateTime StartDate { set; get; }
        [DataMember]
        public TimeSpan validity { set; get; }
        [DataMember]
        public int HSNotificationID { set; get; }
        [DataMember]
        public int Priority { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Title { set; get; }
        [DataMember]
        public string SubTitle { set; get; }
        [DataMember]
        public string OtherText { set; get; }
        [DataMember]
        public string IconDownloadLink { set; get; }
        [DataMember]
        public bool IsDismissible { set; get; }
        [DataMember]
        public string Title_AR { set; get; }
        [DataMember]
        public string SubTitle_AR { set; get; }
        [DataMember]
        public string OtherText_AR { set; get; }
        [DataMember]
        public List<HomeNotificationButtons> Buttons { set; get; }

       
    }

    [Serializable]
    [DataContract]
    public enum eHSNModificationAction
    {
        [EnumMember]
        Cancel = 1,

    }
}

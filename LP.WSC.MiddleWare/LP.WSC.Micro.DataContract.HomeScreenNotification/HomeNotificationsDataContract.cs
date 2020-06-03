using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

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
    public class GetHomeNotificationsList : ReturnResponse
    {
        [DataMember]
        public List<GetHomeNotification> HomeNotifications { set; get; }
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
    public class GetHomeNotification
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
        public List<GetHomeNotificationButtons> Buttons { set; get; }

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
        public string ActionParams { set; get; }

        [DataMember]
        public List<_ActionParamsMap> ActionParamsMap { set; get; }


    }

    [Serializable]
    [DataContract]
    public class GetHomeNotificationButtons
    {
        [DataMember]
        public string Text { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public string Screen { set; get; }

        [DataMember]
        public string ActionParams { set; get; }

        [DataMember]
        public List<Dictionary<string,string>> ActionParamsMap { set; get; }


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
    public class _ActionParamsMap
    {
        public string Key { set; get; }
        public string value { set; get; }
    }
}
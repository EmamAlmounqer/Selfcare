using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AdminTool.Models
{
    public class UserTable
    {
        public int ID { set; get; }
        public string Email { set; get; }
        public string Order { set; get; }
        public string Position { set; get; }
    }

    public class SocialshareType
    {
        public int ID { set; get; }
        public string Name { set; get; }
        public string Weight { set; get; }
    }

    public class settingsObj
    {
        public string IsEnableQueuing { set; get; }
        public string QueueStartFrom { set; get; }
        public string CountOfHave { set; get; }
    }

    public class StarterPlanResponse
    {
        public int  ID { set; get; }
        public string PlanName { set; get; }
        public string PlanType { set; get; }
        public string Value { set; get; }
        public string Validity { set; get; }
        public string Unit { set; get; }
        public float Price { set; get; }
    }



    public enum settings
    {
        FacebookSharingWeight = 1,
        GoogleSharingWeight = 2,
        QueueStartFrom = 3,
        CountOfHaveTopPositionInQueue = 4,
        ResetQueuePositionWhenCancelReservationAllBookedNumbers = 5,
        IsEnableQueuing = 6,
        InstagramSharingWeight = 7,
        TwitterSharingWeight = 8,
        WhatsAppSharingWeight = 9,
        ViberSharingWeight = 10,
        EmailSharingWeight = 11,
        SMSSharingWeight = 12,
        FacebookMessengerSharingWeight = 13,
        SnapChatSharingWeight = 14
    }
    public enum settingsCategory
    {
        QueuingSettings = 1,
        QueuingSocialSharing = 2
    }

}
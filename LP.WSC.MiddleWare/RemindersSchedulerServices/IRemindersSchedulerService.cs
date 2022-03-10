using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace RemindersSchedulerServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IRemindersSchedulerService" in both code and config file together.
    [ServiceContract]
    public interface IRemindersSchedulerService
    {
        [OperationContract]
        bool AddSMSTransaction(int bookedNumber_Id, string toMSISDN, DateTime creationDate, int SMS_Template_Id, DateTime expiryDate, DateTime numberBookingExpiryDate);

        [OperationContract]
        bool AddEmailTransaction(int bookedNumber_Id, string toName, string toEmail, DateTime creationDate, int Email_Template_Id, DateTime expiryDate, DateTime numberBookingExpiryDate);

        [OperationContract]
        Templates GetTemplateID(int expiryDays, int VanityLevelID ,string Lang);

        [OperationContract]
        int? GetDaysOfVanity(int expiryDays, int VanityLevelID , string Lang);
    }
}

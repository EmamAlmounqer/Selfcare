using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WCF.Validation.Engine;


namespace LP.WSC.DataContracts.ServicesContracts
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "INumberBookingService" in both code and config file together.
    [ServiceContract]
    public interface ICustomerDetails : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateUserProfilePromotion(bool IsEmail , bool IsSMS);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        UserProfileData GetUserProfileData();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        UserAcountData GetUserBalance();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        UserAcountDataForPostPaid GetUserBalancePostPaid();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateUserProfile(string userProfileAltPhone, string email);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateUserProfilrAirtimeTransferPassword(string userPreferenceOldPassword, string userPreferenceNewPassword);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult ActivateDeactivateRoaming();



        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateUserProfilePassword(string oldPassword, string newPassword);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateUserProfileSmsSpokenLang(string SMSLang, string spokenLan);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateReceiveNotificationsMethod(bool IsSMS, bool IsEmail);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateMissedCallNotificationStatus(bool IsOn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdatePostCallBalance(bool IsOn, bool OnLowbalance);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UpdateDirectoryListing(bool IsOn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
         SubscriptionActivationStatusResponse GetSubscriptionActivationStatus();
     
    

    }
}

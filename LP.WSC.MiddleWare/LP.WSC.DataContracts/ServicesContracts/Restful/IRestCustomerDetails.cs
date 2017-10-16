using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IRestCustomerDetails : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "UpdateUserProfilePromotion?IsEmail={IsEmail}&IsSMS={IsSMS}")]
        booleanResult UpdateUserProfilePromotion(bool IsEmail, bool IsSMS);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ActivateDeactivateRoaming")]
        booleanResult ActivateDeactivateRoaming();



        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "AddTicket?PhoneNo={PhoneNo}&Summary={Summary}&Description={Description}&Group_ID={Group_ID}&Priorty={Priorty}&Status={Status}&TicketType={TicketType}&TicketCategory={TicketCategory}&SubTicketCategory={SubTicketCategory}&Attachment={Attachment}&ContactPhone={ContactPhone}&PendingFor={PendingFor}&UserName={UserName}&Password={Password}")]
        booleanResult AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password);




        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "GetUserProfileData")]
        UserProfileData GetUserProfileData();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "GetUserBalance")]
        UserAcountData GetUserBalance();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "GetUserBalancePostPaid")]
        UserAcountDataForPostPaid GetUserBalancePostPaid();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "UpdateUserProfile?userProfileAltPhone={userProfileAltPhone}&email={email}")]
        booleanResult UpdateUserProfile(string userProfileAltPhone, string email);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "UpdateUserProfilrAirtimeTransferPassword?userPreferenceOldPassword={userPreferenceOldPassword}&userPreferenceNewPassword={userPreferenceNewPassword}")]
        booleanResult UpdateUserProfilrAirtimeTransferPassword(string userPreferenceOldPassword, string userPreferenceNewPassword);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdateUserProfilePassword?oldPassword={oldPassword}&newPassword={newPassword}")]
        booleanResult UpdateUserProfilePassword(string oldPassword, string newPassword);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdateUserProfileSmsSpokenLang?SMSLang={SMSLang}&spokenLan={spokenLan}")]
        booleanResult UpdateUserProfileSmsSpokenLang(string SMSLang, string spokenLan);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdateReceiveNotificationsMethod?IsSMS={IsSMS}&IsEmail={IsEmail}")]
        booleanResult UpdateReceiveNotificationsMethod(bool IsSMS, bool IsEmail);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdateMissedCallNotificationStatus?IsOn={IsOn}")]
        booleanResult UpdateMissedCallNotificationStatus(bool IsOn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdatePostcallbalance?IsOn={IsOn}&OnLowbalance={OnLowbalance}")]
        booleanResult UpdatePostCallBalance(bool IsOn, bool OnLowbalance);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "UpdateDirectoryListing?IsOn={IsOn}")]
        booleanResult UpdateDirectoryListing(bool IsOn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
                         UriTemplate = "GetSubscriptionActivationStatus")]
        SubscriptionActivationStatusResponse GetSubscriptionActivationStatus();





    }
}

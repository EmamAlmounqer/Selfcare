using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using LP.WSC.DataContracts;
using System.ServiceModel.Activation;

namespace SCAPI.Rest
{
    
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class CustomerDetailAPI : LP.WSC.DataContracts.ServicesContracts.Restful.IRestCustomerDetails
    {
        private Service<LP.WSC.DataContracts.ServicesContracts.ICustomerDetails> service;
        public CustomerDetailAPI()
        {
            service = new Service<LP.WSC.DataContracts.ServicesContracts.ICustomerDetails>();
        }

        public UserProfileData GetUserProfileData()
        {
            UserProfileData returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserProfileData();
            });

            return returnData;
        }

        public UserAcountData GetUserBalance()
        {
            UserAcountData returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserBalance();
            });

            return returnData;
        }

        public UserAcountDataForPostPaid GetUserBalancePostPaid()
        {
            UserAcountDataForPostPaid returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserBalancePostPaid();
            });

            return returnData;
        }

        public booleanResult ActivateDeactivateRoaming()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ActivateDeactivateRoaming();
            });

            return returnData;
        }

        public booleanResult UpdateUserProfile(string userProfileAltPhone, string email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateUserProfile(userProfileAltPhone, email);
            });

            return returnData;
        }

        public booleanResult AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.AddTicket(PhoneNo, Summary, Description, Group_ID, Priorty, Status, TicketType, TicketCategory, SubTicketCategory, Attachment, ContactPhone, PendingFor, UserName, Password);
            });

            return returnData;
        }


        public booleanResult UpdateUserProfilrAirtimeTransferPassword(string userPreferenceOldPassword, string userPreferenceNewPassword)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateUserProfilrAirtimeTransferPassword(userPreferenceOldPassword, userPreferenceNewPassword);
            });

            return returnData;
        }

        public booleanResult UpdateUserProfilePassword(string oldPassword, string newPassword)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateUserProfilePassword(oldPassword, newPassword);
            });

            return returnData;
        }

        public booleanResult UpdateUserProfileSmsSpokenLang(string SMSLang, string spokenLan)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateUserProfileSmsSpokenLang(SMSLang, spokenLan);
            });

            return returnData;
        }

        public booleanResult UpdateUserProfilePromotion(bool IsEmail, bool IsSMS)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateUserProfilePromotion(IsEmail, IsSMS);
            });

            return returnData;

        }

        public booleanResult UpdateReceiveNotificationsMethod(bool IsSMS, bool IsEmail)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateReceiveNotificationsMethod(IsSMS, IsEmail);
            });

            return returnData;
        }

        public booleanResult UpdateMissedCallNotificationStatus(bool IsOn)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateMissedCallNotificationStatus(IsOn);
            });

            return returnData;
        }

        public booleanResult UpdatePostCallBalance(bool IsOn, bool OnLowbalance)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdatePostCallBalance(IsOn, OnLowbalance);
            });

            return returnData;
        }

        public booleanResult UpdateDirectoryListing(bool IsOn)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateDirectoryListing(IsOn);
            });

            return returnData;
        }

        public SubscriptionActivationStatusResponse GetSubscriptionActivationStatus()
        {
            SubscriptionActivationStatusResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSubscriptionActivationStatus();
            });

            return returnData;
        }

  


        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }


      
    }
}

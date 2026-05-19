using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace LP.WSC.Micro.DataContact.ExternalApis
{
    [ServiceContract]
    public interface ISCSupportService
    {
        [OperationContract]
        booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction);

        [OperationContract]
        GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails);

        [OperationContract]
        GetPromoCodeResponse GetPromoCodeByID(int id);

        [OperationContract]
        booleanResult EditPromoCode(PromoCodeEditModel promoCode);

        [OperationContract]
        SavePromoCodesResponse SavePromoCodes(List<PromoCodeEditModel> promoCodesList);

        [OperationContract]
        SearchPromoCodesResponse SearchPromoCodes(List<Tuple<int?, string>> plugins, int? numberOfUses, DateTime? fromExpiryDate, DateTime? toExpiryDate, string code = "", int pageSize = 0, int pageIndex = 0, string sortBy = "", bool getActualNumberOfUses = true);

        [OperationContract]
        booleanResult ChangeEmail(string OldEmail, string NewEmail);

        [OperationContract]
        booleanResult TerminationAccount(string email, string terminationReason = "");

        [OperationContract]
        CustomerDetailsResponse GetCustomerDetails(string Email);

        [OperationContract]
        TerminationAccounts TerminationAccounts(List<AccountDetails> accounts);

        /// <summary>
        /// Get registration info
        /// If registration is not exist - register
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Registered customer info</returns>
        [OperationContract(Name = "GetRegistrationInfo")]
        GetRegistrationInfoResponse GetRegistrationInfo(string email);

        /// <summary>
        /// Get number info
        /// </summary>
        /// <param name="msisdn">Phone number</param>
        /// <returns>Phone number info</returns>
        [OperationContract(Name = "GetNumberInfo")]
        GetNumberInfoResponse GetNumberInfo(string msisdn);

        /// <summary>
        /// Reserve special number for customer
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="msisdn">Phone number</param>
        /// <param name="vanityLevel">Vanity level</param>
        /// <returns>Reservation response</returns>
        [OperationContract(Name = "ReserveNumber")]
        ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel);

        [OperationContract]
        booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays);

        [OperationContract]
        booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays);

        [OperationContract]
        booleanResult CancelInitialReservation(string MSISDN, string Email);

        [OperationContract]
        BookedNumberResponseV2 GetAllUserBookedNumbers(string Email);

        [OperationContract]
        BookedNumberResponseV2 GetUserBookedNumbersV2(string Email);

        [OperationContract]
        GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN);

        [OperationContract]
        booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate);

        [OperationContract]
        CustomerScheduledActionResponse GetCustomerScheduledActions(string email);

        [OperationContract]
        booleanResult CancelCommitedNumber(string MSISDN);

        [OperationContract]
        void OnbordingRefund(string email);

        [OperationContract]
        GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email);

        [OperationContract]
        booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key);

        [OperationContract]
        DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId);

        [OperationContract]
        DevicePropertiesResponse GetDevicePropertyByEmail(string Email);

        [OperationContract]
        CustomerDetailsAllStatusResponse GetCustomerDetailsAllStatus(string Email);

        [OperationContract]
        GetEligibilityDetails GetEligibilityDetails(string Email, DateTime FromDate, DateTime ToDate);

        [OperationContract]
        PaymentTransactionsLogs GetPaymentTransactions(string FromDate, string ToDate, string MSISDN);

        [OperationContract]
        booleanResult AddOfferDetails(int PromotionId, string PluginCode, string OfferType, string GroupName, string PreRequisite, bool IsAdvertising, string NavigationKey);


        [OperationContract]
        booleanResult DeleteOfferDetails(int PromotionId);

        [OperationContract]
        GetOffersDetailsResponse GetOffersDetails();

        [OperationContract]
        booleanResult BlockSIM(string MSISDN, bool block);

        [OperationContract]
        UpdateUserIdentityResponse UpdateUserIdentity(UserIdentitys UserIdentity);

        [OperationContract]
        DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorForSupportTool(string screenName, string operationType, List<@params> Param);
        [OperationContract]
        VanityDetailListResponse GetVanityDetails();
        [OperationContract]
        DenominationsResponse GetDenominations(string brand);

        [OperationContract]
        booleanResult CancelOnboarding(string Email, string MSISDN);
       
    }
}
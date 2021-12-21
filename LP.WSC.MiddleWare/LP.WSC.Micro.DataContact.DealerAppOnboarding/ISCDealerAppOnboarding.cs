using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.DealerAppOnboarding
{
    [ServiceContract]
    public interface ISCDealerAppOnboarding
    {
        [OperationContract]
        OnboardingDetailsResponse GetOnboardingDetails(string Email);

        [OperationContract]
        CustomerDetailsResponse GetCustomerDetails(string Email);

        [OperationContract]
        SavedPlanResponse GetSavedPlan(string MSISDN);

        [OperationContract]
        BookedNumberResponseV2 GetUserBookedNumbersV2(string Email);

        [OperationContract]
        RandomNumberResponse GetRandomNumber(string email);

        [OperationContract]
        ReservationResponse NumberReservation(string email,string MSISDN);

        [OperationContract]
        VanityDetailsResponse VanityDetails(string email);

        [OperationContract]
        booleanResult CommitReservation(string Email, string MSISDN);

        [OperationContract]
        booleanResult CancelReservation(string Email, string MSISDN);

        [OperationContract]
        booleanResult SaveSelectedPlan(string Email,string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode);

        [OperationContract]
        booleanResult MNPSubmitFormAndVerify(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP);

        [OperationContract(Name = "RegisterWithContact")]
        RegisterResponse Register(string email, string contactNumber, string ProductCode);

        [OperationContract(Name = "Payment")]
        booleanResult Payment(string email, int transactionID);


        // <summary>
        // old Code
        // </summary>

        //[OperationContract]
        //booleanResult CheckExistingEmail(string email);
        //[OperationContract]
        //UpdateEmailRequestResponse UpdateEmailRequest(string NewEmail, string OldEmail);
        //[OperationContract]
        //DetailsResponse GetDetails(string Param, int ID);

        //[OperationContract]
        //BookedNumberResponse GetUserBookedNumbers(string Email);
        //[OperationContract]
        //GetSavedRequestMNPResponse GetSavedRequestMNP(string Email);

        //[OperationContract]
        //CheckOperation checkRequestedOperation(string email);

        //[OperationContract]
        //booleanResult Redeemnumber(string MSISDN, string token, string deviceIdentifier);
        //[OperationContract(Name = "Register")]
        //RegisterResponse Register(string email, string ProductCode);
        //[OperationContract]
        //booleanResult Terminatenumber(string MSISDN);
        //[OperationContract]
        //GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN);
        //[OperationContract]
        //FlowStatusesResponse FlowStatuses(string email);
        //[OperationContract]
        //booleanResult VerifiEmailAddress(string email);
        //[OperationContract]
        //NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request);
        //[OperationContract]
        //booleanResult UpdateSavedMNP(string email, int status);
        //[OperationContract]
        //GetActiveCreditCardIDsByMSISDNsResponse GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs);
        //[OperationContract]
        //DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorById(int operationId, string email);
        //[OperationContract]
        //GetMSISDNsByCreditCardIDsResponse GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs);
        //[OperationContract]
        //booleanResult SIMActivated(string MSISDN, string IMSI, string dealerCode);
        //[OperationContract]
        //booleanResult CancelCommitedNumber(string MSISDN);
        //[OperationContract]
        //GetDeiveryInfoResponse GetDeiveryInfomation(string email);
        //[OperationContract]
        //booleanResult ExtendInitialNumberToChange(string email);
        //[OperationContract]
        //booleanResult TerminationAccount(string email, string terminationReason = "");
        //[OperationContract]
        //TerminationAccounts TerminationAccounts(List<AccountDetails> accounts);
        //[OperationContract]
        //GetOngoingDeliveryResponse GetOngoingDeliveryData();

        //[OperationContract]
        //booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction);
        ////[OperationContract]
        ////booleanResult UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest);
        //[OperationContract]
        //booleanResult AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate);
        //[OperationContract]
        //UsageHistoryResponse GetUsageHistorySummary(string msisdn, DateTime fromDate, DateTime toDate);
        //[OperationContract]
        //CustomerAge GetCustomerAge(string email);
        //[OperationContract]
        //GetMSISDNsByCreditCardIDsResponse GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs);
        //[OperationContract]
        //GetActiveCreditCardIDsByMSISDNsResponse GetCreditCardIDsByMSISDNs(List<string> MSISDNs);
        //[OperationContract]
        //GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails);
        //[OperationContract]
        //booleanResult UpdateServiceStatus(ServiceStatusObj serviceStatusObj);
        //[OperationContract]
        //CustomerPromoCodesResponse GetCustomerPromoCodes(string email);
        //[OperationContract]
        //CustomerScheduledActionResponse GetCustomerScheduledActions(string email);
        //[OperationContract]
        //booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate);
        //[OperationContract]
        //PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate);
        //[OperationContract]
        //UsageHistoryResponse GetUsageHistorySummaryForPayAsYouGo(string msisdn, DateTime fromDate, DateTime toDate);
        //[OperationContract]
        //GetInitialCustomersForCertainPeriodResponse GetInitialCustomersForCertainPeriod(DateTime fromDate, DateTime toDate);
        //[OperationContract]
        //GetCustomerPropertiesResponse GetCustomerProperties(string MSISDN, List<string> properties);
        //[OperationContract]
        //bool IsCustomerDownloadedApp(string MSISDN);
        //[OperationContract]
        //PaymentTestToolResponse PaymentTestTool(string Regids);

        ///// <summary>
        ///// Get registration info
        ///// If registration is not exist - register
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns>Registered customer info</returns>
        //[OperationContract(Name = "GetRegistrationInfo")]
        //GetRegistrationInfoResponse GetRegistrationInfo(string email);

        ///// <summary>
        ///// Get number info
        ///// </summary>
        ///// <param name="msisdn">Phone number</param>
        ///// <returns>Phone number info</returns>
        //[OperationContract(Name = "GetNumberInfo")]
        //GetNumberInfoResponse GetNumberInfo(string msisdn);

        ///// <summary>
        ///// Reserve special number for customer
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <param name="msisdn">Phone number</param>
        ///// <param name="vanityLevel">Vanity level</param>
        ///// <returns>Reservation response</returns>
        //[OperationContract(Name = "ReserveNumber")]
        //ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel);

        ///// <summary>
        ///// to retrieve the customer platform (Android, iOS)
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //[OperationContract(Name = "IsAccountRecovery")]
        //booleanResult IsAccountRecovery(string email);

        //[OperationContract]
        //GetCustomerChannelResponse GetCustomerChannel(string email);

        //[OperationContract]
        //booleanResult SendVerificationCode(string email);

        //[OperationContract]
        //booleanResult UpdateProduct(string productCode, string email);

        //[OperationContract]
        //booleanResult VVIPSignUp(string msisdn, string email);

        //[OperationContract]
        //SendVerificationCodeForVVIPCustomerResponse GenerateVerificationCodeForVVIPCustomer(string email);

        //[OperationContract]
        //booleanResult CancelReservation(string MSISDN);

        //[OperationContract]
        //booleanResult NotifyNobillTrigger(string MSISDN, string NotificationId, Dictionary<string, string> Parameters);

        //[OperationContract]
        //booleanResult HandleSRETrigger(string msisdn, string triggerType, Dictionary<string, string> Parameters, string triggerKey);

        //[OperationContract]
        //void OnbordingRefund(string email);

        //[OperationContract]
        //FatherAccountId GetFatherAccountId(string Email);

        //[OperationContract]
        //booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest Email);
        //[OperationContract]
        //booleanResult CancelDealerRegistertion(string MSISDN);

        //[OperationContract]
        //booleanResult ChangeEmail(string OldEmail, string NewEmail);

        //[OperationContract]
        //CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber);

        //[OperationContract]
        //booleanResult CancelDelarRegistertion(string MSISDN);

        //[OperationContract]
        //void MNPStatus(string MSISDN, int statusId);

        //[OperationContract]
        //booleanResult CancelInitialReservation(string MSISDN, string Email);

        //[OperationContract]
        //booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays);

        //[OperationContract]
        //BookedNumberResponseV2 GetAllUserBookedNumbers(string Email);

        //[OperationContract]
        //booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays);

        ////[OperationContract]
        ////BookedNumberResponseV2 GetAllUserBookedNumbersV2(string Email);



        //[OperationContract]
        //GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email);

        //[OperationContract]
        //booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key);

        //[OperationContract]
        //DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId);

        //[OperationContract]
        //DevicePropertiesResponse GetDevicePropertyByEmail(string Email);
        ////[OperationContract]
        ////PaymentbooleanResult PaymentTool(string PaymentId);

        ////[OperationContract]
        ////AddpaymentResult AddPaymentTool(string PaymentId);
        ////[OperationContract]
        ////bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode);
        ////[OperationContract]
        ////bool _ConfirmPayfortPayment(int paymentTransactionID, string cardid, string orderId, ePaymentStatus status, string callBackData, int DeliveryCount, out int responseCode);

        //[OperationContract]
        //CustomerIdentityResponse CustomerIdentity(string email);
    }
}
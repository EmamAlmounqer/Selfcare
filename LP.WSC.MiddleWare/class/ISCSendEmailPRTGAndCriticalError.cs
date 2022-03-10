using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace LP.WSC.Micro.DataContract.SendEmailPRTGAndCriticalError
{
    [ServiceContract]
    public interface ISCSendEmailPRTGAndCriticalError
    {
        [OperationContract]
        bool RaiseAlarm(IntegrationChannel channel, IntegrationAPIName apiName, Type errorType, string exception, string code, string message, int? regId);//, params Expression<Func<object>>[] inputParameters);
    }


    [Serializable]
    [DataContract]
    public enum IntegrationChannel
    {
        [EnumMember]
        CAS = 1,
        [EnumMember]
        Branch_IO = 2,
        [EnumMember]
        CRM = 3,
        [EnumMember]
        PaymentGateway = 4,
        [EnumMember]
        Nobill = 5,
        SubscriptionRenewal = 6,
        [EnumMember]
        Delivery = 7,
        [EnumMember]
        BlackListingCheck = 8,
        [EnumMember]
        DMS = 9,
    }

    [Serializable]
    [DataContract]
    public enum IntegrationAPIName
    {
        [EnumMember]
        CRM_AddCusomer = 1,
        [EnumMember]
        CRM_AddAccounts = 2,
        [EnumMember]
        CRM_ReadCustomer = 3,
        [EnumMember]
        CRM_DeleteCustomer = 4,
        [EnumMember]
        CRM_CreateTroubleTicket = 5,
        [EnumMember]
        CRM_CRMFlowStatus = 6,
        [EnumMember]
        CRM_OutgoingintlPAYG = 7,
        [EnumMember]
        CRM_RoamingintlPAYG = 8,
        [EnumMember]
        CRM_RoamingDataPlans = 9,
        [EnumMember]
        CAS_IsCustomerIDVerified = 10,
        [EnumMember]
        CAS_RequestIDVerification11,
        [EnumMember]
        CAS_NumberChange = 12,
        [EnumMember]
        CAS_ActivateSIM = 13,
        [EnumMember]
        CAS_SubmitPortInRequest = 14,
        [EnumMember]
        CAS_GetVideoVerificationSession = 15,

        [EnumMember]
        DMS_PostDocument = 16,
        [EnumMember]
        DMS_GetDocumentById = 17,
        [EnumMember]
        DMS_DeleteDocument = 18,
        [EnumMember]
        CRM_UpdateSubscription=19,

        #region************************PaymentGateway******************************
        [EnumMember]
        GetPaymentTransactionsAllStatuses=20,
        [EnumMember]
        GetCardIDByCardProperties =21,
        [EnumMember]
        ProcessPaymentResponseFromExternalPartySync=22,
        [EnumMember]
        ReplaceCreditCard=23,
        [EnumMember]
        UpdateCardLimit=24,
        [EnumMember]
        GetCardLimit=25,
        [EnumMember]
        GetCreditCardInfo=26,
        [EnumMember]
        CompletePayPalPayment=27,
        [EnumMember]
        PayByPal=28,
        [EnumMember]
        GetPaymentTransactionById=29,
        [EnumMember]
        RefundByCreditCard=30,
        [EnumMember]
        ProcessPaymentResponseFromExternalParty=31,
        [EnumMember]
        CheckAndDeleteExpiredCreditCard=32,
        [EnumMember]
        ConfirmPaymentByOrderID=33,
        [EnumMember]
        UnRegisterOldCreditCard=34,
        [EnumMember]
        RegisterCreditCardWithVerification=35,
        [EnumMember]
        GetSavedCard=36,
        [EnumMember]
        RegisterCreditCard=37,
        [EnumMember]
        PayByCreditCard=38,
        [EnumMember]
        PaymentOffline=39,
        [EnumMember]
        PaymentOnline=40,
        #endregion************************PaymentGateway******************************
    }

    [Serializable]
    [DataContract]
    public enum Type
    {
        [EnumMember]
        generalError,
        [EnumMember]
        criticalError
    }
}

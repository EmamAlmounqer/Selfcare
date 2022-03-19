/********************************************************************************************************/
/*Class Name    :  ICreditManagementService.cs                                                          */
/*Created By    :  Osama alkhalaf [abu zaid]   && Luay Aburrub                                          */
/*Ceation Date  :  17/07/2014                                                                           */
/*Comment       :this  interface have signature of method implemented in CreditManagementService class  */
/********************************************************************************************************/

using System.IO;
using System.ServiceModel;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts
{
    [ServiceContract]
    public interface ICreditManagementService : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        RegisterCreditCardRespinse RegisterCreditCard(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string Alias, string CardNo, string CardType, string HolderName, string ExpiryDate);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerification(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ChangeCreditCardInfo(string ID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CreditCardResponse GetCreditCardInfo();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UnSubscribeRecurrent();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult SubscribeRecurrent(int dayOfMonth, string denominationID, int cardid);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UnsubscribeThreshold();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult SubscribeThreshold(int threSholdAmount, string denominationID);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult CreditTransfer(string SourcePin, string DestinationPhoneNumber, decimal AmountToTransfer, string DestinationIdNumber);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        OneTimeRechargeResults OneTimeRechargeByCard(string alias, string denominationID, string DestinationIdNumber, bool useSavedCard);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        PayPostPaidBillResults PayPostPaidBillByCard(string alias, string amount,bool useSavedCard);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult InternationalAirtimeTransfe(string DesitnationMSISDN, string destAmount, string localValue, string destCurrency);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        MsisdnDenomnationInfoResponse GetMSISDNDenomnationInfo(string DesitnationMSISDN);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        AccountBalance GetPrePaidAccountBalance();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        DenominationRespons getReFillDenomination();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        DenominationRespons_creditmng GetCreditTransferDenominations();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ConfirmOneTimeRecharge(string orderId, string status);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ConfirmPayPostPaidBill(string orderId, string status);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        VoucherRefillDataResponse RechargeByVoucher(string voucherCode, string DestinationIdNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ConfirmDeleteAuthentication(string OrderId, string Status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        GetVoucherDenominationResponse GetVoucherDenomination(string voucherCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult SubscribeBilling();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UnSubscribeBilling();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CheckSubscribeThresholdResponse CheckSubscribeThreshold(string msisdn);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult CheckSubscribeRecurrent(string msisdn);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult CheckSubscribebillRecurrent(string msisdn);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult RechargOnThresholdAmountLow(string msisdn);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CRM_USSD_YouSaveResponse YouSave();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        IncreaseCreditLimitResults IncreaseCreditLimitByCard(string alias, string Amount, bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ConfirmIncreaseCreditLimitByCard(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult DecreaseCreditLimit(string Amount);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        BillingPaymentDetailResult GetBillingPaymentDetail();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ChangeVirginPin(string pin);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        Stream DownloadBillInvoice(string InvoiceNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        PostpaidBillHisoryResponse PostpaidBillHistory(string Lang, string NumberOfRecords);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UnRegisterCreditCard();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ConfirmPayfortPayment(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string pinCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string OperationType, string pinCode, string Amount);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string ContractNumber);
    }
}

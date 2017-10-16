/***************************************************************************************************/
/*Class Name    :  ICreditManagementServiceREST.cs                                                 */
/*Created By    :  Osama alkhalaf [abu zaid]                                                       */
/*Creation Date  :  17/07/2014                                                                      */
/*Comment       : REST interface                                                                   */
/***************************************************************************************************/

using System.IO;
using System.ServiceModel;
using System.ServiceModel.Web;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface ICreditManagementServiceREST : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "RegisterCreditCard?ALIAS={ALIAS}&CARDNO={CARDNO}&CardType={CardType}&HolderName={HolderName}&ExpiryDate={ExpiryDate}")]
        RegisterCreditCardRespinse RegisterCreditCard(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "RegisterCreditCardWithVerification?Alias={Alias}&CardNo={CardNo}&CardType={CardType}&HolderName={HolderName}&ExpiryDate={ExpiryDate}")]
        RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string alias, string cardno, string CardType, string HolderName, string ExpiryDate);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ConfirmRegisterCreditCardWithVerification?orderId={orderId}&status={status}")]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerification(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "ChangeCreditCardInfo?ID={ID}&ALIAS={ALIAS}&CARDNO={CARDNO}&CardType={CardType}&HolderName={HolderName}&ExpiryDate={ExpiryDate}")]
        booleanResult ChangeCreditCardInfo(string ID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "GetCreditCardInfo")]
        CreditCardResponse GetCreditCardInfo();


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "UnSubscribeRecurrent")]
        booleanResult UnSubscribeRecurrent();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "SubscribeRecurrent?dayOfMonth={dayOfMonth}&denominationID={denominationID}&cardid={cardid}")]
        booleanResult SubscribeRecurrent(int dayOfMonth, string denominationID, int cardid);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "UnsubscribeThreshold")]
        booleanResult UnsubscribeThreshold();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "SubscribeThreshold?threSholdAmount={threSholdAmount}&denominationID={denominationID}")]
        booleanResult SubscribeThreshold(int threSholdAmount, string denominationID);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "CreditTransfer?SourcePin={SourcePin}&DestinationPhoneNumber={DestinationPhoneNumber}&AmountToTransfer={AmountToTransfer}&DestinationIdNumber={DestinationIdNumber}")]
        booleanResult CreditTransfer(string SourcePin, string DestinationPhoneNumber, decimal AmountToTransfer, string DestinationIdNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "OneTimeRechargeByCard?alias={alias}&denominationID={denominationID}&DestinationIdNumber={DestinationIdNumber}&UseSavedCard={useSavedCard}")]
        OneTimeRechargeResults OneTimeRechargeByCard(string alias, string denominationID, string DestinationIdNumber, bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "PayPostPaidBillByCard?alias={alias}&amount={amount}&UseSavedCard={useSavedCard}")]
        PayPostPaidBillResults PayPostPaidBillByCard(string alias, string amount,bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "ConfirmDeleteAuthentication?OrderId={OrderId}&Status={Status}")]
        booleanResult ConfirmDeleteAuthentication(string OrderId, string Status);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "InternationalAirtimeTransfe?DesitnationMSISDN={DesitnationMSISDN}&destAmount={destAmount}&localValue={localValue}&destCurrency={destCurrency}")]
        booleanResult InternationalAirtimeTransfe(string DesitnationMSISDN, string destAmount, string localValue, string destCurrency);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
    UriTemplate = "GetMSISDNDenomnationInfo?DesitnationMSISDN={DesitnationMSISDN}")]
        MsisdnDenomnationInfoResponse GetMSISDNDenomnationInfo(string DesitnationMSISDN);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
    UriTemplate = "GetPrePaidAccountBalance")]
        AccountBalance GetPrePaidAccountBalance();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "getReFillDenomination")]
        DenominationRespons getReFillDenomination();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "GetCreditTransferDenominations")]
        DenominationRespons_creditmng GetCreditTransferDenominations();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ConfirmOneTimeRecharge?orderId={orderId}&status={status}")]
        booleanResult ConfirmOneTimeRecharge(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ConfirmPayPostPaidBill?orderId={orderId}&status={status}")]
        booleanResult ConfirmPayPostPaidBill(string orderId, string status);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
                UriTemplate = "RechargeByVoucher?voucherCode={voucherCode}&DestinationIdNumber={DestinationIdNumber}")]
        VoucherRefillDataResponse RechargeByVoucher(string voucherCode, string DestinationIdNumber);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
                UriTemplate = "GetVoucherDenomination?voucherCode={voucherCode}")]
        GetVoucherDenominationResponse GetVoucherDenomination(string voucherCode);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "UnSubscribeBilling")]
        booleanResult UnSubscribeBilling();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "SubscribeBilling")]
        booleanResult SubscribeBilling();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "CheckSubscribeThreshold?msisdn={msisdn}")]
        CheckSubscribeThresholdResponse CheckSubscribeThreshold(string msisdn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "CheckSubscribeRecurrent?msisdn={msisdn}")]
        booleanResult CheckSubscribeRecurrent(string msisdn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "CheckSubscribebillRecurrent?msisdn={msisdn}")]
        booleanResult CheckSubscribebillRecurrent(string msisdn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "RechargOnThresholdAmountLow?msisdn={msisdn}")]
        booleanResult RechargOnThresholdAmountLow(string msisdn);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "YouSave")]
        CRM_USSD_YouSaveResponse YouSave();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "IncreaseCreditLimitByCard?alias={alias}&Amount={Amount}&UseSavedCard={useSavedCard}")]
        IncreaseCreditLimitResults IncreaseCreditLimitByCard(string alias, string Amount, bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "ConfirmIncreaseCreditLimitByCard?orderId={orderId}&status={status}")]
        booleanResult ConfirmIncreaseCreditLimitByCard(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "DecreaseCreditLimit?Amount={Amount}")]
        booleanResult DecreaseCreditLimit(string Amount);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "GetBillingPaymentDetail")]
        BillingPaymentDetailResult GetBillingPaymentDetail();


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "ChangeVirginPin?pin={pin}")]
        booleanResult ChangeVirginPin(string pin);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "DownloadBillInvoice?InvoiceNumber={InvoiceNumber}")]
        Stream DownloadBillInvoice(string InvoiceNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "PostpaidBillHistory?Lang={Lang}&NumberOfRecords={NumberOfRecords}")]
        PostpaidBillHisoryResponse PostpaidBillHistory(string Lang, string NumberOfRecords);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "UnRegisterCreditCard")]
        booleanResult UnRegisterCreditCard();

         [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "ConfirmPayfortPayment?orderId={orderId}&status={status}")]
        booleanResult ConfirmPayfortPayment(string orderId, string status);

         [FaultContract(typeof(ValidationFault))]
         [OperationContract]
         [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "PaymentsWebMethod?pinCode={pinCode}")]
         CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string pinCode);

         [FaultContract(typeof(ValidationFault))]
         [OperationContract]
         [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "UpdateOOBUAWebMethod?OperationType={OperationType}&pinCode={pinCode}&Amount={Amount}")]
         CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string OperationType, string pinCode, string Amount);

         [FaultContract(typeof(ValidationFault))]
         [OperationContract]
         [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "GetPostpaidPaymentsHistory?ContractNumber={ContractNumber}")]
         PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string ContractNumber);
    }
}

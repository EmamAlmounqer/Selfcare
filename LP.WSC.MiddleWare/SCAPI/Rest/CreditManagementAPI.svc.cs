/***************************************************************************************************/
/*Class Name    :  CreditManagementAPI.cs                                                          */
/*Created By    :  Osama alkhalaf [abu zaid]                                                       */
/*Ceation Date  :  17/07/2014                                                                      */
/*Comment       : this class implemented ICreditManagementServiceREST interface                    */
/***************************************************************************************************/

using System.IO;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using LP.WSC.DataContracts.ServicesContracts.Restful;

namespace SCAPI.Rest
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "CreditManagementAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select CreditManagementAPI.svc or CreditManagementAPI.svc.cs at the Solution Explorer and start debugging.
    public class CreditManagementAPI : ICreditManagementServiceREST
    {
        private Service<ICreditManagementService> service;

        public CreditManagementAPI()
        { 
            service = new Service<ICreditManagementService>();
        }

        public RegisterCreditCardRespinse RegisterCreditCard(string Alias, string CardNo, string CardType, string HolderName, string ExpiryDate)
        {
            RegisterCreditCardRespinse returnData = null;
            service.Use(client =>
            {
                returnData = client.RegisterCreditCard(Alias, CardNo, CardType, HolderName, ExpiryDate);
            });

            return returnData;
        }

        public RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string Alias, string CardNo, string CardType, string HolderName, string ExpiryDate)
        {
            RegisterCreditCardWithVerificationResults returnData = null;
            service.Use(client =>
            {
                returnData = client.RegisterCreditCardWithVerification(Alias, CardNo, CardType, HolderName, ExpiryDate);
            });

            return returnData;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerification(string orderId, string status)
        {
            ConfirmRegisterCreditCardWithVerificationResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRegisterCreditCardWithVerification(orderId, status);
            });
            return returnData;
        }

        public booleanResult ChangeCreditCardInfo(string ID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangeCreditCardInfo(ID, ALIAS, CARDNO, CardType, HolderName, ExpiryDate);
            });

            return returnData;
        }

        public CreditCardResponse GetCreditCardInfo()
        {
            CreditCardResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCreditCardInfo();
            });

            return returnData;
        }

        public booleanResult UnSubscribeRecurrent()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnSubscribeRecurrent();
            });

            return returnData;
        }

        public booleanResult SubscribeRecurrent(int dayOfMonth, string denominationID, int cardid)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SubscribeRecurrent(dayOfMonth, denominationID, cardid);
            });

            return returnData;
        }

        public booleanResult UnsubscribeThreshold()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnsubscribeThreshold();
            });

            return returnData;
        }

        public booleanResult SubscribeThreshold(int threSholdAmount, string denominationID)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SubscribeThreshold(threSholdAmount, denominationID);
            });

            return returnData;
        }

        public booleanResult CreditTransfer(string SourcePin, string DestinationPhoneNumber, decimal AmountToTransfer, string DestinationIdNumber)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CreditTransfer(SourcePin, DestinationPhoneNumber, AmountToTransfer, DestinationIdNumber);
            });

            return returnData;
        }

        public OneTimeRechargeResults OneTimeRechargeByCard(string alias, string denominationID, string DestinationIdNumber, bool useSavedCard)
        {
            OneTimeRechargeResults returnData = null;
            service.Use(client =>
            {
                returnData = client.OneTimeRechargeByCard(alias, denominationID,DestinationIdNumber, useSavedCard);
            });

            return returnData;
        }
    
        public booleanResult InternationalAirtimeTransfe(string DesitnationMSISDN, string destAmount, string localValue, string destCurrency)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.InternationalAirtimeTransfe(DesitnationMSISDN, destAmount, localValue, destCurrency);
            });

            return returnData;
        }


        public MsisdnDenomnationInfoResponse GetMSISDNDenomnationInfo(string DesitnationMSISDN)
        {
            MsisdnDenomnationInfoResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetMSISDNDenomnationInfo(DesitnationMSISDN);
            });

            return returnData;
        }

        public AccountBalance GetPrePaidAccountBalance()
        {
            AccountBalance returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPrePaidAccountBalance();
            });

            return returnData;
        }


        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }


        public DenominationRespons getReFillDenomination()
        {
            DenominationRespons returnData = null;
            service.Use(client =>
            {
                returnData = client.getReFillDenomination();
            });

            return returnData;
        }
        public DenominationRespons_creditmng GetCreditTransferDenominations()
        {
            DenominationRespons_creditmng returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCreditTransferDenominations();
            });

            return returnData;
        }
        public booleanResult ConfirmOneTimeRecharge(string orderId, string status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmOneTimeRecharge(orderId, status);
            });
            return returnData;
        }

        public booleanResult ConfirmPayPostPaidBill(string orderId, string status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmPayPostPaidBill(orderId, status);
            });
            return returnData;
        }


        public VoucherRefillDataResponse RechargeByVoucher(string voucherCode, string DestinationIdNumber)
        {
            VoucherRefillDataResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.RechargeByVoucher(voucherCode, DestinationIdNumber);
            });
            return returnData;
        }


        public GetVoucherDenominationResponse GetVoucherDenomination(string voucherCode)
        {
            GetVoucherDenominationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetVoucherDenomination(voucherCode);
            });
            return returnData;
        }


        public PayPostPaidBillResults PayPostPaidBillByCard(string alias, string amount, bool useSavedCard)
        {
            PayPostPaidBillResults returnData = null;
            service.Use(client =>
            {
                returnData = client.PayPostPaidBillByCard(alias, amount,useSavedCard);
            });

            return returnData;
        }

        public booleanResult UnSubscribeBilling()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnSubscribeBilling();
            });

            return returnData;
        }

        public booleanResult SubscribeBilling()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SubscribeBilling();
            });

            return returnData;
        }

        public CheckSubscribeThresholdResponse CheckSubscribeThreshold(string msisdn)
        {
            CheckSubscribeThresholdResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckSubscribeThreshold(msisdn);
            });

            return returnData;
        }

        public booleanResult CheckSubscribeRecurrent(string msisdn)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckSubscribeRecurrent(msisdn);
            });

            return returnData;
        }

        public booleanResult CheckSubscribebillRecurrent(string msisdn)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckSubscribebillRecurrent(msisdn);
            });

            return returnData;
        }

        public booleanResult RechargOnThresholdAmountLow(string msisdn)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RechargOnThresholdAmountLow(msisdn);
            });

            return returnData;
        }

        //public booleanResult SubscribeBilling(int dayOfMonth, string denominationID, string cardno)
        //{
        //    booleanResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.SubscribeBilling(dayOfMonth, denominationID, cardno);
        //    });

        //    return returnData;
        //}

        public CRM_USSD_YouSaveResponse YouSave()
        {
            CRM_USSD_YouSaveResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.YouSave();
            });

            return returnData;
        }

        public IncreaseCreditLimitResults IncreaseCreditLimitByCard(string alias, string Amount, bool useSavedCard)
        {
            IncreaseCreditLimitResults returnData = null;
            service.Use(client =>
            {
                returnData = client.IncreaseCreditLimitByCard(alias, Amount, useSavedCard);
            });

            return returnData;
        }
        public booleanResult ConfirmIncreaseCreditLimitByCard(string orderId, string status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmIncreaseCreditLimitByCard(orderId, status);
            });

            return returnData;
        }
        public booleanResult DecreaseCreditLimit(string Amount)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.DecreaseCreditLimit(Amount);
            });

            return returnData;
        }
        public BillingPaymentDetailResult GetBillingPaymentDetail()
        {
            BillingPaymentDetailResult returnData = null;
            service.Use(client =>
            {
                returnData = client.GetBillingPaymentDetail();
            });

            return returnData;
        }
        public booleanResult ChangeVirginPin(string pin)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangeVirginPin(pin);
            });

            return returnData;
        }

        public Stream DownloadBillInvoice(string InvoiceNumber)
        {
            Stream returnData = null;
            service.Use(client =>
            {
                returnData = client.DownloadBillInvoice(InvoiceNumber);
            });

            return returnData;

        }

        public PostpaidBillHisoryResponse PostpaidBillHistory(string Lang, string NumberOfRecords)
        {
            PostpaidBillHisoryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.PostpaidBillHistory(Lang, NumberOfRecords);
            });

            return returnData;

        }

        public booleanResult UnRegisterCreditCard()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnRegisterCreditCard();
            });

            return returnData;
        }

         public booleanResult ConfirmPayfortPayment(string orderId, string status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmPayfortPayment(orderId, status);
            });

            return returnData;
        }

         public booleanResult ConfirmDeleteAuthentication(string orderId, string status)
         {
             booleanResult returnData = null;
             service.Use(client =>
             {
                 returnData = client.ConfirmDeleteAuthentication(orderId, status);
             });

             return returnData;
         }

         public CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string pinCode)
         {
             CRM_USSD_PaymentsWebMethodResponse returnData = null;
             service.Use(client =>
             {
                 returnData = client.PaymentsWebMethod(pinCode);
             });

             return returnData;
         }

         public CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string OperationType, string pinCode, string Amount)
         {
             CRM_USSD_UpdateOOBUAWebMethodResponse returnData = null;
             service.Use(client =>
             {
                 returnData = client.UpdateOOBUAWebMethod(OperationType,pinCode,Amount);
             });

             return returnData;
         }

         public PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string ContractNumber)
         {
             PostpaidPaymentsHistoryResponse returnData = null;
             service.Use(client =>
             {
                 returnData = client.GetPostpaidPaymentsHistory(ContractNumber);
             });

             return returnData;
         }

    }
}

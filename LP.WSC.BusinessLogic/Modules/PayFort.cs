/**********************************************************************************/
/*Class Name    :  PayFort.cs                                                     */
/*Created By    :  Osama alkhalaf [abu zaid]                                      */
/*Creation Date  :  31/12/2014                                                    */
/*Comment       : PayFort to management payment operation                         */
/**********************************************************************************/
using System;
using System.Configuration;
using System.Linq;
using LP.Core.Utilities.Logging;
using LP.Utilities;
using LP.WSC.DataAccess;
using LP.WSC.BusinessLogic;
using LP.WSC.DataContracts;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Web;

namespace LP.WSC.BusinessLogic.Modules
{
    #region class :: PayFortECIParameterMandetory
    public class PayFortECIParameterMandetory
    {
        public string ALIAS { set; get; }
        public string OrderId { set; get; }
        public decimal AMOUNT { set; get; }
        public string COM { set; get; }
        public string Email { set; get; }
        public PayFortECIParameterMandetory()
        {
            this.ALIAS = string.Empty;
            this.AMOUNT = 0;
            this.COM = string.Empty;
            this.Email = string.Empty;
            this.OrderId = string.Empty;
        }

    }
    #endregion

    #region class:: PayFortECIParameterOptional
    public class PayFortECIParameterOptional
    {
        public string UserIP { set; get; }
        public string subscribername { set; get; }
        public string OWNERTELNO { set; get; }
        public string DEVICE { set; get; }
        public int paymenttranactionid { set; get; }
        public string numberbooking { set; get; }
        public string msisdn { set; get; }
        public string CardNo { set; get; }
        public PayFortECIParameterOptional()
        {
            this.CardNo = string.Empty;
            this.DEVICE = string.Empty;
            this.msisdn = string.Empty;
            this.UserIP = string.Empty;
            this.subscribername = string.Empty;
            this.OWNERTELNO = string.Empty;
            this.paymenttranactionid = -99;
            this.numberbooking = string.Empty;

        }

    }
    #endregion

    #region class :: Responses
    public class Responses
    {
        public PaymentResponse ResponsePaymentDirect { get; set; }
        public AFU_REPLY ResponsePaymentBatch { get; set; }
    }
    #endregion

    public class PayFort : IDisposable
    {
        #region ================== Constructors ==================||

        #region ----------------Constructor --------------------||
        public PayFort(eOperation operation, PayFortECIParameterMandetory payfortECIParameter, int serviceid, [Optional] WSCEntities db, [Optional] PayFortECIParameterOptional payfortECIParameterOptional)
            : this(payfortECIParameterOptional.paymenttranactionid, serviceid, db)
        {
            this.OperationType = operation;
            this.Amount =decimal.ToInt32(100 * payfortECIParameter.AMOUNT);
          //  int a = (int)(100*payfortECIParameter.AMOUNT);
            this.RealAmount = payfortECIParameter.AMOUNT;
            this.Currency = CreditCardCurrency;
            this.COM = payfortECIParameter.COM;
            this.Email = payfortECIParameter.Email;
            this.Alias = payfortECIParameter.ALIAS;
            this.OrderId = payfortECIParameter.OrderId;
            if (payfortECIParameterOptional != null)
            {
                this.SubscriberName = payfortECIParameterOptional.subscribername;
                this.OwnerTelNo = payfortECIParameterOptional.OWNERTELNO;
                this.OwnerTown = payfortECIParameterOptional.OWNERTELNO;
                this.Device = payfortECIParameterOptional.DEVICE;
                this.BookingCode = payfortECIParameterOptional.numberbooking;
                this.MSISDN = payfortECIParameterOptional.msisdn;
                this.CardNumber = payfortECIParameterOptional.CardNo;
                this.UserIP = payfortECIParameterOptional.UserIP;
            }
        }
        #endregion

        #region --------------- overload-Constructor -----------||
        public PayFort(eOperation operation, int PaymentTransactionID, int serviceid, [Optional] WSCEntities context)
            : this(PaymentTransactionID, serviceid, context)
        {

            this.OperationType = operation;
            this.PaymentTransactionId = PaymentTransactionID;



        }
        #endregion

        #region ------------------ Constructor -----------------||
        public PayFort(eOperation operation, List<BuyOperationInfo> lstbuyOperationInfo, int serviceid)
            : this(-99, serviceid)
        {

            this.ListOfBuyOperationInfo = lstbuyOperationInfo;
            this.OperationType = operation;
        }
        #endregion

        #region ----------------- Constructor ------------------||
        public PayFort(eOperation operation)
        {
            this.OperationType = operation;
        }
        #endregion

        #region ---------------Private Constructor -------------||
        private PayFort(int paymenttranactionid, int serviceid, [Optional]WSCEntities DB)
        {
            if (DB == null) DB = new WSCEntities();
            this.db = DB;
            this.ServiceId = serviceid;
            this.PaymentTransactionId = paymenttranactionid;
            this.PaymentTransactionsRecord = null;
            this.IsNewPaymentTransactionsRecord = true;
            if (this.PaymentTransactionId != -99)
            {


                this.PaymentTransactionsRecord = db.PaymentTransactions.FirstOrDefault(x => x.ID == this.PaymentTransactionId);
                this.IsNewPaymentTransactionsRecord = this.PaymentTransactionsRecord == null;
                if (PaymentTransactionsRecord != null && !string.IsNullOrEmpty(PaymentTransactionsRecord.OrderID) && creditCardInfo != null)
                {
                    this.OrderId = PaymentTransactionsRecord.OrderID;
                }
                //  this.Alias = this.PaymentTransactionsRecord.CardALIAS;

            }
            PaymentCheckResultStatus = new PaymentAndTargetTableCheckStatus();
            this.PaymentCheckResultStatus.PaymentTransactionsStatus = -99;
            this.PaymentCheckResultStatus.TargetTableStatus = -99;
            this.Response = new Responses();


        }
        #endregion



        #region -----------------DeConstructor -----------------||
        ~PayFort()
        {
            Dispose(false);
        }
        #endregion
        #endregion

        #region ===================== Member =====================||
        #region ................ Private Member ................||

        private static readonly string CreditCardCurrency = GetValue("Credit_Card_Currency");
        private static readonly string PaymentAccepturl = GetValue("Payment_ACCEPTURL");
        private static readonly string PaymentDeclineurl = GetValue("Payment_DECLINEURL");
        private static readonly string PaymentExceptionurl = GetValue("Payment_EXCEPTIONURL");
        private static readonly string PaymentNewPayFortRequestURl = GetValue("Payment_New_Order_Request_URL");
        private static readonly string PaymentPassphrase = GetValue("Payment_Passphrase");
        private static readonly string PaymentPspid = GetValue("Payment_PSPID");
        private static readonly string PaymentPswd = GetValue("Payment_PSWD");
        private static readonly string PaymentUserid = GetValue("Payment_USERID");
        private static readonly string QuerydirectRequestUrl = GetValue("querydirect_Request_URL");
        private bool _disposed = false;
        private static readonly string MODE_Check = GetValue("PROCESS_MODE_CHECK_Key");
        private static readonly string MODE_PROCESS = GetValue("PROCESS_MODE_PROCESS_Key");
        private static readonly string FILE_REFERENCE = GetValue("FILE_REFERENCEKey");
        private static readonly string TRANSACTION_CODE = GetValue("TRANSACTION_CODE_Key");
        private static readonly string OPERATION = GetValue("OPERATION_Key");
        private static  string NB_PAYMENTS = GetValue("NB_PAYMENTS_Key");
        private static readonly string REPLY_TYPE = GetValue("REPLY_TYPEKey");
        private static readonly string Mode = GetValue("ModeKey");
        private static readonly string Credit_Card_Currency = GetValue("Credit_Card_Currency");
        private static readonly string PaymentNewPayFortRequestURlBatch = GetValue("Payment_New_payFort_Request_URl_Key");


        #endregion

        #region ................ Public Member .................||
        PaymentsManagement paymentmanagment = new PaymentsManagement();

        public int Amount { get; set; }

        public decimal RealAmount { get; set; }

        public string BookingCode { get; set; }

        public string CardNumber { get; set; }

        public string COM { get; set; }

        public CreditCardInfo creditCardInfo { get; set; }

        public string Currency { get; set; }

        public WSCEntities db { get; set; }

        public string Device { get; set; }

        public string Email { get; set; }

        public bool IsNewPaymentTransactionsRecord { get; set; }

        public string MSISDN { get; set; }

        public eOperation OperationType { get; set; }

        public string OrderIdOrPaymentIdValue { get; set; }

        public string OwnerTelNo { get; set; }

        public string OwnerTown { get; set; }

        public int PaymentTransactionId { get; set; }

        public PaymentTransactions PaymentTransactionsRecord { get; set; }

        public string PostedData { get; set; }

        public string ResponseText { get; set; }

        public string SubscriberName { get; set; }

        public string URL { get; set; }
        public string UserIP { get; set; }

        public string OrderId { get; set; }

        public Responses Response { get; set; }
        public PaymentAndTargetTableCheckStatus PaymentCheckResultStatus { get; set; }
        public string Alias { get; set; }

        public string NumberOfRecordInBatch { get; set; }

        public List<BuyOperationInfo> ListOfBuyOperationInfo { get; set; }

        public PaymentBatchTransactions PaymentBatchTransactionsRecord { get; set; }

        public int ServiceId { get; set; }

        #endregion
        #endregion

        #region ================= Method ::Pay ===================||
        public void Pay()
        {
            try
            {
                if (this.OperationType == eOperation.PayByBatch)
                {
                    PayBatchByCreditCard();
                }
                else if (this.OperationType == eOperation.PayByBatchProccess)
                {
                    ProcessPayFortPatch();
                }
                else
                {
                    DirectLink();
                }
            }
            catch (Exception ex)
            {

                LPLogger.Error(ex);
            }
        }
        #endregion

        #region -------------------Private Methods ---------------||

        #region  Method :: DirectLink

        private PaymentResponse DirectLink()
        {
            try
            {

                SendWebRequestToPayfort();
                PaymentResponse paymentResponse = this.Response.ResponsePaymentDirect;
                PaymentStatus paymentStatus = PaymentStatus.PaymentError;
                if (this.PaymentTransactionId != -99)
                {

                    if (OperationType == eOperation.CheckStatusByOrderId || OperationType == eOperation.CheckStatusByPaymentId)
                    {
                        this.PaymentCheckResultStatus = UpdateTargetTableStatusAndPaymentStatusAfterCheck(this.PaymentTransactionsRecord.StatusID, paymentResponse.STATUS);//
                        paymentStatus = (PaymentStatus)this.PaymentCheckResultStatus.PaymentTransactionsStatus;
                    }
                    else if (OperationType == eOperation.Eci7)
                    {
                        if (paymentResponse.STATUS == "46") paymentStatus = PaymentStatus.WaitingPINVerification;
                        if (paymentResponse.STATUS == "9") paymentStatus = PaymentStatus.PaymentConfirmed;

                    }
                    else if (OperationType == eOperation.Eci9)
                    {
                        if (paymentResponse.STATUS == "9") paymentStatus = PaymentStatus.PaymentConfirmed;
                    }

                    string error = string.IsNullOrEmpty(paymentResponse.NCERROR) ? "0" : paymentResponse.NCERROR;
                    string errordesc = string.IsNullOrEmpty(paymentResponse.NCERRORPLUS) ? string.Empty : paymentResponse.NCERRORPLUS;
                    paymentmanagment.AddPaymentHistory(paymentStatus, this.ResponseText, Convert.ToInt32(error), errordesc, this.PaymentTransactionId, this.PostedData);
                    if (OperationType == eOperation.Eci7 || OperationType == eOperation.Eci9)
                    {
                        string errrorId = string.IsNullOrEmpty(paymentResponse.NCERROR) ? "0" : paymentResponse.NCERROR;
                        paymentmanagment.UpdatePayment(paymentResponse.orderID, (int)paymentStatus, this.ResponseText, Convert.ToInt32(errrorId), paymentResponse, this.Alias);

                        db.SaveChanges();

                    }

                    getPaymentTransactionRecord();
                }
                return paymentResponse;

            }
            catch (Exception ex)
            {

                LPLogger.Error(ex);
                return null;
            }
        }
        #endregion

        #region  Method :: SendWebRequestToPayfort
        private void SendWebRequestToPayfort()
        {
            PrepareRequestData();
            AddPaymentTransactioRecordAndInitialPaymentHistory();
            if (IsNewPaymentTransactionsRecord)
            {
                //TODO:If not batch

            }
            LPWebRequest lpWebRequest = new LPWebRequest(this.URL, "POST", this.PostedData);
            this.ResponseText = lpWebRequest.GetResponse();
            this.Response.ResponsePaymentDirect = XmlUtils.Deserialize<PaymentResponse>(this.ResponseText, null);

        }
        #endregion

        #region Method :: PrepareRequestData
        private void PrepareRequestData()
        {

            if (OperationType == eOperation.Eci9 || OperationType == eOperation.Eci7)
            {
                this.PostedData = string.Format("ACCEPTURL={0}&ALIAS={1}&AMOUNT={2}", PaymentAccepturl, this.Alias, this.Amount);
                if (!string.IsNullOrEmpty(this.SubscriberName)) this.PostedData = this.PostedData + "&CN=" + (this.SubscriberName);
                this.PostedData = this.PostedData + string.Format("&COM={0}&CURRENCY={1}&DECLINEURL={2}", this.COM, this.Currency, PaymentDeclineurl);
                if (!string.IsNullOrEmpty(this.Device)) this.PostedData = this.PostedData + "&DEVICE=" + (this.Device);
                if (OperationType == eOperation.Eci9) this.PostedData = this.PostedData + "&ECI=9";
                this.PostedData = this.PostedData + string.Format("&EMAIL={0}&EXCEPTIONURL={1}", this.Email, PaymentExceptionurl);
                if (OperationType == eOperation.Eci7) this.PostedData = this.PostedData + "&FLAG3D=Y";
                this.PostedData = this.PostedData + string.Format("&HTTP_ACCEPT=*/*&HTTP_USER_AGENT=Mozilla/4.0&ORDERID={0}", this.OrderId);
                if (!string.IsNullOrEmpty(this.OwnerTelNo)) this.PostedData = this.PostedData + "&OWNERTELNO=" + this.OwnerTelNo;
                if (!string.IsNullOrEmpty(this.OwnerTown)) this.PostedData = this.PostedData + "&OWNERTOWN=" + this.OwnerTown;
                this.PostedData = this.PostedData + string.Format("&PSPID={0}&PSWD={1}", PaymentPspid, PaymentPswd);
                if (!string.IsNullOrEmpty(this.UserIP)) this.PostedData = this.PostedData + "&REMOTE_ADDR=" + this.UserIP;
                this.PostedData = this.PostedData + string.Format("&RTIMEOUT=90&USERID={0}&WIN3DS=MAINW&", PaymentUserid);
                var paymentsManagement = new PaymentsManagement();
                string keyAfterHashing = paymentsManagement.CalculateHash(this.PostedData.Replace("&", PaymentPassphrase));
                this.PostedData = this.PostedData + "SHASIGN=" + keyAfterHashing;
                this.URL = PaymentNewPayFortRequestURl;
                if (OperationType == eOperation.Eci7)
                {
                    if (this.COM.ToLower().StartsWith("booked_number"))
                    {
                        if (!string.IsNullOrEmpty(this.BookingCode))
                        {
                            Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == this.BookingCode);
                            if (bookedNumber != null && bookedNumber.PaymentTransactionId != null)
                            {
                                this.PaymentTransactionsRecord = db.PaymentTransactions.FirstOrDefault(x => x.ID == bookedNumber.PaymentTransactionId);
                                if (PaymentTransactionsRecord != null)
                                    this.PaymentTransactionId = PaymentTransactionsRecord.ID;
                                this.IsNewPaymentTransactionsRecord = PaymentTransactionsRecord == null;
                            }
                        }
                        else
                        {
                            LPLogger.Error("there is no payment transaction for booking number : " + this.BookingCode);
                        }
                    }
                    else if (this.COM.ToLower().StartsWith("credit_management"))
                    {
                        //TODO:update payment transaction if  the request for credit_management
                    }
                }
                else if (OperationType == eOperation.Eci9)
                {
                    //TODO upadte add new payment transaction
                }
            }
            else if (OperationType == eOperation.CheckStatusByOrderId || OperationType == eOperation.CheckStatusByPaymentId)
            {
                string checkType = string.Empty;
                if (OperationType == eOperation.CheckStatusByOrderId)
                {
                    checkType = "ORDERID";
                    this.OrderIdOrPaymentIdValue = this.PaymentTransactionsRecord.OrderID;

                }
                else
                {
                    checkType = "PAYID";
                    this.OrderIdOrPaymentIdValue = this.PaymentTransactionsRecord.PaymentID;

                }

                this.PostedData = string.Format("PSPID={0}&USERID={1}&PSWD={2}&{3}={4}", PaymentPspid, PaymentUserid, PaymentPswd, checkType, this.OrderIdOrPaymentIdValue);
                this.URL = QuerydirectRequestUrl;

            }
            else if (this.OperationType == eOperation.PayByBatch)
            {
                this.URL = PaymentNewPayFortRequestURlBatch;
                this.PostedData = CreateTransactionString();

            }


        }
        #endregion

        #region Method :: AddPaymentTransactioRecordAndInitialPaymentHistory
        private void AddPaymentTransactioRecordAndInitialPaymentHistory()
        {
            if (IsNewPaymentTransactionsRecord)
            {


                //this.PaymentTransactionId = paymentmanagment.AddInitialPayment(MSISDN, this.Alias,
                //    this.RealAmount, CreditCardCurrency, this.OrderId, this.CardNumber, this.Email,
                //    UserIP,
                //    this.BookingCode, string.Empty);
                AddInitialPayment();
                paymentmanagment.AddPaymentHistory(PaymentStatus.Initiated, string.Empty, 0, string.Empty, this.PaymentTransactionId, this.PostedData);


            }
            else
            {
                //TODO:update payment transaction record  
            }

        }

        private void AddInitialPayment()
        {
            //string msisdn;
            //CreditManagement.CreditManagement creditManagement= new CreditManagement.CreditManagement();
            //creditManagement.IsMsisdnValidToRemoveCountryCode(this.MSISDN, out msisdn, "AddInitialPayment :: payfort");
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            var paymentTransaction = new PaymentTransactions
            {
                CreationDate = DateTime.Now,
                MSISDN = this.MSISDN,
                CardNumber = this.CardNumber,
                CardALIAS = this.Alias,
                CardBrand = string.Empty,
                OrderID = this.OrderId,
                PaymentID = string.Empty,
                Amount = this.RealAmount,
                Currency = Currency,
                ServiceID = this.ServiceId,
                IsServiceDelivered = false,
                StatusID = (int)PaymentStatus.Initiated,
                Response = null,
                UserIP = UserIP,
                UserEmail = this.Email,
                ErrorID = 0,
                ErrorDescription = string.Empty,
                RetriesCount = 0,
                BookingCode = this.BookingCode,
                DenominationId = string.Empty,
                ChannelID = ChannelID
            };
            this.db.PaymentTransactions.Add(paymentTransaction);
            this.db.SaveChanges();
            this.PaymentTransactionId = paymentTransaction.ID;
            getPaymentTransactionRecord();


        }



        #endregion

        #region Method ::getPaymentTransactionRecord
        private void getPaymentTransactionRecord()
        {
            using (var dba = new WSCEntities())
            {
                this.PaymentTransactionsRecord = dba.PaymentTransactions.FirstOrDefault(x => x.ID == this.PaymentTransactionId);
            }
        }
        #endregion

        #region Method :: UpdateTargetTableStatusAndPaymentStatusAfterCheck
        private PaymentAndTargetTableCheckStatus UpdateTargetTableStatusAndPaymentStatusAfterCheck(int paymentStatus, string responseStatus)
        {
            var finalResult = new PaymentAndTargetTableCheckStatus();
            const int paymentStatusConfirmation = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification;
            const int paymentStatusWaitingIncompleteInvalid = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid;
            const int paymentStatusWaitingExtendedPaymentUncertain = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain;
            switch (paymentStatus)
            {
                #region paymentStatus case ::  paymentStatusWaitingPinVerification
                case paymentStatusConfirmation:
                    switch (responseStatus)
                    {
                        case "9":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Confirmcharged;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentConfirmed;
                            break;
                        case "2":
                        case "93":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Failed;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentDeclined;

                            break;
                        case "0":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid;

                            break;

                        case "92":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain;

                            break;
                        default:
                            break;
                    }
                    break;
                #endregion

                #region paymentStatus case :: paymentStatusWaitingIncompleteInvalid
                case paymentStatusWaitingIncompleteInvalid:


                    switch (responseStatus)
                    {
                        case "9":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Confirmcharged;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentConfirmed;
                            break;
                        case "2":
                        case "93":
                        case "0":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Failed;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentDeclined;
                            break;

                        case "92":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain;
                            break;
                        default:
                            break;
                    }


                    break;
                #endregion

                #region paymentStatus Case :: paymentStatusWaitingExtendedPaymentUncertain
                case paymentStatusWaitingExtendedPaymentUncertain:
                    switch (responseStatus)
                    {
                        case "9":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Confirmcharged;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentConfirmed;
                            break;
                        case "2":
                        case "93":
                        case "0":
                        case "92":
                            finalResult.TargetTableStatus = (int)RechargServiceStatus.Failed;
                            finalResult.PaymentTransactionsStatus = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentDeclined;
                            break;
                        default:
                            break;
                    }
                    break;
                #endregion

                default:
                    break;
            }

            return finalResult;
        }
        #endregion

        #region Method :: CreateTransactionString
        private string CreateTransactionString()
        {
            NB_PAYMENTS = this.ListOfBuyOperationInfo.Count.ToString();
            StringBuilder TransactionString = new StringBuilder();
            foreach (BuyOperationInfo buyOperationInfo in this.ListOfBuyOperationInfo)
            {
                string tranasaction = string.Format("{0};{1};;;;{2};{3};;;{4};;;;;;;{5};;;;;;;;;;;;;;;;;;9;%0D%0A",
               (Convert.ToInt32(buyOperationInfo.AMOUNT) * 100).ToString(), Credit_Card_Currency, buyOperationInfo.OrderId, buyOperationInfo.OrderDescription,
               OPERATION, buyOperationInfo.ALIAS);
                TransactionString.Append(tranasaction);
            }
            string parameter = string.Format("&FILE_REFERENCE={0}&PSPID={1}&USERID={2}&PSWD={3}&TRANSACTION_CODE={4}&OPERATION={5}&REPLY_TYPE={6}&MODE={7}&PROCESS_MODE={8}&NB_PAYMENTS={9}",
             FILE_REFERENCE, PaymentPspid, PaymentUserid, PaymentPswd, TRANSACTION_CODE, OPERATION, REPLY_TYPE, Mode, MODE_Check, NB_PAYMENTS);

            TransactionString.Append(parameter);
            return "FILE=" + TransactionString.ToString();
        }
        #endregion

        #region Method :: PayBatchByCreditCard
        public void PayBatchByCreditCard()
        {
            PrepareRequestData();
            LPWebRequest lpWebRequest = new LPWebRequest(this.URL, "POST", this.PostedData);
            this.PaymentBatchTransactionsRecord = new PaymentBatchTransactions();
            this.db.PaymentBatchTransactions.Add(this.PaymentBatchTransactionsRecord);
            this.PaymentBatchTransactionsRecord.StatusId = false;
            this.PaymentBatchTransactionsRecord.CreationDate = DateTime.Now;
            this.PaymentBatchTransactionsRecord.BatchServiceType = this.ServiceId;
            this.PaymentBatchTransactionsRecord.Request_Check = this.PostedData;
            this.db.SaveChanges();
            foreach (BuyOperationInfo buyOperationInfo in this.ListOfBuyOperationInfo)
            {
                var paymentTransaction = this.db.PaymentTransactions.FirstOrDefault(x => x.OrderID == buyOperationInfo.OrderId);
                if (paymentTransaction != null) paymentTransaction.BatchId = this.PaymentBatchTransactionsRecord.Id;
                this.db.SaveChanges();
            }
            try
            {
                this.ResponseText = lpWebRequest.GetResponse();

            }
            catch (Exception ex)
            {
                this.PaymentBatchTransactionsRecord.StatusId = true;
                this.Response.ResponsePaymentBatch.MessageError = ex.InnerException.ToString();
                foreach (BuyOperationInfo buyOperationInfo in this.ListOfBuyOperationInfo)
                {
                    var paymentTransaction = this.db.PaymentTransactions.FirstOrDefault(x => x.OrderID == buyOperationInfo.OrderId);
                    if (paymentTransaction != null) paymentTransaction.StatusID = (int)PaymentStatus.PaymentError;
                    this.db.SaveChanges();
                }
            }
            this.PaymentBatchTransactionsRecord.Response_Check = this.ResponseText;
            this.db.SaveChanges();
            this.Response.ResponsePaymentBatch = XmlUtils.Deserialize<AFU_REPLY>(this.ResponseText, null);
            if (this.Response.ResponsePaymentBatch.FORMAT_CHECK != null)
            {
                this.PaymentBatchTransactionsRecord.Guid = this.Response.ResponsePaymentBatch.FORMAT_CHECK.GUID;
                this.PaymentBatchTransactionsRecord.FileId = this.Response.ResponsePaymentBatch.FORMAT_CHECK.FILEID;
                this.PaymentBatchTransactionsRecord.NumberOfPayments = this.Response.ResponsePaymentBatch.FORMAT_CHECK.SUMMARY.NB_PAYMENTS;
            }
            else
            {
                this.Response.ResponsePaymentBatch.MessageError = "Fail to login in payfort ::user name or password wrong or there is no connection ";
            }
            this.db.SaveChanges();
        }
        #endregion

        #region Method :: ProcessPayFortPatch
        public void ProcessPayFortPatch()
        {
            this.PostedData = string.Format("PFID={0}&PSPID={1}&USERID={2}&PSWD={3}&OPERATION={4}&REPLY_TYPE={5}&MODE={6}&PROCESS_MODE=PROCESS&NB_PAYMENTS={7}",
            this.Response.ResponsePaymentBatch.FORMAT_CHECK.FILEID, PaymentPspid, PaymentUserid, PaymentPswd, OPERATION, REPLY_TYPE, Mode, NB_PAYMENTS);
            LPWebRequest lpWebRequest = new LPWebRequest(this.URL, "POST", this.PostedData);
            this.PaymentBatchTransactionsRecord.Request_Proccess = PostedData;
            this.db.SaveChanges();
            this.ResponseText = lpWebRequest.GetResponse();
            this.PaymentBatchTransactionsRecord.Response_Proccess = this.ResponseText;
            this.db.SaveChanges();
            this.Response.ResponsePaymentBatch = XmlUtils.Deserialize<AFU_REPLY>(this.ResponseText, null);
            if (this.PaymentBatchTransactionsRecord != null)
            {
                this.PaymentBatchTransactionsRecord.RANGE_START = this.Response.ResponsePaymentBatch.PROCESSING.SUMMARY.RANGE_START;
                this.PaymentBatchTransactionsRecord.RANGE_STOP = this.Response.ResponsePaymentBatch.PROCESSING.SUMMARY.RANGE_STOP;
                this.PaymentBatchTransactionsRecord.OK_PAYMENTS = this.Response.ResponsePaymentBatch.PROCESSING.SUMMARY.OK_PAYMENTS;
            }
            db.SaveChanges();
        }
        #endregion

        #endregion

        #region ================= Memory management ==============||

        #region Method :: Dispose
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Method :: Dispose
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {

                if (disposing)
                {
                    db = null;
                    paymentmanagment = null;
                    PaymentTransactionsRecord = null;
                    PostedData = null;

                }
                _disposed = true;
            }
        }
        #endregion

        #endregion

        #region Method :: GetValue
        private static string GetValue(string key)
        {
            var value = ConfigurationManager.AppSettings.Get(key);
            if (value == null)
            {
                value = string.Empty;
                LPLogger.Error(string.Format("cant find key in web config with key name is : <<{0}>>", key));
            }
            return value;
        }
        #endregion


    }


}

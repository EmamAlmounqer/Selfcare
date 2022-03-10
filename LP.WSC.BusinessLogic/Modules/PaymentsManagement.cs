using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using LP.Core.Utilities.Logging;
using LP.Utilities;
using LP.WSC.BusinessLogic.EskaPaymentService;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;

namespace LP.WSC.BusinessLogic.Modules
{


    #region classes for pay fort batch
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class AFU_REPLY
    {
        private AFU_REPLYPROCESSING pROCESSINGField;

        private AFU_REPLYFORMAT_CHECK fORMAT_CHECKField;

        /// <remarks/>
        public AFU_REPLYPROCESSING PROCESSING
        {
            get
            {
                return this.pROCESSINGField;
            }
            set
            {
                this.pROCESSINGField = value;
            }
        }

        /// <remarks/>
        public AFU_REPLYFORMAT_CHECK FORMAT_CHECK
        {
            get
            {
                return this.fORMAT_CHECKField;
            }
            set
            {
                this.fORMAT_CHECKField = value;
            }
        }

        public string MessageError { get; set; }

        public int BatchId { get; set; }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYPROCESSING
    {
        private AFU_REPLYPROCESSINGNC_ERROR[] nC_ERRORField;

        private string fILEIDField;

        private AFU_REPLYPROCESSINGSUMMARY sUMMARYField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("NC_ERROR")]
        public AFU_REPLYPROCESSINGNC_ERROR[] NC_ERROR
        {
            get
            {
                return this.nC_ERRORField;
            }
            set
            {
                this.nC_ERRORField = value;
            }
        }

        /// <remarks/>
        public string FILEID
        {
            get
            {
                return this.fILEIDField;
            }
            set
            {
                this.fILEIDField = value;
            }
        }

        /// <remarks/>
        public AFU_REPLYPROCESSINGSUMMARY SUMMARY
        {
            get
            {
                return this.sUMMARYField;
            }
            set
            {
                this.sUMMARYField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYPROCESSINGNC_ERROR
    {
        private string nCERRORPLUSField;

        private string lINEField;

        private string nCERRORField;

        private string pAYIDField;

        private string oRDERIDField;

        private string nCSTATUSField;

        private string sTATUSField;

        /// <remarks/>
        public string NCERRORPLUS
        {
            get
            {
                return this.nCERRORPLUSField;
            }
            set
            {
                this.nCERRORPLUSField = value;
            }
        }

        /// <remarks/>
        public string LINE
        {
            get
            {
                return this.lINEField;
            }
            set
            {
                this.lINEField = value;
            }
        }

        /// <remarks/>
        public string NCERROR
        {
            get
            {
                return this.nCERRORField;
            }
            set
            {
                this.nCERRORField = value;
            }
        }

        /// <remarks/>
        public string PAYID
        {
            get
            {
                return this.pAYIDField;
            }
            set
            {
                this.pAYIDField = value;
            }
        }

        /// <remarks/>
        public string ORDERID
        {
            get
            {
                return this.oRDERIDField;
            }
            set
            {
                this.oRDERIDField = value;
            }
        }

        /// <remarks/>
        public string NCSTATUS
        {
            get
            {
                return this.nCSTATUSField;
            }
            set
            {
                this.nCSTATUSField = value;
            }
        }

        /// <remarks/>
        public string STATUS
        {
            get
            {
                return this.sTATUSField;
            }
            set
            {
                this.sTATUSField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYPROCESSINGSUMMARY
    {
        private string nB_PAYMENTSField;

        private string oK_PAYMENTSField;

        private string rANGE_STARTField;

        private string rANGE_STOPField;

        /// <remarks/>
        public string NB_PAYMENTS
        {
            get
            {
                return this.nB_PAYMENTSField;
            }
            set
            {
                this.nB_PAYMENTSField = value;
            }
        }

        /// <remarks/>
        public string OK_PAYMENTS
        {
            get
            {
                return this.oK_PAYMENTSField;
            }
            set
            {
                this.oK_PAYMENTSField = value;
            }
        }

        /// <remarks/>
        public string RANGE_START
        {
            get
            {
                return this.rANGE_STARTField;
            }
            set
            {
                this.rANGE_STARTField = value;
            }
        }

        /// <remarks/>
        public string RANGE_STOP
        {
            get
            {
                return this.rANGE_STOPField;
            }
            set
            {
                this.rANGE_STOPField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYFORMAT_CHECK
    {
        private AFU_REPLYFORMAT_CHECKFORMAT_CHECK_ERROR[] fORMAT_CHECK_ERRORField;

        private string fILEIDField;

        private string gUIDField;

        private AFU_REPLYFORMAT_CHECKSUMMARY sUMMARYField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("FORMAT_CHECK_ERROR")]
        public AFU_REPLYFORMAT_CHECKFORMAT_CHECK_ERROR[] FORMAT_CHECK_ERROR
        {
            get
            {
                return this.fORMAT_CHECK_ERRORField;
            }
            set
            {
                this.fORMAT_CHECK_ERRORField = value;
            }
        }

        /// <remarks/>
        public string FILEID
        {
            get
            {
                return this.fILEIDField;
            }
            set
            {
                this.fILEIDField = value;
            }
        }

        /// <remarks/>
        public string GUID
        {
            get
            {
                return this.gUIDField;
            }
            set
            {
                this.gUIDField = value;
            }
        }

        /// <remarks/>
        public AFU_REPLYFORMAT_CHECKSUMMARY SUMMARY
        {
            get
            {
                return this.sUMMARYField;
            }
            set
            {
                this.sUMMARYField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYFORMAT_CHECKFORMAT_CHECK_ERROR
    {
        private string eRRORField;

        private string lINEField;

        private string nCERRORField;

        private string pAYIDField;

        private string oRDERIDField;

        private string nCSTATUSField;

        private string sTATUSField;

        /// <remarks/>
        public string ERROR
        {
            get
            {
                return this.eRRORField;
            }
            set
            {
                this.eRRORField = value;
            }
        }

        /// <remarks/>
        public string LINE
        {
            get
            {
                return this.lINEField;
            }
            set
            {
                this.lINEField = value;
            }
        }

        /// <remarks/>
        public string NCERROR
        {
            get
            {
                return this.nCERRORField;
            }
            set
            {
                this.nCERRORField = value;
            }
        }

        /// <remarks/>
        public string PAYID
        {
            get
            {
                return this.pAYIDField;
            }
            set
            {
                this.pAYIDField = value;
            }
        }

        /// <remarks/>
        public string ORDERID
        {
            get
            {
                return this.oRDERIDField;
            }
            set
            {
                this.oRDERIDField = value;
            }
        }

        /// <remarks/>
        public string NCSTATUS
        {
            get
            {
                return this.nCSTATUSField;
            }
            set
            {
                this.nCSTATUSField = value;
            }
        }

        /// <remarks/>
        public string STATUS
        {
            get
            {
                return this.sTATUSField;
            }
            set
            {
                this.sTATUSField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AFU_REPLYFORMAT_CHECKSUMMARY
    {
        private string nB_PAYMENTSField;

        /// <remarks/>
        public string NB_PAYMENTS
        {
            get
            {
                return this.nB_PAYMENTSField;
            }
            set
            {
                this.nB_PAYMENTSField = value;
            }
        }
    }
    #endregion

    [XmlRootAttribute("ncresponse")]
    public class PaymentResponse
    {
        [XmlAttribute]
        public string orderID { get; set; }

        [XmlAttribute]
        public string PAYID { get; set; }

        [XmlAttribute]
        public string NCSTATUS { get; set; }

        [XmlAttribute]
        public string NCERROR { get; set; }

        [XmlAttribute]
        public string ACCEPTANCE { get; set; }

        [XmlAttribute]
        public string STATUS { get; set; }

        [XmlAttribute]
        public string IPCTY { get; set; }

        [XmlAttribute]
        public string CCCTY { get; set; }

        [XmlAttribute]
        public string ECI { get; set; }

        [XmlAttribute]
        public string CVCCheck { get; set; }

        [XmlAttribute]
        public string AAVCheck { get; set; }

        [XmlAttribute]
        public string VC { get; set; }

        [XmlAttribute]
        public string amount { get; set; }

        [XmlAttribute]
        public string currency { get; set; }

        [XmlAttribute]
        public string PM { get; set; }

        [XmlAttribute]
        public string BRAND { get; set; }

        [XmlAttribute]
        public string NCERRORPLUS { get; set; }

        public string HTML_ANSWER { get; set; }

        private static object XmlElementAttribute(string p)
        {
            throw new NotImplementedException();
        }
    }

    [Serializable]
    public enum PaymentStatus
    {
        Initiated = 1,
        PaymentSent = 2,
        WaitingPINVerification = 3,
        PaymentConfirmed = 4,
        PaymentError = 5,
        PaymentResent = 6,
        PaymentRefunded = 7,
        PaymentRefundRefused = 8,
        PaymentRefundError = 9,
        PaymentDeclined = 10,
        WaitingPINVerification_Extended_IncompleteInvalid = 11,
        WaitingPINVerification_Extended_PaymentUncertain = 12,
        AuthorizeDeletionWaiting = 13,
AuthorisedAndCancelled = 14,
        AuthorDeletionRefused=15,



    }

    [Serializable]
    public enum Services
    {
        BookingNumber = 1,
        OneTimeRecharge = 2,
        RecurrentRecharge = 3,
        ThresholdRecharge = 4,
        subscribBilling = 5,
        PayPostPaidBill = 6,
        IncreaseCreditLimit = 7,
        VerifyCC = 8,
        ExchangePP=9

    }

    public class PaymentsManagement
    {
        #region ................................Members ..............................
        private static string REPLY_TYPE = ConfigurationManager.AppSettings["REPLY_TYPEKey"];
        private static string Mode = ConfigurationManager.AppSettings["ModeKey"];
        private static string PROCESS_MODE_Check = ConfigurationManager.AppSettings["PROCESS_MODE_CHECK_Key"];
        private static string PROCESS_MODE_PROCESS = ConfigurationManager.AppSettings["PROCESS_MODE_PROCESS_Key"];
        private static string FILE_REFERENCE = ConfigurationManager.AppSettings["FILE_REFERENCEKey"];
        private static string TRANSACTION_CODE = ConfigurationManager.AppSettings["TRANSACTION_CODE_Key"];
        private static string OPERATION = ConfigurationManager.AppSettings["OPERATION_Key"];
        private static string NB_PAYMENTS = ConfigurationManager.AppSettings["NB_PAYMENTS_Key"];
        private static string Payment_New_payFort_Request_URl = ConfigurationManager.AppSettings["Payment_New_payFort_Request_URl_Key"];
        private static string Payment_UserType = ConfigurationManager.AppSettings["Payment_UserType_Key"];
        private static string Payment_New_Order_Request_URL = ConfigurationManager.AppSettings["Payment_New_Order_Request_URL"];
        private static string Payment_Maintenance_Order_Request_URL = ConfigurationManager.AppSettings["Payment_Maintenance_Order_Request_URL"];
        private static string querydirect_Request_URL = ConfigurationManager.AppSettings["querydirect_Request_URL"];
        private static string Payment_Passphrase = ConfigurationManager.AppSettings["Payment_Passphrase"];
        private static string Credit_Card_Currency = ConfigurationManager.AppSettings.Get("Credit_Card_Currency");
        private static string Payment_PSPID = ConfigurationManager.AppSettings.Get("Payment_PSPID");
        private static string Payment_PSWD = ConfigurationManager.AppSettings.Get("Payment_PSWD");
        private static string Payment_USERID = ConfigurationManager.AppSettings.Get("Payment_USERID");
        private static string Payment_ACCEPTURL = ConfigurationManager.AppSettings.Get("Payment_ACCEPTURL");
        private static string Payment_DECLINEURL = ConfigurationManager.AppSettings.Get("Payment_DECLINEURL");
        private static string Payment_EXCEPTIONURL = ConfigurationManager.AppSettings.Get("Payment_EXCEPTIONURL");
        static string eskaUserName = ConfigurationManager.AppSettings.Get("WebSelfCareWebServicesUserName");
        static string eskaPassword = ConfigurationManager.AppSettings.Get("WebSelfCareWebServicesPassword");
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        static string IncreaseCreditLimit_Decrease = ConfigurationManager.AppSettings.Get("IncreaseCreditLimit_Decrease");
        static string OPERATION_Key_DES = ConfigurationManager.AppSettings.Get("OPERATION_Key_DES");
        static string REPLY_TYPEKey = ConfigurationManager.AppSettings.Get("REPLY_TYPEKey");

        static string PROCESS_MODE_CHECK_Key = ConfigurationManager.AppSettings.Get("PROCESS_MODE_CHECK_Key");
        static string PROCESS_MODE_PROCESS_Key = ConfigurationManager.AppSettings.Get("PROCESS_MODE_PROCESS_Key");
        static string Payment_New_payFort_Request_URl_Key = ConfigurationManager.AppSettings.Get("Payment_New_payFort_Request_URl_Key");
        static string NB_PAYMENTS_Key = ConfigurationManager.AppSettings.Get("NB_PAYMENTS_Key");
        static string OPERATION_Key = ConfigurationManager.AppSettings.Get("OPERATION_Key");
        static string TRANSACTION_CODE_Key = ConfigurationManager.AppSettings.Get("TRANSACTION_CODE_Key");






        #endregion

        public string GetNewShortGuid()
        {
            string Millisecond = DateTime.Now.Millisecond.ToString();//max length : 4
            string Second = DateTime.Now.Second.ToString();//2
            string Minute = DateTime.Now.Minute.ToString();//2
            string Hour = DateTime.Now.Hour.ToString();//2
            string Day = DateTime.Now.Day.ToString();//2
            string Month = DateTime.Now.Month.ToString();//2
            string Year = DateTime.Now.Year.ToString();//4
            string guid = string.Format("{0}{1}{2}{3}{4}{5}{6}", Month, Minute, Second, Hour, Day, Millisecond, Year);
            string subGuid = Guid.NewGuid().ToString().Substring(0, 30 - guid.Length);
            return guid.ToString() + subGuid;
        }

        public int AddInitialPayment(string MSISDN, string ALIAS, decimal AMOUNT, string Currency, string OrderID, string CardNo, string UserEmail, string UserIP, string BookingCode, string DenominationId)
        {
            PaymentTransactions paymentTransaction;
            try
            {
                string ChannelID = "Web";
                if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                {
                    ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                }
                    //ClientContext.Instance["ChannelID"] ?? "Web";
                using (WSCEntities db = new WSCEntities())
                {
                    paymentTransaction = new PaymentTransactions
                    {
                        CreationDate = DateTime.Now,
                        MSISDN = MSISDN,
                        CardNumber = CardNo,
                        CardALIAS = ALIAS,
                        CardBrand = "",
                        OrderID = OrderID,
                        PaymentID = "",
                        Amount = AMOUNT,
                        Currency = Currency,
                        ServiceID = 1,
                        IsServiceDelivered = false,
                        StatusID = (int)PaymentStatus.Initiated,
                        Response = null,
                        UserIP = UserIP,
                        UserEmail = UserEmail,
                        ErrorID = 0,
                        ErrorDescription = "",
                        RetriesCount = 0,
                        BookingCode = BookingCode,
                        DenominationId = DenominationId,
                        PaymentTypeId = (int)ePaymentTypes.CreditCard,
                        ChannelID= ChannelID
                    };
                    db.PaymentTransactions.Add(paymentTransaction);
                    db.SaveChanges();
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    string er1 = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                          eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        string er2 = string.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
            return paymentTransaction.ID;


            //catch (DbEntityValidationException e)
            //{
            //    foreach (var eve in e.EntityValidationErrors)
            //    {
            //        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
            //            eve.Entry.Entity.GetType().Name, eve.Entry.State);
            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
            //                ve.PropertyName, ve.ErrorMessage);
            //        }
            //    }
            //    throw;
            //}
        }

        public bool AddPaymentHistory(PaymentStatus Status, string Response, int ErrorID, string ErrorDescription, int paymentTransactionId, string request = "")
        {
            //try
            //{

            using (WSCEntities db = new WSCEntities())
            {
                PaymentTransactionsHistory paymentTransactionHistory = new PaymentTransactionsHistory
                {
                    CreationDate = DateTime.Now,
                    StatusID = (int)Status,
                    Response = Response,
                    ErrorID = ErrorID,
                    ErrorDescription = ErrorDescription,
                    PaymentTransactionId = paymentTransactionId,
                    Request = request

                };
                db.PaymentTransactionsHistory.Add(paymentTransactionHistory);
                db.SaveChanges();
            }

            //}
            //catch (DbEntityValidationException e)
            //{
            //    foreach (var eve in e.EntityValidationErrors)
            //    {
            //           Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
            //            eve.Entry.Entity.GetType().Name, eve.Entry.State);
            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
            //                ve.PropertyName, ve.ErrorMessage);
            //        }
            //    }
            //    throw;
            //}

            return true;
        }

        public bool UpdatePayment(string OrderID, int StatusID, string Response, int ErrorID, PaymentResponse paymentResponse, string ALIAS)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (!string.IsNullOrEmpty(paymentResponse.PAYID))
                    paymentTransaction.PaymentID = paymentResponse.PAYID;
                if (!string.IsNullOrEmpty(paymentResponse.BRAND))
                    paymentTransaction.CardBrand = paymentResponse.BRAND;
                paymentTransaction.StatusID = StatusID;
                paymentTransaction.ErrorID = ErrorID;
                paymentTransaction.ErrorDescription = paymentResponse.NCERRORPLUS;
                paymentTransaction.Response = Response;
                paymentTransaction.CardALIAS = ALIAS;

                db.SaveChanges();
            }
            return true;
        }

        public bool UpdateserviceDelivery(string OrderID)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (paymentTransaction != null)
                {
                    paymentTransaction.IsServiceDelivered = true;
                    result = true;
                }
                else
                {
                    result = false;
                }

                db.SaveChanges();
            }
            return result;
        }

        public bool ConfirmPayment(string OrderID)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (paymentTransaction != null)
                {
                    result = true;
                    paymentTransaction.StatusID = (int)PaymentStatus.PaymentConfirmed;
                }
                else
                {
                    result = false;
                }

                db.SaveChanges();
                AddPaymentHistory(PaymentStatus.PaymentConfirmed, "", 0, "", paymentTransaction.ID, string.Empty);
            }
            return result;
        }

        public bool ConfirmPaymentByOrderID(string orderId, WSCEntities db)
        {
            bool isPaymentConfirmed = false;

            var sqlParamOrderParam = new SqlParameter("@OrderID", orderId);
            sqlParamOrderParam.Direction = ParameterDirection.Input;
            var isPaymentConfirmedParam = new SqlParameter("@Result", SqlDbType.Bit);
            isPaymentConfirmedParam.Direction = ParameterDirection.Output;


            db.Database.ExecuteSqlCommand("ConfirmPayment @OrderID, @Result out", sqlParamOrderParam, isPaymentConfirmedParam);

            isPaymentConfirmed = (bool)isPaymentConfirmedParam.Value;
            try
            {
                if (isPaymentConfirmed)
                {
                    var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);
                    AddPaymentHistory(PaymentStatus.PaymentConfirmed, "", 0, "", paymentTransaction.ID, string.Empty);
                }
            }
            catch { }
            return isPaymentConfirmed;
        }

        public PaymentStatus GetPaymentStatus(string OrderID)
        {
            PaymentStatus result = PaymentStatus.Initiated;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (paymentTransaction != null)
                {
                    result = (PaymentStatus)paymentTransaction.StatusID;
                }

                db.SaveChanges();
            }
            return result;
        }

        public CreditCardRegistration GetSavedCardAlias(string RegId)
        {
            int RegIdInt = Convert.ToInt32(RegId);
            using (WSCEntities db = new WSCEntities())
            {
                CreditCardRegistration SavedCard = db.CreditCardRegistration.FirstOrDefault
                              (x => x.RegId == RegIdInt && x.IsActive);
              
                    return SavedCard;
            }
        }

        public PaymentResponse PayByCreditCard(string MSISDN, string ALIAS, decimal AMOUNT, string CardNo, string UserEmail, string UserIP, string BookingCode, string DenominationId, bool addNewPaymentTransaction, ref int paymentTransactionID, string com, string operation = "")
        {
            PaymentTransactions paymentTransaction = null;
            string OrderID = string.Empty;
            string Com = string.Empty;

            if (addNewPaymentTransaction)
            {
                OrderID = GetNewShortGuid();
                paymentTransactionID = AddInitialPayment(MSISDN, ALIAS, AMOUNT, Credit_Card_Currency, OrderID, CardNo, UserEmail, UserIP, BookingCode, DenominationId);
                AddPaymentHistory(PaymentStatus.Initiated, string.Empty, 0, "", paymentTransactionID, "");
            }
            else
            {
                paymentTransaction = GetPaymentTransactionByBookingCode(paymentTransactionID);
                OrderID = paymentTransaction.OrderID;
            }
            int AMOUNT_Updated = Convert.ToInt32(AMOUNT * 100);
            CreditCardInfo creditCardInfo = new CreditCardInfo
            {
                ALIAS = ALIAS,
                //CARDNO = CardNo,
                MSISDN = MSISDN,
                ORDERID = OrderID,
                PSPID = Payment_PSPID,
                PSWD = Payment_PSWD,
                USERID = Payment_USERID
            };

            var request = (HttpWebRequest)WebRequest.Create(Payment_New_Order_Request_URL);

            Com = com;
            //if (!string.IsNullOrEmpty(BookingCode))
            //{
            //    Com = "Number_Booking";
            //}
            //else if(!string.IsNullOrEmpty(DenominationId))
            //{
            //    Com = "Credit_Recharge";
            //}
            //Define new fields
            string Name = string.Empty;
            string CurrentMSISDN = string.Empty;
            string Province = string.Empty;
            Province provObj = new Province();
            string ownerNumber = string.Empty;
            if (com.StartsWith("Number_Booking"))
            {
                Booked_Numbers booked_Numbers;
                using (WSCEntities db = new WSCEntities())
                {
                    booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == BookingCode && x.ReservationStatus != (int)ReservationType.cancel && x.ReservationStatus != (int)ReservationType.autoCancel && x.ReservationStatus != (int)ReservationType.Return);

                    if (booked_Numbers != null)
                    {
                        //provObj = db.Province.FirstOrDefault(x => x.Id == booked_Numbers.Province.Value);

                        //Name = Encoding.UTF8.GetBytes(booked_Numbers.Name).ToHexString();
                        CurrentMSISDN = booked_Numbers.CurrentMSISDN;
                        //Province = booked_Numbers.Province.Value.ToString();
                        Province = booked_Numbers.Province1.EnglishDescription.Replace(" ", "_");//.Province.Value.ToString();// provObj.EnglishDescription;
                    }
                }
            }
            else if (com.StartsWith("Credit_Recharge"))
            {
                //fill fields
                CurrentMSISDN = MSISDN;
            }
            string WebBrowserName = string.Empty;// HttpContext.Current.Request.Browser.Browser;
           
            StringBuilder requestData = PrepareRequestData(creditCardInfo, AMOUNT_Updated, Credit_Card_Currency, UserIP, Com, UserEmail, Name, CurrentMSISDN, Province, WebBrowserName, "Y", string.Empty,operation);
            string requestDataForHash = PrepareRequestDataForHash(creditCardInfo, AMOUNT_Updated, Credit_Card_Currency, UserIP, Com, UserEmail, Name, CurrentMSISDN, Province, WebBrowserName, "Y", string.Empty, operation);

            string SHASIGN = CalculateHash(requestDataForHash);
            requestData.Append("&SHASIGN=");
            requestData.Append(SHASIGN);
            LPLogger.Information(requestData.ToString());
            LPLogger.Information(requestDataForHash);
            var data = Encoding.ASCII.GetBytes(requestData.ToString());

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            var response = (HttpWebResponse)request.GetResponse();

            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

            PaymentResponse paymentResponse = XmlUtils.Deserialize<PaymentResponse>(responseString, null);
            if (Convert.ToInt32(paymentResponse.STATUS) == 46)
            {
                UpdatePayment(OrderID, (int)PaymentStatus.WaitingPINVerification, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.WaitingPINVerification, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }
            else if (Convert.ToInt32(paymentResponse.STATUS) == 9)
            {
                UpdatePayment(OrderID, (int)PaymentStatus.PaymentConfirmed, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.PaymentConfirmed, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }
            //else if (Convert.ToInt32(paymentResponse.STATUS) == 0)
            //{
            //    UpdatePayment(OrderID, UserEmail, UserIP, (int)PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse);
            //    AddPaymentHistory(PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS);
            //}
            else
            {
                UpdatePayment(OrderID, (int)PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }


            return paymentResponse;
        }

        public PaymentResponse PayByCreditCardOffline(string MSISDN, string ALIAS, decimal AMOUNT, string CardNo, string UserEmail, string UserIP, string BookingCode, string DenominationId, bool addNewPaymentTransaction, ref int paymentTransactionID, string com)
        {
            PaymentTransactions paymentTransaction = null;
            string OrderID = string.Empty;
            string Com = string.Empty;

            if (addNewPaymentTransaction)
            {
                OrderID = GetNewShortGuid();
                paymentTransactionID = AddInitialPayment(MSISDN, ALIAS, AMOUNT, Credit_Card_Currency, OrderID, CardNo, UserEmail, UserIP, BookingCode, DenominationId);
                AddPaymentHistory(PaymentStatus.Initiated, string.Empty, 0, "", paymentTransactionID, "");
            }
            else
            {
                paymentTransaction = GetPaymentTransactionByBookingCode(paymentTransactionID);
                OrderID = paymentTransaction.OrderID;
            }
            int AMOUNT_Updated = Convert.ToInt32(AMOUNT * 100);
            CreditCardInfo creditCardInfo = new CreditCardInfo
            {
                ALIAS = ALIAS,
                //CARDNO = CardNo,
                MSISDN = MSISDN,
                ORDERID = OrderID,
                PSPID = Payment_PSPID,
                PSWD = Payment_PSWD,
                USERID = Payment_USERID
            };

            var request = (HttpWebRequest)WebRequest.Create(Payment_New_Order_Request_URL);

            Com = com;
            //if (!string.IsNullOrEmpty(BookingCode))
            //{
            //    Com = "Number_Booking";
            //}
            //else if(!string.IsNullOrEmpty(DenominationId))
            //{
            //    Com = "Credit_Recharge";
            //}
            //Define new fields
            string Name = string.Empty;
            string CurrentMSISDN = string.Empty;
            string Province = string.Empty;
            Province provObj = new Province();
            string ownerNumber = string.Empty;
            if (com.StartsWith("Number_Booking"))
            {
                Booked_Numbers booked_Numbers;
                using (WSCEntities db = new WSCEntities())
                {
                    booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == BookingCode && x.ReservationStatus != (int)ReservationType.cancel && x.ReservationStatus != (int)ReservationType.autoCancel && x.ReservationStatus != (int)ReservationType.Return);

                    if (booked_Numbers != null)
                    {
                        //provObj = db.Province.FirstOrDefault(x => x.Id == booked_Numbers.Province.Value);

                        //Name = Encoding.UTF8.GetBytes(booked_Numbers.Name).ToHexString();
                        CurrentMSISDN = booked_Numbers.CurrentMSISDN;
                        //Province = booked_Numbers.Province.Value.ToString();
                        Province = booked_Numbers.Province1.EnglishDescription.Replace(" ", "_");//.Province.Value.ToString();// provObj.EnglishDescription;
                    }
                }
            }
            else if (com.StartsWith("Credit_Recharge"))
            {
                //fill fields
                CurrentMSISDN = MSISDN;
            }
            string WebBrowserName = string.Empty;// HttpContext.Current.Request.Browser.Browser;
            StringBuilder requestData = PrepareRequestData(creditCardInfo, AMOUNT_Updated, Credit_Card_Currency, UserIP, Com, UserEmail, Name, CurrentMSISDN, Province, WebBrowserName, string.Empty, "9");
            string requestDataForHash = PrepareRequestDataForHash(creditCardInfo, AMOUNT_Updated, Credit_Card_Currency, UserIP, Com, UserEmail, Name, CurrentMSISDN, Province, WebBrowserName, string.Empty, "9");

            string SHASIGN = CalculateHash(requestDataForHash);
            requestData.Append("&SHASIGN=");
            requestData.Append(SHASIGN);
            LPLogger.Information(requestData.ToString());
            LPLogger.Information(requestDataForHash);
            var data = Encoding.ASCII.GetBytes(requestData.ToString());

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            var response = (HttpWebResponse)request.GetResponse();

            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

            PaymentResponse paymentResponse = XmlUtils.Deserialize<PaymentResponse>(responseString, null);
            if (Convert.ToInt32(paymentResponse.STATUS) == 46)
            {
                UpdatePayment(OrderID, (int)PaymentStatus.WaitingPINVerification, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.WaitingPINVerification, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }
            else if (Convert.ToInt32(paymentResponse.STATUS) == 9)
            {
                UpdatePayment(OrderID, (int)PaymentStatus.PaymentConfirmed, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.PaymentConfirmed, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }
            //else if (Convert.ToInt32(paymentResponse.STATUS) == 0)
            //{
            //    UpdatePayment(OrderID, UserEmail, UserIP, (int)PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse);
            //    AddPaymentHistory(PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS);
            //}
            else
            {
                UpdatePayment(OrderID, (int)PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, ALIAS);
                AddPaymentHistory(PaymentStatus.PaymentError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransactionID, requestData.ToString());
            }


            return paymentResponse;
        }
        private PaymentTransactions GetPaymentTransactionByBookingCode(int paymentTransactionID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.ID == paymentTransactionID);
                return paymentTransaction;
            }
        }

        public PaymentResponse RefundByCreditCard(int paymentTransId)
        {
            var paymentTransaction = GetPaymentTransactionById(paymentTransId);
            if (paymentTransaction != null)
            {
                var request = (HttpWebRequest)WebRequest.Create(Payment_Maintenance_Order_Request_URL);

                StringBuilder requestData = PrepareRefundRequestData(paymentTransaction, Credit_Card_Currency);
                string requestDataForHash = PrepareRefundRequestDataForHash(paymentTransaction, Credit_Card_Currency);

                string SHASIGN = CalculateHash(requestDataForHash);
                requestData.Append("&SHASIGN=");
                requestData.Append(SHASIGN);

                var data = Encoding.ASCII.GetBytes(requestData.ToString());

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                var response = (HttpWebResponse)request.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                PaymentResponse paymentResponse = XmlUtils.Deserialize<PaymentResponse>(responseString, null);
                if (Convert.ToInt32(paymentResponse.STATUS) == 81)
                {
                    UpdatePayment(paymentTransaction.OrderID, (int)PaymentStatus.PaymentRefunded, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, paymentTransaction.CardALIAS);
                    AddPaymentHistory(PaymentStatus.PaymentRefunded, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransaction.ID, requestData.ToString());
                }
                else if (Convert.ToInt32(paymentResponse.STATUS) == 83)
                {
                    UpdatePayment(paymentTransaction.OrderID, (int)PaymentStatus.PaymentRefundRefused, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, paymentTransaction.CardALIAS);
                    AddPaymentHistory(PaymentStatus.PaymentRefundRefused, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransaction.ID, requestData.ToString());
                }
                else
                {
                    UpdatePayment(paymentTransaction.OrderID, (int)PaymentStatus.PaymentRefundError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, paymentTransaction.CardALIAS);
                    AddPaymentHistory(PaymentStatus.PaymentRefundError, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransaction.ID, requestData.ToString());
                }
                return paymentResponse;
            }
            else
            {
                return null;
            }
        }

        private string PrepareDeleteAuthRequestDataForHash(PaymentTransactions paymentTransaction)
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("AMOUNT=");
            requestData.Append(Convert.ToInt32(paymentTransaction.Amount) * 100);
            requestData.Append(Payment_Passphrase);

            requestData.Append("OPERATION=");
            requestData.Append(OPERATION_Key_DES);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PAYID=");
            requestData.Append(paymentTransaction.PaymentID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PSPID=");
            requestData.Append(Payment_PSPID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PSWD=");
            requestData.Append(Payment_PSWD);
            requestData.Append(Payment_Passphrase);

            requestData.Append("USERID=");
            requestData.Append(Payment_USERID);
            requestData.Append(Payment_Passphrase);

            return requestData.ToString();
        }
        

        public PaymentResponse DeleteAuthorization(int paymentTransId)
        {
            var paymentTransaction = GetPaymentTransactionByIdForDeleteAuth(paymentTransId);
            if (paymentTransaction != null)
            {
                var request = (HttpWebRequest)WebRequest.Create(Payment_Maintenance_Order_Request_URL);

                StringBuilder requestData = PrepareDeleteAuthRequestData(paymentTransaction);
                string requestDataForHash = PrepareDeleteAuthRequestDataForHash(paymentTransaction);

                string SHASIGN = CalculateHash(requestDataForHash);
                requestData.Append("&SHASIGN=");
                requestData.Append(SHASIGN);

                var data = Encoding.ASCII.GetBytes(requestData.ToString());

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                var response = (HttpWebResponse)request.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                PaymentResponse paymentResponse = XmlUtils.Deserialize<PaymentResponse>(responseString, null);
                if (Convert.ToInt32(paymentResponse.STATUS) == 61)
                {
                    UpdatePayment(paymentTransaction.OrderID, (int)PaymentStatus.AuthorizeDeletionWaiting, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, paymentTransaction.CardALIAS);
                    AddPaymentHistory(PaymentStatus.AuthorizeDeletionWaiting, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransaction.ID, requestData.ToString());
                }
                else
                {
                    UpdatePayment(paymentTransaction.OrderID, (int)PaymentStatus.AuthorDeletionRefused, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse, paymentTransaction.CardALIAS);
                    AddPaymentHistory(PaymentStatus.AuthorDeletionRefused, responseString, Convert.ToInt32(paymentResponse.NCERROR), paymentResponse.NCERRORPLUS, paymentTransaction.ID, requestData.ToString());
                }
                return paymentResponse;
            }
            else
            {
                return null;
            }
        }

        private StringBuilder PrepareDeleteAuthRequestData(PaymentTransactions paymentTransaction)
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("AMOUNT=");
            requestData.Append(Convert.ToInt32(paymentTransaction.Amount) * 100);

            requestData.Append("&OPERATION=");
            requestData.Append(OPERATION_Key_DES);

            requestData.Append("&PAYID=");
            requestData.Append(paymentTransaction.PaymentID);

            requestData.Append("&PSPID=");
            requestData.Append(Payment_PSPID);

            requestData.Append("&PSWD=");
            requestData.Append(Payment_PSWD);

            requestData.Append("&USERID=");
            requestData.Append(Payment_USERID);

            return requestData;
        }

        private string PrepareRefundRequestDataForHash(PaymentTransactions paymentTransaction, string Credit_Card_Currency)
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("AMOUNT=");
            requestData.Append(Convert.ToInt32(paymentTransaction.Amount) * 100);
            requestData.Append(Payment_Passphrase);

            requestData.Append("OPERATION=");
            requestData.Append("RFD");
            requestData.Append(Payment_Passphrase);

            requestData.Append("PAYID=");
            requestData.Append(paymentTransaction.PaymentID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PSPID=");
            requestData.Append(Payment_PSPID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PSWD=");
            requestData.Append(Payment_PSWD);
            requestData.Append(Payment_Passphrase);

            requestData.Append("USERID=");
            requestData.Append(Payment_USERID);
            requestData.Append(Payment_Passphrase);

            return requestData.ToString();
        }


        private StringBuilder PrepareRefundRequestData(PaymentTransactions paymentTransaction, string Credit_Card_Currency)
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("AMOUNT=");
            requestData.Append(Convert.ToInt32(paymentTransaction.Amount) * 100);

            requestData.Append("&OPERATION=");
            requestData.Append("RFD");

            requestData.Append("&PAYID=");
            requestData.Append(paymentTransaction.PaymentID);

            requestData.Append("&PSPID=");
            requestData.Append(Payment_PSPID);

            requestData.Append("&PSWD=");
            requestData.Append(Payment_PSWD);

            requestData.Append("&USERID=");
            requestData.Append(Payment_USERID);

            return requestData;
        }

        private PaymentTransactions GetPaymentTransactionById(int paymentTransId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                PaymentTransactions paymentTransaction = null;
                paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.ID == paymentTransId && (pt.StatusID == (int)PaymentStatus.PaymentConfirmed || pt.StatusID == (int)PaymentStatus.PaymentRefundRefused || pt.StatusID == (int)PaymentStatus.PaymentRefundError));

                return paymentTransaction;
            }
        }

        private PaymentTransactions GetPaymentTransactionByIdForDeleteAuth(int paymentTransId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                PaymentTransactions paymentTransaction = null;
                paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.ID == paymentTransId && (pt.StatusID == (int)PaymentStatus.PaymentConfirmed || pt.StatusID == (int)PaymentStatus.AuthorDeletionRefused ));

                return paymentTransaction;
            }
        }

        private string PrepareRequestDataForHash(CreditCardInfo creditCardInfo, int AMOUNT, string CURRENCY, string UserIP, string COM, string Email, string subscribername, string OWNERTELNO, string OWNERTOWN, string DEVICE, string FLAG3D, string ECI = "", string Operation = "")
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("ACCEPTURL=");
            requestData.Append(Payment_ACCEPTURL);
            requestData.Append(Payment_Passphrase);

            requestData.Append("ALIAS=");
            requestData.Append(creditCardInfo.ALIAS);
            requestData.Append(Payment_Passphrase);

            requestData.Append("AMOUNT=");
            requestData.Append(AMOUNT.ToString());
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(subscribername))
            {
                requestData.Append("CN=");
                requestData.Append(subscribername);
                requestData.Append(Payment_Passphrase);
            }

            requestData.Append("COM=");
            requestData.Append(COM);
            requestData.Append(Payment_Passphrase);



            requestData.Append("CURRENCY=");
            requestData.Append(CURRENCY);
            requestData.Append(Payment_Passphrase);




            requestData.Append("DECLINEURL=");
            requestData.Append(Payment_DECLINEURL);
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(DEVICE))
            {
                requestData.Append("DEVICE=");
                requestData.Append(DEVICE);
                requestData.Append(Payment_Passphrase);
            }

            if (!string.IsNullOrEmpty(ECI))
            {
                requestData.Append("ECI=");
                requestData.Append(ECI);
                requestData.Append(Payment_Passphrase);
            }


            requestData.Append("EMAIL=");
            requestData.Append(Email);
            requestData.Append(Payment_Passphrase);

            requestData.Append("EXCEPTIONURL=");
            requestData.Append(Payment_EXCEPTIONURL);
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(FLAG3D))
            {
                requestData.Append("FLAG3D=");
                requestData.Append("Y");
                requestData.Append(Payment_Passphrase);
            }

            requestData.Append("HTTP_ACCEPT=");
            requestData.Append("*/*");
            requestData.Append(Payment_Passphrase);



            requestData.Append("HTTP_USER_AGENT=");
            requestData.Append("Mozilla/4.0");
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(Operation))
            {
                requestData.Append("OPERATION=");
                requestData.Append(Operation);
                requestData.Append(Payment_Passphrase);
            }

            requestData.Append("ORDERID=");
            requestData.Append(creditCardInfo.ORDERID);
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(OWNERTELNO))
            {
                requestData.Append("OWNERTELNO=");
                requestData.Append(OWNERTELNO);
                requestData.Append(Payment_Passphrase);
            }
            if (!string.IsNullOrEmpty(OWNERTOWN))
            {
                requestData.Append("OWNERTOWN=");
                requestData.Append(OWNERTOWN);
                requestData.Append(Payment_Passphrase);
            }

            requestData.Append("PSPID=");
            requestData.Append(creditCardInfo.PSPID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("PSWD=");
            requestData.Append(creditCardInfo.PSWD);
            requestData.Append(Payment_Passphrase);

            if (!string.IsNullOrEmpty(UserIP))
            {
                requestData.Append("REMOTE_ADDR=");
                requestData.Append(UserIP);
                requestData.Append(Payment_Passphrase);
            }

            requestData.Append("RTIMEOUT=");
            requestData.Append("90");
            requestData.Append(Payment_Passphrase);

            requestData.Append("USERID=");
            requestData.Append(creditCardInfo.USERID);
            requestData.Append(Payment_Passphrase);

            requestData.Append("WIN3DS=");
            requestData.Append("MAINW");
            requestData.Append(Payment_Passphrase);

            //RTIMEOUT

            return requestData.ToString();
        }

        private StringBuilder PrepareRequestData(CreditCardInfo creditCardInfo, int AMOUNT, string CURRENCY, string UserIP, string COM, string Email, string subscribername, string OWNERTELNO, string OWNERTOWN, string DEVICE, string FLAG3D, string ECI = "", string Operation = "")
        {
            StringBuilder requestData = new StringBuilder();
            requestData.Append("ACCEPTURL=");
            requestData.Append(Payment_ACCEPTURL);

            requestData.Append("&ALIAS=");
            requestData.Append(creditCardInfo.ALIAS);

            requestData.Append("&AMOUNT=");
            requestData.Append(AMOUNT.ToString());


            if (!string.IsNullOrEmpty(subscribername))
            {
                requestData.Append("&CN=");
                requestData.Append(subscribername);
            }

            requestData.Append("&COM=");
            requestData.Append(COM);



            requestData.Append("&CURRENCY=");
            requestData.Append(CURRENCY);




            requestData.Append("&DECLINEURL=");
            requestData.Append(Payment_DECLINEURL);

            if (!string.IsNullOrEmpty(DEVICE))
            {
                requestData.Append("&DEVICE=");
                requestData.Append(DEVICE);
            }

            if (!string.IsNullOrEmpty(ECI))
            {
                requestData.Append("&ECI=");
                requestData.Append(ECI);
            }

            requestData.Append("&EMAIL=");
            requestData.Append(Email);

            requestData.Append("&EXCEPTIONURL=");
            requestData.Append(Payment_EXCEPTIONURL);

            if (!string.IsNullOrEmpty(FLAG3D))
            {
                requestData.Append("&FLAG3D=");
                requestData.Append("Y");
            }

            requestData.Append("&HTTP_ACCEPT=");
            requestData.Append("*/*");



            requestData.Append("&HTTP_USER_AGENT=");
            requestData.Append("Mozilla/4.0");

            if (!string.IsNullOrEmpty(Operation))
            {
                requestData.Append("&OPERATION=");
                requestData.Append(Operation);
            }

            requestData.Append("&ORDERID=");
            requestData.Append(creditCardInfo.ORDERID);

            if (!string.IsNullOrEmpty(OWNERTELNO))
            {
                requestData.Append("&OWNERTELNO=");
                requestData.Append(OWNERTELNO);
            }
            if (!string.IsNullOrEmpty(OWNERTOWN))
            {
                requestData.Append("&OWNERTOWN=");
                requestData.Append(OWNERTOWN);
            }
            requestData.Append("&PSPID=");
            requestData.Append(creditCardInfo.PSPID);

            requestData.Append("&PSWD=");
            requestData.Append(creditCardInfo.PSWD);

            if (!string.IsNullOrEmpty(UserIP))
            {
                requestData.Append("&REMOTE_ADDR=");
                requestData.Append(UserIP);
            }

            requestData.Append("&RTIMEOUT=");
            requestData.Append("90");

            requestData.Append("&USERID=");
            requestData.Append(creditCardInfo.USERID);

            requestData.Append("&WIN3DS=");
            requestData.Append("MAINW");

            return requestData;
        }

        public string CalculateHash(string postData)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(postData);

            var sha1 = SHA1.Create();
            byte[] hashBytes = sha1.ComputeHash(bytes);

            // return Convert.ToBase64String(hashBytes);
            return HexStringFromBytes(hashBytes);
        }

        public static string HexStringFromBytes(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }

        //private CreditCardInfo GetCreditCardInfoByAlias(string MSISDN, string ALIAS)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var creditCardRegistration = db.CreditCardRegistration.FirstOrDefault(ccr => ccr.MSISDN == MSISDN && ccr.ALIAS == ALIAS);
        //        if (creditCardRegistration != null)
        //        {
        //            CreditCardInfo creditCardInfo = new CreditCardInfo()
        //            {
        //                MSISDN = creditCardRegistration.MSISDN,
        //                ORDERID = creditCardRegistration.ORDERID,
        //                PSPID = creditCardRegistration.PSPID,
        //                PSWD = creditCardRegistration.PSWD,
        //                USERID = creditCardRegistration.USERID,
        //                ALIAS = creditCardRegistration.ALIAS,
        //                CARDNO = creditCardRegistration.CARDNO
        //            };

        //            return creditCardInfo;
        //        }
        //        else
        //            return null;
        //    }
        //}

        public string GetDenominationID(string orderId)
        {
            using (WSCEntities db = new WSCEntities())
            {

                PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);

                if (paymentTransaction != null)
                {
                    return paymentTransaction.DenominationId;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public string GetBookingCode(string orderId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);

                if (paymentTransaction != null)
                {
                    var bookedNumbers = db.Booked_Numbers.FirstOrDefault(bn => bn.PaymentTransactionId == paymentTransaction.ID);
                    //return paymentTransaction.BookingCode;
                    return bookedNumbers.NumberBookingCode;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        #region Method :: GetPaymentTransactionByOrderId
        public PaymentTransactions GetPaymentTransactionByOrderId(string orderId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);

                return paymentTransaction;
            }
        }
        #endregion

        public string GetMSISDN(string orderId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);

                if (paymentTransaction != null)
                {
                    return paymentTransaction.MSISDN;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public bool PaymentFailed(string OrderID)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (paymentTransaction != null)
                {
                    result = true;
                    paymentTransaction.StatusID = (int)PaymentStatus.PaymentError;
                }
                else
                {
                    result = false;
                    //return order id not exist errror
                }

                db.SaveChanges();
            }
            return result;
        }

        public bool PaymentDeclined(string OrderID)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == OrderID);
                if (paymentTransaction != null)
                {
                    try
                    {
                        result = true;
                        paymentTransaction.StatusID = (int)PaymentStatus.PaymentDeclined;
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        result = false;
                    }
                }
                else
                {
                    result = false;
                    //return order id not exist errror
                }


            }
            return result;
        }

        internal bool IsPaymentProcessed(Booked_Numbers booked_number)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                //var bookingNumber = db.Booked_Numbers.FirstOrDefault(bn => bn.NumberBookingCode == bookingCode);
                PaymentTransactions paymentTransaction = null;
                if (booked_number != null && booked_number.PaymentTransactionId != null)
                    paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.ID == booked_number.PaymentTransactionId && (pt.StatusID == (int)PaymentStatus.WaitingPINVerification || pt.StatusID == (int)PaymentStatus.PaymentConfirmed));
                if (paymentTransaction != null)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

                db.SaveChanges();
            }
            return result;
        }

        //private PaymentResponse SendWebRequestToPayfort(string requestData)
        //{

        //    LPWebRequest lpWebRequest = new LPWebRequest(Payment_New_payFort_Request_URl, "POST", requestData);
        //    string Response = lpWebRequest.GetResponse();
        //    PaymentResponse obj = XmlUtils.Deserialize<PaymentResponse>(Response, null);
        //    return obj;
        //}
        public AFU_REPLY PayBatchByCreditCard(List<BuyOperationInfo> lstBuyOperationInfo)
        {
            string dataposted = CreateTransactionString(lstBuyOperationInfo);
            LPWebRequest LPWebRequest = new LPWebRequest(Payment_New_payFort_Request_URl, "POST", dataposted);
            string response = LPWebRequest.GetResponse();
            AFU_REPLY obj = XmlUtils.Deserialize<AFU_REPLY>(response, null);
            PaymentBatchTransactions paymentBatchTransactions = new PaymentBatchTransactions();
            using (WSCEntities db = new WSCEntities())
            {
                if (obj.FORMAT_CHECK != null)
                {
                    paymentBatchTransactions.Guid = obj.FORMAT_CHECK.GUID;
                    paymentBatchTransactions.FileId = obj.FORMAT_CHECK.FILEID;
                    paymentBatchTransactions.NumberOfPayments = obj.FORMAT_CHECK.SUMMARY.NB_PAYMENTS;
                    paymentBatchTransactions.Response_Check = response;


                }
                else
                {
                    paymentBatchTransactions.Response_Check = dataposted;
                    obj.MessageError = "Fail to login in payfort ::user name or password wrong or there is no connection ";
                }
                paymentBatchTransactions.CreationDate = DateTime.Now;
                db.PaymentBatchTransactions.Add(paymentBatchTransactions);
                db.SaveChanges();
                obj.BatchId = paymentBatchTransactions.Id;
                paymentBatchTransactions.Request_Check = dataposted;
                paymentBatchTransactions.StatusId = false;
                foreach (BuyOperationInfo buyOperationInfo in lstBuyOperationInfo)
                {
                    var paymentTransaction = db.PaymentTransactions.FirstOrDefault(x => x.OrderID == buyOperationInfo.OrderId);
                    paymentTransaction.BatchId = paymentBatchTransactions.Id;
                    db.SaveChanges();

                }
            }
            return obj;
        }

        public bool CheckAndDeleteExpiredCreditCard(CreditCardRegistration creditCard , WSCEntities db)
        {
            if (creditCard != null)
            {
                CreditManagement.CreditManagement CreditManagementObj = new CreditManagement.CreditManagement();

                if (creditCard.ExpiryDate < DateTime.Now)
                {
                    CreditManagementObj.UnRegisterOldCreditCard(Convert.ToInt32(creditCard.RegId), db, -99);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        public bool DeleteAlias(string Alias)
        {
            try
            {
                AFU_REPLY AFU_REPLYobj = new AFU_REPLY();
                string FileId = string.Empty;
                bool RESULT = CheckAliasToDelete(Alias, out FileId, ref AFU_REPLYobj);

                if (AFU_REPLYobj.MessageError == null && !string.IsNullOrEmpty(AFU_REPLYobj.FORMAT_CHECK.GUID))
                {
                    StringBuilder TransactionString = new StringBuilder();

                    WebRequest request = WebRequest.Create(Payment_New_payFort_Request_URl_Key);

                    string parameter = string.Format("PFID={0}&PSPID={1}&USERID={2}&PSWD={3}&OPERATION={4}&REPLY_TYPE={5}&MODE={6}&PROCESS_MODE={7}&NB_PAYMENTS={8}",
                    FileId, Payment_PSPID, Payment_USERID, Payment_PSWD, OPERATION_Key, REPLY_TYPEKey, Mode, PROCESS_MODE_PROCESS_Key, NB_PAYMENTS_Key);
                    TransactionString.Append(parameter);

                    string req = TransactionString.ToString();
                    var data = Encoding.ASCII.GetBytes(req.ToString());

                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.ContentLength = data.Length;

                    using (var stream = request.GetRequestStream())
                    {
                        stream.Write(data, 0, data.Length);
                    }

                    var response = (HttpWebResponse)request.GetResponse();

                    var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                    AFU_REPLYobj = XmlUtils.Deserialize<AFU_REPLY>(responseString, null);
                    if (AFU_REPLYobj.PROCESSING.NC_ERROR == null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex){
                LPLogger.Error(string.Format("error while deleting <<<< {0} >>>> ALIAS from PAYFORT , Exception <<<< {1} >>>> ", Alias, ex.ToString()));
                return false;
            }
        }
        public void SaveCreditCard(WSCEntities db, string ALIAS, int RegId)
        {   
            CreditCardRegistration ValidCreditCard = db.CreditCardRegistration.FirstOrDefault(x => x.ALIAS == ALIAS && x.RegId == RegId);
            if (ValidCreditCard != null)
            {
                ValidCreditCard.IsActive = true;
                List<CreditCardRegistration> InValidCreditCardList = db.CreditCardRegistration.Where(x => x.RegId == RegId && x.IsActive==true && x.ID != ValidCreditCard.ID).ToList();
                foreach (CreditCardRegistration item in InValidCreditCardList)
                {

                    DeleteAlias(item.ALIAS);
                    item.IsActive = false;
                }

                db.SaveChanges();
            }
        }
        private bool CheckAliasToDelete(string Alias, out string FileId, ref AFU_REPLY AFU_REPLYobj)
        {
            bool RESULT = false;

            FileId = string.Empty;

            StringBuilder TransactionString = new StringBuilder();

            string tranasaction = string.Format("{0};{1};;;;;;%0D%0A", "DELALIAS", Alias);
            TransactionString.Append(tranasaction);

            string parameter = string.Format("&FILE_REFERENCE={0}&PSPID={1}&USERID={2}&PSWD={3}&TRANSACTION_CODE={4}&OPERATION={5}&REPLY_TYPE={6}&MODE={7}&PROCESS_MODE={8}&NB_PAYMENTS={9}",
            Guid.NewGuid().ToString()
            , Payment_PSPID, Payment_USERID, Payment_PSWD, TRANSACTION_CODE_Key, OPERATION_Key, REPLY_TYPEKey, Mode, PROCESS_MODE_CHECK_Key, NB_PAYMENTS_Key);

            TransactionString.Append(parameter);


            string req = "FILE=" + TransactionString.ToString();

            WebRequest request = WebRequest.Create("https://secure.payfort.com/ncol/test/AFU_agree.asp");
            var data = Encoding.ASCII.GetBytes(req.ToString());

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            var response = (HttpWebResponse)request.GetResponse();

            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();


            AFU_REPLYobj = XmlUtils.Deserialize<AFU_REPLY>(responseString, null);

            if (AFU_REPLYobj.FORMAT_CHECK != null)
            {

                FileId = AFU_REPLYobj.FORMAT_CHECK.FILEID;
                RESULT = true;
            }

            return RESULT;
        }


        public AFU_REPLYPROCESSING ProcessPayFortPatch(string fileId)
        {
            string PostedData = string.Format("PFID={0}&PSPID={1}&USERID={2}&PSWD={3}&OPERATION={4}&REPLY_TYPE={5}&MODE={6}&PROCESS_MODE=PROCESS&NB_PAYMENTS={7}",
            fileId, Payment_PSPID, Payment_USERID, Payment_PSWD, OPERATION, REPLY_TYPE, Mode, NB_PAYMENTS);
            LPWebRequest LPWebRequest = new LPWebRequest(Payment_New_payFort_Request_URl, "POST", PostedData);
            string response = LPWebRequest.GetResponse();
            AFU_REPLY obj = XmlUtils.Deserialize<AFU_REPLY>(response, null);
            string FileId = obj.PROCESSING.FILEID;
            using (WSCEntities db = new WSCEntities())
            {
                PaymentBatchTransactions paymentBatchTransactions = db.PaymentBatchTransactions.Where(x => x.FileId == fileId).FirstOrDefault();
                if (paymentBatchTransactions != null)
                {
                    paymentBatchTransactions.Response_Proccess = response;
                    paymentBatchTransactions.RANGE_START = obj.PROCESSING.SUMMARY.RANGE_START;
                    paymentBatchTransactions.RANGE_STOP = obj.PROCESSING.SUMMARY.RANGE_STOP;
                    paymentBatchTransactions.OK_PAYMENTS = obj.PROCESSING.SUMMARY.OK_PAYMENTS;
                    paymentBatchTransactions.Request_Proccess = PostedData;
                }
                db.SaveChanges();
            }
            return obj.PROCESSING;
        }
        public PaymentResponse CheckDirectLink(string PAYId, int PaymentTransactionID)
        {
            string PostedData = string.Format("PSPID={0}&USERID={1}&PSWD={2}&PAYID={3}", Payment_PSPID, Payment_USERID, Payment_PSWD, PAYId);
            LPWebRequest LPWebRequest = new LPWebRequest(querydirect_Request_URL, "POST", PostedData);
            string response = LPWebRequest.GetResponse();

            PaymentResponse res = XmlUtils.Deserialize<PaymentResponse>(response, null);
            switch (res.STATUS)
            {
                case "9":
                    AddPaymentHistory(PaymentStatus.PaymentConfirmed, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, PaymentTransactionID, PostedData);
                    break;
                case "2":
                case "93":
                    AddPaymentHistory(PaymentStatus.PaymentDeclined, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, PaymentTransactionID, PostedData);
                    break;
                case "0":
                    AddPaymentHistory(PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, PaymentTransactionID, PostedData);
                    break;
                case "92":
                    AddPaymentHistory(PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, PaymentTransactionID, PostedData);
                    break;

            }
            return res;

        }
        public PaymentResponse CheckDirectLinkByOrderId(string orderid, int paymentTransactionId)
        {
            string PostedData = string.Format("PSPID={0}&USERID={1}&PSWD={2}&ORDERID={3}", Payment_PSPID, Payment_USERID, Payment_PSWD, orderid);
            LPWebRequest LPWebRequest = new LPWebRequest(querydirect_Request_URL, "POST", PostedData);
            string response = LPWebRequest.GetResponse();
            PaymentResponse res = XmlUtils.Deserialize<PaymentResponse>(response, null);
            switch (res.STATUS)
            {
                case "9":
                    AddPaymentHistory(PaymentStatus.PaymentConfirmed, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, paymentTransactionId, PostedData);
                    break;
                case "2":
                case "93":
                    AddPaymentHistory(PaymentStatus.PaymentDeclined, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, paymentTransactionId, PostedData);
                    break;
                case "0":
                    AddPaymentHistory(PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, paymentTransactionId, PostedData);
                    break;
                case "92":
                    AddPaymentHistory(PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain, response, Convert.ToInt32(string.IsNullOrEmpty(res.NCERROR) ? "0" : res.NCERROR), res.NCERRORPLUS, paymentTransactionId, PostedData);
                    break;

            }
            return res;
        }
        private string CreateTransactionString(List<BuyOperationInfo> lstbuyOperationInfo)
        {
            NB_PAYMENTS = lstbuyOperationInfo.Count.ToString();
            StringBuilder TransactionString = new StringBuilder();
            foreach (BuyOperationInfo buyOperationInfo in lstbuyOperationInfo)
            {
                string tranasaction = string.Format("{0};{1};;;;{2};{3};;;{4};;;;;;;{5};;;;;;;;;;;;;;;;;;9;%0D%0A",
               (Convert.ToInt32(buyOperationInfo.AMOUNT) * 1000).ToString(), Credit_Card_Currency, buyOperationInfo.OrderId, buyOperationInfo.OrderDescription,
               OPERATION, buyOperationInfo.ALIAS);
                TransactionString.Append(tranasaction);
            }
            string parameter = string.Format("&FILE_REFERENCE={0}&PSPID={1}&USERID={2}&PSWD={3}&TRANSACTION_CODE={4}&OPERATION={5}&REPLY_TYPE={6}&MODE={7}&PROCESS_MODE={8}&NB_PAYMENTS={9}",
             FILE_REFERENCE, Payment_PSPID, Payment_USERID, Payment_PSWD, TRANSACTION_CODE, OPERATION, REPLY_TYPE, Mode, PROCESS_MODE_Check, NB_PAYMENTS);

            TransactionString.Append(parameter);
            return "FILE=" + TransactionString.ToString();
        }

        //#region    Method :: EskaPayment


        //public EskaCrmResponse EskaPayment(string Msisdn, decimal amount)
        //{
        //    System.Xml.XmlNode result;
        //    using (var eskaVmNobillApIs = new PaymentsWS())
        //    {
        //        result = eskaVmNobillApIs.Payments(Msisdn, amount, "", "", eskaUserName, eskaPassword);
        //    }
        //    string request = string.Format("request Parameters IncreaseCreditLimit phoneNo={0},Amount={1}, UserName={2}, Password={3}",
        //                               Msisdn, amount,  eskaUserName, eskaPassword);
        //    int  ID = AddEskaPaymentHistory(Msisdn, "Payments", "Payments", request);
        //    result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + result.InnerXml + "</CRMResponse>";
        //    var crmResponseObj = XmlUtils.Deserialize<EskaCrmResponse>(result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as EskaCrmResponse;
        //    using (WSCEntities db= new WSCEntities())
        //    {
        //        var paymentlog = db.CRM_LogTransaction.FirstOrDefault(x=>x.ID==ID);
        //        paymentlog.Response = result.InnerXml;
        //        db.SaveChanges();
        //    }
        //    return crmResponseObj;
        //}
        //#endregion

        #region    Method :: IncreaseCreditLimitByCardEskaPayment


        public EskaCrmResponse IncreaseCreditLimitByCardEskaPayment(string Msisdn, decimal amount, string OperationType)
        {
            if (!Msisdn.StartsWith(COUNTRY_CODE))
            {
                Msisdn = COUNTRY_CODE + Msisdn;
            }
            int ID;
            string request = string.Format("request Parameters IncreaseCreditLimit phoneNo={0},Amount={1},OperationType={2}, UserName={3}, Password={4}",
                                          Msisdn, amount, OperationType, eskaUserName, eskaPassword);
            UpdateOOBUA.OOBUAOperationType OperationTypeVal = UpdateOOBUA.OOBUAOperationType.Decrease;
            if (OperationType == IncreaseCreditLimit_Decrease)
            {
                OperationTypeVal = UpdateOOBUA.OOBUAOperationType.Decrease;
            }
            else
            {
                OperationTypeVal = UpdateOOBUA.OOBUAOperationType.Increase;
            }
            ID = AddEskaPaymentHistory(Msisdn, "IncreaseCreditLimit", "IncreaseCreditLimit", request);
            EskaCrmResponse CRMResponseObj = new EskaCrmResponse();
            using (UpdateOOBUA.UpdateOOBUAWSSoapClient Client = new UpdateOOBUA.UpdateOOBUAWSSoapClient())
            {
                System.Xml.XmlNode Result = Client.UpdateOOBUA(Msisdn, amount, OperationTypeVal, eskaUserName, eskaPassword);
                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    CRM_LogTransactionObj.Response = Result.InnerXml;
                    context.SaveChanges();
                    Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                    CRMResponseObj = XmlUtils.Deserialize<EskaCrmResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as EskaCrmResponse;
                    return CRMResponseObj;
                }
            }
        }

        private int AddEskaPaymentHistory(string Msisdn, string servicename, string MethodName, string request, string response = "")
        {
            int ID;
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = servicename;
                CRM_LogTransactionObj.MethodName = MethodName;
                CRM_LogTransactionObj.MSISDN = Msisdn;
                CRM_LogTransactionObj.Request = request;
                CRM_LogTransactionObj.Response = response;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            return ID;
        }
        #endregion

        public void AddTransactionLog(string orderId, string status)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var paymentTransaction = GetPaymentTransactionByOrderId(orderId);

                    if (status == "9")
                        AddPaymentHistory(PaymentStatus.PaymentConfirmed, string.Format("OrderID:{0}, Status:{1}", orderId, status), 0, "", paymentTransaction.ID, "");
                    if (status == "2")
                        AddPaymentHistory(PaymentStatus.PaymentDeclined, string.Format("OrderID:{0}, Status:{1}", orderId, status), 0, "", paymentTransaction.ID, "");
                    if (status == "6")
                        AddPaymentHistory(PaymentStatus.AuthorisedAndCancelled, string.Format("OrderID:{0}, Status:{1}", orderId, status), 0, "", paymentTransaction.ID, "");
                    if (status == "63")
                        AddPaymentHistory(PaymentStatus.AuthorizeDeletionWaiting, string.Format("OrderID:{0}, Status:{1}", orderId, status), 0, "", paymentTransaction.ID, "");
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }

        }
    }

    #region Class :: class LPWebRequest

    public class LPWebRequest
    {
        private WebRequest request;
        private Stream dataStream;

        public string Status { get; set; }

        public LPWebRequest(string url)
        {
            request = WebRequest.Create(url);
        }

        public LPWebRequest(string url, string method)
            : this(url)
        {
            if (method.Equals("GET") || method.Equals("POST"))
            {
                // Set the Method property of the request to POST.
                request.Method = method;
            }
            else
            {
                throw new Exception("Invalid Method Type");
            }
        }

        public LPWebRequest(string url, string method, string data)
            : this(url, method)
        {
            byte[] byteArray = Encoding.ASCII.GetBytes(data);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
        }
        //public LPWebRequest(string url, string method, string data,SortedList headersandfootersList )
        //    : this(url, method,data)
        //{
        //    foreach (DictionaryEntry item in headersandfootersList)
        //    {
        //        request.Headers.Add(item.Key.ToString(),item.Value.ToString());
        //    }
        //}
        public string GetResponse()
        {
            WebResponse response = request.GetResponse();
            this.Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();
            return responseFromServer;
        }
    }

    #endregion Class :: class LPWebRequest

    public enum eECI
    {
        Swiped = 0,
        ManuallykeyedMotoCardNotPresent = 1,
        RecurringFromMoto = 2,
        Instalmentpayments = 3,
        Manuallykeyedcardpresent = 4,
        EcommercewithSsLencryption = 7,
        Recurringfromecommerce = 9
    }

    public enum eOperation
    {
        CheckStatusByOrderId = 0,
        CheckStatusByPaymentId = 1,
        PayByBatch = 3,
        PayByBatchProccess = 4,
        Eci7 = 7,
        Eci9 = 9,

    }

    [Serializable]
    [XmlRoot("CRMResponse")]
    public class EskaCrmResponse
    {
        [XmlElement("WebServiceName")]
        public string WebServiceName { get; set; }
        [XmlElement("WebServiceMethodName")]
        public string WebServiceMethodName { get; set; }
        [XmlElement("ErrorCode")]
        public string ErrorCode { get; set; }
        [XmlElement("ErrorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement("ResultValue")]
        public string ResultValue { get; set; }
    }

}

//**********************************************************************************//
//*Class Name    :  CreditManagement.cs                                            *//
//*Created By    :  Osama alkhalaf [abu zaid]                                      *//
//*Creation Date  :  14/07/2014                                                    *//
//*Comment       : BusinessClasses in  LP.WSC.BusinessServices                     *//
//**********************************************************************************//

#region ============ Definition ===============
using System;
using System.Web;
using LP.Core.Utilities.Logging;
using LP.Utilities;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml;
using System.Runtime.InteropServices;
using Denomination = LP.WSC.DataContracts.Denomination;
using System.Data.SqlClient;
using System.Data;

#endregion

namespace LP.WSC.BusinessLogic.Modules.CreditManagement
{
    //public class CMBlockingInfo
    //{
    //    public int AttemptNumbers { get; set; }
    //    public string APIName { get; set; }
    //    public DateTime FirstAttemptTime { get; set; }
    //    public string MSISDN { get; set; }
    //    public bool IsBlocked { get; set; }
    //    public DateTime BlockTime { get; set; }

    //}

    public class CreditManagement : IDisposable
    {
        #region -----------------DeConstructor -----------------||
        ~CreditManagement()
        {
            Dispose(false);
        }
        #endregion

        #region Enums of CreditManagement (2)

        private enum Activation
        {
            Active = 1,
            deactivate = 0
        }

        private enum IDNumberResultStatus
        {
            SUCCESS = 0,
            ID_IS_NOT_MATCHED = 1,
            CIVIL_ID_IS_NOT_ATCHING = 2,
            UNKNOWN_ERROR = 3,
        }

        #endregion Enums of CreditManagement (2)

        #region Members of CreditManagement (8)
        private static readonly string CountryCode = GetValue("COUNTRY_CODE");
        private static readonly string ServiceCsCreditTransfer = GetValue("SERVICE_CS_CREDIT_TRANSFER");
        private static readonly string ServiceCsCreditTransferPin = GetValue("SERVICE_CS_CREDIT_TRANSFER_PIN");
        private static readonly string WebSelfCareWebServicesUserName = GetValue("WebSelfCareWebServicesUserName");
        private static readonly string WebSelfCareWebServicesPassword = GetValue("WebSelfCareWebServicesPassword");
        private static readonly string IncreaseCreditLimitIncrease = GetValue("IncreaseCreditLimit_Increase");
        private static readonly string IncreaseCreditLimitDecrease = GetValue("IncreaseCreditLimit_Decrease");
        private static readonly string YouSaveUrl = GetValue("YouSaveURL");
        private static readonly string PaymentsWebMethodURL = GetValue("PaymentsWebMethodURL");
        private static readonly string UpdateOOBUAMethodURL = GetValue("UpdateOOBUAMethodURL");
        private static readonly string CrmValidResult = GetValue("CRMValidResult");
        private static readonly string ServiceCsLowBalanceWarningActive = GetValue("SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE");
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");


       // private static List<CMBlockingInfo> CMBlockingInfoList = new List<CMBlockingInfo>();

        private int BlockingDurationForGetVoucherDenomination_in_hour = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BlockingDurationForGetVoucherDenomination_in_hour") ?? "10");
        private int MaxNumberOfAttemptsForGetVoucherDenomination = Convert.ToInt32(ConfigurationManager.AppSettings.Get("MaxNumberOfAttemptsForGetVoucherDenomination") ?? "10");
        private int DurationForMaxNumberOfAttemptsForGetVoucherDenomination_in_hour = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DurationForMaxNumberOfAttemptsForGetVoucherDenomination_in_hour") ?? "10");

        private int BlockingDurationForRechargeByVoucher_in_hour = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BlockingDurationForRechargeByVoucher_in_hour") ?? "10");
        private int MaxNumberOfAttemptsForRechargeByVoucher = Convert.ToInt32(ConfigurationManager.AppSettings.Get("MaxNumberOfAttemptsForRechargeByVoucher") ?? "10");
        private int DurationForMaxNumberOfAttemptsForRechargeByVoucher_in_hour = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DurationForMaxNumberOfAttemptsForRechargeByVoucher_in_hour") ?? "10");

        private string ENABLE_Check_GetVoucherDenomination_ToBlock = ConfigurationManager.AppSettings.Get("ENABLE_Check_GetVoucherDenomination_ToBlock");
        private string ENABLE_Check_RechargeByVoucher_ToBlock = ConfigurationManager.AppSettings.Get("ENABLE_Check_RechargeByVoucher_ToBlock");

        private string CreditCardVerificationAmount = GetValue("CreditCardVerificationAmount").Trim();
        private string OPERATION_Key_RES = ConfigurationManager.AppSettings.Get("OPERATION_Key_RES");

        private ValidationMsg validationMsg;
        private bool _disposed = false;
        #endregion Members of CreditManagement (8)

        #region Methods :: AdjustAccountBalance

        public int AdjustAccountBalance(string MSISDN, int DenomnationID)
        {
            int response = 1;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "AdjustAccountBalance"))
            {
                return 22;
            }
            LP.WSC.DataAccess.Denomination denominationResult = null;
            using (WSCEntities context = new WSCEntities())
            {
                denominationResult = context.Denomination.FirstOrDefault(x => x.Id == DenomnationID);
            }
            if (denominationResult != null)
            {
                response = CreditManagementAPIs.AccountAdjustment(MSISDN, Convert.ToDecimal(denominationResult.Value),
                    Guid.NewGuid().ToString(), denominationResult.Adjustment_Reason, denominationResult.Adjustment_Type);
            }
            return response;
        }

        #endregion

        #region Method :: CalculateHash

        //private string CalculateHash(string postData)
        //{
        //    postData = postData.Replace("&", "");

        //    byte[] postData_Bytes = System.Text.Encoding.UTF8.GetBytes(postData);
        //    var sha1 = System.Security.Cryptography.SHA1.Create();

        //    byte[] hash_Bytes = sha1.ComputeHash(postData_Bytes);

        //    return System.Text.Encoding.UTF8.GetString(hash_Bytes);
        //}

        #endregion

        #region Method :: ChangeVirginPin

        public int ChangeVirginPin(string MSISDN, string pin)
        {
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "ChangeVirginPin"))
            {
                return 22;
            }
            int result = CommonAPIs.ModifyCustomerService(MSISDN, ServiceCsCreditTransfer, ServiceCsCreditTransferPin, pin);
            return result;
        }

        #endregion

        #region ====================== Payment Method ======================


        #region Method :: OneTimeRechargeByCard

        public OneTimeRechargeResults OneTimeRechargeByCard(string MSISDN, string alias, string denominationID, string DestinationIdNumber, bool useSavedCard, out int responseCode)
        {
            int price = 0;
            var oneTimeRecharge = new OneTimeRechargeResults();
            SubscribtionData subscribtionDetails = null;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "OneTimeRechargeByCard"))
            {
                responseCode = 22;
                return oneTimeRecharge;
            }

            if (!string.IsNullOrEmpty(DestinationIdNumber))
            {
                IDNumberResultStatus IDNumberResult = GetIDNumber(MSISDN, DestinationIdNumber);
                switch (IDNumberResult)
                {
                    case IDNumberResultStatus.CIVIL_ID_IS_NOT_ATCHING:
                        responseCode = 10;
                        return oneTimeRecharge;

                    case IDNumberResultStatus.ID_IS_NOT_MATCHED:
                        responseCode = 11;
                        return oneTimeRecharge;

                    case IDNumberResultStatus.UNKNOWN_ERROR:
                        responseCode = 12;
                        return oneTimeRecharge;
                }
            }

            string msisdn = MSISDN.Remove(0, 3);
            NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
            if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null && subscribtionDetails.subscriptiontype.ToLower().Contains("postpaid"))
            {
                responseCode = 23;
                return oneTimeRecharge;
            }
            string emailAddresss = ClientContext.Instance["Email"];
            if (string.IsNullOrEmpty(emailAddresss))
            {
                CustomerData customerDetails = null;
                int response = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDetails);
                emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                var paymentsManagement = new PaymentsManagement();
                int paymentTransactionId = 0;
                const bool addNewPaymentTransaction = true;
                string cardNum = string.Empty;
                string userIp = HttpContext.Current.Items["UserIP"].ToString();
                using (WSCEntities db = new WSCEntities())
                {
                    int denomnationIdint = Convert.ToInt32(denominationID);
                    var denominationResult = db.Denomination.FirstOrDefault(x => x.Id == denomnationIdint);
                    if (denominationResult != null)
                    {
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            DenominationId = Convert.ToInt32(denominationID),
                            MSISDN = msisdn,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();
                        if (useSavedCard)
                        {
                            CreditCardRegistration SavedCreditCard = paymentsManagement.GetSavedCardAlias(ClientContext.Instance["RegId"].ToString());
                            if (SavedCreditCard != null && !string.IsNullOrEmpty(SavedCreditCard.ALIAS))
                            {

                                if (paymentsManagement.CheckAndDeleteExpiredCreditCard(SavedCreditCard, db))
                                {
                                    responseCode = 26;
                                }
                                else
                                {
                                    PaymentResponse paymentresponse = paymentsManagement.PayByCreditCardOffline(MSISDN, SavedCreditCard.ALIAS.Trim(), Convert.ToDecimal(denominationResult.Value), cardNum
                                      , emailAddresss, userIp, "", denominationID, addNewPaymentTransaction, ref paymentTransactionId, "Credit_Recharge_" + MSISDN);
                                    var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                                    if (paymenttransaction != null)
                                    {
                                        paymenttransaction.ServiceID = (int)Services.OneTimeRecharge;
                                        paymenttransaction.MSISDN = msisdn;
                                        db.SaveChanges();
                                        try
                                        {
                                            oneTimeRecharge.Status = paymentresponse.STATUS;
                                            oneTimeRechargeByCardLog.PaymentTransactionID = paymentTransactionId;
                                            db.SaveChanges();
                                            if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                            {
                                                paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                                //{
                                                oneTimeRecharge.OrderID = paymentresponse.orderID;
                                                CheckAndUpdateSubscribtionStatus(MSISDN);
                                                responseCode = AdjustAccountBalance(MSISDN, Convert.ToInt32(denominationID));
                                                if (responseCode == 0)
                                                {
                                                    if (paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID))
                                                    {
                                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                                        db.SaveChanges();
                                                    }
                                                }
                                                //}
                                                //else
                                                //{
                                                //    responseCode = 24;
                                                //}
                                            }
                                            else
                                            {
                                                oneTimeRecharge.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                responseCode = 5;
                                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                                db.SaveChanges();
                                            }
                                            oneTimeRecharge.Status = paymentresponse.STATUS;

                                        }
                                        catch (Exception)
                                        {
                                            responseCode = -1;
                                            return oneTimeRecharge;
                                            //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                        }
                                    }
                                    else
                                    {
                                        responseCode = 18;
                                        LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, MSISDN, DateTime.Now));
                                    }
                                }

                            }
                            else
                            {
                                responseCode = 25;
                            }


                        }
                        else
                        {
                            PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(MSISDN, alias, Convert.ToDecimal(denominationResult.Value), cardNum
                              , emailAddresss, userIp, "", denominationID, addNewPaymentTransaction, ref paymentTransactionId, "Credit_Recharge_" + MSISDN);
                            var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                            if (paymenttransaction != null)
                            {
                                paymenttransaction.ServiceID = (int)Services.OneTimeRecharge;
                                paymenttransaction.MSISDN = msisdn;
                                db.SaveChanges();
                                try
                                {
                                    oneTimeRecharge.Status = paymentresponse.STATUS;
                                    oneTimeRechargeByCardLog.PaymentTransactionID = paymentTransactionId;
                                    db.SaveChanges();
                                    if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                    {
                                        paymentsManagement.SaveCreditCard(db, alias.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));

                                        paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                        //{
                                            oneTimeRecharge.OrderID = paymentresponse.orderID;
                                            CheckAndUpdateSubscribtionStatus(MSISDN);
                                            responseCode = AdjustAccountBalance(MSISDN, Convert.ToInt32(denominationID));
                                            if (responseCode == 0)
                                            {
                                                if (paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID))
                                                {
                                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                                    db.SaveChanges();
                                                }
                                            }
                                        //}
                                        //else
                                        //{
                                        //    responseCode = 24;
                                        //}
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                    {
                                        responseCode = 4;
                                        oneTimeRecharge.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                                        oneTimeRecharge.OrderID = paymentresponse.orderID;
                                        db.SaveChanges();
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                    {
                                        oneTimeRecharge.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                        responseCode = 5;
                                    }
                                    else
                                    {
                                        oneTimeRecharge.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        responseCode = 6;
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                    }
                                    oneTimeRecharge.Status = paymentresponse.STATUS;

                                }
                                catch (Exception)
                                {
                                    responseCode = -1;
                                    return oneTimeRecharge;
                                    //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                }
                            }
                            else
                            {
                                responseCode = 18;
                                LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, MSISDN, DateTime.Now));
                            }
                        }
                    }
                    else
                    {
                        responseCode = 17;
                        return oneTimeRecharge;

                    }
                }

            }
            else
            {
                // "Email returned null from nobill";
                responseCode = 16;
            }

            return oneTimeRecharge;
        }

        private void CheckAndUpdateSubscribtionStatus(string MSISDN)
        {
            try
            {
                int result = 0;
                if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "AdjustAccountBalance"))
                {
                    result = -1;
                }
               
                SubscribtionData subscribtionDetails = null;
                result = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (subscribtionDetails.status == status.activeForzen)
                {
                    result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.status, SubscibtionPropertyValue.Cold);
                }
            }
            catch (Exception ex)
            {
            }
        }



        #endregion

        #region Method :: PayPostPaidBillByCard
        public PayPostPaidBillResults PayPostPaidBillByCard(string MSISDN, string alias, string amount, bool useSavedCard, out int responseCode, ref string crmResult)
        {

            responseCode = -1;
            var pyPostPaidBill = new PayPostPaidBillResults();
            SubscribtionData subscribtionDetails = null;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "PayPostPaidBillByCard"))
            {
                responseCode = 22;
                return pyPostPaidBill;
            }
            NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
            if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null && subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
            {
                responseCode = 23;
                return pyPostPaidBill;
            }
            string emailAddresss = ClientContext.Instance["Email"];
            if (string.IsNullOrEmpty(emailAddresss))
            {
                CustomerData customerDetails = null;
                int response = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDetails);
                emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
            }

            if (!string.IsNullOrEmpty(emailAddresss))
            {
                var paymentsManagement = new PaymentsManagement();
                int paymentTransactionId = 0;
                const bool addNewPaymentTransaction = true;
                string cardNum = string.Empty;
                string userIp = HttpContext.Current.Items["UserIP"].ToString();

                using (WSCEntities db = new WSCEntities())
                {
                    decimal amountValid;
                    bool isAmountValid = Decimal.TryParse(amount, out amountValid);
                    if (!string.IsNullOrEmpty(amount) && isAmountValid && amountValid > 0)
                    {
                        string UserIP = HttpContext.Current.Items["UserIP"].ToString();
                        string msisdn = MSISDN.StartsWith(CountryCode) ? MSISDN.Remove(0, 3) : MSISDN;
                        PostPaidBillPayments payPostPaidBillLog = new PostPaidBillPayments()
                        {
                            CreationDate = DateTime.Now,
                            CheckPaymentDate = DateTime.Now,
                            Amount = amount,
                            MSISDN = msisdn,
                            Status = (int)RechargServiceStatus.Initial
                        };
                        db.PostPaidBillPayments.Add(payPostPaidBillLog);
                        db.SaveChanges();

                        if (useSavedCard)
                        {
                            CreditCardRegistration SavedCreditCard = paymentsManagement.GetSavedCardAlias(ClientContext.Instance["RegId"].ToString());
                            if (SavedCreditCard != null && !string.IsNullOrEmpty(SavedCreditCard.ALIAS))
                            {
                                if (paymentsManagement.CheckAndDeleteExpiredCreditCard(SavedCreditCard, db))
                                {
                                    responseCode = 25;
                                }
                                else
                                {

                                    PaymentResponse paymentresponse = paymentsManagement.PayByCreditCardOffline(MSISDN, SavedCreditCard.ALIAS.Trim(), Convert.ToDecimal(amountValid), cardNum
                               , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "PostPaidBill_" + MSISDN);

                                    var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                                    if (paymenttransaction != null)
                                    {
                                        paymenttransaction.ServiceID = (int)Services.PayPostPaidBill;
                                        paymenttransaction.MSISDN = msisdn;
                                        db.SaveChanges();
                                        try
                                        {
                                            pyPostPaidBill.Status = paymentresponse.STATUS;
                                            payPostPaidBillLog.PaymentTransactionID = paymentTransactionId;
                                            db.SaveChanges();

                                            if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                            {
                                                paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                                //{
                                                pyPostPaidBill.OrderID = paymentresponse.orderID;
                                                int payLOG;
                                                #region ========================== eskadenia operation =================================
                                                EskaCrmResponse eskaStatus = null;
                                                using (EskadeniaApi eskadeniaApi = new EskadeniaApi())
                                                {
                                                    eskaStatus = eskadeniaApi.EskaPayment(paymenttransaction.MSISDN, paymenttransaction.Amount, out payLOG);
                                                    payPostPaidBillLog.CRMLogId = payLOG;
                                                    db.SaveChanges();
                                                }
                                                if (eskaStatus != null && !string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    try
                                                    {
                                                        paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID);
                                                        payPostPaidBillLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                                        db.SaveChanges();
                                                        responseCode = 40;
                                                    }
                                                    catch (Exception)
                                                    {
                                                        //ToDo osama ::reverse eskadenia operation
                                                    }

                                                }
                                                else
                                                {
                                                    payPostPaidBillLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                    db.SaveChanges();
                                                    if (eskaStatus != null)
                                                    {
                                                        pyPostPaidBill.Response.ErrorMessage = eskaStatus.ErrorMessage;
                                                        crmResult = eskaStatus.ErrorCode;
                                                        pyPostPaidBill.Response.IsSuccess = false;
                                                    }
                                                }
                                                //}
                                                //else
                                                //{
                                                //    responseCode = 0;
                                                //}
                                                #endregion
                                            }
                                            else
                                            {
                                                responseCode = 6;
                                                pyPostPaidBill.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                payPostPaidBillLog.Status = (int)RechargServiceStatus.Failed;
                                                db.SaveChanges();
                                            }
                                            pyPostPaidBill.Status = paymentresponse.STATUS;
                                        }
                                        catch (Exception)
                                        {
                                            //ToDo osama ::reverse eskadenia operation
                                        }
                                    }
                                    else
                                    {
                                        LPLogger.Error("payment transaction is null ");
                                    }
                                }
                            }
                            else
                            {
                                responseCode = 24;
                            }
                        }
                        else
                        {
                            PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(MSISDN, alias, Convert.ToDecimal(amountValid), cardNum
                            , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "PostPaidBill_" + MSISDN);

                            var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                            if (paymenttransaction != null)
                            {
                                paymenttransaction.ServiceID = (int)Services.PayPostPaidBill;
                                paymenttransaction.MSISDN = msisdn;
                                db.SaveChanges();
                                try
                                {
                                    pyPostPaidBill.Status = paymentresponse.STATUS;
                                    payPostPaidBillLog.PaymentTransactionID = paymentTransactionId;
                                    db.SaveChanges();

                                    if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                    {
                                        paymentsManagement.SaveCreditCard(db, alias.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));
                                        paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                        //{

                                            int payLOG;
                                            #region ========================== eskadenia operation =================================
                                            EskaCrmResponse eskaStatus = null;
                                            using (EskadeniaApi eskadeniaApi = new EskadeniaApi())
                                            {
                                                eskaStatus = eskadeniaApi.EskaPayment(paymenttransaction.MSISDN, paymenttransaction.Amount, out payLOG);
                                                payPostPaidBillLog.CRMLogId = payLOG;
                                                db.SaveChanges();
                                            }
                                            if (eskaStatus != null && !string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                                            {
                                                try
                                                {
                                                    paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID);
                                                    payPostPaidBillLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                                    pyPostPaidBill.OrderID = paymentresponse.orderID;
                                                    db.SaveChanges();
                                                    responseCode = 40;
                                                }
                                                catch (Exception)
                                                {
                                                    //ToDo osama ::reverse eskadenia operation
                                                }

                                            }
                                            else
                                            {
                                                payPostPaidBillLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                db.SaveChanges();
                                                if (eskaStatus != null)
                                                {
                                                    crmResult = eskaStatus.ErrorCode;
                                                    pyPostPaidBill.Response.ErrorMessage = eskaStatus.ErrorMessage;
                                                    pyPostPaidBill.Response.IsSuccess = false;
                                                }
                                            }
                                        //}
                                        //else
                                        //{
                                        //    responseCode = 0;
                                        //}

                                            #endregion
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                    {
                                        responseCode = 4;
                                        pyPostPaidBill.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                        payPostPaidBillLog.Status = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                                        pyPostPaidBill.OrderID = paymentresponse.orderID;
                                        pyPostPaidBill.Status = "46";
                                        db.SaveChanges();
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                    {
                                        responseCode = 5;
                                        pyPostPaidBill.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        payPostPaidBillLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        responseCode = 6;
                                        pyPostPaidBill.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        payPostPaidBillLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                    }
                                }
                                catch (Exception)
                                {
                                    //ToDo osama ::reverse eskadenia operation
                                }
                            }
                            else
                            {
                                LPLogger.Error("payment transaction is null ");
                            }
                        }
                    }
                    else
                    {
                        responseCode = 17;
                        return pyPostPaidBill;
                    }

                }

            }
            else
            {
                //  pyPostPaidBill.Response = "Email returned null from nobill";
                responseCode = 16;
            }


            return pyPostPaidBill;
        }

        #endregion

        #region Method :: RechargeByVoucher

        public bool RechargeByVoucher(string MSISDN, string voucherCode, out VoucherRefillData voucherRefill, string DestinationIdNumber, out int responsCode)
        {
            bool ENABLE_Check_RechargeByVoucher = bool.Parse(ENABLE_Check_RechargeByVoucher_ToBlock.ToLower());
            voucherRefill = null;
            responsCode = 0;
            if (ENABLE_Check_RechargeByVoucher)
            {
                if (RechargeByVoucherBlocked())
                {
                    responsCode = 3;
                    return false;
                }
            }
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "RechargeByVoucher"))
            {
                responsCode = 22;
                if (ENABLE_Check_RechargeByVoucher)
                {
                    AddToBlockCounter();
                }
                return false;
            }
            if (!string.IsNullOrEmpty(DestinationIdNumber))
            {
                IDNumberResultStatus IDNumberResult = GetIDNumber(MSISDN, DestinationIdNumber);
                switch (IDNumberResult)
                {
                    case IDNumberResultStatus.CIVIL_ID_IS_NOT_ATCHING:
                        responsCode = 5;
                        if (ENABLE_Check_RechargeByVoucher)
                        {
                            AddToBlockCounter();
                        }
                        return false;

                    case IDNumberResultStatus.ID_IS_NOT_MATCHED:
                        responsCode = 6;
                        if (ENABLE_Check_RechargeByVoucher)
                        {
                            AddToBlockCounter();
                        }
                        return false;

                    case IDNumberResultStatus.UNKNOWN_ERROR:
                        responsCode = 7;
                        if (ENABLE_Check_RechargeByVoucher)
                        {
                            AddToBlockCounter();
                        }
                        return false;
                }
            }

            voucherRefill = null;
            LP.WSC.BusinessLogic.VMNobillAPIs.VoucherRefill voucherRefillDetails = null;

            responsCode = CreditManagementAPIs.voucherRefill(MSISDN, voucherCode, out voucherRefillDetails);

            if (responsCode == 0)
            {
                if (voucherRefillDetails != null)
                {
                    voucherRefill = new VoucherRefillData();
                    voucherRefill.refillAmount = voucherRefillDetails.refilled_amount;
                    voucherRefill.balanceCurrency = voucherRefillDetails.balance_currency;
                    voucherRefill.balance = voucherRefillDetails.balance;
                }
                return true;
            }
            else
            {
                if (ENABLE_Check_RechargeByVoucher)
                {
                    AddToBlockCounter();
                }
                return false;
            }
        }

        #endregion


        private bool GetVoucherDenominationBlockMechanism()
        {
            string MSISDN = ClientContext.Instance["MSISDN"];
            if (MSISDN.StartsWith(CountryCode))
            {
                MSISDN = MSISDN.Remove(0, 3);
            }
            BlockingInfo obj = null;
            using (WSCEntities db = new WSCEntities())
            {
                obj = db.BlockingInfo.Where(p => p.MSISDN == MSISDN && p.APIName == "GetVoucherDenomination").FirstOrDefault();
                // CMBlockingInfo obj = CMBlockingInfoList.Where(x => x.MSISDN == MSISDN && x.APIName == "GetVoucherDenomination").FirstOrDefault();
                if (obj == null)
                {
                    obj = new BlockingInfo { MSISDN = MSISDN, IsBlocked = false, FirstAttemptTime = DateTime.Now, BlockTime = new DateTime(1900, 1, 1), AttemptNumbers = 1, APIName = "GetVoucherDenomination" };
                    // CMBlockingInfoList.Add(obj);
                    db.BlockingInfo.Add(obj);
                }
                else if (obj.IsBlocked.HasValue && obj.IsBlocked.Value && obj.BlockTime < DateTime.Now)
                {
                    obj.IsBlocked = false;
                    obj.AttemptNumbers = 1;
                    obj.FirstAttemptTime = DateTime.Now;
                }
                else if (obj.IsBlocked.HasValue && obj.IsBlocked.Value && obj.BlockTime > DateTime.Now)
                {
                    return obj.IsBlocked.Value;
                }
                else
                {
                    if (DateTime.Now.AddMinutes(-1 * obj.FirstAttemptTime.Value.Minute).Minute > DurationForMaxNumberOfAttemptsForGetVoucherDenomination_in_hour)/*number of hit in hour */
                    {
                        obj.AttemptNumbers = 1;
                        obj.FirstAttemptTime = DateTime.Now;
                    }
                    else if (obj.AttemptNumbers >= MaxNumberOfAttemptsForGetVoucherDenomination/*max number of attempt*/ && DateTime.Now.AddMinutes(-1 * obj.FirstAttemptTime.Value.Minute).Minute <= DurationForMaxNumberOfAttemptsForGetVoucherDenomination_in_hour /*number of hit in hour */)
                    {

                        obj.IsBlocked = true;
                        obj.BlockTime = DateTime.Now.AddMinutes(BlockingDurationForGetVoucherDenomination_in_hour);//number of hour blocked
                        //return
                    }
                    else
                    {
                        obj.AttemptNumbers++;
                    }
                }
                db.SaveChanges();
            }
            return obj.IsBlocked.Value;


        }



        public string GetVoucherDenomination(string voucherCode, out int ResposeCode)
        {
            string Denomination = string.Empty;
            if (bool.Parse(ENABLE_Check_GetVoucherDenomination_ToBlock.ToLower()))
            {
                if (GetVoucherDenominationBlockMechanism())
                {
                    ResposeCode = 4;
                    return Denomination;
                }
            }

            ResposeCode = -1;
            VMNobillAPIs.Voucher VoucherObj = new Voucher();
            int result = -1;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);
                result = serviceInstance.GetVoucherDetails(voucherCode.Trim(), out VoucherObj);
            }
            if (result == 0 && VoucherObj.Status.Trim() == "6" && bool.Parse(VoucherObj.Used) == false)
            {
                ResposeCode = 0;
                Denomination = VoucherObj.Denomination;
            }
            else if (result != 0)
            {
                ResposeCode = 1; // Voucher Not found  
            }
            else if (bool.Parse(VoucherObj.Used) == true)
            {
                ResposeCode = 2; // Voucher is already used   
            }
            else if (VoucherObj.Status.Trim() != "6")
            {
                ResposeCode = 3; // Voucher status is not valid   
            }

            return Denomination;
        }

        #region Method :: ConfirmOneTimeRecharge

        public bool ConfirmOneTimeRecharge(string orderId, string status, out int responseCode)
        {
            var paymentsManagement = new PaymentsManagement();
            string MSISDN;
            bool result = false;
            responseCode = 1;
            MSISDN = paymentsManagement.GetMSISDN(orderId);

            paymentsManagement.AddTransactionLog(orderId, status);

            if (!string.IsNullOrEmpty(MSISDN))
            {

                string denominationId = paymentsManagement.GetDenominationID(orderId);
                if (denominationId == null) throw new ArgumentNullException("denomination Id");
                bool isOrderExist = false;

                if (status.Equals("9"))
                {

                    using (var db = new WSCEntities())
                    {
                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        if (paymentTransaction != null)
                        {
                            paymentsManagement.SaveCreditCard(db, paymentTransaction.CardALIAS.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));
                            //Update Payment
                            bool isPaymentConfirmed = paymentsManagement.ConfirmPaymentByOrderID(orderId, db);


                            //if (paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain)
                            if (isPaymentConfirmed)
                            {
                                var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                                //isOrderExist = paymentsManagement.ConfirmPayment(orderId);
                                //if (!isOrderExist)
                                //{
                                //    responseCode = 7;
                                //    //result = false;
                                //    return result;
                                //}
                                //else
                                //{
                                if (oneTimeRechargeByCardLog != null)
                                {
                                    CheckAndUpdateSubscribtionStatus(MSISDN);
                                    responseCode = AdjustAccountBalance(MSISDN, Convert.ToInt32(denominationId));
                                    if (responseCode == 0)
                                    {
                                        paymentsManagement.UpdateserviceDelivery(orderId);
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        result = true;
                                    }
                                    else
                                    {
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                    }
                                    db.SaveChanges();
                                }

                                //}
                            }
                            else
                            {
                                //  responseCode = 11; 
                                responseCode = 0;
                            }
                        }
                        else
                        {
                            responseCode = 7;
                            // result = false;
                            // return result;
                        }

                    }

                    //   result = (responseCode == 0);
                }
                else if (status.Equals("2") || status.Equals("93"))
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        var oneTimeRechargeByCardLog =
                            db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                        if (oneTimeRechargeByCardLog != null)
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                    }
                    responseCode = 5;
                    isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                    if (!isOrderExist)
                    {
                        responseCode = 7;
                        // result = false;
                    }
                    //update log to failed ya abu zaid
                }
                else
                {
                    responseCode = 5;
                }
            }
            else
            {
                responseCode = 16;
            }
            return result;
        }


        #endregion

        #region Method :: ConfirmPayPostPaidBill

        public bool ConfirmPayPostPaidBill(string orderId, string status, out int responseCode, out string crmResult)
        {
            //CommitResult commitResult = new DataContracts.CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            string MSISDN = string.Empty;
            bool result = false;
            crmResult = string.Empty;
            responseCode = 1;
            MSISDN = paymentsManagement.GetMSISDN(orderId);
            paymentsManagement.AddTransactionLog(orderId, status);
            if (!string.IsNullOrEmpty(MSISDN))
            {

                bool isOrderExist = false;

                if (status.Equals("9"))
                {
                    using (WSCEntities db = new WSCEntities())
                    {

                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);

                        if (paymentTransaction != null)
                        {
                            paymentsManagement.SaveCreditCard(db, paymentTransaction.CardALIAS.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));

                            bool isPaymentConfirmed = paymentsManagement.ConfirmPaymentByOrderID(orderId, db);
                           // if (paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain)
                            if (isPaymentConfirmed)
                            {
                                var postPaidBillPayment = db.PostPaidBillPayments.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                                //isOrderExist = paymentsManagement.ConfirmPayment(orderId);
                                //if (!isOrderExist)
                                //{
                                //    responseCode = 7;
                                //    return false;
                                //}
                                //else
                                //{
                                if (postPaidBillPayment != null)
                                {
                                    #region ========================== eskadenia operation =================================
                                    EskaCrmResponse eskaStatus;
                                    using (EskadeniaApi eskadeniaApi = new EskadeniaApi())
                                    {
                                        int crmlogid;
                                        eskaStatus = eskadeniaApi.EskaPayment(paymentTransaction.MSISDN, paymentTransaction.Amount, out crmlogid);
                                        postPaidBillPayment.CRMLogId = crmlogid;
                                        crmResult = eskaStatus.ErrorCode;
                                        db.SaveChanges();

                                    }
                                    if (!string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                                    {
                                        try
                                        {
                                            paymentsManagement.UpdateserviceDelivery(orderId);
                                            postPaidBillPayment.Status = (int)RechargServiceStatus.Confirmcharged;
                                            db.SaveChanges();
                                            result = true;
                                            responseCode = 0;
                                        }
                                        catch (Exception)
                                        {
                                            //ToDo osama ::reverse eskadenia operation
                                        }
                                    }
                                    else
                                    {
                                        postPaidBillPayment.Status = (int)RechargServiceStatus.PaidNotCharged;
                                        db.SaveChanges();
                                    }
                                    #endregion
                                }

                                //}
                            }
                            else
                            {
                                // responseCode = 11;
                                responseCode = 0;
                            }

                        }
                        else
                        {
                            responseCode = 7;
                            // return result;
                        }

                    }

                    //     result = (responseCode == 0);
                }
                else if (status.Equals("2") || status.Equals("93"))
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        var PostPaidBillPayment = db.PostPaidBillPayments.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                        if (PostPaidBillPayment != null)
                        {
                            PostPaidBillPayment.Status = (int)RechargServiceStatus.Failed;
                            db.SaveChanges();
                        }

                    }
                    responseCode = 5;
                    isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                    if (!isOrderExist)
                    {
                        responseCode = 7;
                    }
                    //update log to failed ya abu zaid
                }
                else
                {
                    responseCode = 5;
                }
            }
            else
            {
                responseCode = 16;
            }
            return result;
        }

        #endregion

        #region Method :: RechargOnThresholdAmountLow
        public bool RechargOnThresholdAmountLow(string msisdn, out int responseCode)
        {
            PaymentsManagement PaymentsManagementObj = new PaymentsManagement();
            SubscribtionData subscribtionDetails;
            if (!IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "RechargOnThresholdAmountLow"))
            {
                responseCode = 22;
                //return false;
            }
            string msisdnWithoutCountryCode = msisdn.Remove(0, 3);
            Registration registration = GetRegIdByMsisdn(msisdnWithoutCountryCode);

            string emailAddresss = string.Empty;
            if (registration != null && !string.IsNullOrEmpty(registration.Email))
            {
                emailAddresss = registration.Email;
            }
            else
            {
                CustomerData customerDetails;
                int response = NobillCustomerDetails.GetCustomerData(msisdn, out customerDetails);
                emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
            }

            NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null && !subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
            {
                responseCode = 23;
                return false;
            }
            bool operationStatus = false;
            responseCode = 6;
            using (var db = new WSCEntities())
            {

                var creditManagement = new CreditManagement();
                const int initialThresholdRecord = (int)RechargServiceStatus.Initial;
                const int WaitingpaymentconfirmationThresholdRecord = (int)RechargServiceStatus.Waitingpaymentconfirmation;

                Threshold itemThreshold = db.Threshold.FirstOrDefault(x => x.RegId == registration.ID && x.IsActive == (int)Activation.Active);
                if (itemThreshold != null)
                {
                    CreditCardRegistration creditCardRegistration = db.CreditCardRegistration.FirstOrDefault(x => x.RegId == registration.ID && x.IsActive);
                    if (creditCardRegistration != null)
                    {
                        if (itemThreshold.Status == initialThresholdRecord)
                        {
                            itemThreshold.Status = WaitingpaymentconfirmationThresholdRecord;

                            int denominationId = Convert.ToInt32(itemThreshold.DenominationID);
                            var denomination = db.Denomination.FirstOrDefault(x => x.Id == denominationId);
                            if (denomination != null)
                            {
                                if (!PaymentsManagementObj.CheckAndDeleteExpiredCreditCard(creditCardRegistration, db))
                                {

                                    var manditoeyPara = new PayFortECIParameterMandetory { AMOUNT = Convert.ToDecimal(denomination.Value), ALIAS = creditCardRegistration.ALIAS, COM = "Credite_threshold", Email = emailAddresss, OrderId = Guid.NewGuid().ToString() };
                                    var optinalPara = new PayFortECIParameterOptional { CardNo = creditCardRegistration.CARDNO, msisdn = msisdnWithoutCountryCode, OWNERTELNO = msisdnWithoutCountryCode };
                                    using (var payfort = new PayFort(eOperation.Eci9, manditoeyPara, (int)Services.ThresholdRecharge, db, optinalPara))
                                    {
                                        payfort.Pay();
                                        PaymentResponse resp = payfort.Response.ResponsePaymentDirect;
                                        PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == payfort.PaymentTransactionId);

                                        ThresholdTransaction thresholdTransaction = AddNewThresholdTransactionn(itemThreshold.Id, payfort.PaymentTransactionId, db);
                                        if (resp.STATUS.Equals("9", StringComparison.OrdinalIgnoreCase))
                                        {
                                            paymentTransaction.MSISDN = msisdnWithoutCountryCode;
                                            db.SaveChanges();

                                            payfort.PaymentTransactionsRecord.StatusID = (int)PaymentStatus.PaymentConfirmed;
                                            int accountAdjustment = creditManagement.AdjustAccountBalance(msisdn, denominationId);
                                            if (accountAdjustment == 0)
                                            {
                                                try
                                                {
                                                    thresholdTransaction.StatusId = (int)RechargServiceStatus.Confirmcharged;
                                                    payfort.PaymentTransactionsRecord.IsServiceDelivered = true;
                                                    itemThreshold.Status = initialThresholdRecord;
                                                    db.SaveChanges();
                                                    responseCode = 0;
                                                    operationStatus = true;
                                                }
                                                catch (Exception)
                                                {
                                                    //ToDo osama ::reverse AdjustAccountBalance operation
                                                }
                                            }
                                            else
                                            {
                                                thresholdTransaction.StatusId = (int)RechargServiceStatus.PaidNotCharged;
                                                itemThreshold.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                db.SaveChanges();
                                                responseCode = 4;
                                            }

                                        }
                                        else if (resp.STATUS.Equals("0", StringComparison.OrdinalIgnoreCase))
                                        {
                                            payfort.PaymentTransactionsRecord.StatusID = (int)PaymentStatus.PaymentError;
                                            itemThreshold.Status = (int)RechargServiceStatus.Failed;
                                            thresholdTransaction.StatusId = (int)RechargServiceStatus.Failed;
                                            db.SaveChanges();
                                            responseCode = 6;
                                        }
                                        // itemThreshold.Status = initialThresholdRecord;
                                        db.SaveChanges();
                                    }
                                }
                                else { responseCode = 5; }


                            }
                        }

                        else
                        {
                            responseCode = 3;
                            //this record have payment waiting
                        }
                    }
                }
                else
                {
                    responseCode = 1;
                    //no record for this msisdn
                }
            }
            return operationStatus;
        }
        #endregion

        #region Method :: IncreaseCreditLimitByCard
        public IncreaseCreditLimitResults IncreaseCreditLimitByCard(string MSISDN, string alias, string amount, bool UseSavedCard, out int responseCode, out string crmMessage)
        {
            responseCode = 5;
            SubscribtionData subscribtionDetails = null;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "IncreaseCreditLimitByCard"))
            {
                responseCode = 22;
                crmMessage = string.Empty;
                return new IncreaseCreditLimitResults();
            }
            NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
            if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null && subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
            {
                responseCode = 23;
                crmMessage = string.Empty;
                return new IncreaseCreditLimitResults();
            }
            crmMessage = string.Empty;
            string emailAddresss = ClientContext.Instance["Email"];
            if (string.IsNullOrEmpty(emailAddresss))
            {
                CustomerData customerDetails = null;
                int response = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDetails);
                emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
            }
            var increaseCreditLimitResults = new IncreaseCreditLimitResults();
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                var paymentsManagement = new PaymentsManagement();
                int paymentTransactionId = 0;
                const bool addNewPaymentTransaction = true;
                string cardNum = string.Empty;
                string userIp = HttpContext.Current.Items["UserIP"].ToString();
                using (WSCEntities db = new WSCEntities())
                {
                    decimal amountValid;
                    bool isAmountValid = decimal.TryParse(amount, out amountValid);
                    if (!string.IsNullOrEmpty(amount) && isAmountValid && amountValid > 0)
                    {
                        var increaseCreditLimitByCardLog = new IncreaseCreditLimitByCardLog();
                        string msisdn = MSISDN.StartsWith(CountryCode) ? MSISDN.Remove(0, 3) : MSISDN;
                        increaseCreditLimitByCardLog.CreationDate = DateTime.Now;
                        increaseCreditLimitByCardLog.CheckPaymentDate = DateTime.Now;
                        increaseCreditLimitByCardLog.Amount = Convert.ToInt32(amount);
                        increaseCreditLimitByCardLog.MSISDN = msisdn;
                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Initial;
                        db.IncreaseCreditLimitByCardLog.Add(increaseCreditLimitByCardLog);
                        db.SaveChanges();

                        if (UseSavedCard)
                        {
                            CreditCardRegistration SavedCreditCard = paymentsManagement.GetSavedCardAlias(ClientContext.Instance["RegId"].ToString());
                            if (SavedCreditCard != null && !string.IsNullOrEmpty(SavedCreditCard.ALIAS))
                            {
                                if (paymentsManagement.CheckAndDeleteExpiredCreditCard(SavedCreditCard, db))
                                {
                                    responseCode = 25;
                                }
                                else
                                {
                                    PaymentResponse paymentresponse = paymentsManagement.PayByCreditCardOffline(MSISDN, SavedCreditCard.ALIAS.Trim(), Convert.ToDecimal(amount), cardNum
                                     , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "IncreaseCreditLimit_" + MSISDN);
                                    var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                                    if (paymenttransaction != null)
                                    {
                                        paymenttransaction.ServiceID = (int)Services.IncreaseCreditLimit;
                                        paymenttransaction.MSISDN = msisdn;
                                        db.SaveChanges();
                                        try
                                        {
                                            increaseCreditLimitResults.Status = paymentresponse.STATUS;
                                            increaseCreditLimitByCardLog.PaymentTransactionID = paymentTransactionId;

                                            if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                            {

                                                #region ========================== eskadenia operation =================================


                                                paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                                //{
                                                increaseCreditLimitResults.OrderID = paymentresponse.orderID;
                                                EskaCrmResponse eskaStatus = paymentsManagement.IncreaseCreditLimitByCardEskaPayment(paymenttransaction.MSISDN, paymenttransaction.Amount, IncreaseCreditLimitIncrease);
                                                if (!string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals(CrmValidResult, StringComparison.OrdinalIgnoreCase))
                                                {
                                                    try
                                                    {
                                                        paymenttransaction.StatusID = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentConfirmed;
                                                        db.SaveChanges();
                                                        paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID);
                                                        responseCode = 0;
                                                    }
                                                    catch (Exception)
                                                    {
                                                        //ToDo osama ::reverse eskadenia operation
                                                    }
                                                }
                                                else
                                                {
                                                    increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                    responseCode = 19;
                                                    crmMessage = eskaStatus.ErrorCode;
                                                    db.SaveChanges();
                                                }
                                                //}

                                                #endregion
                                            }
                                            else
                                            {
                                                responseCode = 6;
                                                increaseCreditLimitResults.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Failed;
                                                db.SaveChanges();
                                            }

                                            increaseCreditLimitResults.Status = paymentresponse.STATUS;
                                        }
                                        catch (Exception)
                                        {
                                            responseCode = -1;
                                            return increaseCreditLimitResults;
                                            //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                        }
                                    }
                                    else
                                    {
                                        responseCode = 18;
                                        LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, MSISDN, DateTime.Now));
                                    }
                                }
                            }
                            else
                            {
                                responseCode = 24;
                            }
                        }
                        else
                        {
                            PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(MSISDN, alias, Convert.ToDecimal(amount), cardNum
                                 , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "IncreaseCreditLimit_" + MSISDN);
                            var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                            if (paymenttransaction != null)
                            {
                                paymenttransaction.ServiceID = (int)Services.IncreaseCreditLimit;
                                paymenttransaction.MSISDN = msisdn;
                                db.SaveChanges();
                                try
                                {
                                    increaseCreditLimitResults.Status = paymentresponse.STATUS;
                                    increaseCreditLimitByCardLog.PaymentTransactionID = paymentTransactionId;
                                    db.SaveChanges();

                                    if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                    {
                                        paymentsManagement.SaveCreditCard(db, alias.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));

                                        #region ========================== eskadenia operation =================================


                                        paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db);
                                        //{
                                            EskaCrmResponse eskaStatus = paymentsManagement.IncreaseCreditLimitByCardEskaPayment(paymenttransaction.MSISDN, paymenttransaction.Amount, IncreaseCreditLimitIncrease);
                                            if (!string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals(CrmValidResult, StringComparison.OrdinalIgnoreCase))
                                            {
                                                try
                                                {
                                                    paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID);
                                                    paymenttransaction.StatusID = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentConfirmed;
                                                    increaseCreditLimitResults.OrderID = paymentresponse.orderID;
                                                    db.SaveChanges();
                                                    responseCode = 0;
                                                }
                                                catch (Exception)
                                                {
                                                    //ToDo osama ::reverse eskadenia operation
                                                }
                                            }
                                            else
                                            {
                                                increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                responseCode = 19;
                                                crmMessage = eskaStatus.ErrorCode;
                                                db.SaveChanges();
                                            }
                                        //}

                                        #endregion
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                    {
                                        responseCode = 4;
                                        increaseCreditLimitResults.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                                        increaseCreditLimitResults.OrderID = paymentresponse.orderID;
                                        increaseCreditLimitResults.Status = "46";

                                        db.SaveChanges();
                                    }
                                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                    {
                                        responseCode = 5;
                                        increaseCreditLimitResults.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        responseCode = 6;
                                        increaseCreditLimitResults.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Failed;
                                        db.SaveChanges();
                                    }

                                }
                                catch (Exception)
                                {
                                    responseCode = -1;
                                    return increaseCreditLimitResults;
                                    //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                }
                            }
                            else
                            {
                                responseCode = 18;
                                LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, MSISDN, DateTime.Now));
                            }
                        }
                    }
                    else
                    {
                        responseCode = 17;
                        return increaseCreditLimitResults;
                    }
                }

            }
            else
            {
                responseCode = 16;
            }
            return increaseCreditLimitResults;
        }
        #endregion

        #region Method :: ConfirmIncreaseCreditLimitByCard

        public bool ConfirmIncreaseCreditLimitByCard(string orderId, string status, out int responseCode, out string CRM_Message)
        {
            CRM_Message = string.Empty;
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            string MSISDN = string.Empty;
            bool result = false;
            responseCode = 1;
            MSISDN = paymentsManagement.GetMSISDN(orderId);

            paymentsManagement.AddTransactionLog(orderId, status);

            if (!string.IsNullOrEmpty(MSISDN))
            {
                bool isOrderExist = false;

                if (status.Equals("9"))
                {
                    var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                    using (WSCEntities db = new WSCEntities())
                    {
                        if (paymentTransaction != null)
                        {
                            paymentsManagement.SaveCreditCard(db, paymentTransaction.CardALIAS.Trim(), Convert.ToInt32(ClientContext.Instance["RegId"]));

                            bool isPaymentConfirmed = paymentsManagement.ConfirmPaymentByOrderID(orderId, db);
                            //if (paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid
                            //    || paymentTransaction.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain)
                            if (isPaymentConfirmed)
                            {
                                var increaseCreditLimitByCardLog = db.IncreaseCreditLimitByCardLog.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                                //isOrderExist = paymentsManagement.ConfirmPayment(orderId);
                                //if (isOrderExist)
                                //{
                                #region Success

                                if (increaseCreditLimitByCardLog != null)
                                {
                                    PaymentTransactions paymentTransactions = db.PaymentTransactions.FirstOrDefault(p => p.OrderID == orderId);
                                    if (paymentTransactions == null) throw new Exception("payment Transactions");
                                    IncreaseCreditLimitByCardLog creditLimit = db.IncreaseCreditLimitByCardLog.FirstOrDefault(p => p.PaymentTransactionID == paymentTransactions.ID);
                                    if (creditLimit == null) LPLogger.Error("there is no Increase Credit Limit By Card record for this payment transaction");
                                    EskaCrmResponse eskaStatus = paymentsManagement.IncreaseCreditLimitByCardEskaPayment(MSISDN, Convert.ToDecimal(creditLimit.Amount), IncreaseCreditLimitIncrease);
                                    if (!string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals(CrmValidResult, StringComparison.OrdinalIgnoreCase))
                                    {
                                        responseCode = 0;
                                        paymentsManagement.UpdateserviceDelivery(orderId);
                                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        result = true;
                                    }
                                    else
                                    {
                                        increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.PaidNotCharged;
                                        responseCode = 8;
                                        CRM_Message = eskaStatus.ErrorCode;
                                    }
                                    db.SaveChanges();
                                }

                                #endregion
                                //}
                                //else
                                //{
                                //    responseCode = 7;
                                //    //  result = false;
                                //    return false;
                                //}
                            }
                            else
                            {
                                responseCode = 0;
                                //responseCode = 11; 
                            }
                        }
                        else
                        {
                            responseCode = 7;
                            //   result = false;
                            // return result;
                        }

                    }
                    //  result = (responseCode == 0);
                }
                else if (status.Equals("2") || status.Equals("93"))
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        var increaseCreditLimitByCardLog = db.IncreaseCreditLimitByCardLog.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                        if (increaseCreditLimitByCardLog != null)
                            increaseCreditLimitByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                    }
                    responseCode = 5;
                    isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                    if (!isOrderExist)
                    {
                        responseCode = 7;
                        // result = false;
                    }
                    //update log to failed ya abu zaid
                }
                else
                {
                    responseCode = 5;
                    result = false;
                }
            }
            else
            {
                responseCode = 9;
                //   result = false;
            }

            return result;
        }

        #endregion

        #endregion

        #region GetCreditTransferDenominations

        public Decimal[] GetCreditTransferDenominations()
        {
            using (var creditTransferServiceClient = new CreditTransferService.CreditTransferServiceClient())
            {
                if (creditTransferServiceClient.ClientCredentials != null)
                {
                    creditTransferServiceClient.ClientCredentials.Windows.ClientCredential.UserName =
                        ConfigurationManager.AppSettings["TransferCreditServiceUserName"];
                    creditTransferServiceClient.ClientCredentials.Windows.ClientCredential.Password =
                        ConfigurationManager.AppSettings["TransferCreditServicePassword"];
                }
                var deniminationsList = creditTransferServiceClient.GetDenomination();
                return deniminationsList;
            }
        }

        #endregion

        #region Method :: CreditTransfer

        public int CreditTransfer(string sourcePhoneNumber, string sourcePin, string destinationPhoneNumber, decimal amountToTransfer, string destinationIdNumber)
        {
            if (!IsMsisdnValidToAddCountryCode(sourcePhoneNumber, out sourcePhoneNumber, "CreditTransfer"))
            {
                return 55;
            }
            if (!IsMsisdnValidToAddCountryCode(destinationPhoneNumber, out destinationPhoneNumber, "CreditTransfer"))
            {
                return 55;
            }
            //IDNumberResultStatus IDNumberResult = GetIDNumber(destinationPhoneNumber, destinationIdNumber);
            //switch (IDNumberResult)
            //{
            //    case IDNumberResultStatus.CIVIL_ID_IS_NOT_ATCHING:
            //        return 11;

            //    case IDNumberResultStatus.ID_IS_NOT_MATCHED:
            //        return 12;

            //    case IDNumberResultStatus.UNKNOWN_ERROR:
            //        return 13;
            //}
            int responseCode;
            string responseText;
            using (
                CreditTransferService.CreditTransferServiceClient creditTransferServiceClient =
                    new CreditTransferService.CreditTransferServiceClient())
            {
                int amountRiyal = Convert.ToInt32(Math.Truncate(amountToTransfer));
                int amountHalala = 0;

                string[] amountSplitted = amountToTransfer.ToString().Split('.');
                if (amountSplitted.Length == 2)
                {
                    amountHalala = Convert.ToInt32(amountSplitted[1]);

                    if (amountSplitted[1].Length == 1)
                    {
                        amountHalala = amountHalala * 10;
                    }
                }

                if (creditTransferServiceClient.ClientCredentials != null)
                {
                    creditTransferServiceClient.ClientCredentials.Windows.ClientCredential.UserName =
                        ConfigurationManager.AppSettings["TransferCreditServiceUserName"];
                    creditTransferServiceClient.ClientCredentials.Windows.ClientCredential.Password =
                        ConfigurationManager.AppSettings["TransferCreditServicePassword"];
                }
                responseCode = creditTransferServiceClient.VirginTransferCredit(sourcePhoneNumber,
                    destinationPhoneNumber, amountRiyal, amountHalala, sourcePin, out responseText);
            }
            if (!string.IsNullOrEmpty(responseText))
            {
                if (responseCode == (int)CreditTransferServiceResponseCode.Success)
                {
                    responseCode = 0;
                }
                switch (responseCode)
                {
                    case (int)CreditTransferServiceResponseCode.Success:
                        responseCode = 0;
                        break;
                    case
                        (int)
                            CreditTransferServiceResponseCode
                                .AmountrequestedislessthantheminimumtransferrableamountbyAparty:
                        responseCode = 5;
                        break;
                    case
                        (int)
                            CreditTransferServiceResponseCode
                                .AmountrequestedismorethanthemaximumamountthatcanbetransferredbytheAparty:
                        responseCode = 7;
                        break;
                    case (int)CreditTransferServiceResponseCode.Anerroroccurredwhilereserveamount:
                        responseCode = 38;
                        break;
                    case (int)CreditTransferServiceResponseCode.Anerroroccurredwhilesendingsmstothedestinationmsisdn:
                        responseCode = 37;
                        break;
                    case (int)CreditTransferServiceResponseCode.ApartyandBpartyphonenumbersaresame:
                        responseCode = 3;
                        break;
                    case (int)CreditTransferServiceResponseCode.BadRequest:
                        responseCode = 32;
                        break;
                    case (int)CreditTransferServiceResponseCode.ConcurrentUpdateDetected:
                        responseCode = 25;
                        break;
                    case (int)CreditTransferServiceResponseCode.ConfigurationError:
                        responseCode = 29;
                        break;
                    case (int)CreditTransferServiceResponseCode.Credittransferisnotallowedtothissuchaccounttype:
                        responseCode = 33;
                        break;
                    case (int)CreditTransferServiceResponseCode.DestinationSubscriptionNotFound:
                        responseCode = 27;
                        break;
                    case (int)CreditTransferServiceResponseCode.ExpiredReservationCode:
                        responseCode = 31;
                        break;
                    case (int)CreditTransferServiceResponseCode.Failedtocredittheamounttothesourcemsisdn:
                        responseCode = 39;
                        break;
                    case (int)CreditTransferServiceResponseCode.InsufficientCredit:
                        responseCode = 23;
                        break;
                    case (int)CreditTransferServiceResponseCode.InsufficientRemainingCredit:
                        responseCode = 35;
                        break;
                    case (int)CreditTransferServiceResponseCode.InvalidDestinationPhoneNumber:
                        responseCode = 21;
                        break;
                    case (int)CreditTransferServiceResponseCode.InvalidPIN:
                        responseCode = 22;
                        break;
                    case (int)CreditTransferServiceResponseCode.InvalidSourcePhoneNumber:
                        responseCode = 20;
                        break;
                    case (int)CreditTransferServiceResponseCode.Invalidcredittransferpassword:
                        responseCode = 4;
                        break;
                    case (int)CreditTransferServiceResponseCode.Miscellaneouserror:
                        responseCode = 14;
                        break;
                    case (int)CreditTransferServiceResponseCode.PropertyNotFound:
                        responseCode = 30;
                        break;
                    case (int)CreditTransferServiceResponseCode.SourceSubscriptionNotFound:
                        responseCode = 26;
                        break;
                    case (int)CreditTransferServiceResponseCode.SubscriptionNotFound:
                        responseCode = 24;
                        break;
                    case (int)CreditTransferServiceResponseCode.Subscriptionhasbeenreachedthenumberoftransfersperday:
                        responseCode = 34;
                        break;
                    case (int)CreditTransferServiceResponseCode.Transferamountshouldbeamultipleof5:
                        responseCode = 36;
                        break;
                    case (int)CreditTransferServiceResponseCode.UnknownSubscriber:
                        responseCode = 2;
                        break;
                    case (int)CreditTransferServiceResponseCode.UserNotAllowedToCallThisMethod:
                        responseCode = 28;
                        break;
                    case (int)CreditTransferServiceResponseCode.Yourbalanceremainingshouldbemorethan50:
                        responseCode = 40;
                        break;
                    default:
                        responseCode = 10;
                        break;
                }
            }
            using (WSCEntities db = new WSCEntities())
            {
                CreditTransferLog creditTransferLog = new CreditTransferLog()
                {
                    AmountToTransfer = amountToTransfer,
                    DestinationPhoneNumber = destinationPhoneNumber,
                    SourcePhoneNumber = sourcePhoneNumber,
                    SourcePin = sourcePin,
                    Status = responseCode,
                    DestinationIdNumber = destinationIdNumber,
                    CreationDate = DateTime.Now,
                };
                db.CreditTransferLog.Add(creditTransferLog);
                db.SaveChanges();
            }
            return responseCode;
        }

        #endregion

        #region Method :: GeCredittCardInfo

        public List<CreditCardInfoResp> GeCredittCardInfo(string regid, out int response)
        {
            var creditCardInfoList = new List<CreditCardInfoResp>();

            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    int regId = Convert.ToInt32(regid);
                    List<CreditCardRegistration> creditCardRegistrationList = db.CreditCardRegistration.Where(ccr => ccr.RegId == regId && ccr.IsActive).ToList();
                    creditCardInfoList.AddRange(creditCardRegistrationList.Select(c => new CreditCardInfoResp
                    {
                        ALIAS = c.ALIAS,
                        CARDNO = c.CARDNO,
                        CardType = c.CardType,
                        HolderName = c.HolderName,
                        ID = c.ID,
                        ExpiryDate = String.Format("{0:yyyy-MM-dd HH:mm:ss}", Convert.ToDateTime(c.ExpiryDate))
                    }));
                }
                response = 0;
                return creditCardInfoList;
            }
            catch
            {
                response = 1;
                return creditCardInfoList;
            }
        }

        #endregion

        //#region Method :: GetCreditCardInfoByAlias

        //private CreditCardInfo GetCreditCardInfoByAlias(string regid, string ALIAS)
        //{

        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        int RegID = Convert.ToInt32(regid);
        //        string MSISDN = GetMsisdnByRegisterId(RegID, db);
        //        if (!IsMsisdnValidToRemoveCountryCode(MSISDN, out MSISDN, "GetCreditCardInfoByAlias"))
        //        {
        //            throw new Exception("Invalid MSISDN");
        //            return new CreditCardInfo();
        //        }

        //        var creditCardRegistration = db.CreditCardRegistration.FirstOrDefault(ccr => ccr.RegId == RegID && ccr.ALIAS == ALIAS);


        //        if (creditCardRegistration != null)
        //        {
        //            CreditCardInfo creditCardInfo = new CreditCardInfo()
        //            {
        //                MSISDN = MSISDN,

        //                ALIAS = creditCardRegistration.ALIAS,
        //                CARDNO = creditCardRegistration.CARDNO
        //            };

        //            return creditCardInfo;
        //        }
        //        else
        //            return null;
        //    }
        //}

        //#endregion

        #region Method :: GetIDNumber

        private IDNumberResultStatus GetIDNumber(string msisdn, string IDnumber)
        {
            //string ussdMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req><data name=\"SourceMsisdn\">"+msisdn +"</data><data name=\"DestinationMsisdn\">0755512320</data><data name=\"AmountRiyal\">0</data><data name=\"AmountHalala\">250</data><data name=\"PINNumber\">1111</data></exec_req></umsprot>";
            //string ussdMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req function=\"VerifyID\" locale=\"en\" msisdn=\"{0}\" location=\"{0}\"><data MSISDN==\"{0}\" CIVILID=\"{1}\"></data></exec_req></umsprot>";
            string ussdMessage =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req function=\"ProcessUSSD\" locale=\"en\" msisdn=\"{0}\" location=\"{0}\"> <data name=\"MSISDN\">{0}</data><data name=\"CIVILID\">{1}</data></exec_req></umsprot>";
            // msisdn = !msisdn.StartsWith(COUNTRY_CODE) ? COUNTRY_CODE + msisdn : msisdn;
            if (!IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "GetIDNumber"))
            {
                throw new Exception("Invalid MSISDN");
            }
            //updated by osama abu zaid 21-10-2014
            ussdMessage = string.Format(ussdMessage, msisdn, IDnumber);
            System.Net.WebClient client = new System.Net.WebClient();
            client.Headers.Add("Content-type", "application / xml");
            string result = client.UploadString("http://10.4.1.54/IDVerification/IDVerification.aspx", ussdMessage);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(result);

            string xpath = "umsprot/exec_rsp";
            var nodes = xmlDoc.SelectNodes(xpath);
            string childNode = "2";
            if (nodes != null)
                foreach (XmlNode childrenNode in nodes)
                {
                    var selectSingleNode = childrenNode.SelectSingleNode("//data");
                    if (selectSingleNode != null)
                        childNode = selectSingleNode.InnerXml;
                }
            IDNumberResultStatus resultStatus = (IDNumberResultStatus)Convert.ToInt32(childNode);
            return resultStatus;
        }

        #endregion

        #region Method :: GetMSISDNDenomnationInfo

        public List<MsisdnDenomnationInfo> GetMSISDNDenomnationInfo(string MSISDN)
        {
            MsisdnDenomnationInfo info = new MsisdnDenomnationInfo();
            List<MsisdnDenomnationInfo> infList = new List<MsisdnDenomnationInfo>();
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "GetMSISDNDenomnationInfo"))
            {
                throw new Exception("Invalid MSISDN");
            }
            using (ICT.ICTClient client = new ICT.ICTClient())
            {
                ICT.product[] product;
                client.GetDenominations(MSISDN, out product);
                foreach (ICT.product value in product)
                {
                    var msisdnDenomnation = new MsisdnDenomnationInfo();
                    info.DestAmount = value.destAmount;
                    info.DestCurrency = value.destCurrency;
                    info.LocalAmount = value.localAmount;
                    infList.Add(msisdnDenomnation);
                }
            }

            return infList;
        }

        #endregion

        #region Method :: GetPrePaidAccountBalance

        public AccountBalance GetPrePaidAccountBalance(string MSISDN, out int response)
        {
            response = -1;
            AccountBalance objAccountBalResponse = new AccountBalance();

            //int Response;
            AccountData accountDetails = null;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "GetPrePaidAccountBalance"))
            {
                response = 7;
                return new AccountBalance();

            }
            response = NobillCustomerDetails.GetAccountData(MSISDN, out accountDetails);
            if (response == 0)
            {
                objAccountBalResponse.Balance = Convert.ToDecimal(accountDetails.Balance);
                objAccountBalResponse.Currency = accountDetails.BalanceCurrency;
            }

            return objAccountBalResponse;
        }

        #endregion

        #region Method:: getReFillDenomination

        public List<LP.WSC.DataContracts.Denomination> getReFillDenomination()
        {
            List<Denomination> lstDenomination;
            using (var db = new WSCEntities())
            {
                lstDenomination =
                    db.Denomination.Select(x => new LP.WSC.DataContracts.Denomination { Id = x.Id, Value = x.Value })
                        .ToList();
            }
            return lstDenomination;
        }

        #endregion

        #region Method :: InternationalAirtimeTransfe
        public int InternationalAirtimeTransfe(string SourceMSISDN, string DesitnationMSISDN, string destAmount,
            string localValue, string destCurrency)
        {
            int response = 0;
            using (ICT.ICTClient client = new ICT.ICTClient())
            {
                //SourceMSISDN = !SourceMSISDN.StartsWith(COUNTRY_CODE) ? COUNTRY_CODE + SourceMSISDN : SourceMSISDN;
                if (!IsMsisdnValidToAddCountryCode(SourceMSISDN, out SourceMSISDN, "InternationalAirtimeTransfe"))
                {
                    return 22;
                }
                if (!IsMsisdnValidToAddCountryCode(DesitnationMSISDN, out DesitnationMSISDN, "InternationalAirtimeTransfe"))
                {
                    return 22;
                }
                response = client.Transfer(SourceMSISDN, DesitnationMSISDN, destAmount, localValue, destCurrency);
            }
            return response;
        }
        #endregion

        #region Method :: RegisterCreditCard

        public int RegisterCreditCard(string regid, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate, out int response)
        {
            int ID = 0;
            using (WSCEntities db = new WSCEntities())
            {

                int regId = Convert.ToInt32(regid);
                CreditCardRegistration CreditCardRegistrationObj = db.CreditCardRegistration.FirstOrDefault(x => x.ALIAS == ALIAS && x.RegId == regId);
                if (CreditCardRegistrationObj == null)
                {

                    try
                    {

                        CreditCardRegistration ccr = new CreditCardRegistration
                        {
                            RegId = regId,
                            ALIAS = ALIAS,
                            CARDNO = CARDNO,
                            CardType = CardType.ToLower(),
                            HolderName = HolderName.ToLower(),
                            ExpiryDate = Convert.ToDateTime(ExpiryDate),
                            //CreationDate = DateTime.Now,
                            IsActive = false
                        };
                        db.CreditCardRegistration.Add(ccr);
                        db.SaveChanges();
                        ID = ccr.ID;

                        response = 0;
                    }
                    catch
                    {
                        response = 2;
                    }
                }
                else
                {
                    response = 1;
                }
            }

            return ID;
        }

        public RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string regid, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate, out int responseCode)
        {
            int paymentTransactionId = 0;
            int ID = 0;
            var paymentsManagement = new PaymentsManagement();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                int regId = Convert.ToInt32(regid);
                CreditCardRegistration CreditCardRegistrationObj = db.CreditCardRegistration.FirstOrDefault(x => x.ALIAS == ALIAS && x.RegId == regId);
                if (CreditCardRegistrationObj == null)
                {
                    try
                    {
                        CreditCardRegistration ccr = new CreditCardRegistration
                        {
                            RegId = regId,
                            ALIAS = ALIAS,
                            CARDNO = CARDNO,
                            CardType = CardType.ToLower(),
                            HolderName = HolderName.ToLower(),
                            ExpiryDate = DateTime.Parse(ExpiryDate),
                            //CreationDate = DateTime.Now,
                            IsActive = false,
                            //CheckPaymentDate = DateTime.Now

                        };
                        db.CreditCardRegistration.Add(ccr);
                        db.SaveChanges();
                        ID = ccr.ID;

                        string MSISDN = ClientContext.Instance["MSISDN"];
                        string userIp = HttpContext.Current.Items["UserIP"].ToString();
                        if (!MSISDN.StartsWith(CountryCode))
                        {
                            MSISDN = CountryCode + MSISDN;
                        }
                        //CustomerData customerDetails = null;
                        //int Nobillresult = NobillCustomerDetails.GetCustomerData(!MSISDN.StartsWith(CountryCode) ? CountryCode + MSISDN : MSISDN, out customerDetails);

                        string emailAddresss = ClientContext.Instance["Email"];
                        if (string.IsNullOrEmpty(emailAddresss))
                        {
                            CustomerData customerDetails = null;
                            int response = NobillCustomerDetails.GetCustomerData(!MSISDN.StartsWith(CountryCode) ? CountryCode + MSISDN : MSISDN, out customerDetails);
                            emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
                        }

                        string MSISDNWithOutCountryCode = MSISDN.Remove(0, 3);

                        if (string.IsNullOrEmpty(emailAddresss))
                        {
                            responseCode = 1;
                            return CreditCard;
                        }

                        PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(MSISDN, ALIAS, Convert.ToDecimal(CreditCardVerificationAmount), CARDNO
                           , emailAddresss, userIp, "", "", true, ref paymentTransactionId, "VerifyCC_" + MSISDN, OPERATION_Key_RES);

                        var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                        if (paymenttransaction != null)
                        {
                            //ccr.PaymentTransactionsId = paymentTransactionId;
                            paymenttransaction.ServiceID = (int)Services.VerifyCC;
                            paymenttransaction.MSISDN = MSISDNWithOutCountryCode;
                            db.SaveChanges();
                            try
                            {
                                CreditCard.Status = paymentresponse.STATUS;
                                // oneTimeRechargeByCardLog.PaymentTransactionID = paymentTransactionId;
                                //db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                {
                                    string Note = string.Empty;
                                    responseCode = ConfirmPaymentVerifyCC(regId, db, ccr, paymenttransaction, paymentresponse.orderID, out Note, false);
                                    if (responseCode == 0)//16//2
                                        CreditCard.OrderID = paymentresponse.orderID;
                                    CreditCard.Note = Note;

                                }
                                else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                {
                                    responseCode = 4;
                                    CreditCard.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                    CreditCard.OrderID = paymentresponse.orderID;
                                    ccr.IsActive = false;
                                    db.SaveChanges();
                                }
                                else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                {
                                    CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                    db.SaveChanges();
                                    responseCode = 5;
                                }
                                else
                                {
                                    CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                    responseCode = 6;
                                    db.SaveChanges();
                                }
                                CreditCard.Status = paymentresponse.STATUS;

                            }

                            catch (Exception)
                            {
                                responseCode = -1;
                                return CreditCard;
                            }

                        }
                        else
                        {
                            responseCode = 5;
                        }
                    }
                    catch
                    {
                        responseCode = -1;
                    }
                }
                else
                {
                    responseCode = 2;
                }
            }

            //   responseCode = 0;
            return CreditCard;
        }

        private int ConfirmPaymentVerifyCC(int regId, WSCEntities db, CreditCardRegistration ccr, PaymentTransactions paymenttransaction, string orderID, out string Note ,bool IsOnlinePayment)
        {
            Note = string.Empty;
            int responseCode = 0;
            var paymentsManagement = new PaymentsManagement();
            if (paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db) || !IsOnlinePayment)
            {
                // responseCode = AdjustAccountBalance(MSISDN, Convert.ToInt32(denominationID));

                if (paymentsManagement.UpdateserviceDelivery(orderID))
                {
                    UnRegisterOldCreditCard(regId, db, ccr.ID);
                    ccr.IsActive = true;
                    db.SaveChanges();

                    PaymentResponse paymentResponseObj = paymentsManagement.DeleteAuthorization(paymenttransaction.ID);
                    if (paymentResponseObj != null)
                    {
                       if (Convert.ToInt32(paymentResponseObj.STATUS) == 61)
                        {
                            responseCode = 0;
                            //TODO:Fill NOtes RefundRefused
                            // SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
                           Note = "AuthorizeDeletionWaiting";
                        }
                        else
                        {
                            responseCode = 0;
                            //TODO:Fill NOtes RefundRefused
                            // SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);

                           Note = "AuthorDeletionRefused";
                        }
                    }
                    else
                    {
                         responseCode = 0;
                         Note = "Authorization Error";
                    }
                }

                else
                {
                    responseCode = 16;
                }
            }
            else
            {
                responseCode = 0;
            }
            return responseCode;
        }

        public bool ConfirmRegisterCreditCardWithVerification(string orderId, string status, out int responseCode, out string Note)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            bool result = false;
            bool isOrderExist = false;
            responseCode = 0;
            Note = string.Empty;
            PaymentStatus paymentStatus = paymentsManagement.GetPaymentStatus(orderId);

            paymentsManagement.AddTransactionLog(orderId, status);

            using (WSCEntities db = new WSCEntities())
            {


                PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);
                if (paymentTransaction != null)
                {
                    CreditCardRegistration CreditCardRegistrationObj = db.CreditCardRegistration.FirstOrDefault();
                    if (CreditCardRegistrationObj == null)
                    {
                        responseCode = 1;
                        result = false;
                        return result;
                    }
                    // Registration registration = db.Registration.Where(x => x.ID == CreditCardRegistrationObj.RegId && x.IsActive).FirstOrDefault();
                    //   string MSISDN = registration.PrimaryMSISDN;
                    //paymentTransaction.ServiceID =(int)Services.VerifyCC;
                    //paymentTransaction.MSISDN = !MSISDN.StartsWith(CountryCode) ? CountryCode + MSISDN : MSISDN;
                    //db.SaveChanges();

                    if (status == "9" )//&& paymentStatus == PaymentStatus.WaitingPINVerification)
                    {
                        //  CreditCardRegistration CreditCard = db.CreditCardRegistration.FirstOrDefault(p => p.ALIAS == paymentTransaction.CardALIAS);

                        responseCode = ConfirmPaymentVerifyCC(Convert.ToInt32(CreditCardRegistrationObj.RegId), db, CreditCardRegistrationObj, paymentTransaction, orderId, out Note,true);
                    }
                    else if (status == "2" || status == "93")
                    {
                        responseCode = 5;
                        result = false;
                        isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                        if (!isOrderExist)
                        {
                            responseCode = 16;
                            result = false;
                        }
                    }
                    else
                    {
                        responseCode = 5;
                        result = false;
                        return result;
                    }

                }
                else
                {
                    responseCode = 16;
                    result = false;
                }
            }
            return result;
        }

        public bool UnRegisterOldCreditCard(int regid, WSCEntities db, int CurrentCreditCardID)
        {
            try
            {
                PaymentsManagement PaymentsManagementObj = new PaymentsManagement();
                List<CreditCardRegistration> oldCreditCardList = db.CreditCardRegistration.Where(p => p.RegId == regid && p.IsActive).ToList();
                foreach (CreditCardRegistration item in oldCreditCardList)
                {
                    if (item.ID != CurrentCreditCardID)
                    {
                        PaymentsManagementObj.DeleteAlias(item.ALIAS);
                        item.IsActive = false;
                    }
                    db.SaveChanges();
                }
                int UnsubscribeThresholdResult=-1;
                int UnSubscribeBillingResult=-1;
                UnsubscribeThreshold(regid,out UnsubscribeThresholdResult);
                UnSubscribeBilling(regid, out UnSubscribeBillingResult);
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error("Error on UnRegisterOldCreditCard for regid=" + regid + ",ex=" + ex);
                return false;

            }
        }

        #endregion

        #region Method :: ChangeCreditCardInfo

        public bool ChangeCreditCardInfo(int id, string regid, string alias, string cardno, string cardType, string holderName, string expiryDate, out int response)
        {
            bool flag = false;
            response = -1;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    int regId = Convert.ToInt32(regid);
                    CreditCardRegistration CreditCardRegistrationObj = new CreditCardRegistration();
                    CreditCardRegistration NewCreditCardRegistrationObj = new CreditCardRegistration();
                    CreditCardRegistrationObj = db.CreditCardRegistration.FirstOrDefault(x => x.ID == id && x.RegId == regId);

                    if (CreditCardRegistrationObj != null)
                    {
                        if (!db.CreditCardRegistration.Any(x => x.CARDNO.Equals(cardno)))
                        {
                            CreditCardRegistrationObj.IsActive = false;

                            NewCreditCardRegistrationObj.RegId = regId;
                            NewCreditCardRegistrationObj.ALIAS = alias;
                            NewCreditCardRegistrationObj.CARDNO = cardno;
                            NewCreditCardRegistrationObj.CardType = cardType;
                            NewCreditCardRegistrationObj.HolderName = holderName;
                            NewCreditCardRegistrationObj.ExpiryDate = DateTime.Parse(expiryDate);
                            NewCreditCardRegistrationObj.IsActive = true;
                            db.CreditCardRegistration.Add(NewCreditCardRegistrationObj);
                            db.SaveChanges();
                            response = 0;
                            flag = true;
                        }
                        else
                        {
                            response = 1;
                        }
                    }
                    else
                    {
                        response = 2;
                    }
                }
                catch
                {
                    response = -1;
                }
            }

            return flag;
        }

        #endregion

        #region ======================== Subscribe Method =======================

        #region Method :: SubscribeRecurrent

        public bool SubscribeRecurrent(int regid, int dayOfMonth, string denominationId, int cardid, out int response)
        {

            using (WSCEntities db = new WSCEntities())
            {
                if (!db.Recurrent.Any(x => x.RegId == regid))
                {
                    if (db.CreditCardRegistration.Any(x => x.ID == cardid && x.IsActive))
                    {
                        var objRecurrent = new Recurrent
                        {
                            RegId = regid,
                            DayOfMonth = dayOfMonth,
                            DenominationID = Convert.ToInt32(denominationId),
                            IsActive = (int)Activation.Active,
                            CardId = cardid
                        };

                        if (db.Recurrent != null) db.Recurrent.Add(objRecurrent);

                        try
                        {
                            db.SaveChanges();
                            response = 0;
                            return true;
                        }
                        catch
                        {
                            response = 2;
                            return false;
                        }
                    }
                    else
                    {
                        response = 3;
                        return false;
                    }
                }
                else
                {
                    response = 1;
                    return false;
                }
            }
        }

        #endregion

        #region Method :: SubscribeThreshold

        public bool SubscribeThreshold(int regId, int threSholdAmount, string denominationId, out int response)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();

            using (WSCEntities db = new WSCEntities())
            {
                response = -1;
                bool resultFinal = false;
                string msisdn = GetMsisdnByRegisterId(regId);
                if (!IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "SubscribeThreshold"))
                {
                    response = 22;
                    return false;
                }
           
                SubscribtionData subscribtionDetails;
                int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
                if (result == 0)
                {
                    if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null &&
                        subscribtionDetails.subscriptiontype.ToLower().Contains("postpaid"))
                    {
                        response = 23;
                        return false;
                    }
                    if (!db.Threshold.Any(x => x.RegId == regId && x.IsActive == 1))
                    {
                        if (db.CreditCardRegistration.Any(x => x.RegId == regId && x.IsActive))
                        {
                            if (!paymentsManagement.CheckAndDeleteExpiredCreditCard(db.CreditCardRegistration.Where(x => x.RegId == regId && x.IsActive).FirstOrDefault(), db))
                            {

                                Threshold objThreshold = new Threshold()
                                {
                                    RegId = regId,
                                    ThreSholdAmount = threSholdAmount,
                                    DenominationID = Convert.ToInt32(denominationId),
                                    IsActive = (int)Activation.Active,
                                    LastUpdate = DateTime.Now,
                                    Status = (int)RechargServiceStatus.Initial
                                };
                                db.Threshold.Add(objThreshold);
                                try
                                {
                                    db.SaveChanges();
                                    int outValue;
                                    string thresholdCreditCardAutoTopUp = GetValue("ThresholdCredit_Card_Auto_TopUP");
                                    bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn,
                                        thresholdCreditCardAutoTopUp, out outValue);
                                    if (!val)
                                    {
                                        int responsenobill = NobillCustomerDetails.AddCustomerService(msisdn,
                                            thresholdCreditCardAutoTopUp);
                                        if (responsenobill != 0)
                                        {
                                            db.Threshold.Remove(objThreshold);
                                            db.SaveChanges();
                                            response = responsenobill;
                                            //   return false;
                                        }
                                        else
                                        {
                                            response = 0;
                                            resultFinal = true;
                                        }
                                    }
                                    else
                                    {
                                        response = 99;
                                        //  return false;
                                    }

                                }
                                catch
                                {
                                    response = 2;
                                    //return false;
                                }

                            }
                            else
                            { 
                                response = 97; 
                            }
                    }
                        else
                        {
                            response = 98;
                            // return false;
                        }
                    }
                    else
                    {
                        response = 99;
                        //return false;
                    }
                }
                return resultFinal;
            }
        }




        #endregion

        #region Method :: SubscribBilling
        public bool SubscribeBilling(int regId, out int response)
        {

            SubscribtionData subscribtionDetails;
            response = 26;
            string msisdn = GetMsisdnByRegisterId(regId);
            bool resultFinal = false;
            if (!IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "SubscribeBilling"))
            {
                response = 22;
                return false;
            }
            int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            if (result == 0)
            {
                if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null &&
                    subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
                {
                    response = 23;
                    return false;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    if (!db.SubscribeBilling.Any(x => x.RegId == regId && x.IsActive == 1))
                    {
                        if (db.CreditCardRegistration.Any(x => x.RegId == regId && x.ExpiryDate > DateTime.Now && x.IsActive))
                        {
                            SubscribeBilling objSubscribBilling = new SubscribeBilling()
                            {
                                RegId = regId,
                                IsActive = (int)Activation.Active,
                                Status = (int)RechargServiceStatus.Initial,
                                //CreationDate = DateTime.Now,
                            };
                            db.SubscribeBilling.Add(objSubscribBilling);
                            try
                            {
                                db.SaveChanges();
                                response = 0;
                                resultFinal = true;
                            }
                            catch
                            {
                                response = 2;
                                return false;
                            }

                        }
                        else
                        {
                            response = 3;
                            // return false;
                        }
                    }
                    else
                    {
                        response = 1;
                        //return false;
                    }
                }

            }
            return resultFinal;
        }
        #endregion

        #region Method :: UnSubscribeBilling
        public bool UnSubscribeBilling(int regid, out int response)
        {
            bool returnValue = false;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var oSubscribBilling = db.SubscribeBilling.FirstOrDefault(x => x.RegId == regid && x.IsActive == (int)Activation.Active);
                    if (oSubscribBilling != null)
                    {
                        oSubscribBilling.IsActive = (int)Activation.deactivate;
                        db.SaveChanges();
                        returnValue = true;
                        response = 0;
                    }
                    else
                    {
                        response = 1;
                    }
                    return returnValue;
                }
                catch (Exception ex)
                {
                    LPLogger.Error("Method Name=UnSubscribeBilling-ID=" + regid.ToString() + "-Exception=" + ex);
                    response = 2;
                    return returnValue;
                }
            }
        }

        #endregion

        #region Method :: UnSubscribeRecurrent
        public bool UnSubscribeRecurrent(int regid, out int response)
        {
            using (WSCEntities db = new WSCEntities())
            {
                bool returnValue = false;
                try
                {
                    var oRecurrent = db.Recurrent.FirstOrDefault(x => x.RegId == regid);
                    if (oRecurrent != null)
                    {
                        db.Recurrent.Remove(oRecurrent);
                        db.SaveChanges();
                        returnValue = true;
                        response = 0;
                    }
                    else
                    {
                        response = 1;
                    }
                }
                catch (Exception ex)
                {
                    LPLogger.Error("Method Name=UnSubscribeRecurrent-MSISDN=" + regid + " - Exception=" + ex);
                    response = 2;
                }
                return returnValue;
            }
        }
        #endregion

        #region Mathod :: UnsubscribeThreshold
        public bool UnsubscribeThreshold(int regId, out int response)
        {
            string msisdn = string.Empty;
            bool returnValue = false;
            try
            {
                msisdn = GetMsisdnByRegisterId(regId);
                if (!IsMsisdnValidToRemoveCountryCode(msisdn, out msisdn, "UnsubscribeThreshold"))
                {
                    response = 22;
                    return false;
                }
                using (WSCEntities db = new WSCEntities())
                {

                    Threshold oThreshold = db.Threshold.FirstOrDefault(x => x.RegId == regId && x.IsActive == (int)Activation.Active);
                    if (oThreshold != null)
                    {
                        msisdn = CountryCode + msisdn;
                        int outValue;
                        string thresholdCreditCardAutoTopUp = GetValue("ThresholdCredit_Card_Auto_TopUP");

                        bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn, thresholdCreditCardAutoTopUp, out  outValue);
                        if (val)
                        {
                            int responsenobill = NobillCustomerDetails.RemoveCustomerService(msisdn, thresholdCreditCardAutoTopUp);

                            if (responsenobill == 0)
                            {
                                oThreshold.IsActive = (int)Activation.deactivate;
                                db.SaveChanges();
                                response = 0;
                                returnValue = true;
                            }
                            else
                            {
                                response = responsenobill;
                                //returnValue = true;
                            }
                        }
                        else
                        {
                            response = 99;
                            //  return returnValue;
                        }

                    }
                    else
                    {
                        response = 99;
                    }
                }

            }
            catch (Exception ex)
            {
                LPLogger.Error("Method Name=UnsubscribeThreshold-MSISDN=" + msisdn + " - Exception=" + ex);
                response = 2;
                return false;
            }
            return returnValue;
        }
        #endregion

        #region Method :: CheckSubscribeRecurrent
        public bool CheckSubscribeRecurrent(int regid)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Recurrent recurrent = db.Recurrent.FirstOrDefault(x => x.RegId == regid && x.IsActive == 1);
                return recurrent != null;
            }
        }
        #endregion

        #region Method :: CheckSubscribeThreshold
        public string CheckSubscribeThreshold(int regId, string msisdn = "")
        {
            string Denomination = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                if (msisdn.StartsWith(CountryCode))
                {
                    msisdn = msisdn.Remove(0, 3);
                }

                if (regId == -99 && !string.IsNullOrEmpty(msisdn))
                {
                    var register = db.Registration.FirstOrDefault(x => x.PrimaryMSISDN == msisdn && x.IsActive);
                    if (register == null)
                        return Denomination;
                    regId = register.ID;
                }
                Threshold recurrent = db.Threshold.FirstOrDefault(x => x.RegId == regId && x.IsActive == 1);
                if (recurrent != null)
                {
                    Denomination = db.Denomination.FirstOrDefault(x => x.Id == recurrent.DenominationID).Value;
                }
                return Denomination;
            }
        }
        #endregion

        #region Method :: CheckSubscribeBillRecurrent
        public bool CheckSubscribeBillRecurrent(int regId)
        {

            using (WSCEntities db = new WSCEntities())
            {
                SubscribeBilling recurrent = db.SubscribeBilling.FirstOrDefault(x => x.RegId == regId && x.IsActive == 1);
                return recurrent != null;
            }
        }
        #endregion


        #endregion

        #region Method :: AddNewThresholdTransactionn

        private ThresholdTransaction AddNewThresholdTransactionn(int thresholdId, int transId, WSCEntities db)
        {
            var thresholdTransaction = new ThresholdTransaction()
            {
                ThresholdId = thresholdId,
                PaymentTransactionId = transId,
                CreationDate = DateTime.Now,
                StatusId = (int)PaymentStatus.Initiated,
                CheckPaymentDate = DateTime.Now,
            };
            db.ThresholdTransaction.Add(thresholdTransaction);
            db.SaveChanges();
            var returnData = db.ThresholdTransaction.FirstOrDefault(x => x.Id == thresholdTransaction.Id);
            return returnData;
        }
        #endregion

        //#region Method :: UpdateFailedPaymentTransactionRecord
        //private void UpdateFailedPaymentTransactionRecordAndthresholdTransaction(WSCEntities db, AFU_REPLYPROCESSINGNC_ERROR nC_ERROR)
        //{

        //    PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(p => p.OrderID == nC_ERROR.ORDERID);
        //    if (paymentTransaction != null)
        //    {
        //        paymentTransaction.PaymentID = nC_ERROR.PAYID;
        //        paymentTransaction.StatusID = Convert.ToInt32(nC_ERROR.NCSTATUS);
        //        paymentTransaction.ErrorDescription = nC_ERROR.NCERRORPLUS;
        //        paymentTransaction.ErrorID = Convert.ToInt32(nC_ERROR.STATUS); ;
        //        paymentTransaction.PaymentID = nC_ERROR.PAYID;
        //    }
        //    db.SaveChanges();
        //    var thresholdTransaction = db.ThresholdTransaction.FirstOrDefault(x => x.PaymentTransactionId == paymentTransaction.ID);
        //    if (thresholdTransaction != null) thresholdTransaction.StatusId = (int)RechargServiceStatus.Failed;
        //    db.SaveChanges();
        //    var threshold = db.Threshold.FirstOrDefault(x => x.Id == thresholdTransaction.ThresholdId && x.IsActive == 1);
        //    if (threshold != null) threshold.Status = (int)RechargServiceStatus.Initial;
        //    db.SaveChanges();
        //}
        //#endregion


        #region Method :: ConfirmDeleteAuthentication

        public bool ConfirmDeleteAutherization(string orderId, string status, out int responseCode)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            bool result = false;
            bool isOrderExist = false;
            responseCode = 0;
            PaymentStatus paymentStatus = paymentsManagement.GetPaymentStatus(orderId);

          

            using (WSCEntities db = new WSCEntities())
            {


                PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(pt => pt.OrderID == orderId);
                if (paymentTransaction != null)
                {
                    CreditCardRegistration CreditCardRegistrationObj = db.CreditCardRegistration.FirstOrDefault();
                    if (CreditCardRegistrationObj == null)
                    {
                        responseCode = 3;
                        result = false;
                        return result;
                    }
                    // Registration registration = db.Registration.Where(x => x.ID == CreditCardRegistrationObj.RegId && x.IsActive).FirstOrDefault();
                    //   string MSISDN = registration.PrimaryMSISDN;
                    //paymentTransaction.ServiceID =(int)Services.VerifyCC;
                    //paymentTransaction.MSISDN = !MSISDN.StartsWith(CountryCode) ? CountryCode + MSISDN : MSISDN;
                    //db.SaveChanges();

                    if (  status == "6" )
                    {
                        responseCode = 0;
                        paymentTransaction.StatusID = (int)PaymentStatus.AuthorisedAndCancelled;
                        db.SaveChanges();
                        paymentsManagement.AddTransactionLog(orderId,status);
                     
                    }
                    else if (status == "63" )
                    {
                        responseCode = 5;
                        paymentTransaction.StatusID = (int)PaymentStatus.AuthorDeletionRefused;
                        db.SaveChanges();
                        paymentsManagement.AddTransactionLog(orderId, status);
                      
                    }
                    else
                    {
                        paymentsManagement.AddTransactionLog(orderId, status);
                        responseCode = 5;
                        result = false;
                        return result;
                    }

                }
                else
                {
                    responseCode = 16;
                    result = false;
                }
            }
            return result;
        

        }

        #endregion Method :: ConfirmDeleteAuthentication


        #region  Method :: YouSave
        public CRM_USSD_YouSaveResponse YouSave(string MSISDN, out string CRM_ErrorValue)
        {
            CRM_USSD_YouSaveResponse CRM_YouSaveResponseObj = new CRM_USSD_YouSaveResponse();
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "YouSave"))
            {
                CRM_ErrorValue = "22";
                return CRM_YouSaveResponseObj;
            }
            //CRM_USSD_YouSaveResponse CRM_USSD_ResponseObj = new CRM_USSD_YouSaveResponse();
            //umsprot CRMResponseObj2 = new umsprot();
            CRM_YouSave CRMResponseObj = new CRM_YouSave();

            int ID;
            string request = string.Format("request Parameters YouSave  phoneNo={0},UserName={1}, Password={2}",
               MSISDN, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "YouSave";
                CRM_LogTransactionObj.MethodName = "YouSave";
                CRM_LogTransactionObj.MSISDN = MSISDN;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            YouSaveWS.YouSaveWS client = new YouSaveWS.YouSaveWS();
            XmlNode Result = client.YouSaveWM(MSISDN, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
            Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
            CRMResponseObj = XmlUtils.Deserialize<CRM_YouSave>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRM_YouSave;

            using (WSCEntities context = new WSCEntities())
            {
                var crmLogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                if (crmLogTransactionObj != null) crmLogTransactionObj.Response = Result.InnerText;
                context.SaveChanges();
            }
            CRM_ErrorValue = CRMResponseObj.ErrorCode;

            if (CRM_ErrorValue == CrmValidResult)
            {
                CRM_YouSaveResponseObj.Balance = Math.Abs(Convert.ToDecimal(CRMResponseObj.Results.Balance)).ToString();
                CRM_YouSaveResponseObj.SavedAmount = CRMResponseObj.Results.SavedAmount;
            }
            return CRM_YouSaveResponseObj;
        }
        #endregion


        
        

        #region Method :: DecreaseCreditLimit
        public EskaCrmResponse DecreaseCreditLimit(string MSISDN, string amount,out int ErrorValue)
        {
            ErrorValue = -1;
            if (!MSISDN.StartsWith(CountryCode))
            {
                MSISDN = CountryCode + MSISDN;
            }
            decimal DecimalAmount;
            EskaCrmResponse CrmResponse = new EskaCrmResponse();
            if (Decimal.TryParse(amount, out DecimalAmount))
            {
                PaymentsManagement paymentsManagement = new PaymentsManagement();
                CrmResponse = paymentsManagement.IncreaseCreditLimitByCardEskaPayment(MSISDN, DecimalAmount, IncreaseCreditLimitDecrease);
            }
            else
            {
                ErrorValue = 1;//InValid Amount
            }
                return CrmResponse;

        }
        #endregion

        #region Method :: GetBillingPaymentDetail
        public BillingPaymentDetailResult GetBillingPaymentDetail(string msisdn, out Tuple<string, int> errormessageAndCrmlodId)
        {
            if (!IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "GetBillingPaymentDetail"))
            {
                errormessageAndCrmlodId = new Tuple<string, int>("InvalidMSISDN", -99);
                return new BillingPaymentDetailResult();
            }
            using (var eskadeniaApi = new EskadeniaApi())
            {
                return eskadeniaApi.GetBillingPaymentDetail(msisdn, out  errormessageAndCrmlodId);
            }
        }
        #endregion

        #region Method :: DownloadBillInvoice
        public Stream DownloadBillInvoice(string InvoiceNumber, out LP.WSC.BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass responseCode)
        {
            Stream results = null;
            using (var eskadeniaApi = new EskadeniaApi())
            {
                results = eskadeniaApi.DownloadBillInvoice(InvoiceNumber, out responseCode);
            }
            return results;
        }
        #endregion

        #region Method :: PostpaidBillHisory
        public PostpaidBillHisoryResponse PostpaidBillHisory(string MSISDN, string lang, string NumberOfRecords, out int responseCode)
        {
            responseCode = 0;
            PostpaidBillHisoryResponse results = null;
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "PostpaidBillHisory"))
            {
                responseCode = 22;
                return null;
            }
            using (var eskadeniaApi = new EskadeniaApi())
            {
                results = eskadeniaApi.PostpaidBillHisory(MSISDN, lang, NumberOfRecords, out responseCode);
            }
            return results;

        }
        #endregion


        #region Method :: IsMsisdnValidToAddCountryCode
        public bool IsMsisdnValidToAddCountryCode(string msisdn, out string MSISDN, [Optional] string methodNameOrErrorMessageToWriteInLogger)
        {
            msisdn = msisdn.Trim();
            bool result = false;
            MSISDN = msisdn;
            if (msisdn.StartsWith("+"))
            {
                msisdn = msisdn.Remove(0, 1);
            }
            if (msisdn.Length == 12 && msisdn.StartsWith(CountryCode))
            {
                MSISDN = msisdn;
                result = true;
            }
            else if (!string.IsNullOrEmpty(msisdn) && msisdn.Length >= 9)
            {
                if (msisdn.Length == 9)
                {
                    MSISDN = CountryCode + msisdn;
                    result = true;
                }
                else if (msisdn.StartsWith("0"))
                {
                    if (msisdn.Length == 10)
                    {
                        msisdn = msisdn.Remove(0, 1);
                    }
                    if (msisdn.Length > 12)
                    {
                        int numberofchartodelete = msisdn.Length - 12;
                        msisdn = msisdn.Remove(0, numberofchartodelete);
                    }
                    if (msisdn.Length == 12 && msisdn.StartsWith(CountryCode))
                    {
                        MSISDN = msisdn;
                        result = true;
                    }
                    else if (msisdn.Length == 9)
                    {
                        MSISDN = CountryCode + msisdn;
                        result = true;

                    }
                    else
                    {
                        if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                        LPLogger.Error(string.Format("1.MSISDN is null or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                    }
                }
                else
                {
                    if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                    LPLogger.Error(string.Format("2.MSISDN is null or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                }

            }
            else
            {
                MSISDN = msisdn;
                if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
            }
            return result;
        }
        #endregion

        #region Method :: IsMsisdnValidToAddCountryCode
        public bool IsMsisdnValidToRemoveCountryCode(string msisdn, out string MSISDN, [Optional] string methodNameOrErrorMessageToWriteInLogger)
        {
            bool result = false;
            msisdn = msisdn.Trim();
            MSISDN = msisdn;
            if (msisdn.Length == 12 && msisdn.StartsWith(CountryCode))
            {
                MSISDN = msisdn.Remove(0, 3);
                result = true;
            }
            else if (!string.IsNullOrEmpty(msisdn) && msisdn.Length > 9)
            {
                if (msisdn.StartsWith("+"))
                {
                    msisdn = msisdn.Remove(0, 1);
                }
                if (msisdn.Length == 10 && msisdn.StartsWith("0"))
                {
                    msisdn = msisdn.Remove(0, 1);
                }
                if (msisdn.Length > 12 && msisdn.StartsWith("0"))
                {
                    int numberofchartodelete = msisdn.Length - 12;
                    msisdn = msisdn.Remove(0, numberofchartodelete);
                }
                if (msisdn.Length == 12 && msisdn.StartsWith(CountryCode))
                {
                    MSISDN = msisdn.Remove(0, 3);
                    result = true;
                }
                else
                {
                    if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                    LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                }

            }
            else if (msisdn.Length == 9) result = true;
            else
            {
                if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
            }
            return result;
        }
        #endregion

        #region Method :: GetMsisdnByRegisterId
        public string GetMsisdnByRegisterId(int? id, [Optional] WSCEntities db)
        {
            if (db == null) db = new WSCEntities();
            string msisdn;
            var register = db.Registration.FirstOrDefault(x => x.ID == id && x.IsActive);
            if (register != null && register.PrimaryMSISDN != null)
            {
                msisdn = register.PrimaryMSISDN;
            }
            else
            {
                string msg = string.Format("there is no Registration record for id equal <<<<{0} >>>>", id);
                LPLogger.Error(msg);
                throw new Exception(msg);

            }
            return msisdn;
        }
        #endregion

        #region Method :: GetRegIdByMsisdn
        public Registration GetRegIdByMsisdn(string msisdn, [Optional] WSCEntities db)
        {
            if (db == null) db = new WSCEntities();
            Registration regObj = null;
              regObj = db.Registration.FirstOrDefault(x => x.PrimaryMSISDN == msisdn && x.IsActive);
              if (regObj != null && regObj.PrimaryMSISDN != null)
            {
                return regObj;
            }
            else
            {
                string msg = string.Format("there is no Registration record for msisdn equal <<<<{0} >>>>", msisdn);
                LPLogger.Error(msg);
                throw new Exception(msg);
            }
        }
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

        #region Method :: UnRegisterCreditCard
        public bool UnRegisterCreditCard(int regid, out int responseCode)
        {
            bool returndValue = false;
            using (var db = new WSCEntities())
            {
                //  var creditCard = db.CreditCardRegistration.FirstOrDefault(x => x.RegId == regid);
                if (UnRegisterOldCreditCard(regid, db, -99))
                {
                    //    creditCard.IsActive = false;
                    //    db.SaveChanges();
                    responseCode = 0;
                    returndValue = true;
                }

                else
                {
                    responseCode = 1;
                }
            }
            return returndValue;
        }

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

                    //TODO:osamaabuzaid
                }
                _disposed = true;
            }
        }
        #endregion

        #endregion

        public bool ConfirmPayfortPayment(string orderId, string status, out int responseCode)
        {
            var paymentsManagement = new PaymentsManagement();
            string MSISDN;
            bool result = false;
            responseCode = 1;
            string note = string.Empty;
            string crmResult;
            NumberBooking.NumberBooking numberBookingObj = new NumberBooking.NumberBooking();
            SubscriptionManagement.SubscriptionManagement subscriptionManagement = new Modules.SubscriptionManagement.SubscriptionManagement();
            var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);

            switch (paymentTransaction.ServiceID)
            {
                case (int)Services.BookingNumber:
                    numberBookingObj.ConfirmCommitReservation(orderId, status, out responseCode);
                    break;
                case (int)Services.OneTimeRecharge:
                    result = ConfirmOneTimeRecharge(orderId, status, out responseCode);
                    break;
                case (int)Services.PayPostPaidBill:
                    result = ConfirmPayPostPaidBill(orderId, status, out responseCode, out crmResult);
                    break;
                case (int)Services.IncreaseCreditLimit:
                    result = ConfirmIncreaseCreditLimitByCard(orderId, status, out responseCode, out crmResult);
                    break;
                case (int)Services.VerifyCC:
                    if (paymentTransaction.StatusID == (int)PaymentStatus.AuthorizeDeletionWaiting || paymentTransaction.StatusID == (int)PaymentStatus.AuthorisedAndCancelled || paymentTransaction.StatusID == (int)PaymentStatus.AuthorDeletionRefused)
                        result = ConfirmDeleteAutherization(orderId, status, out responseCode);
                    else
                        result = ConfirmRegisterCreditCardWithVerification(orderId, status, out responseCode, out note);
                    break;
                case (int)Services.ExchangePP:
                    result = subscriptionManagement.ConfirmExchangePricePlan(orderId, status, out responseCode).ErrorCode == "0";
                    break;
            }
            return result;
        }



        public bool AddToBlockCounter()
        {
            string MSISDN = ClientContext.Instance["MSISDN"];
            if (MSISDN.StartsWith(CountryCode))
            {
                MSISDN = MSISDN.Remove(0, 3);
            }
            BlockingInfo obj = null;
            using (WSCEntities db = new WSCEntities())
            {
                obj = db.BlockingInfo.Where(p => p.MSISDN == MSISDN && p.APIName == "RechargeByVoucher").FirstOrDefault();
                //  CMBlockingInfo obj = CMBlockingInfoList.Where(x => x.MSISDN == MSISDN && x.APIName == "RechargeByVoucher").FirstOrDefault();
                if (obj == null)
                {
                    obj = new BlockingInfo { MSISDN = MSISDN, IsBlocked = false, FirstAttemptTime = DateTime.Now, BlockTime = new DateTime(1900, 1, 1), AttemptNumbers = 1, APIName = "RechargeByVoucher" };
                    db.BlockingInfo.Add(obj);
                }
                else
                {
                    obj.AttemptNumbers++;
                }
                db.SaveChanges();
            }
            return true;
        }

        public bool RechargeByVoucherBlocked()
        {
            string MSISDN = ClientContext.Instance["MSISDN"];
            if (MSISDN.StartsWith(CountryCode))
            {
                MSISDN = MSISDN.Remove(0, 3);
            }


            //  CMBlockingInfo obj = CMBlockingInfoList.Where(x => x.MSISDN == MSISDN && x.APIName == "RechargeByVoucher").FirstOrDefault();
            BlockingInfo obj = null;
            using (WSCEntities db = new WSCEntities())
            {
                obj = db.BlockingInfo.Where(p => p.MSISDN == MSISDN && p.APIName == "RechargeByVoucher").FirstOrDefault();
                if (obj != null)
                {
                    if (obj.IsBlocked.HasValue && obj.IsBlocked.Value && obj.BlockTime < DateTime.Now)
                    {
                        obj.IsBlocked = false;
                        obj.AttemptNumbers = 0;
                        obj.FirstAttemptTime = DateTime.Now;
                    }
                    else if (obj.IsBlocked.HasValue && obj.IsBlocked.Value && obj.BlockTime > DateTime.Now)
                    {
                        return obj.IsBlocked.Value;
                    }
                    else if (!obj.IsBlocked.Value)
                    {
                        if (DateTime.Now.AddMinutes(-1 * obj.FirstAttemptTime.Value.Minute).Minute > DurationForMaxNumberOfAttemptsForRechargeByVoucher_in_hour)/*number of hit in hour */
                        {
                            obj.AttemptNumbers = 0;
                            obj.FirstAttemptTime = DateTime.Now;
                        }
                        if (obj.AttemptNumbers >= MaxNumberOfAttemptsForRechargeByVoucher/*max number of attempt*/ && DateTime.Now.AddMinutes(-1 * obj.FirstAttemptTime.Value.Minute).Minute <= DurationForMaxNumberOfAttemptsForRechargeByVoucher_in_hour /*number of hit in hour */)
                        {
                            obj.IsBlocked = true;
                            obj.BlockTime = DateTime.Now.AddMinutes(BlockingDurationForRechargeByVoucher_in_hour);//number of hour blocked
                            //return 
                        }
                    }
                    db.SaveChanges();
                    return obj.IsBlocked.Value;
                }
            }
            return false;
        }

        public CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string MSISDN, string pinCode, out string CRM_ErrorValue)
        {
            if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "PaymentsWebMethod"))
            {
                CRM_ErrorValue = "22";
                return new CRM_USSD_PaymentsWebMethodResponse();
            }
            CRM_USSD_PaymentsWebMethodResponse CRM_USSD_ResponseObj = new CRM_USSD_PaymentsWebMethodResponse();
            umsprot_PaymentWebMethod CRMResponseObj2 = new umsprot_PaymentWebMethod();
            int ID;
            string requestData = "<?xml version='1.0' encoding='UTF-8'?><umsprot xmlns='' version='1'><exec_rsp result='OK'><data name='PhoneNo'>" + MSISDN + "</data><data name='PINCode'>"+ pinCode + "</data><data name='UserName'>" + WebSelfCareWebServicesUserName + "</data><data name='Password'>" + WebSelfCareWebServicesPassword + "</data></exec_rsp></umsprot>";
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "PaymentsWebMethod";
                CRM_LogTransactionObj.MethodName = "PaymentsWebMethod";
                CRM_LogTransactionObj.MSISDN = MSISDN;
                CRM_LogTransactionObj.Request = requestData;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            System.Net.WebClient client = new System.Net.WebClient();
            client.Headers.Add("Content-type", "application / xml");
            string result = client.UploadString(PaymentsWebMethodURL, requestData);
            CRMResponseObj2 = XmlUtils.Deserialize<umsprot_PaymentWebMethod>(result, new XmlSerializingOptions()) ;

            using (WSCEntities context = new WSCEntities())
            {
                var crmLogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                if (crmLogTransactionObj != null) crmLogTransactionObj.Response = result;
                context.SaveChanges();
            }
            CRM_ErrorValue = CRMResponseObj2.exec_rsp.ErrorCode;
            if (CRM_ErrorValue != "0")
            {
                CRM_USSD_ResponseObj.Response.ErrorMessage = CRMResponseObj2.exec_rsp.ErrorMessage;
                CRM_USSD_ResponseObj.ResultValue = CRMResponseObj2.exec_rsp.ResultValue;
                CRM_USSD_ResponseObj.PaidAmount = CRMResponseObj2.exec_rsp.PaidAmount;
                CRM_USSD_ResponseObj.RemainingAmount = CRMResponseObj2.exec_rsp.RemainingAmount;
                CRM_USSD_ResponseObj.UnBillChargesAmount = CRMResponseObj2.exec_rsp.UnBillChargesAmount;
                CRM_USSD_ResponseObj.AdvanceAmount = CRMResponseObj2.exec_rsp.AdvanceAmount;
            }
            else
            {
                umsprot_PaymentWebMethod_success CRMResponseObj_success = new umsprot_PaymentWebMethod_success();
                CRMResponseObj_success = XmlUtils.Deserialize<umsprot_PaymentWebMethod_success>(result, new XmlSerializingOptions());
                CRM_USSD_ResponseObj.Response.ErrorMessage = CRMResponseObj_success.exec_rsp.ErrorMessage;
               // CRM_USSD_ResponseObj.ResultValue = CRMResponseObj_success.exec_rsp.ResultValue;
                CRM_USSD_ResponseObj.PaidAmount = CRMResponseObj_success.exec_rsp.ResultValue.PaidAmount;
                CRM_USSD_ResponseObj.RemainingAmount = CRMResponseObj_success.exec_rsp.ResultValue.RemainingAmount;
                CRM_USSD_ResponseObj.UnBillChargesAmount = CRMResponseObj_success.exec_rsp.ResultValue.UnBillChargesAmount;
                CRM_USSD_ResponseObj.AdvanceAmount = CRMResponseObj_success.exec_rsp.ResultValue.AdvanceAmount;
            }
            return CRM_USSD_ResponseObj;
        }


        public CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string MSISDN, string OperationType, string pinCode, string Amount, out string CRM_ErrorValue)
        {
            string OperationTypeValue = string.Empty;

            decimal amountValid;
            bool isAmountValid = Decimal.TryParse(Amount, out amountValid);




            if (OperationType.ToLower() == "decrease")
            {
                if (string.IsNullOrEmpty(Amount))
                {
                    CRM_ErrorValue = "3";//Amount is required
                    return new CRM_USSD_UpdateOOBUAWebMethodResponse();
                }
                OperationTypeValue = "Decrease";
                pinCode = "";
                if (string.IsNullOrEmpty(Amount) || !isAmountValid || amountValid < 0)
                {
                    CRM_ErrorValue = "2";//Invalid Amount..!
                    return new CRM_USSD_UpdateOOBUAWebMethodResponse();
                }

            }
            else if (OperationType.ToLower() == "increase")
            {
                if (string.IsNullOrEmpty(pinCode))
                {
                    CRM_ErrorValue = "4";//pinCode is required
                    return new CRM_USSD_UpdateOOBUAWebMethodResponse();
                }
                OperationTypeValue = "Increase";
                Amount = "0";
            }
            else
            {
                CRM_ErrorValue = "1";//Invalid OperationType..!
                return new CRM_USSD_UpdateOOBUAWebMethodResponse();
            }
                
            

                if (!IsMsisdnValidToAddCountryCode(MSISDN, out MSISDN, "UpdateOOBUAWebMethod"))
                {
                    CRM_ErrorValue = "22";
                    return new CRM_USSD_UpdateOOBUAWebMethodResponse();
                }
                CRM_USSD_UpdateOOBUAWebMethodResponse CRM_USSD_ResponseObj = new CRM_USSD_UpdateOOBUAWebMethodResponse();
                umsprot_UpdateOOBUAWebMethod CRMResponseObj2 = new umsprot_UpdateOOBUAWebMethod();
                int ID;
                string requestData = "<?xml version='1.0' encoding='UTF-8'?><umsprot xmlns='' version='1'><exec_rsp result='OK'><data name='PhoneNo'>" + MSISDN + "</data><data name='OperationType'>" + OperationTypeValue + "</data><data name='PINCode'>" + pinCode + "</data><data name='Amount'>" + Amount + "</data><data name='UserName'>" + WebSelfCareWebServicesUserName + "</data><data name='Password'>" + WebSelfCareWebServicesPassword + "</data></exec_rsp></umsprot>";
                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj.CreationDate = DateTime.Now;
                    CRM_LogTransactionObj.SarviceName = "UpdateOOBUAWebMethod";
                    CRM_LogTransactionObj.MethodName = "UpdateOOBUAWebMethod";
                    CRM_LogTransactionObj.MSISDN = MSISDN;
                    CRM_LogTransactionObj.Request = requestData;
                    context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                    context.SaveChanges();
                    ID = CRM_LogTransactionObj.ID;
                }
                System.Net.WebClient client = new System.Net.WebClient();
                client.Headers.Add("Content-type", "application / xml");
                string result = client.UploadString(UpdateOOBUAMethodURL, requestData);
                CRMResponseObj2 = XmlUtils.Deserialize<umsprot_UpdateOOBUAWebMethod>(result, new XmlSerializingOptions());

                using (WSCEntities context = new WSCEntities())
                {
                    var crmLogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    if (crmLogTransactionObj != null) crmLogTransactionObj.Response = result;
                    context.SaveChanges();
                }
                CRM_ErrorValue = CRMResponseObj2.exec_rsp.ErrorCode;
                if (CRM_ErrorValue != "0")
                {
                    CRM_USSD_ResponseObj.Response.ErrorMessage = CRMResponseObj2.exec_rsp.ErrorMessage;
                    CRM_USSD_ResponseObj.ResultValue = CRMResponseObj2.exec_rsp.ResultValue;
                    CRM_USSD_ResponseObj.Value = CRMResponseObj2.exec_rsp.Value;
                    CRM_USSD_ResponseObj.CreditLimit = CRMResponseObj2.exec_rsp.CreditLimit;
                }
                else
                {
                    umsprot_UpdateOOBUAWebMethod_success CRMResponseObj_success = new umsprot_UpdateOOBUAWebMethod_success();
                    CRMResponseObj_success = XmlUtils.Deserialize<umsprot_UpdateOOBUAWebMethod_success>(result, new XmlSerializingOptions());
                    CRM_USSD_ResponseObj.Response.ErrorMessage = CRMResponseObj_success.exec_rsp.ErrorMessage;
                    //CRM_USSD_ResponseObj.ResultValue = CRMResponseObj_success.exec_rsp.ResultValue;
                    CRM_USSD_ResponseObj.Value = CRMResponseObj_success.exec_rsp.data.Value;
                    CRM_USSD_ResponseObj.CreditLimit = CRMResponseObj_success.exec_rsp.data.CreditLimit;
                }
                return CRM_USSD_ResponseObj;
            
          
        }

        public PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string MSISDN, string ContractNumber, out string CRM_ErrorValue)
        {

            if (!MSISDN.StartsWith(CountryCode))
            {
                MSISDN = CountryCode + MSISDN;
            }
            PostpaidPaymentsHistoryResponse PostpaidPaymentsHistoryResponseObj = new PostpaidPaymentsHistoryResponse();
            //PostpaidPaymentsHistoryResponseObj.Result=new PostpaidPaymentsHistoryResult();

            int ID;
            string request = string.Format("request Parameters GetPaymentHistory  phoneNo={0},ContractNumber={1}, UserName={2}, Password={3}",
                                          MSISDN, ContractNumber, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
              using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "WebSelfCare";
                CRM_LogTransactionObj.MethodName = "GetPaymentHistory";
                CRM_LogTransactionObj.MSISDN = MSISDN;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            GetPostpaidPaymentsHistoryService.WebSelfCareClient client = new GetPostpaidPaymentsHistoryService.WebSelfCareClient();
            GetPostpaidPaymentsHistoryService.Payments PaymentsHistoryObj = client.GetPaymentsHistory(MSISDN, ContractNumber, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);

            PostpaidPaymentsHistoryResponseObj.PostpaidPaymentsHistory = new List<PostpaidPaymentsHistory>();    
            CRM_ErrorValue=PaymentsHistoryObj.Results.ErrorCode;
            if(CRM_ErrorValue==CrmValidResult){
                for (int i = 0; i < PaymentsHistoryObj.PaymentHistory.Length; i++)
                {
                    PostpaidPaymentsHistoryResponseObj.PostpaidPaymentsHistory.Add(new PostpaidPaymentsHistory()
                    {
                        Notes = PaymentsHistoryObj.PaymentHistory[i].Notes,
                        AllocatedAmount = PaymentsHistoryObj.PaymentHistory[i].AllocatedAmount,
                        ContractNumber = PaymentsHistoryObj.PaymentHistory[i].ContractNumber,
                        CreatedBy = PaymentsHistoryObj.PaymentHistory[i].CreatedBy,
                        PaymentAmount = PaymentsHistoryObj.PaymentHistory[i].PaymentAmount,
                        PaymentDate = String.Format("{0:dd-MM-yyyy hh:mm:ss tt}", PaymentsHistoryObj.PaymentHistory[i].PaymentDate),
                        PaymentMethod = PaymentsHistoryObj.PaymentHistory[i].PaymentMethod,
                        PaymentMethodDescription = PaymentsHistoryObj.PaymentHistory[i].PaymentMethodDescription,
                        PaymentSubType = PaymentsHistoryObj.PaymentHistory[i].PaymentSubType,
                        PaymentSubTypeDescription = PaymentsHistoryObj.PaymentHistory[i].PaymentSubTypeDescription,
                        PaymentType = PaymentsHistoryObj.PaymentHistory[i].PaymentType,
                        PaymentTypeDescription = PaymentsHistoryObj.PaymentHistory[i].PaymentType,
                        PhoneNumber = PaymentsHistoryObj.PaymentHistory[i].PhoneNumber
                    });
                }
            }
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                CRM_LogTransactionObj.Response = PaymentsHistoryObj.Serialize();
                context.SaveChanges();
            }
            return PostpaidPaymentsHistoryResponseObj;
           
           
        }
    }

}
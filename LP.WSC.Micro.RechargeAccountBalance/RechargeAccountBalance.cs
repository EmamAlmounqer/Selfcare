using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RechargeAccountBalance;
using LP.WSC.Core.wsPaymentGateWay;
using LP.Core.Utilities.Logging;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Threading.Tasks;
using RestSharp;
using Newtonsoft.Json;
using System.Configuration;

namespace LP.WSC.Micro.RechargeAccountBalance
{
    public class RechargeAccountBalance
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool CallModifyCustomerStatus = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["CallModifyCustomerStatus"]??"false");
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");


        /// <summary>
        /// One Time Recharge By Card In the wallet
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="amount"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool OneTimeRechargeByCard(string MSISDN, decimal amount, int regId, out int responseCode)
        {


            bool result = false;
            string ChannelID = "Web";
            string comment = null;
            SubscribtionData subscribtionDetails = null;
            AccountData accountDetails = null;
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            string userIp = "10.10.10.10";
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                    if (bookednumber == null)
                    {
                        responseCode = 30;
                        return false;
                    }

                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);
                    if (amount > 0)
                    {
                        if (amount >= _maximumAmountAllowedForOfflinePayment)
                        {
                            responseCode = 6;
                            result = false;
                            return result;
                        }
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked )
                            {
                                responseCode = 28;
                                result = false;
                                return result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            responseCode = 29;
                            result = false;
                            return result;
                        }

                        int Code = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 31;
                                result = false;
                                return result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + Code);
                        }

                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = Convert.ToInt16(amount),
                            MSISDN = MSISDN,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,

                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();
                        PaymentClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge } };

                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.PaymentType == 1);

                        if (userCreditCard == null)
                        {
                            responseCode = 25;
                            result = false;
                            return result;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            responseCode = 26;
                            result = false;
                            return result;
                        }
                        paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            result = false;
                            return result;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                        {
                            responseCode = -7;
                            return false;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            return false;
                        }

                        var obj = new ServicePayment
                        {
                            ServiceId = (int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge,
                            MSISDN = MSISDN,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = amount,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = RegID,

                        };
                        db.ServicePayment.Add(obj);
                        db.SaveChanges();
                        try
                        {
                            oneTimeRechargeByCardLog.ServicePaymentId = obj.ID;
                            db.SaveChanges();
                            if (Convert.ToInt32(paymentresponse.Status) == 9)
                            {
                                paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                ModifyCustomerStatus(MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, amount, paymentresponse.OrderId /*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)//  "0" Success reponce from nobil
                                {
                                    if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                    {
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        result = true;
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    responseCode = 24;
                                }

                            }
                            else
                            {
                                responseCode = 6;
                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                db.SaveChanges();
                            }

                        }
                        catch (Exception ex)
                        {
                            LPLogger.Error(ex.Message);
                            responseCode = -1;
                            result = false;
                            return result;
                        }
                    }
                    else
                    {
                        responseCode = 17;
                    }
                }
            }
            else
            {
                // "Email returned null from nobill";
                responseCode = 16;
            }
            return result;
        }

        /// <summary>
        /// One Time Recharge By Card Online
        /// </summary>
        /// <param name="CVV">ex 123</param>
        /// <param name="MSISDN"></param>
        /// <param name="amount"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public PaymentOneTimeResults OneTimeRechargeByCardOnline(string CVV, string MSISDN, decimal amount, int regId, bool skipPendingPaymentCheck, out int responseCode)
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                    if (bookednumber == null)
                    {
                        responseCode = 30;
                        return paymentonetimeresults;
                    }
                    if (amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                responseCode = 28;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            responseCode = 29;
                            return paymentonetimeresults;
                        }

                        int Code = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = Convert.ToInt16(amount),
                            MSISDN = MSISDN,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1);
                        if (userCreditCard == null)
                        {
                            responseCode = 25;
                            return paymentonetimeresults;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            responseCode = 26;
                            return paymentonetimeresults;
                        }
                        if (paymentsmanagement.CheckPendingPayments((int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge, regId, skipPendingPaymentCheck))
                        {
                            responseCode = 31;
                            return paymentonetimeresults;
                        }
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge } };
                        paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = -7;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            return paymentonetimeresults;
                        }
                        var servicepayment = new ServicePayment
                        {
                            ServiceId = (int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge,
                            MSISDN = MSISDN,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = amount,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = regId,
                            PAYID = paymentresponse.PAYID,
                            OrderID = paymentresponse.OrderId,
                            PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                        };
                        db.ServicePayment.Add(servicepayment);
                        db.SaveChanges();
                        try
                        {
                            oneTimeRechargeByCardLog.ServicePaymentId = servicepayment.ID;
                            db.SaveChanges();
                            if (Convert.ToInt32(paymentresponse.Status) == 9)
                            {
                                paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                ModifyCustomerStatus(MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, amount, paymentresponse.OrderId/* Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {
                                    if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                    {
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        db.SaveChanges();
                                        responseCode = 0;
                                        return paymentonetimeresults;
                                    }
                                }
                                else
                                {
                                    responseCode = 29;
                                    return paymentonetimeresults;
                                }

                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 20)
                            {
                                paymentonetimeresults = new PaymentOneTimeResults
                                {
                                    HTML_ANSWER = paymentresponse.HtmlAnswer,
                                    OrderID = paymentresponse.OrderId,
                                    Status = "2"
                                };
                                responseCode = 1;
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                db.SaveChanges();
                                return paymentonetimeresults;
                            }
                            else
                            {
                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                db.SaveChanges();
                                responseCode = 6;
                                return paymentonetimeresults;
                            }
                        }
                        catch (Exception ex)
                        {
                            LPLogger.Error(ex.Message);
                            responseCode = -1;
                            return paymentonetimeresults;
                        }
                    }
                    else
                    {
                        responseCode = 17;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                responseCode = 16;
                return paymentonetimeresults;
            }
            responseCode = 0;
            return paymentonetimeresults;
        }
        /// <summary>
        /// Confirm One Time Recharge (check if the payment COMPLETED or DECLINED) ESB.  
        /// </summary>
        /// <param name="paymentTransactionId"></param>
        /// <param name="orderID"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    NobillRechargeConfiguration nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    PostEventData postEventData = new PostEventData();

                    if (servicepayment != null && servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                    {
                        nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                    }
                    else
                    {
                        nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                    }

                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            if (!servicepayment.IsServiceDelivered /*|| servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge*/)
                            {
                                var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                                //paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                                if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
                                {
                                    if (payment.CardALIAS != "DEBITCARD")
                                    {
                                        var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                        if (cardInfo.CARDNO != null)
                                        {
                                            if (!string.IsNullOrEmpty(cardInfo.ExpiryDate))
                                            {
                                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                            }
                                            else
                                            {
                                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";;" + servicepayment.PAYID;
                                            }

                                        }
                                        else
                                        {
                                            comment = "ApplePay;" + servicepayment.PAYID;
                                        }
                                    }
                                    else
                                    {
                                        
                                        comment = "DEBITCARD;" + servicepayment.PAYID;
                                        return DebitConfirmOneTimeRechargeForPendingPaymentService(paymentTransactionId, orderID, status, out responseCode);
                                    }
                                }
                                else
                                {
                                    comment = "ApplePay;" + servicepayment.PAYID;
                                }
                              
                                ModifyCustomerStatus(servicepayment.MSISDN);
                               
                                responseCode = CreditManagementAPIs.AccountAdjustment(servicepayment.MSISDN, Convert.ToDecimal(servicepayment.Amount), /*Guid.NewGuid().ToString()/**/orderID, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {
                                    if (UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.Success))
                                    {
                                        if (onetimerechargebycardlog != null)
                                            onetimerechargebycardlog.Status = (int)RechargServiceStatus.Confirmcharged;

                                        db.SaveChanges();
                                        return true;
                                    }
                                }
                                else
                                {
                                    responseCode = -1;
                                    UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.FailedPermanently);
                                    return false;
                                }

                            }
                            else
                            {
                                responseCode = 0;
                                return true;
                            }
                        }
                        else
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                    else if (status == ePaymentStatus.DECLINED)
                    {

                        var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                        if (oneTimeRechargeByCardLog != null)
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                        responseCode = 5;
                        return true;
                    }
                    else
                    {
                        responseCode = 5;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }
        /// <summary>
        /// can't be used
        /// </summary>
        /// <param name="paymentTransactionId"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        private bool ConfirmPaymentByPaymentTransactionId(int paymentTransactionId, WSCEntities db)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Get Spending limit
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public spendingResponse GetSpendinglimit(string MSISDN, int regId, out int responseCode)
        {
            spendingResponse objspendingResponse = new spendingResponse();
            var paymentgateway = new PaymentGateWayAPIs();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    responseCode = -2;
                    return objspendingResponse;
                }
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive & x.PaymentType == 1);
                if (usercrdit != null)
                {
                    var CardLimit = paymentgateway.GetCardLimit(usercrdit.CreditID);
                    if (CardLimit != null)
                    {
                        objspendingResponse.Currentspending = CardLimit.CurrentSpendingPerPeriod;
                        objspendingResponse.Currentspendlimit = CardLimit.Limit;
                        objspendingResponse.Response.IsSuccess = true;
                        responseCode = 0;
                        return objspendingResponse;
                    }
                    responseCode = 0;
                    return objspendingResponse;
                }
                else
                {
                    objspendingResponse.Response.IsSuccess = false;
                    responseCode = -1;
                    return objspendingResponse;
                }
            }
        }
        /// <summary>
        /// Set Spending limit
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="spendLimitValue"></param>
        /// <param name="RegId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        //public bool SetSpendinglimit(string MSISDN, int spendLimitValue, int RegId, out int responseCode)
        //{
        //    var paymentgateway = new PaymentGateWayAPIs();
        //    bool result = false;
        //    int OldSpendinglimitResponseCode = 0;
        //    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegId);
        //        if (bookednumber == null)
        //        {
        //            responseCode = -4;
        //            return false;
        //        }

        //        if (string.IsNullOrEmpty(MSISDN))
        //        {
        //            responseCode = -3;
        //            return false;
        //        }
        //        if (spendLimitValue > Convert.ToInt32(CommonUtilites.GetBusinessSettingsByID((int)eBusinessSettings.MaxSpendLimit).Value))
        //        {
        //            responseCode = -5;
        //            return false;
        //        }
        //        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //        spendingResponse OldSpendinglimit = GetSpendinglimit(MSISDN, RegId, out OldSpendinglimitResponseCode);
        //        if (OldSpendinglimit != null)
        //        {
        //            if (spendLimitValue < OldSpendinglimit.Currentspendlimit)
        //            {
        //                if (!IsEligibleSpendinglimit(MSISDN, spendLimitValue))
        //                {
        //                    responseCode = -2;
        //                    return false;
        //                }
        //            }
        //        }
        //        var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive & x.PaymentType == 1);
        //        if (usercredit != null)
        //        {
        //            result = paymentgateway.UpdateCardLimit(usercredit.CreditID, Convert.ToDecimal(spendLimitValue), eSetLimitPeriod.MONTHLY);
        //            responseCode = 0;
        //            if (OldSpendinglimit.Response.IsSuccess && OldSpendinglimitResponseCode == 0 && result)
        //            {
        //                db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = usercredit.CreditID, DateTime = DateTime.Now, RegId = RegId, OldSpendLimit = OldSpendinglimit.Currentspendlimit, NewSpendLimit = Convert.ToDecimal(spendLimitValue) });
        //                db.SaveChanges();
        //                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
        //                {
        //                    Client.ForceRetryActivateServicesAsync(MSISDN, usercredit.CreditID);
        //                }
        //            }
        //            return result;
        //        }
        //        else
        //        {
        //            responseCode = -1;
        //            return result;
        //        }
        //    }

        //}
        /// <summary>
        /// Update Service And Confirm Payment Transaction Delivery(log table)
        /// </summary>
        /// <param name="paymentTransactionId"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public bool UpdateserviceAndConfirmDelivery(int paymentTransactionId, WSCEntities db, int paymentOnlineStatus)
        {
            bool result = false;
            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == paymentTransactionId);
            if (paymentTransaction != null)
            {
                paymentTransaction.IsServiceDelivered = true;
                paymentTransaction.Status = paymentOnlineStatus;
                paymentTransaction.UpdateStatusDate = DateTime.Now;
                paymentTransaction.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                paymentTransaction.IsConfirmed = true;
                result = true;
            }
            else
            {
                result = false;
            }
            db.SaveChanges();
            return result;
        }
        /// <summary>
        /// Update Service And Confirm Delivery Online Payment
        /// </summary>
        /// <param name="paymentTransactionId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public bool UpdateServiceAndConfirmDeliveryOnlinePayment(int paymentTransactionId, ExternalApis.ServiceStatus status)
        {
            using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
            {
                client.UpdateServiceStatusAsync(new ExternalApis.ServiceStatusObj { status = status, transactionID = paymentTransactionId });
            }
            return true;
        }


        //public bool ModifyCustomerStatus(string MSISDN)
        //{
        //    #region Check nobill status
        //    IRestResponse response = null;
        //    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseModifyStatusURL"]);
        //    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ModifyStatusApiURL"], Method.POST);
        //    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
        //    request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
        //    response = client1.Execute(request);
        //    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
        //    dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
        //    if (!response.IsSuccessful)
        //    {
        //        return false;
        //    }
        //    return true;
        //    #endregion
        //}



        /// <summary>
        /// To Make sure the money is enough to buy the plan
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        //public bool IsEligibleSpendinglimit(string MSISDN, int limit)
        //{
        //    PlanServices.CustomerSubscription currents = null;
        //    PlanServices.ResultCode resultCode;
        //    List<int> planList = new List<int>();
        //    List<PlanServices.Service> availableServices = null;
        //    decimal planPrice = 0;
        //    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
        //    {
        //        resultCode = Client.GetSubscriptionPlans(MSISDN, out currents);
        //        if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //        {
        //            using (WSCEntities db = new WSCEntities())
        //            {
        //                List<int> plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Select(x => x.ID).ToList();
        //                foreach (var item in plantypes)
        //                {
        //                    foreach (var subscription in currents.CustomerServices.Where(p => p.ServiceStatus == PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE && !(p.IsBooster || p.IsBonus) && (int)p.ServiceType == item))
        //                    {
        //                        planList.Add(subscription.FutureServiceID);
        //                    }
        //                }
        //                if (planList != null)
        //                {
        //                    planPrice = GetPackagesPricing(planList);
        //                    if (planPrice == 0)
        //                    {
        //                        resultCode = Client.GetAvailableServices(new List<int>() { 1, 3, 4 }, null, out availableServices);
        //                        foreach (PlanServices.Service item in availableServices)
        //                        {
        //                            if (planList.Any(p => p == item.Id))
        //                            {
        //                                planPrice += item.Cost;
        //                            }
        //                        }
        //                    }
        //                    if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //                    {
        //                        if (limit < planPrice)
        //                        {
        //                            return false;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    return true;
        //}
        /// <summary>
        /// Get Packages Pricing
        /// </summary>
        /// <param name="planId"></param>
        /// <returns></returns>
        //public decimal GetPackagesPricing(List<int> planId)
        //{
        //    using (PricingServices.PricingServiceClient client = new PricingServices.PricingServiceClient())
        //    {
        //        PricingServices.PlanPrice packagePrice;
        //        PricingServices.ResultCode Result = client.GetPlanPrice(planId, null, out packagePrice);
        //        if (Result.ResultStatus == PricingServices.ResultCodeStatus.Success)
        //        {
        //            return packagePrice.NetCost;
        //        }
        //        return 0;
        //    }
        //}
        public bool ModifyCustomerStatus(string MSISDN)
        {
            if (!CallModifyCustomerStatus)
            {
                return true;
            }
            #region Check nobill status
            IRestResponse response = null;
            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseModifyStatusURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ModifyStatusApiURL"], Method.POST);
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
            response = client1.Execute(request);
            var responseResult = new { ErrorCode = "", ErrorMessage = "" };
            dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
            if (!response.IsSuccessful)
            {
                return false;
            }
            return true;
            #endregion
        }
        public bool DebitConfirmOneTimeRechargeForPendingPaymentService(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string ResponseCode;

                    NobillRechargeConfiguration nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Debit_OneTime_Refill);
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();

                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
                            decimal AmountWithoutVAT = servicepayment.Amount / (1 + VATAmount) ?? 0;

                            if (!servicepayment.IsServiceDelivered)
                            {
                                //ModifyCustomerStatus(servicepayment.MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(servicepayment.MSISDN, Convert.ToDecimal(servicepayment.Amount), orderID/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {

                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = 1;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = true;




                                    onetimerechargebycardlog.Status = (int)RechargServiceStatus.Confirmcharged;

                                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicepayment.RegId && x.BookedNumber == servicepayment.MSISDN);

                                    db.SaveChanges();



                                    return true;
                                }

                                else
                                {
                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = (int)status;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = false;

                                    responseCode = -1;
                                    //UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.FailedPermanently);
                                    return false;
                                }
                            }
                            else
                            {
                                responseCode = 0;
                                return true;
                            }


                        }
                        else
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                    else if (status == ePaymentStatus.DECLINED)
                    {

                        var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                        if (oneTimeRechargeByCardLog != null)
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                        responseCode = 5;
                        return true;
                    }
                    else
                    {
                        responseCode = 5;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }


    }
}
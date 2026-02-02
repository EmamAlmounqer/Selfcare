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
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.NotificationContract;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;

namespace LP.WSC.Micro.RechargeAccountBalance.API
{
    public class RechargeAccountBalance
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);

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
            //ePaymentStatus status1 = ePaymentStatus.COMPLETED;
            //ConfirmOneTimeRecharge(5185, "31652131598020190acd8d3c-6b92-", status1, out responseCode);

            bool result = false;
            string ChannelID = "Web";
            string comment = null;
            SubscribtionData subscribtionDetails = null;
            AccountData accountDetails = null;
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            //MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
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
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 30;
                        return false;
                    }

                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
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

                        decimal AmountWithVat = amount + (amount * VATAmount);

                        PaymentClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.PaymentType == 1/* && p.IsDefaultForTopUp == true*/);

                        if (userCreditCard == null)
                        {
                            responseCode = 25;
                            result = false;
                            return result;
                        }
                        int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                        if (AllowedRecurringPayment != 0)
                        {
                            HttpClientContext.Add("ResponseCode", "CreditCardNotSupportRecurringPayment");
                            responseCode = 32;
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            db.SaveChanges();
                            result = false;
                            return result;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            responseCode = 26;
                            result = false;
                            return result;
                        }

                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


                        if (regId == RegIdForMSISDN.RegId)
                        {

                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if(MainUaid==null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.Benefited_UID = BenefitedUID;  // if the first Active Number it will be null coz the First Crm Id Saved in the registartion Table 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                responseCode = 27;
                                result = false;
                                return result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                responseCode = -7;
                                return false;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                responseCode = -8;
                                return false;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegID,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,


                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OffilneTopUPfromCard", "8");
                            try
                            {
                                oneTimeRechargeByCardLog.ServicePaymentId = obj.ID;
                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    ModifyCustomerStatus(MSISDN);
                                     responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                    if (responseCode == 0 || responseCode == 15)//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            List<Core.Utilites.EventParam> param = new List<Core.Utilites.EventParam>();
                                            NotificationEngine notification = new NotificationEngine();
                                            List<Core.Utilites.EventParam> parameterList = new List<Core.Utilites.EventParam>();
                                            param.Add(new Core.Utilites.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new Core.Utilites.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new Core.Utilites.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });


                                            notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            result = true;
                                            db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        //HttpClientContext.Add("ResponseCode", "TechnicalError");
                                        responseCode = 24;
                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    responseCode = 6;
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                    db.SaveChanges();
                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                responseCode = -1;
                                result = false;
                                return result;
                            }
                        }

                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.Benefited_UID = CRMAccountNumber;
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            // paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                responseCode = 27;
                                result = false;
                                return result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                responseCode = -7;
                                return false;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                responseCode = -8;
                                return false;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)DataContact.RechargeAccountBalance.Services.TopUpForSubAccount,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegIdForMSISDN.RegId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("TopUPForSubAccount", "8");
                            try
                            {
                                oneTimeRechargeByCardLog.ServicePaymentId = obj.ID;
                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    ModifyCustomerStatus(MSISDN);
                                    responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                    if (responseCode == 0 || responseCode == 15)//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            List<Core.Utilites.EventParam> param = new List<Core.Utilites.EventParam>();
                                            NotificationEngine notification = new NotificationEngine();
                                            List<Core.Utilites.EventParam> parameterList = new List<Core.Utilites.EventParam>();
                                            param.Add(new Core.Utilites.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new Core.Utilites.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new Core.Utilites.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });


                                            notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            result = true;
                                            db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        //HttpClientContext.Add("ResponseCode", "TechnicalError");
                                        responseCode = 24;
                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    responseCode = 6;
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                    db.SaveChanges();
                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                responseCode = -1;
                                result = false;
                                return result;
                            }
                        }
                        else
                        {
                            responseCode = 26;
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
        /// One Time Recharge By  Other Card In the wallet
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="amount"></param>
        /// <param name="thresholdID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool OneTimeRechargeByOtherCard(string MSISDN, decimal amount, int thresholdID, out int responseCode)
        {
            int RegIdForCreditCardHolder = 0;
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

            string userIp = "10.10.10.10";
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            //if (!string.IsNullOrEmpty(emailAddresss))
            //{
            using (var db = new WSCEntities())
            {

                Booked_Numbers BookedNumberForChild = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN & x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                var _threshold = db.Threshold.FirstOrDefault(x => x.Id == thresholdID && x.BookedNumberID == BookedNumberForChild.ID);

                RegIdForCreditCardHolder = db.UserCreditCard.FirstOrDefault(x => x.CreditID == _threshold.CardId/* && x.IsDefultforRecurringPayment == true*/).RegID;
                if (RegIdForCreditCardHolder == 0)
                {
                    responseCode = 32;
                    return false;
                }
                Registration CreditCardHolderRegistratioDetails = db.Registration.FirstOrDefault(x => x.ID == RegIdForCreditCardHolder);

                var bookednumber = CreditCardHolderRegistratioDetails.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegIdForCreditCardHolder && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                //var BookedNumberForChild = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                var IfHaveAccess = CreditCardHolderRegistratioDetails.Access.FirstOrDefault(x => x.RegID == RegIdForCreditCardHolder && x.BookedNumberID == BookedNumberForChild.ID && x.AccessTypeID == 1);
                if (bookednumber == null && IfHaveAccess == null)
                {
                    responseCode = 30;
                    return false;
                }

                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Auto_Refill);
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

                    decimal AmountWithVat = amount + (amount * VATAmount);
                    PaymentClientResponse paymentresponse;
                    var paymentgateway = new PaymentGateWayAPIs();
                    var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = MSISDN } };

                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };

                    int RegID = _threshold.RegId;


                    UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegIdForCreditCardHolder && p.IsActive && p.PaymentType == 1);

                    if (userCreditCard == null)
                    {
                        responseCode = 32;
                        result = false;
                        return result;
                    }
                    if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                    {
                        responseCode = 26;
                        result = false;
                        return result;
                    }

                    var FatherBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegIdForCreditCardHolder && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true);

                    if (_threshold.TypeID == 1)
                    {
                        int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                        if (AllowedRecurringPayment != 0)
                        {
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            HttpClientContext.Add("ResponseCode", "CreditCardNotSupportRecurringPayment");
                            _threshold.IsActive = 0;
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            db.SaveChanges();
                            responseCode = -16;
                            return false;

                        }
                        string BenefitedUID = CreditCardHolderRegistratioDetails.AccountNumber;
                        if (bookednumber != null && (bookednumber.CRMAccountID != null || bookednumber.CRMAccountID != string.Empty))
                        {
                            BenefitedUID = bookednumber.CRMAccountID;
                        }
                        string MainUaid = CreditCardHolderRegistratioDetails.AccountNumber;
                        if (MainUaid == null)
                        {
                            MainUaid = bookednumber.CRMAccountID;
                        }
                        PaymentRequest paymentRequest = new PaymentRequest();
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = CreditCardHolderRegistratioDetails.Email;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = CreditCardHolderRegistratioDetails.AccountNumber;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                        var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                        if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                        else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                        paymentRequest.CardId = userCreditCard.CreditID;
                        paymentRequest.PaymentTransActionId = -1;
                        paymentRequest.Benefited_UID = BenefitedUID;
                        paymentRequest.IsOnlinePayment = false;

                        paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                        //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), CreditCardHolderRegistratioDetails.Email, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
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
                            Amount = AmountWithVat,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = RegID,
                            PAYID = paymentresponse.PAYID,
                            OrderID = paymentresponse.OrderId,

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
                                //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                ModifyCustomerStatus(MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)//  "0" Success reponce from nobil
                                {
                                    if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                    {
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        result = true;
                                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = FatherBookedNumber.TagName });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "MONTHLY" });

                                        HttpClientContext.Add("OffilneTopUP", param);
                                        HttpClientContext.Add("ResponseCode", "Recharge");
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

                    else if (BookedNumberForChild.RegId != RegIdForCreditCardHolder && IfHaveAccess != null)
                    {
                        int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                        if (AllowedRecurringPayment != 0)
                        {
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            HttpClientContext.Add("ResponseCode", "CreditCardNotSupportRecurringPayment");
                            _threshold.IsActive = 0;
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            db.SaveChanges();
                            responseCode = -16;
                            return false;

                        }
                        string CRMAccountNumber;
                        if (bookednumber == null)
                        {
                            CRMAccountNumber = BookedNumberForChild.CRMAccountID;
                        }
                        else
                        {
                            CRMAccountNumber = bookednumber.CRMAccountID;
                        }

                        PaymentRequest paymentRequest = new PaymentRequest();
                        paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                        paymentRequest.EmailAddresss = CreditCardHolderRegistratioDetails.Email;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = CreditCardHolderRegistratioDetails.AccountNumber;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                        var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                        if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                        else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString();
                        paymentRequest.CardId = _threshold.CardId ?? 0;
                        paymentRequest.PaymentTransActionId = -1;
                        paymentRequest.Benefited_UID = CRMAccountNumber;
                        paymentRequest.IsOnlinePayment = false;

                        paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                        //paymentresponse = paymentgateway.PaymentOffline(_threshold.CardId ?? 0, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), CreditCardHolderRegistratioDetails.Email, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            result = false;
                            return result;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                        {
                            HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                            responseCode = -7;
                            return false;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                            responseCode = -8;
                            return false;
                        }

                        var obj = new ServicePayment
                        {
                            ServiceId = (int)DataContact.RechargeAccountBalance.Services.TopUpForSubAccount,
                            MSISDN = MSISDN,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = AmountWithVat,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = RegIdForCreditCardHolder,
                            PAYID = paymentresponse.PAYID,
                            OrderID = paymentresponse.OrderId,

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
                                //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                ModifyCustomerStatus(MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId /*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)//  "0" Success reponce from nobil
                                {
                                    if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                    {
                                        oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                        result = true;
                                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "FatherMSISDN", Value = FatherBookedNumber.BookedNumber });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = IfHaveAccess.TagName });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "MONTHLY" });
                                        HttpClientContext.Add("OffilneTopUP", param);
                                        HttpClientContext.Add("ResponseCode", "FAMILY_ALLOWANCE");
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    //HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    responseCode = 24;
                                }

                            }


                            else
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                responseCode = 6;
                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                db.SaveChanges();
                            }

                        }
                        catch (Exception ex)
                        {
                            HttpClientContext.Add("ResponseCode", "TechnicalError");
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
                else
                {
                    responseCode = 25;
                }
            }

            //else
            //{
            //    // "Email returned null from nobill";
            //    responseCode = 16;
            //}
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
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus==(int)ReservationType.commit && x.BookingStatus==1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 30;
                        return paymentonetimeresults;
                    }
                    if (amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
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

                        decimal AmountWithVat = amount + (amount * VATAmount);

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

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }
                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = true;
                            paymentRequest.Benefited_UID = BenefitedUID;
                            paymentRequest.CVV = CVV;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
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
                                Amount = AmountWithVat,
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
                                    // var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    ModifyCustomerStatus(MSISDN);
                                    responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                    if (responseCode == 0 || responseCode == 15)
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            db.SaveChanges();
                                            responseCode = 0;
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                            HttpClientContext.Add("OnlineTopUP", param);
                                            HttpClientContext.Add("ResponseCode", "Recharge");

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
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }

                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = true;
                            paymentRequest.Benefited_UID = CRMAccountNumber;
                            
                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);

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
                                ServiceId = (int)DataContact.RechargeAccountBalance.Services.TopUpForSubAccount,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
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
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    ModifyCustomerStatus(MSISDN);
                                    responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                    if (responseCode == 0 || responseCode == 15)
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                            db.SaveChanges();
                                            responseCode = 0;
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "FatherMSISDN", Value = FatherMSISDN.BookedNumber });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = IfHaveAccess.TagName });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                            HttpClientContext.Add("OnlineTopUP", param);
                                            HttpClientContext.Add("ResponseCode", "FAMILY_ALLOWANCE");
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
                    string ResponseCode;
                    NobillRechargeConfiguration nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();

                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                            Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                            paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                            var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                            comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                            ModifyCustomerStatus(servicepayment.MSISDN);
                            responseCode = CreditManagementAPIs.AccountAdjustment(servicepayment.MSISDN, Convert.ToDecimal(servicepayment.Amount), orderID/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.Success))
                                {
                                    decimal AmountWithoutVAT = servicepayment.Amount / (1 + VATAmount) ?? 0;
                                    onetimerechargebycardlog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    //var serverPaymentRecord = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicepayment.RegId && x.BookedNumber == servicepayment.MSISDN);
                                    if (bookednumber == null)
                                    {



                                        var FatherNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicepayment.RegId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                                        var childNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == servicepayment.MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                                        var Access = db.Access.FirstOrDefault(x => x.BookedNumberID == childNumber.ID && x.RegID == FatherNumber.RegId && x.AccessTypeID == 1);
                                        //List<@params> param = new List<@params>();
                                        //param.Add(new @params { key = "Amount", value = servicepayment.Amount.ToString() });
                                        //param.Add(new @params { key = "ChildMSISDN", value = servicepayment.MSISDN });
                                        //param.Add(new @params { key = "FatherMSISDN", value = FatherNumber.BookedNumber });
                                        //param.Add(new @params { key = "TagName", value = Access.TagName });
                                        //param.Add(new @params { key = "TopUpType", value = "ONE-OFF" });
                                        List<Core.Utilites.EventParam> param = new List<Core.Utilites.EventParam>();
                                        param.Add(new Core.Utilites.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                        param.Add(new Core.Utilites.EventParam { Name = "ChildMSISDN", Value = servicepayment.MSISDN });
                                        param.Add(new Core.Utilites.EventParam { Name = "FatherMSISDN", Value = FatherNumber.BookedNumber });
                                        param.Add(new Core.Utilites.EventParam { Name = "TagName", Value = Access.TagName });
                                        param.Add(new Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                        HttpClientContext.Add("OnlineTopUP", param);
                                        HttpClientContext.Add("ResponseCode", "FAMILY_ALLOWANCE");
                                        ResponseCode = HttpClientContext.Get("ResponseCode");

                                        if (!string.IsNullOrEmpty(HttpClientContext.Get("OnlineTopUP")))
                                            postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUP"));

                                        Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/RechargeOnlinePayment", postEventData, userReg.Email, ResponseCode));
                                    }
                                    else
                                    {
                                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                        // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "SonMSISDN", Value = MSISDN });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = bookednumber.BookedNumber });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                        HttpClientContext.Add("OnlineTopUP", param);
                                        HttpClientContext.Add("ResponseCode", "Recharge");
                                        ResponseCode = HttpClientContext.Get("ResponseCode");
                                        if (!string.IsNullOrEmpty(HttpClientContext.Get("OnlineTopUP")))
                                            postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUP"));

                                        Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/RechargeOnlinePayment", postEventData, userReg.Email, ResponseCode));
                                    }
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
        public bool SetSpendinglimit(string MSISDN, int spendLimitValue, int RegId, out int responseCode)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            bool result = false;
            int OldSpendinglimitResponseCode = 0;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegId);
                if (bookednumber == null)
                {
                    responseCode = -4;
                    return false;
                }

                if (string.IsNullOrEmpty(MSISDN))
                {
                    responseCode = -3;
                    return false;
                }
                if (spendLimitValue > Convert.ToInt32(CommonUtilites.GetBusinessSettingsByID((int)eBusinessSettings.MaxSpendLimit).Value))
                {
                    responseCode = -5;
                    return false;
                }
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                spendingResponse OldSpendinglimit = GetSpendinglimit(MSISDN, RegId, out OldSpendinglimitResponseCode);
                if (OldSpendinglimit != null)
                {
                    if (spendLimitValue < OldSpendinglimit.Currentspendlimit)
                    {
                        if (!IsEligibleSpendinglimit(MSISDN, spendLimitValue, RegId))
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                }
                var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive & x.PaymentType == 1);
                if (usercredit != null)
                {
                    result = paymentgateway.UpdateCardLimit(usercredit.CreditID, Convert.ToDecimal(spendLimitValue), eSetLimitPeriod.MONTHLY);
                    responseCode = 0;
                    if (OldSpendinglimit.Response.IsSuccess && OldSpendinglimitResponseCode == 0 && result)
                    {
                        db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = usercredit.CreditID, DateTime = DateTime.Now, RegId = RegId, OldSpendLimit = OldSpendinglimit.Currentspendlimit, NewSpendLimit = Convert.ToDecimal(spendLimitValue) });
                        db.SaveChanges();
                        using (POPlanServices client = new POPlanServices())
                        {
                            client.ForceRetrySubsription(new SRECustomerInfo { MSISDN = MSISDN, CardId = usercredit.CreditID });
                        }
                    }
                    return result;
                }
                else
                {
                    responseCode = -1;
                    return result;
                }
            }

        }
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
        /// <summary>
        /// To Make sure the money is enough to buy the plan
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public bool IsEligibleSpendinglimit(string MSISDN, int limit, int regId)
        {
            CustomerSubscriptionInfo currents = null;
            ResultCode resultCode;
            List<int> planList = new List<int>();
            List<Service> availableServices = null;
            decimal planPrice = 0;
            using (POPlanServices Client = new POPlanServices())
            {
                currents = Client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    if (Client.GetProductCategory(Client.GetProductCode(regId)) == POPlanServicesDataContract.eProductCategory.VVIP.ToString())
                    {
                        return true;
                    }
                    using (WSCEntities db = new WSCEntities())
                    {
                        List<int> plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Select(x => x.ID).ToList();
                        foreach (var item in plantypes)
                        {
                            foreach (var subscription in currents.CustomerServices.Where(p => p.ServiceStatus == eSubscriptionStatus.Active && !(p.IsBooster || p.IsBonus) && (int)p.ServiceType == item))
                            {
                                planList.Add(subscription.FutureServiceID);
                            }
                        }
                        if (planList != null)
                        {
                            planPrice = GetPackagesPricing(planList, regId);
                            if (planPrice == 0)
                            {
                                availableServices = Client.GetServices(new ServiceRequest { }, out resultCode);
                                foreach (Service item in availableServices)
                                {
                                    if (planList.Any(p => p == item.Id))
                                    {
                                        planPrice += item.Cost;
                                    }
                                }
                            }
                            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                            {
                                if (limit < planPrice)
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// Get Packages Pricing
        /// </summary>
        /// <param name="planId"></param>
        /// <returns></returns>
        public decimal GetPackagesPricing(List<int> planId, int regId)
        {
            using (POPlanServices client = new POPlanServices())
            {
                PlanPrice packagePrice;
                ResultCode Result;
                packagePrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = planId, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } },true, out Result);
                if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    return packagePrice.NetCost;
                }
                return 0;
            }
        }

        public bool ModifyCustomerStatus(string MSISDN)
        {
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

    }
}
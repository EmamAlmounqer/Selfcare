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
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
//using LP.WSC.Core.NotificationContract;
//using LP.WSC.Micro.Notification;

namespace LP.WSC.Micro.RechargeAccountBalance.API
{
    public class RechargeAccountBalance
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        private string defaultRecordforUnreigesterdUsers = System.Configuration.ConfigurationManager.AppSettings["defaultRecordforUnreigesterdUsers"] ?? "966000000000";
        private string FriendiFreeDataCS = System.Configuration.ConfigurationManager.AppSettings["FriendiFreeDataCS"] ?? "CS_FA_0_Data_Bonus_3DSecure_10MB";
        private string VirginFreeDataCS = System.Configuration.ConfigurationManager.AppSettings["VirginFreeDataCS"] ?? "CS_VM_0_Data_Bonus_3DSecure_10MB";
        private bool IsOman = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOman"]);
        private decimal MaxRechargeAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MaxRechargeAmount"]);
        private bool CallModifyCustomerStatus = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["CallModifyCustomerStatus"] ?? "false");
        /// <summary>
        /// One Time Recharge By Card In the wallet
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="amount"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool OneTimeRechargeByCard(string MSISDN, decimal amount, int regId, int PaymentMethodId, out int responseCode)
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
            //MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            string emailAddresss = ClientContext.Instance["Email"];
            string userIp = "10.10.10.10";
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            if (IsOman)
            {
                if (amount > MaxRechargeAmount)
                {
                    responseCode = 34;
                    result = false;
                    return result;
                }
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var threshold = db.Threshold.FirstOrDefault(x => x.IsActive == 1 && x.RegId == regId && x.TypeID == 1);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 30;
                        return false;
                    }

                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);

                    if (threshold != null && threshold.LastUpdate.Value.AddSeconds(5) >= DateTime.Now)
                    {
                        nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Automatic_Recharge_From_Card);
                    }

                    if (amount >= 0.1m)
                    {
                        if (amount >= _maximumAmountAllowedForOfflinePayment)
                        {
                            responseCode = 34;
                            result = false;
                            return result;
                        }
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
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
                                responseCode = 33;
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
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == 1*/);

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

                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


                        if (regId == RegIdForMSISDN.RegId)
                        {
                            //--------------------------------------------------------------------------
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
                            string brand = HttpClientContext.Get("Virgin-Brand");
                            if (brand.ToLower() == "friendi-web")
                            {
                                paymentRequest.Channel = brand.ToLower();
                            }
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;



                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //-------------------------------------------------------------------------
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
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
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

                                            NotificationEngine notification = new NotificationEngine();
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                            HttpClientContext.Add("OffilneTopUP", param);
                                            HttpClientContext.Add("ResponseCode", "8");

                                            // notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();


                                            result = true;
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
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
                            //--------------------------------------------------------------------------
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
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = CRMAccountNumber;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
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
                                            result = true;
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            NotificationEngine notification = new NotificationEngine();

                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber != null ? bookednumber.TagName : Booked_NumbersForAccessNumber != null ? Booked_NumbersForAccessNumber.TagName : "" });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                            HttpClientContext.Add("TopUPForSubAccount", "8");


                                            HttpClientContext.Add("OffilneTopUP", param);
                                            HttpClientContext.Add("ResponseCode", "8");

                                            //notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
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

                RegIdForCreditCardHolder = db.UserCreditCard.FirstOrDefault(x => x.CreditID == _threshold.CardId).RegID;
                Registration CreditCardHolderRegistratioDetails = db.Registration.FirstOrDefault(x => x.ID == RegIdForCreditCardHolder);

                var bookednumber = CreditCardHolderRegistratioDetails.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegIdForCreditCardHolder && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                //var BookedNumberForChild = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                var IfHaveAccess = CreditCardHolderRegistratioDetails.Access.FirstOrDefault(x => x.RegID == RegIdForCreditCardHolder && x.BookedNumberID == BookedNumberForChild.ID && x.AccessTypeID == 1);
                if (bookednumber == null && IfHaveAccess == null)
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
                        if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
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

                    var FatherBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegIdForCreditCardHolder && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true);

                    if (_threshold.TypeID == 1)
                    {
                        paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), CreditCardHolderRegistratioDetails.Email, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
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
                                var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                ModifyCustomerStatus(MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/* Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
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
                        string CRMAccountNumber;
                        if (bookednumber == null)
                        {
                            CRMAccountNumber = BookedNumberForChild.CRMAccountID;
                        }
                        else
                        {
                            CRMAccountNumber = bookednumber.Registration.AccountNumber;
                        }

                        paymentresponse = paymentgateway.PaymentOffline(_threshold.CardId ?? 0, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), CreditCardHolderRegistratioDetails.Email, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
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
                                responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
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
        public PaymentOneTimeResults OneTimeRechargeByCardOnline(string CVV, string MSISDN, decimal amount, int regId, bool skipPendingPaymentCheck, int PaymentMethodId, out int responseCode)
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
            if (IsOman)
            {
                if (amount > MaxRechargeAmount)
                {
                    responseCode = 34;
                    return paymentonetimeresults;
                }
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                    CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (Booked_NumbersForAccessNumber == null)
                    {
                        responseCode = 33;
                        return paymentonetimeresults;
                    }
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 30;
                        return paymentonetimeresults;
                    }
                    if (amount >= 0.1m)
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

                        decimal AmountWithVat = amount + (amount * VATAmount);
                        //------------------------Get The payment method by PaymentMethodId---------------------------
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1 && p.CreditID == PaymentMethodId);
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

                        //--------------------Extra check If the user Had IsDefultForTop and set it As False ---------------------------------------------
                        db.UserCreditCard.Where(p => p.RegID == regId && p.IsActive && p.PaymentType == 1).ToList().ForEach(x => { x.IsDefaultForTopUp = false; });
                        //--------------------------------Set IsDefultForTop for the Payment method -------------------------------------------------
                        userCreditCard.IsDefaultForTopUp = true;
                        //--------------------------------------------------------------------------------------------------------------------------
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
                            //--------------------------------------------------------------------------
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
                            //------------------------------------------------------------------------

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
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    // cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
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
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "AutoTopUp_Bonus", Value = "ONE-OFF" });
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
                                    responseCode = 33;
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
                            paymentRequest.CVV = CVV;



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
                                    responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, paymentresponse.OrderId/* Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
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
        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode, out decimal? balance)
        {
            bool result = false;
            AccountData accountDetails = null;
            responseCode = 1;
            string comment = string.Empty;
            balance = 0;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string ResponseCode;

                    NobillRechargeConfiguration nobillRechargeConfiguration = new NobillRechargeConfiguration();
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();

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
                            decimal AmountWithoutVAT = servicepayment.Amount / (1 + VATAmount) ?? 0;

                            if (!servicepayment.IsServiceDelivered)
                            {
                                ModifyCustomerStatus(servicepayment.MSISDN);
                                responseCode = CreditManagementAPIs.AccountAdjustment(servicepayment.MSISDN, Convert.ToDecimal(servicepayment.Amount), orderID/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {

                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = 1;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = true;
                                    //int Code = CreditManagementAPIs.GetAccountData(servicepayment.MSISDN, out accountDetails);
                                    //if (Code == CreditManagementAPIs.NobillSuccessCode)
                                    //{
                                    //    balance = Convert.ToDecimal(accountDetails.Balance);
                                    //}

                                    balance = GetBalance(servicepayment.MSISDN);
                                    if (servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                                    {
                                        HttpClientContext.Add("ResponseCode", "Qucik_Topup");
                                        HttpClientContext.Add("uniqueDeviceId", servicepayment.MSISDN.ToString());
                                        HttpClientContext.Add("Amount", servicepayment.Amount.ToString());
                                        HttpClientContext.Add("Balance", balance.ToString());
                                    }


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

                                List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "SonMSISDN", Value = MSISDN });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = servicepayment.MSISDN });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF-Web" });
                                HttpClientContext.Add("OnlineTopUPOneOff", param);
                                HttpClientContext.Add("ResponseCode", "Recharge");
                                ResponseCode = HttpClientContext.Get("ResponseCode");
                                HttpClientContext.Add("ResponseCode", "Recharge");

                                postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUPOneOff"));

                                Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/OnlineTopUPOneOff", postEventData, servicepayment.MSISDN, ResponseCode));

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

        public bool DebitConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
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
                            decimal AmountWithoutVAT = servicepayment.Amount / (1 + VATAmount) ?? 0;

                            if (!servicepayment.IsServiceDelivered)
                            {
                                ModifyCustomerStatus(servicepayment.MSISDN);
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

                                List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "SonMSISDN", Value = MSISDN });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = servicepayment.MSISDN });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF-Web" });
                                HttpClientContext.Add("OnlineTopUPOneOff", param);
                                HttpClientContext.Add("ResponseCode", "Recharge");
                                ResponseCode = HttpClientContext.Get("ResponseCode");
                                HttpClientContext.Add("ResponseCode", "Recharge");

                                postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUPOneOff"));

                                Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/OnlineTopUPOneOff", postEventData, servicepayment.MSISDN, ResponseCode));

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
                packagePrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = planId, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, true, out Result);
                if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    return packagePrice.NetCost;
                }
                return 0;
            }
        }

        public PaymentOneTimeResults OnlineOneOff(string alias, decimal amount, string MSISDN, out int responseCode)
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = string.Empty;//ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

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

            //if (!string.IsNullOrEmpty(emailAddresss))
            //{
            using (var db = new WSCEntities())
            {
                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookednumber == null || bookednumber.RegId == 0)
                {
                    bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                    emailAddresss = MSISDN + "@virginmobile.sa";
                }
                else
                {
                    emailAddresss = bookednumber.Email;
                }

                //var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                //var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId);

                //if (bookednumber == null && IfHaveAccess == null)
                //{
                //    responseCode = 30;
                //    return paymentonetimeresults;
                //}
                if (amount >= 0.1m)
                {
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
                    //------------------------Get The payment method by PaymentMethodId---------------------------
                    //UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1 && p.CreditID == PaymentMethodId);
                    //if (userCreditCard == null)
                    //{
                    //    responseCode = 25;
                    //    return paymentonetimeresults;
                    //}
                    //if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                    //{
                    //    responseCode = 26;
                    //    return paymentonetimeresults;
                    //}
                    //if (paymentsmanagement.CheckPendingPayments((int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge, regId, skipPendingPaymentCheck))
                    //{
                    //    responseCode = 31;
                    //    return paymentonetimeresults;
                    //}

                    //--------------------Extra check If the user Had IsDefultForTop and set it As False ---------------------------------------------
                    //db.UserCreditCard.Where(p => p.RegID == regId && p.IsActive && p.PaymentType == 1).ToList().ForEach(x => { x.IsDefaultForTopUp = false; });
                    //--------------------------------Set IsDefultForTop for the Payment method -------------------------------------------------
                    //userCreditCard.IsDefaultForTopUp = true;
                    //--------------------------------------------------------------------------------------------------------------------------
                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = MSISDN } };
                    var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = MSISDN } };
                    int? RegID = bookednumber.RegId;
                    //var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    //var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID);

                    //if (regId == RegIdForMSISDN.RegId)
                    //{
                    string uid = string.Empty;
                    Core.CRMIntegration.ActivationDetailsResponse crmresponse = Core.CRMIntegration.CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;
                    string brand = HttpClientContext.Get("Virgin-Brand");

                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CardAlias = alias;
                    paymentRequest.CVV = "";
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = uid;
                    paymentRequest.Channel = !string.IsNullOrEmpty(brand) && brand.ToLower() == "friendi" && ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID.ToLower();
                    paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = uid;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString();
                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                    //paymentresponse = paymentgateway.PaymentV2(alias, Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString(), emailAddresss, -1, "ECOMMERCE",string.Empty, string.Empty, MSISDN, string.Empty, userIp, string.Empty, lstpayment.ToArray(), uid, ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID, uid);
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
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = MSISDN,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = AmountWithVat,
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = bookednumber.RegId,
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
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                            //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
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
                                    HttpClientContext.Add("OnlineTopUPOneOff", param);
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

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(MSISDN, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(MSISDN, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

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
                //else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                //{
                //    var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                //    string CRMAccountNumber;
                //    if (bookednumber == null)
                //    {
                //        CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                //    }
                //    else
                //    {
                //        CRMAccountNumber = bookednumber.CRMAccountID;
                //    }

                //    paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);

                //    if (Convert.ToInt32(paymentresponse.Status) == -100)
                //    {
                //        responseCode = 27;
                //        return paymentonetimeresults;
                //    }
                //    else if (Convert.ToInt32(paymentresponse.Status) == 13)
                //    {
                //        responseCode = -7;
                //        return paymentonetimeresults;
                //    }
                //    else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                //    {
                //        responseCode = -8;
                //        return paymentonetimeresults;
                //    }
                //    var servicepayment = new ServicePayment
                //    {
                //        ServiceId = (int)DataContact.RechargeAccountBalance.Services.TopUpForSubAccount,
                //        MSISDN = MSISDN,
                //        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                //        Amount = AmountWithVat,
                //        ChannelId = ChannelID,
                //        CreationDate = DateTime.Now,
                //        RegId = regId,
                //        PAYID = paymentresponse.PAYID,
                //        OrderID = paymentresponse.OrderId,
                //        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                //    };
                //    db.ServicePayment.Add(servicepayment);
                //    db.SaveChanges();
                //    try
                //    {
                //        oneTimeRechargeByCardLog.ServicePaymentId = servicepayment.ID;
                //        db.SaveChanges();
                //        if (Convert.ToInt32(paymentresponse.Status) == 9)
                //        {
                //            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                //            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                //            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                //            comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                //            responseCode = CreditManagementAPIs.AccountAdjustment(MSISDN, AmountWithVat, Guid.NewGuid().ToString(), nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                //            if (responseCode == 0)
                //            {
                //                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                //                {
                //                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                //                    db.SaveChanges();
                //                    responseCode = 0;
                //                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                //                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                //                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                //                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "FatherMSISDN", Value = FatherMSISDN.BookedNumber });
                //                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = IfHaveAccess.TagName });
                //                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                //                    HttpClientContext.Add("OnlineTopUP", param);
                //                    HttpClientContext.Add("ResponseCode", "FAMILY_ALLOWANCE");
                //                    return paymentonetimeresults;
                //                }
                //            }
                //            else
                //            {
                //                responseCode = 29;
                //                return paymentonetimeresults;
                //            }

                //        }
                //        else if (Convert.ToInt32(paymentresponse.Status) == 20)
                //        {
                //            paymentonetimeresults = new PaymentOneTimeResults
                //            {
                //                HTML_ANSWER = paymentresponse.HtmlAnswer,
                //                OrderID = paymentresponse.OrderId,
                //                Status = "2"
                //            };
                //            responseCode = 1;
                //            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                //            db.SaveChanges();

                //            return paymentonetimeresults;
                //        }
                //        else
                //        {
                //            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                //            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                //            db.SaveChanges();
                //            responseCode = 6;
                //            return paymentonetimeresults;
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        LPLogger.Error(ex.Message);
                //        responseCode = -1;
                //        return paymentonetimeresults;
                //    }
                //}


                else
                {
                    responseCode = 17;
                    return paymentonetimeresults;
                }
            }
            //}
            //else
            //{
            //    responseCode = 16;
            //    return paymentonetimeresults;
            //}
            responseCode = 0;
            return paymentonetimeresults;
        }

        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode, out decimal? rechargeAmount, out decimal? rechargeAmountWithVAT, out decimal? balance)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            AccountData accountDetails = null;
            rechargeAmount = 0;
            rechargeAmountWithVAT = 0;
            balance = 0;
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        // RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                            ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode, out balance);

                        //if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment)
                        //{
                        servicepayment.IsConfirmed = true;
                        servicepayment.IsServiceDelivered = true;
                        List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                        foreach (var recharge in recharges)
                        {
                            recharge.Status = 3;
                            rechargeAmount = recharge.Amount;
                        }
                        //}
                    }
                    balance = GetBalance(servicepayment.MSISDN);
                    rechargeAmountWithVAT = servicepayment.Amount;
                }

                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {
                    //if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                    //{
                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                        responseCode = -10;
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        responseCode = -8;
                    else
                        responseCode = -2;
                    return false;
                }

            }
        }

        public RechargeUsingDebitCardWebResponse RechargeUsingDebitCardWeb(string MSISDN, float PaymentAmount, int regId, out int responseCode)
        {
            RechargeUsingDebitCardWebResponse paymentonetimeresults = new RechargeUsingDebitCardWebResponse();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            LP.WSC.Core.wsPaymentGateWay.PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (IsOman)
            {

                if (Convert.ToDecimal(PaymentAmount) > MaxRechargeAmount)
                {
                    responseCode = 34;
                    return paymentonetimeresults;
                }
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Debit_OneTime_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                    if (bookednumber == null)
                    {
                        responseCode = 30;
                        return paymentonetimeresults;
                    }
                    if (PaymentAmount > 0)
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
                            if (Convert.ToDecimal(accountDetails.Balance) + Convert.ToDecimal(PaymentAmount) > MaximumAllowedWalletAmount)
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
                            Amount = Convert.ToInt16(PaymentAmount),
                            MSISDN = MSISDN,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = Convert.ToDecimal(PaymentAmount) + (Convert.ToDecimal(PaymentAmount) * VATAmount);
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };

                        //--------------------------------------------------------------------------
                        paymentresponse = paymentgateway.PayByDebitCardOnLine(Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), string.Empty, string.Empty, emailAddresss, MSISDN, string.Empty, userIp, lstpayment.ToArray());
                        //------------------------------------------------------------------------

                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {

                            responseCode = 27;

                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = -7;


                            db.SaveChanges();
                            return paymentonetimeresults;
                        }
                        else if (paymentresponse.NCERROR != "" && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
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
                            if (Convert.ToInt32(paymentresponse.Status) == 20)
                            {
                                paymentonetimeresults = new RechargeUsingDebitCardWebResponse
                                {
                                    HTML = paymentresponse.HtmlAnswer,
                                    OrderID = paymentresponse.OrderId,
                                    Status = "2"
                                };
                                responseCode = 0;
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                db.SaveChanges();


                                return paymentonetimeresults;
                            }
                            else
                            {
                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                HttpClientContext.Add("ResponseCode", "PaymentError");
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

        public bool ConfirmRechargeUsingDebitCardWeb(string MSISDN, string OrderID, string Status, out int responseCode)
        {
            bool Results = false;
            int responceCode = -1;
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            AccountData accountDetails = null;
            //PaymentClientResponse result = paymentGateWayAPIs.ProcessDebitCardPaymentResponse(OrderID, Status);

            LP.WSC.Core.wsPaymentGateWay.PaymentTransaction result = paymentGateWayAPIs.GetPaymentTransactionByOrderID(OrderID);
            if (result != null && result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == OrderID);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                            Results = DebitConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, OrderID, ePaymentStatus.COMPLETED, out responseCode);

                        if (Results)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            db.SaveChanges();
                        }

                    }



                }

                responseCode = 0;

                return true;
            }
            else
            {


                if (result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.WaitingPINVerification)
                {
                    responseCode = -5;
                    return false;
                }
                else if (result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.AuthorizeDeletionWaiting || result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.AuthorisedAndCancelled || result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.AuthorDeletionRefused)
                {
                    responseCode = -4;

                    return false;
                }
                else if (result.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentDeclined)
                {
                    responseCode = -3;
                    HttpClientContext.Add("ResponseCode", "PaymentDeclined");
                    return false;
                }

                else if (Convert.ToInt32(Status) == (int)ePaymentResponse.InsufficientFunds)
                {
                    responseCode = -10;
                    HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                    return false;
                }
                else if (Convert.ToInt32(Status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                {
                    responseCode = -8;
                    HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                    return false;
                }
                else
                {
                    responseCode = -2;
                    HttpClientContext.Add("ResponseCode", "PaymentError");
                    return false;
                }

            }
        }


        public OnlineOneOffApplePayResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, string MSISDN, out int responseCode)
        {
            OnlineOneOffApplePayResponse paymentonetimeresults = new OnlineOneOffApplePayResponse();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = string.Empty;//ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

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


            using (var db = new WSCEntities())
            {
                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.BookingStatus == 1);
                if (bookednumber == null || bookednumber.RegId == 0)
                {
                    bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                    emailAddresss = MSISDN + "@virginmobile.sa";
                }
                else
                {
                    emailAddresss = bookednumber.Email;
                }


                if (amount > 0)
                {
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

                    //--------------------------------------------------------------------------------------------------------------------------
                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = MSISDN } };
                    var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = MSISDN } };
                    int? RegID = bookednumber.RegId;

                    string uid = string.Empty;
                    Core.CRMIntegration.ActivationDetailsResponse crmresponse = Core.CRMIntegration.CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;

                    // paymentresponse = paymentgateway.PaymentV2(alias, Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString(), emailAddresss, -1, "ECOMMERCE", string.Empty, string.Empty, MSISDN, string.Empty, userIp, string.Empty, lstpayment.ToArray(), uid, ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID, uid);

                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.Apple_Header = new AppleHeader();
                    paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
                    paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                    paymentRequest.Apple_Data = apple_data;
                    paymentRequest.Apple_Signature = apple_signature;
                    paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                    paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                    paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                    paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                    paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                    paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = uid;
                    paymentRequest.Channel = ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString();
                    paymentRequest.IsOnlinePayment = false;
                    paymentRequest.Benefited_UID = uid;


                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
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
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = MSISDN,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = AmountWithVat,
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = bookednumber.RegId,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                    db.SaveChanges();

                }

                else
                {
                    responseCode = 17;
                    return paymentonetimeresults;
                }
            }

            responseCode = 0;
            return paymentonetimeresults;
        }

        public PaymentOneTimeResults PaySelfcare(string MSISDN, decimal Amount, string Alias, string CustomerName, string CVV, bool skipPendingPaymentCheck, bool SaveCard, int regId, out int responseCode)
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
            if (IsOman)
            {

                if (Amount > MaxRechargeAmount)
                {
                    responseCode = 34;
                    return paymentonetimeresults;
                }
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                    if (!string.IsNullOrEmpty(CVV))
                    {
                        CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    }
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (Booked_NumbersForAccessNumber == null)
                    {
                        responseCode = 33;
                        return paymentonetimeresults;
                    }
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 30;
                        return paymentonetimeresults;
                    }
                    if (Amount > 0)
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
                            if (Convert.ToDecimal(accountDetails.Balance) + Amount > MaximumAllowedWalletAmount)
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
                            Amount = Convert.ToInt16(Amount),
                            MSISDN = MSISDN,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = Amount + (Amount * VATAmount);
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

                            // New Implementation //

                            if (SaveCard)
                            {
                                RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }

                            else
                            {
                                PaymentRequest paymentRequest = new PaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }
                            //--------------------------------------------------------------------------

                            //------------------------------------------------------------------------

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

                            int serviceId = (int)DataContact.RechargeAccountBalance.Services.OneTimeRecharge;
                            if (SaveCard)
                            {
                                serviceId = (int)Core.Utilites.Services.VerifyCCWithRecharge;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = serviceId,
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
                                if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                                {

                                    // call Confirm Payment 

                                    IRestResponse Response = null;
                                    RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBasePaymentManagementURL"]);
                                    RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmOnlinePaymentTransactionApiURL"], Method.POST);

                                    ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                    ConfirmRequest.AddHeader("Channelid", ChannelID);
                                    ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                    ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                    ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                    ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                    ConfirmRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                    ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                                    ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);



                                    Response = ConfirmClient.Execute(ConfirmRequest);
                                    var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmOnlinePaymentTransactionResult>(Response.Content);

                                    if (ConfirmResponse.Response.Code == 0)
                                    {
                                        responseCode = 0;

                                        //Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                                        return paymentonetimeresults;
                                    }
                                    else
                                    {

                                        paymentonetimeresults.Response.Code = ConfirmResponse.Response.Code;
                                        paymentonetimeresults.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                                        paymentonetimeresults.Response.IsSuccess = false;
                                        responseCode = 0;
                                        return paymentonetimeresults;
                                    }
                                }
                                else if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    // cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    //comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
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
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = Amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "AutoTopUp_Bonus", Value = "ONE-OFF" });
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



                            if (SaveCard)
                            {
                                RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + MSISDN + "_" + "OnlineRecharge";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";

                                paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + MSISDN + "_" + "OnlineRecharge", lstpayment.ToArray(), UserRegistration.AccountNumber, ChannelID);
                            }
                            else
                            {


                                PaymentRequest paymentRequest = new PaymentRequest();
                                paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString();
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = CRMAccountNumber;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.CVV = CVV;



                                paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            }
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
                                    ////var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    //DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    //comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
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
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = Amount.ToString() });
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

        public PaymentOneTimeResults KnetOnlineOneOff(decimal amount, string MSISDN, out int responseCode)
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = string.Empty;//ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            string brand = HttpClientContext.Get("Virgin-Brand");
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


            using (var db = new WSCEntities())
            {

                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.BookingStatus == 1);
                if (bookednumber == null || bookednumber.RegId == 0)
                {
                    bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                    emailAddresss = MSISDN + "@virginmobile.sa";
                }
                else
                {
                    emailAddresss = bookednumber.Email;
                }

                var oRegistration = db.Registration.FirstOrDefault(x => x.Email == emailAddresss);

                if (amount >= 0.1m)
                {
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

                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = MSISDN } };
                    int? RegID = bookednumber.RegId;


                    string uid = string.Empty;
                    Core.CRMIntegration.ActivationDetailsResponse crmresponse = Core.CRMIntegration.CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;
                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CardAlias = "";
                    paymentRequest.CVV = "";
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = uid;
                    paymentRequest.Channel = !string.IsNullOrEmpty(brand) && brand.ToLower() == "friendi" && ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID.ToLower();
                    paymentRequest.PaymentMethodID = eMethodID.KNet;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = uid;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.KNetTap;
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString();
                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);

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
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = MSISDN,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = AmountWithVat,
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = bookednumber.RegId,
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
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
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
                                    HttpClientContext.Add("OnlineTopUPOneOff", param);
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

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(MSISDN, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(MSISDN, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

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
            responseCode = 0;
            return paymentonetimeresults;
        }


        public decimal GetBalance(string MSISDN)
        {
            string AggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["AggWalletCounter"];
            string BounceCounter = System.Configuration.ConfigurationManager.AppSettings["BounceCounter"];
            int aggCounterID = int.Parse(AggWalletCounter);

            decimal RemainingBalance;
            decimal BounsWallet;
            decimal RemainingBalanceValue = 0;
            Counter[] counterStrike = null;
            int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(MSISDN, out counterStrike);
            if (getAccountCountersResult == 0)
            {
                var aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());
                var BonusWalletCounter = counterStrike.FirstOrDefault(x => x.ID == BounceCounter.ToString());

                if (aggWalletCounter != null)
                {
                    if (BonusWalletCounter != null && Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsAllowedBonas"]))
                    {
                        RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue);
                        BounsWallet = Convert.ToDecimal(BonusWalletCounter.CounterValue);
                        RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue);
                    }
                    else
                    {
                        RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue);
                        RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue);
                        BounsWallet = 0;
                    }
                }
            }
            return RemainingBalanceValue;
        }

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

    }
}
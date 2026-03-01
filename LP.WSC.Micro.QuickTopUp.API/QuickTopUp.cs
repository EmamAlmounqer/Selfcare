using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.QuickTopUp;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace LP.WSC.Micro.QuickTopUp.API
{
    public class QuickTopUp
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        private string defaultRecordforUnreigesterdUsers = System.Configuration.ConfigurationManager.AppSettings["defaultRecordforUnreigesterdUsers"] ?? "966000000000";
        private string FriendiFreeDataCS = System.Configuration.ConfigurationManager.AppSettings["FriendiFreeDataCS"] ?? "CS_FA_0_Data_Bonus_3DSecure_10MB";
        private string VirginFreeDataCS = System.Configuration.ConfigurationManager.AppSettings["VirginFreeDataCS"] ?? "CS_VM_0_Data_Bonus_3DSecure_10MB";
        private bool IsOman = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOman"]??"false");
        private bool CallModifyStatus = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["CallModifyStatus"] ??"false");
        private decimal MaxRechargeAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MaxRechargeAmount"]);
        private string AggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["AggWalletCounter"];
        private string FRiENDiAggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["FRiENDiAggWalletCounter"];
        public PaymentOneTimeResults OnlineOneOff(string alias, LRechargeData RechargeData, out int responseCode)
        {
            int reCodee = 0;
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;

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
            var lstpayment = new List<PaymentItem>();
            foreach (var data in RechargeData.RechargesData)
            {
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(data.Number, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                    {
                        responseCode = 28;
                        reCodee = 28;
                        return paymentonetimeresults;
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + data.Number + ",responseCode=" + NumberDetails);
                    responseCode = 29;
                    reCodee = 29;
                    return paymentonetimeresults;
                }


                using (var db = new WSCEntities())
                {

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == data.Number && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (bookednumber == null || bookednumber.RegId == 0)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                        emailAddresss = data.Number + "@virginmobile.sa";
                    }
                    else
                    {
                        emailAddresss = bookednumber.Email;
                    }


                    if (data.Amount >= 0.1m)
                    {
                        int Code = CreditManagementAPIs.GetAccountData(data.Number, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + data.Amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + data.Number + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = data.Amount,
                            MSISDN = data.Number,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = data.Amount + (data.Amount * VATAmount);

                        PaymentItem _PaymentItem = new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = data.Number };
                        lstpayment.Add(_PaymentItem);

                        int? RegID = bookednumber.RegId;

                    }
                    else
                    {
                        responseCode = 17;
                        return paymentonetimeresults;
                    }
                }
            }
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
            if (brand.ToLower() == "friendi-web")
            {
                paymentRequest.Channel = brand.ToLower();
            }
            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
            paymentRequest.IsOnlinePayment = true;
            paymentRequest.Benefited_UID = uid;
            paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
            paymentRequest.PaymentTransActionId = -1;
            paymentRequest.Items = lstpayment.ToArray();
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString();
            paymentresponse = paymentgateway.Pay(paymentRequest, null);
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

            using (var db = new WSCEntities())
            {
                foreach (var _data in RechargeData.RechargesData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount + (_data.Amount * VATAmount),
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();
                try
                {

                    NotificationEngine notification = new NotificationEngine();
                    foreach (var _data in RechargeData.RechargesData)
                    {
                        var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MSISDN == _data.Number && x.PaymentTransactionId == paymentresponse.PaymentTransactionsId && x.ServiceId == (int)Core.Utilites.Services.QuickRecharge && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.Initiated);
                        OneTimeRechargeByCardLog oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.Amount == _data.Amount && x.MSISDN == _data.Number);
                        oneTimeRechargeByCardLog.ServicePaymentId = servicePayment.ID;
                        db.SaveChanges();
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;

                            ModifyCustomerStatus(_data.Number);
                            LP.WSC.Core.Logs.Logs.Information($"{_data.Number}, {_data.Amount},{paymentresponse.OrderId}_{servicePayment.ID}", "QuickTopUpConfirmAccountAdjustment");
                            responseCode = CreditManagementAPIs.AccountAdjustment(_data.Number, _data.Amount + (_data.Amount * VATAmount), paymentresponse.OrderId + "_" + servicePayment.ID/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, _data.Number, (int)ServiceStatus.Success))
                                {
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    db.SaveChanges();
                                    responseCode = 0;
                                    reCodee = 0;
                                    List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = _data.Amount.ToString() });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = _data.Number });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TagName", Value = "" });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                    notification.CallNotification("AccountBalance/OnlineTopUPOneOff", _data.Number, new PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();


                                    //return paymentonetimeresults;
                                }
                            }
                            else
                            {
                                responseCode = 29;
                                reCodee = 29;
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
                            reCodee = 1;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(_data.Number, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(_data.Number, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            //return paymentonetimeresults;
                        }
                        else
                        {
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            reCodee = 6;
                            return paymentonetimeresults;
                        }
                    }
                    responseCode = reCodee;
                    return paymentonetimeresults;

                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex.Message);
                    responseCode = -1;
                    return paymentonetimeresults;
                }
            }

            responseCode = 0;
            return paymentonetimeresults;
        }

        public bool UpdateserviceAndConfirmDelivery(int paymentTransactionId, WSCEntities db, string MSISDN, int paymentOnlineStatus)
        {
            bool result = false;
            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == paymentTransactionId && pt.MSISDN == MSISDN);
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

        public PaymentOneTimeResults KnetOnlineOneOff(LRechargeData RechargeData, out int responseCode)
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            NotificationEngine notification = new NotificationEngine();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            int reCode = 0;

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
            var lstpayment = new List<PaymentItem>();
            foreach (var data in RechargeData.RechargesData)
            {
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(data.Number, out subscribtionDetails);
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
                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + data.Number + ",responseCode=" + NumberDetails);
                    responseCode = 29;
                    return paymentonetimeresults;
                }


                using (var db = new WSCEntities())
                {

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == data.Number && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (bookednumber == null || bookednumber.RegId == 0)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                        emailAddresss = data.Number + "@virginmobile.sa";
                    }
                    else
                    {
                        emailAddresss = bookednumber.Email;
                    }


                    if (data.Amount >= 0.1m)
                    {
                        int Code = CreditManagementAPIs.GetAccountData(data.Number, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + data.Amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + data.Number + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = data.Amount,
                            MSISDN = data.Number,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = data.Amount + (data.Amount * VATAmount);

                        PaymentItem _PaymentItem = new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = data.Number };
                        lstpayment.Add(_PaymentItem);

                        int? RegID = bookednumber.RegId;

                    }
                    else
                    {
                        responseCode = 17;
                        return paymentonetimeresults;
                    }
                }
            }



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
            paymentresponse = paymentgateway.Pay(paymentRequest, null);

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
            using (var db = new WSCEntities())
            {
                foreach (var _data in RechargeData.RechargesData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount + (_data.Amount * VATAmount),
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();
                try
                {
                    string ResponseCode;
                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();
                    foreach (var _data in RechargeData.RechargesData)
                    {
                        var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(x => x.MSISDN == _data.Number && x.PaymentTransactionId== paymentresponse.PaymentTransactionsId);
                        OneTimeRechargeByCardLog oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.Amount == _data.Amount && x.MSISDN == _data.Number);
                        oneTimeRechargeByCardLog.ServicePaymentId = servicePayment.ID;
                        db.SaveChanges();
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
                            ModifyCustomerStatus(_data.Number);
                            responseCode = CreditManagementAPIs.AccountAdjustment(_data.Number, _data.Amount + (_data.Amount * VATAmount), paymentresponse.OrderId + "_" + servicePayment.ID, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, _data.Number, (int)ServiceStatus.Success))
                                {
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    db.SaveChanges();
                                    responseCode = 0;
                                    reCode = 0;
                                    List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = _data.Amount.ToString() });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = _data.Number });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TagName", Value = "" });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                    notification.CallNotification("AccountBalance/OnlineTopUPOneOff", _data.Number, new PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();


                                    //return paymentonetimeresults;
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
                            reCode = 1;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(_data.Number, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(_data.Number, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            //return paymentonetimeresults;
                        }
                        else
                        {
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            reCode = 6;
                            return paymentonetimeresults;
                        }
                    }
                    responseCode = reCode;
                    return paymentonetimeresults;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex.Message);
                    responseCode = -1;
                    return paymentonetimeresults;
                }
            }
            responseCode = 0;
            return paymentonetimeresults;
        }

        public OnlineOneOffConfirmationResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, LRechargeData RechargeData, out int responseCode, out List<BalanceData> _BalanceData)
        {
            OnlineOneOffConfirmationResponse paymentonetimeresults = new OnlineOneOffConfirmationResponse();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            int reCode = 0;
            List<BalanceData> oBalanceData = new List<BalanceData>();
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
            var lstpayment = new List<PaymentItem>();
            foreach (var data in RechargeData.RechargesData)
            {
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(data.Number, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                    {
                        responseCode = 28;
                        _BalanceData = new List<BalanceData>();
                        return paymentonetimeresults;
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + data.Number + ",responseCode=" + NumberDetails);
                    responseCode = 29;
                    _BalanceData = new List<BalanceData>();
                    return paymentonetimeresults;
                }


                using (var db = new WSCEntities())
                {
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == data.Number && x.BookingStatus == 1);
                    if (bookednumber == null || bookednumber.RegId == 0)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                        emailAddresss = data.Number + "@virginmobile.sa";
                    }
                    else
                    {
                        emailAddresss = bookednumber.Email;
                    }


                    if (data.Amount > 0)
                    {
                        int Code = CreditManagementAPIs.GetAccountData(data.Number, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + data.Amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                _BalanceData = new List<BalanceData>();
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + data.Number + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = data.Amount,
                            MSISDN = data.Number,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = data.Amount + (data.Amount * VATAmount);

                        //--------------------------------------------------------------------------------------------------------------------------

                        PaymentItem _PaymentItem = new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = data.Number };
                        lstpayment.Add(_PaymentItem);
                    }
                    else
                    {
                        responseCode = 17;
                        _BalanceData = new List<BalanceData>();
                        return paymentonetimeresults;
                    }
                }
            }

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


            paymentresponse = paymentgateway.Pay(paymentRequest, null);
            try
            {
                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                {
                    responseCode = 27;
                    _BalanceData = new List<BalanceData>();
                    return paymentonetimeresults;
                }
                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 13)
                {
                    responseCode = -7;
                    _BalanceData = new List<BalanceData>();
                    return paymentonetimeresults;
                }
                else if (paymentresponse.NCERROR != null && paymentresponse.NCERROR.All(char.IsDigit) && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                {
                    responseCode = -8;
                    _BalanceData = new List<BalanceData>();
                    return paymentonetimeresults;
                }
            }
            catch (Exception ex)
            {

            }

            using (var db = new WSCEntities())
            {
                foreach (var _data in RechargeData.RechargesData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount + (_data.Amount * VATAmount),
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();

                ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode, out oBalanceData);

            }

            responseCode = 0;
            _BalanceData = oBalanceData;
            return paymentonetimeresults;

        }

        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode, out List<BalanceData> _BalanceData)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            AccountData accountDetails = null;
            _BalanceData = new List<BalanceData>();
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
                            ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode, out _BalanceData);

                        //if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment)
                        //{
                        //servicepayment.IsConfirmed = true;
                        //servicepayment.IsServiceDelivered = true;
                        //List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                        //foreach (var recharge in recharges)
                        //{
                        //    recharge.Status = 3;
                        //    rechargeAmount = recharge.Amount;
                        //}
                        //}

                    }
                    //balance = GetBalance(servicepayment.MSISDN);
                    //rechargeAmountWithVAT = servicepayment.Amount;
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


        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode, out List<BalanceData> BalanceData)
        {
            bool result = false;
            AccountData accountDetails = null;
            responseCode = 1;
            string comment = string.Empty;
            BalanceData = new List<BalanceData>();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            NotificationEngine notification = new NotificationEngine();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string ResponseCode;

                    NobillRechargeConfiguration nobillRechargeConfiguration = new NobillRechargeConfiguration();
                    List<ServicePayment> servicepayment = db.ServicePayment.Where(x => x.OrderID == orderID && x.PaymentTransactionId == paymentTransactionId).ToList();

                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();
                    foreach (ServicePayment payment in servicepayment)
                    {
                        BalanceData balanceData = new BalanceData();
                        OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == payment.ID);
                        if (payment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                        {
                            nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        }
                        else
                        {
                            nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.OneTime_Refill);
                        }
                        if (status == ePaymentStatus.COMPLETED)
                        {
                            decimal AmountWithoutVAT = payment.Amount / (1 + VATAmount) ?? 0;

                            if (!payment.IsServiceDelivered)
                            {
                                
                                ModifyCustomerStatus(payment.MSISDN);
                                LP.WSC.Core.Logs.Logs.Information($"{payment.MSISDN}, {payment.Amount},{orderID}_{payment.ID}", "QuickTopUpConfirmAccountAdjustment");
                                responseCode = CreditManagementAPIs.AccountAdjustment(payment.MSISDN, Convert.ToDecimal(payment.Amount),/* orderID/**/orderID + "_" + payment.ID, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {

                                    payment.UpdateStatusDate = DateTime.Now;
                                    payment.Status = 1;
                                    payment.IsConfirmed = true;
                                    payment.IsServiceDelivered = true;
                                    try
                                    {
                                        if (onetimerechargebycardlog != null)
                                            onetimerechargebycardlog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    }
                                    catch
                                    {

                                    }

                                    db.SaveChanges();
                                    balanceData.balance = GetBalance(payment.MSISDN);
                                    balanceData.number = payment.MSISDN;
                                    balanceData.rechargeAmount = AmountWithoutVAT;
                                    balanceData.rechargeAmountWithVAT = payment.Amount ?? 0; ;

                                    BalanceData.Add(balanceData);
                                    if (payment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                                    {
                                        //HttpClientContext.Add("ResponseCode", "Qucik_Topup");
                                        //HttpClientContext.Add("uniqueDeviceId", payment.MSISDN.ToString());
                                        //HttpClientContext.Add("Amount", payment.Amount.ToString());
                                        //HttpClientContext.Add("Balance", balanceData.balance.ToString());
                                        string language = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

                                        List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                        param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "language", Value = language });
                                        param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                        param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "uniqueDeviceId", Value = payment.MSISDN.ToString() });
                                        param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Balance", Value = balanceData.balance.ToString() });
                                        notification.CallNotification("AccountBalance/OnlineTopUPOneOff", payment.MSISDN, new PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                    }

                                }

                                else
                                {
                                    payment.UpdateStatusDate = DateTime.Now;
                                    payment.Status = (int)status;
                                    payment.IsConfirmed = true;
                                    payment.IsServiceDelivered = false;
                                    db.SaveChanges();
                                    responseCode = -1;
                                    //UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.FailedPermanently);
                                    //return false;
                                }
                            }
                            else
                            {

                                List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = AmountWithoutVAT.ToString() });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "SonMSISDN", Value = MSISDN });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = payment.MSISDN });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF-Web" });
                                HttpClientContext.Add("OnlineTopUPOneOff", param);
                                HttpClientContext.Add("ResponseCode", "Recharge");
                                ResponseCode = HttpClientContext.Get("ResponseCode");
                                HttpClientContext.Add("ResponseCode", "Recharge");

                                postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUPOneOff"));

                                Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/OnlineTopUPOneOff", postEventData, payment.MSISDN, ResponseCode));

                                responseCode = 0;
                                //return true;
                            }
                        }
                        else if (status == ePaymentStatus.DECLINED)
                        {

                            var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == payment.ID);
                            if (oneTimeRechargeByCardLog != null)
                            {
                                oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                                db.SaveChanges();
                            }
                            responseCode = 5;
                            //return true;
                        }
                        else
                        {
                            responseCode = 5;
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public decimal GetBalance(string MSISDN)
        {
            string brand = HttpClientContext.Get("Virgin-Brand");

            int FRiENDiaggCounterID = int.Parse(FRiENDiAggWalletCounter);
            int aggCounterID = int.Parse(AggWalletCounter);

            string BounceCounter = System.Configuration.ConfigurationManager.AppSettings["BounceCounter"];
            decimal RemainingBalance;
            decimal BounsWallet;
            decimal RemainingBalanceValue = 0;
            Counter[] counterStrike = null;
            int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(MSISDN, out counterStrike);
            if (getAccountCountersResult == 0)
            {
                Counter aggWalletCounter;
                if (brand != null && brand.ToLower() == "friendi")
                    aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == FRiENDiaggCounterID.ToString());
                else
                    aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());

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
                else
                {
                    int responseCode = 0;
                    AccountData accountDetails = null;
                    responseCode = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                    if (responseCode == CreditManagementAPIs.NobillSuccessCode)
                    {
                        RemainingBalance = Convert.ToDecimal(accountDetails.Balance);
                        RemainingBalanceValue = Convert.ToDecimal(accountDetails.Balance);
                        BounsWallet = 0;
                    }
                }
            }
            return RemainingBalanceValue;
        }
        public booleanResult ModifySubscription(string MSISDN, string PropertyName, string PropertyValue)
        {
            booleanResult Response = new booleanResult();
            try
            {

                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    if (MSISDN != null && !string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        SubscribtionData subscribtionDetails = null;
                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NobillResult == 0)
                        {
                            if (subscribtionDetails.status == NobillCommunicator.VMNobillAPIs.status.activeForzen)
                            {

                                int result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.status, SubscibtionPropertyValue.Cooling);
                                if (result == 0)
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                    return Response;
                                }
                            }
                        }
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                return Response;
            }
        }
        public PaymentOneTimeResults DebitOnlineOneOff(LRechargeData RechargeData, out int responseCode)
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            NotificationEngine notification = new NotificationEngine();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";

            AccountData accountDetails = null;
            int reCode = 0;

            string emailAddresss = string.Empty;//ClientContext.Instance["Email"];
            string MSISDN = string.Empty;//ClientContext.Instance["Email"];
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
            var lstpayment = new List<PaymentItem>();
            foreach (var data in RechargeData.RechargesData)
            {
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(data.Number, out subscribtionDetails);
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
                    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + data.Number + ",responseCode=" + NumberDetails);
                    responseCode = 29;
                    return paymentonetimeresults;
                }


                using (var db = new WSCEntities())
                {

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == data.Number && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (bookednumber == null || bookednumber.RegId == 0)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                        emailAddresss = data.Number + "@virginmobile.sa";
                        MSISDN = data.Number;
                    }
                    else
                    {
                        emailAddresss = bookednumber.Email;
                        MSISDN = data.Number;
                    }


                    if (data.Amount >= 0.1m)
                    {
                        int Code = CreditManagementAPIs.GetAccountData(data.Number, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + data.Amount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + data.Number + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = data.Amount,
                            MSISDN = data.Number,
                            Status = (int)RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = data.Amount + (data.Amount * VATAmount);

                        PaymentItem _PaymentItem = new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE, ExtraDetails = data.Number };
                        lstpayment.Add(_PaymentItem);

                        int? RegID = bookednumber.RegId;

                    }
                    else
                    {
                        responseCode = 17;
                        return paymentonetimeresults;
                    }
                }
            }

            paymentresponse = paymentgateway.PayByDebitCardOnLine(Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString(), string.Empty, string.Empty, emailAddresss, MSISDN, string.Empty, userIp, lstpayment.ToArray());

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
            using (var db = new WSCEntities())
            {
                foreach (var _data in RechargeData.RechargesData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.QuickRecharge,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount + (_data.Amount * VATAmount),
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();
                try
                {
                    string ResponseCode;
                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();
                    foreach (var _data in RechargeData.RechargesData)
                    {
                        var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(x => x.MSISDN == _data.Number && x.PaymentTransactionId==paymentresponse.PaymentTransactionsId);
                        OneTimeRechargeByCardLog oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.Amount == _data.Amount && x.MSISDN == _data.Number);
                        oneTimeRechargeByCardLog.ServicePaymentId = servicePayment.ID;
                        db.SaveChanges();
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
                            responseCode = CreditManagementAPIs.AccountAdjustment(_data.Number, _data.Amount + (_data.Amount * VATAmount), paymentresponse.OrderId+"_"+ servicePayment.ID, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, _data.Number, (int)ServiceStatus.Success))
                                {
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    db.SaveChanges();
                                    responseCode = 0;
                                    reCode = 0;
                                    List<LP.WSC.Core.Utilites.EventParam> param = new List<LP.WSC.Core.Utilites.EventParam>();
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "Amount", Value = _data.Amount.ToString() });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = _data.Number });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TagName", Value = "" });
                                    param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF" });
                                    notification.CallNotification("AccountBalance/OnlineTopUPOneOff", _data.Number, new PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();


                                    //return paymentonetimeresults;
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
                            reCode = 1;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(_data.Number, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(_data.Number, FriendiFreeDataCS);

                            // add delay to be sure that the service is added
                            System.Threading.Thread.Sleep(2000);

                            //return paymentonetimeresults;
                        }
                        else
                        {
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            reCode = 6;
                            return paymentonetimeresults;
                        }
                    }
                    responseCode = reCode;
                    return paymentonetimeresults;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex.Message);
                    responseCode = -1;
                    return paymentonetimeresults;
                }
            }
            responseCode = 0;
            return paymentonetimeresults;
        }



        public bool ModifyCustomerStatus(string MSISDN)
        {
            if (!CallModifyStatus)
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

        public bool ConfirmRechargeUsingDebitCardWeb(string OrderID, string Status, out int responseCode)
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
                    List<ServicePayment> servicepayment = db.ServicePayment.Where(x => x.OrderID == orderID && x.PaymentTransactionId == paymentTransactionId).ToList();

                    Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();

                    foreach (ServicePayment payment in servicepayment)
                    {
                        OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == payment.ID);

                        if (status == ePaymentStatus.COMPLETED)
                        {

                            decimal AmountWithoutVAT = payment.Amount / (1 + VATAmount) ?? 0;

                            if (!payment.IsServiceDelivered)
                            {
                                responseCode = CreditManagementAPIs.AccountAdjustment(payment.MSISDN, Convert.ToDecimal(payment.Amount), orderID + "_" + payment.ID, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                if (responseCode == 0 || responseCode == 15)
                                {

                                    payment.UpdateStatusDate = DateTime.Now;
                                    payment.Status = 1;
                                    payment.IsConfirmed = true;
                                    payment.IsServiceDelivered = true;




                                    onetimerechargebycardlog.Status = (int)RechargServiceStatus.Confirmcharged;

                                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == payment.RegId && x.BookedNumber == payment.MSISDN);

                                    db.SaveChanges();



                                    return true;
                                }

                                else
                                {
                                    payment.UpdateStatusDate = DateTime.Now;
                                    payment.Status = (int)status;
                                    payment.IsConfirmed = true;
                                    payment.IsServiceDelivered = false;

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
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "MSISDN", Value = payment.MSISDN });
                                // param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                param.Add(new LP.WSC.Core.Utilites.EventParam { Name = "TopUpType", Value = "ONE-OFF-Web" });
                                HttpClientContext.Add("OnlineTopUPOneOff", param);
                                HttpClientContext.Add("ResponseCode", "Recharge");
                                ResponseCode = HttpClientContext.Get("ResponseCode");
                                HttpClientContext.Add("ResponseCode", "Recharge");

                                postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<Core.Utilites.EventParam>>("OnlineTopUPOneOff"));

                                Task.Run(async () => await CommonUtilites.CallNotification("AccountBalance/OnlineTopUPOneOff", postEventData, payment.MSISDN, ResponseCode));

                                responseCode = 0;
                                return true;
                            }



                        }
                        else if (status == ePaymentStatus.DECLINED)
                        {

                            var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == payment.ID);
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

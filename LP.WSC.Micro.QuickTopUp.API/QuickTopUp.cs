using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.QuickTopUp;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private bool IsOman = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOman"]);
        private decimal MaxRechargeAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MaxRechargeAmount"]);
        public PaymentOneTimeResults OnlineOneOff(string alias, List<RechargeData> RechargeData, out int responseCode)
        {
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
            foreach (var data in RechargeData)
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
                            Amount = Convert.ToInt16(data.Amount),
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
                foreach (var _data in RechargeData)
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
                    foreach (var _data in RechargeData)
                    {
                        var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MSISDN == _data.Number && x.ServiceId == (int)Core.Utilites.Services.QuickRecharge && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.Initiated);
                        OneTimeRechargeByCardLog oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.Amount == _data.Amount && x.MSISDN == _data.Number);
                        oneTimeRechargeByCardLog.ServicePaymentId = servicePayment.ID;
                        db.SaveChanges();
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
                            responseCode = CreditManagementAPIs.AccountAdjustment(_data.Number, _data.Amount + (_data.Amount * VATAmount), paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                {
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    db.SaveChanges();
                                    responseCode = 0;
                                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = _data.Amount.ToString() });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = _data.Number });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = "" });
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
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(_data.Number, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(_data.Number, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            return paymentonetimeresults;
                        }
                        else
                        {
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            return paymentonetimeresults;
                        }
                    }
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

        public PaymentOneTimeResults KnetOnlineOneOff(List<RechargeData> RechargeData, out int responseCode)
        {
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
            string brand = HttpClientContext.Get("Virgin-Brand");
            var lstpayment = new List<PaymentItem>();
            foreach (var data in RechargeData)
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
                            Amount = Convert.ToInt16(data.Amount),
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
                foreach (var _data in RechargeData)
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
                    foreach (var _data in RechargeData)
                    {
                        var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Quick_Refill);
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MSISDN == _data.Number && x.ServiceId == (int)Core.Utilites.Services.QuickRecharge && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.Initiated);
                        OneTimeRechargeByCardLog oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.Amount == _data.Amount && x.MSISDN == _data.Number);
                        oneTimeRechargeByCardLog.ServicePaymentId = servicePayment.ID;
                        db.SaveChanges();
                        if (Convert.ToInt32(paymentresponse.Status) == 9 || (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                        {
                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                            comment = "OnlinePaymentOneOFF-fromWEB" + ";" + paymentresponse.PAYID;
                            responseCode = CreditManagementAPIs.AccountAdjustment(_data.Number, _data.Amount + (_data.Amount * VATAmount), paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                            if (responseCode == 0 || responseCode == 15)
                            {
                                if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                {
                                    oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    db.SaveChanges();
                                    responseCode = 0;
                                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = _data.Amount.ToString() });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = _data.Number });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = "" });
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
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            if (subscribtionDetails.subscriptiontype.ToLower().Contains("virgin"))
                                NobillCustomerDetails.AddCustomerService(_data.Number, VirginFreeDataCS);
                            else
                                NobillCustomerDetails.AddCustomerService(_data.Number, FriendiFreeDataCS);

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            return paymentonetimeresults;
                        }
                        else
                        {
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            return paymentonetimeresults;
                        }
                    }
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

        public OnlineOneOffApplePayResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, List<RechargeData> RechargeData, out int responseCode)
        {
            OnlineOneOffApplePayResponse paymentonetimeresults = new OnlineOneOffApplePayResponse();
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
            foreach (var data in RechargeData)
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
                            Amount = Convert.ToInt16(data.Amount),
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
                foreach (var _data in RechargeData)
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
            }

            responseCode = 0;
            return paymentonetimeresults;

        }





    }
}

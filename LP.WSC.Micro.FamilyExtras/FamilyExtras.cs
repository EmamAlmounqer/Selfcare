using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.FamilyExtras.DataContract;
using LP.WSC.Micro.RechargeAccountBalance;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.FamilyExtras
{
    public class FamilyExtras
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public static FamilyPaymentResult PayForExtras(string MSISDN, string CVV, decimal amount, int regId, bool skipPendingPaymentCheck, int PaymentMethodId, out int responseCode)
        {
            UserCreditCard userCreditCard = new UserCreditCard();
            FamilyPaymentResult paymentonetimeresults = new FamilyPaymentResult();
            string ChannelID = "Web";
            string userIp = "10.10.10.10";
            //string MSISDN = string.Empty;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string emailAddresss = ClientContext.Instance["Email"];
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = 30;
                return paymentonetimeresults;
            }

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {

                    if (amount > 0)
                    {
                        var registration = db.Registration.Where(p => p.Email == emailAddresss).FirstOrDefault();
                        var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        var bookednumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));

                        if (bookednumberDetails == null)
                        {
                            responseCode = 30;
                            return paymentonetimeresults;
                        }


                        if (PaymentMethodId != 0) userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.CreditID == PaymentMethodId);
                        else userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive);
                        if (userCreditCard == null)
                        {
                            responseCode = 25;
                            return paymentonetimeresults;
                        }
                        if (objSingupAddOns == null || objSingupAddOns.UserSelectedAddOnsDetails.Count == 0)
                        {
                            responseCode = 33;//No extras selected
                            return paymentonetimeresults;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            responseCode = 26;
                            return paymentonetimeresults;
                        }
                        if (paymentsmanagement.CheckPendingPayments((int)Core.Utilites.Services.ExtrasPayment, regId, skipPendingPaymentCheck))
                        {
                            responseCode = 31;
                            return paymentonetimeresults;
                        }
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge } };
                        string AccountNumber = null;
                        if (bookednumberDetails.RegId == regId)
                            AccountNumber = bookednumberDetails.CRMAccountID;
                        else
                            AccountNumber = registration.AccountNumber;
                        paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), AccountNumber);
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
                            ServiceId = (int)Core.Utilites.Services.ExtrasPayment,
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

                        var objSingupAddOns1 = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns1.ID).ToList();


                        foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                        {
                            if (_objSingupAddOnsDetails.ServesPaymentId == null)
                            {

                                _objSingupAddOnsDetails.ServesPaymentId = servicepayment.ID;
                                objSingupAddOns.ServicePaymentId = servicepayment.ID;
                                db.SaveChanges();
                            }
                            else
                            {

                                var IspaymentConfirmed = db.ServicePayment.FirstOrDefault(x => x.ID == _objSingupAddOnsDetails.ServesPaymentId && x.PaymentStatus == 4);
                                if (IspaymentConfirmed == null)
                                {
                                    _objSingupAddOnsDetails.ServesPaymentId = servicepayment.ID;
                                    objSingupAddOns.ServicePaymentId = servicepayment.ID;
                                    db.SaveChanges();
                                }
                            }
                        }

                        try
                        {

                            if (Convert.ToInt32(paymentresponse.Status) == 20)
                            {
                                paymentonetimeresults = new FamilyPaymentResult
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

                        var registration = db.Registration.Where(p => p.Email == emailAddresss).FirstOrDefault();
                        var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        if (objSingupAddOns != null)
                        {
                            var objSingupAddOns1 = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                            List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns1.ID).ToList();
                            foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                            {
                                if (_objSingupAddOnsDetails.ServesPaymentId == null)
                                {
                                    _objSingupAddOnsDetails.ServesPaymentId = -1;
                                    objSingupAddOns.ServicePaymentId = -1;
                                    db.SaveChanges();
                                }
                            }
                        }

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

        public static bool PayForExtraApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, int regId, decimal amount, bool skipPendingPaymentCheck, string MSISDN, out int responseCode)
        {
            string AccountNumber = null;
            FamilyPaymentResult paymentonetimeresults = new FamilyPaymentResult();
            string ChannelID = "Web";
            string userIp = "10.10.10.10";
            //string MSISDN = string.Empty;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string emailAddresss = ClientContext.Instance["Email"];
            int Regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
            booleanResult Results = new booleanResult();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = -7;
                return false;
            }

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {

                    if (amount > 0)
                    {
                        var registration = db.Registration.Where(p => p.Email == emailAddresss && p.ID == Regid).FirstOrDefault();
                        var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        //MSISDN = registration.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.BookingStatus != 1).BookedNumber;
                        var bookednumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));

                        if (objSingupAddOns == null || objSingupAddOns.UserSelectedAddOnsDetails.Count == 0)
                        {
                            responseCode = 33;//No extras selected
                            return false;
                        }


                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge } };
                        if (bookednumberDetails.RegId == regId)
                            AccountNumber = bookednumberDetails.CRMAccountID;
                        else
                            AccountNumber = registration.AccountNumber;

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
                        paymentRequest.UID = AccountNumber;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.IsOnlinePayment = false;

                        paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            return false;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = -7;
                            return false;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            return false;
                        }
                        var servicepayment = new ServicePayment
                        {
                            ServiceId = (int)Core.Utilites.Services.ExtrasPayment,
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

                        var objSingupAddOns1 = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns1.ID).ToList();
                        foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                        {
                            if (_objSingupAddOnsDetails.ServesPaymentId == null)
                            {

                                _objSingupAddOnsDetails.ServesPaymentId = servicepayment.ID;
                                objSingupAddOns.ServicePaymentId = servicepayment.ID;
                                db.SaveChanges();
                            }
                            else
                            {

                                var IspaymentConfirmed = db.ServicePayment.FirstOrDefault(x => x.ID == _objSingupAddOnsDetails.ServesPaymentId && x.PaymentStatus == 4);
                                if (IspaymentConfirmed == null)
                                {
                                    _objSingupAddOnsDetails.ServesPaymentId = servicepayment.ID;
                                    objSingupAddOns.ServicePaymentId = servicepayment.ID;
                                    db.SaveChanges();
                                }
                            }
                        }
                        return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);

                    }
                    else
                    {

                        var registration = db.Registration.Where(p => p.Email == emailAddresss).FirstOrDefault();
                        var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        if (objSingupAddOns != null)
                        {
                            var objSingupAddOns1 = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                            List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns1.ID).ToList();
                            foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                            {
                                if (_objSingupAddOnsDetails.ServesPaymentId == null)
                                {
                                    _objSingupAddOnsDetails.ServesPaymentId = -1;
                                    objSingupAddOns.ServicePaymentId = -1;
                                    db.SaveChanges();
                                }
                            }
                        }

                        responseCode = 0;
                        return false;
                    }





                }
            }
            else
            {
                responseCode = 16;
                return false;
            }
        }

        public static bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {
                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                        db.SaveChanges();
                        RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                            rechargeaccountbalance.ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);

                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            foreach (var recharge in recharges)
                            {
                                recharge.Status = 3;
                            }
                        }
                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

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


    }
}
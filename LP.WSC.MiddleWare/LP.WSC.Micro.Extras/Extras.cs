using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Extras
{
    public class Extras
    {
        public static PaymentResult PayForExtras(string CVV, decimal amount, int regId, bool skipPendingPaymentCheck, out int responseCode)
        {
            PaymentResult paymentonetimeresults = new PaymentResult();
            string ChannelID = "Web";
            string userIp = "10.10.10.10";
            string MSISDN = string.Empty;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string emailAddresss = ClientContext.Instance["Email"];
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {

                    if (amount > 0)
                    {
                        var registration = db.Registration.Where(p => p.Email == emailAddresss).FirstOrDefault();
                        var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();

                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1);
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
                        paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), registration.AccountNumber);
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
                            if (_objSingupAddOnsDetails.ServesPaymentId == null )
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
                                paymentonetimeresults = new PaymentResult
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
    }
}
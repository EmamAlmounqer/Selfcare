using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Security;
using System.Web;

namespace LP.WSC.Micro.TerminatedCustomersBillPayment.API
{
    public class TerminatedCustomersBillPayment
    {

        public OnlineBillsPaymentResults OnlineBillsPayment(string alias, LBillPaymnetData BillPaymentData, out int responseCode)
        {
            int reCodee = 0;
            OnlineBillsPaymentResults paymentBillsPaymentresults = new OnlineBillsPaymentResults();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";

            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            var lstpayment = new List<PaymentItem>();

            string uid = string.Empty;
            var firstMsisdn = BillPaymentData.BillPaymnetData.FirstOrDefault()?.Number;
            if (!string.IsNullOrEmpty(firstMsisdn))
            {
                NobillCommunicator.VMNobillAPIs.AccountData accountDetails = null;
                int code = CreditManagementAPIs.GetAccountData(firstMsisdn, out accountDetails);
                if (code == CreditManagementAPIs.NobillSuccessCode && accountDetails != null)
                {
                    var crmresponse = CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;
                }
            }

            string brand = HttpClientContext.Get("Virgin-Brand");
            foreach (var _data in BillPaymentData.BillPaymnetData)
            {
                PaymentItem _PaymentItem = new PaymentItem() { Amount = _data.Amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = _data.Number };
                lstpayment.Add(_PaymentItem);
            }

            PaymentRequest paymentRequest = new PaymentRequest();
            paymentRequest.CardAlias = alias;
            paymentRequest.CVV = "";
            paymentRequest.EmailAddresss = null;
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
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
            paymentresponse = paymentgateway.Pay(paymentRequest, null);

            if (Convert.ToInt32(paymentresponse.Status) == -100)
            {
                responseCode = 27;
                return paymentBillsPaymentresults;
            }
            else if (Convert.ToInt32(paymentresponse.Status) == 13)
            {
                responseCode = -7;
                return paymentBillsPaymentresults;
            }
            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
            {
                responseCode = -8;
                return paymentBillsPaymentresults;
            }

            using (var db = new WSCEntities())
            {
                foreach (var _data in BillPaymentData.BillPaymnetData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.PayPostPaidBillForTerminated,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount,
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
                    foreach (var _data in BillPaymentData.BillPaymnetData)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MSISDN == _data.Number && x.ServiceId == (int)Core.Utilites.Services.PayPostPaidBillForTerminated && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.Initiated);

                        db.SaveChanges();

                        if (Convert.ToInt32(paymentresponse.Status) == 20)
                        {
                            paymentBillsPaymentresults = new OnlineBillsPaymentResults
                            {
                                HTML_ANSWER = paymentresponse.HtmlAnswer,
                                OrderID = paymentresponse.OrderId,
                                Status = "2"
                            };
                            responseCode = 1;
                            reCodee = 1;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            //return paymentonetimeresults;
                        }
                        else
                        {

                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            reCodee = 6;
                            return paymentBillsPaymentresults;
                        }
                    }
                    responseCode = reCodee;
                    return paymentBillsPaymentresults;

                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex.Message);
                    responseCode = -1;
                    return paymentBillsPaymentresults;
                }
            }


        }

        public ConfirmBillPaymentResponse OnlineBillsPaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, LBillPaymnetData BillPaymentData, out int responseCode, out List<NumberList> _NumberList)
        {
            ConfirmBillPaymentResponse paymentonetimeresults = new ConfirmBillPaymentResponse();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            int reCode = 0;
            List<NumberList> oNumberList = new List<NumberList>();
            string emailAddresss = string.Empty;
            int ConfirmresponseCode;

            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            var lstpayment = new List<PaymentItem>();
            foreach (var data in BillPaymentData.BillPaymnetData)
            {

                PaymentItem _PaymentItem = new PaymentItem() { Amount = data.Amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = data.Number };
                lstpayment.Add(_PaymentItem);


            }

            string uid = string.Empty;
            var firstMsisdn = BillPaymentData.BillPaymnetData.FirstOrDefault()?.Number;
            if (!string.IsNullOrEmpty(firstMsisdn))
            {
                NobillCommunicator.VMNobillAPIs.AccountData accountDetails = null;
                int code = CreditManagementAPIs.GetAccountData(firstMsisdn, out accountDetails);
                if (code == CreditManagementAPIs.NobillSuccessCode && accountDetails != null)
                {
                    var crmresponse = CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;
                }
            }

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
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
            paymentRequest.IsOnlinePayment = false;
            paymentRequest.Benefited_UID = uid;


            paymentresponse = paymentgateway.Pay(paymentRequest, null);
            try
            {
                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                {
                    responseCode = 27;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 13)
                {
                    responseCode = -7;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
                else if (paymentresponse.NCERROR != null && paymentresponse.NCERROR.All(char.IsDigit) && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                {
                    responseCode = -8;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
            }
            catch (Exception ex)
            {

            }

            using (var db = new WSCEntities())
            {
                foreach (var _data in BillPaymentData.BillPaymnetData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.PayPostPaidBillForTerminated,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount,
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

                bool confirm = OnlineConfirmBillsPayment(paymentresponse.OrderId, paymentresponse.Status, out ConfirmresponseCode, out _NumberList);

                if (confirm == true)
                {
                    responseCode = 0;
                    _NumberList = oNumberList;
                    return paymentonetimeresults;
                }
                else
                {

                    responseCode = ConfirmresponseCode;
                    _NumberList = oNumberList;
                    return paymentonetimeresults;
                }

            }





        }


        public bool OnlineConfirmBillsPayment(string orderId, string status, out int responseCode, out List<NumberList> _NumberList)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();

            PaymentAPIResponse paymentAPIResponse = new PaymentAPIResponse();

            PaymentClientResponse paymentresponse;



            _NumberList = new List<NumberList>();

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<ServicePayment> servicepayment = db.ServicePayment.Where(x => x.OrderID == orderId).ToList();

                    if (servicepayment != null && servicepayment.Count > 1)
                    {
                        foreach (ServicePayment item in servicepayment)
                        {
                            if (!item.IsServiceDelivered)
                            {
                                paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = item.MSISDN, Amount = Convert.ToDecimal(item.Amount), ContactNo = null, Notes = null, PaymentMethod = 3, ReceiptNumber = item.PaymentTransactionId.ToString() });
                                if (paymentAPIResponse.ErrorCode == "0")
                                {
                                    NumberList numberDetails = new NumberList();
                                    item.UpdateStatusDate = DateTime.Now;
                                    item.Status = (int)ePaymentStatus.COMPLETED;
                                    item.IsConfirmed = true;
                                    item.IsServiceDelivered = true;
                                    item.PaymentStatus = 4;

                                    db.SaveChanges();

                                    numberDetails.Number = item.MSISDN;
                                    numberDetails.Amount = Convert.ToDouble(item.Amount);
                                    numberDetails.Status = "Succses";

                                    _NumberList.Add(numberDetails);




                                }
                                //--retry
                                else
                                {
                                    paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = item.MSISDN, Amount = Convert.ToDecimal(item.Amount), ContactNo = null, Notes = null, PaymentMethod = 3, ReceiptNumber = item.PaymentTransactionId.ToString() });
                                    if (paymentAPIResponse.ErrorCode == "0")
                                    {
                                        NumberList numberDetails = new NumberList();
                                        item.UpdateStatusDate = DateTime.Now;
                                        item.Status = (int)ePaymentStatus.COMPLETED;
                                        item.IsConfirmed = true;
                                        item.IsServiceDelivered = true;
                                        item.PaymentStatus = 4;

                                        db.SaveChanges();

                                        numberDetails.Number = item.MSISDN;
                                        numberDetails.Amount = Convert.ToDouble(item.Amount);
                                        numberDetails.Status = "Succses";

                                        _NumberList.Add(numberDetails);




                                    }
                                    //--refund
                                    else
                                    {
                                        if (item.PaymentTypeId != 0)
                                        {
                                            paymentGateWayAPIs.RefundPayment(item.PaymentTypeId ?? 0, Convert.ToDecimal(item.Amount), "BillPaymentFaild", "SC", item.MSISDN);

                                            NumberList numberDetails = new NumberList();
                                            item.UpdateStatusDate = DateTime.Now;
                                            item.Status = (int)ePaymentStatus.COMPLETED;
                                            item.IsConfirmed = true;
                                            item.IsServiceDelivered = true;
                                            item.PaymentStatus = 7;

                                            db.SaveChanges();

                                            numberDetails.Number = item.MSISDN;
                                            numberDetails.Amount = Convert.ToDouble(item.Amount);
                                            numberDetails.Status = "refunded";
                                            _NumberList.Add(numberDetails);
                                        }
                                        else
                                        {
                                            NumberList numberDetails = new NumberList();
                                            item.UpdateStatusDate = DateTime.Now;
                                            item.Status = (int)ePaymentStatus.COMPLETED;
                                            item.IsConfirmed = true;
                                            item.IsServiceDelivered = true;
                                            item.PaymentStatus = 3;

                                            db.SaveChanges();

                                            numberDetails.Number = item.MSISDN;
                                            numberDetails.Amount = Convert.ToDouble(item.Amount);
                                            numberDetails.Status = "faild";
                                            _NumberList.Add(numberDetails);
                                        }


                                    }
                                }

                            }

                        }
                        responseCode = 0;
                        return true;
                    }
                    responseCode = 0;
                    return true;

                }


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
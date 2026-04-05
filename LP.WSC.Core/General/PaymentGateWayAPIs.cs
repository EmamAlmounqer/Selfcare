using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.SendEmailPRTGAndCriticalError;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public class PaymentGateWayAPIs : IDisposable
    {
        #region ------------------------------- Methods :: PaymentOnline -------------------------------

        public PaymentClientResponse PaymentOnline(int cardId, string CVV, string com, string email, int paymenttransactionid, string subscribername, string device, string msisdn, string ownertelno,
          string ownertown, string userip, PaymentItem[] listpaymenttypeItems, string uId)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByCreditCardOnLine(cardId, CVV, com, paymenttransactionid, subscribername, device, email, ownertelno, ownertown, userip, listpaymenttypeItems, uId, false);

                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-PayByCreditCardOnLine", "msisdn=" + msisdn + ",paymenttransactionid=" + paymenttransactionid, "email=" + email);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.PaymentOnline, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-PayByCreditCardOnLine", "msisdn=" + msisdn + "email=" + email, ex);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: PaymentOnline -------------------------------


        #region  ------------------------------- Methods :: PaymentOffline -------------------------------

        public PaymentClientResponse PaymentOffline(int cardid, string com, string email, int paymenttransactionid, string name, string device, string msisdn, string town,
        string userip, PaymentItem[] listpaymenttypeItems, string uId)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByCreditCardOffline(cardid, com, paymenttransactionid, name, device, email, msisdn, town, userip, listpaymenttypeItems, uId, false);
                        if (!response.Status.Equals("9", StringComparison.OrdinalIgnoreCase))
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-PaymentOffline", "email=" + email + ",Status=" + response.Status);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.PaymentOffline, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion  ------------------------------- Methods :: PaymentOffline -------------------------------


        #region ------------------------------- Methods :: Payment -------------------------------

        public PaymentClientResponse Payment(string alias, string com, string email, int paymenttransactionid, string eci, string name, string device, string msisdn, string
       town, string userip, string cardno, PaymentItem[] listpaymenttypeItems, string uid)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {

                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByCreditCard(alias, com, email, paymenttransactionid, eci, name, device, msisdn, town, userip, cardno, listpaymenttypeItems, uid);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.PayByCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        public PaymentClientResponse PaymentV2(string alias, string com, string email, int paymenttransactionid, string eci, string name, string device, string msisdn, string
town, string userip, string cardno, PaymentItem[] listpaymenttypeItems, string uid, string channel, string benefited_UID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            try
            {
                using (var client = new PaymentAPIsClient())
                {

                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByCreditCardV2(alias, com, email, paymenttransactionid, eci, name, device, msisdn, town, userip, cardno, listpaymenttypeItems, uid, channel, benefited_UID);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.PayByCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: Payment -------------------------------


        #region ------------------------------- Methods :: RegisterCreditCard -------------------------------

        public RegisterCreditCardResult RegisterCreditCard(string alias, string cardno, string CardType, string HolderName, string ExpiryDate, string uid)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {


                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RegisterCreditCard(alias, cardno, CardType, HolderName, ExpiryDate, uid);
                        if (response.Status != "9" && response.Status != "2")
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.Status);

                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new RegisterCreditCardResult();
            }
        }

        #endregion ------------------------------- Methods :: RegisterCreditCard -------------------------------


        #region ------------------------------- Methods :: GetSavedCard -------------------------------

        public CreditCardRegistrationResponse GetSavedCard(string key, eCardBy keytype)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = new CreditCardRegistrationResponse();
                        //if (!response.response.IsSuccess)
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetSavedCard", "key=" + key + ",Code="+ response.response.Code+"Messge="+response.response.ErrorMessage);

                        switch (keytype)
                        {
                            case eCardBy.Id:
                                int cardid = Convert.ToInt32(key);
                                response = client.GetSavedCardById(cardid);
                                break;

                            case eCardBy.PaymentTransactionId:
                                int PaymentTransactionId = Convert.ToInt32(key);
                                response = client.GetSavedCardByPaymentTransactionId(PaymentTransactionId);
                                break;

                            case eCardBy.Alias:
                                response = client.GetSavedCardByAlias(key);
                                break;

                        }

                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetSavedCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new CreditCardRegistrationResponse();
            }
        }

        #endregion ------------------------------- Methods :: GetSavedCard -------------------------------


        #region ------------------------------- Methods :: RegisterCreditCardWithVerification -------------------------------

        public RegisterCreditCardWithVerificationResponse RegisterCreditCardWithVerification(int invalidCreditCardID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate, string emailAddresss, string userIp, string serviceName_MSISDN, string uid, string channel)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RegisterCreditCardWithVerification(invalidCreditCardID, ALIAS, CARDNO, CardType, HolderName, ExpiryDate, emailAddresss, userIp, serviceName_MSISDN, uid, channel, "false");
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new RegisterCreditCardWithVerificationResponse();
            }
        }

        #endregion ------------------------------- Methods :: RegisterCreditCardWithVerification -------------------------------


        public PaymentClientResponse RegisterCreditCardWithPayment(string ALIAS, string ownertelno, string ownertown, string HolderName, string ExpiryDate, string cvc, string emailAddresss, string userIp, string serviceName_MSISDN, LP.WSC.Core.wsPaymentGateWay.PaymentItem[] items, string uid, string channel)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        PaymentClientResponse response = client.RegisterCreditCardWithPayment(ALIAS, ownertelno, ownertown, HolderName, ExpiryDate, cvc, emailAddresss, userIp, serviceName_MSISDN, items, uid, channel, false);
                        return response;
                    }

                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }


        #region ------------------------------- Methods :: UnRegisterOldCreditCard -------------------------------

        public bool UnRegisterOldCreditCard(int invalidCreditCardID, int newCreditCardID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.UnRegisterOldCreditCard(invalidCreditCardID, newCreditCardID);

                        //if (!response)
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-UnRegisterOldCreditCard", "invalidCreditCardID=" + invalidCreditCardID + ",newCreditCardID=" + newCreditCardID);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.UnRegisterOldCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;

            }
        }

        #endregion ------------------------------- Methods :: UnRegisterOldCreditCard -------------------------------




        #region ------------------------------- Methods :: ConfirmPaymentByOrderID -------------------------------

        public bool ConfirmPaymentByOrderId(string orderId)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.ConfirmPaymentByOrderID(orderId);
                        //if (!response)
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ConfirmPaymentByOrderId", "orderId=" + orderId);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ConfirmPaymentByOrderID, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;
            }
        }

        #endregion ------------------------------- Methods :: ConfirmPaymentByOrderID -------------------------------


        #region ------------------------------- Methods :: CheckAndDeleteExpiredCreditCard -------------------------------

        public int CheckAndDeleteExpiredCreditCard(int cardid)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.CheckAndDeleteExpiredCreditCard(cardid);
                        if (response != 3)
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-CheckAndDeleteExpiredCreditCard", "cardid=" + cardid);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.CheckAndDeleteExpiredCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return 0;
            }
        }

        #endregion ------------------------------- Methods :: CheckAndDeleteExpiredCreditCard -------------------------------


        #region ------------------------------- Methods :: ProcessPaymentResponseFromExternalParty -------------------------------

        public bool ProcessPaymentResponseFromExternalParty(string orderid, string payid, string status)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {

                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.ProcessPaymentResponseFromExternalParty(orderid, payid, status);
                        //if (!response)
                        //{
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ProcessPaymentResponseFromExternalParty", "orderid=" + orderid + ",payid=" + payid + ",status=" + status);
                        //}
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalParty, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;
            }
        }

        #endregion ------------------------------- Methods :: ProcessPaymentResponseFromExternalParty -------------------------------


        #region ------------------------------- Methods :: RefundByCreditCard -------------------------------

        public PaymentClientResponse RefundByCreditCard(int paymenttransactionid, bool irefund)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RefundByCreditCard(paymenttransactionid, irefund);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RefundByCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: RefundByCreditCard -------------------------------
        #region ------------------------------- Methods :: LogPayment -------------------------------

        public PaymentClientResponse LogPayment(string orderID, LP.WSC.Core.wsPaymentGateWay.eMethodID paymentMetodID, string email, string cardBrand, string cardNo, string alias, string uid,
            string orderDescription, LP.WSC.Core.wsPaymentGateWay.PaymentItem[] items, string callbackData)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.LogPayment(orderID, paymentMetodID, email, cardBrand, cardNo, alias, uid, orderDescription, items, callbackData);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RefundByCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: LogPayment -------------------------------

        #region ------------------------------- Methods :: GetPaymentTransactionById -------------------------------

        public PaymentTransactionsResponse GetPaymentTransactionById(int paymenttransactionid)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetPaymentTransactionById(paymenttransactionid);

                        //if (response != null && string.IsNullOrEmpty(response.CardNumber))
                        //{
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPaymentTransactionById", "paymenttransactionid=" + paymenttransactionid);
                        //}
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("GetPaymentTransactionById", " ", ex);
                return new PaymentTransactionsResponse();
            }
        }

        #endregion ------------------------------- Methods :: GetPaymentTransactionById -------------------------------

        #region ------------------------------- Methods :: PayByPal -------------------------------

        public PaymentClientResponse PayByPal(int cardID, PaymentItem[] items)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByPal(cardID, items);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.PayByPal, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: GetPaymentTransactionById -------------------------------

        #region ------------------------------- Methods :: CompletePayPalPayment -------------------------------

        public PaymentClientResponse CompletePayPalPayment(int paymentTransactionID, string payerID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.CompletePayByPalPayment(paymentTransactionID, payerID);
                        if ((response != null && response.CARD_ID != 0) || response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-CompletePayPalPayment", "paymentTransactionID=" + paymentTransactionID + ",payerID=" + payerID);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.CompletePayPalPayment, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        #endregion ------------------------------- Methods :: GetPaymentTransactionById -------------------------------


        #region ------------------------------- Methods :: GetCreditCardInfo -------------------------------

        public CreditCardRegistrationResponse GetCreditCardInfo(int CreditID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetSavedCardById(CreditID);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetCreditCardInfo", "CreditID=" + CreditID);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetCreditCardInfo, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new CreditCardRegistrationResponse();
            }
        }

        #endregion ------------------------------- Methods :: GetCreditCardInfo -------------------------------

        public CardLimit GetCardLimit(int cardid)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetCardLimit(cardid);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetCardLimit", "cardid=" + cardid);
                        }
                        return response;
                    }
                }

            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetCardLimit, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new CardLimit();
            }
        }

        public bool UpdateCardLimit(int cardid, decimal limit, eSetLimitPeriod limitPeriod)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.UpdateCardLimit(cardid, limit, limitPeriod);
                        if (!response)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-UpdateCardLimit", "cardid=" + cardid + ",limit=" + limit + ",limitPeriod=" + limitPeriod.ToString());
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.UpdateCardLimit, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;
            }
        }

        public bool ReplaceCreditCard(int oldCreditCardID, int newCreditCardID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.ReplaceCreditCard(oldCreditCardID, newCreditCardID);
                        if (!response)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ReplaceCreditCard", "oldCreditCardID=" + oldCreditCardID + ",newCreditCardID=" + newCreditCardID);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ReplaceCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new bool();
            }
        }


        public CreditCardRegistrationResponse ConfirmUIPaymentAsync(string orderId, string status)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.ProcessPaymentResponseFromExternalPartySync(orderId, string.Empty, status);
                        if (response != null && response.ID == 0)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ProcessPaymentResponseFromExternalPartySync", "orderId=" + orderId + ",status=" + status, "ID=" + response.ID);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ProcessPaymentResponseFromExternalPartySync", ex.Message + (ex.InnerException!=null ?" || "+ ex.InnerException.Message: ""));
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new CreditCardRegistrationResponse();
            }
        }

        public int[] GetCardIDByCardProperties(string firstSixDigts, string lasFourDigits, DateTime expiry)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        int[] response = client.GetCardIDByCardProperties(firstSixDigts, lasFourDigits, expiry);
                        //if (response.Count() != 0)
                        //{
                        //    LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetCardIDByCardProperties", "firstSixDigts=" + firstSixDigts + ",lasFourDigits=" + lasFourDigits + ",expiry=" + expiry);
                        //}
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetCardIDByCardProperties, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new int[] { };
            }
        }


        public bool ConfirmUIPayment(string orderId, string status)
        {

            bool response = false;
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            response = paymentGateWayAPIs.ProcessPaymentResponseFromExternalParty(orderId, string.Empty, status);
            return response;
        }

        public bool UpdatePaymentStatus(int paymentTransactionID, LP.WSC.Core.wsPaymentGateWay.PaymentStatus statusID, string paymentID, int errorID, string errorDesc, string PResponse)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.UpdatePaymentStatus(paymentTransactionID, statusID, paymentID, errorID, errorDesc, PResponse);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.UpdatePaymentStatus, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;
            }
        }

        public PaymentTransaction CheckPaymentStatus(int paymentTransactionID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.CheckPaymentStatus(paymentTransactionID);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.UpdatePaymentStatus, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentTransaction();
            }
        }
        public OResult CheckPaymentStatusV3(int paymentTransactionID)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.CheckPaymentStatusV3(paymentTransactionID);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.UpdatePaymentStatus, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new OResult();
            }
        }

        public wsPaymentGateWay.PaymentTransaction[] GetPaymentTransactionsAllStatuses(int[] creditCardIDs, string uid, DateTime fromDate, System.DateTime toDate)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetPaymentTransactionsAllStatuses(creditCardIDs, uid, fromDate, toDate);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPaymentTransactionsAllStatuses", "creditCardIDs=" + creditCardIDs);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetPaymentTransactionsAllStatuses, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, "creditCardIDs=" + creditCardIDs[0].ToString(), 0);
                return new PaymentTransaction[0];
            }

        }

        public wsPaymentGateWay.PaymentTransaction[] GetPaymentTransactionsAllStatusesWithDetails(int[] creditCardIDs, string uid, DateTime fromDate, System.DateTime toDate)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetPaymentTransactionsAllStatusesWithDetails(creditCardIDs, uid, fromDate, toDate);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPaymentTransactionsAllStatusesWithDetails", "creditCardIDs=" + creditCardIDs);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetPaymentTransactionsAllStatuses, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, "creditCardIDs=" + creditCardIDs[0].ToString(), 0);
                return new PaymentTransaction[0];
            }

        }



        public int GetCardBlockingByBin(string cardBin)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        return client.GetCardBlockingByPin(cardBin);
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetCardBlockingByBin", "cardBin=" + cardBin);
                return -1;
            }
        }

        public int GetCardBlockingById(int CardId)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        return client.GetCardBlockingByID(CardId);
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetCardBlockingById", "cardBin=" + CardId);
                return -1;
            }
        }

        public List<PaymentTransaction> GetPending3DSecurePaymentTransaction(int cardId)
        {
            List<PaymentTransaction> paymenttransactions = new List<PaymentTransaction>();
            try
            {
                string Brand = null;
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                    Brand = HttpClientContext.Get("Virgin-Brand");
                else
                {
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                        Brand = HttpClientContext.Get("Brand");
                }

                if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        paymenttransactions = client.GetPending3DSecurePaymentTransaction(cardId).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPending3DSecurePaymentTransaction", "cardId=" + cardId);
            }
            return paymenttransactions;
        }


        public List<PaymentTransaction> GetPaymentTransactionsByOrderIDs(List<string> orderIDs)
        {
            List<PaymentTransaction> paymenttransactions = new List<PaymentTransaction>();

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {

                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        paymenttransactions = client.GetPaymentTransactionsByOrderIDs(orderIDs.ToArray()).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPending3DSecurePaymentTransaction", "orderIDs=" + orderIDs);
            }
            return paymenttransactions;
        }


        public LP.WSC.Core.wsPaymentGateWay.PaymentTransaction GetPaymentTransactionByOrderID(string OrderID)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            LP.WSC.Core.wsPaymentGateWay.PaymentTransaction paymenttransactions = new LP.WSC.Core.wsPaymentGateWay.PaymentTransaction();
            try
            {

                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        paymenttransactions = client.GetPaymentTransactionByOrderID(OrderID);
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPaymentTransactionByOrderID", "OrderID=" + OrderID);
            }
            return paymenttransactions;
        }

        public wsPaymentGateWay.PaymentTransaction[] GetPaymentTransactionsAllStatusesWithDetailsByUID(string uid, DateTime fromDate, System.DateTime toDate)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.GetPaymentTransactionsAllStatusesWithDetailsByUID(uid, fromDate, toDate);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-GetPaymentTransactionsAllStatusesWithDetailsByUID", "uid=" + uid);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.GetPaymentTransactionsAllStatuses, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, "uid=" + uid, 0);
                return new PaymentTransaction[0];
            }

        }




        #region Method :: GetValue
        public static string GetKeyValue(string key)
        {
            var value = ConfigurationManager.AppSettings.Get(key) ?? string.Empty;
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Key did not found !" + key);
            }
            return value;
        }
        #endregion Method :: GetValue

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }


        private void PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel channel, SendEmailPRTGAndCriticalError.IntegrationAPIName APIName, SendEmailPRTGAndCriticalError.Type Type, string exception, string code, string message, int regId)
        {
            try
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient Client = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    Client.RaiseAlarmAsync(channel, APIName, Type, exception, code, message, regId);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-PRTGAndCriticalError", "ex=" + ex.ToString());
            }
        }


        public int AcurierPaymnetResponseCode(string Acurier_Response_Code)
        {
            switch (Acurier_Response_Code)
            {
                case "00":
                case "0":
                    return 0; //Success
                case "14":
                    return -40; //Wrong Card Info
                case "51":
                    return -10; //Insufficient funds
                case "54":
                    return -50; //Card expired
                case "57":
                    return -60; //Bank doesn't allow online transactions
                case "96":
                    return -70; //Please Try Agin Later
                case "01":
                case "03":
                case "04":
                case "05":
                case "12":
                case "13":
                case "15":
                case "30":
                case "41":
                case "42":
                case "43":
                case "58":
                case "61":
                case "62":
                case "65":
                case "81":
                case "91":
                case "92":
                    return -30; //Contact Your Bank
                default:
                    return -70; //Failure

            };
        }

        #region ApplePay0
        public PaymentClientResponse RegisterWithPayment(RegisterPaymentRequest request)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RegisterWithPayment(request);
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        public PaymentClientResponse RegisterWithVerification(RegisterPaymentRequest request)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RegisterWithVerification(request);
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        public PaymentClientResponse Pay(PaymentRequest request, string msisdn)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        //OperationContext.Current.RequestContext.RequestMessage.Headers.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.Pay(request);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-Pay", "msisdn=" + msisdn + "email=" + request.EmailAddresss);
                        }
                        return response;
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);

                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        public AuthorizeClientResponse Authorize(AuthorizeRequest AuthorizeRequest, string msisdn)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        //OperationContext.Current.RequestContext.RequestMessage.Headers.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.Authorize(AuthorizeRequest);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-Authorize", "msisdn=" + msisdn + "email=" + AuthorizeRequest.EmailAddresss);
                        }
                        return response;
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);

                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new AuthorizeClientResponse();
            }
        }

        public UpdateAuthorizeTransactionsResponse UpdateAuthorizeTransactions(UpdateAuthorizeTransactionsRequest request)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        //OperationContext.Current.RequestContext.RequestMessage.Headers.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.UpdateAuthorizeTransactions(request);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-Authorize", "Auth_id=" + request.AuthID);
                            
                        }
                        return response;
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);

                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                 return new UpdateAuthorizeTransactionsResponse();
            }
        }
        #endregion ApplePay
        #region DebitCard
        public LP.WSC.Core.wsPaymentGateWay.PaymentClientResponse PayByDebitCardOnLine(string com, string subscribername, string device, string Email, string ownertelno, string ownertown, string UserIP, LP.WSC.Core.wsPaymentGateWay.PaymentItem[] items)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.PayByDebitCardOnLine(com, subscribername, device, Email, ownertelno, ownertown, UserIP, items);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-Pay", "msisdn=" + ownertelno + "email=" + Email);
                        }
                        return response;
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RegisterCreditCardWithVerification, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }

        public LP.WSC.Core.wsPaymentGateWay.PaymentClientResponse ProcessDebitCardPaymentResponse(string OrderId, string status)
        {

            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }

            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");//"selfcare";
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword"); //"p@ssw0rd";
                    }
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.ProcessDebitCardPaymentResponse(OrderId);
                        if (response == null || response.response.IsSuccess == false)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-ProcessPaymentResponseFromExternalPartySync", "orderId=" + OrderId + ",status=" + status);
                        }
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.ProcessPaymentResponseFromExternalPartySync, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }
        #endregion DebitCard

        public PaymentClientResponse RefundPayment(int paymentTransActionId, decimal amount, string reason, string userName, string MSISDN)
        {
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            try
            {
                using (var client = new PaymentAPIsClient())
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = GetKeyValue("PaymentgetwayUsername");
                        client.ClientCredentials.UserName.Password = GetKeyValue("PaymentgetwayPassword");
                    }
                    //TODO:Adham to send the right values for skipcreditcard as callbackdata

                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        //OperationContext.Current.RequestContext.RequestMessage.Headers.Add(MessageHeader.CreateHeader("Brand", "http://tempuri.org", Brand));
                        var response = client.RefundPayment(paymentTransActionId, amount, reason, userName);
                        if (response == null)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RefundPayment", "msisdn=" + MSISDN + "amount=" + amount + "amount=" + reason);
                        }
                        return response;
                        //  if (response.STATUS != "9" && response.STATUS != "2")
                        //      LP.WSC.Core.Logs.Logs.IntegrationError("Payment-RegisterCreditCard", "HolderName=" + HolderName + ",Status=" + response.STATUS);

                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.PaymentGateway, IntegrationAPIName.RefundByCreditCard, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new PaymentClientResponse();
            }
        }
        public ResponseCode ErrorMapping(int Response_Code)
        {
            
                PaymentResponseCode code = (PaymentResponseCode)Enum.ToObject(typeof(PaymentResponseCode), Response_Code);

                if (Enum.TryParse<ResponseCode>(code.ToString(), out var Paymentresult))
                {
                    return Paymentresult;
                }
                else
                {
                    return ResponseCode.PaymentError;
                }
        }
        public PaymentResponseCode? PaymentResponseErrorMapping(int Response_Code)
        {
            try
            {
                ResponseCode code = (ResponseCode)Enum.ToObject(typeof(ResponseCode), Response_Code);

                if (Enum.TryParse<PaymentResponseCode>(code.ToString(), out var Paymentresult))
                {
                    return Paymentresult;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public void AddCRMTicketWhenPaymentFailed(string paymentErrorCode, string PhoneNo, string ContactPhone, string Email, string PaymentFailureTicketCategory, string PaymentFailureSubTicketCategory, string Summary,string description)
        {
            var paymentErrorToAddCRMTicket = GetKeyValue("PaymentErrorToAddCRMTicket") ?? "";
            if (!string.IsNullOrEmpty(paymentErrorToAddCRMTicket))
            {
                var listPaymentErrorToAddCRMTicket = paymentErrorToAddCRMTicket.Split(',').ToList();
                if (listPaymentErrorToAddCRMTicket.Contains(paymentErrorCode))
                {
                    var Brand = (int)CRMEnums.eBrand.VM;
                    //string Summary = $"Email : {Email} , ContactPhone : {MSISDN} , reason : {reason}";
                    AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                    {
                        PhoneNo = PhoneNo,
                        Summary = Summary,
                        Description = description,
                        Group_ID = "",
                        Priorty = "",
                        Status = "",
                        TicketType = "",
                        TicketCategory = PaymentFailureTicketCategory,//"End service",
                        SubTicketCategory = PaymentFailureSubTicketCategory,// "Final Postpaid Deactivation",
                        Attachment = "",
                        ContactPhone = ContactPhone,
                        PendingFor = "",
                        Source = "",
                        numberLimit = "",
                        FileName = "",
                        Brand = Brand,
                        Email = Email
                    });

                }
            }
        }
    }
    public enum eCardBy
    {
        Id = 0,
        Alias = 1,
        PaymentTransactionId = 2

    }

    public enum ePaymentResponse
    {
        Success = 14000,
        InsufficientFunds = 13029,
        CardExpired = 13012,
        TransactionBlockedByFraud = 10785,
    }
    public enum PaymentResponseCode
    {
        Abandoned=301,
        Canceled=302,
        Deferred=303,
        Expired=304,
        Failed=401,
        FailedInvalidParameter=402,
        FailedDuplicate=403,
        FailedLocked=404,
        FailedInvalidCardNo=405,
        FailedInvalidExpiry=506,
        FailedExpiredCard=407,
        FailedUnspecifiedFailure=408,
        Declined=501,
        DeclinedIncorrectCSCorCVV=502,
        Declined3DSecurityIncorrect=503,
        Declined3DSecurityCardnotEnrolled=504,
        DeclinedInsufficientFunds=505,
        DeclinedTransactionTypeNotSupported=506,
        DeclinedCardIssuer=507,
        DeclinedCardIssuerNoReply=508,
        DeclinedCardIssuerDonotContact=509,
        DeclinedCardIssuerReferralResponse=510,
        DeclinedCardIssuerError=511,
        DeclinedNotAuthenticated=512,
        DeclinedCardAcquirerError=513,
        DeclinedCardIssuerRiskCheck=514,
        DeclinedTap=515,
        DeclinedAuthenticationFailed=516,
        Restricted=701,
        RestrictedRetryLimitExceeded=702,
        RestrictedBank=703,
        RestrictedTap=704,
        TimedOut=801,
        Unknown=901,
        HeaderValuesAreMissing = 1100,
        SecretAPIKeyAndEnvironmentAreMismatched = 1101,
        RequestValuesAreEmpty = 1102,
        RequiredInputsAreInvalid = 1103,
        CustomerIdIsMissing = 1104,
        CustomerIdIsInvalid = 1105,
        CustomerNotFound = 1106,
        CustomerIdIsNotMatchingWithExistingCustomer = 1107,
        SaveCardFeaturesAreNotEnabled = 1108,
        Non3DSecureTransactionsAreNotAllowed = 1109,
        RedirectURLIsMissing = 1110,
        RedirectURLIsInvalid = 1111,
        AuthorizeIdIsMissing = 1112,
        AuthorizeIdIsInvalid = 1113,
        PleaseCheckTheAuthorizeStatus = 1114,
        AuthorizeNotFound = 1115,
        SaveCardFeatureNotSupportedForThisTransaction = 1116,
        AmountIsInvalid = 1117,
        CurrencyCodeIsInvalid = 1118,
        CurrencyCodeNotSupported = 1119,
        StatementDescriptorInvalidOrTooLong = 1120,
        DescriptionTooLong = 1121,
        MerchantOrderReferenceTooLong = 1122,
        MerchantTransactionReferenceTooLong = 1123,
        SourceIdIsMissing = 1124,
        SourceIdIsInvalid = 1125,
        SourceAlreadyUsedPleaseCreateNewSource = 1126,
        MetadataKeyTooLong = 1127,
        MetadataValueTooLong = 1128,
        CustomerIdOrCustomerInformationIsRequired = 1129,
        CustomerFirstNameIsRequired=1130,
        CustomerFirstNameTooLong=1131,
        CustomerLastNameIsRequired = 1132,
        CustomerLastNameTooLong = 1133,
        CustomerMiddleNameTooLong = 1134,
        PhoneNumberIsRequired = 1135,
        PhoneNumberCountryCodeIsInvalid = 1136,
        PhoneNumberIsInvalid = 1137,
        EmailAddressIsInvalid = 1138,
        CustomerPhoneOrEmailRequired = 1139,
        CardNumberIsInvalid = 1140,
        CardExpiryIsInvalid = 1141,
        ChargeIdIsMissing = 1142,
        ChargeIdIsInvalid = 1143,
        ChargeIdNotFound = 1144,
        AuthenticateTypeIsMissing = 1145,
        AuthenticateTypeIsInvalid = 1146,
        ConfirmationCodeIsMissing = 1147,
        ConfirmationCodeIsInvalid = 1148,
        CurrencyCodeNotMatching = 1149,
        CaptureAmountExceedsAuthorized = 1150,
        GatewayTimedOut = 1151,
        InvalidAuthorizeAutoScheduleType = 1152,
        InvalidAuthorizeAutoScheduleTime = 1153,
        BinIsMissing = 1154,
        BinIsInvalid = 1155,
        RefundReasonIsMissing = 1156,
        RefundReasonTooLong = 1157,
        RefundIdIsMissing = 1158,
        RefundIdIsInvalid = 1159,
        RefundNotFound = 1160,
        RequestedRefundAmountExceeds = 1161,
        InvalidRowCountTooLarge = 1162,
        CardNotSupportedTryAnother = 1163,
        MerchantIdIsInvalid = 1164,
        TransferIdIsMissing = 1165,
        TransferIdIsInvalid = 1166,
        TransferNotFound = 1167,
        RequestedTransferAmountExceedsChargeAmount = 1168,
        DestinationAndApplicationConflict = 1169,
        TransferCurrencyCodeIsInvalid = 1170,
        DestinationIdDuplicated = 1171,
        DestinationIdInvalid = 1172,
        InvalidJsonRequest = 2100,
        ServerUnavailable = 2101,
        RequestNotFound = 2102,
        ApplicationRequired = 2103,
        InvalidApiKey = 2104,
        APICredentialsAreRequired = 2105,
        UseSecretKeyNotPublic = 2106,
        AuthorizationRequired = 2107,
        PermissionGrantRequired = 2108,
        CardValidationFailedCardNameCanOnlyHave10IntegerValues = 4100,
        CardValidationFailedCardHasExpired = 4101,
        CardValidationFailedCVCIsTooShortLong = 4102,
        InvalidInputsCurrencyOrAmount = 9998,
        InternalServerError = 9999,
    }
}

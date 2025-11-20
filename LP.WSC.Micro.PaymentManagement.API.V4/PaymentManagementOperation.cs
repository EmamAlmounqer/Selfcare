using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using System;

namespace LP.WSC.Micro.PaymentManagement.API.V4
{
	public class PaymentManagementOperation : OperationBase
	{
		private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
		private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
		private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
		private PaymentManagement paymentmanagement = new PaymentManagement();

		public RetryPaymentResponse RetryPayment(string MSISDN)
		{
			string Email = string.Empty;
			RetryPaymentResponse Response = new RetryPaymentResponse();
			if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
			{
				Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
				return Response;
			}
			else
			{
				Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
				return Response;
			}
		}

		public SubmitFamilyTransactionOnlinePaymentResult SubmitFamilyTransactionOnlinePayment(string CVV, string process,int PaymentMethodId)
		{
			SubmitFamilyTransactionOnlinePaymentResult result = new SubmitFamilyTransactionOnlinePaymentResult();

			int resultCode = -1;

			if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
			{
				int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

				result = paymentmanagement.SubmitFamilyTransactionOnlinePayment(CVV, process, regId, PaymentMethodId, out resultCode);
				if (resultCode == 0 || resultCode == (int)ResponseCode.WaitingPaymentIdentification)
					result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
				else if (resultCode == 1)
					result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
				else if (resultCode == -1)
					result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
				else if (resultCode == -2)
					result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
				else if (resultCode == -3)
					result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
				else if (resultCode == -4)
					result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
				else if (resultCode == -5)
					result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
				else if (resultCode == -6)
					result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
				else if (resultCode == -10)
					result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
				else if (resultCode == -12)
					result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
				else if (resultCode == -30)
					result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
				else if (resultCode == -9)
					result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
				else if (resultCode == -10)
					result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
				else if (resultCode == -11)
					result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
				else if (resultCode == -13)
					result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
				else if (resultCode == -14)
					result.Response = (new ValidationMsg())[ResponseCode.CustomerNotAllowedToSubscribeServiec].Result;
				else if (resultCode == -40)
					result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
				else if (resultCode == -50)
					result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
				else if (resultCode == -60)
					result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else
                {
                    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                    if (paymentGateWayAPIs.PaymentResponseErrorMapping(resultCode) != null)
                    {
                        result.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), resultCode)].Result;
                        result.Response.IsSuccess = false;
                    }

                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                }
            }
			else
			{
				result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
			}
			return result;
		}

        //public ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status)
        //{
        //    string Email = string.Empty;
        //    int responceCode = -1;
        //    ConfirmOnlinePaymentTransactionResult Response = new ConfirmOnlinePaymentTransactionResult();
        //    PaymentManagement paymentmanagement = new PaymentManagement();
        //    bool result = paymentmanagement.ConfirmOnlinePaymentTransaction(orderId, status, out responceCode);
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        if (result)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return Response;
        //        }
        //        else if (responceCode == -1)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
        //            return Response;
        //        }
        //        else if (responceCode == -8)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
        //            return Response;
        //        }
        //        else
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
        //            return Response;
        //        }

        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }
        //}

        //public PaymentTransactionResult GetPendingPayments(int serviceType)
        //{
        //    PaymentTransactionResult Response = new PaymentTransactionResult();
        //    bool result = false;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //        result = paymentmanagement.GetPendingPayments(serviceType, regId);
        //        if (result)
        //            Response.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
        //        else
        //            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //    }
        //    return Response;
        //}

        //public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        //{
        //    PaymentTransactionByOrderIDResult Response = new PaymentTransactionByOrderIDResult();
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //        Response = paymentmanagement.GetPaymentTransactionByOrderID(orderID);
        //        return Response;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }

        //}

        public SubmitFamilyTransOnlinePaymentResponse SubmitFamilyTransApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string process)
        {
            SubmitFamilyTransOnlinePaymentResponse result = new SubmitFamilyTransOnlinePaymentResponse();

            int resultCode = -1;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                result = paymentmanagement.SubmitFamilyTransApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, process, regId, out resultCode);
                if (resultCode == 0 || resultCode == (int)ResponseCode.WaitingPaymentIdentification)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (resultCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (resultCode == -1)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (resultCode == -2)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result;
                else if (resultCode == -3)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (resultCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                else if (resultCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (resultCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (resultCode == -12)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (resultCode == -30)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (resultCode == -8)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (resultCode == -9)
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (resultCode == -11)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (resultCode == -13)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (resultCode == -14)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerNotAllowedToSubscribeServiec].Result;
                else if (resultCode == -40)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (resultCode == -50)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (resultCode == -60)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else
                {
                    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                    if (paymentGateWayAPIs.PaymentResponseErrorMapping(resultCode) != null)
                    {
                        result.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), resultCode)].Result;
                    }

                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }


        public SubmitFamilyTransactionOnlinePaymentResult PayFamily(string Alias, string CustomerName, string CVV, string process, bool SaveCard = false)
        {
            SubmitFamilyTransactionOnlinePaymentResult result = new SubmitFamilyTransactionOnlinePaymentResult();

            int resultCode = -1;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                result = paymentmanagement.PayFamily(Alias, CustomerName, CVV, process, SaveCard, regId, out resultCode);
                if (resultCode == 0 || resultCode == (int)ResponseCode.WaitingPaymentIdentification)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (resultCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (resultCode == -1)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (resultCode == -2)
                    result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (resultCode == -3)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (resultCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                else if (resultCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (resultCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (resultCode == -12)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (resultCode == -30)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (resultCode == -9)
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                else if (resultCode == -11)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (resultCode == -13)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (resultCode == -14)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerNotAllowedToSubscribeServiec].Result;
                else if (resultCode == -40)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (resultCode == -50)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (resultCode == -60)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;

                else
                {
                    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                    if (paymentGateWayAPIs.PaymentResponseErrorMapping(resultCode) != null)
                    {
                        result.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), resultCode)].Result;
                        result.Response.IsSuccess = false;
                    }

                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }


        //Add process as Parameter 
        public SubmitFamilyTransactionOnlinePaymentResult FamilyKNET()
        {
            SubmitFamilyTransactionOnlinePaymentResult result = new SubmitFamilyTransactionOnlinePaymentResult();

            int resultCode = -1;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                result = paymentmanagement.FamilyKNET(regId,out resultCode);
                if (resultCode == 0 || resultCode == (int)ResponseCode.WaitingPaymentIdentification)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (resultCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (resultCode == -1)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (resultCode == -2)
                    result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (resultCode == -3)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (resultCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                else if (resultCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (resultCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (resultCode == -12)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (resultCode == -30)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (resultCode == -9)
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                else if (resultCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                else if (resultCode == -11)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (resultCode == -13)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (resultCode == -14)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerNotAllowedToSubscribeServiec].Result;
                else if (resultCode == -40)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (resultCode == -50)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (resultCode == -60)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
    }
}
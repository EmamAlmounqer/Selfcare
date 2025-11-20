using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.PaymentManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.PaymentManagement.API
{
    public class PaymentManagementOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        PaymentManagement paymentmanagement = new PaymentManagement();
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

        public SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType, bool skipPendingPaymentCheck)
        {
            SubmitPlanTransactionOnlinePaymentResult result = new SubmitPlanTransactionOnlinePaymentResult();

            int resultCode = -1;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if ((string.IsNullOrEmpty(planIds) && transactionType == (int)eTransactionType.RetryRenewal) || Regex.Match(planIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(planIds.Trim(), @"([0-9]){1}$").Success)
                {
                    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    using (WSCEntities db = new WSCEntities())
                    {
                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                        if (number == null)
                        {
                            result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                            return result;
                        }
                    }
                    result = paymentmanagement.SubmitPlanTransactionOnlinePayment(planIds, MSISDN, CVV, transactionType, skipPendingPaymentCheck, regId, out resultCode);
                    if (resultCode == 0)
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
                    else if (resultCode == -70)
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
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidForamtId].Result;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }


        public ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status)
        {
            string Email = string.Empty;
            int responceCode = -1;
            ConfirmOnlinePaymentTransactionResult Response = new ConfirmOnlinePaymentTransactionResult();
            PaymentManagement paymentmanagement = new PaymentManagement();
            bool result = paymentmanagement.ConfirmOnlinePaymentTransaction(orderId, status, out responceCode);
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (result)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responceCode == -1)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    //return Response;
                }
                else if (responceCode == -4)
                    Response.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responceCode == -5)
                    Response.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responceCode == -6)
                    Response.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else if (responceCode == -8)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    //return Response;
                }
                else if (responceCode == -3)
                    Response.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;

                else
                {
                    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                    if (paymentGateWayAPIs.PaymentResponseErrorMapping(responceCode) != null)
                    {
                        Response.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), responceCode)].Result;
                        Response.Response.IsSuccess = false;
                    }

                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    }
                }

                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public PaymentTransactionResult GetPendingPayments(int serviceType)
        {

            PaymentTransactionResult Response = new PaymentTransactionResult();
            bool result = false;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                result = paymentmanagement.GetPendingPayments(serviceType, regId);
                if (result)
                    Response.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return Response;
        }


        public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        {
            PaymentTransactionByOrderIDResult Response = new PaymentTransactionByOrderIDResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = paymentmanagement.GetPaymentTransactionByOrderID(orderID);
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }
        public ConfirmOnlinePaymentTransactionResult RetryConfirmOnlinePaymentTransaction()
        {
            string orderId="";
            string status = "";
            string Email = string.Empty;
            int responceCode = -1;
            
            ConfirmOnlinePaymentTransactionResult Response = new ConfirmOnlinePaymentTransactionResult();
            PaymentManagement paymentmanagement = new PaymentManagement();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.RegId==regId && (x.ServiceId == (int)Core.Utilites.Services.FamilyPayment || x.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard));
                    orderId = servicepayment.OrderID;
                    
                    var PaymentStatus = paymentGateWayAPIs.CheckPaymentStatus((int)servicepayment.PaymentTransactionId).PaymentStatus;
                    status = ((int)PaymentStatus).ToString();
                }
                bool result = paymentmanagement.ConfirmOnlinePaymentTransaction(orderId, status, out responceCode);

                if (result)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responceCode == -1)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    //return Response;
                }
                else if (responceCode == -4)
                    Response.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responceCode == -5)
                    Response.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responceCode == -6)
                    Response.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else if (responceCode == -8)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    //return Response;
                }
                else if (responceCode == -3)
                    Response.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else
                {
                    if (paymentGateWayAPIs.PaymentResponseErrorMapping(responceCode) != null)
                    {
                        Response.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), responceCode)].Result;
                        Response.Response.IsSuccess = false;
                    }
                    
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    }
                }

                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

    }
}
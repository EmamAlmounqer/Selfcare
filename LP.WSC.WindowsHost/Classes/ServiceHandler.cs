using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using LP.WSC.WindowsHost.CreditManagementService;
using LP.WSC.WindowsHost.WSCAPI;

namespace LP.WSC.WindowsHost.Classes
{
   
    public class ServiceHandler 
    {
        public int paymentStatusWaitingPINVerification = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification;
        public int paymentStatusWaitingIncompleteInvalid = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid;
        public int paymentStatusWaitingExtendedPaymentUncertain = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain;
        public int paymentDeclined = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentDeclined;

        public int serviceFailed = (int)RechargServiceStatus.Failed;

        public booleanResult CallRequest(string ORDERID, string STATUS)
        {
            string Value = "";
            ServicesLoginData serviceLoginResponse = null;
            booleanResult response = null;
            LPLogger.Information(string.Format("Invoke method {0},Time {1} ,Parameter:ORDERID={2} And STATUS={3}", "CallRequest", DateTime.Now, ORDERID, STATUS));
            try
            {
                using (WCFWSCAPIClient client = new WCFWSCAPIClient())
                {
                    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                    {
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                        serviceLoginResponse = client.Connect(ConfigurationSettings.AppSettings["username"], ConfigurationSettings.AppSettings["password"]);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);

                    }
                }

                using (CreditManagementServiceClient numberBookingService = new CreditManagementServiceClient())
                {
                    using (OperationContextScope scop = new OperationContextScope(numberBookingService.InnerChannel))
                    {
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                        response = numberBookingService.ConfirmPayfortPayment(ORDERID, STATUS);

                        // return reservationInfoResponse;
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error(ex);
                return new booleanResult { Response = new ResponseResult { IsSuccess = false }, result = false };
            }
        }
    }

    public class OneTimeRechargeServiceHandler : ServiceHandler, IServiceHandler
    {
        public WSCEntities _DbContext { get; set; }
        public PaymentTransactions _Paymenttransaction { get; set; }
        public OneTimeRechargeByCardLog _OneTimeRechargeByCardLog { get; set; }

        

        public OneTimeRechargeServiceHandler(WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            _DbContext = dbContext;
            _Paymenttransaction = paymenttransaction;
            _OneTimeRechargeByCardLog = _DbContext.OneTimeRechargeByCardLog.FirstOrDefault(otr => otr.PaymentTransactionID == paymenttransaction.ID);
        }

        public bool IsCheckPaymentDue()
        {
            return _OneTimeRechargeByCardLog.CheckPaymentDate.Value < DateTime.Now;
        }

        public void Extended_IncompleteInvalid()
        {
            _OneTimeRechargeByCardLog.CheckPaymentDate = _OneTimeRechargeByCardLog.CheckPaymentDate.Value.AddMinutes(15);
            _Paymenttransaction.StatusID = paymentStatusWaitingIncompleteInvalid;
            _DbContext.SaveChanges();
        }
        public void Extended_PaymentUncertain()
        {
            _OneTimeRechargeByCardLog.CheckPaymentDate = _OneTimeRechargeByCardLog.CheckPaymentDate.Value.AddDays(3);
            _Paymenttransaction.StatusID = paymentStatusWaitingExtendedPaymentUncertain;
            _DbContext.SaveChanges();
        }      

        public void CancelTransaction()
        {
            _OneTimeRechargeByCardLog.Status = serviceFailed;
            _Paymenttransaction.StatusID = paymentDeclined;
            _DbContext.SaveChanges();
            
        }
    }

    public class PostPaidBillServiceHandler : ServiceHandler, IServiceHandler
    {
        public WSCEntities _DbContext { get; set; }
        public PaymentTransactions _Paymenttransaction { get; set; }
        public PostPaidBillPayments _PostPaidBillPayments { get; set; }



        public PostPaidBillServiceHandler(WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            _DbContext = dbContext;
            _Paymenttransaction = paymenttransaction;
            _PostPaidBillPayments = _DbContext.PostPaidBillPayments.FirstOrDefault(otr => otr.PaymentTransactionID == paymenttransaction.ID);
        }

        public bool IsCheckPaymentDue()
        {
            return _PostPaidBillPayments.CheckPaymentDate.Value < DateTime.Now;
        }

        public void Extended_IncompleteInvalid()
        {
            _PostPaidBillPayments.CheckPaymentDate = _PostPaidBillPayments.CheckPaymentDate.Value.AddMinutes(15);
            _Paymenttransaction.StatusID = paymentStatusWaitingIncompleteInvalid;
            _DbContext.SaveChanges();
        }

        public void Extended_PaymentUncertain()
        {
            _PostPaidBillPayments.CheckPaymentDate = _PostPaidBillPayments.CheckPaymentDate.Value.AddDays(3);
            _Paymenttransaction.StatusID = paymentStatusWaitingExtendedPaymentUncertain;
            _DbContext.SaveChanges();
        }

        public void CancelTransaction()
        {
            _PostPaidBillPayments.Status = serviceFailed;
            _Paymenttransaction.StatusID = paymentDeclined;
            _DbContext.SaveChanges();
        }
    }

    public class IncreaseCreditLimitServiceHandler : ServiceHandler, IServiceHandler
    {
        public WSCEntities _DbContext { get; set; }
        public PaymentTransactions _Paymenttransaction { get; set; }
        public IncreaseCreditLimitByCardLog _IncreaseCreditLimitByCardLog { get; set; }



        public IncreaseCreditLimitServiceHandler(WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            _DbContext = dbContext;
            _Paymenttransaction = paymenttransaction;
            _IncreaseCreditLimitByCardLog = _DbContext.IncreaseCreditLimitByCardLog.FirstOrDefault(otr => otr.PaymentTransactionID == paymenttransaction.ID);
        }

        public bool IsCheckPaymentDue()
        {
            return _IncreaseCreditLimitByCardLog.CheckPaymentDate.Value < DateTime.Now;
        }

        public void Extended_IncompleteInvalid()
        {
            _IncreaseCreditLimitByCardLog.CheckPaymentDate = _IncreaseCreditLimitByCardLog.CheckPaymentDate.Value.AddMinutes(15);
            _Paymenttransaction.StatusID = paymentStatusWaitingIncompleteInvalid;
            _DbContext.SaveChanges();
        }

        public void Extended_PaymentUncertain()
        {
            _IncreaseCreditLimitByCardLog.CheckPaymentDate = _IncreaseCreditLimitByCardLog.CheckPaymentDate.Value.AddDays(3);
            _Paymenttransaction.StatusID = paymentStatusWaitingExtendedPaymentUncertain;
            _DbContext.SaveChanges();
        }

        public void CancelTransaction()
        {
            _IncreaseCreditLimitByCardLog.Status = serviceFailed;
            _Paymenttransaction.StatusID = paymentDeclined;
            _DbContext.SaveChanges();
        }
    }

    public class VerifyCCServiceHandler : ServiceHandler, IServiceHandler
    {
        public WSCEntities _DbContext { get; set; }
        public PaymentTransactions _Paymenttransaction { get; set; }
        public CreditCardRegistration _CreditCardRegistration { get; set; }



        public VerifyCCServiceHandler(WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            _DbContext = dbContext;
            _Paymenttransaction = paymenttransaction;
            //_CreditCardRegistration = _DbContext.CreditCardRegistration.FirstOrDefault(otr => otr.PaymentTransactionsId == paymenttransaction.ID);
        }

        public bool IsCheckPaymentDue()
        {
            //return _CreditCardRegistration.CheckPaymentDate.Value < DateTime.Now;
            return true;
           
        }

        public void Extended_IncompleteInvalid()
        {
            //_CreditCardRegistration.CheckPaymentDate = _CreditCardRegistration.CheckPaymentDate.Value.AddMinutes(15);
            //_Paymenttransaction.StatusID = paymentStatusWaitingIncompleteInvalid;
            //_DbContext.SaveChanges();
        }
        public void Extended_PaymentUncertain()
        {
            //_CreditCardRegistration.CheckPaymentDate = _CreditCardRegistration.CheckPaymentDate.Value.AddDays(3);
            //_Paymenttransaction.StatusID = paymentStatusWaitingExtendedPaymentUncertain;
            //_DbContext.SaveChanges();
        }

        public void CancelTransaction()
        {
            //_CreditCardRegistration.Status = serviceFailed;
            _Paymenttransaction.StatusID = paymentDeclined;
            _DbContext.SaveChanges();

        }
    }

    public class ExchangePricePlanHandler : ServiceHandler, IServiceHandler
    {
        public WSCEntities _DbContext { get; set; }
        public PaymentTransactions _Paymenttransaction { get; set; }
        public ExchangePricePlan _ExchangePricePlan { get; set; }



        public ExchangePricePlanHandler(WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            _DbContext = dbContext;
            _Paymenttransaction = paymenttransaction;
            _ExchangePricePlan = _DbContext.ExchangePricePlan.FirstOrDefault(otr => otr.PaymentTransactionID == paymenttransaction.ID);
        }

        public bool IsCheckPaymentDue()
        {
            return _ExchangePricePlan.CheckPaymentDate.Value < DateTime.Now;
        }

        public void Extended_IncompleteInvalid()
        {
            _ExchangePricePlan.CheckPaymentDate = _ExchangePricePlan.CheckPaymentDate.Value.AddMinutes(15);
            _Paymenttransaction.StatusID = paymentStatusWaitingIncompleteInvalid;
            _DbContext.SaveChanges();
        }
        public void Extended_PaymentUncertain()
        {
            _ExchangePricePlan.CheckPaymentDate = _ExchangePricePlan.CheckPaymentDate.Value.AddDays(3);
            _Paymenttransaction.StatusID = paymentStatusWaitingExtendedPaymentUncertain;
            _DbContext.SaveChanges();
        }

        public void CancelTransaction()
        {
            _ExchangePricePlan.Status = serviceFailed;
            _Paymenttransaction.StatusID = paymentDeclined;
            _DbContext.SaveChanges();

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.PaymentHistory.API
{
    public class PaymentHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {
            GetSpendingTransactionResponse Response = new GetSpendingTransactionResponse();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            PaymentHistory PaymentHistoryObj = new PaymentHistory();
            Response = PaymentHistoryObj.GetSpendingTransactions(fromDate, toDate, MSISDN);
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

        public PaymentTransactionsLogs _GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            PaymentTransactionsLogs Response = new PaymentTransactionsLogs();
            Response.PaymentTransaction = new List<LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions>();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            Registration user;
            using (WSCEntities db = new WSCEntities())
            {
                user = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                if (user != null)
                {
                    Booked_Numbers number = user.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN);
                    if (number == null)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Response;
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }

            DateTime FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));
            DateTime ToDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
            ToDate = ToDate.AddDays(1);
            PaymentHistory PaymentHistoryObj = new PaymentHistory();
            double TotalAmount = 0;
            List<int> creditCardIDs = new List<int>();
            using (WSCEntities db = new WSCEntities())
            {
                creditCardIDs = db.UserCreditCard.Where(p => p.RegID == regId).Select(x => x.CreditID).ToList();
            }
            foreach (Core.wsPaymentGateWay.PaymentTransaction item in PaymentHistoryObj._PaymentHistory(creditCardIDs, user.AccountNumber, FromDate, ToDate))
            {
                if (Convert.ToDouble(item.Amount) > 0)
                {
                    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                    transaction.ServiceTypeDetails = null;
                    transaction.Datetime = Convert.ToDateTime(item.TransactionDateTime).ToWSCFormat();
                    transaction.Amount = Convert.ToDouble(item.Amount);
                    if (item.PaymentService == Core.wsPaymentGateWay.Services.OneTimeRecharge)
                    {
                        transaction.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
                        transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                        TotalAmount += Convert.ToDouble(item.Amount);
                    }
                    else if (item.PaymentService == Core.wsPaymentGateWay.Services.ThresholdRecharge)
                    {
                        transaction.Amount = Convert.ToDouble(item.Amount);
                        transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                        transaction.ServiceType = ePaymentMethodServiceType.AutomaticRecharge.ToString();
                        TotalAmount += Convert.ToDouble(item.Amount);
                        transaction.ServiceTypeDetails = null;
                    }
                    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) && transaction.ServiceTypeDetails?.First().Value != 0)
                        Response.PaymentTransaction.Add(transaction);
                }
            }
            using (POPlanServices client = new POPlanServices())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                    ResultCode resultCode = new ResultCode();
                    List<SubscriptionActionHistory> SubscriptionsActionHistory = client.GetSubscriptionActionHistory(MSISDN, FromDate, ToDate, true, true, out resultCode);
                    SubscriptionsActionHistory = SubscriptionsActionHistory.OrderByDescending(p => p.ActionDateTime).Where(p => p.PaymentHistory.Count > 0).ToList();
                    foreach (SubscriptionActionHistory item in SubscriptionsActionHistory)
                    {
                        string GroupingKey = Guid.NewGuid().ToString();
                        LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                        transaction.ServiceType = ePaymentMethodServiceType.Plans.ToString();
                        transaction.Datetime = Convert.ToDateTime(item.ActionDateTime).ToWSCFormat();
                        TotalAmount = TotalAmount + item.PaymentHistory.Where(p => p.PaidAmount > 0).Sum(p => Convert.ToDouble(p.PaidAmount));
                        if (item.Services.Count == 1 && (item.Action.ToLower() == SREPaymentActions.DirectSubscribe || item.Action.ToLower() == SREPaymentActions.Subscribe))
                        {
                            Service plan = item.Services.FirstOrDefault();
                            if (plan.ChargingType == eServiceChargingType.Booster)
                            {
                                transaction.ServiceType = ePaymentMethodServiceType.Booster.ToString();
                            }
                            else if (plan.ChargingType == eServiceChargingType.NonRenewableBundle && plan.ServiceCategory == eServiceCategory.Roaming)
                            {
                                transaction.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
                            }
                            transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                            transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                            {

                                Name = plan.CustomerServiceName,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Value = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Size : plan.InitialValue,
                                Unit = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Type : plan.Unit.ToString()

                            });

                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                            }
                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                            }
                        }
                        else if (item.Services.Count >= 1 && (item.Action.ToLower() == SREPaymentActions.Subscribe || item.Action.ToLower() == SREPaymentActions.Renew || item.Action.ToLower() == SREPaymentActions.Resume || item.Action.ToLower() == SREPaymentActions.AutoResume || item.Action.ToLower() == SREPaymentActions.autoRenew))
                        {
                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                            }
                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                            }
                        }
                        else if (item.Action.ToLower() == SREPaymentActions.HibernateCharge || item.Action.ToLower() == SREPaymentActions.PauseCharging)
                        {
                            transaction.ServiceType = ePaymentMethodServiceType.HibernateCharge.ToString();
                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                            }
                            if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                            {
                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                            }
                        }
                        List<LP.WSC.Core.POPlanServices.PaymentHistory> paymentHistory = item.PaymentHistory.Where(p => p.PaidAmount > 0).ToList();

                        if (paymentHistory.Count != 0)
                        {
                            if (paymentHistory.Count > 1)
                            {
                                if (!(paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet) && paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)))
                                {
                                    GroupingKey = null;
                                }
                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet))
                                    Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet).PaidAmount), Datetime = transaction.Datetime, PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard))
                                    Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard).PaidAmount), Datetime = transaction.Datetime, PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                            }
                            else
                            {
                                if (paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet || p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard))
                                {
                                    transaction.Amount = item.PaymentHistory.Where(p => p.PaidAmount > 0).Sum(p => Convert.ToDouble(p.PaidAmount));
                                    Response.PaymentTransaction.Add(transaction);
                                }
                            }
                        }
                    }
                }
            }
            List<int> CountOfMonths = new List<int>();//count of months had Transaction
            Response.PaymentTransaction.ForEach(p =>
            {
                CountOfMonths.Add(DateTime.ParseExact(p.Datetime, "dd-MM-yyyy HH:mm:ss", null).Month);
            });
            Response.PaymentTransaction = Response.PaymentTransaction.OrderByDescending(p => p.Datetime).ToList();
            CountOfMonths = CountOfMonths.Distinct().ToList();
            if (CountOfMonths.Count == 0)
            {
                Response.SpendingAverage = 0;
            }
            else
            {
                if (CountOfMonths.Count > 0)
                    Response.SpendingAverage = Math.Round((double)TotalAmount / CountOfMonths.Count, 2);
                else
                    Response.SpendingAverage = 0;
            }
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

        public bool GenerateAccountHistoryStatementPDF(string fromDate, string toDate, string MSISDN)
        {
            bool generatedSuccessfully = false;
            Registration registration = null;
            int regID = 0;
            int.TryParse(ClientContext.Instance["RegId"], out regID);
            var accountStatementData = new DocumentsGeneratorService.AccountStatementData();
            //Get reg
            if (regID > 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    registration = db.Registration.FirstOrDefault(x => x.ID == regID && x.IsActive);
                }
            }
            //Collect the statement data---------------------->

            //Get payment data 

            accountStatementData.PaymentTransactions = _GetPaymentTransactionsHistory(fromDate, toDate, MSISDN).PaymentTransaction;

            //Get wallet balance for the period start from DWH


            //Get wallet balance for the period ending from DWH


            //Get the customer name from CRM

            if (registration != null)
            {
                var crmCustomer = Core.CRMIntegration.CRMWrapper.ReadCustomer(new Core.CRMIntegration.ReadCustomerRequest() { contactid = registration.CustomerID });
                if (crmCustomer.Data != null)
                {
                    accountStatementData.CustomerName = $"{crmCustomer.Data.firstname} {crmCustomer.Data.lastname}";
                }

            }
            //Get the customer email
            accountStatementData.Email = ClientContext.Instance["Email"];
            accountStatementData.MSISDN = MSISDN;
            //Call PDF generation service
            using (DocumentsGeneratorService.DocumentsGeneratorServiceClient client = new DocumentsGeneratorService.DocumentsGeneratorServiceClient())
            {
                var docGenerationResponse = client.AccountStatementPDF(accountStatementData);
                if (docGenerationResponse.Response != null && docGenerationResponse.Response.IsSuccess)
                {
                    generatedSuccessfully = docGenerationResponse.Response.IsSuccess;
                    //Set docID to be sent in notification
                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("DocumentId", docGenerationResponse.DocumentId);

                }
            }
            return generatedSuccessfully;
        }
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
    }
    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }
}
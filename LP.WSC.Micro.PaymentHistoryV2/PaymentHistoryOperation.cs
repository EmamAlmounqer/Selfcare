using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.PaymentHistoryV2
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
            foreach (Core.wsPaymentGateWay.PaymentTransaction item in PaymentHistoryObj._PaymentHistory(creditCardIDs, FromDate, ToDate))
            {
                if (Convert.ToDouble(item.Amount) > 0)
                {
                    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                    transaction.ServiceTypeDetails = null;
                    transaction.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.TransactionDateTime).ToUniversalTime().ToString()));
                    transaction.Amount = Convert.ToDouble(item.Amount);
                    if (item.PaymentService == Core.wsPaymentGateWay.Services.OneTimeRecharge)
                    {
                        transaction.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
                        transaction.PaymentMethod = ePaymentMethod.CreditCard.ToString();
                        TotalAmount += Convert.ToDouble(item.Amount);
                    }
                    else if (item.PaymentService == Core.wsPaymentGateWay.Services.ThresholdRecharge)
                    {
                        transaction.Amount = Convert.ToDouble(item.Amount);
                        transaction.PaymentMethod = ePaymentMethod.CreditCard.ToString();
                        transaction.ServiceType = ePaymentMethodServiceType.AutomaticRecharge.ToString();
                        TotalAmount += Convert.ToDouble(item.Amount);
                        transaction.ServiceTypeDetails = null;
                    }
                    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) && transaction.ServiceTypeDetails?.Value != 0)
                        Response.PaymentTransaction.Add(transaction);
                }
            }
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();

                    List<PlanServices.SubscriptionPaymentsHistory> SubscriptionHistory = new List<PlanServices.SubscriptionPaymentsHistory>();
                    PaymentHistoryV2.PlanServices.ResultCode Result = client.GetSubscriptionsPaymentHistory(MSISDN, FromDate, ToDate, out SubscriptionHistory);
                    if (Result.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        SubscriptionHistory = SubscriptionHistory.Where(p => p.BalanceConsumption > 0 || p.CreditCardConsumption > 0).ToList();
                        foreach (PlanServices.SubscriptionPaymentsHistory item in SubscriptionHistory)
                        {
                            string GroupingKey = Guid.NewGuid().ToString();
                            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                            transaction.ServiceType = ePaymentMethodServiceType.Plans.ToString();
                            transaction.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.PaymentDate).ToUniversalTime().ToString()));
                            TotalAmount = TotalAmount + Convert.ToDouble(item.BalanceConsumption + item.CreditCardConsumption);
                            if (item.Services.Count == 1 && (item.Action.ToLower() == SREPaymentActions.DirectSubscribe || item.Action.ToLower() == SREPaymentActions.Subscribe))
                            {
                                PlanServices.Service plan = item.Services.FirstOrDefault();
                                if (plan.IsBooster)
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Booster.ToString();
                                }
                                else if (plan.ServiceType.ToString().ToLower().Contains("rom"))
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
                                }
                                transaction.ServiceTypeDetails = new ServiceTypeDetails();
                                transaction.ServiceTypeDetails.Name = plan.CustomerServiceName;
                                transaction.ServiceTypeDetails.Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString();
                                transaction.ServiceTypeDetails.Value = plan.InitialValue;
                                transaction.ServiceTypeDetails.Unit = plan.MeasurementUnit.ToString();
                                if (plan.InitialValue > 0 && plan.MeasurementUnit.ToString().ToUpper() == "BYTES")
                                {
                                    transaction.ServiceTypeDetails.Value = GetSizeType(plan.InitialValue).Size;
                                    transaction.ServiceTypeDetails.Unit = GetSizeType(plan.InitialValue).Type;
                                }

                                if (item.BalanceConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.Balance.ToString();
                                }
                                if (item.CreditCardConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.CreditCard.ToString();
                                }
                            }
                            else if (item.Services.Count >= 1 && (item.Action.ToLower() == SREPaymentActions.Subscribe || item.Action.ToLower() == SREPaymentActions.Renew))
                            {

                                if (item.BalanceConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.Balance.ToString();
                                }
                                if (item.CreditCardConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.CreditCard.ToString();
                                }
                            }
                            else if (item.Action.ToLower() == SREPaymentActions.HibernateCharge || item.Action.ToLower() == SREPaymentActions.PauseCharging)
                            {
                                transaction.ServiceType = ePaymentMethodServiceType.HibernateCharge.ToString();
                                if (item.BalanceConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.Balance.ToString();
                                }
                                if (item.CreditCardConsumption > 0)
                                {
                                    transaction.PaymentMethod = ePaymentMethod.CreditCard.ToString();
                                }
                            }

                            if (item.BalanceConsumption > 0 && item.CreditCardConsumption > 0)
                            {
                                Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.BalanceConsumption), Datetime = transaction.Datetime, PaymentMethod = ePaymentMethod.Balance.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                                Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.CreditCardConsumption), Datetime = transaction.Datetime, PaymentMethod = ePaymentMethod.CreditCard.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                            }
                            else
                            {
                                transaction.Amount = Convert.ToDouble(item.BalanceConsumption + item.CreditCardConsumption);
                                Response.PaymentTransaction.Add(transaction);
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

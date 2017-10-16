using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace LP.WSC.Micro.PaymentHistory
{
    public class PaymentHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private const string PaymentMethodVoucher = "Voucher";
        private const string PaymentMethodCreditTransfer = "CreditTransfer";
        private const string PaymentMethodCreditCard = "CreditCard";
        private const string PaymentMethodBalance = "Balance";
        private const string ServiceTypeAutomaticRecharge = "AutomaticRecharge";
        private const string ServiceTypeRecharge = "Recharge";
        private const string ServiceTypePlans = "Plans";
        private const string ServiceTypeBosster = "Booster";

        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string serviceTypes = System.Configuration.ConfigurationManager.AppSettings["serviceTypes"];
        //public PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        //{
        //    PaymentTransactionsLogs Response = new PaymentTransactionsLogs();
        //    Response.PaymentTransaction = new List<LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions>();
        //    string Email = string.Empty;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        Email = ClientContext.Instance["Email"].Trim();
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
        //        if (number == null)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //            return Response;
        //        }
        //    }

        //    //  MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    DateTime FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));
        //    DateTime ToDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
        //    ToDate = ToDate.AddDays(1);
        //    //System.TimeSpan diff = DateTime.ParseExact(ToDate.ToString(DATE_TIME_FORMAT), DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(FromDate.ToString(DATE_TIME_FORMAT), DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
        //    //if (diff.Days > 90)
        //    //{
        //    //    Response.Response = (new ValidationMsg())[ResponseCode.TimeSpanLesThn3Mnth].Result;
        //    //}
        //    PaymentHistory PaymentHistoryObj = new PaymentHistory();
        //    string responseCode = "-1";
        //    UserAccountHistoryResponse userAccountHistoryResponse = PaymentHistoryObj.GetPaymentAccountHistory(new LP.WSC.NobillCommunicator.UserAccountHistoryRequest() { eventType = eEventType.all, fromDate = FromDate, toDate = ToDate, MSISDN = MSISDN });
        //    double TotalAmount = 0;

        //    AvailablePlansResponse response = null;
        //    using (GetPlans.SCGetPlansClient client = new GetPlans.SCGetPlansClient())
        //    {
        //        string SecTokn = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
        //        string UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
        //        string LoginId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
        //        string SessionId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionId"] ?? "";

        //        using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
        //        {
        //            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
        //            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
        //            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
        //            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionId", SessionId);
        //            response = client.GetAvailablePlans(string.Empty, serviceTypes);
        //        }
        //    }

        //    foreach (LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory item in userAccountHistoryResponse.userAccountHistories)
        //    {
        //        if (Convert.ToDouble(item.amountField) > 0)
        //        {
        //            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
        //            transaction.ServiceTypeDetails = new ServiceTypeDetails();
        //            transaction.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.eventDateTimeField ?? "00/00/00").ToUniversalTime().ToString()));

        //            if (item.adjustmentTypeField == "voucher")
        //            {
        //                transaction.PaymentMethod = PaymentMethodVoucher;
        //                transaction.ServiceType = ServiceTypeRecharge;
        //                transaction.ServiceTypeDetails = null;
        //                transaction.Amount = Convert.ToDouble(item.amountField);
        //                TotalAmount += Convert.ToDouble(item.amountField);
        //            }
        //            else if (item.adjustmentReasonField == "Credit_Transfer" && Convert.ToDouble(item.amountField) < 0)
        //            {
        //                transaction.PaymentMethod = PaymentMethodCreditTransfer;
        //                transaction.Amount = Convert.ToDouble(item.amountField);
        //                transaction.ServiceTypeDetails = null;
        //                TotalAmount += Convert.ToDouble(item.amountField);
        //            }
        //            else if (item.adjustmentReasonField == "Amount_From_Card")
        //            {
        //                if (!string.IsNullOrEmpty(item.eventTypeField) && item.eventTypeField.ToLower() == "plans")
        //                {
        //                    if (response.Response.Code == 8 && response.AvailablePlans != null)
        //                    {
        //                        foreach (PurchasablePlan plan in response.AvailablePlans)
        //                        {
        //                            if (item.ServiceTypeDetails.Name == plan.Name)
        //                            {
        //                                item.ServiceTypeDetails.Type = plan.Type;
        //                                item.ServiceTypeDetails.Value = plan.Value;
        //                                item.ServiceTypeDetails.Unit = plan.Unit;
        //                                if (!string.IsNullOrEmpty(plan.Unit) && plan.Value > 0 && plan.Unit.ToUpper() == "BYTES")
        //                                {
        //                                    item.ServiceTypeDetails.Value = GetSizeType(plan.Value).Size;
        //                                    item.ServiceTypeDetails.Unit = GetSizeType(plan.Value).Type;
        //                                }
        //                            }
        //                        }
        //                    }
        //                    transaction.ServiceType = ServiceTypePlans;

        //                }
        //                else
        //                {
        //                    transaction.ServiceType = ServiceTypeRecharge;
        //                }
        //                transaction.Amount = Convert.ToDouble(item.amountField);
        //                transaction.PaymentMethod = PaymentMethodCreditCard;

        //                transaction.ServiceTypeDetails.Name = item.ServiceTypeDetails.Name;
        //                transaction.ServiceTypeDetails.Type = item.ServiceTypeDetails.Type;
        //                transaction.ServiceTypeDetails.Unit = item.ServiceTypeDetails.Unit;
        //                transaction.ServiceTypeDetails.Value = item.ServiceTypeDetails.Value;
        //                if (item.ServiceTypeDetails.Name == null)
        //                {
        //                    transaction.ServiceTypeDetails = null;
        //                }
        //                TotalAmount += Convert.ToDouble(item.amountField);
        //            }
        //            //else if (item.eventTypeField == "Plans")
        //            //{
        //            //    transaction.Amount = Convert.ToDouble(item.amountField);
        //            //    transaction.PaymentMethod = PaymentMethodCreditCard;
        //            //    transaction.ServiceType = ServiceTypeRecharge;
        //            //    TotalAmount += Convert.ToDouble(item.amountField);
        //            //    CountOfTransactions += 1;

        //            //}
        //            else if (item.adjustmentReasonField == "Automatic_Recharge_From_Card")
        //            {
        //                transaction.Amount = Convert.ToDouble(item.amountField);
        //                transaction.PaymentMethod = PaymentMethodCreditCard;
        //                transaction.ServiceType = ServiceTypeAutomaticRecharge;
        //                transaction.ServiceTypeDetails = null;
        //                TotalAmount += Convert.ToDouble(item.amountField);
        //            }
        //            if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) && transaction.ServiceTypeDetails?.Value != 0)
        //                Response.PaymentTransaction.Add(transaction);
        //        }
        //    }
        //    int totalOfMonths = (((ToDate.Year - FromDate.Year) * 12) + ToDate.Month - FromDate.Month) == 0 ? 1 : (((ToDate.Year - FromDate.Year) * 12) + ToDate.Month - FromDate.Month);
        //    Response.SpendingAverage = Math.Round((double)TotalAmount / totalOfMonths, 2);

        //    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return Response;
        //}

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
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            string responseCode = "-1";
#pragma warning restore CS0219 // Variable is assigned but its value is never used
            Response = PaymentHistoryObj.GetSpendingTransactions(fromDate, toDate, MSISDN);
            // if (Response != null)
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
         
            DateTime FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));
            DateTime ToDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
            ToDate = ToDate.AddDays(1);
            //System.TimeSpan diff = DateTime.ParseExact(ToDate.ToString(DATE_TIME_FORMAT), DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(FromDate.ToString(DATE_TIME_FORMAT), DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
            //if (diff.Days > 90)
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.TimeSpanLesThn3Mnth].Result;
            //}
            PaymentHistory PaymentHistoryObj = new PaymentHistory();
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            string responseCode = "-1";
#pragma warning restore CS0219 // Variable is assigned but its value is never used
            //UserAccountHistoryResponse userAccountHistoryResponse = PaymentHistoryObj.GetPaymentAccountHistory(new LP.WSC.NobillCommunicator.UserAccountHistoryRequest() { eventType = eEventType.all, fromDate = FromDate, toDate = ToDate, MSISDN = MSISDN });
            double TotalAmount = 0;
            List<int> creditCardIDs = new List<int>();
            using (WSCEntities db = new WSCEntities())
            {
                creditCardIDs = db.UserCreditCard.Where(p=>p.RegID==regId).Select(x => x.CreditID).ToList();

            }
            // foreach (LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory item in userAccountHistoryResponse.userAccountHistories)
            foreach (Core.wsPaymentGateWay.PaymentTransaction item in PaymentHistoryObj._PaymentHistory(creditCardIDs, FromDate, ToDate))
            {

                if (Convert.ToDouble(item.Amount) > 0)
                {
                    
                    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                    transaction.ServiceTypeDetails = null;
                    transaction.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.TransactionDateTime).ToUniversalTime().ToString()));
                    transaction.Amount =Convert.ToDouble(item.Amount);
                    //if (item.adjustmentTypeField == "voucher")
                    //{
                    //    transaction.PaymentMethod = PaymentMethodVoucher;
                    //    transaction.ServiceType = ServiceTypeRecharge;
                    //    transaction.ServiceTypeDetails = null;
                    //    transaction.Amount = Convert.ToDouble(item.amountField);
                    //    TotalAmount += Convert.ToDouble(item.amountField);
                    //}
                    //else if (item.adjustmentReasonField == "Credit_Transfer" && Convert.ToDouble(item.amountField) < 0)
                    //{
                    //    transaction.PaymentMethod = PaymentMethodCreditTransfer;
                    //    transaction.Amount = Convert.ToDouble(item.amountField);
                    //    transaction.ServiceTypeDetails = null;
                    //    TotalAmount += Convert.ToDouble(item.amountField);
                    //}
                    //if (item.PaymentService == Core.wsPaymentGateWay.Services.PLAN_SUBSCRIPTION)
                    //{
                    //    try
                    //    {
                    //        if (!string.IsNullOrEmpty(item.OrderDescription))
                    //        {
                    //            string[] PlansName = item.OrderDescription.Split('-');
                    //            if (PlansName.Length == 1)
                    //            {
                    //                for (int i = 0; i < PlansName.Length; i++)
                    //                {
                    //                    foreach (PurchasablePlan plan in response.AvailablePlans)
                    //                    {
                    //                        if (PlansName[i] == plan.Name)
                    //                        {
                    //                            transaction.ServiceTypeDetails = new ServiceTypeDetails();
                    //                            transaction.ServiceTypeDetails.Name = plan.Name;
                    //                            transaction.ServiceTypeDetails.Type = plan.Type;
                    //                            transaction.ServiceTypeDetails.Value = plan.Value;
                    //                            transaction.ServiceTypeDetails.Unit = plan.Unit;
                    //                            if (!string.IsNullOrEmpty(plan.Unit) && plan.Value > 0 && plan.Unit.ToUpper() == "BYTES")
                    //                            {
                    //                                transaction.ServiceTypeDetails.Value = GetSizeType(plan.Value).Size;
                    //                                transaction.ServiceTypeDetails.Unit = GetSizeType(plan.Value).Type;
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //    catch { }
                    //    transaction.ServiceType = ServiceTypePlans;
                    //    transaction.PaymentMethod = PaymentMethodCreditCard;
                    //    TotalAmount += Convert.ToDouble(item.Amount);
                    //}

                    if ( item.PaymentService == Core.wsPaymentGateWay.Services.OneTimeRecharge)
                    {
                        transaction.ServiceType = ServiceTypeRecharge;
                        transaction.PaymentMethod = PaymentMethodCreditCard;
                        TotalAmount += Convert.ToDouble(item.Amount);
                    }
                    //else if (item.eventTypeField == "Plans")
                    //{
                    //    transaction.Amount = Convert.ToDouble(item.amountField);
                    //    transaction.PaymentMethod = PaymentMethodCreditCard;
                    //    transaction.ServiceType = ServiceTypeRecharge;
                    //    TotalAmount += Convert.ToDouble(item.amountField);
                    //    CountOfTransactions += 1;
                    //}
                    else if ( item.PaymentService == Core.wsPaymentGateWay.Services.ThresholdRecharge )
                    {
                        transaction.Amount = Convert.ToDouble(item.Amount);
                        transaction.PaymentMethod = PaymentMethodCreditCard;
                        transaction.ServiceType = ServiceTypeAutomaticRecharge;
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
                    VMSA.Common.ErrorHandling.ResultCode Result = client.GetSubscriptionsPaymentHistory(MSISDN, FromDate, ToDate, out SubscriptionHistory);
                    if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                    {

                    
                        SubscriptionHistory = SubscriptionHistory.Where(p => p.BalanceConsumption > 0 || p.CreditCardConsumption > 0).ToList();
                        foreach (PlanServices.SubscriptionPaymentsHistory item in SubscriptionHistory)
                        {
                            string GroupingKey = Guid.NewGuid().ToString();
                            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                            transaction.ServiceType = ServiceTypePlans;
                            transaction.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.PaymentDate).ToUniversalTime().ToString()));
                            TotalAmount = TotalAmount + Convert.ToDouble(item.BalanceConsumption + item.CreditCardConsumption);
                            if (item.Services.Count == 1)
                            {
                                PlanServices.Service plan = item.Services.FirstOrDefault();
                                if (plan.IsBooster)
                                {
                                    transaction.ServiceType = ServiceTypeBosster;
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
                                    transaction.PaymentMethod = PaymentMethodBalance;
                                }
                                if (item.CreditCardConsumption > 0)
                                {
                                    transaction.PaymentMethod = PaymentMethodCreditCard;
                                }
                            }
                            else
                            {

                                if (item.BalanceConsumption > 0)
                                {
                                    transaction.PaymentMethod = PaymentMethodBalance;
                                }
                                if (item.CreditCardConsumption > 0)
                                {
                                    transaction.PaymentMethod = PaymentMethodCreditCard;
                                }
                            }
                            if (item.BalanceConsumption > 0 && item.CreditCardConsumption > 0)
                            {
                                Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.BalanceConsumption), Datetime = transaction.Datetime, PaymentMethod = PaymentMethodBalance, ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                                Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Convert.ToDouble(item.CreditCardConsumption), Datetime = transaction.Datetime, PaymentMethod = PaymentMethodCreditCard, ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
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

            int totalOfMonths = (((ToDate.Year - FromDate.Year) * 12) + ToDate.Month - FromDate.Month) == 0 ? 1 : (((ToDate.Year - FromDate.Year) * 12) + ToDate.Month - FromDate.Month);
            Response.SpendingAverage = Math.Round((double)TotalAmount / totalOfMonths, 2);

            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }




    private SizeType GetSizeType(double byteCount)
    {
        SizeType data = new SizeType() { Type = "GB", Size = 0 };
        string size = "0 Bytes";
        size = String.Format("{0:000.00}", byteCount / 1048576.0) + " MB";
        data.Size = Convert.ToDouble(String.Format("{0:000.00}", byteCount / 1048576.0));
        data.Type = "MB";
        return data;
    }

    public static T Deserialize<T>(string json)
    {
        T obj = Activator.CreateInstance<T>();
        MemoryStream ms = new MemoryStream(Encoding.Unicode.GetBytes(json));
        DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
        obj = (T)serializer.ReadObject(ms);
        ms.Close();
        return obj;
    }

}
public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }
}

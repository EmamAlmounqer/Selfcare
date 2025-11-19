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
using System.ComponentModel;
using System.Reflection;
using RestSharp;
using System.Configuration;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using Newtonsoft.Json;
using Vertica.Data.VerticaClient;
using System.Data.SqlClient;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.wsPaymentGateWay;

namespace LP.WSC.Micro.PaymentHistory.V2.API
{
    public class PaymentHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private int GetFromDateBefore = int.Parse(System.Configuration.ConfigurationManager.AppSettings["GetFromDateBefore"] ?? "0");
        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {
            GetSpendingTransactionResponse Response = new GetSpendingTransactionResponse();
            Response.SpendingTransactions = new List<DataContract.PaymentHistoryV2.GetSpendingTransactions>();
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
            PaymentTransactionsLogs transactions = _GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
            //Response = PaymentHistoryObj.GetSpendingTransactions(fromDate, toDate, MSISDN);
            foreach (DataContract.PaymentHistoryV2.PaymentTransactions trans in transactions.PaymentTransaction)
            {
                if (trans.Amount < 0)
                {
                    Response.SpendingTransactions.Add(new DataContract.PaymentHistoryV2.GetSpendingTransactions { Amount = trans.Amount * -1, SpendingEventDatetime = trans.Datetime, SpendingEventType = trans.ServiceType });
                }
            }
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

        public PaymentTransactionsLogs _GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            DateTime UserActivationDateTime = DateTime.Now;
            bool AllowAdd = true;
            string _method;
            var paymentgateway = new PaymentGateWayAPIs();
            PaymentTransactionsLogs Response = new PaymentTransactionsLogs();
            Response.PaymentTransaction = new List<LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions>();
            string Email = string.Empty;
            Booked_Numbers number;
            Booked_Numbers parentNumber;
            List<DWH_Events> DWH_events;
            List<int> DWH_Events_IDs;
            List<OneTimeRechargeByCardLog> Recharges;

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
                    number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.BookingStatus == 1);
                    if (number == null)
                    {
                        Access accessrecord = db.Access.FirstOrDefault(a => a.Booked_Numbers.BookedNumber == MSISDN && a.AccessTypeID == 1);

                        if (accessrecord != null)
                        {
                            number = accessrecord.Booked_Numbers;
                            number.IsPrimary = false;
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                            return Response;
                        }
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                parentNumber = number.Access.FirstOrDefault(x => x.AccessTypeID == 1)?.Registration.Booked_Numbers.FirstOrDefault(p => p.IsPrimary);
                if (parentNumber == null)
                {
                    var customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == number.RegId);

                    if (customerAgeRange != null)
                    {
                        parentNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == customerAgeRange.MainRegId && x.BookedNumber != MSISDN && x.IsPrimary == true && x.BookingStatus == 1 && x.ReservationStatus == 3);
                    }
                }

                //using (WSCEntities db = new WSCEntities())
                //{
                //    number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                //    if (number == null)
                //    {
                //        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                //        return Response;
                //    }
                //}

                //string accountNumber = subscribtionDetails.account_number;
                SubscribtionData subscribtionDetails = null;
                int NobillResult = NobillCustomerDetails.GetSubscribtionData(number.BookedNumber, out subscribtionDetails);

                if (NobillResult == 0)
                {
                    string accountNumber = subscribtionDetails.account_number;
                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsITGMAConnection") ?? "false"))
                    {
                        using (ITGMAActivationService.ActivationServiceClient Client = new ITGMAActivationService.ActivationServiceClient())
                        {

                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                Client.ClientCredentials.UserName.UserName = _activationUsername;
                                Client.ClientCredentials.UserName.Password = _activationPassword;
                            }

                            try
                            {
                                UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                                Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Response;
                            }
                        }
                    }
                    else
                    {
                        ActivationService.ActivationServiceClient Client = new ActivationService.ActivationServiceClient();
                        try
                        {
                            UserActivationDateTime = Client.GetActivationDateByAccountNo(accountNumber) ?? DateTime.MinValue;
                            //UserActivationDateTime = /*ActivationDetails.ActivationDate;*/ new DateTime(ActivationDetails.ActivationDate.Year, ActivationDetails.ActivationDate.Month, ActivationDetails.ActivationDate.Day, ActivationDetails.ActivationDate.Hour, ActivationDetails.ActivationDate.Minute, ActivationDetails.ActivationDate.Second, ActivationDetails.ActivationDate.Kind);


                        }
                        catch
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                            Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Response;
                        }
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Response;
                }

            }
            DateTime FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));
            DateTime ToDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
            ToDate = ToDate.AddDays(1);
            PaymentHistory PaymentHistoryObj = new PaymentHistory();
            if (ToDate < UserActivationDateTime)
            {

                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            if (FromDate < UserActivationDateTime)
            {
                FromDate = UserActivationDateTime;
                using (WSCEntities db = new WSCEntities())
                {
                    var servicePayment = db.ServicePayment.Where(x => x.RegId == regId && x.IsConfirmed == true).OrderBy(x => x.ID).FirstOrDefault();
                    if (servicePayment != null && servicePayment.CreationDate < UserActivationDateTime)
                    {
                        FromDate = servicePayment.CreationDate.AddMinutes(GetFromDateBefore != 0 ? (GetFromDateBefore * -1) : 0);
                    }
                }
            }
            // FromDate = DateTime.Now.AddDays(-1);
            double TotalAmount = 0;
            List<int> creditCardIDs = new List<int>();
            List<int> parentcreditCardIDs = new List<int>();
            using (WSCEntities db = new WSCEntities())
            {
                creditCardIDs = db.UserCreditCard.Where(p => p.RegID == regId).Select(x => x.CreditID).ToList();
                if (parentNumber != null)
                    parentcreditCardIDs = db.UserCreditCard.Where(p => p.RegID == parentNumber.RegId).Select(x => x.CreditID).ToList();
                DWH_events = db.DWH_Events.Where(p => p.IncludedInPaymentHistory == true).ToList();
                DWH_Events_IDs = DWH_events.Select(e => e.dev_event_id).ToList();
                Recharges = db.OneTimeRechargeByCardLog.Include("ServicePayment").Where(r => r.MSISDN == MSISDN && r.Status == 3).ToList();

            }

            //#region Recharges History
            ////if (!number.IsPrimary || number.ProductCode != "1")
            ////{
            //foreach (var recharge in Recharges)
            //{
            //    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
            //    transaction.ServiceTypeDetails = null;
            //    transaction.Datetime = Convert.ToDateTime(recharge.CreationDate).ToWSCFormat();

            //    transaction.Amount = Convert.ToDouble(recharge.ServicePayment.Amount);
            //    transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
            //    transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
            //    transaction.ServiceType = GetEnumDescription((ePaymentGatewayMethodServiceType)ePaymentGatewayMethodServiceType.OneTimeRecharge);
            //    TotalAmount += Convert.ToDouble(recharge.ServicePayment.Amount);
            //    transaction.ServiceTypeDetails = null;

            //    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) /*&& transaction.ServiceTypeDetails?.Value != 0*/)
            //        Response.PaymentTransaction.Add(transaction);
            //}
            ////}
            //#endregion Recharges History



            #region Payment History
            List<Core.wsPaymentGateWay.PaymentTransaction> paymentTransactions = new List<Core.wsPaymentGateWay.PaymentTransaction>();
            //CustomerMigrationDetails customerMigrationDetails = new CustomerMigrationDetails();
            //using (WSCEntities db = new WSCEntities())
            //{
            //    customerMigrationDetails = db.CustomerMigrationDetails.FirstOrDefault(x => x.RegId == number.RegId && x.MSISDN == number.BookedNumber);
            //}
            //if (customerMigrationDetails != null)
            //{
            //    string AccountID = number.CRMAccountID ?? user.AccountNumber;
            //    if (!string.IsNullOrEmpty(customerMigrationDetails.PreviousCRMAccountID))
            //    {
            //        AccountID = customerMigrationDetails.PreviousCRMAccountID;
            //    }

            //    var oldAccount = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(AccountID, FromDate, ToDate).ToList();
            //    if (oldAccount != null && oldAccount.Count > 0)
            //    {
            //        paymentTransactions.AddRange(oldAccount);
            //    }
            //    if (!string.IsNullOrEmpty(customerMigrationDetails.NewCRMAccountID) && customerMigrationDetails.NewCRMAccountID != AccountID)
            //    {
            //        var newAccount = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(customerMigrationDetails.NewCRMAccountID, FromDate, ToDate).ToList();
            //        if (newAccount != null && newAccount.Count > 0)
            //        {
            //            paymentTransactions.AddRange(newAccount);
            //        }
            //    }

            //}
            //else
            //{
            paymentTransactions = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(/*creditCardIDs, */number.CRMAccountID ?? user.AccountNumber, FromDate, ToDate).ToList();
            //}

            foreach (Core.wsPaymentGateWay.PaymentTransaction item in paymentTransactions)
            {
                LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(item.CardID);
                if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                else _method = ePaymentTypes.ApplePay.ToString();

                if (item.CardType.ToLower() == "knet")
                    _method = "KNET";
                if (item.CardType.ToLower() == "shop_payment")
                    _method = "Cash";
                if (Convert.ToDouble(item.Amount) > 0)
                {
                    //if (number.IsPrimary || (item.PaymentService != Core.wsPaymentGateWay.Services.OneTimeRecharge && item.PaymentService != Core.wsPaymentGateWay.Services.TOPUP && item.PaymentService != Core.wsPaymentGateWay.Services.RecurrentRecharge))
                    //{
                    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                    transaction.ServiceTypeDetails = null;
                    transaction.Datetime = Convert.ToDateTime(item.TransactionDateTime).ToWSCFormat();
                    //transaction.Amount = Convert.ToDouble(item.Amount);
                    //if (item.PaymentService == Core.wsPaymentGateWay.Services.OneTimeRecharge)
                    //{
                    //    transaction.Amount = Convert.ToDouble(item.Amount);
                    //    transaction.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
                    //    transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                    //    transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
                    //    TotalAmount += Convert.ToDouble(item.Amount);
                    //    transaction.ServiceTypeDetails = null;
                    //}
                    //else if (item.PaymentService == Core.wsPaymentGateWay.Services.ThresholdRecharge)
                    //{
                    //    transaction.Amount = Convert.ToDouble(item.Amount);
                    //    transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                    //    transaction.ServiceType = ePaymentMethodServiceType.AutomaticRecharge.ToString();
                    //    transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
                    //    TotalAmount += Convert.ToDouble(item.Amount);
                    //    transaction.ServiceTypeDetails = null;
                    //}
                    //else
                    //{
                    //{
                    //    transaction.Amount = Convert.ToDouble(item.Amount);
                    //    transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                    //    transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
                    //    transaction.ServiceType = ePaymentMethodServiceType.Other.ToString();
                    //    TotalAmount += Convert.ToDouble(item.Amount);
                    //    transaction.ServiceTypeDetails = null;
                    foreach (var detail in item.PaymentItems)
                    {
                        if (number.IsPrimary)
                        {
                            if (detail.Amount != 0)
                            {
                                transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                                transaction.Datetime = Convert.ToDateTime(item.TransactionDateTime).ToWSCFormat();
                                decimal decimalAmount = detail.Amount / (decimal)(10 + Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["VAT"])) * 10;
                                transaction.Amount = Convert.ToDouble(decimalAmount);
                                transaction.PaymentMethod = _method;//Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
                                transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();

                                if (item.CardType.ToLower() == "knet")
                                    transaction.CardType = "KNET";
                                else
                                    transaction.CardType = item.CardType;


                                transaction.CardNumber = "4111111111111111";


                                if (detail.ServiceType.ToString() == "ESIM_PRICE")
                                    transaction.ServiceType = "ESIM_PRICE";
                                else if (detail.ServiceType.ToString() == "QUICK_RECHARGE")
                                    transaction.ServiceType = "QUICK_RECHARGE";
                                else
                                    transaction.ServiceType = GetEnumDescription((ePaymentGatewayMethodServiceType)detail.ServiceType);
                                TotalAmount += Convert.ToDouble(decimalAmount);
                                transaction.ServiceTypeDetails = null;
                                transaction.CardType = item.CardType;
                                transaction.CardNumber = item.CardNumber;

                                if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) /*&& transaction.ServiceTypeDetails?.Value != 0*/)
                                    Response.PaymentTransaction.Add(transaction);
                            }
                        }
                        else
                        {
                            if (detail.ExtraDetails == number.BookedNumber && (detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.RECURRENT_TOP_UP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE))
                            {
                                if (detail.Amount != 0 && !(detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE && parentNumber != null))
                                {
                                    transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                                    transaction.Datetime = Convert.ToDateTime(item.TransactionDateTime).ToWSCFormat();
                                    decimal decimalAmount = detail.Amount / (decimal)(10 + Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["VAT"])) * 10;
                                    transaction.Amount = Convert.ToDouble(decimalAmount);//Convert.ToDouble(detail.Amount / (decimal)10.5 * 10);
                                    transaction.PaymentMethod = _method;
                                    if (detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE)
                                        transaction.TransactionGroupingKey = UIGroupingKey.Received.ToString();
                                    else
                                        transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
                                    if (item.CardType.ToLower() == "knet")
                                        transaction.CardType = "KNET";
                                    else
                                        transaction.CardType = item.CardType;
                                    transaction.CardNumber = "4111111111111111";
                                    transaction.ServiceType = GetEnumDescription((ePaymentGatewayMethodServiceType)detail.ServiceType);
                                    TotalAmount += Convert.ToDouble(decimalAmount);
                                    transaction.ServiceTypeDetails = null;
                                    transaction.CardType = item.CardType;
                                    transaction.CardNumber = item.CardNumber;

                                    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) /*&& transaction.ServiceTypeDetails?.Value != 0*/)
                                        Response.PaymentTransaction.Add(transaction);
                                }
                            }
                        }
                    }
                    //}
                }
                //}
            }
            if (parentNumber != null)
            {
                List<Core.wsPaymentGateWay.PaymentTransaction> parentPaymentTransactions = new List<Core.wsPaymentGateWay.PaymentTransaction>();
                CustomerMigrationDetails ParentcustomerMigrationDetails = new CustomerMigrationDetails();
                using (WSCEntities db = new WSCEntities())
                {
                    ParentcustomerMigrationDetails = db.CustomerMigrationDetails.FirstOrDefault(x => x.MSISDN == parentNumber.BookedNumber);
                }
                if (ParentcustomerMigrationDetails != null)
                {
                    string AccountID = parentNumber.CRMAccountID ?? user.AccountNumber;
                    if (!string.IsNullOrEmpty(ParentcustomerMigrationDetails.PreviousCRMAccountID))
                    {
                        AccountID = ParentcustomerMigrationDetails.PreviousCRMAccountID;
                    }

                    var oldAccount = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(AccountID, FromDate, ToDate).ToList();
                    if (oldAccount != null && oldAccount.Count > 0)
                    {
                        parentPaymentTransactions.AddRange(oldAccount);
                    }
                    if (!string.IsNullOrEmpty(ParentcustomerMigrationDetails.NewCRMAccountID) && ParentcustomerMigrationDetails.NewCRMAccountID != AccountID)
                    {
                        var newAccount = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(ParentcustomerMigrationDetails.NewCRMAccountID, FromDate, ToDate).ToList();
                        if (newAccount != null && newAccount.Count > 0)
                        {
                            parentPaymentTransactions.AddRange(newAccount);
                        }
                    }

                }
                else
                {
                    parentPaymentTransactions = PaymentHistoryObj.GetPaymentTransactionsAllStatusesWithDetailsByUID(/*creditCardIDs, */parentNumber.CRMAccountID ?? user.AccountNumber, FromDate, ToDate).ToList();
                }

                foreach (Core.wsPaymentGateWay.PaymentTransaction item in parentPaymentTransactions)
                {
                    //LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(item.CardID);
                    //if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = "CreditCard";
                    //else _method = ePaymentTypes.ApplePay.ToString();

                    if (Convert.ToDouble(item.Amount) > 0)
                    {
                        //if (number.IsPrimary || (item.PaymentService != Core.wsPaymentGateWay.Services.OneTimeRecharge && item.PaymentService != Core.wsPaymentGateWay.Services.TOPUP && item.PaymentService != Core.wsPaymentGateWay.Services.RecurrentRecharge))
                        //{
                        LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                        transaction.ServiceTypeDetails = null;
                        transaction.Datetime = Convert.ToDateTime(item.TransactionDateTime).ToWSCFormat();

                        foreach (var detail in item.PaymentItems)
                        {

                            if (detail.ExtraDetails == number.BookedNumber && (detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.RECURRENT_TOP_UP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP || detail.ServiceType == Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE))
                            {
                                if (detail.Amount != 0)
                                {
                                    decimal decimalAmount = detail.Amount / (decimal)(10 + Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["VAT"])) * 10;
                                    transaction.Amount = Convert.ToDouble(decimalAmount);
                                    transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.Wallet.ToString();
                                    transaction.TransactionGroupingKey = UIGroupingKey.Received.ToString();
                                    transaction.ServiceType = GetEnumDescription((ePaymentGatewayMethodServiceType)ePaymentGatewayMethodServiceType.FAMILY_ALLOWANCE);
                                    transaction.CardType = "VISA";
                                    transaction.CardNumber = "4111111111111111";
                                    TotalAmount += Convert.ToDouble(decimalAmount);
                                    transaction.ServiceTypeDetails = null;

                                    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod) /*&& transaction.ServiceTypeDetails?.Value != 0*/)
                                        Response.PaymentTransaction.Add(transaction);
                                }
                            }

                        }
                        //}
                    }
                    //}
                }
            }
            #endregion

            #region Plans & Subscriptions

            using (POPlanServices client = new POPlanServices())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                    ResultCode resultCode = new ResultCode();
                    List<SubscriptionActionHistory> SubscriptionsActionHistory = client.GetSubscriptionActionHistory(MSISDN, FromDate, ToDate, true, true, out resultCode);
                    List<Service> AvailableServices = client.GetServices(new ServiceRequest
                    {
                        ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG,eServiceChargingType.Booster, eServiceChargingType.ConsumptionBasedOnetime,
                                                                                            eServiceChargingType.ConsumptionBasedRenewable, eServiceChargingType.DoublePlanCVMPromotion,
                                                                                              eServiceChargingType.DoublePlanPromotion, eServiceChargingType.InternationalPAYG,
                                                                                                eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other,
                                                                                                eServiceChargingType.PausePlan,
                                                                                                eServiceChargingType.Promotion, eServiceChargingType.RenewableBundle,
                                                                                                eServiceChargingType.RoamingPAYG, eServiceChargingType.SharedData,
                                                                                                eServiceChargingType.StandaloneRenewable }
                    }, out resultCode);
                    var CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, int.Parse(number.ProductCode), out resultCode);
                    SubscriptionsActionHistory = SubscriptionsActionHistory.OrderByDescending(p => p.ActionDateTime).Where(p => p.PaymentHistory.Count > 0).ToList();
                    List<ServicePayment> paymnetdetails = db.ServicePayment.Where(x => x.RegId == regId).ToList();

                    //This check is only to prevent fetching the record from SRE if the account already completed the first onboarding with an auth payment, but the capture payment failed afterward.

                    if (! (paymnetdetails.Any(x => x.ServiceId == 31 || x.ServiceId == 29) && !paymnetdetails.Any(x => x.ServiceId == 30 && x.IsServiceDelivered==true && x.IsConfirmed==true) && SubscriptionsActionHistory.Count > 0))
                    {
                        foreach (SubscriptionActionHistory item in SubscriptionsActionHistory)
                        {

                            string GroupingKey = Guid.NewGuid().ToString();
                            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                            AllowAdd = true;
                            transaction.TransactionGroupingKey = UIGroupingKey.Spent.ToString();
                            transaction.CardType = "VISA";
                            transaction.CardNumber = "4111111111111111";
                            transaction.Datetime = Convert.ToDateTime(item.ActionDateTime).ToWSCFormat();
                            //TotalAmount = TotalAmount + Math.Abs(item.PaymentHistory.Where(p => p.PaidAmount > 0).Sum(p => Convert.ToDouble(p.PaidAmount))) * -1;
                            if (item.Services.Count == 1 && (item.Action.ToLower() == SREPaymentActions.DirectSubscribe || item.Action.ToLower() == SREPaymentActions.Subscribe))
                            {
                                Service plan = item.Services.FirstOrDefault();
                                if (plan.ChargingType == eServiceChargingType.Booster)
                                {
                                    transaction.ServiceType = eServiceTypes.BOOSTER.ToString();
                                }
                                else if (plan.ChargingType == eServiceChargingType.NonRenewableBundle && plan.ServiceCategory == eServiceCategory.Roaming)
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
                                }
                                else
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Plans.ToString();
                                }
                                transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                                transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                                {


                                    Name = plan.CustomerServiceName,
                                    Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                    Value = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Size : plan.InitialValue,
                                    Unit = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Type : plan.Unit.ToString()

                                });

                                // Add The Service Details this For Oman You need to Add config 

                                Service serviceDetails = AvailableServices.FirstOrDefault(x => x.Id == plan.Id);
                                if (serviceDetails != null)
                                {
                                    transaction.StandalonePack = new availablePacks();


                                    transaction.StandalonePack.Services = new List<DataContract.PaymentHistoryV2.Services>();

                                    DataContract.PaymentHistoryV2.Services services = new DataContract.PaymentHistoryV2.Services();
                                    services.ID = serviceDetails.Id;
                                    services.Name = serviceDetails.Name;
                                    services.Price = serviceDetails.Cost;
                                    services.Type = serviceDetails.ServiceType.ToString().Replace('_', '-');
                                    services.PriceVATExc = serviceDetails.CostVATExc;
                                    services.VATPercentage = serviceDetails.VATPercentage;
                                    services.ValidityInDays = serviceDetails.DurationInDays;
                                    services.Value = serviceDetails.InitialValue;
                                    services.Unit = UnitMaping(serviceDetails.Unit);
                                    services.CountryCode = serviceDetails.CountryCode;
                                    services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), serviceDetails.ChargingType);
                                    services.TimeSegment = serviceDetails.TimeSegment.ToString();
                                    services.PlanValidity = serviceDetails.DurationInDays;
                                    if (serviceDetails.ZoneIds != null)
                                    {
                                        services.Countries = new List<string>();

                                        List<string> ISO3 = null;

                                        foreach (int ZoneId in serviceDetails.ZoneIds)
                                        {

                                            var Countries = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId));
                                            ISO3 = Countries.Select(x => x.CountryCodeISO3).ToList();
                                            services.Countries.AddRange(ISO3);
                                        }

                                    }
                                    transaction.StandalonePack.Services.Add(services);
                                    transaction.StandalonePack.ID = serviceDetails.Id.ToString();
                                    transaction.StandalonePack.PackageType = serviceDetails.ServiceType.ToString().Replace("_", "-"); ;
                                    transaction.StandalonePack.Price = serviceDetails.CostVATExc;
                                    transaction.StandalonePack.ValidityInDays = serviceDetails.DurationInDays;

                                    transaction.StandalonePack.ChargingType = serviceDetails.ChargingType.ToString();
                                    transaction.StandalonePack.packCode = "Single" + "_" + serviceDetails.Id;

                                }
                                else
                                {
                                    transaction.StandalonePack = new availablePacks();
                                }




                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                                {
                                    transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                                }
                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                                {
                                    int cardId = item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0).CardId ?? 0;
                                    if (cardId != 0)
                                    {
                                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(cardId);
                                        if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                        else _method = ePaymentTypes.ApplePay.ToString();
                                        transaction.PaymentMethod = _method;
                                    }
                                    else
                                    {
                                        transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                    }
                                }
                            }
                            else if (item.Services.Count >= 1 && (item.Action.ToLower() == SREPaymentActions.Subscribe || item.Action.ToLower() == SREPaymentActions.Renew || item.Action.ToLower() == SREPaymentActions.EarlyRenew || item.Action.ToLower() == SREPaymentActions.Resume || item.Action.ToLower() == SREPaymentActions.AutoResume || item.Action.ToLower() == SREPaymentActions.autoRenew || item.Action.ToLower() == SREPaymentActions.ActivateChangedPlanWithRefund || item.Action.ToLower() == SREPaymentActions.DirectSubscribe))
                            {
                                Service plan = item.Services.FirstOrDefault();
                                DataAccess.PlanType oPlanType = plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType);
                                if (oPlanType != null)
                                {
                                    if (plan.ChargingType == eServiceChargingType.Booster)
                                    {
                                        transaction.ServiceType = eServiceTypes.BOOSTER.ToString();
                                    }

                                    else if (plan.ChargingType == eServiceChargingType.NonRenewableBundle && plan.ServiceCategory == eServiceCategory.Roaming)
                                    {
                                        transaction.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
                                    }
                                    else
                                    {
                                        transaction.ServiceType = ePaymentMethodServiceType.Plans.ToString();
                                    }
                                    transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                                    transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                                    {

                                        Name = plan.CustomerServiceName,
                                        Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                        Value = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Size : plan.InitialValue,
                                        Unit = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Type : plan.Unit.ToString()

                                    });
                                    // Add The Service Details 
                                    Service serviceDetails;
                                    transaction.StandalonePack = new availablePacks();
                                    transaction.StandalonePack.Services = new List<DataContract.PaymentHistoryV2.Services>();
                                    foreach (Service oService in item.Services)
                                    {
                                        serviceDetails = new Service();
                                        serviceDetails = AvailableServices.FirstOrDefault(x => x.Id == oService.Id);
                                        if (serviceDetails != null)
                                        {
                                            DataContract.PaymentHistoryV2.Services services = new DataContract.PaymentHistoryV2.Services();
                                            services.ID = serviceDetails.Id;
                                            services.Name = serviceDetails.Name;
                                            services.Price = serviceDetails.Cost;
                                            services.Type = serviceDetails.ServiceType.ToString().Replace('_', '-');
                                            services.PriceVATExc = serviceDetails.CostVATExc;
                                            services.VATPercentage = serviceDetails.VATPercentage;
                                            services.ValidityInDays = serviceDetails.DurationInDays;
                                            services.Value = serviceDetails.InitialValue;
                                            services.Unit = UnitMaping(serviceDetails.Unit);
                                            services.CountryCode = serviceDetails.CountryCode;
                                            services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), serviceDetails.ChargingType);
                                            services.TimeSegment = serviceDetails.TimeSegment.ToString();
                                            services.PlanValidity = serviceDetails.DurationInDays;
                                            if (serviceDetails.ZoneIds != null)
                                            {
                                                services.Countries = new List<string>();

                                                List<string> ISO3 = null;

                                                foreach (int ZoneId in serviceDetails.ZoneIds)
                                                {

                                                    var Countries = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId));
                                                    ISO3 = Countries.Select(x => x.CountryCodeISO3).ToList();
                                                    services.Countries.AddRange(ISO3);
                                                }

                                            }
                                            transaction.StandalonePack.Services.Add(services);


                                        }
                                        else
                                        {
                                            transaction.StandalonePack = new availablePacks();
                                        }
                                        if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                                        {
                                            transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                                        }
                                        if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                                        {
                                            int cardId = item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0).CardId ?? 0;
                                            if (cardId != 0)
                                            {
                                                LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(cardId);
                                                if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                                else _method = ePaymentTypes.ApplePay.ToString();
                                                transaction.PaymentMethod = _method;
                                            }
                                            else
                                            {
                                                transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                            }
                                        }
                                    }
                                    serviceDetails = new Service();
                                    serviceDetails = AvailableServices.FirstOrDefault(x => x.Id == plan.Id);
                                    if (serviceDetails != null)
                                    {
                                        transaction.StandalonePack.ID = serviceDetails.Id.ToString();
                                        transaction.StandalonePack.PackageType = serviceDetails.ServiceType.ToString().Replace("_", "-"); ;
                                        transaction.StandalonePack.Price = serviceDetails.CostVATExc;
                                        transaction.StandalonePack.ValidityInDays = serviceDetails.DurationInDays;

                                        transaction.StandalonePack.ChargingType = serviceDetails.ChargingType.ToString();
                                        transaction.StandalonePack.packCode = "Single" + "_" + serviceDetails.Id;
                                    }
                                }
                                else
                                    AllowAdd = false;
                            }
                            else if (item.Action.ToLower() == SREPaymentActions.HibernateCharge || item.Action.ToLower() == SREPaymentActions.PauseCharging)
                            {
                                Service plan = item.Services.FirstOrDefault();
                                if (plan.ChargingType == eServiceChargingType.Booster)
                                {
                                    transaction.ServiceType = eServiceTypes.BOOSTER.ToString();
                                }
                                else if (plan.ChargingType == eServiceChargingType.NonRenewableBundle && plan.ServiceCategory == eServiceCategory.Roaming)
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
                                }

                                else
                                {
                                    transaction.ServiceType = ePaymentMethodServiceType.Plans.ToString();
                                }
                                transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                                transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                                {

                                    Name = plan.CustomerServiceName,
                                    Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                    Value = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Size : plan.InitialValue,
                                    Unit = plan.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(plan.InitialValue).Type : plan.Unit.ToString()

                                });

                                // Add The Service Details 

                                Service serviceDetails = AvailableServices.FirstOrDefault(x => x.Id == plan.Id);
                                if (serviceDetails != null)
                                {
                                    transaction.StandalonePack = new availablePacks();


                                    transaction.StandalonePack.Services = new List<DataContract.PaymentHistoryV2.Services>();

                                    DataContract.PaymentHistoryV2.Services services = new DataContract.PaymentHistoryV2.Services();
                                    services.ID = serviceDetails.Id;
                                    services.Name = serviceDetails.Name;
                                    services.Price = serviceDetails.Cost;
                                    services.Type = serviceDetails.ServiceType.ToString().Replace('_', '-');
                                    services.PriceVATExc = serviceDetails.CostVATExc;
                                    services.VATPercentage = serviceDetails.VATPercentage;
                                    services.ValidityInDays = serviceDetails.DurationInDays;
                                    services.Value = serviceDetails.InitialValue;
                                    services.Unit = UnitMaping(serviceDetails.Unit);
                                    services.CountryCode = serviceDetails.CountryCode;
                                    services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), serviceDetails.ChargingType);
                                    services.TimeSegment = serviceDetails.TimeSegment.ToString();
                                    services.PlanValidity = serviceDetails.DurationInDays;
                                    if (serviceDetails.ZoneIds != null)
                                    {
                                        services.Countries = new List<string>();

                                        List<string> ISO3 = null;

                                        foreach (int ZoneId in serviceDetails.ZoneIds)
                                        {

                                            var Countries = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId));
                                            ISO3 = Countries.Select(x => x.CountryCodeISO3).ToList();
                                            services.Countries.AddRange(ISO3);
                                        }

                                    }
                                    transaction.StandalonePack.Services.Add(services);
                                    transaction.StandalonePack.ID = serviceDetails.Id.ToString();
                                    transaction.StandalonePack.PackageType = serviceDetails.ServiceType.ToString().Replace("_", "-"); ;
                                    transaction.StandalonePack.Price = serviceDetails.CostVATExc;
                                    transaction.StandalonePack.ValidityInDays = serviceDetails.DurationInDays;

                                    transaction.StandalonePack.ChargingType = serviceDetails.ChargingType.ToString();
                                    transaction.StandalonePack.packCode = "Single" + "_" + serviceDetails.Id;

                                }
                                else
                                {
                                    transaction.StandalonePack = new availablePacks();
                                }
                                transaction.ServiceType = ePaymentMethodServiceType.HibernateCharge.ToString();
                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet && p.PaidAmount > 0))
                                {
                                    transaction.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
                                }
                                if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0))
                                {
                                    int cardId = item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard && p.PaidAmount > 0).CardId ?? 0;
                                    if (cardId != 0)
                                    {
                                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(cardId);
                                        if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                        else _method = ePaymentTypes.ApplePay.ToString();
                                        transaction.PaymentMethod = _method;
                                    }
                                    else
                                    {
                                        transaction.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
                                    }

                                }
                            }
                            else if (item.Action.ToLower() == SREPaymentActions.SupportRenew)
                            {
                                foreach (Service service in item.Services)
                                {
                                    AllowAdd = service.ChargingType != eServiceChargingType.PAYG;
                                }
                            }
                            List<LP.WSC.Core.POPlanServices.PaymentHistory> paymentHistory = item.PaymentHistory.Where(p => p.PaidAmount > 0).ToList();

                            if (paymentHistory.Count != 0 && AllowAdd)
                            {
                                if (paymentHistory.Count > 1)
                                {
                                    //if (!(paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet) && paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)))
                                    //{
                                    //    GroupingKey = UIGroupingKey..ToString();
                                    //}
                                    if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet))
                                        Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Math.Abs(Convert.ToDouble(item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet).PaidAmount)) * -1, Datetime = transaction.Datetime, PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = transaction.TransactionGroupingKey });
                                    //if (item.PaymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard))
                                    //    Response.PaymentTransaction.Add(new DataContract.PaymentHistoryV2.PaymentTransactions() { Amount = Math.Abs(Convert.ToDouble(item.PaymentHistory.FirstOrDefault(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard).PaidAmount)) * -1, Datetime = transaction.Datetime, PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString(), ServiceType = transaction.ServiceType, ServiceTypeDetails = transaction.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
                                }
                                else
                                {
                                    if (paymentHistory.Any(p => p.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet /*|| p.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)*/))
                                    {
                                        transaction.Amount = Math.Abs(item.PaymentHistory.Where(p => p.PaidAmount > 0).Sum(p => Convert.ToDouble(p.PaidAmount))) * -1;
                                        Response.PaymentTransaction.Add(transaction);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            #endregion

            #region Credit Transfer Data

            using (CreditTransferEntities db = new CreditTransferEntities())
            {
                List<GetCreditTransferTransactions_Result> result = db.GetCreditTransferTransactions(MSISDN, FromDate, ToDate).ToList();

                foreach (GetCreditTransferTransactions_Result item in result)
                {
                    LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                    transaction.ServiceTypeDetails = null;
                    transaction.Datetime = Convert.ToDateTime(item.CreationDate).ToWSCFormat();
                    //transaction.Amount = Convert.ToDouble(item.Amount);

                    if (item.TransferType == "MoneyIn")
                    {
                        if (item.Amount != 0)
                        {
                            transaction.Amount = Convert.ToDouble(item.Amount);
                            transaction.ServiceType = ePaymentMethodServiceType.CreditTransfer.ToString();
                            transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditTransfer.ToString();
                            transaction.TransactionGroupingKey = UIGroupingKey.Received.ToString();
                            transaction.CardType = "VISA";
                            transaction.CardNumber = "4111111111111111";
                            transaction.ServiceTypeDetails = null;


                            transaction.DestinatonNumber = item.MSISDN;



                            TotalAmount += Convert.ToDouble(item.Amount);
                        }
                    }
                    else
                    {
                        if (item.Amount != 0)
                        {
                            transaction.Amount = Math.Abs(Convert.ToDouble(item.Amount)) * -1;
                            transaction.PaymentMethod = ePaymentMethodServiceType.CreditTransfer.ToString();
                            transaction.ServiceType = Core.POPlanServices.ePaymentMethod.CreditTransfer.ToString();
                            transaction.TransactionGroupingKey = UIGroupingKey.Spent.ToString();
                            transaction.CardType = "VISA";
                            transaction.CardNumber = "4111111111111111";
                            transaction.ServiceTypeDetails = null;

                            transaction.DestinatonNumber = item.MSISDN;

                            TotalAmount += Convert.ToDouble(item.Amount);
                        }
                    }

                    if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod))
                        Response.PaymentTransaction.Add(transaction);
                }
            }

            #endregion

            #region Event charges & Voucher Refills

            //using (DWHStagingDataEntities db = new DWHStagingDataEntities())
            //{
            //#region Voucher Refills

            //List<GetVoucherRefills_Result> refills = db.GetVoucherRefills(MSISDN, FromDate, ToDate).ToList();

            //foreach (GetVoucherRefills_Result item in refills.Where(p => p.adjustmenttype == "voucher"))
            //{
            //    if (item.amount != 0)
            //    {
            //        LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();

            //        transaction.ServiceTypeDetails = null;
            //        transaction.Datetime = Convert.ToDateTime(item.timestamp).ToWSCFormat();
            //        transaction.Amount = Convert.ToDouble(item.amount);
            //        transaction.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
            //        transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.Voucher.ToString();
            //        transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
            //        transaction.ServiceTypeDetails = null;

            //        TotalAmount += Convert.ToDouble(item.amount);

            //        Response.PaymentTransaction.Add(transaction);
            //    }
            //}

            //#endregion

            //#region Event Charges

            //List<GetEventCharges_Result> events = db.GetEventCharges(MSISDN, FromDate, ToDate).Where(e => DWH_Events_IDs.Contains(e.eventid != null ? int.Parse(e.eventid.ToString()) : 0)).ToList();
            ////events = events.Where(e => DWH_Events_IDs.Contains(e.eventid != null ? int.Parse(e.eventid.ToString()) : 0)).ToList();

            //foreach (GetEventCharges_Result item in events)
            //{
            //    if (item.amount != 0)
            //    {
            //        LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();

            //        transaction.ServiceTypeDetails = null;
            //        transaction.Datetime = Convert.ToDateTime(item.timestamp).ToWSCFormat();
            //        transaction.Amount = Convert.ToDouble(item.amount);
            //        transaction.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
            //        transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.Voucher.ToString();
            //        transaction.TransactionGroupingKey = UIGroupingKey.Paid.ToString();
            //        transaction.ServiceTypeDetails = null;

            //        TotalAmount += Convert.ToDouble(item.amount);

            //        Response.PaymentTransaction.Add(transaction);
            //    }
            //}

            #endregion

            //    #region Event Charges

            //    List<GetEventCharges_Result> events = db.GetEventCharges(MSISDN, FromDate, ToDate).Where(e => DWH_Events_IDs.Contains(e.eventid != null ? int.Parse(e.eventid.ToString()) : 0)).ToList();
            //    //events = events.Where(e => DWH_Events_IDs.Contains(e.eventid != null ? int.Parse(e.eventid.ToString()) : 0)).ToList();

            //    foreach (GetEventCharges_Result item in events)
            //    {
            //        if (item.amount != 0)
            //        {
            //            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
            //            transaction.ServiceTypeDetails = null;
            //            transaction.Datetime = Convert.ToDateTime(item.timestamp).ToWSCFormat();

            //            transaction.Amount = Math.Abs(Convert.ToDouble(item.amount)) * -1;
            //            transaction.ServiceType = DWH_events.FirstOrDefault(e => e.dev_event_id == item.eventid)?.dev_category_6.Replace(" ", "");
            //            transaction.PaymentMethod = Core.POPlanServices.ePaymentMethod.Wallet.ToString();
            //            transaction.TransactionGroupingKey = UIGroupingKey.Spent.ToString();
            //            transaction.ServiceTypeDetails = null;
            //            transaction.CardType = "VISA";
            //            transaction.CardNumber = "4111111111111111";

            //            TotalAmount += Math.Abs(Convert.ToDouble(item.amount)) * -1;
            //            Response.PaymentTransaction.Add(transaction);
            //        }
            //    }


            //    #endregion

            //}


            //#endregion

            //#endregion

            #region PAYG DATA
            IRestResponse response = null;
            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseUsageHistory"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["UsageHistoryAPIURL"], Method.GET);
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddParameter("planTypes", "all", ParameterType.QueryString);
            request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
            request.AddParameter("fromDate", FromDate, ParameterType.QueryString);
            request.AddParameter("toDate", ToDate, ParameterType.QueryString);

            response = client1.Execute(request);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {



                UsageDailyDetailsPAYG_Response usageHistoryResponse = JsonConvert.DeserializeObject<UsageDailyDetailsPAYG_Response>(response.Content);

                foreach (var item in usageHistoryResponse.UsageDailyDetailsPAYG)
                {
                    foreach (var item1 in item.Data)
                    {
                        if (item.Data != null && item1.Cost != 0)
                        {
                            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                            transaction.ServiceTypeDetails = null;
                            // transaction.Datetime = Convert.ToDateTime(item.timestamp).ToWSCFormat();

                            transaction.Amount = Math.Abs(Convert.ToDouble(item1.Cost)) * -1;
                            transaction.ServiceType = item1.Type;
                            transaction.PaymentMethod = item.Source;
                            transaction.TransactionGroupingKey = UIGroupingKey.Spent.ToString();
                            transaction.ServiceTypeDetails = null;
                            transaction.Datetime = item1.Timestamp.ToString();
                            transaction.CardType = "VISA";
                            transaction.CardNumber = "4111111111111111";


                            //TotalAmount += Math.Abs(Convert.ToDouble(item.amount)) * -1;
                            Response.PaymentTransaction.Add(transaction);
                        }
                    }
                }
            }
            #endregion


            #region Data Transfer Data

            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode = new ResultCode();
                List<LP.WSC.Core.POPlanServices.TransferDenominiationHistory> OTransferDenominiationHistory = client.GetPlanTransferDenominiationHistorys(MSISDN, eServiceType.DATA, FromDate, ToDate, "all", out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    foreach (TransferDenominiationHistory item in OTransferDenominiationHistory)
                    {
                        if (item.IsSuccess)
                        {
                            LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions transaction = new LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions();
                            transaction.ServiceTypeDetails = null;
                            transaction.Datetime = Convert.ToDateTime(item.CreationDate).ToWSCFormat();
                            //transaction.Amount = Convert.ToDouble(item.Amount);

                            if (item.TransferToMSISDN == MSISDN)
                            {

                                //transaction.Amount = Convert.ToDouble(item.Amount);
                                transaction.ServiceType = ePaymentMethodServiceType.DataTransfer.ToString();
                                transaction.PaymentMethod = "DataTransfer";
                                transaction.Amount = Convert.ToDouble(item.TransferDenominiation.TransferAmount);
                                transaction.TransactionGroupingKey = UIGroupingKey.Received.ToString();
                                transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                                transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                                {

                                    Name = item.TransferDenominiation.DestinationService.CustomerServiceName,
                                    Type = "Plans",//(int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                    Value = /*item.TransferDenominiation.DestinationService.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(item.TransferDenominiation.DestinationService.InitialValue).Size :*/ item.TransferDenominiation.DestinationService.InitialValue,
                                    Unit =/* item.TransferDenominiation.DestinationService.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(item.TransferDenominiation.DestinationService.InitialValue).Type :*/ item.TransferDenominiation.DestinationService.Unit.ToString()

                                });


                                transaction.DestinatonNumber = item.MSISDN;





                            }
                            else
                            {

                                transaction.Amount = Convert.ToDouble(item.TransferDenominiation.TransferAmount) * -1;
                                transaction.ServiceType = ePaymentMethodServiceType.DataTransfer.ToString();
                                transaction.PaymentMethod = "DataTransfer";
                                transaction.TransactionGroupingKey = UIGroupingKey.Spent.ToString();
                                transaction.ServiceTypeDetails = new List<ServiceTypeDetails>();
                                transaction.ServiceTypeDetails.Add(new ServiceTypeDetails()
                                {

                                    Name = item.TransferDenominiation.DestinationService.CustomerServiceName,
                                    Type = "Plans",//(int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                    Value = /*item.TransferDenominiation.DestinationService.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(item.TransferDenominiation.DestinationService.InitialValue).Size :*/ item.TransferDenominiation.DestinationService.InitialValue,
                                    Unit = /*item.TransferDenominiation.DestinationService.Unit.ToString().ToUpper() == "BYTES" ? GetSizeType(item.TransferDenominiation.DestinationService.InitialValue).Type :*/ item.TransferDenominiation.DestinationService.Unit.ToString()

                                });


                                transaction.DestinatonNumber = item.TransferToMSISDN;

                            }

                            if (!string.IsNullOrEmpty(transaction.ServiceType) && !string.IsNullOrEmpty(transaction.PaymentMethod))
                                Response.PaymentTransaction.Add(transaction);
                        }
                    }

                }
            }

            #endregion



            List<int> CountOfMonths = new List<int>();//count of months had Transaction
            Response.PaymentTransaction.ForEach(p =>
            {

                CountOfMonths.Add(DateTime.ParseExact(p.Datetime, "yyyy-MM-dd'T'HH:mm:ss'Z'", null).Month);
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
        //}


        public PDFResponse GenerateAccountHistoryStatementPDF(string fromDate, string toDate, string MSISDN)
        {
            AccountData accountDetails = null;
            PDFResponse generatedSuccessfully = new PDFResponse();
            Registration registration = null;
            int regID = 0;
            int.TryParse(ClientContext.Instance["RegId"], out regID);
            string Lang = HttpClientContext.Get("Lang");
            var accountStatementData = new V2.API.DocumentsGeneratorService.AccountStatementData();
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
            DateTime FromDate1 = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));
            DateTime ToDate1 = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
            accountStatementData.Email = ClientContext.Instance["Email"];
            accountStatementData.MSISDN = MSISDN;
            accountStatementData.StartDate = FromDate1;
            accountStatementData.EndDate = ToDate1;
            accountStatementData.Lang = Lang;

            string FromDateDWH = FromDate1.ToString("yyy-MM-dd");
            string ToDateDWH = ToDate1.ToString("yyy-MM-dd");

            int finalData = NobillCustomerDetails.GetAccountData(MSISDN, out accountDetails);

            string AccountNumber = accountDetails.AccountNum;

            try
            {
                VerticaConnection DWHConnection = new VerticaConnection();
                string TableName = ConfigurationManager.AppSettings["NobillSnapshotAccount"];

                DWHConnection.ConnectionString = ConfigurationManager.AppSettings["DWH_ConnectionString"];

                DWHConnection.Open();

                VerticaCommand command = DWHConnection.CreateCommand();

                command.CommandText = "SELECT  num AS ACCOUNT_NUMBER,snapshotdate AS SNAPSHOT_DATE,amount AS BALANCE_AMOUNT FROM " + TableName + " WHERE  snapshotdate = @fromDateDWH  AND num = @accountNumber";
                command.Parameters.Add(new VerticaParameter("accountNumber", VerticaType.VarChar));
                command.Parameters.Add(new VerticaParameter("fromDateDWH", VerticaType.VarChar));
                command.Parameters["accountNumber"].Value = AccountNumber;
                command.Parameters["fromDateDWH"].Value = FromDateDWH;
                VerticaDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        accountStatementData.StartingBalance = decimal.Parse(reader[2].ToString());
                    }
                }

                reader.Close();

                DWHConnection.Close();
            }

            catch (Exception ex)
            {
                Console.WriteLine("Something Went Wrong while Get_DWH_Events -- " + ex.Message);
                throw ex;
            }
            ;

            if (ToDate1.Date >= DateTime.Now.Date)
            {
                accountStatementData.EndingBalance = Convert.ToDecimal(accountDetails.Balance);
            }

            else
            {

                try
                {
                    VerticaConnection DWHConnection = new VerticaConnection();
                    string TableName = ConfigurationManager.AppSettings["NobillSnapshotAccount"];
                    DWHConnection.ConnectionString = ConfigurationManager.AppSettings["DWH_ConnectionString"];

                    DWHConnection.Open();

                    VerticaCommand command = DWHConnection.CreateCommand();

                    command.CommandText = "SELECT  num AS ACCOUNT_NUMBER,snapshotdate AS SNAPSHOT_DATE,amount AS BALANCE_AMOUNT FROM " + TableName + " WHERE  snapshotdate = @toDateDWH  AND num = @accountNumber";
                    command.Parameters.Add(new VerticaParameter("accountNumber", VerticaType.VarChar));
                    command.Parameters.Add(new VerticaParameter("toDateDWH", VerticaType.VarChar));
                    command.Parameters["accountNumber"].Value = AccountNumber;
                    command.Parameters["toDateDWH"].Value = ToDateDWH;
                    VerticaDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            accountStatementData.EndingBalance = decimal.Parse(reader[2].ToString());
                        }
                    }

                    reader.Close();

                    DWHConnection.Close();
                }

                catch (Exception ex)
                {
                    Console.WriteLine("Something Went Wrong while Get_DWH_Events -- " + ex.Message);
                    throw ex;
                }
                ;
            }
            //accountStatementData.Balance = 
            //Call PDF generation service
            using (V2.API.DocumentsGeneratorService.DocumentsGeneratorServiceClient client = new V2.API.DocumentsGeneratorService.DocumentsGeneratorServiceClient())
            {
                if (Lang.ToLower() == "ar")
                {
                    var docGenerationResponse = client.AccountStatementPDF_AR(accountStatementData);
                    if (docGenerationResponse.Response != null && docGenerationResponse.Response.IsSuccess)
                    {
                        generatedSuccessfully.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        //Set docID to be sent in notification
                        //LP.WSC.Core.SessionsManagement.HttpClientContext.Add("DocumentId", docGenerationResponse.DocumentId);


                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DMSId", Value = docGenerationResponse.DocumentId });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Attachment_Filename", Value = MSISDN + "-" + "AccountStatement" + "-" + fromDate + "-" + toDate });
                        HttpClientContext.Add("uniqueDeviceId", MSISDN);
                        HttpClientContext.Add("PDF", param);

                    }

                }
                else
                {
                    var docGenerationResponse = client.AccountStatementPDF(accountStatementData);
                    if (docGenerationResponse.Response != null && docGenerationResponse.Response.IsSuccess)
                    {
                        generatedSuccessfully.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        //Set docID to be sent in notification
                        //LP.WSC.Core.SessionsManagement.HttpClientContext.Add("DocumentId", docGenerationResponse.DocumentId);


                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DMSId", Value = docGenerationResponse.DocumentId });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Attachment_Filename", Value = MSISDN + "-" + "AccountStatement" + "-" + fromDate + "-" + toDate });
                        HttpClientContext.Add("uniqueDeviceId", MSISDN);
                        HttpClientContext.Add("PDF", param);

                    }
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

        private static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(
                typeof(DescriptionAttribute),
                false);

            if (attributes != null &&
                attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();
        }
        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
    }
    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }
}
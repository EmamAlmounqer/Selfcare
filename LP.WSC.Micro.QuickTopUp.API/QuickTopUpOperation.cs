using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.QuickTopUp;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.QuickTopUp.API
{
    public class QuickTopUpOperation : OperationBase
    {
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static double _maximumAllowedWalletAmount = Convert.ToDouble(ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private static double _vatPercentage = Convert.ToDouble(ConfigurationManager.AppSettings["VATAmount"]);
        private static double _vatPercentageValue = Convert.ToDouble(ConfigurationManager.AppSettings["VATAmountValue"]);
        private static string _aggWalletCounter = ConfigurationManager.AppSettings["AggWalletCounter"];
        private static string _bounceCounter = ConfigurationManager.AppSettings["BounceCounter"];
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _DigitalSubsriptionFor5GTypes = ConfigurationManager.AppSettings["DigitalSubsriptionFor5GTypes"]?.Split(',').ToList();
        private static bool _isAllowedBonus = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAllowedBonas"]);
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private bool VirginIsAllowedBonus = Convert.ToBoolean(ConfigurationManager.AppSettings["VirginIsAllowedBonus"] ?? "false");
        private bool FRiENDiIsAllowedBonus = Convert.ToBoolean(ConfigurationManager.AppSettings["FRiENDiIsAllowedBonus"] ?? "false");
        private double _maxRechargeAmount = Convert.ToDouble(ConfigurationManager.AppSettings["MaxRechargeAmount"] ?? "0");

        private double cashbackPercent = Convert.ToDouble(ConfigurationManager.AppSettings["cashbackPercent"] ?? "0");

        public PaymentOneTimeResults OnlineOneOff(string alias, LRechargeData RechargeData)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            QuickTopUp QuickTopUpobj = new QuickTopUp();



            foreach (var data in RechargeData.RechargesData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }

            result = QuickTopUpobj.OnlineOneOff(alias, RechargeData, out responseCode);

            if (responseCode == 0)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return result;

        }


        public OnlineOneOffConfirmationResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, LRechargeData RechargeData)
        {
            OnlineOneOffConfirmationResponse result = new OnlineOneOffConfirmationResponse();
            int responseCode;
            QuickTopUp QuickTopUpobj = new QuickTopUp();
            List<BalanceData> _BalanceData = new List<BalanceData>();



            foreach (var data in RechargeData.RechargesData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }


            result = QuickTopUpobj.OnlineOneOffApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, RechargeData, out responseCode, out _BalanceData);

            if (responseCode == 0)
            {
                List<OnlineOneOffConfirmation> results = new List<OnlineOneOffConfirmation>();

                foreach (var balanceData in _BalanceData)
                {
                    OnlineOneOffConfirmation onlineOneOffConfirmation = new OnlineOneOffConfirmation()
                    {
                        Balance = balanceData.balance,
                        Number = balanceData.number,
                        RechargeAmount = balanceData.rechargeAmount,
                        RechargeAmountWithVat = balanceData.rechargeAmountWithVAT
                    };

                    results.Add(onlineOneOffConfirmation);
                }

                result.ConfirmationList = results;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                result.Response.IsSuccess = true;
            }
            else if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            //else
            //{
            //    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return result;
            //}
            return result;

        }

        public PaymentOneTimeResults KnetOnlineOneOff(LRechargeData RechargeData)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            QuickTopUp QuickTopUpobj = new QuickTopUp();



            foreach (var data in RechargeData.RechargesData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }



            result = QuickTopUpobj.KnetOnlineOneOff(RechargeData, out responseCode);

            if (responseCode == 0)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            //else
            //{
            //    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return result;
            //}
            return result;

        }


        public OnlineOneOffConfirmationResponse OnlineOneOffConfirmation(string Orderid, string Statusid)
        {
            QuickTopUp QuickTopUpobj = new QuickTopUp();

            int responseCode;
            List<BalanceData> _BalanceData = new List<BalanceData>();
            OnlineOneOffConfirmationResponse result = new OnlineOneOffConfirmationResponse();

            QuickTopUpobj.ConfirmOnlinePaymentTransaction(Orderid, Statusid, out responseCode, out _BalanceData);


            if (responseCode == 0)
            {
                List<OnlineOneOffConfirmation> results = new List<OnlineOneOffConfirmation>();

                foreach (var balanceData in _BalanceData)
                {
                    OnlineOneOffConfirmation onlineOneOffConfirmation = new OnlineOneOffConfirmation()
                    {
                        Balance = balanceData.balance,
                        Number = balanceData.number,
                        RechargeAmount = balanceData.rechargeAmount,
                        RechargeAmountWithVat = balanceData.rechargeAmountWithVAT
                    };

                    results.Add(onlineOneOffConfirmation);
                }

                result.ConfirmationList = results;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                result.Response.IsSuccess = true;
            }
            else if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 33)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else if (responseCode == -1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                //return Response;
            }
            else if (responseCode == -4)
                result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
            else if (responseCode == -5)
                result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
            else if (responseCode == -6)
                result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
            else if (responseCode == -8)
            {
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                //return Response;
            }
            else if (responseCode == -30)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -10)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -40)
                result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
            else if (responseCode == -50)
                result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
            else if (responseCode == -60)
                result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;

            return result;
        }

        /// <summary>
        /// this service will return the cashback value for each number,
        /// and other needed data for checkout
        /// </summary>
        public SummaryResponse Summary(LRechargeData rechargeData)
        {
            string brand = HttpClientContext.Get("Virgin-Brand").ToLower();
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            string process = "Virgin";
            if (brand != null && brand.ToLower() == "friendi")
                process = "Friendi";

            else
                process = "Virgin";
            SummaryResponse response = new SummaryResponse();
            response.VatPercentage = _vatPercentageValue;
            response.WithoutVatAmount = Convert.ToDouble(rechargeData.RechargesData.Sum(x => x.Amount));
            response.VatAmount = Convert.ToDouble(rechargeData.RechargesData.Sum(x => x.Amount)) * _vatPercentage;
            response.TotalAmount = response.VatAmount + response.WithoutVatAmount;

            List<NumberList> numberList = new List<NumberList>();
            foreach (var item in rechargeData.RechargesData)
            {
                if (item.Number.StartsWith("0"))
                {
                    item.Number = item.Number.Remove(0, 1);
                    if (!item.Number.StartsWith(COUNTRY_CODE)) item.Number = COUNTRY_CODE + item.Number;
                }
                else
                    item.Number = item.Number.StartsWith(COUNTRY_CODE) ? item.Number : COUNTRY_CODE + item.Number;
                NumberList numberData = new NumberList();
                numberData.number = item.Number;
                numberData.amount = Convert.ToDouble(item.Amount);
                // cashback
                LP.WSC.Micro.QuickTopUp.API.PromotionService.PromotionBenefit _evaluatePromotionAutoTopup = new PromotionService.PromotionBenefit();
                LP.WSC.Micro.QuickTopUp.API.PromotionService.PromotionBenefit _evaluatePromotionOneOff = new PromotionService.PromotionBenefit();

                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers numberDetails = db.Booked_Numbers.Where(x => x.BookedNumber == item.Number && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault();
                    if (numberDetails != null)
                    {
                        using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                        {
                            _evaluatePromotionAutoTopup = client.EvaluatePromotion(int.Parse(numberDetails.ProductCode), 3, PromotionPluginCode.auto_topup.ToString(), numberDetails.BookedNumber, null, null);
                            _evaluatePromotionOneOff = client.EvaluatePromotion(int.Parse(numberDetails.ProductCode), 3, PromotionPluginCode.manual_recharge.ToString(), numberDetails.BookedNumber, null, null);
                        };

                        PromotionDenominations denomination = db.PromotionDenominations.Where(x => x.Value == numberData.amount && x.Brand.ToLower() == brand).FirstOrDefault();
                        if (denomination != null)
                        {
                            numberData.cashback = (Convert.ToDouble(denomination.Value) * Convert.ToDouble(denomination.OneOffTopUpInPeriodPromotion ?? 0));
                        }
                        else if (_isAllowedBonus)
                        {
                            if (process.ToLower() == "friendi" && FRiENDiIsAllowedBonus)
                            {
                                numberData.cashback = (numberData.amount * cashbackPercent);
                            }
                            else if (process.ToLower() == "virgin" && VirginIsAllowedBonus)
                            {
                                numberData.cashback = (numberData.amount * cashbackPercent);
                            }
                        }
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.Information(item.Number + " not found in SC or not active", "QuickTopUpSummary");
                    }
                }

                // if there is a cachbask and he is allowed for it
                //int aggCounterID = int.Parse(_aggWalletCounter);
                //bool checkRegulareWallet = false;
                //if (aggCounterID > 0)
                //{

                //    Counter[] counterStrike = null;
                //    int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(item.Number, out counterStrike);
                //    if (getAccountCountersResult == 0)
                //    {
                //        var aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());
                //        var BonusWalletCounter = counterStrike.FirstOrDefault(x => x.ID == _bounceCounter.ToString());
                //        if (aggWalletCounter != null)
                //        {
                //            //if (BonusWalletCounter != null && _isAllowedBonus)
                //            //{
                //            //    numberData.cashback = Convert.ToDouble(BonusWalletCounter.CounterValue);
                //            //}
                //            //else
                //            //{
                //            //    numberData.cashback = 0;
                //            //}

                //        }
                //        else
                //        {
                //            checkRegulareWallet = true;
                //        }
                //    }
                //    else
                //    {
                //        // failed to get account coutners, use the old-fashioned approach.
                //        checkRegulareWallet = true;
                //    }
                //}
                //else
                //{
                //    //Agg counter feature is disabled.
                //    checkRegulareWallet = true;
                //}
                //if (checkRegulareWallet)
                //{
                //    AccountData accountDetails = null;
                //    int responseCode = CreditManagementAPIs.GetAccountData(item.Number, out accountDetails);
                //    if (responseCode == CreditManagementAPIs.NobillSuccessCode)
                //    {
                //        numberData.cashback = 0;
                //    }
                //    else
                //    {
                //        LP.WSC.Core.Logs.Logs.IntegrationError("APIProxy-GetAccountData", "MSISDN = " + numberData.number + ", responseCode=" + responseCode);
                //    }
                //}
                numberList.Add(numberData);
            }

            response.NumberList = numberList;
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        /// <summary>
        /// this service will check if the number is valid in Nobill system,
        /// and return the max allowed amount for charging
        /// </summary>
        public NumberElgibilityResponse NumberElgibility(string msisdn)
        {
            NumberElgibilityResponse response = new NumberElgibilityResponse();
            string brand = HttpClientContext.Get("Virgin-Brand");

            // check if the number is valid in Nobill system
            string subscriptionType = string.Empty;
            string nobillAccountNo = CommonUtilites.GetNobillAccountNumber(msisdn, out subscriptionType);
            if (string.IsNullOrWhiteSpace(nobillAccountNo))
            {
                //if (brand != null && brand.ToLower() == "friendi")
                //{
                //    if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                //    {
                //        response.IsEligible = false;
                //        response.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;
                //        return response;
                //    }
                //}
                //else
                //{
                //    if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                //    {
                //        response.IsEligible = false;
                //        response.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                //        return response;
                //    }
                //    else
                //    {
                //        if (_DigitalSubsriptionFor5GTypes != null && _DigitalSubsriptionFor5GTypes.Count > 0 && _DigitalSubsriptionFor5GTypes.Any(s => s == subscriptionType))
                //        {
                //            response.IsEligible = false;
                //            response.Response = (new ValidationMsg())[ResponseCode.Cannotlogingwith5GNumber].Result;
                //            return response;
                //        }
                //    }
                //}
                response.IsEligible = false;
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
            else
            {
                if (brand != null && brand.ToLower() == "friendi")
                {
                    if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                    {
                        response.IsEligible = false;
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return response;
                    }
                }
                else
                {
                    if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                    {
                        response.IsEligible = false;
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return response;
                    }
                }
            }
            //else
            //{
            //    response.IsEligible = false;
            //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //    return response;
            //}
            // get the customer balance
            double balance = 0;
            string value = "";
            int PropertyValue = NobillCustomerDetails.GetPropertyValue(msisdn, "ProductCode", out value);
            if (value != null)
            {
                var ProductCode = value;
                if (postpaidproducts.Contains(ProductCode))
                {
                    response.IsEligible = false;
                    response.Response = (new ValidationMsg())[ResponseCode.Thisserviceonlyforprepaid].Result;
                    return response;

                }
            }
            int aggCounterID = int.Parse(_aggWalletCounter);
            bool checkRegularWallet = false;
            if (aggCounterID > 0)
            {
                Counter[] counterStrike = null;
                int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(msisdn, out counterStrike);
                if (getAccountCountersResult == 0)
                {
                    var aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());
                    if (aggWalletCounter != null)
                        balance = Convert.ToDouble(aggWalletCounter.CounterValue);
                    else
                        checkRegularWallet = true;
                }
                else
                {
                    // failed to get account coutners, use the old-fashioned approach.
                    checkRegularWallet = true;
                }
            }
            else
            {
                // agg counter feature is disabled.
                checkRegularWallet = true;
            }
            if (checkRegularWallet)
            {
                AccountData accountDetails = null;
                int responseCode = CreditManagementAPIs.GetAccountData(msisdn, out accountDetails);
                if (responseCode == CreditManagementAPIs.NobillSuccessCode)
                    balance = Convert.ToDouble(accountDetails.Balance);
                else
                    LP.WSC.Core.Logs.Logs.IntegrationError("APIProxy-GetAccountData", "MSISDN =" + msisdn + ", responseCode = " + responseCode);
            }
            double maxAllowedAmount = _maximumAllowedWalletAmount - balance;
            if (_maxRechargeAmount > 0 && maxAllowedAmount > _maxRechargeAmount)
            {
                maxAllowedAmount = _maxRechargeAmount;
            }
            if (maxAllowedAmount > 0)
            {
                response.MaximumRechargeAmount = maxAllowedAmount;
                response.IsEligible = true;
            }
            else if (maxAllowedAmount <= 0)
            {
                response.MaximumRechargeAmount = 0;
                response.IsEligible = false;
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }
        public PaymentOneTimeResults DebitOnlineOneOff(LRechargeData RechargeData)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            QuickTopUp QuickTopUpobj = new QuickTopUp();



            foreach (var data in RechargeData.RechargesData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }



            result = QuickTopUpobj.DebitOnlineOneOff(RechargeData, out responseCode);

            if (responseCode == 0)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return result;
        }
        public booleanResult ConfirmRechargeUsingDebitCardWeb(string OrderID, string Status)
        {
            string Email = string.Empty;
            int responceCode = -1;
            booleanResult Response = new booleanResult();
            QuickTopUp oQuickTopUp = new QuickTopUp();
            bool result = oQuickTopUp.ConfirmRechargeUsingDebitCardWeb(OrderID, Status, out responceCode);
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
                Response.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responceCode == -6)
                Response.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
            else if (responceCode == -8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                //return Response;
            }
            else if (responceCode == -3)
                Response.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responceCode == -10)
                Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.Failure].Result;

            return Response;

        }
    }
}
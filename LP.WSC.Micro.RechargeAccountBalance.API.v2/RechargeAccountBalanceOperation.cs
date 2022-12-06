using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.RechargeAccountBalance;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.RechargeAccountBalance.API
{
    public class RechargeAccountBalanceOperation : OperationBase
    {
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public booleanResult RechargeBalance(string MSISDN, decimal amount, int PaymentMethodId)
        {

            var paymentgateway = new PaymentGateWayAPIs();
            var stat = paymentgateway.CheckPaymentStatus(83138);
            booleanResult result = new booleanResult();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

            //MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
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

                RechargeAccountBalanceobj.OneTimeRechargeByCard(MSISDN, amount, Convert.ToInt32(ClientContext.Instance["RegId"]), PaymentMethodId, out responseCode);

                if (responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == 5)
                    result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                else if (responseCode == 6)
                    result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                else if (responseCode == -7)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -8)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (responseCode == 16)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (responseCode == 17)
                    result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                else if (responseCode == 25)
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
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
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (responseCode == 32)
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
                else if (responseCode == 34)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;

        }
        public booleanResult RechargeFromOtherCard(string MSISDN, decimal amount, int thresholdID)
        {
            booleanResult result = new booleanResult();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

            //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{

            RechargeAccountBalanceobj.OneTimeRechargeByOtherCard(MSISDN, amount, thresholdID, out responseCode);

            if (responseCode == 0)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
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
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            //}
            //else
            //{
            //    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return result;
            //}
            return result;

        }

        public PaymentOneTimeResults RechargeBalanceOnlinePayment(string CVV, string MSISDN, decimal amount, bool skipPendingPaymentCheck, int PaymentMethodId)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

                result = RechargeAccountBalanceobj.OneTimeRechargeByCardOnline(CVV, MSISDN, amount, Convert.ToInt32(ClientContext.Instance["RegId"]), skipPendingPaymentCheck, PaymentMethodId, out responseCode);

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
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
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
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                else if (responseCode == 34)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;

        }

        public spendingResponse GetSpendinglimit(string MSISDN)
        {
            spendingResponse result = new spendingResponse();

            int responseCode;
            RechargeAccountBalance rechargeAccountBalance = new RechargeAccountBalance();

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                result = rechargeAccountBalance.GetSpendinglimit(MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
                if (result.Response.IsSuccess && responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == -1)
                {
                    // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (responseCode == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;

                }
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public booleanResult SetSpendinglimit(string MSISDN, int Spendlimitvalue)
        {
            booleanResult result = new booleanResult();
            int responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                RechargeAccountBalance rechargeAccountBalance = new RechargeAccountBalance();

                result.Response.IsSuccess = rechargeAccountBalance.SetSpendinglimit(MSISDN, Spendlimitvalue, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

                if (result.Response.IsSuccess && responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == -1)
                // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                {
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (responseCode == -3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                else if (responseCode == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YourSpendingLimitLessThanPlanPrice].Result;
                }
                else if (responseCode == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else if (responseCode == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidSpendingLimtValue].Result;

                }
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public PaymentOneTimeResults OnlineOneOff(string alias, decimal amount, string MSISDN)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{

            result = RechargeAccountBalanceobj.OnlineOneOff(alias, amount, MSISDN, out responseCode);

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

        public OnlineOneOffConfirmationResponse OnlineOneOffConfirmation(string Orderid, string Statusid, string MSISDN)
        {
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            int responseCode;
            decimal? rechargeAmount;
            decimal? rechargeAmountWithVAT;
            decimal? balance;
            OnlineOneOffConfirmationResponse result = new OnlineOneOffConfirmationResponse();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

            RechargeAccountBalanceobj.ConfirmOnlinePaymentTransaction(Orderid, Statusid, out responseCode, out rechargeAmount, out rechargeAmountWithVAT, out balance);
            result.RechargeAmount = Convert.ToDouble(rechargeAmount);
            result.RechargeAmountWithVat = Convert.ToDouble(rechargeAmountWithVAT);
            result.Balance = Convert.ToDouble(balance);


            if (responseCode == 0)
            {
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

        public OnlineOneOffApplePayResponse OnlineOneOffApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, string MSISDN)
        {
            OnlineOneOffApplePayResponse result = new OnlineOneOffApplePayResponse();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

            result = RechargeAccountBalanceobj.OnlineOneOffApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, amount, MSISDN, out responseCode);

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


        public booleanResult SetOneOffPaymentMethod(int PaymentMethodId)
        {
            booleanResult Result = new booleanResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int Regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    bool IsKWT = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKWT"] ?? "false");
                    bool AddKnetCardPayment = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AddKnetCardPayment"] ?? "false");

                    if (IsKWT && AddKnetCardPayment && PaymentMethodId == 0)
                    {
                        var KnetCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == Regid && x.CreditID == 0);

                        if (KnetCreditCard == null)
                        {
                            db.UserCreditCard.Add(new UserCreditCard()
                            {
                                RegID = Regid,
                                CreditID = 0,
                                IsActive = true,
                                PaymentType = (int)LP.WSC.Core.Utilites.ePaymentTypes.KNet,
                                CreationDate = DateTime.Now,
                                IsDefaultForTopUp = true,
                                IsDefultforRecurringPayment = false,
                                SupportRecurringPayment = false
                            });
                            db.SaveChanges();
                        }
                    }


                    List<UserCreditCard> userCreditCards = db.UserCreditCard.Where(x => x.RegID == Regid && x.IsActive == true).ToList();
                    UserCreditCard SelectedCard = userCreditCards.FirstOrDefault(x => x.CreditID == PaymentMethodId);
                    if (SelectedCard != null)
                    {
                        userCreditCards.ForEach(x => x.IsDefaultForTopUp = false);
                        SelectedCard.IsDefaultForTopUp = true;
                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidPaymentMethodId].Result;

                    }

                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return Result;
        }

        public PaymentOneTimeResults PaySelfcare(string MSISDN, decimal Amount, string Alias, string CustomerName, string CVV, bool skipPendingPaymentCheck, bool SaveCard = false)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

                result = RechargeAccountBalanceobj.PaySelfcare(MSISDN, Amount, Alias, CustomerName, CVV, skipPendingPaymentCheck, SaveCard, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

                if (responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                else if (responseCode == 34)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;
        }

        public booleanResult ConfirmRechargeUsingDebitCardWeb(string MSISDN, string OrderID, string Status)
        {
            string Email = string.Empty;
            int responceCode = -1;
            booleanResult Response = new booleanResult();
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();
            bool result = RechargeAccountBalanceobj.ConfirmRechargeUsingDebitCardWeb(MSISDN, OrderID, Status, out responceCode);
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
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public RechargeUsingDebitCardWebResponse RechargeUsingDebitCardWeb(string MSISDN, float PaymentAmount)
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string Email = string.Empty;
            int responceCode = -1;
            //RechargeUsingDebitCardWebResponse Response = new RechargeUsingDebitCardWebResponse();
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();
            RechargeUsingDebitCardWebResponse result = RechargeAccountBalanceobj.RechargeUsingDebitCardWeb(MSISDN, PaymentAmount, regId, out responceCode);
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (responceCode == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responceCode == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    //return Response;
                }
                else if (responceCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responceCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (responceCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else if (responceCode == -8)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    //return Response;
                }
                else if (responceCode == -3)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responceCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responceCode == 34)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;

                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }

        public PaymentOneTimeResults KnetOnlineOneOff(decimal amount, string MSISDN)
        {
            PaymentOneTimeResults result = new PaymentOneTimeResults();
            int responseCode;
            RechargeAccountBalance RechargeAccountBalanceobj = new RechargeAccountBalance();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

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

         

            result = RechargeAccountBalanceobj.KnetOnlineOneOff(amount, MSISDN, out responseCode);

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

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;

namespace LP.WSC.Micro.GetCurrentBalance.API
{
    public class CurrentBalance
    {
        private int DefaultProduct = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string AggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["AggWalletCounter"];
        private string FRiENDiAggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["FRiENDiAggWalletCounter"];
        private string BalanceCurrency = System.Configuration.ConfigurationManager.AppSettings["BalanceCurrency"];
        private string BounceCounter = System.Configuration.ConfigurationManager.AppSettings["BounceCounter"];
        private string _AdvanceCreditCounter = System.Configuration.ConfigurationManager.AppSettings["AdvanceCreditCounter"];
        private string _MVIVACashBackCounter = System.Configuration.ConfigurationManager.AppSettings["MVIVACashBackCounter"];
        private bool IsAllowedBonas = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsAllowedBonas"]);
        private decimal BonusPercentage = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["BonusPercentage"]);

        /// <summary>
        /// Get Current Balance
        /// </summary>
        /// <param name="MSISDN"> 971585003220</param>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentBalanceResponse GetCurrentBalance(string MSISDN, int RegID, out int responseCode)
        {
            var BonusWalletCounter = new Counter();
            var MVIVACashBackCounter = new Counter();
            string brand = HttpClientContext.Get("Virgin-Brand");
            LP.WSC.Core.POPlanServices.PromotionBenefit _evaluatePromotionOneOff = new LP.WSC.Core.POPlanServices.PromotionBenefit();
            responseCode = 0;
            CurrentBalanceResponse result = new CurrentBalanceResponse();
            MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                //PromotionDenominations Denominations = db.PromotionDenominations.FirstOrDefault();
                Booked_Numbers BookedNumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (BookedNumbersDetails != null)
                {
                    if (BookedNumbersDetails.RegId != RegID)
                    {
                        var ChildCheck = db.Access.FirstOrDefault(x => x.RegID == RegID && x.BookedNumberID == BookedNumbersDetails.ID && x.AccessTypeID == 1);
                        if (ChildCheck != null)
                        {
                            RegID = BookedNumbersDetails.RegId ?? 0;

                        }
                        else
                        {
                            responseCode = -2;// phone number not found
                            return result;
                        }
                    }
                }
                else
                {
                    responseCode = -2;// phone number not found
                    return result;
                }

                try
                {
                    int FRiENDiaggCounterID = int.Parse(FRiENDiAggWalletCounter);
                    int aggCounterID = int.Parse(AggWalletCounter);
                    bool checkRegulareWallet = false;
                    //incase the aggCounterID is 0 => feature is off, or if the customer has no such counter=>go the old way
                    Threshold ThreSholdDetails = db.Threshold.FirstOrDefault(x => x.RegId == RegID && x.BookedNumberID == BookedNumbersDetails.ID && x.IsActive == 1 & x.TypeID == 3);

                    if (aggCounterID > 0)
                    {

                        using (PromotionService1.PromotionServiceClient client = new PromotionService1.PromotionServiceClient())
                        {

                            _evaluatePromotionOneOff = client.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), 3, PromotionPluginCode.manual_recharge.ToString(), MSISDN, null, null);
                            string a = JsonConvert.SerializeObject(_evaluatePromotionOneOff);
                        }
                        ;
                        Counter[] counterStrike = null;
                        int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(MSISDN, out counterStrike);
                        if (getAccountCountersResult == 0)
                        {
                            Counter aggWalletCounter;
                            if (brand != null && brand.ToLower() == "friendi")
                                aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == FRiENDiaggCounterID.ToString());
                            else
                                aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());

                            BonusWalletCounter = counterStrike.FirstOrDefault(x => x.ID == BounceCounter.ToString());
                            MVIVACashBackCounter = counterStrike.FirstOrDefault(x => x.ID == _MVIVACashBackCounter.ToString());
                            var AdvanceCreditWalletCounter = counterStrike.FirstOrDefault(x => x.ID == _AdvanceCreditCounter.ToString());
                            if (aggWalletCounter != null)
                            {
                                if ((BonusWalletCounter != null || MVIVACashBackCounter != null) && IsAllowedBonas)
                                {
                                    result.RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue) /*+ Convert.ToDecimal(BonusWalletCounter.CounterValue)).ToString() +*/+ " " + BalanceCurrency;
                                    if (BonusWalletCounter != null && BonusWalletCounter.CounterValue != null)
                                        result.BounsWallet = Convert.ToDecimal(BonusWalletCounter.CounterValue);
                                    if (MVIVACashBackCounter != null && MVIVACashBackCounter.CounterValue != null)
                                        result.BounsWallet += Convert.ToDecimal(MVIVACashBackCounter.CounterValue);
                                    result.RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue) /*+ Convert.ToDecimal(BonusWalletCounter.CounterValue)*/;
                                }
                                else
                                {
                                    result.RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue).ToString() + "" + BalanceCurrency;
                                    result.RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue);
                                    result.BounsWallet = 0;
                                }
                                if (AdvanceCreditWalletCounter != null)
                                {
                                    result.AdvanceCredit = float.Parse(AdvanceCreditWalletCounter.CounterValue);

                                }
                                result.Currency = BalanceCurrency;

                                result.BonusPercentage = _evaluatePromotionOneOff.BonusPercentage;
                                //result.BonusThresholdValue = Denominations.MinimumThresholdBalance ?? 0;
                                result.ExpiringBonusAmount = 0;
                                result.ExpiringBonusDate = counterStrike.FirstOrDefault(x => x.ID == BounceCounter.ToString())?.ExpiryDate ?? null;

                                if (ThreSholdDetails != null)
                                {
                                    result.HasFamilyAllowance = true;
                                    result.FamilyAllowanceAmount = ThreSholdDetails.Amount ?? 0;
                                }
                            }
                            else
                            {
                                checkRegulareWallet = true;
                            }
                        }
                        else
                        {
                            //failed to get account coutners, go old fation
                            checkRegulareWallet = true;
                        }
                    }
                    else
                    {
                        //Agg counter feature is disabled.
                        checkRegulareWallet = true;
                    }
                    if (checkRegulareWallet)
                    {
                        AccountData accountDetails = null;
                        responseCode = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                        if (responseCode == CreditManagementAPIs.NobillSuccessCode)
                        {
                            result.RemainingBalance = Convert.ToDecimal(accountDetails.Balance).ToString() + " " + accountDetails.BalanceCurrency;
                            result.Currency = accountDetails.BalanceCurrency;
                            result.RemainingBalanceValue = Convert.ToDecimal(accountDetails.Balance);
                            result.BonusPercentage = BonusPercentage;
                            //  result.BonusThresholdValue = Denominations.MinimumThresholdBalance ?? 0;
                            result.BounsWallet = 0;
                            result.ExpiringBonusAmount = 0;
                            if (ThreSholdDetails != null)
                            {
                                result.HasFamilyAllowance = true;
                                result.FamilyAllowanceAmount = ThreSholdDetails.Amount ?? 0;
                            }
                            if (IsAllowedBonas)
                            {
                                if (BonusWalletCounter != null && BonusWalletCounter.CounterValue != null)
                                    result.BounsWallet = Convert.ToDecimal(BonusWalletCounter.CounterValue);
                                if (MVIVACashBackCounter != null && MVIVACashBackCounter.CounterValue != null)
                                    result.BounsWallet += Convert.ToDecimal(MVIVACashBackCounter.CounterValue);
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + responseCode);
                        }
                    }
                    result.TotalBalance = result.RemainingBalanceValue + result.BounsWallet;
                    //AdvanceCredit  check 
                    int ErrorCode;
                    string EligibilityAmount = "0";
                    string OutstandingAmount = "0";
                    result.AdvanceAllowance = 0;
                    result.ShouldAllowAdvance = false;
                    result.AdvanceCredit = 0;
                    result.AdvanceFee = 0;
                    result.AdvanceDuration = 0;
                    result.AdvanceExpiryDate = null;
                    //}

                    //}
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                result.ExpiringBonusAmount = 0;
                result.ExpiringBonusDate = "2021-07-28T09:57:06Z";
                return result;
            }
        }


        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }

        }
    }
}
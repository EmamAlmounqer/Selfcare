using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.GetCurrentBalance.V2.API
{
    public class CurrentBalance
    {
        private int DefaultProduct = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string AggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["AggWalletCounter"];
        private string BalanceCurrency = System.Configuration.ConfigurationManager.AppSettings["BalanceCurrency"];
        private string BounceCounter = System.Configuration.ConfigurationManager.AppSettings["BounceCounter"];
        private string _MVIVACashBackCounter = System.Configuration.ConfigurationManager.AppSettings["MVIVACashBackCounter"];
        private static List<string> ListOfRestrictedProcess = System.Configuration.ConfigurationManager.AppSettings["ListOfRestrictedProcess"]?.Split(',').ToList();
        private decimal BonusPercentage = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["BonusPercentage"]);
        /// <summary>
        /// Get Current Balance
        /// </summary>
        /// <param name="MSISDN"> 971585003220</param>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentBalanceResponse GetCurrentBalance(string MSISDN, string process, int RegID, out int responseCode)
        {
            LP.WSC.Micro.GetCurrentBalance.V2.API.PromotionService2.PromotionBenefit _evaluatePromotionOneOff = new PromotionService2.PromotionBenefit();
            responseCode = 0;
            CurrentBalanceResponse result = new CurrentBalanceResponse();
            MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                PromotionDenominations Denominations = db.PromotionDenominations.FirstOrDefault();
                Booked_Numbers BookedNumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (BookedNumbersDetails != null)
                {
                    if (BookedNumbersDetails.RegId != RegID)
                    {
                        // var bookednumberinfo = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);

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

                    //using (PromotionService2.PromotionServiceClient client = new PromotionService2.PromotionServiceClient())
                    //{

                    //    _evaluatePromotionOneOff = client.EvaluatePromotion(GetProductCodeByMSISDN(RegID, MSISDN), 3, PromotionPluginCode.manual_recharge.ToString(), MSISDN, null);
                    //};
                    int aggCounterID = int.Parse(AggWalletCounter);
                    bool checkRegulareWallet = false;
                    //incase the aggCounterID is 0 => feature is off, or if the customer has no such counter=>go the old way
                    Threshold ThreSholdDetails = db.Threshold.FirstOrDefault(x => x.RegId == RegID && x.BookedNumberID == BookedNumbersDetails.ID && x.IsActive == 1 & x.TypeID == 3);

                    if (aggCounterID > 0)
                    {

                        Counter[] counterStrike = null;
                        int getAccountCountersResult = CreditManagementAPIs.GetAccountCounters(MSISDN, out counterStrike);

                        if (getAccountCountersResult == 0)
                        {
                            var aggWalletCounter = counterStrike.FirstOrDefault(x => x.ID == aggCounterID.ToString());
                            var BonusWalletCounter = counterStrike.FirstOrDefault(x => x.ID == BounceCounter.ToString());
                            var MVIVACashBackCounter = counterStrike.FirstOrDefault(x => x.ID == _MVIVACashBackCounter.ToString());
                            if (aggWalletCounter != null)
                            {
                                if (!ListOfRestrictedProcess.Contains(process) && (BonusWalletCounter != null || MVIVACashBackCounter != null))

                                {
                                    result.RemainingBalance =/* (*/Convert.ToDecimal(aggWalletCounter.CounterValue) /*+ Convert.ToDecimal(BonusWalletCounter.CounterValue)).ToString()*/ + " " + BalanceCurrency;
                                    result.RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue) /*+ Convert.ToDecimal(BonusWalletCounter.CounterValue)*/;
                                    if (BonusWalletCounter.CounterValue != null)
                                        result.BounsWallet = Convert.ToDecimal(BonusWalletCounter.CounterValue);  
                                    if (MVIVACashBackCounter.CounterValue != null)
                                        result.BounsWallet += Convert.ToDecimal(MVIVACashBackCounter.CounterValue);
                                }
                                else
                                {
                                    result.RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue).ToString() + " " + BalanceCurrency;
                                    result.RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue);
                                    result.BounsWallet = 0;
                                }
                                result.Currency = BalanceCurrency;

                                result.BonusPercentage = BonusPercentage;
                                result.BonusThresholdValue = Denominations.MinimumThresholdBalance ?? 0;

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
                            result.BonusThresholdValue = Denominations.MinimumThresholdBalance ?? 0;
                            result.BounsWallet = 0;
                            if (ThreSholdDetails != null)
                            {
                                result.HasFamilyAllowance = true;
                                result.FamilyAllowanceAmount = ThreSholdDetails.Amount ?? 0;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + responseCode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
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
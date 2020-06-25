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
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string AggWalletCounter = System.Configuration.ConfigurationManager.AppSettings["AggWalletCounter"];
        private string BalanceCurrency = System.Configuration.ConfigurationManager.AppSettings["BalanceCurrency"];
        /// <summary>
        /// Get Current Balance
        /// </summary>
        /// <param name="MSISDN"> 971585003220</param>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentBalanceResponse GetCurrentBalance(string MSISDN, string process, int RegID, out int responseCode)
        {
            responseCode = 0;
            CurrentBalanceResponse result = new CurrentBalanceResponse();
            MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (BookedNumbersDetails != null)
                {
                    if (BookedNumbersDetails.RegId != RegID)
                    {
                        // var bookednumberinfo = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);

                        var ChildCheck = db.Access.FirstOrDefault(x => x.RegID == RegID && x.BookedNumberID == BookedNumbersDetails.ID);
                        if (ChildCheck != null)
                        {
                            RegID = BookedNumbersDetails.RegId ?? 0;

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
                            if (aggWalletCounter != null)
                            {
                                result.RemainingBalance = Convert.ToDecimal(aggWalletCounter.CounterValue).ToString() + " " + BalanceCurrency;
                                result.Currency = BalanceCurrency;
                                result.RemainingBalanceValue = Convert.ToDecimal(aggWalletCounter.CounterValue);
                                result.BonusPercentage = 0.5m;
                                result.BonusThresholdValue = 50;
                                result.BounsWallet = 100;
                                if (ThreSholdDetails!=null)
                                {
                                    result.HasFamilyAllowance = true;
                                    result.FamilyAllowanceAmount = ThreSholdDetails.Amount??0;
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
                            result.BonusPercentage = 0.5m;
                            result.BonusThresholdValue = 50;
                            result.BounsWallet = 100;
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
    }
}
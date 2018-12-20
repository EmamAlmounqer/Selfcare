using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.GetCurrentBalance.API
{
    public class CurrentBalance
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        /// <summary>
        /// Get Current Balance
        /// </summary>
        /// <param name="MSISDN"> 971585003220</param>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentBalanceResponse GetCurrentBalance(string MSISDN, int RegID, out int responseCode)
        {
            responseCode = 0;
            CurrentBalanceResponse result = new CurrentBalanceResponse();
            MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                if (!db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && x.RegId == RegID))
                {
                    var bookednumberinfo = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (bookednumberinfo != null) {
                        var ChildCheck = db.Access.FirstOrDefault(x => x.RegID == RegID && x.BookedNumberID == bookednumberinfo.ID);
                        if (ChildCheck != null)
                        {
                            RegID = bookednumberinfo.RegId ?? 0;
                        }
                        else
                        {
                            responseCode = -2;// phone number not found
                            return result;
                        }
                    }
                    else
                    {
                        responseCode = -2;// phone number not found
                        return result;
                    }

                }
                try
                {
                    AccountData accountDetails = null;
                    responseCode = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                    if (responseCode == CreditManagementAPIs.NobillSuccessCode)
                    {
                        result.RemainingBalance = Convert.ToDecimal(accountDetails.Balance).ToString() + " " + accountDetails.BalanceCurrency;
                        result.Currency = accountDetails.BalanceCurrency;
                        result.RemainingBalanceValue = Convert.ToDecimal(accountDetails.Balance);
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + responseCode);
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
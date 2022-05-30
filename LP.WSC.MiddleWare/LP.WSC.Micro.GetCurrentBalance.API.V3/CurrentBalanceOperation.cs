using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.GetCurrentBalance.API.V3
{
    public class CurrentBalanceOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public CurrentBalanceV3Response GetCurrentBalance(string MSISDN)
        {
            CurrentBalanceV3Response Response = new CurrentBalanceV3Response();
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
            CurrentBalance currentBalanceObj = new CurrentBalance();
            int responseCode = -1;
            int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                var userNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.BookingStatus == 1);
                if (userNumber == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Response;
                }
            }
            Response = currentBalanceObj.GetCurrentBalance(MSISDN, RegID, out responseCode);
            if (responseCode == 0)
            {
                Response.AdvanceAllowance = 0;
                Response.ShouldAllowAdvance = false;
                Response.AdvanceCredit = 0;
                Response.AdvanceFee = 0;
                Response.AdvanceDuration = 0;
                Response.AdvanceExpiryDate = "";
                Response.BonusesHistory = new List<Bonuses> { new Bonuses() { BonusAmount = 10, BonusDate = Convert.ToDateTime("2021-07-28T09:57:06Z") }, new Bonuses() { BonusAmount = 10, BonusDate = Convert.ToDateTime("2021-07-28T09:57:06Z") } };
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
    }
}
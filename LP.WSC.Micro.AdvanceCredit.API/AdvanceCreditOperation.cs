
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AdvanceCredit;
using LP.WSC.DataAccess;
using System.Data;
using System.Data.SqlClient;


namespace LP.WSC.Micro.AdvanceCredit.API
{
    public class AdvanceCreditOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public SubscribeResponse SubscribeAdvance(string MSISDN)
        {
            SubscribeResponse response = new SubscribeResponse();
            int nRegId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                nRegId = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }
            MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == nRegId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (BookedNumbersDetails != null)
                {
                    AdvanceSOS oAdvanceSOS = new AdvanceSOS();
                    int nResponse = oAdvanceSOS.AdvanceSOSRecharge(MSISDN);
                    if (nResponse == 0)
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (nResponse == -1)
                        response.Response = (new ValidationMsg())[ResponseCode.CustomerNotEligibleForAdvanceCredit].Result;
                    else
                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return response;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }
            }
        }
    }
}
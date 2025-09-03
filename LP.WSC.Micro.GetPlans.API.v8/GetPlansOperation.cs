using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using SubscribeRequest = LP.WSC.Core.POPlanServices.SubscribeRequest;
using Service = LP.WSC.Core.POPlanServices.Service;


namespace LP.WSC.Micro.GetPlans.API.V8
{
    public class GetPlansOperation : OperationBase
    {


        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds, string pluginCode, int pluginId, bool includingMVIVA)
        {
            PackDetailsResponse Results = new PackDetailsResponse();

            int regId = 0;
            Booked_Numbers number = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Results;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                               && x.BookedNumber == MSISDN
                                                                               && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Results;
                }
            }


            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Results = getPlansObj.GetPackDetails(MSISDN, SeviceIds, regId, number.ProductCode, pluginCode, pluginId, includingMVIVA, out responseCode);
            if (Results != null && responseCode == "000")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == "-1")
                Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            if (responseCode == "-2")
                Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            if (responseCode == "-3")
                Results.Response = (new ValidationMsg())[ResponseCode.MSISDNNOTELIGIBLE].Result;
            if (responseCode == "001")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Results;
        }

    }
}
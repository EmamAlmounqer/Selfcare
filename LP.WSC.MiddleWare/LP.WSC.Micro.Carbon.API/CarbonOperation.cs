using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Carbon;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Carbon.API
{
    public class CarbonOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public CarbonDetailsResponse CarbonDetails(string MSISDN)
        {
            CarbonDetailsResponse Response = new CarbonDetailsResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {

                        //get services with service type to retuern cost
                        //onther api to get status

                        //if (resultCode.ErrorCode == "000")
                        //{

                        //    return Response;
                        //}
                        //else
                        //{
                        //    Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        //    Response.Response.IsSuccess = false;
                        //    Response.Response.ErrorMessage = resultCode.Message;
                        //    Response.Response.SuccessMessage = null;
                        return Response;
                        //}
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public SetCarbonResponse SetCarbonStatus(string MSISDN)
        {
            SetCarbonResponse Response = new SetCarbonResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                       //new api to enable
                        //if (resultCode.ErrorCode == "000")
                        //{

                        //    return Response;
                        //}
                        //else
                        //{
                        //    Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        //    Response.Response.IsSuccess = false;
                        //    Response.Response.ErrorMessage = resultCode.Message;
                        //    Response.Response.SuccessMessage = null;
                        return Response;
                        //}
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public DeleteCarbonResponse DeleteCarbonStatus(string MSISDN)
        {
            DeleteCarbonResponse Response = new DeleteCarbonResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        //new api to disable
                        //if (resultCode.ErrorCode == "000")
                        //{

                        //    return Response;
                        //}
                        //else
                        //{
                        //    Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        //    Response.Response.IsSuccess = false;
                        //    Response.Response.ErrorMessage = resultCode.Message;
                        //    Response.Response.SuccessMessage = null;
                        return Response;
                        //}
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

    }
}
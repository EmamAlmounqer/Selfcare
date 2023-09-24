
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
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
            Core.POPlanServices.ResultCode  StatusresultCode;
            Core.POPlanServices.ResultCode CostresultCode;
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
                        using (POPlanServices POclient = new POPlanServices())
                        {
                            string Status = POclient.GetCustomerSurchargeStatus(MSISDN, (int)eSurchargeTypes.Carbon, out StatusresultCode);
                            List<Service> services = null;
                            services = POclient.GetServices(new ServiceRequest
                            {
                                ChannelID = 0,
                                IncludeDisabledServices = false,
                                IncludeOptionalServices = false,
                                MSISDN = MSISDN,
                                PackageTypeID = 0,
                                PackageTypeIDs = null,
                                ProductCode = Convert.ToInt32(NumbersDetails.ProductCode),
                                Promotion = null,
                                ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle },
                                ServiceIds = null,
                                ServiceTypes = new List<int>() { (int)eServiceType.CarbonFootprint }
                            }, out CostresultCode);

                            if (StatusresultCode.ErrorCode == "000" && CostresultCode.ErrorCode == "000")
                            {
                                if (services.FirstOrDefault() == null)
                                    Response.Cost = 0;
                                else
                                    Response.Cost = services.FirstOrDefault().Cost;
                                Response.Status = Status;
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {
                                Response.Response.Code = Convert.ToInt16(StatusresultCode.ErrorCode == "000" ? CostresultCode.ErrorCode : StatusresultCode.ErrorCode);
                                Response.Response.IsSuccess = false;
                                Response.Response.ErrorMessage = StatusresultCode.ErrorCode == "000" ? CostresultCode.Message : StatusresultCode.Message;
                                Response.Response.SuccessMessage = null;
                                return Response;
                            }
                        }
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
                        using (POPlanServices POclient = new POPlanServices())
                        {
                            bool IsSuccess = POclient.EnableCustomerSurcharge(MSISDN, (int)eSurchargeTypes.Carbon, out resultCode);
                            if (resultCode.ErrorCode == "000" && IsSuccess)
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {
                                Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                Response.Response.IsSuccess = false;
                                Response.Response.ErrorMessage = resultCode.Message;
                                Response.Response.SuccessMessage = null;
                                return Response;
                            }
                        }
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
                        using (POPlanServices POclient = new POPlanServices())
                        {
                            bool IsSuccess = POclient.DisableCustomerSurcharge(MSISDN, (int)eSurchargeTypes.Carbon, out resultCode);
                            if (resultCode.ErrorCode == "000" && IsSuccess)
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {
                                Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                Response.Response.IsSuccess = false;
                                Response.Response.ErrorMessage = resultCode.Message;
                                Response.Response.SuccessMessage = null;
                                return Response;
                            }
                        }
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
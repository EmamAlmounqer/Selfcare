using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Deactivation;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace LP.WSC.Micro.Deactivation.API
{
    public class DeactivationOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string ActivationOTPType = ConfigurationManager.AppSettings.Get("ActivationOTPType");
        private string ActivationCallerName = ConfigurationManager.AppSettings.Get("ActivationCallerName");

        public ReasonsResponse GetReasons()
        {
            ReasonsResponse oReasonsResponse = new ReasonsResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {

                try
                {
                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        var arrResonse = client.GetTerminationReasonsList();
                        oReasonsResponse.Reasons = new List<Reason>();
                        Reason oReason;
                        for (int i = 0; i < arrResonse.Length; i++)
                        {
                            oReason = new Reason();
                            oReason.Name = arrResonse[i].Reason;
                            oReason.Id = arrResonse[i].ID;
                            oReasonsResponse.Reasons.Add(oReason);
                        }
                        oReasonsResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return oReasonsResponse;
                    }
                }
                catch (Exception ex)
                {

                    LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-GetReasons", "ErrorMessage=" + ex.Message, null);
                    oReasonsResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return oReasonsResponse;
                }
            }
            else
            {
                oReasonsResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oReasonsResponse;
            }

        }

        public RequestOTPResponse RequestOTP(string MSISDN, string ReasonId)
        {
            RequestOTPResponse oRequestOTPResponse = new RequestOTPResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                if (string.IsNullOrEmpty(ReasonId))
                {
                    oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidReasonId].Result;
                    return oRequestOTPResponse;
                }

                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        if (oBooked_Numbers != null)
                        {
                            try
                            {
                                if (oBooked_Numbers.RegId != nRegID)
                                {
                                    if (!db.Access.Any(e => e.BookedNumberID == oBooked_Numbers.ID && e.RegID == nRegID))
                                    {
                                        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                        return oRequestOTPResponse;
                                    }
                                }
                                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                                {
                                    ActivationService.OTPRequest oOTPRequest = new ActivationService.OTPRequest();
                                    oOTPRequest.MSISDN = MSISDN;
                                    oOTPRequest.UserEmail = oBooked_Numbers.Email;
                                    oOTPRequest.CallerName = ActivationCallerName;
                                    oOTPRequest.OTPType = Convert.ToInt32(ActivationOTPType);
                                    oOTPRequest.TerminationRequest = new ActivationService.TerminationRequest() { MSISDN = MSISDN, Email = oBooked_Numbers.Email, TerminationReasonId = ReasonId };
                                    var oRequest = client.SendOTP(oOTPRequest);
                                    if (oRequest.isValid && !string.IsNullOrEmpty(oRequest.ReferenceNo))
                                    {
                                        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return oRequestOTPResponse;
                                    }
                                    else
                                    {
                                        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return oRequestOTPResponse;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-RequestOTP", "ErrorMessage=" + ex.Message, null);
                                oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                return oRequestOTPResponse;
                            }
                        }
                        else
                        {
                            oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return oRequestOTPResponse;
                        }
                    }
                    else
                    {
                        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return oRequestOTPResponse;
                    }
                }
            }
            else
            {
                oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oRequestOTPResponse;
            }

        }

        public ConfirmResponse Confirm(string MSISDN, string OTP, string ReasonId)
        {
            ConfirmResponse oConfirmResponse = new ConfirmResponse();
            string channelId = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        if (oBooked_Numbers != null)
                        {
                            try
                            {
                                if (channelId.ToLower() !="web" && oBooked_Numbers.RegId != nRegID)
                                {
                                    if (!db.Access.Any(e => e.BookedNumberID == oBooked_Numbers.ID && e.RegID == nRegID))
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                        return oConfirmResponse;
                                    }
                                }
                                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                                {
                                    ActivationService.SelfCareTerminationRequest oTerminationRequest = new ActivationService.SelfCareTerminationRequest();
                                    oTerminationRequest.MSISDN = MSISDN;
                                    oTerminationRequest.Email = oBooked_Numbers.Email;
                                    oTerminationRequest.TerminationReasonId = Convert.ToInt32(ReasonId);
                                    oTerminationRequest.OTP = OTP;
                                    var oRequest = client.SelfCareSIMTermination(oTerminationRequest);
                                    if (oRequest.IsSuccess)
                                    {
                                        NotificationEngine notification = new NotificationEngine();
                                        List<EventParam> parameterList = new List<EventParam>();
                                        parameterList = new List<EventParam>();
                                        notification.CallNotification("Deactivation/Confirm", oBooked_Numbers.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                                        if (!(db.Booked_Numbers.Any(x => x.RegId == oBooked_Numbers.RegId && x.BookedNumber != MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || db.Access.Any(e => e.RegID == oBooked_Numbers.RegId)))
                                        {
                                            if ((string)HttpClientContext.Get("APISessionId") != null)
                                            {
                                                CommonSession.ClearSessionsDB((string)HttpClientContext.Get("APISessionId"));
                                            }
                                        }
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 400)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.Invalidinput_value].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 401)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 244)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 245)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 246)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 275)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.PortInProcessNotCompleted].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 250)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.NotValidSubscriptionTypeForTermination].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 1)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 9)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.NotValidInNobill].Result;
                                        return oConfirmResponse;
                                    }
                                    else if (oRequest.ResponseCode == 14)
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.NotValidInNobill].Result;
                                        return oConfirmResponse;
                                    }
                                    else
                                    {
                                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return oConfirmResponse;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-Confirm", "ErrorMessage=" + ex.Message, null);
                                oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                return oConfirmResponse;
                            }

                        }
                        else
                        {
                            oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return oConfirmResponse;
                        }
                    }
                    else
                    {
                        oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return oConfirmResponse;
                    }
                }
            }
            else
            {
                oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oConfirmResponse;
            }

        }

        public RequestOTPResponse RequestOTPForWeb(string MSISDN, string ReasonId, string IDNumber, string IDType)
        {
            RequestOTPResponse oRequestOTPResponse = new RequestOTPResponse();
            //if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            //{
            //int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (string.IsNullOrEmpty(ReasonId))
            {
                oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidReasonId].Result;
                return oRequestOTPResponse;
            }

            using (WSCEntities db = new WSCEntities())
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }
                    var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (oBooked_Numbers != null)
                    {
                        try
                        {
                            //if (oBooked_Numbers.RegId != nRegID)
                            //{
                            //    if (!db.Access.Any(e => e.BookedNumberID == oBooked_Numbers.ID && e.RegID == nRegID))
                            //    {
                            //        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            //        return oRequestOTPResponse;
                            //    }
                            //}
                            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                            {
                                ActivationService.OTPRequest oOTPRequest = new ActivationService.OTPRequest();
                                oOTPRequest.MSISDN = MSISDN;
                                oOTPRequest.UserEmail = oBooked_Numbers.Email;
                                oOTPRequest.CallerName = ActivationCallerName;
                                oOTPRequest.OTPType = Convert.ToInt32(ActivationOTPType);
                                oOTPRequest.Channel = "Web";
                                oOTPRequest.TerminationRequest = new ActivationService.TerminationRequest() { MSISDN = MSISDN, Email = oBooked_Numbers.Email, TerminationReasonId = ReasonId, IdNumber = IDNumber, IdType = IDType };
                                var oRequest = client.SendOTP(oOTPRequest);
                                if (oRequest.isValid && !string.IsNullOrEmpty(oRequest.ReferenceNo))
                                {
                                    oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return oRequestOTPResponse;
                                }
                                else
                                {
                                    
                                    oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidIdentity].Result;
                                    return oRequestOTPResponse;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-RequestOTP", "ErrorMessage=" + ex.Message, null);
                            oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return oRequestOTPResponse;
                        }
                    }
                    else
                    {
                        oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return oRequestOTPResponse;
                    }
                }
                else
                {
                    oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return oRequestOTPResponse;
                }
            }
            //}
            //else
            //{
            //    oRequestOTPResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return oRequestOTPResponse;
            //}
        }
        public PostPaidTerminationTicketResponse PostPaidTerminationTicket(string ContactPhone, string IBAN)
        {
            int Brand;
            PostPaidTerminationTicketResponse Results = new PostPaidTerminationTicketResponse();
            WSCEntities db = new WSCEntities();
            if (!ContactPhone.StartsWith(COUNTRY_CODE)) ContactPhone = CommonUtilites.AddCountryCodeToMSISDN(ContactPhone);
            ////-------------------------------check if User Exist in SC --------------------------//
            Booked_Numbers UserNmber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.BookedNumber == ContactPhone);

                        Brand = 2;// for VM 
                       string Summary = "IBAN" + " " + ":" + " " + IBAN + "," + " " + "ContactPhone" + " " + ":" + " " + ContactPhone;
                    AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                    {
                        PhoneNo = ContactPhone,
                        Summary = Summary,
                        Description = Summary,
                        Group_ID = "",
                        Priorty = "",
                        Status = "",
                        TicketType = "",
                        TicketCategory = "End service",
                        SubTicketCategory = "Final Postpaid Deactivation",
                        Attachment = "",
                        ContactPhone = ContactPhone,
                        PendingFor = "",
                        Source = "",
                        numberLimit = "",
                        FileName = "",
                        Brand = Brand,
                        Email = UserNmber.Email



                    });

                    if (AddTicket.ErrorCode == "0")
                    {
                        Results.TicketId = AddTicket.ResultValue;
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        switch (AddTicket.ErrorCode)
                        {
                            case "API1021":
                                Results.Response = (new ValidationMsg())[ResponseCode.Exceededthelimitofdailyduplicatedticketsatthesamesource].Result;
                                return Results;
                            case "API1022":
                                Results.Response = (new ValidationMsg())[ResponseCode.SameTickethasbeenreportedDuplicatedTicketsarenotallowed].Result;
                                return Results;
                            case "-999":
                                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Results;
                            default:
                                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Results;
                        }
                    }



        }
    }
}
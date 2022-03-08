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

                    throw;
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
                        var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.RegId == nRegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        if (oBooked_Numbers != null)
                        {
                            try
                            {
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
                                LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-RequestOTP", "ErrorMessage=" + ex.Message , null);
                                throw;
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
                        var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.RegId == nRegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        if (oBooked_Numbers != null)
                        {
                            try
                            {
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
                                        if ((string)HttpClientContext.Get("APISessionId") != null)
                                        {
                                            CommonSession.ClearSessionsDB((string)HttpClientContext.Get("APISessionId"));
                                        }
                                            //CommonSession.ClearAllDbSessionsESB(new WSCEntities(), oBooked_Numbers.Email);
                                            //CommonSession.ClearAllDbSessions();
                                            CommonUtilites.UpdateNotification((int)oBooked_Numbers.RegId, "", "UnRegister");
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
                                throw;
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

        internal booleanResult LogOutSession(string sessionId)
        {
            string ChannelID = HttpClientContext.Get("ChannelID");
            using (WSCEntities db = new WSCEntities())
            {
                string userRegid = db.WSCSession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault(c => c.APIKey == "RegId") != null)?.WSCSessionData.FirstOrDefault(x => x.APIKey == "RegId").APIValue;
                if (userRegid != null)
                {


                    int userRegidInt = int.Parse(userRegid);

                    List<Booked_Numbers> _bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == userRegidInt && x.ReservationStatus == 1).ToList();
                    if (_bookedNumbers != null && _bookedNumbers.Count > 0)
                    {

                        foreach (Booked_Numbers _bookedNumber in _bookedNumbers)
                        {
                            IRestResponse response = null;
                            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCancelReservationURL"]);
                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CancelReservationApiURL"], Method.POST);
                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                            request.AddHeader("Channelid", ChannelID);
                            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                            request.AddParameter("MSISDN", _bookedNumber.BookedNumber, ParameterType.QueryString);

                            response = client1.Execute(request);

                            var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                            dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
                        }

                    }
                }

            }

            CommonSession.ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            ValidationMsg validationMsg = new ValidationMsg();
            return new booleanResult() { Response = validationMsg[ResponseCode.Success].Result };
        }

    }
}
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Deactivation;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace LP.WSC.Micro.Deactivation.API.v2
{
    public class DeactivationOperation : OperationBase
    {
        public List<int> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToIntegerList();
        public List<int> prepaidproducts = ConfigurationManager.AppSettings["prepaidproducts"].ToIntegerList();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        public bool allowotptest = bool.Parse(ConfigurationManager.AppSettings["AllowOtpTest"] ?? "false");
        public string otpTest = ConfigurationManager.AppSettings["otpTest"];
        public ConfirmResponseV2 Confirm(string MSISDN, string OTP, string ReasonId, string IBAN, string ContactNumber, string PrimaryNumber)
        {
            ConfirmResponseV2 oConfirmResponse = new ConfirmResponseV2();
            string channelId = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE) && !MSISDN.StartsWith("+") && !MSISDN.StartsWith("00"))
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

                        if (MSISDN.StartsWith("+"))
                        {
                            // Remove the "+" by taking a substring starting from the 1st index
                            MSISDN = MSISDN.Substring(1);
                        }
                        else if (MSISDN.StartsWith("00"))
                        {
                            // Remove the "00" by taking a substring starting from the 2nd index
                            MSISDN = MSISDN.Substring(2);
                        }

                        if (MSISDN.StartsWith("9660"))
                        {
                            MSISDN = MSISDN.Substring(4);
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        MSISDN = Regex.Replace(MSISDN, @"\s+", "");
                        string value;
                        string subscriptionType = "";
                        //string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                        //if (!string.IsNullOrEmpty(subscriptionType))
                        //{
                                var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                                if (oBooked_Numbers != null)
                                {
                                    try
                                    {
                                        if (channelId.ToLower() != "web" && oBooked_Numbers.RegId != nRegID)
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
                                                parameterList.Add(new EventParam() { Name='MSISDN',Value= MSISDN })
                                                notification.CallNotification("Deactivation/Confirm", oBooked_Numbers.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                                                if (!(db.Booked_Numbers.Any(x => x.RegId == oBooked_Numbers.RegId && x.BookedNumber != MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || db.Access.Any(e => e.RegID == oBooked_Numbers.RegId)))
                                                {
                                                    if ((string)HttpClientContext.Get("APISessionId") != null)
                                                    {
                                                        CommonSession.ClearSessionsDB((string)HttpClientContext.Get("APISessionId"));
                                                    }
                                                }

                                                ///---------------if post paid account need to create a tickit-----------------//
                                                string TickitId = null;
                                                if (ContactNumber != null && IBAN != null)
                                                    TickitId = PostPaidTerminationTicket(ContactNumber, IBAN, ReasonId);

                                                if (PrimaryNumber != null)
                                                    SetPrimary(PrimaryNumber);

                                                oConfirmResponse.TicketId = TickitId;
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

                          
                        //}

                        //else
                        //{
                        //    oConfirmResponse.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotDigital].Result;
                        //    return oConfirmResponse;
                        //}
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


        public string PostPaidTerminationTicket(string ContactPhone, string IBAN, string reason)
        {
            int Brand;
            // PostPaidTerminationTicketResponse Results = new PostPaidTerminationTicketResponse();
            WSCEntities db = new WSCEntities();
            if (!ContactPhone.StartsWith(COUNTRY_CODE)) ContactPhone = CommonUtilites.AddCountryCodeToMSISDN(ContactPhone);
            ////-------------------------------check if User Exist in SC --------------------------//
            Booked_Numbers UserNmber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.BookedNumber == ContactPhone);

            Brand = 2;// for VM 
            string Summary = "IBAN" + " " + ":" + " " + IBAN + "," + " " + "ContactPhone" + " " + ":" + " " + ContactPhone + "," + " " + "reason" + " " + ":" + " " + reason;
            AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
            {
                PhoneNo = ContactPhone,
                Summary = Summary,
                Description = Summary,
                Group_ID = "",
                Priorty = "",
                Status = "",
                TicketType = "",
                TicketCategory = "11",//"End service",
                SubTicketCategory = "86",// "Final Postpaid Deactivation",
                Attachment = "",
                ContactPhone = ContactPhone,
                PendingFor = "",
                Source = "",
                numberLimit = "",
                FileName = "",
                Brand = Brand,
                Email = UserNmber?.Email



            });

            if (AddTicket.ErrorCode == "0")
            {
                return AddTicket.ResultValue;
            }
            else
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Deactivation-AddTicket", "AddTicket=" + AddTicket, ContactPhone);
                return null;
            }



        }


        public bool SetPrimary(string MSISDN)
        {
            ResultCode resultCode;
            List<Access> access = new List<Access>();
            booleanResult result = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                    var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (bookedNumberId == null)
                    {

                        return false;

                    }
                    else
                    {
                        List<int> numbersforAccess = db.Access.Where(z => z.RegID == FatherRegidInt && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                        // List<Booked_Numbers> numbersWitheAcces = db.Booked_Numbers.Include("Registration").Where(y => numbersforAccess.Contains(y.ID) && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.initial)).ToList<Booked_Numbers>();
                        List<Booked_Numbers> Numbers = db.Booked_Numbers.Where(x => x.RegId == bookedNumberId.RegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList<Booked_Numbers>();
                        //if (numbersWitheAcces.Count > 0)
                        //{
                        // Numbers.AddRange(numbersWitheAcces);
                        // }


                        foreach (Booked_Numbers number in Numbers)
                        {
                            if (number.ID == bookedNumberId.ID)
                            {
                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID);
                                bookednumber.IsPrimary = true;
                                db.SaveChanges();
                                //----------------------Update Notification engine with new Primary Number ---------------------------------------------
                                try
                                {
                                    NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                                    bool callNotification = UpdateCustomerPreferences.ToParent(bookednumber.Email, MSISDN, false);
                                }
                                catch (Exception e)
                                {

                                }
                                //---------------------Update Prodact Offering with new Primary Number--------------------------------------------------
                                POPlanServices POPlanClient = new POPlanServices();
                                POPlanClient.UpdateCustomerInfo(new SRECustomerInfo() { Email = bookednumber.Email, SponsorCustomerMSISDN = MSISDN }, out resultCode);

                            }
                            else
                            {

                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                if (bookednumber != null)
                                {
                                    bookednumber.IsPrimary = false;
                                    db.SaveChanges();
                                }
                            }

                        }

                        return true;
                        //return result;

                    }

                }
                catch (Exception ex)
                {

                    return false;
                    //return result;
                }

            }

        }
    }



}
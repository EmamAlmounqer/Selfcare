using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.Family.DataContract;
using VMSA.Common.AuditLog;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.NotificationIntegration;
using System.Text.RegularExpressions;
using LP.WSC.NobillCommunicator.NumberManagementCalls;

namespace LP.WSC.Micro.Family.V3
{
    public class FamilyOperation : OperationBase
    {
        private int FiveGCategory = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FiveGCategory"]);
        private string searchPattern = System.Configuration.ConfigurationManager.AppSettings["searchPattern"];
        private List<int> lstVanityIds = System.Configuration.ConfigurationManager.AppSettings["lstVanityIds"].ToIntegerList();
        private int pageSize = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageSize"]);
        private int pageIndex = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageIndex"]);
        private bool _enableCodeCheck = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableCodeCheck"]);
        private string _postpaidCodes = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["postpaidproducts"]);
        public booleanResult SaveSelectedPlan(string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode, bool Is5G)
        {
            try
            {
                int responseCode = 0;
                booleanResult Results = new booleanResult();
                int MainRegId = 0;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                if (MainRegId != 0)
                {
                    if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                        return Results;
                    }
                    using (WSCEntities db = new WSCEntities())
                    {
                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        if (oCustomerAgeRange != null)
                        {
                            // check if have pending family onboarding
                            var bookedNumberIds = db.UserSelectedPlan.Where(x => x.RegId == MainRegId && x.BookedNumberId!=null).Select(x => x.BookedNumberId);
                            if(bookedNumberIds!=null && bookedNumberIds.Count()>0 && db.Booked_Numbers.Any(x=> bookedNumberIds.Contains(x.ID) && (x.ReservationStatus==1 ||(x.ReservationStatus==3 && x.BookingStatus==0))))
                            {
                                Results.Response = (new ValidationMsg())[ResponseCode.HavePendingFamilyNumber].Result;
                                return Results;

                            }
                            // check if have pending family onboarding

                            if (oCustomerAgeRange.SubRegId == MainRegId)
                            {
                                //
                                Registration UserEmail = db.Registration.FirstOrDefault(x => x.ID == MainRegId);
                                if (Is5G)
                                {
                                    Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && ((x.ReservationStatus == 3 && x.BookingStatus != 1) || x.ReservationStatus == 1));
                                    if (oBooked_Numbers != null)
                                    {
                                        NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(oBooked_Numbers.BookedNumber);
                                        if (numberDetails.Number.Category != FiveGCategory)
                                        {
                                            NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                                            Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                                            if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                                            {
                                                responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(oBooked_Numbers.BookedNumber);
                                                if (responseCode == 0)
                                                {
                                                    oBooked_Numbers.ReservationStatus = (int)ReservationType.cancel;
                                                    oBooked_Numbers.CancelReservationTime = DateTime.Now;
                                                    db.SaveChanges();

                                                    //----------------Reserve 5G Numbers -----------------------------------------//
                                                    string ChannelID = "Android";
                                                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                                    {
                                                        ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                                    }
                                                    string DeviceID = string.Empty;
                                                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                                    {
                                                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                                    }
                                                    IRestResponse response = null;
                                                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseFamilyReservationURL"]);
                                                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["FamilyReservationApiURL"], RestSharp.Method.POST);
                                                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));

                                                    request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);
                                                    request.AddParameter("Email", UserEmail.Email, ParameterType.QueryString);
                                                    request.AddParameter("process", "Family", ParameterType.QueryString);

                                                    request.AddParameter("lang", "en", ParameterType.QueryString);


                                                    response = client.Execute(request);
                                                    ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                                    oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);

                                                    //----------------Reserve 5G Numbers -----------------------------------------//
                                                }
                                                else
                                                {
                                                    Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                                    return Results;
                                                }
                                            }
                                            else
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                                return Results;
                                            }

                                        }

                                    }
                                    else
                                    {
                                        NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                                        Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                                        if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                                        {

                                            //----------------Reserve 5G Numbers -----------------------------------------//
                                            string ChannelID = "Android";
                                            if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                            {
                                                ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                            }
                                            string DeviceID = string.Empty;
                                            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                            {
                                                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                            }
                                            IRestResponse response = null;
                                            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseFamilyReservationURL"]);
                                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["FamilyReservationApiURL"], RestSharp.Method.POST);
                                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));

                                            request.AddHeader("Channelid", ChannelID);
                                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

                                            request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);
                                            request.AddParameter("Email", UserEmail.Email, ParameterType.QueryString);
                                            request.AddParameter("process", "Family", ParameterType.QueryString);


                                            request.AddParameter("lang", "en", ParameterType.QueryString);


                                            response = client.Execute(request);
                                            ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                            oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);

                                            //----------------Reserve 5G Numbers -----------------------------------------//


                                        }
                                        else
                                        {
                                            Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                            return Results;
                                        }
                                    }
                                }
                                else
                                {
                                    Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && ((x.ReservationStatus == 3 && x.BookingStatus != 1) || x.ReservationStatus == 1));
                                    if (oBooked_Numbers != null && !oBooked_Numbers.IsMNP)
                                    {


                                        NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(oBooked_Numbers.BookedNumber);
                                        if (numberDetails.Number.Category == FiveGCategory &&(!_enableCodeCheck && (_postpaidCodes.Contains(productCode))))
                                        {
                                            responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(oBooked_Numbers.BookedNumber);
                                            if (responseCode == 0)
                                            {
                                                oBooked_Numbers.ReservationStatus = (int)ReservationType.cancel;
                                                oBooked_Numbers.CancelReservationTime = DateTime.Now;
                                                db.SaveChanges();
                                            }
                                        }
                                    }


                                }

                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == MainRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                        if (oCustomerAgeRange.BookedNumberId != null)
                                        {
                                            if ((oBooked_Numbers == null || oBooked_Numbers.ReservationStatus == (int)ReservationType.Termination) || (oBooked_Numbers.BookingStatus == 1 && oBooked_Numbers.ReservationStatus == (int)ReservationType.commit))
                                            {
                                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                                {
                                                    CreationDate = DateTime.Now,
                                                    IsDiscounted = false,
                                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                    PromotionIDs = PromotionCodes,
                                                    RegId = MainRegId,
                                                    ProductCode = productCode,
                                                    BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                                };
                                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                if (oCustomerAgeRange.Booked_Numbers != null)
                                                {
                                                    if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                        oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                    else
                                                    {
                                                        Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                        if (usernumbers != null)
                                                        {
                                                            oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                            usernumbers.ProductCode = productCode;
                                                        }
                                                    }
                                                }

                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                            else if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus == 0 && oCustomerAgeRange.Booked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                            }
                                            else
                                            {
                                                vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                if (oCustomerAgeRange.Booked_Numbers != null)
                                                {
                                                    if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                        oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                    else
                                                    {
                                                        Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                        if (usernumbers != null)
                                                        {
                                                            oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                            usernumbers.ProductCode = productCode;
                                                        }
                                                    }
                                                }
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                        }
                                        else
                                        {
                                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                            {
                                                CreationDate = DateTime.Now,
                                                IsDiscounted = false,
                                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                PromotionIDs = PromotionCodes,
                                                RegId = MainRegId,
                                                ProductCode = productCode,
                                            };
                                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                            if (oCustomerAgeRange.Booked_Numbers != null)
                                            {
                                                if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                else
                                                {
                                                    Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                    if (usernumbers != null)
                                                    {
                                                        oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                        usernumbers.ProductCode = productCode;
                                                    }
                                                }
                                            }
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            //vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                            //db.SaveChanges();
                                            //Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                        if (oCustomerAgeRange.Booked_Numbers != null)
                                        {
                                            if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                            else
                                            {
                                                Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                if (usernumbers != null)
                                                {
                                                    oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                    usernumbers.ProductCode = productCode;
                                                }
                                            }
                                        }
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    var ChildNumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.ReservationStatus == 1 && x.RegId == MainRegId);


                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = MainRegId,
                                        IsProductB = false,
                                        ProductCode = productCode,
                                        BookedNumberId = ChildNumber?.ID
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    if (ChildNumber != null) ChildNumber.ProductCode = productCode;
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                Registration UserEmail = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                if (Is5G)
                                {
                                    Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && ((x.ReservationStatus == 3 && x.BookingStatus != 1) || x.ReservationStatus == 1));
                                    if (oBooked_Numbers != null)
                                    {
                                        NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(oBooked_Numbers.BookedNumber);
                                        if (numberDetails.Number.Category != FiveGCategory)
                                        {
                                            NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                                            Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                                            if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                                            {
                                                responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(oBooked_Numbers.BookedNumber);
                                                if (responseCode == 0)
                                                {
                                                    oBooked_Numbers.ReservationStatus = (int)ReservationType.cancel;
                                                    oBooked_Numbers.CancelReservationTime = DateTime.Now;
                                                    db.SaveChanges();

                                                    //----------------Reserve 5G Numbers -----------------------------------------//
                                                    string ChannelID = "Android";
                                                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                                    {
                                                        ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                                    }
                                                    string DeviceID = string.Empty;
                                                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                                    {
                                                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                                    }
                                                    IRestResponse response = null;
                                                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseFamilyReservationURL"]);
                                                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["FamilyReservationApiURL"], RestSharp.Method.POST);
                                                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                                    request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);

                                                    request.AddParameter("Email", UserEmail.Email, ParameterType.QueryString);
                                                    request.AddParameter("process", "Family", ParameterType.QueryString);

                                                    request.AddParameter("lang", "en", ParameterType.QueryString);


                                                    response = client.Execute(request);
                                                    ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                                    //----------------Reserve 5G Numbers -----------------------------------------//
                                                }
                                                else
                                                {
                                                    Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                                    return Results;
                                                }
                                            }
                                            else
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                                return Results;
                                            }

                                        }

                                    }
                                    else
                                    {
                                        NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                                        Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                                        if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                                        {

                                            //----------------Reserve 5G Numbers -----------------------------------------//
                                            string ChannelID = "Android";
                                            if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                            {
                                                ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                            }
                                            string DeviceID = string.Empty;
                                            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                            {
                                                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                            }
                                            IRestResponse response = null;
                                            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseFamilyReservationURL"]);
                                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["FamilyReservationApiURL"], RestSharp.Method.POST);
                                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));

                                            request.AddHeader("Channelid", ChannelID);
                                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

                                            request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);
                                            request.AddParameter("Email", UserEmail.Email, ParameterType.QueryString);
                                            request.AddParameter("process", "Family", ParameterType.QueryString);

                                            request.AddParameter("lang", "en", ParameterType.QueryString);


                                            response = client.Execute(request);
                                            ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                            //----------------Reserve 5G Numbers -----------------------------------------//


                                        }
                                        else
                                        {
                                            Results.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                                            return Results;
                                        }
                                    }
                                }
                                else
                                {

                                    Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && ((x.ReservationStatus == 3 && x.BookingStatus != 1) || x.ReservationStatus == 1));
                                    if (oBooked_Numbers != null && !oBooked_Numbers.IsMNP)
                                    {
                                        NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(oBooked_Numbers.BookedNumber);
                                        if (numberDetails.Number.Category == FiveGCategory)
                                        {
                                            responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(oBooked_Numbers.BookedNumber);
                                            if (responseCode == 0)
                                            {
                                                oBooked_Numbers.ReservationStatus = (int)ReservationType.cancel;
                                                oBooked_Numbers.CancelReservationTime = DateTime.Now;
                                                db.SaveChanges();
                                            }
                                        }
                                    }



                                }
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        if (oUserSelectedPlan.ServicePaymentId == null || oUserSelectedPlan.ServicePayment.IsConfirmed == true)
                                        {
                                            vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                            var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                            if (registration != null && productCode == null)
                                                registration.ProductCode = productCode;
                                            Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                            oBooked_Numbers.ProductCode = productCode;
                                            if (oCustomerAgeRange.Booked_Numbers != null)
                                            {
                                                if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                else
                                                {
                                                    Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                    if (usernumbers != null)
                                                    {
                                                        oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                        usernumbers.ProductCode = productCode;
                                                    }
                                                }
                                            }
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                        else
                                            Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);

                                        var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                        if (registration != null && registration.ProductCode == null)
                                            registration.ProductCode = productCode;

                                        if (oCustomerAgeRange.Booked_Numbers != null)
                                        {
                                            if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                                oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                            else
                                            {
                                                Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                                if (usernumbers != null)
                                                {
                                                    oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                    usernumbers.ProductCode = productCode;
                                                }
                                            }
                                        }

                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = (int)oCustomerAgeRange.SubRegId,
                                        BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                        IsProductB = false,
                                        ProductCode = productCode,
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    if (oCustomerAgeRange.Booked_Numbers != null)
                                    {
                                        if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                                            oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                        else
                                        {
                                            Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                                            if (usernumbers != null)
                                            {
                                                oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                                usernumbers.ProductCode = productCode;
                                            }
                                        }
                                    }
                                    var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                    if (registration != null && registration.ProductCode == null)
                                        registration.ProductCode = productCode;

                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }

                            }
                        }
                        else
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        //-----add new check for number product code -------------------

                        if (oCustomerAgeRange.Booked_Numbers != null)
                        {
                            if (oCustomerAgeRange.Booked_Numbers.ReservationStatus == 1 || oCustomerAgeRange.Booked_Numbers.ReservationStatus == 3)
                            {
                                oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;

                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan.BookedNumberId == null || oUserSelectedPlan.BookedNumberId == 0)
                                    oUserSelectedPlan.BookedNumberId = oCustomerAgeRange.Booked_Numbers.ID;
                            }


                            db.SaveChanges();
                        }
                        else
                        {

                            Booked_Numbers usernumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus != 1)));
                            if (usernumbers != null)
                            {
                                oCustomerAgeRange.BookedNumberId = usernumbers.ID;
                                usernumbers.ProductCode = productCode;

                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan.BookedNumberId == null || oUserSelectedPlan.BookedNumberId == 0)
                                    oUserSelectedPlan.BookedNumberId = usernumbers.ID;
                            }

                            db.SaveChanges();
                        }

                        //-----add new check for number product code -------------------
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                }
                return Results;


            }
            catch (Exception ex)
            {
                booleanResult Results = new booleanResult();
                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Results;
            }
        }
        private void vUpdateUserSelectedPlan(UserSelectedPlan oUserSelectedPlan, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            oUserSelectedPlan.CreationDate = DateTime.Now;
            oUserSelectedPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
            oUserSelectedPlan.PromotionIDs = PromotionCodes;
            oUserSelectedPlan.ProductCode = productCode;
        }
    }
}
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.CallMeBack;
using LP.WSC.Core.SessionsManagement;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using System.Configuration;
using System.Collections.Generic;
using LP.WSC.Core.Utilites;
using RestSharp;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using Newtonsoft.Json;

namespace LP.WSC.Micro.CallMeBack.API
{
    public class CallMeBackOperation : OperationBase
    {
        private static decimal ValidAmount = Convert.ToDecimal(ConfigurationManager.AppSettings["ValidAmount"]);
        private static int Limit = Convert.ToInt16(ConfigurationManager.AppSettings["Limit"]);
        private static int PeriodinDays = Convert.ToInt16(ConfigurationManager.AppSettings["PeriodinDays"]);
        private static int HistoryNumbersCount = Convert.ToInt16(ConfigurationManager.AppSettings["HistoryNumbersCount"]);

        public AddDestionationNumbersResponse Submit(string DestionationNumber)
        {
            AddDestionationNumbersResponse Results = new AddDestionationNumbersResponse();
            int regId = 0;

            try
            {

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            if (regId != 0)
            {


                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (BookedNumber != null)
                    {
                        // check the User Blance if the User Balance more than 0.045 it will return error 


                        string DeviceID = string.Empty;
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                        }
                        IRestResponse response = null;
                        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseUserBalance"]);
                        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CurrentAPIURL"], Method.GET);
                        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request.AddHeader("Channelid", ChannelID);
                        request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        request.AddHeader("Virgin-Device-Id", DeviceID);
                        request.AddParameter("MSISDN", BookedNumber.BookedNumber, ParameterType.QueryString);

                        response = client.Execute(request);
                        if (response.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Results;
                        }

                        var CurrentBalanceResponse = JsonConvert.DeserializeObject<CurrentBalanceResponse>(response.Content);
                        if (CurrentBalanceResponse.RemainingBalanceValue > ValidAmount)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.Seemsyouhavesufficientfundsinyourwalletforcall].Result;
                            return Results;

                        }

                        // check  if the Customer reach the maximam it will return Erroe 
                        DateTime ValidPeriod = DateTime.Now.AddDays(-1 * PeriodinDays);
                        List<CallMeBackHistory> _callMeBackHistory = db.CallMeBackHistory.Where(x => x.RegId == regId && x.MSISDN == BookedNumber.BookedNumber && x.RequestDate >= ValidPeriod).ToList();
                        if (_callMeBackHistory != null && _callMeBackHistory.Count > Limit)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheLimit].Result;
                            return Results;
                        }


                        // els it will send the Notefication And Saved the Record in the datbase 

                        NotificationEngine notification = new NotificationEngine();
                        List<EventParam> parameterList = new List<EventParam>();

                        parameterList = new List<EventParam>();
                        parameterList.Add(new EventParam() { Name = "DestionationNumber", Value = DestionationNumber });
                        parameterList.Add(new EventParam() { Name = "MSISDN", Value = BookedNumber.BookedNumber });



                        notification.CallNotification("CallMeBack/Submit", BookedNumber.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                        CallMeBackHistory AddHistory = new DataAccess.CallMeBackHistory();
                        AddHistory.RegId = regId;
                        AddHistory.RequestDate = DateTime.Now;
                        AddHistory.DestionationNumber = DestionationNumber;
                        AddHistory.MSISDN = BookedNumber.BookedNumber;
                        db.CallMeBackHistory.Add(AddHistory);
                        db.SaveChanges();

                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;


                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        return Results;
                    }

                }
            }
            return Results;
        }

        public CallMeBackHistoryResponse CallMeBackHistory()
        {
            CallMeBackHistoryResponse Results = new CallMeBackHistoryResponse();
            int regId = 0;
            try
            {

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (BookedNumber != null)
                    {
                        DateTime ValidPeriod = DateTime.Now.AddDays(-1 * PeriodinDays);
                        List<CallMeBackHistory> _callMeBackHistory = db.CallMeBackHistory.Where(x => x.RegId == regId && x.MSISDN == BookedNumber.BookedNumber ).OrderByDescending(x=>x.RequestDate).DistinctBy(x=>x.DestionationNumber).Take(HistoryNumbersCount).ToList();
                        if (_callMeBackHistory != null)
                        {
                            Results.CallMeBackHistory = new List<string>();
                            foreach (CallMeBackHistory number in _callMeBackHistory)
                            {
                               
                                Results.CallMeBackHistory.Add(number.DestionationNumber);
                            }
                            


                        }
                        else
                        {
                            Results.CallMeBackHistory = new List<string>();

                        }

                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        return Results;
                    }
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public CheckLimitReachedResponse CheckLimitReached()
        {
            CheckLimitReachedResponse Results = new CheckLimitReachedResponse();

            int regId = 0;

            try
            {

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (BookedNumber != null)
                    {
                        DateTime ValidPeriod = DateTime.Now.AddDays(-1 * Limit);
                        List<CallMeBackHistory> _callMeBackHistory = db.CallMeBackHistory.Where(x => x.RegId == regId && x.MSISDN == BookedNumber.BookedNumber && x.RequestDate >= ValidPeriod).ToList();
                        if (_callMeBackHistory != null && _callMeBackHistory.Count > Limit)
                        {
                            Results.LimitReached = true;


                        }
                        else
                        {
                            Results.LimitReached = false;

                        }

                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        return Results;
                    }
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationContract;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.MarketingAds;

using Newtonsoft.Json;
using RestSharp;

namespace LP.WSC.Micro.MarketingAds.API.V1
{
    public class MarketingAdsOperation : OperationBase
    {
        private static string sematiUserName = ConfigurationManager.AppSettings["sematiUserName"];
        private static string sematiPassword = ConfigurationManager.AppSettings["sematiPassword"];
        private static string sematiGetCallRegistryUrl = ConfigurationManager.AppSettings["sematiGetCallRegistryUrl"];
        private static string sematiPostCallRegistryUrl = ConfigurationManager.AppSettings["sematiPostCallRegistryUrl"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public GetStatusResponse getStatus(string MSISDN)
        {
            GetStatusResponse Result = new GetStatusResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = MSISDN.Replace(" ", "");
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            }

            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    regId = Convert.ToInt32(number.RegId);
                    if (number == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }
                }

                try
                {
                    var clientexternal = new RestClient(sematiGetCallRegistryUrl);
                    var requestexternal = new RestRequest(Method.GET);
                    requestexternal.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(sematiUserName + ":" + sematiPassword)));
                    requestexternal.AddHeader("Content-Type", "application/json");
                    requestexternal.AddParameter("consestType", "external_call");
                    requestexternal.AddParameter("mobileNumber", MSISDN);


                    var response = clientexternal.Execute(requestexternal);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        string responseContent = response.Content;
                        //Result.AllowedExternalCall = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        var DeserializeRE = JsonConvert.DeserializeObject<Root>(responseContent);
                        Result.AllowedExternalCall = DeserializeRE.callRegistryServicesList.FirstOrDefault().allow;

                    }


                    var clientinternal = new RestClient(sematiGetCallRegistryUrl);
                    var requestinternal = new RestRequest(Method.GET);
                    requestinternal.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(sematiUserName + ":" + sematiPassword)));
                    requestinternal.AddHeader("Content-Type", "application/json");
                    requestinternal.AddParameter("consestType", "internal_call");
                    requestinternal.AddParameter("mobileNumber", MSISDN);


                    var responseinternal = clientinternal.Execute(requestinternal);

                    if (responseinternal.StatusCode == HttpStatusCode.OK)
                    {
                        string responseContent = responseinternal.Content;
                        var DeserializeRE = JsonConvert.DeserializeObject<Root>(responseContent);
                        Result.AllowedInternalCall = DeserializeRE.callRegistryServicesList.FirstOrDefault().allow;

                    }

                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;

                }
                catch (Exception e)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Result;
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public PostStatusResponse SetStatus(StatusRequest StatusRequest)
        {
            PostStatusResponse Result = new PostStatusResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                if (!string.IsNullOrEmpty(StatusRequest.phoneNumber))
                {
                    StatusRequest.phoneNumber = StatusRequest.phoneNumber.Replace(" ", "");
                    StatusRequest.phoneNumber = StatusRequest.phoneNumber.StartsWith(COUNTRY_CODE) ? StatusRequest.phoneNumber : COUNTRY_CODE + StatusRequest.phoneNumber;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == StatusRequest.phoneNumber && p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (number == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }
                }
                ApitStatusRequest RequestData = new ApitStatusRequest();

                RequestData.phoneNumber = StatusRequest.phoneNumber;
                RequestData.allow = StatusRequest.allow;
                RequestData.consestType = StatusRequest.consestType;
                RequestData.channel = HttpClientContext.Get("ChannelID");

                string requestData = Newtonsoft.Json.JsonConvert.SerializeObject(RequestData);

                //if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                //{
                //    regId = int.Parse(ClientContext.Instance["RegId"]);
                int responseCode = -1;
                try
                {
                    var client = new RestClient(sematiPostCallRegistryUrl);
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(sematiUserName + ":" + sematiPassword)));
                    request.AddHeader("Content-Type", "application/json");
                    request.AddParameter("application/json", requestData, ParameterType.RequestBody);

                    var response = client.Execute(request);

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        NotificationEngine notification = new NotificationEngine();
                        List<Core.Utilites.EventParam> parameterList = new List<Core.Utilites.EventParam>();


                        parameterList = new List<Core.Utilites.EventParam>();
                        parameterList.Add(new Core.Utilites.EventParam() { Name = "MSISDN", Value = StatusRequest.phoneNumber });
                        parameterList.Add(new Core.Utilites.EventParam() { Name = "allow", Value = StatusRequest.allow.ToString() });
                        parameterList.Add(new Core.Utilites.EventParam() { Name = "consestType", Value = StatusRequest.consestType });

                        notification.CallNotification("MarketingAds/Status", StatusRequest.phoneNumber, new Core.Utilites.PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        LP.WSC.Core.Logs.Logs.Error(null, "");
                        return Result;
                    }
                }
                catch (Exception e)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    return Result;
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }
    }
}

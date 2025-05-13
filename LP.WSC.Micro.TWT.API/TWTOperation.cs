using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.TWT;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using System.Text.RegularExpressions;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.MNPValidation;
using LP.WSC.Core.MNPIntegration;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestSharp;
using System.Text;

namespace LP.WSC.Micro.TWT.API
{
    public class TWTOperation : OperationBase
    {

        private static string _baseAddress = ConfigurationManager.AppSettings["TWTBaseAddress"];
        private static string TWTeligibilityService = ConfigurationManager.AppSettings["TWTeligibilityService"];

        private static string TWTUserNameAndPassword = ConfigurationManager.AppSettings["TWTUserNameAndPassword"];

        
        public GetWPUrlResponse GetTWTWebUrl(string msisdn)
        {
            GetWPUrlResponse oGetWPUrlResponse = new GetWPUrlResponse();
            using (WSCEntities db = new WSCEntities())
            {
                var booked_Number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == msisdn && p.ReservationStatus == 3 && p.BookingStatus == 1);
                if (booked_Number == null)
                {
                    oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.InvalidMSISDN].Result;
                    return oGetWPUrlResponse;
                }
                string language = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
                GetWPUrlRequest oGetWPUrlRequest = new GetWPUrlRequest()
                {
                    msisdn = msisdn,
                    transactionID = Guid.NewGuid().ToString(),
                    transactionTimestamp = GetTimestamp(DateTime.Now),
                    language = language
                };
                var client = new RestClient($"{_baseAddress}api/v1/twt/getWPUrl");
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword))); request.AddJsonBody(oGetWPUrlRequest);
                //request.AddParameter(JsonConvert.SerializeObject(oGetWPUrlRequest), ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var statusCode = JsonConvert.DeserializeObject<dynamic>(response.Content).statusCode;
                    if(statusCode == 0)
                    {
                        oGetWPUrlResponse.webviewUrl = JsonConvert.DeserializeObject<dynamic>(response.Content).webviewUrl;
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                        return oGetWPUrlResponse;
                    }
                    else
                    {
                        Core.Logs.Logs.IntegrationError("GetWPUrl", "TWT Response: " + response.Content);
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.FAILED].Result;
                        return oGetWPUrlResponse;
                    }
                }
                else
                {
                    Core.Logs.Logs.IntegrationError("GetWPUrl", "TWT Response: " + response.Content);
                    oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.FAILED].Result;
                    return oGetWPUrlResponse;
                }
            }
        }


        public GetWPUrlResponse getWPUrlPrizeHistory(string msisdn)
        {
            GetWPUrlResponse oGetWPUrlResponse = new GetWPUrlResponse();
            using (WSCEntities db = new WSCEntities())
            {
                var booked_Number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == msisdn && p.ReservationStatus == 3 && p.BookingStatus == 1);
                if (booked_Number == null)
                {
                    oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.InvalidMSISDN].Result;
                    return oGetWPUrlResponse;
                }

                string language= !string.IsNullOrEmpty(ClientContext.Instance["Virgin-Lang"]) ? ClientContext.Instance["Virgin-Lang"] : "en";
                GetWPUrlRequest oGetWPUrlRequest = new GetWPUrlRequest()
                {
                    msisdn = msisdn,
                    transactionID = Guid.NewGuid().ToString(),
                    transactionTimestamp = GetTimestamp(DateTime.Now),
                    language = language
                };
                var client = new RestClient($"{_baseAddress}api/v1/twt/getWPUrlPrizeHistory");
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword))); request.AddJsonBody(oGetWPUrlRequest);
                //request.AddParameter(JsonConvert.SerializeObject(oGetWPUrlRequest), ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var statusCode = JsonConvert.DeserializeObject<dynamic>(response.Content).statusCode;
                    if (statusCode == 0)
                    {
                        oGetWPUrlResponse.webviewUrl = JsonConvert.DeserializeObject<dynamic>(response.Content).webviewUrl;
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                        return oGetWPUrlResponse;
                    }
                    else
                    {
                        Core.Logs.Logs.IntegrationError("GetWPUrl", "TWT Response: " + response.Content);
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.FAILED].Result;
                        return oGetWPUrlResponse;
                    }
                }
                else
                {
                    Core.Logs.Logs.IntegrationError("GetWPUrl", "TWT Response: " + response.Content);
                    oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.FAILED].Result;
                    return oGetWPUrlResponse;
                }
            }


            return oGetWPUrlResponse;
        }


        public GetTWTeligibilityResponse GetTWTeligibility(string msisdn)
        {
            GetTWTeligibilityResponse oGetTWTeligibilityResponse = new GetTWTeligibilityResponse();
            var client = new RestClient(string.Format(TWTeligibilityService, msisdn));
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword)));
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var statusCode = JsonConvert.DeserializeObject<dynamic>(response.Content).statusCode;
                if (statusCode == 0)
                {
                    Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                    oGetTWTeligibilityResponse.isEligible = JsonConvert.DeserializeObject<dynamic>(response.Content).eligibleForGame;
                    oGetTWTeligibilityResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                    return oGetTWTeligibilityResponse;
                }
                else
                {
                    Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                    oGetTWTeligibilityResponse.isEligible = false;
                    oGetTWTeligibilityResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                    return oGetTWTeligibilityResponse;
                }
            }
            else
            {
                Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                oGetTWTeligibilityResponse.isEligible = false;
                oGetTWTeligibilityResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                return oGetTWTeligibilityResponse;
            }

        }


        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }

    }
}
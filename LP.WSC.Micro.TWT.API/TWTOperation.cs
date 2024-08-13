using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TaxInvoiceSystemIntegration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.TWT;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;

namespace LP.WSC.Micro.TWT.API
{
    public class TWTOperation : OperationBase
    {
        private static string _baseAddress = ConfigurationManager.AppSettings["TWTBaseAddress"];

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
                GetWPUrlRequest oGetWPUrlRequest = new GetWPUrlRequest()
                {
                    msisdn = msisdn,
                    transactionID = Guid.NewGuid().ToString(),
                    transactionTimestamp = GetTimestamp(DateTime.Now)
                };
                var client = new RestClient($"{_baseAddress}api/v1/twt/getWPUrl");
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(oGetWPUrlRequest);
                //request.AddParameter(JsonConvert.SerializeObject(oGetWPUrlRequest), ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    GetWPUrl oGetWPUrl = JsonConvert.DeserializeObject<GetWPUrl>(response.Content);
                    if (oGetWPUrl != null && oGetWPUrl.statusCode == 0)
                    {
                        oGetWPUrlResponse.webviewUrl = oGetWPUrl.webviewUrl;
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.Success].Result;
                        return oGetWPUrlResponse;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("GetWPUrl", "TWT Response: " + response.Content);
                        oGetWPUrlResponse.Response = new ValidationMsg()[ResponseCode.FAILED].Result;
                        return oGetWPUrlResponse;
                    }
                }
            }


            return oGetWPUrlResponse;
        }

        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }
    }
}
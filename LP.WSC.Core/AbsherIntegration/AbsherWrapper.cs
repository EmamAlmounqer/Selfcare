using LP.Core.Utilities.Exceptions;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using System.Threading.Tasks;
using LP.WSC.Core.Logs;
using LP.WSC.Core.SessionsManagement;
using System.Threading;

namespace LP.WSC.Core.AbsherIntegration
{
    public static class AbsherProxy
    {
        private static string _baseAddress = ConfigurationManager.AppSettings["AbsherProxyBaseAddress"];
        private static string _username = ConfigurationManager.AppSettings["AbsherProxyUsername"];
        private static string _password = ConfigurationManager.AppSettings["AbsherProxyPassword"];

        public static AbsherCreateJWTTokenResponse CreateJWTToken(AbsherCreateJWTTokenRequest request)
        {
            AbsherCreateJWTTokenResponse createJWTTokenResponse = new AbsherCreateJWTTokenResponse();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(authToken));

                var myContent = JsonConvert.SerializeObject(request);
                var buffer = Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = client.PostAsync("api/v1/absher/api/createJWTToken", byteContent).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    createJWTTokenResponse = JsonConvert.DeserializeObject<AbsherCreateJWTTokenResponse>(result);
                }
                else
                {
                    Log("CAS-createJWTToken", request.ToString(), response);
                }
            }
            catch (LPBizException ex)
            {
                throw ex;
            }

            return createJWTTokenResponse;
        }

        public static AbsherGetStatusJwtTokenResponse GetStatusJwtToken(AbsherGetStatusJwtTokenRequest request)
        {
            AbsherGetStatusJwtTokenResponse getStatusJwtTokenResponse = new AbsherGetStatusJwtTokenResponse();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(authToken));

                var myContent = JsonConvert.SerializeObject(request);
                var buffer = Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = client.PostAsync($"api/v1/absher/api/getStatusJwtToken", byteContent).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    getStatusJwtTokenResponse = JsonConvert.DeserializeObject<AbsherGetStatusJwtTokenResponse>(result);
                }
                else
                {
                    Log("CAS-getStatusJwtToken", request.ToString(), response);
                }
            }
            catch (LPBizException ex)
            {
                throw ex;
            }

            return getStatusJwtTokenResponse;
        }

        public static AbsherUpdateMobileNumberResponse UpdateMobileNumber(AbsherUpdateMobileNumberRequest request)
        {
            AbsherUpdateMobileNumberResponse updateMobileNumberResponse = new AbsherUpdateMobileNumberResponse();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                        Convert.ToBase64String(authToken));

                var myContent = JsonConvert.SerializeObject(request);
                var buffer = Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = client.PostAsync("api/v1/absher/api/updateMobileNumber", byteContent).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    updateMobileNumberResponse = JsonConvert.DeserializeObject<AbsherUpdateMobileNumberResponse>(result);
                }
                else
                {
                    Log("CAS-updateMobileNumber", request.ToString(), response);
                }
            }
            catch (LPBizException ex)
            {
                throw ex;
            }

            return updateMobileNumberResponse;
        }


        public static string GetJwtClaim(string jwtToken, string claimKey)
        {
            try
            {
                // JWT format: header.payload.signature
                string[] parts = jwtToken.Split('.');
                if (parts.Length != 3)
                    throw new ArgumentException("Invalid JWT token format.");

                string payload = parts[1];
                // Add padding if necessary
                payload = payload.Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }

                byte[] payloadBytes = Convert.FromBase64String(payload);
                string jsonPayload = Encoding.UTF8.GetString(payloadBytes);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                var claims = serializer.Deserialize<Dictionary<string, object>>(jsonPayload);

                if (claims.ContainsKey(claimKey))
                    return claims[claimKey].ToString();
                else
                    return null;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }


        public static string GetAbsherFullIdType(string idType)
        {
            switch (idType)
            {
                case "S":
                    return "NATIONAL_ID";
                case "I":
                    return "IQAMA";
                case "V":
                case "PB":
                    return "BORDER_NUMBER";
                case "G":
                    return "GCC_ID";
                case "VV":
                case "UV":
                case "HV":
                    return "VISA";
                case "PP":
                case "UP":
                case "VP":
                    return "PASSPORT";
                default:
                    return "NA";
            }
        }

        public async static void UpdateMobileNumberForAbsherAsync(string msisdn, string absherTransactionId)
        {
            Task.Factory.StartNew(() =>
            {
                const int maxRetries = 3;
                int retryCount = 0;

                while (retryCount < maxRetries)
                {
                    try
                    {
                        var updateRequest = new AbsherUpdateMobileNumberRequest
                        {
                            isDealerApp = false,
                            mobileNumber = msisdn.StartsWith("966") ? "0" + msisdn.Substring(3) : msisdn,
                            transactionID = absherTransactionId
                        };

                        var response = AbsherProxy.UpdateMobileNumber(updateRequest);


                        if (response.isSuccess)
                            return;

                        throw new Exception("Absher update failed.");
                    }
                    catch (Exception ex)
                    {
                        retryCount++;

                        if (retryCount < maxRetries)
                        {
                            int backoffSeconds = (int)Math.Pow(2, retryCount);
                            Thread.Sleep(backoffSeconds * 1000);
                        }
                    }
                }
            });
        }

        private static async void Log(string _methodName, string Request, HttpResponseMessage response)
        {
            try
            {
                string message = "";
                if (response.Content != null)
                {
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = response.Content.ReadAsStringAsync().Result
                    };

                    message = JsonConvert.SerializeObject(responseMessage);
                }
                else
                {
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = response.ReasonPhrase
                    };

                    message = JsonConvert.SerializeObject(responseMessage);
                }
                using (LogsEntities db = new LogsEntities())
                {
                    Log LogObj = new Log();
                    LogObj.Channel = (string)HttpClientContext.Get("ChannelID") ?? "";
                    LogObj.DateTime = DateTime.Now;
                    LogObj.Server = System.Environment.MachineName;
                    LogObj.SessionID = (string)HttpClientContext.Get("SessionId") ?? "";
                    LogObj.RegID = Utilites.CommonUtilites.getRegId();
                    LogObj.Source = _methodName;
                    LogObj.Message = "";
                    LogObj.Details = Request;
                    LogObj.Type = LogsType.Information.ToString();
                    LogObj.Data = !string.IsNullOrEmpty(message) ? message : "";
                    db.Log.Add(LogObj);
                    db.SaveChanges();
                }
            }
            catch
            {

            }
        }

    }



}

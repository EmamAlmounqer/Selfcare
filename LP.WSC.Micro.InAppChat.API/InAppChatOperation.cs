using LP.WSC.Core.General;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.InAppChat;
using Microsoft.ApplicationInsights.Web;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using Genesys.Extensions;
using Genesys.Extras.IO;
using static LP.WSC.Micro.InAppChat.API.Utilities;



namespace LP.WSC.Micro.InAppChat.API.Controllers
{
    internal class InAppChatOperation : OperationBase
    {
        private static string _VMChatBasePath = ConfigurationManager.AppSettings["VirginChatBasePath"];
        //private static string _FMChatBasePath = ConfigurationManager.AppSettings["FriendiChatBasePath"];

        private static string _CheckAgentAvailabilityBasePath = ConfigurationManager.AppSettings["CheckAgentAvailabilityBasePath"];
        private static string _genesys_Param_name = ConfigurationManager.AppSettings["genesys_Param_name"];
        private static string _genesys_Param_aqt = ConfigurationManager.AppSettings["genesys_Param_aqt"];
        private static string _genesys_Param_tenant = ConfigurationManager.AppSettings["genesys_Param_tenant"];
        private static decimal _WaitingTimeInSeconds = Convert.ToDecimal(ConfigurationManager.AppSettings["WaitingTimeInSeconds"]);



        private static string _RefreshChatAPIURL = ConfigurationManager.AppSettings["RefreshChatAPIURL"];
        private static string _DeleteSessionAPIURL = ConfigurationManager.AppSettings["DeleteSessionAPIURL"];
        private static string _CacheHost = ConfigurationManager.AppSettings["CacheHost"];
        private static string _Cachekey = ConfigurationManager.AppSettings["Cachekey"];
        private static string _TimeToRefreshInSeconds = ConfigurationManager.AppSettings["TimeToRefreshInSeconds"];
        private ValidationMsg validationMsg;

        public InAppChatOperation() : base()
        {
        }

        public RequestChatResponse RequestChat(string nickname, string firstname, string lastname, string subject, string emailAddress, string userDataKey1, string userDataValue1,
                                               string userDataKey2, string userDataValue2)
        {
            RequestChatResponse requestChatData = new RequestChatResponse();
            //requestChatData.Response = new ResponseResult();
            int regId = -1;
            try
            {
                string Email = null;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"];
                }
                else if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                else
                {
                    requestChatData.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return requestChatData;
                }

                string email = Email;
                using (WSCEntities db = new WSCEntities())
                {

                    var user = db.Registration.Where(z => (z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) || z.ID == regId) && z.IsActive == true).FirstOrDefault();
                    if (user == null)
                    {
                        requestChatData.Response = (new ValidationMsg())[ResponseCode.InvalidVirginUser].Result;
                        return requestChatData;
                    }

                    //---------Active Booked Number Details ----------------
                    Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                    //---------------------------------------------------------

                    // Check Agent Availability
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    var requestAgentAvailabilityResult = new RequestAgentAvailabilityResponse();
                    var requsetAgentAvailabilityClient = new RestClient(_CheckAgentAvailabilityBasePath);
                    var requsetAgentAvailabilityRequest = new RestRequest(Method.GET);
                    requsetAgentAvailabilityRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");

                    requsetAgentAvailabilityRequest.AddParameter("name", _genesys_Param_name);
                    requsetAgentAvailabilityRequest.AddParameter("aqt", _genesys_Param_aqt);
                    requsetAgentAvailabilityRequest.AddParameter("tenant", _genesys_Param_tenant);

                    IRestResponse requsetAgentAvailabilityResponse = requsetAgentAvailabilityClient.Execute(requsetAgentAvailabilityRequest);
                    if (requsetAgentAvailabilityResponse.IsSuccessful)
                    {
                        requestAgentAvailabilityResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestAgentAvailabilityResponse>(requsetAgentAvailabilityResponse.Content);
                        if (requestAgentAvailabilityResult.ewt > _WaitingTimeInSeconds)
                        {
                            requestChatData.Response = (new ValidationMsg())[ResponseCode.NoAgentsAvailable].Result;
                            return requestChatData;
                        }
                    }
                    //----------------------------------
                    //--------------Check brand--------------//---------------------------------------
                    string Brand = null;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    else
                    {
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                            Brand = HttpClientContext.Get("Brand");
                    }
                    if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
                    else Brand = "virgin";
                    //------------------------------------------------------------------------------------


                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    var requestChatResult = new RequestChatResponse();
                    var requsetChatClient = new RestClient(_VMChatBasePath);
                    //if (Brand == "friendi")
                    //    requsetChatClient = new RestClient(_FMChatBasePath);

                    var requsetChatRequest = new RestRequest(Method.POST);
                    requsetChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    requsetChatRequest.AddParameter("firstname", firstname);
                    requsetChatRequest.AddParameter("lastname", lastname);
                    requsetChatRequest.AddParameter("nickname", string.IsNullOrWhiteSpace(nickname) ? firstname + " " + lastname : nickname);
                    requsetChatRequest.AddParameter("subject", subject);
                    requsetChatRequest.AddParameter("emailAddress", emailAddress);
                    requsetChatRequest.AddParameter("userDataKey1", userDataKey1);
                    requsetChatRequest.AddParameter("userDataValue1", userDataValue1);
                    requsetChatRequest.AddParameter("userDataKey2", userDataKey2);
                    requsetChatRequest.AddParameter("userDataValue2", userDataValue2);

                    if (numberdetails != null)
                        requsetChatRequest.AddParameter("PhoneNumber", numberdetails.BookedNumber);
                    IRestResponse requsetChatResponse = requsetChatClient.Execute(requsetChatRequest);
                    if (requsetChatResponse.IsSuccessful)
                    {
                        requestChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestChatResponse>(requsetChatResponse.Content);
                        var _CacheData = new InAppChatData()
                        {
                            userID = requestChatResult.userId,
                            chatSessionId = requestChatResult.chatId,
                            alias = requestChatResult.alias,
                            email = user.Email,
                            msgIndex = requestChatResult.nextPosition,
                            nextRefreshTimestamp = DateTime.Now.AddMinutes(1),
                            secureKey = requestChatResult.secureKey,

                        };
                        SetCacheUsingRedis(_CacheHost, _Cachekey, _CacheData);
                        requestChatResult.Response.IsSuccess = true;
                    }
                    else
                    {
                        requestChatResult = new RequestChatResponse();
                        requestChatResult.Response = validationMsg[ResponseCode.FAILED].Result;
                    }
                    return requestChatResult;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                requestChatData.Response = validationMsg[ResponseCode.FAILED].Result;
                return requestChatData;
            }
        }

        internal RefreshChatResponse RefreshChat(string userId, string secureKey, string alias, string chatId, int? transcriptPosition, string message)
        {

            RefreshChatResponse refreshChatData = new RefreshChatResponse();
            var user = new Registration();
            int regId = -1;
            string Email = null;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"];
            }
            else if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                refreshChatData.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return refreshChatData;
            }

            using (WSCEntities db = new WSCEntities())
            {
                user = db.Registration.Where(z => (z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) || z.ID == regId) && z.IsActive == true).FirstOrDefault();

            }
            string _chatId = string.Empty;
            if (string.IsNullOrWhiteSpace(chatId))
            {
                var _Cache = GetCacheUsingRedis(_CacheHost, _Cachekey);
                var _selectedChat = _Cache.Values.Where(x => x.userID == userId).FirstOrDefault();

                _chatId = _selectedChat.chatSessionId;
            }
            else
            {
                _chatId = chatId;
            }

            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            //--------------Check brand--------------//---------------------------------------
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            else Brand = "virgin";
            //------------------------------------------------------------------------------------
            var RefreshPath = _VMChatBasePath + _chatId + _RefreshChatAPIURL;
            //if (Brand == "friendi")
            //    RefreshPath = _FMChatBasePath + _chatId + _RefreshChatAPIURL;
            var refreshChatResult = new RefreshChatResponse();
            var refreshChatClient = new RestClient(RefreshPath);
            var refreshChatRequest = new RestRequest(Method.POST);
            refreshChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            refreshChatRequest.AddParameter("userId", userId);
            refreshChatRequest.AddParameter("secureKey", secureKey);
            refreshChatRequest.AddParameter("alias", alias);
            refreshChatRequest.AddParameter("transcriptPosition", transcriptPosition);
            refreshChatRequest.AddParameter("message", message);
            IRestResponse refreshChatResponse = refreshChatClient.Execute(refreshChatRequest);

            if (refreshChatResponse.IsSuccessful)
            {
                refreshChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RefreshChatResponse>(refreshChatResponse.Content);
                var _refreshedData = new InAppChatData
                {
                    chatSessionId = refreshChatResult.chatId,
                    msgIndex = refreshChatResult.nextPosition,
                    alias = refreshChatResult.alias,
                    email = user.Email,
                    nextRefreshTimestamp = DateTime.Now.AddSeconds(int.Parse(_TimeToRefreshInSeconds)),
                    secureKey = refreshChatResult.secureKey,
                    userID = refreshChatResult.userId,
                };
                UpdateCacheUsingRedis(_CacheHost, _Cachekey, _refreshedData);
                refreshChatResult.Response.IsSuccess = true;
            }
            else
            {
                refreshChatResult = new RefreshChatResponse();
                refreshChatResult.Response = validationMsg[ResponseCode.FAILED].Result;
            }
            return refreshChatResult;
        }

        internal DisconnectResponse Disconnect(string userId, string secureKey, string alias, string chatId)
        {
            string _chatId = string.Empty;
            if (string.IsNullOrWhiteSpace(chatId))
            {
                var _Cache = GetCacheUsingRedis(_CacheHost, _Cachekey);
                _chatId = _Cache.Values.Where(x => x.userID == userId).FirstOrDefault().chatSessionId;
            }
            else
            {
                _chatId = chatId;
            }

            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            //--------------Check brand--------------//---------------------------------------
            string Brand = null;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Brand")))
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Brand")))
                    Brand = HttpClientContext.Get("Brand");
            }
            if (Brand != null && !string.IsNullOrWhiteSpace(Brand)) Brand = Brand.ToLower();
            else Brand = "virgin";
            //------------------------------------------------------------------------------------
            var DisconnectPath = _VMChatBasePath + _chatId + _DeleteSessionAPIURL;
            //if (Brand == "friendi")
            //    DisconnectPath = _FMChatBasePath + _chatId + _DeleteSessionAPIURL;
            var disconnectChatResult = new DisconnectResponse();
            var disconnectClient = new RestClient(DisconnectPath);
            var disconnectRequest = new RestRequest(Method.POST);
            disconnectRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            disconnectRequest.AddParameter("userId", userId);
            disconnectRequest.AddParameter("secureKey", secureKey);
            disconnectRequest.AddParameter("alias", alias);
            IRestResponse DisconnectChatResponse = disconnectClient.Execute(disconnectRequest);


            if (DisconnectChatResponse.IsSuccessful)
            {
                disconnectChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<DisconnectResponse>(DisconnectChatResponse.Content);
                RemoveCacheUsingRedis(_CacheHost, _Cachekey, new InAppChatData { chatSessionId = disconnectChatResult.userId });
                disconnectChatResult.Response.IsSuccess = true;
            }
            else
            {
                disconnectChatResult = new DisconnectResponse();
            }
            return disconnectChatResult;
        }
    }
}
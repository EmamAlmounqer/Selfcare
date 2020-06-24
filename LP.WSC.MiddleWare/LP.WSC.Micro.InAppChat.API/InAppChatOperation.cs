using LP.WSC.Core.General;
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
using static LP.WSC.Micro.InAppChat.API.Utilities;

namespace LP.WSC.Micro.InAppChat.API.Controllers
{
    internal class InAppChatOperation : OperationBase
    {
        private static string _ChatBasePath = ConfigurationManager.AppSettings["ChatBasePath"] ;
        private static string _RefreshChatAPIURL = ConfigurationManager.AppSettings["RefreshChatAPIURL"];
        private static string _DeleteSessionAPIURL = ConfigurationManager.AppSettings["DeleteSessionAPIURL"];
        private static string _CacheHost = ConfigurationManager.AppSettings["CacheHost"];
        private static string _Cachekey = ConfigurationManager.AppSettings["Cachekey"];
        private static string _TimeToRefreshInSeconds = ConfigurationManager.AppSettings["TimeToRefreshInSeconds"];
        private ValidationMsg validationMsg;

        public InAppChatOperation() : base()
        {
        }

        public RequestChatResponse RequestChat(string firstname, string lastname, string subject)
        {
            string NewSessionId = HttpClientContext.Get("APISessionId").ToString();
            RequestChatResponse requestChatData = new RequestChatResponse();
            var user = new Registration();

            if (string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                requestChatData.Response = validationMsg[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return requestChatData;
            }

            using (WSCEntities db = new WSCEntities())
            {
                ClientContext.APISessionId(NewSessionId);
                if (ClientContext.Instance == null)
                    ClientContext.Instance = new APISession();
                string deviceId = string.Empty;
                deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                //ClientContext.Instance.Add("DeviceID", deviceId);
                user = db.Registration.Where(z => z.DeviceId.Equals(deviceId, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();
                if (user == null)
                {
                    requestChatData.Response = validationMsg[ResponseCode.InvalidVirginUser].Result;
                    return requestChatData;
                }
            }

            var requestChatResult = new RequestChatResponse();
            var requsetChatClient = new RestClient(_ChatBasePath);
            var requsetChatRequest = new RestRequest(Method.POST);
            requsetChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            requsetChatRequest.AddParameter("nickname", firstname + " " + lastname);
            IRestResponse requsetChatResponse = requsetChatClient.Execute(requsetChatRequest);
            if (requsetChatResponse.IsSuccessful)
            {
                requestChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestChatResponse>(requsetChatResponse.Content);
                var _CacheData = new InAppChatData()
                {
                    UserID= requestChatResult.UserId,
                    ChatSessionId = requestChatResult.chatId,
                    Alias = requestChatResult.Alias,
                    Email = user.Email,
                    MsgIndex = requestChatResult.NextPosition,
                    NextRefreshTimestamp = DateTime.Now.AddMinutes(1),
                    RegId = user.ID,
                    SecureKey = requestChatResult.SecureKey,
                    TranscriptPostion = 1
                };
                SetCacheUsingRedis(_CacheHost, _Cachekey, _CacheData);
                requestChatResult.Response.IsSuccess = true;
            }
            else
            {
                requestChatResult = new RequestChatResponse();
            }
            return requestChatResult;
        }

        internal RefreshChatResponse RefreshChat(string userId, string secureKey, string alias)
        {
            string NewSessionId = HttpClientContext.Get("APISessionId").ToString();
            RefreshChatResponse refreshChatData = new RefreshChatResponse();
            var user = new Registration();

            if (string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                refreshChatData.Response = validationMsg[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return refreshChatData;
            }

            using (WSCEntities db = new WSCEntities())
            {
                var deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                user = db.Registration.Where(z => z.DeviceId.Equals(deviceId, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();
            }
            var _Cache =  GetCacheUsingRedis(_CacheHost, _Cachekey);
            var _selectedChat = _Cache.Values.Where(x => x.UserID == userId).FirstOrDefault();
            if (_selectedChat == null)
            {
                //this will happen if entry is Deleted but still refreshed by frontend
                 refreshChatData.Response.IsSuccess=true;
                return refreshChatData;
            }
            var chatId = _selectedChat.ChatSessionId;
            var RefreshPath = _ChatBasePath+ chatId+ _RefreshChatAPIURL;
            var refreshChatResult = new RefreshChatResponse();
            var refreshChatClient = new RestClient(RefreshPath);
            var refreshChatRequest = new RestRequest(Method.POST);
            refreshChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            refreshChatRequest.AddParameter("userId", userId);
            refreshChatRequest.AddParameter("secureKey", secureKey);
            refreshChatRequest.AddParameter("alias", alias);
            IRestResponse refreshChatResponse = refreshChatClient.Execute(refreshChatRequest);
          
            if (refreshChatResponse.IsSuccessful)
            {
                refreshChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RefreshChatResponse>(refreshChatResponse.Content);
                var _refreshedData = new InAppChatData
                {
                    ChatSessionId = refreshChatResult.ChatId,
                    MsgIndex = refreshChatResult.NextPosition,
                    Alias = refreshChatResult.Alias,
                    Email = user.Email,
                    NextRefreshTimestamp = DateTime.Now.AddSeconds(int.Parse(_TimeToRefreshInSeconds)),
                    RegId = user.ID,
                    SecureKey = refreshChatResult.Securekey,
                    UserID = refreshChatResult.userId,
                    TranscriptPostion = 1
                };
                UpdateCacheUsingRedis(_CacheHost, _Cachekey, _refreshedData);
                refreshChatResult.Response.IsSuccess = true;
            }
            else
            {
                refreshChatResult = new RefreshChatResponse();
            }
            return refreshChatResult;
        }

        internal DisconnectResponse Disconnect(string userId, string secureKey, string alias)
        {
            var _Cache = GetCacheUsingRedis(_CacheHost, _Cachekey);
            var chatId = _Cache.Values.Where(x => x.UserID == userId).FirstOrDefault().ChatSessionId;
            var DisconnectPath = _ChatBasePath + chatId + _DeleteSessionAPIURL;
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
                RemoveCacheUsingRedis(_CacheHost, _Cachekey, new InAppChatData { ChatSessionId = disconnectChatResult.UserId });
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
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
using System.Net;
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

        public RequestChatResponse RequestChat(string nickname,string firstname, string lastname, string subject,string emailAddress, string userDataKey1, string userDataValue1,
                                               string userDataKey2, string userDataValue2)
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

            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var requestChatResult = new RequestChatResponse();
            var requsetChatClient = new RestClient(_ChatBasePath);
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
            IRestResponse requsetChatResponse = requsetChatClient.Execute(requsetChatRequest);
            if (requsetChatResponse.IsSuccessful)
            {
                requestChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestChatResponse>(requsetChatResponse.Content);
                var _CacheData = new InAppChatData()
                {
                    userID= requestChatResult.userId,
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
            }
            return requestChatResult;
        }

        internal RefreshChatResponse RefreshChat(string userId, string secureKey, string alias,string chatId, int? transcriptPosition, string message)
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
            var RefreshPath = _ChatBasePath+ _chatId+ _RefreshChatAPIURL;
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
            var DisconnectPath = _ChatBasePath + _chatId + _DeleteSessionAPIURL;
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
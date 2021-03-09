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
using static LP.WSC.Micro.InAppChat.API.Utilities;

namespace LP.WSC.Micro.InAppChat.API.Controllers
{
    internal class InAppChatOperation : OperationBase
    {
        private static string _ChatBasePath = ConfigurationManager.AppSettings["ChatBasePath"];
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




                    if (emailAddress == "test266@mailinator.com")
                    {
                        //dynamic test=null;
                        //ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                        //var requestChatResult1 = new RequestChatResponse();
                        //var requsetChatClient1 = new RestClient(_ChatBasePath);
                        //var requsetChatRequest1 = new RestRequest(Method.POST);
                        //requsetChatRequest1.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                        //requsetChatRequest1.AddParameter("firstname", firstname);
                        //requsetChatRequest1.AddParameter("lastname", lastname);
                        //requsetChatRequest1.AddParameter("nickname", string.IsNullOrWhiteSpace(nickname) ? firstname + " " + lastname : nickname);
                        //requsetChatRequest1.AddParameter("subject", subject);
                        //requsetChatRequest1.AddParameter("emailAddress", emailAddress);
                        //requsetChatRequest1.AddParameter("userDataKey1", userDataKey1);
                        //requsetChatRequest1.AddParameter("userDataValue1", userDataValue1);
                        //requsetChatRequest1.AddParameter("userDataKey2", userDataKey2);
                        //requsetChatRequest1.AddParameter("userDataValue2", userDataValue2);
                        //IRestResponse requsetChatResponse1 = requsetChatClient1.Execute(requsetChatRequest1);
                        //if (requsetChatResponse1.IsSuccessful)
                        //{
                        //    requestChatResult1 = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(test);
                        //}


                        requestChatData.Response = (new ValidationMsg())[ResponseCode.NoAgentsAvailable].Result;
                        return requestChatData;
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
            var RefreshPath = _ChatBasePath + _chatId + _RefreshChatAPIURL;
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
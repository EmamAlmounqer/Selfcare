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

using Genesyslab.Platform.Commons.Connection.Configuration;
using Genesyslab.Platform.Reporting.Protocols.StatServer;
using Genesyslab.Platform.Voice.Protocols;
using Genesyslab.Platform.Commons.Protocols;

using Genesyslab.Platform.ApplicationBlocks.Commons.Protocols;
using Genesyslab.Platform.ApplicationBlocks.WarmStandby;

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
                        AsyncCallback CallBack = null;
                        //try
                        //{
                        //var Protocol = new Genesyslab.Platform.Voice.Protocols.TServerProtocol(
                        //   new Endpoint("T-Server", TServerHost, TServerPort));
                        //Protocol.ClientName = "";

                        //Protocol.Open();

                        //    var ucs = new Genesyslab.Platform.Contacts.Protocols.UniversalContactServerProtocol(new Endpoint("10.4.1.204", 8443))
                        //    {
                        //        Timeout = TimeSpan.FromSeconds(20)
                        //    };
                        //    var openedEvent = new System.Threading.ManualResetEvent(false);
                        //    ucs.Opened += (sender, args) => openedEvent.Set();
                        //    var closedEvent = new System.Threading.ManualResetEvent(false);
                        //    ucs.Closed += (sender, args) => closedEvent.Set();

                        //    var state = new State()
                        //    {
                        //        Objects= "Agent",
                        //        Category= "CurrentState",
                        //        MainMask="*",
                        //        Subject= "DNAction"
                        //    };

                        //     ucs.Open();


                        //    if (!openedEvent.WaitOne(TimeSpan.FromSeconds(30)))
                        //    {
                        //        // channel has not been opened yet
                        //    }
                        //    //Genesyslab.Platform.Reporting.Protocols.StatServerProtocol statServerProtocol = new Genesyslab.Platform.Reporting.Protocols.StatServerProtocol(new Endpoint("10.4.1.204", 8443));
                        //    //statServerProtocol.ClientId = 0;
                        //    //statServerProtocol.ClientName = "";

                        //    //statServerProtocol.Open();
                        //    System.Runtime.Serialization.SerializationInfo test2;
                        //    var requestOpenStatistic = Genesyslab.Platform.Reporting.Protocols.StatServer.Requests.RequestOpenStatistic.Create();


                        //    requestOpenStatistic.StatisticObject = Genesyslab.Platform.Reporting.Protocols.StatServer.StatisticObject.Create();
                        //    requestOpenStatistic.StatisticObject.ObjectId = "Analyst001";
                        //    requestOpenStatistic.StatisticObject.ObjectType = Genesyslab.Platform.Reporting.Protocols.StatServer.StatisticObjectType.Agent;

                        //    requestOpenStatistic.StatisticObject.TenantName = "Environment";
                        //    requestOpenStatistic.StatisticObject.TenantPassword = "";



                        //   var requestCloseStatistic = Genesyslab.Platform.Reporting.Protocols.StatServer.Requests.RequestCloseStatistic.Create();
                        //    requestCloseStatistic.StatisticId = 3;

                        //    Console.WriteLine("Sending:\n{0}", requestCloseStatistic);
                        //    ucs.Send(requestCloseStatistic);
                        //    ucs.BeginClose();


                        //    // ... in some other place
                        //    if (!closedEvent.WaitOne(TimeSpan.FromSeconds(30))) // here might be any timeout value
                        //    {
                        //        // channel has not been closed yet
                        //    }



                        //    requestChatData.Response = (new ValidationMsg())[ResponseCode.NoAgentsAvailable].Result;
                        //    return requestChatData;
                        //}
                        //catch (Exception x)
                        //{

                        //}

                        ////////////////////////////////////////////////////////////////////////////////////////////////////

                      //Endpoint tserverEndpoint = new Endpoint("0.4.1.204" 8443);
                        Endpoint tserverEndpoint = new Endpoint("T-Server","10.4.1.204", 8443);
                      
                        TServerProtocol tserverProtocol = new TServerProtocol(tserverEndpoint);
                       
                        tserverProtocol.Open();

                        Genesyslab.Platform.Reporting.Protocols.StatServerProtocol statServerProtocol = new Genesyslab.Platform.Reporting.Protocols.StatServerProtocol(new Endpoint("10.4.1.204", 8443));
                        statServerProtocol.ClientId = 8443;
                        statServerProtocol.ClientName = "10.4.1.204";
                        var requestOpenStatistic = Genesyslab.Platform.Reporting.Protocols.StatServer.Requests.RequestOpenStatistic.Create();


                        requestOpenStatistic.StatisticObject = Genesyslab.Platform.Reporting.Protocols.StatServer.StatisticObject.Create();
                        requestOpenStatistic.StatisticObject.ObjectId = "Analyst001";
                        requestOpenStatistic.StatisticObject.ObjectType = Genesyslab.Platform.Reporting.Protocols.StatServer.StatisticObjectType.Agent;

                        requestOpenStatistic.StatisticObject.TenantName = "Environment";
                        requestOpenStatistic.StatisticObject.TenantPassword = "";

                        requestOpenStatistic.StatisticMetric = Genesyslab.Platform.Reporting.Protocols.StatServer.StatisticMetric.Create();
                        requestOpenStatistic.StatisticMetric.StatisticType = "TotalLoginTime";
                        requestOpenStatistic.StatisticMetric.TimeProfile = "Default";

                        requestOpenStatistic.Notification = Genesyslab.Platform.Reporting.Protocols.StatServer.Notification.Create();
                        requestOpenStatistic.Notification.Mode = Genesyslab.Platform.Reporting.Protocols.StatServer.NotificationMode.Periodical;

                        requestOpenStatistic.Notification.Frequency = 5;
                        requestOpenStatistic.ReferenceId = 3;

                        Console.WriteLine("Sending:\n{0}", requestOpenStatistic);
                        var response =
                            statServerProtocol.Request(requestOpenStatistic);
                        Console.WriteLine("Received:\n{0}", response);

                        if (response == null || response.Id != Genesyslab.Platform.Reporting.Protocols.StatServer.Events.EventStatisticOpened.MessageId)
                        {
                            // Open failed, proper error handling goes here
                            throw new Exception("RequestOpenStatistic failed.");
                        }

                        var @event = response as Genesyslab.Platform.Reporting.Protocols.StatServer.Events.EventStatisticOpened;

                        var requestCloseStatistic = Genesyslab.Platform.Reporting.Protocols.StatServer.Requests.RequestCloseStatistic.Create();
                        requestCloseStatistic.StatisticId = 3;

                        Console.WriteLine("Sending:\n{0}", requestCloseStatistic);
                        tserverProtocol.Send(requestCloseStatistic);
                        tserverProtocol.Close();
                        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                        //ProtocolManagementService protocolManagementService;
                        //protocolManagementService = new ProtocolManagementService();
                        //ConfServerConfiguration confServerConfiguration = new ConfServerConfiguration("Config_Server_App");

                        //confServerConfiguration.Uri = new Uri("tcp://" + "10.4.1.204" + ":" + 8443);
                        //confServerConfiguration.ClientApplicationType = Genesyslab.Platform.Configuration.Protocols.Types.CfgAppType.CFGSCE;
                        //confServerConfiguration.ClientName = "Test";
                        //confServerConfiguration.UserName = "Test";
                        //confServerConfiguration.UserPassword = "124555";
                        //protocolManagementService["Config_Server_App"].Open();
                        //StatServerConfiguration statServerConfiguration = new StatServerConfiguration("Stat_Server_App");
                        //statServerConfiguration.Uri = new Uri("tcp://10.4.1.204:8443");
                        //protocolManagementService.Register(statServerConfiguration);

                        //protocolManagementService["Stat_Server_App"].Open();

                        //protocolManagementService.Register(confServerConfiguration);

                        //protocolManagementService["Config_Server_App"].Open();
                        //protocolManagementService["Stat_Server_App"].Open();

                        //protocolManagementService.BeginOpen();
                        //protocolManagementService["Config_Server_App"].BeginOpen();
                        //protocolManagementService["Stat_Server_App"].BeginOpen();
                        //protocolManagementService.BeginClose();
                        //protocolManagementService["Config_Server_App"].Close();
                        //protocolManagementService["Stat_Server_App"].Close();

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
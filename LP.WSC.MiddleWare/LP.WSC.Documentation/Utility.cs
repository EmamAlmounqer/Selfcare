using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace LP.WSC.Documentation
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class Utility
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        private static string secToken = "cb52c1fd-eea4-4c33-b70e-0099889988554";
        private static string userIP = "10.0.0.1";
        private static string channelId = "Swagger";
        internal static void SetWSCRequestHeader(string sessionID, string loginId, string DeviceID = null,string Lang=null)
        {

            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP",userIP);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("ChannelID",channelId);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn",secToken);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", sessionID);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", loginId);
            if (DeviceID == null)
                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", GetDeviceIdBySessionID(sessionID));
            else
                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceID);

            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Lang", Lang);


        }

        internal static void SetWSCRequestHeaderWeb( string sessionID, string loginId, string DeviceID = null, string Lang = null)
        {


            HttpRequestMessageProperty httpRequestMessage;
            httpRequestMessage = new HttpRequestMessageProperty();
            httpRequestMessage.Headers.Add("UserIP", userIP);
            httpRequestMessage.Headers.Add("ChannelID", channelId);
            httpRequestMessage.Headers.Add("SecTokn", secToken);
            httpRequestMessage.Headers.Add("SessionID", sessionID);
            httpRequestMessage.Headers.Add("LoginId", loginId);
            httpRequestMessage.Headers.Add("Virgin-Device-Id", DeviceID);
            httpRequestMessage.Headers.Add("Lang", Lang);


        }

        //internal static void SetWSCRequestHeaderWeb(string sessionID, string loginId, string DeviceID = null, string Lang = null)
        //{
        //    OperationContext.Current.OutgoingMessageHeaders.Add();
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", userIP);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("ChannelID", channelId);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", secToken);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", sessionID);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", loginId);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceID);
        //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Lang", Lang);


        //}


        private static string GetDeviceIdBySessionID(string sessionId)
        {
            string deviceid = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                //-------------Old Table--------------------
                //var wscapisession = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.APIKey == "DeviceID");
                //if (wscapisession != null)
                //{
                //    deviceid = wscapisession.APIValue;
                //}
                //-----------------------------------
                //-------------Old new--------------------
                var wscapisession = db.WSCSession.Include("WSCSessionData").FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault().APIKey == "DeviceID");
               
                if (wscapisession != null)
                {
                    deviceid = wscapisession.WSCSessionData.FirstOrDefault().APIValue;
                }
                //----------------------------------------
            }

            return deviceid;

        }
        
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost
{
    public class Service<TChannel> where TChannel : class
    {
        internal string ServiceEndPoint { get; set; }
        public void Use(Action<TChannel> action)
        {

            getIncommingHeader();

            ChannelFactory<TChannel> factory;
            TChannel client;

            factory = new ChannelFactory<TChannel>(ServiceEndPoint);

            client = factory.CreateChannel();
            bool success = false;
            using (OperationContextScope contextScope = new OperationContextScope((IContextChannel)client))
            {
                try
                {


                    SetIncommingHeader();
                    action(client);

                    ((IClientChannel)client).Close();
                    factory.Close();
                    success = true;


                }
                catch (CommunicationException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                }
                catch (TimeoutException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                }
                catch (Exception e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                }
                finally
                {
                    //  SetOutgoingHeader();
                    if (success)
                    {
                        ((IClientChannel)client).Abort();
                        factory.Abort();
                    }
                }
            }

        }

        private string IncomingRequestSessionId;
        private string IncomingRequestLoginID;
        private string IncomingRequestSecTokn;
        private string IncomingUserIP;
        private string ChannelID;
        private string DeviceId;
        private string Lang;
        private void getIncommingHeader()
        {
            if (WebOperationContext.Current.IncomingRequest.Headers["SessionId"] != null)
            {
                IncomingRequestSessionId = WebOperationContext.Current.IncomingRequest.Headers["SessionId"];

            }
            if (WebOperationContext.Current.IncomingRequest.Headers["LoginId"] != null)
            {
                IncomingRequestLoginID = WebOperationContext.Current.IncomingRequest.Headers["LoginID"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] != null)
            {
                IncomingRequestSecTokn = WebOperationContext.Current.IncomingRequest.Headers["SecTokn"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["UserIP"] != null)
            {
                IncomingUserIP = WebOperationContext.Current.IncomingRequest.Headers["UserIP"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["ChannelID"] != null)
            {
                ChannelID = WebOperationContext.Current.IncomingRequest.Headers["ChannelID"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] != null)
            {
                DeviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["Lang"] != null)
            {
                Lang = WebOperationContext.Current.IncomingRequest.Headers["Lang"];
            }
        }



        private void SetIncommingHeader()
        {


            OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
            {
                Headers = {
                         { "SessionId", IncomingRequestSessionId },
                         { "LoginId", IncomingRequestLoginID },
                        { "SecTokn", IncomingRequestSecTokn },
                        { "UserIP", IncomingUserIP },
                        { "ChannelID", ChannelID },
                        { "Virgin-Device-Id", DeviceId },
                        { "Lang", Lang },
                        { HttpRequestHeader.UserAgent, "f"}
                }
            };


        }
        //private  void SetOutgoingHeader()
        //{
        //    if (WebOperationContext.Current.IncomingRequest.Headers["SessionId"] != null)
        //    {
        //        //    WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionId", WebOperationContext.Current.IncomingRequest.Headers["SessionId"]);
        //        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
        //        {
        //            Headers = {
        //                { "SessionId", WebOperationContext.Current.IncomingRequest.Headers["SessionId"] },
        //                { HttpRequestHeader.UserAgent, WebOperationContext.Current.IncomingRequest.Headers["User-Agent"] }
        //            }
        //        };
        //    }
        //    if (WebOperationContext.Current.IncomingRequest.Headers["LoginID"] != null)
        //    {
        //        // WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginID", WebOperationContext.Current.IncomingRequest.Headers["LoginID"]);
        //        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
        //        {
        //            Headers = {
        //                { "LoginID", WebOperationContext.Current.IncomingRequest.Headers["LoginID"] },
        //                { HttpRequestHeader.UserAgent, WebOperationContext.Current.IncomingRequest.Headers["User-Agent"] }
        //            }
        //        };
        //    }
        //    if (WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] != null)
        //    {
        //        //   WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", WebOperationContext.Current.IncomingRequest.Headers["SecTokn"]);
        //        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
        //        {
        //            Headers = {
        //                { "SecTokn", WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] },
        //                { HttpRequestHeader.UserAgent, WebOperationContext.Current.IncomingRequest.Headers["User-Agent"] }
        //            }
        //        };
        //    }
        //}
    }
}
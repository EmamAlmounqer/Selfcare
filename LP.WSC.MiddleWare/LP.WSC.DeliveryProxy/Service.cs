using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;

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
                    throw e;
                }
                catch (TimeoutException e)
                {
                    throw e;
                }
                catch (Exception e)
                {
                    throw e;
                }
                finally
                {
                    if (success)
                    {
                        ((IClientChannel)client).Abort();
                        factory.Abort();
                    }
                }
            }

        }

        private string username;
        private string password;
        private void getIncommingHeader()
        {
            if (WebOperationContext.Current.IncomingRequest.Headers["username"] != null)
            {
                username = WebOperationContext.Current.IncomingRequest.Headers["username"];
            }
            if (WebOperationContext.Current.IncomingRequest.Headers["password"] != null)
            {
                password = WebOperationContext.Current.IncomingRequest.Headers["password"];
            }
        }
        private void SetIncommingHeader()
        {
            OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
            {
                Headers = {
                         { "username", username },
                         { "password", password },
                }
            };
        }
    }
}
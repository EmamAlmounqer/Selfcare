using LP.WSC.DataAccess;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Web;
using System.Threading.Tasks;
using System.Web;
using WCF.Validation.Engine;

namespace LP.WSC.Core.SessionsManagement
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CustomInspectorBehavior : Attribute, IDispatchMessageInspector,
        IClientMessageInspector, IEndpointBehavior, IServiceBehavior
    {
        #region IDispatchMessageInspector

        public object AfterReceiveRequest(ref Message request, IClientChannel channel, InstanceContext instanceContext)
        {
            //long ticks = DateTime.Now.Ticks;


            //HttpApplication httpApps = HttpContext.Current.ApplicationInstance;
            ////Get List of modules in module collections
            //HttpModuleCollection httpModuleCollections = httpApps.Modules;
            ////Response.Write("Total Number Active HttpModule : " + httpModuleCollections.Count.ToString() + "</br>");
            ////Response.Write("<b>List of Active Modules</b>" + "</br>");
            //string x = string.Empty;
            //foreach (string activeModule in httpModuleCollections.AllKeys)
            //{
            //    x = x + activeModule + ";";
            //}

            //#region
            //MessageBuffer buffer = request.CreateBufferedCopy(Int32.MaxValue);
            //Message msgCopy = buffer.CreateMessage();

            //request = buffer.CreateMessage();

            //// Get the SOAP XML content.
            //string strMessage = buffer.CreateMessage().ToString();

            //// Get the SOAP XML body content.
            //System.Xml.XmlDictionaryReader xrdr = msgCopy.GetReaderAtBodyContents();
            //string bodyData = xrdr.ReadOuterXml();

            //// Replace the body placeholder with the actual SOAP body.
            //strMessage = strMessage.Replace("... stream ...", bodyData);

            //// Display the SOAP XML.
            //System.Diagnostics.Debug.WriteLine("Received:\n" + strMessage);
            //#endregion

            if (WebOperationContext.Current.IncomingRequest.UriTemplateMatch == null)
                return null;

            #region for rest service

            VMKSAAuthentication auth = new VMKSAAuthentication();
            var MethodName = WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RelativePathSegments[0];
            if (MethodName.ToLower() == "help")
                return null;

            if (MethodName.ToLower() != "StartNewSession" && string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]))
            {
                if (HttpContext.Current.Items["APISessionId"] == null)
                {
                //    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                }
            }
            else
            {
                if (MethodName.ToLower() == "StartNewSession")
                {
                    if (HttpContext.Current.Items["APISessionId"] == null)
                    {
                        if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]))
                        {
                            HttpContext.Current.Items["APISessionId"] = Guid.NewGuid().ToString();
                        }
                        else
                            HttpContext.Current.Items["APISessionId"] = WebOperationContext.Current.IncomingRequest.Headers["SessionId"];
                        ClientContext.APISessionId(HttpContext.Current.Items["APISessionId"].ToString());
                    }
                }

                if (!string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]) && MethodName.ToLower() != "StartNewSession")
                {
                    // HttpContext.Current.Items["APISessionId"] = WebOperationContext.Current.IncomingRequest.Headers["SessionId"];
                    // ClientContext.APISessionId(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]);
                    return null;
                }
                if (WebOperationContext.Current.IncomingRequest.Headers["Content-Type"] != null)
                    if (WebOperationContext.Current.IncomingRequest.Headers["Content-Type"].ToUpper().Contains("XML"))
                    {
                        ClientContext.ContantType(ContantType.Xml);
                    }
                    else
                    {
                        ClientContext.ContantType(ContantType.Json);
                    }

                WebOperationContext context = WebOperationContext.Current;
                if (context != null)
                {
                    //if (context.IncomingRequest.Headers["SessionId"] != null)
                    //{
                    //    ClientContext.APISessionId(context.IncomingRequest.Headers["SessionId"]);
                    //}
                    string userAgentInfo = context.IncomingRequest.Headers["User-Agent"];
                    if (userAgentInfo != null)
                        ClientContext.OSVersion(userAgentInfo);
                }
            }

            #endregion for rest service

            return null;
        }

        //public async Task CalcTime(object correlationState, string MethodName)
        //{
        //    long startime = (long)correlationState;

        //    TimeSpan timetaken = new TimeSpan(DateTime.Now.Ticks - startime);
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Latency lat = new Latency();
        //        lat.Hosting = "IIS";
        //        lat.TotalTime = (int)timetaken.TotalMilliseconds;
        //        lat.MethodName = MethodName;
        //        db.Latency.Add(lat);
        //        db.SaveChanges();
        //    }

        //}

        public void BeforeSendReply(ref Message reply, object correlationState)
        {
            //CalcTime(correlationState, WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RelativePathSegments[0]);
            //MessageBuffer buffer = reply.CreateBufferedCopy(Int32.MaxValue);
            //reply = buffer.CreateMessage();

            //// Display the SOAP XML.
            //System.Diagnostics.Debug.WriteLine("Sending:\n" + buffer.CreateMessage().ToString());
        }

        #endregion IDispatchMessageInspector

        #region IClientMessageInspector

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            return null;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
        }

        #endregion IClientMessageInspector

        #region IEndpointBehavior

        public void Validate(ServiceEndpoint endpoint)
        {
        }

        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
            var channelDispatcher = endpointDispatcher.ChannelDispatcher;
            if (channelDispatcher == null) return;
            foreach (var ed in channelDispatcher.Endpoints)
            {
                var inspector = new CustomInspectorBehavior();
                ed.DispatchRuntime.MessageInspectors.Add(inspector);
            }

            foreach (var operation in endpoint.Contract.Operations)
            {
                string[] inputParamNames = operation.Messages[0].Body.Parts
                    .OrderBy(mpd => mpd.Index)
                    .Select(mpd => mpd.Name)
                    .ToArray();

                string[] outputParamNames = null;
                if (operation.Messages.Count > 1)
                {
                    outputParamNames = operation.Messages[1].Body.Parts
                        .OrderBy(mpd => mpd.Index)
                        .Select(mpd => mpd.Name)
                        .ToArray();
                }

                ParameterInspection inspector = new ParameterInspection(inputParamNames, outputParamNames);
                endpointDispatcher.DispatchRuntime.Operations[operation.Name].ParameterInspectors.Add(inspector);

                var Validatorinspector = new ParameterValidatorBehavior(inputParamNames, outputParamNames);
                endpointDispatcher.DispatchRuntime.Operations[operation.Name].ParameterInspectors.Add(Validatorinspector);
            }
        }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            var inspector = new CustomInspectorBehavior();
            clientRuntime.MessageInspectors.Add(inspector);
        }

        #endregion IEndpointBehavior

        #region IServiceBehaviour

        public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
        {
        }

        public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
        {
            foreach (ChannelDispatcher cDispatcher in serviceHostBase.ChannelDispatchers)
            {
                foreach (var eDispatcher in cDispatcher.Endpoints)
                {
                    eDispatcher.DispatchRuntime.MessageInspectors.Add(new CustomInspectorBehavior());
                }
            }
        }

        #endregion IServiceBehaviour
    }
}
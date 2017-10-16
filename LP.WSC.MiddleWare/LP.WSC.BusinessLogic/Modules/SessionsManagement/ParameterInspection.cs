using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Web;
using System.Web;


namespace LP.WSC.BusinessLogic.Modules.SessionsManagement
{
    internal class ParameterInspection : IParameterInspector
    {
        private string[] inputParameterNames;
        private string[] outputParameterNames;

        public ParameterInspection(string[] inputParameterNames, string[] outputParameterNames)
        {
            this.inputParameterNames = inputParameterNames;
            this.outputParameterNames = outputParameterNames;
        }

        public void AfterCall(string operationName, object[] outputs, object returnValue, object correlationState)
        {
        }

        public object BeforeCall(string operationName, object[] inputs)
        {
            for (int i = 0; i < inputParameterNames.Length; i++)
            {
                if (inputParameterNames[i].ToUpper() == "MSISDN" || inputParameterNames[i].ToUpper() == "LOGINID")
                {
                    if (string.IsNullOrWhiteSpace((inputs[i] as string)))
                        continue;
                    else
                    {
                        if ((inputs[i] as string).StartsWith("0"))
                            inputs[i] = inputs[i].ToString().Substring(1, inputs[i].ToString().Length - 1);
                    }
                }
            }

            if (WebOperationContext.Current.IncomingRequest.UriTemplateMatch != null)
            {
                return new object();
            }

            if (operationName == null)
                return null;

            var MethodName = operationName;

            VMKSAAuthentication auth = null;

            //by sharif 29/Sep/2015 to enable logging method name
            HttpContext.Current.Items.Add("MethodName", MethodName);

            HttpContext.Current.Items.Add("SCModule", HttpContext.Current.Request.CurrentExecutionFilePath.Split('/')[HttpContext.Current.Request.CurrentExecutionFilePath.Split('/').Length - 1]);

            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SecTokn"]))
            {
                HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("SecTokn", WebOperationContext.Current.IncomingRequest.Headers["SecTokn"]);
            }

            string channel = WebOperationContext.Current.IncomingRequest.Headers["ChannelID"];
            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]) || !(channel.Trim().ToLower() == "ios" || channel.Trim().ToLower() == "android" || channel.Trim().ToLower() == "web"))
            {
                HttpContext.Current.Items.Add("ChannelID", "Web");
                //ClientContext.InvokedMethodName(operationName);
                //return new object();
            }

            else
            {
                HttpContext.Current.Items.Add("ChannelID", WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]);
            }
            

            if (MethodName.ToLower() == "connect")
            {
                //HttpContext.Current.Items.Add("APISessionId", string.Format("{0}({1})", Guid.NewGuid().ToString(), "connect"));

                //ClientContext.APISessionId(HttpContext.Current.Items["APISessionId"].ToString());
                //ClientContext.Instance = new APISession();
                //ClientContext.Instance.SetWSCSession(new DicCollection());
                //ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["UserIP"]))
            {
                HttpContext.Current.Items.Add("UserIP", "Unauthorized");
                ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("UserIP", WebOperationContext.Current.IncomingRequest.Headers["UserIP"]);
            }

            

            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["LoginId"]))
            {
                HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("LoginId", WebOperationContext.Current.IncomingRequest.Headers["LoginId"]);

                var LoginID = WebOperationContext.Current.IncomingRequest.Headers["LoginId"];

                auth = VMKSAAuthentication.DecryptToken(LoginID);
                if (auth == null)
                {
                    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                    return new object();
                }

                DateTime authExpireTime = Convert.ToDateTime(auth.ExpiryTime);
                if (authExpireTime <= DateTime.Now)
                {
                    HttpContext.Current.Items.Add("APISessionId", "LoginIdExpire");
                    return new object();
                }
                if (auth.IpAddress != GetIpAddress())
                {
                    HttpContext.Current.Items.Add("APISessionId", "LoginIDNotBelog");
                    return new object();
                }
                if (auth.ChannelToken != HttpContext.Current.Items["SecTokn"].ToString())
                {
                    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                    return new object();
                }
            }

            if (!string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]) && MethodName.ToLower() != "login")
            {
                HttpContext.Current.Items["APISessionId"] = WebOperationContext.Current.IncomingRequest.Headers["SessionId"];

                ClientContext.APISessionId(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]);

                WebOperationContext context = WebOperationContext.Current;
                if (context != null)
                {
                    string userAgentInfo = context.IncomingRequest.Headers["User-Agent"];
                    if (userAgentInfo != null)
                        ClientContext.OSVersion(userAgentInfo);
                }
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);
            }
            else if(MethodName.ToLower() == "login")
            {
                HttpContext.Current.Items.Add("APISessionId", Guid.NewGuid().ToString());
                ClientContext.APISessionId(HttpContext.Current.Items["APISessionId"].ToString());
                ClientContext.Instance = new APISession();
                ClientContext.Instance.SetWSCSession(new DicCollection());
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);
            }
            //ClientContext.SetAuthInfo(auth);

            return new object();
        }

        internal static string GetIpAddress()
        {
            var props = OperationContext.Current.IncomingMessageProperties;
            var endpointProperty = props[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            if (endpointProperty != null)
            {
                return endpointProperty.Address;
            }
            return "127.0.0.1";
        }
    }
}
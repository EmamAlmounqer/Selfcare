using System;
using System.Diagnostics;
using System.Web.Http.Filters;
using System.Web.Routing;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.SessionsManagement;
using System.Linq;
using LP.WSC.Core.General;

namespace LP.WSC.Core.SessionsManagement
{
    public class CustomFilter : ActionFilterAttribute

    {
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext filterContext)
        {
            CallContext.FreeNamedDataSlot("APISessionId");
            CallContext.FreeNamedDataSlot("IsSuccess");
            CallContext.FreeNamedDataSlot("MethodName");
            CallContext.FreeNamedDataSlot("SecTokn");
            CallContext.FreeNamedDataSlot("ChannelID");
            CallContext.FreeNamedDataSlot("UserIP");
            CallContext.FreeNamedDataSlot("AppVersion");
            CallContext.FreeNamedDataSlot("LoginId");

            //if (WebOperationContext.Current.IncomingRequest.UriTemplateMatch == null)
            //    return null;

            #region for rest service

            VMKSAAuthentication auth = new VMKSAAuthentication();
            var MethodName = filterContext.Request.RequestUri.Segments[filterContext.Request.RequestUri.Segments.Length - 1]; //WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RelativePathSegments[0];

            if (MethodName.ToLower() == "help")
                return;

            if (MethodName.ToLower() != "StartNewSession" && filterContext.Request.Headers.Contains("SessionId"))
            {
                if (CallContext.GetData("APISessionId") != null)
                {
                    //    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                }
            }
            else
            {
                if (MethodName.ToLower() == "StartNewSession")
                {
                    if (CallContext.GetData("APISessionId") == null)
                    {
                        if (string.IsNullOrWhiteSpace(filterContext.Request.Headers.FirstOrDefault(z => z.Key == "SessionId").Value.FirstOrDefault()?.ToString()))
                        {
                            CallContext.SetData("APISessionId", Guid.NewGuid().ToString());
                        }
                        else
                            CallContext.SetData("APISessionId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "SessionId").Value.FirstOrDefault()?.ToString());
                        ClientContext.APISessionId(CallContext.GetData("APISessionId").ToString());
                    }
                }

                //if (filterContext.Request.Headers.Contains("Content-Type"))
                //    if (filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Content-Type").Value.ToString().ToUpper().Contains("XML"))
                //    {
                //        ClientContext.ContantType(ContantType.Xml);
                //    }
                //    else
                //    {
                ClientContext.ContantType(ContantType.Json);
                //}

                //WebOperationContext context = WebOperationContext.Current;
                //if (context != null)
                //{
                //if (context.IncomingRequest.Headers["SessionId"] != null)
                //{
                //    ClientContext.APISessionId(context.IncomingRequest.Headers["SessionId"]);
                //}

                string userAgentInfo = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "User-Agent").Value.FirstOrDefault()?.ToString();
                if (userAgentInfo != null)
                    ClientContext.OSVersion(userAgentInfo);

                //    }
            }

            #endregion for rest service


            //ParameterInspection parameterInspection = new ParameterInspection(null, null);
            BeforeCall(MethodName, null, filterContext);
            return;
        }

        public override void OnActionExecuted(HttpActionExecutedContext filterContext)
        {
            ClientContext.ClearSession(CallContext.GetData("APISessionId")?.ToString());
            CallContext.FreeNamedDataSlot("APISessionId");
            CallContext.FreeNamedDataSlot("IsSuccess");
            CallContext.FreeNamedDataSlot("MethodName");
            CallContext.FreeNamedDataSlot("SecTokn");
            CallContext.FreeNamedDataSlot("ChannelID");
            CallContext.FreeNamedDataSlot("UserIP");
            CallContext.FreeNamedDataSlot("AppVersion");
            CallContext.FreeNamedDataSlot("LoginId");
        }

        //public override void OnResultExecuting(HttpActionExecutedContext filterContext)
        //{
        //    Log("OnResultExecuting", filterContext.RouteData);
        //}

        //public override void OnResultExecuted(HttpActionExecutedContext filterContext)
        //{
        //    Log("OnResultExecuted", filterContext.RouteData);
        //}

        public object BeforeCall(string operationName, object[] inputs, System.Web.Http.Controllers.HttpActionContext filterContext)
        {
            //for (int i = 0; i < inputParameterNames.Length; i++)
            //{
            //    if (inputParameterNames[i].ToUpper() == "MSISDN" || inputParameterNames[i].ToUpper() == "LOGINID")
            //    {
            //        if (string.IsNullOrWhiteSpace((inputs[i] as string)))
            //            continue;
            //        else
            //        {
            //            if ((inputs[i] as string).StartsWith("0"))
            //                inputs[i] = inputs[i].ToString().Substring(1, inputs[i].ToString().Length - 1);
            //        }
            //    }
            //}

            //if (WebOperationContext.Current.IncomingRequest.UriTemplateMatch != null)
            //{
            //    return new object();
            //}

            if (operationName == null)
                return null;

            var MethodName = operationName;

            VMKSAAuthentication auth = null;

            //by sharif 29/Sep/2015 to enable logging method name
            CallContext.SetData("MethodName", MethodName);

            CallContext.SetData("SCModule", filterContext.Request.RequestUri.Segments[1]);//.Current.IncomingRequest.UriTemplateMatch.RelativePathSegments[0]);

            if (!filterContext.Request.Headers.Contains("SecTokn"))
            {
                CallContext.SetData("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                CallContext.SetData("SecTokn", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "SecTokn").Value.FirstOrDefault());
            }


            string channel = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "ChannelID").Value.FirstOrDefault();

            if (!filterContext.Request.Headers.Contains("ChannelID") || !(channel.Trim().ToLower() == "ios" || channel.Trim().ToLower() == "android" || channel.Trim().ToLower() == "web"))
            {
                CallContext.SetData("ChannelID", "Web");
                //ClientContext.InvokedMethodName(operationName);
                //return new object();
            }
            else
            {
                CallContext.SetData("ChannelID", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "ChannelID").Value.FirstOrDefault());/* WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/
            }


            if (MethodName.ToLower() == "connect")
            {
                //CallContext.SetData("APISessionId", string.Format("{0}({1})", Guid.NewGuid().ToString(), "connect"));

                //ClientContext.APISessionId(CallContext.GetData("APISessionId").ToString());
                //ClientContext.Instance = new APISession();
                //ClientContext.Instance.SetWSCSession(new DicCollection());
                //ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            if (!filterContext.Request.Headers.Contains("UserIP"))
            {
                CallContext.SetData("UserIP", "Unauthorized");
                ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            else
            {
                CallContext.SetData("UserIP", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "UserIP").Value.FirstOrDefault());
            }


            if (filterContext.Request.Headers.Contains("AppVersion"))
            {
                CallContext.SetData("AppVersion", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "AppVersion").Value.FirstOrDefault());
            }



            if (!filterContext.Request.Headers.Contains("LoginId"))
            {
                if (MethodName.ToLower() != "getplansandpricingtable" && MethodName.ToLower() != "senddirectlink")
                    CallContext.SetData("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                CallContext.SetData("LoginId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "LoginId"));

                var LoginID = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "LoginId").Value.FirstOrDefault();

                auth = VMKSAAuthentication.DecryptToken(LoginID);
                if (auth == null)
                {
                    CallContext.SetData("APISessionId", "Unauthorized");
                    return new object();
                }
                DateTime authExpireTime;
                authExpireTime = DateTime.ParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null);
                //DateTime.TryParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null,
                //                   DateTimeStyles.None, out authExpireTime);
                //   DateTime authExpireTime = Convert.ToDateTime();
                if (authExpireTime <= DateTime.Now)
                {
                    CallContext.SetData("APISessionId", "LoginIdExpire");
                    return new object();
                }
                //if (auth.IpAddress != GetIpAddress())
                //{
                //    CallContext.SetData("APISessionId", "LoginIDNotBelog");
                //    return new object();
                //}
                if (auth.ChannelToken != CallContext.GetData("SecTokn").ToString())
                {
                    CallContext.SetData("APISessionId", "Unauthorized");
                    return new object();
                }
            }

            if (filterContext.Request.Headers.Contains("SessionId") && MethodName.ToLower() != "login")
            {
                CallContext.SetData("APISessionId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "SessionId").Value.FirstOrDefault());


                ClientContext.APISessionId(filterContext.Request.Headers.FirstOrDefault(z => z.Key == "SessionId").Value.FirstOrDefault());

                //WebOperationContext context = WebOperationContext.Current;
                //if (context != null)
                //{
                string userAgentInfo = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "User-Agent").Value.FirstOrDefault();
                if (userAgentInfo != null)
                    ClientContext.OSVersion(userAgentInfo);
                //}
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);



            }
            else if (MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin" || MethodName.ToLower() == "sendresetpasswordemail")
            {
                if (CallContext.GetData("APISessionId") == null)
                    CallContext.SetData("APISessionId", Guid.NewGuid().ToString());
                ClientContext.APISessionId(CallContext.GetData("APISessionId").ToString());
                ClientContext.Instance = new APISession();
                ClientContext.Instance.SetWSCSession(new DicCollection());
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);
            }

            if (CallContext.GetData("APISessionId") != null && !(MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin" || MethodName.ToLower() == "sendresetpasswordemail" || MethodName.ToLower() == "checkemail"))
            {
                if (!SecurityManagement.DeviceWithSessionBinding.CheckDeviceWithSessionBinding(CallContext.GetData("APISessionId").ToString(), filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Device-Id").Value.FirstOrDefault()))
                {
                    UnAuthorizedException s1 = new UnAuthorizedException(ResponseCode.Invalidinput_value);
                    CallContext.SetData("APISessionId", "devicewithsessionnotbinding");
                }
            }


            //ClientContext.SetAuthInfo(auth);




            return new object();
        }
    }
}
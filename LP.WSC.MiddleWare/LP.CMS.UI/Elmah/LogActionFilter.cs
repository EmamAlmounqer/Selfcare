using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace LP.CMS.UI.ActionFilters
{
    public class LogActionFilter : ActionFilterAttribute
    {
        public const string StopwatchKey = "StopwatchKey";
        public const string AuthenticationFilter = "AuthenticationFilter";

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);
            if (!actionContext.Request.Properties.ContainsKey(StopwatchKey))
                actionContext.Request.Properties[StopwatchKey] = Stopwatch.StartNew();
        }

        public override void OnActionExecuted(HttpActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
            var Responseresult499 = "";

            if (filterContext.ActionContext.Response != null && filterContext.ActionContext.Response.Content != null)
            {
                Responseresult499 = filterContext.ActionContext.Response.Content.ReadAsStringAsync().Result;
                //StatusCode = routeData.Response.StatusCode.ToString();
                if (filterContext.ActionContext.Response.Content.GetType().FullName.Contains(typeof(ClientErrorResponse).Name))
                {
                    List<ClientErrorResponse> model = JsonConvert.DeserializeObject<List<ClientErrorResponse>>(Responseresult499);
                    bool WriteError = false;
                    for (int i = 0; i < model.Count; i++)
                    {
                        if (model[i].ResponseCode != System.Net.HttpStatusCode.OK)
                        {
                            WriteError = true;
                            break;
                        }
                    }
                    if (WriteError)
                    {
                        string Message;
                        string MobileUserInfoshort;
                        var val = BuildElmahText(filterContext, model, out Message, out MobileUserInfoshort);

                        ElmahFile.WriteCustomeExceptionToElmah(this.GetType().Namespace, MobileUserInfoshort, "Error in processing: " + Message, val);
                    }
                }
            }
            if (ElmahFile.WebAPiLogLevel() == "trace")
            {
                HttpStatusCode StatusCode;
                string Message;
                var val = BuildAPILogElmahText(filterContext.ActionContext, out StatusCode, out Message);
                //string UserName;
                //APICommon.GetRequestHeaderValue(filterContext.ActionContext.Request, "UserName", out UserName);
                string UserName = HttpContext.Current.User.Identity.Name;
                ElmahFile.WriteAPILogToElmah(this.GetType().Namespace, UserName, Message, val, StatusCode);
            }
        }

        private static string BuildAPILogElmahText(HttpActionContext filterContext, out HttpStatusCode StatusCode, out string ErrorMessage)
        {
            string controllerName;

            string ResponseResult;
            //   string StatusCode;
            string IPAddress;
            string UserIdentity;
            string MobileUserInfo;
            string Requestresult;
            string DeserializedResponseResult;
            string ReturnValue;
            string MobileUserInfoshort;
            string ExecutionTime;
            string FilterType;
            string FileName;
            ProcessActionContext(filterContext, out controllerName, out ResponseResult, out StatusCode, out IPAddress, out UserIdentity, out MobileUserInfo, out MobileUserInfoshort, out Requestresult, out DeserializedResponseResult, out ExecutionTime, out FilterType, out FileName);

            ErrorMessage = MobileUserInfoshort + " requested: " + filterContext.Request.RequestUri.AbsolutePath + "(" + ExecutionTime + " ms)";

            ReturnValue = "Total Execution Time: " + ExecutionTime + "(ms)";
            ReturnValue += "\r\n ------------------------------------------- \r\n";
            ReturnValue += "Merchandising API Info:\r\n";
            ReturnValue += "\t- IP Address: " + IPAddress;
            ReturnValue += "\r\n\t- Authorization Type: " + FilterType;

            ReturnValue += "\r\n ------------------------------------------- \r\n";
            ReturnValue += " Request date: " + DateTime.Now.ToString();
            ReturnValue += "\r\n URL:" + filterContext.Request.RequestUri.OriginalString;

            ReturnValue += "\r\n User Identity: " + UserIdentity;
            ReturnValue += "\r\n Controller: " + controllerName;

            ReturnValue += "\r\n ------------------------------------------- \r\n";
            ReturnValue += "\r\n Request:\r\n" + Requestresult;
            if (FileName != "")
                ReturnValue += "File Name:" + FileName;
            ReturnValue += "\r\n ------------------------------------------- \r\n";
            ReturnValue += "\r\n Response:\r\n" + DeserializedResponseResult;
            ReturnValue += "\r\n ------------------------------------------- \r\n";
            ReturnValue += "\r\n Response JSON:\r\n" + ResponseResult;
            return ReturnValue;
        }

        private static string BuildElmahText(HttpActionExecutedContext filterContext, List<ClientErrorResponse> model, out string ErrorMessage, out string MobileUserInfoshort)
        {
            string controllerName;
            string ResponseResult;
            HttpStatusCode StatusCode;
            string IPAddress;
            string UserIdentity;
            string MobileUserInfo;
            //string MobileUserInfoshort;
            string Requestresult;
            string DeserializedResponseResult;
            string Responseresult499;
            string ExecutionTime;
            string FilterType;
            string FileName;
            ProcessActionContext(filterContext.ActionContext, out controllerName, out ResponseResult, out StatusCode, out IPAddress, out UserIdentity, out MobileUserInfo, out MobileUserInfoshort, out Requestresult, out DeserializedResponseResult, out ExecutionTime, out FilterType, out FileName);

            Responseresult499 = "Total Execution Time: " + ExecutionTime + "(ms)";
            Responseresult499 += "\r\n ------------------------------------------- \r\n";
            Responseresult499 += "Merchandising API Info:\r\n";
            Responseresult499 += "\t- IP Address: " + IPAddress;
            Responseresult499 += "\r\n\t- Authorization Type: " + FilterType;

            ErrorMessage = filterContext.Request.RequestUri.AbsolutePath;

            Responseresult499 += "\r\n ------------------------------------------- \r\n";
            Responseresult499 += "\r\n Error(s): ";

            for (int i = 0; i < model.Count; i++)
            {
                if (model[i].ResponseCode != System.Net.HttpStatusCode.OK)
                {
                    Responseresult499 += "\r\n\t Error Code: " + model[i].ResponseCode;
                    Responseresult499 += "\r\n\t Error Name: " + model[i].ResponseName;
                    Responseresult499 += "\r\n\t Entity ID: " + model[i].EntityID;
                    Responseresult499 += "\r\n\t Error Message: " + model[i].Message;
                    Responseresult499 += "\r\n\t Error Content: " + model[i].Content;
                    Responseresult499 += "\r\n\t ************* \r\n";
                }
            }

            Responseresult499 += "\r\n ------------------------------------------- \r\n";
            Responseresult499 += " Request date: " + DateTime.Now.ToString();
            Responseresult499 += "\r\n URL:" + filterContext.ActionContext.Request.RequestUri.OriginalString;

            Responseresult499 += "\r\n User Identity: " + UserIdentity;

            Responseresult499 += "\r\n ------------------------------------------- \r\n";
            Responseresult499 += "\r\n Request:\r\n" + Requestresult;
            if (FileName != "")
                Responseresult499 += "File Name:" + FileName;
            Responseresult499 += "\r\n ------------------------------------------- \r\n";
            Responseresult499 += "\r\n Response:\r\n" + DeserializedResponseResult;
            return Responseresult499;
        }

        private static void ProcessActionContext(HttpActionContext MyActionContext, out string controllerName, out string ResponseResult, out HttpStatusCode StatusCode, out string IPAddress, out string UserIdentity, out string MobileUserInfo, out string MobileUserInfoshort, out string Requestresult, out string DeserializedResponseResult, out string ExecutionTimeString, out string FilterType, out string FileName)
        {
            controllerName = MyActionContext.ControllerContext.Controller.ToString();
            var actionName = MyActionContext.ControllerContext.Controller.ToString();
            //string serializedData = string.Empty;
            ResponseResult = "";
            // HttpStatusCode StatusCode;
            IPAddress = "";
            UserIdentity = "";
            MobileUserInfo = "";
            MobileUserInfoshort = "";
            DeserializedResponseResult = "";
            FileName = "";

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;
            if (hfc.Count > 0)
            {
                System.Web.HttpPostedFile hpf = hfc[0];
                FileName = hpf.FileName;
            }

            if (MyActionContext.Response != null && MyActionContext.Response.Content != null)
            {
                if (!MyActionContext.Response.Content.Headers.ContentType.ToString().Contains("image"))
                {
                    if (!MyActionContext.Response.Content.Headers.ContentType.ToString().Contains("video"))
                    {
                        ResponseResult = MyActionContext.Response.Content.ReadAsStringAsync().Result.ToString();
                        //StatusCode = routeData.Response.StatusCode.ToString();
                        dynamic array = JsonConvert.DeserializeObject(ResponseResult.ToString());

                        DeserializedResponseResult += JsonConvert.DeserializeObject(ResponseResult.ToString()) + "\r\n";
                    }
                    else
                    {
                        DeserializedResponseResult = "Video";
                    }
                }
                else
                {
                    DeserializedResponseResult = "Image";
                }
            }
            if (MyActionContext.Response != null)
            {
                // ResponseResult = routeData.Response.Content.ReadAsStringAsync().Result;
                StatusCode = MyActionContext.Response.StatusCode;
            }
            else
            {
                StatusCode = (HttpStatusCode)0;
            }
            if (MyActionContext.Request.Properties.ContainsKey("MS_HttpContext"))
            {
                IPAddress = ((HttpContextWrapper)MyActionContext.Request.Properties["MS_HttpContext"]).Request.UserHostAddress;
                UserIdentity = ((HttpContextWrapper)MyActionContext.Request.Properties["MS_HttpContext"]).Request.LogonUserIdentity.Name;
            }
            // string Machine = Environment.MachineName;
            Requestresult = "";

            foreach (object obj in MyActionContext.ActionArguments.Keys)
            {
                string s = obj.ToString();
                if (MyActionContext.ActionArguments[s] != null) Requestresult += s + " :" + MyActionContext.ActionArguments[s].ToString() + "\r\n";
            }
            MobileUserInfo += HttpContext.Current.User.Identity.Name + "\r\n";
            FilterType = "None";
            if (MyActionContext.Request.Properties.ContainsKey(AuthenticationFilter))
            {
                FilterType = MyActionContext.Request.Properties[AuthenticationFilter].ToString();
            }
            Stopwatch stopwatch = (Stopwatch)MyActionContext.Request.Properties[StopwatchKey];

            double ExecutionTime = stopwatch.Elapsed.TotalSeconds;
            if (ExecutionTime > 5)
            {
                ElmahFile.WriteInfoToElmah(typeof(LogActionFilter).Namespace, MobileUserInfo, "Execution took more than 5 seconds (" + ((int)ExecutionTime).ToString() + " seconds)! - " + MyActionContext.Request.RequestUri.AbsolutePath, "");
            }
            ExecutionTimeString = stopwatch.Elapsed.TotalMilliseconds.ToString();
        }
    }
}
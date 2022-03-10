using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Serialization;
using LP.WSC.Core.SessionsManagement;
using System.Xml;
using LP.WSC.Core.Utilites;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public class ActionMonitoringModule : IHttpModule
    {
        public void Dispose()
        {

        }

        public void Init(HttpApplication context)
        {
            context.PreRequestHandlerExecute += new EventHandler(context_PreRequestHandlerExecute);
            context.EndRequest += new EventHandler(context_EndRequest);
            context.AuthorizeRequest += new EventHandler(context_AuthorizeRequest);
            context.BeginRequest += new EventHandler(context_BeginRequest);
        }

        void context_AuthorizeRequest(object sender, EventArgs e)
        {

        }

        void context_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            HttpContext context = ((HttpApplication)sender).Context;
            var c = context.Request;
        }

        void context_EndRequest(object sender, EventArgs e)
        {
            HttpContext context = ((HttpApplication)sender).Context;
            if (context.Items["userEmail"] != null)
            {
                string email = context.Items["userEmail"].ToString();
                int RegId = 0;
                if (ClientContext.Instance == null || string.IsNullOrEmpty(ClientContext.Instance["RegId"]))
                {
                    using (LP.WSC.DataAccess.WSCEntities db = new LP.WSC.DataAccess.WSCEntities())
                    {
                        LP.WSC.DataAccess.Registration registration = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
                        if (registration != null)
                        {
                            RegId = registration.ID;
                        }
                    }
                }
                else
                {
                    RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                try
                {
                    string MethodName = context.Items["MethodName"].ToString().ToLower();
                    if (MethodName == LP.WSC.Core.Utilites.BusinessProcess.Login.ToString().ToLower())
                        Task.Run(async () => await CommonUtilites.SaveBlocked(RegId, LP.WSC.Core.Utilites.BusinessProcess.Login).ConfigureAwait(false));
                    if (MethodName == LP.WSC.Core.Utilites.BusinessProcess.SendResetPasswordEmail.ToString().ToLower())
                        Task.Run(async () => await CommonUtilites.SaveBlocked(RegId, LP.WSC.Core.Utilites.BusinessProcess.SendResetPasswordEmail).ConfigureAwait(false));
 // In OperationBase    //if (MethodName == LP.WSC.Core.Utilites.BusinessProcess.ValidateAndReservePromoCode.ToString().ToLower())
                    //    Task.Run(async () => await CommonUtilites.SaveBlocked(RegId, LP.WSC.Core.Utilites.BusinessProcess.ValidateAndReservePromoCode).ConfigureAwait(false));
                }
                catch { }
            }
        }

        void context_BeginRequest(object sender, EventArgs e)
        {
            HttpContext context = ((HttpApplication)sender).Context;
            string soapMessage = GetSoapMessage(context);
            if(!string.IsNullOrEmpty(soapMessage))
            context.Items.Add("userEmail", GetUserEmail(soapMessage));
        }

        private string GetSoapMessage(HttpContext context)
        {
            byte[] buffer = new byte[context.Request.InputStream.Length];
            context.Request.InputStream.Read(buffer, 0, buffer.Length);
            context.Request.InputStream.Position = 0;
            return Encoding.ASCII.GetString(buffer);
        }

        private string GetUserEmail(string soapMessage)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(soapMessage.ToLower());
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("b", "http://tempuri.org/");
            XmlNodeList xnList = doc.SelectNodes("//b:Email", nsmgr);

            if (xnList.Count == 0)
                xnList = doc.SelectNodes("//b:email", nsmgr);

            if (xnList.Count > 0) 
                return xnList[0].InnerText;
            
            return "";
        }
    }
}


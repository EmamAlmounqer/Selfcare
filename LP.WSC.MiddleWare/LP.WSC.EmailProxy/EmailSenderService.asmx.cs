using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Services;

namespace Virgin.EmailProxy
{
    /// <summary>
    /// Summary description for EmailSenderService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/SendEmail")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class EmailSenderService : System.Web.Services.WebService
    {
        private static string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        private static string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        private static string EMAIL_SENDER = ConfigurationManager.AppSettings.Get("EMAIL_SENDER");

        private static string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        private static string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");

        [WebMethod]
        public bool SendEmail(string senderEmail,
                         string[] destinationEmailAddressList,
                         string subject,
                         string body)
        {

            SmtpClient objSmtpClient = new SmtpClient();
            objSmtpClient.EnableSsl = true;
        
            objSmtpClient.Host = WSC_SMTP_HOST;
            objSmtpClient.Port = Convert.ToInt32(WSC_SMTP_PORT);
            //objSmtpClient.UseDefaultCredentials = true;
            objSmtpClient.Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD);
            try
            {
                foreach (string destAddr in destinationEmailAddressList)
                {

                    using (MailMessage message = new MailMessage(
                    new MailAddress(senderEmail, EMAIL_SENDER),
                    new MailAddress(destAddr, "customer")
                                            ))
                    {
                        message.Subject = subject;
                        message.Body = body;
                        message.IsBodyHtml = true;
                        ServicePointManager.ServerCertificateValidationCallback =
    delegate (object s, X509Certificate certificate,
             X509Chain chain, SslPolicyErrors sslPolicyErrors)
    { return true; };
                        objSmtpClient.Send(message);
                    }
                }
                return true;
            }
            catch(Exception ex) { return false; }
        }
    }
}

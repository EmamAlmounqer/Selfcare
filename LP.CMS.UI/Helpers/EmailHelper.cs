using System;
using System.Net;
using System.Net.Mail;

namespace LP.CMS.UI
{
    public static class EmailHelper
    {
        private static string WebsiteEmail
        {
            get { return System.Configuration.ConfigurationManager.AppSettings["WebsiteEmail"]; }
        }

        private static string WebsiteEmailName
        {
            get { return System.Configuration.ConfigurationManager.AppSettings["WebsiteEmailName"]; }
        }

        private static string WebsiteEmailPassword
        {
            get { return System.Configuration.ConfigurationManager.AppSettings["WebsiteEmailPassword"]; }
        }

        //public static bool SendWelcomeEmail(ApplicationUserModel info)
        //{
        //    //to make gmail account send email by code, you need to set the flag (Allow less secure apps) On by the below link
        //    //https://myaccount.google.com/lesssecureapps?pli=1
        //    if (info == null || string.IsNullOrEmpty(info.Email)) return false;
        //    MailAddress fromAddress = new MailAddress(WebsiteEmail, WebsiteEmailName);
        //    MailAddress toAddress = new MailAddress(info.Email, info.Name);
        //    string fromPassword = WebsiteEmailPassword;
        //    string subject = "أهلا وسهلا بك في برنامج مولد الجدول الدراسي";
        //    string body = Resources.Templates.WelcomeEmail;
        //    body = body.Replace("ApplicationUserName", info.Name);
        //    body = body.Replace("LoginID", info.LoginID);
        //    body = body.Replace("Password", info.Password);
        //    body = body.Replace("SystemURL", System.Configuration.ConfigurationManager.AppSettings["SystemURL"]);
        //    var smtp = new SmtpClient
        //    {
        //        Port = 587,
        //        Timeout = 20000,
        //        EnableSsl = true,
        //        Host = "smtp.gmail.com",
        //        DeliveryMethod = SmtpDeliveryMethod.Network,
        //        Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
        //    };
        //    try
        //    {
        //        using (var message = new MailMessage(fromAddress, toAddress)
        //        {
        //            Subject = subject,
        //            Body = body,
        //            IsBodyHtml = true
        //        })
        //        {
        //            smtp.Send(message);
        //            return true;
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        return false;
        //    }
        //}

        public static bool SendRequestEmail(string requestDescription)
        {
            return false;
        }
    }
}
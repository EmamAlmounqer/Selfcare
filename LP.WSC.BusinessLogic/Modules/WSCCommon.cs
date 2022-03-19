using System;
using System.Configuration;
using System.Linq;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.DataAccess;

namespace LP.WSC.BusinessLogic.Modules
{
    public class WSCCommon
    {
        private static string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        private static string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        private static string EMAIL_SENDER = ConfigurationManager.AppSettings.Get("EMAIL_SENDER");
        private static string regPinDigit = ConfigurationManager.AppSettings.Get("regPinDigit");
        private static string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        private static string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");
        private static string includeAlphainRegPin = ConfigurationManager.AppSettings.Get("includeAlphainRegPin");
        private static string EMAIL_SENDER_Address = ConfigurationManager.AppSettings.Get("EMAIL_SENDER_Address");
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public static bool sendEmail(string senderEmail,
                         string[] destinationEmailAddressList,
                         string subject,
                         string body)
        {
            try
            {
                EmailProxy.EmailSenderService sender = new EmailProxy.EmailSenderService();
                return sender.SendEmail(senderEmail ?? EMAIL_SENDER_Address, destinationEmailAddressList, subject, body);
            }
            catch { return false; }
        }
        //public static bool sendSMSWithLimited(string MSISDN, string message, string userId)
        //{
        //    MSISDN = MSISDN.TrimStart('0');
        //    if (MSISDN.Length == 9)
        //        MSISDN = COUNTRY_CODE + MSISDN;
        //    else if (MSISDN.Length == 10 && MSISDN.StartsWith("0"))
        //        MSISDN = COUNTRY_CODE + MSISDN.Substring(1, 9);
        //    bool result = true;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        bool test = (db.SMSLog.Count(x => x.CreatedDate == DateTime.Now && x.UserIp == userId) < 10) && (db.SMSLog.Count(x => x.CreatedDate == DateTime.Now && x.Msisdn ==  MSISDN) < 3);
        //        result = CommonAPIs.SendSMS(EMAIL_SENDER, MSISDN, message, false);
        //        if (result)
        //        {
        //            SMSLog smsLog = new SMSLog()
        //            {
        //                Msisdn = MSISDN,
        //                UserIp = userId,
        //                CreatedDate = DateTime.Now
        //            };
        //            db.SMSLog.Add(smsLog);
        //            db.SaveChanges();
        //        }
        //    }
        //    return result;
        //}
        public static bool sendSMS(string MSISDN, string message,bool isArabic)
        {
            MSISDN = MSISDN.TrimStart('0');
            if (MSISDN.Length == 9)
                MSISDN = COUNTRY_CODE + MSISDN;
            else if (MSISDN.Length == 10 && MSISDN.StartsWith("0"))
                MSISDN = COUNTRY_CODE + MSISDN.Substring(1, 9);

            bool result = true;
            result = CommonAPIs.SendSMS(EMAIL_SENDER, MSISDN, message, isArabic);
            return result;
        }

        public static string GenerateRegPin()
        {
            int PinDigit = int.Parse(regPinDigit);

            bool includeAlpha = includeAlphainRegPin.ToUpper() == "TRUE" ? true : false;

            string chars = string.Empty;

            if (includeAlpha)

                chars = "ABCDEFGHIJKL0123456789MNOPQRSTUVWXYZ0123456789";
            else
                chars = "0123456789";

            var random = new Random();
            var result = new string(
                Enumerable.Repeat(chars, PinDigit)
                          .Select(s => s[random.Next(s.Length)])
                          .ToArray());

            return result;
        }
        public static string GenerateVerficationCode() {

            Random generator = new Random();
            String r = generator.Next(0, 1000000).ToString("D6");
            return r;

        }

        public static string GetMsgTemplete(string MsgKey, string lang, out bool isArabic)
        {
            if(string.IsNullOrEmpty(lang)){
                lang="en";
            }
            isArabic = false;
            using (WSCEntities db = new WSCEntities())
            {
                if (lang.ToLower() == "ar")
                {
                    isArabic = true;
                    return db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == MsgKey).ArabicTemplet;
                   
                }
                else
                {
                    isArabic = false;
                    return db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == MsgKey).EnglishTemplet;
                  
                }
            }
        }
    }
}
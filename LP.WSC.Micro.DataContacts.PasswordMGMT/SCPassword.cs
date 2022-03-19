using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.DataContracts;
using LP.Core.Utilities.Common;
using System.Configuration;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.PasswordMGMT
{
    public partial class SCPassword
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        public ResponseResult SendResetPasswordEmail(string email) {
            //CHECK EMAIL
            int regId = 0;
            bool isArabic = false;
            string lang = "En";
            string Msg = string.Empty;
            string verficationCode;
            using (var db = new WSCEntities())
            {
                regId = db.Registration.FirstOrDefault(x => x.Email == email).ID;
            }
            if (regId==0)//NOT REGISTERED EMAIL
                return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            //GENERATE VERFICATION CODE // 
            verficationCode = CommonUtilites.GeneratePin();//  WSCCommon.GenerateRegPin();
 
        
            //ADD RECORD TO VERFICATION TABLE
            using (var db = new WSCEntities())
            {
                Verification verficationTbl = (new Verification {
                    RegID = regId,
                    Code = verficationCode,
                    CodeDateTime = DateTime.Now,
                    MonitoredProcessID = (int)MonitoredProcesses.resetPassword,
                    ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod))

                });
            }
            //GET EMAIL TEMPLET /
                  Msg = GetMsgTemplete("PasswordVerficationCode", lang, out isArabic);
            //SEND EMAIL
            bool result = CommonUtilites.sendEmail(string.Format(Msg, verficationCode), "Password Verfication Code", email);
            return (new ValidationMsg())[ResponseCode.Success].Result; ;
        }
        public static string GetMsgTemplete(string MsgKey, string lang, out bool isArabic)
        {
            if (string.IsNullOrEmpty(lang))
            {
                lang = "en";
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.MNP;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;

namespace LP.WSC.Micro.MNP.API
{
    public class MNPOperation
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        public MNPResponse GetRequestMNP()
        {
            MNPResponse MNPResult = new MNPResponse();
            //using (WSCEntities db = new WSCEntities())
            //    {
            //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //    if (regId != 0)
            //    {
            //        string verficationCode = string.Empty;
            //        ResponseResult Response = new ResponseResult();
            //        // var user1 = db.Booked_Numbers.FirstOrDefault(z => z.BookedNumber.Equals(MSISDN) && z.ReservationStatus == 3);
            //        var user = db.Registration.FirstOrDefault(y => y.ID == regId);
            //        if(){

            //          }

            //        //if (string.IsNullOrEmpty(user.Password) && string.IsNullOrEmpty(user.Email))
            //        //{
            //        regId = user.ID;
            //        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP);
            //        if (ExistVerification != null)
            //            verficationCode = ExistVerification.Code;
            //        else
            //        {
            //            verficationCode = CommonUtilites.GeneratePin();
            //            //ADD RECORD TO VERFICATION TABLE
            //            Verification verficationTbl = (new Verification
            //            {
            //                RegID = regId,
            //                Code = verficationCode,
            //                CodeDateTime = DateTime.Now,
            //                MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP,
            //                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
            //                Status = 1
            //            });
            //            db.Verification.Add(verficationTbl);
            //            db.SaveChanges();
            //        }


            //        HttpClientContext.Add("ResponseCode", "OTP");
            //        HttpClientContext.Add("uniqueDeviceId", Email);
            //        HttpClientContext.Add("VerficationCode", verficationCode);
            //        HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

            //        MNPResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //        return MNPResult;
            //    }
            //    else
            //    {
            MNPResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return MNPResult;
            //    }

            //    }
            //}


        }
    }
}
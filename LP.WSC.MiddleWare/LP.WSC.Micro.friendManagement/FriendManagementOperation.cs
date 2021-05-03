using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.friendManagement.DataContract;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LP.WSC.Micro.friendManagement
{
    public class FriendManagementOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string VerficationCodeExpiryPeriod = System.Configuration.ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();

        public booleanResult RequestMoreData(string MSISDN, string FriendMSISDN)
        {
            booleanResult Result = new booleanResult();
            try
            {
                int  regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                FriendMSISDN = FriendMSISDN.StartsWith(COUNTRY_CODE) ? FriendMSISDN : COUNTRY_CODE + FriendMSISDN;
                bool HaveBookedNumber = CheckFriendHaveBookedNumber(FriendMSISDN, regid);
                if (HaveBookedNumber)
                {
                    GenerateOTP(MSISDN);
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else if (!HaveBookedNumber)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }
                return Result;
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }
        }

        public bool CheckFriendHaveBookedNumber(string FriendMSISDN, int REG_ID)
        {
            bool HaveBookedNumber = false;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == FriendMSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.BookingExpiryDate > DateTime.Now && x.RegId != REG_ID);
                    HaveBookedNumber = bookednumber != null;
                }
                catch (Exception) { }
            }
            return HaveBookedNumber;
        }
        public string GenerateOTP(string MSISDN)
        {
            string verficationCode = string.Empty;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.SendOTPCodeToMSISDN);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.SendOTPCodeToMSISDN,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }
            }
            #region ---------Generate Deeplink & Notification Parameters----------
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            param.Add(new @params { key = "MSISDN", value = MSISDN });
            param.Add(new @params { key = "code", value = verficationCode });
            string Url = deepLinkingGeneration.GetDeepLinking("profile", "Friend OTP", param);
            HttpClientContext.Add("URl_VerificationCode_DP", Url);
            HttpClientContext.Add("VerficationCode", verficationCode);
            HttpClientContext.Add("uniqueDeviceId", MSISDN);
            #endregion ---------Generate Deeplink & Notification Parameters----------
            return verficationCode;
        }
    }
}
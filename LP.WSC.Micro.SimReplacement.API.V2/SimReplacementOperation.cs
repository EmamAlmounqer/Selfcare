using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.SimReplacement;
using Newtonsoft.Json;
using RestSharp;

namespace LP.WSC.Micro.SimReplacement.API.V2
{
    public class SimReplacementOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");
        public booleanResult BlockSIM(string MSISDN, bool block, string otp)
        {
            booleanResult result = new booleanResult();
            SimReplacement objSimReplacement = new SimReplacement();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int code;
                if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                result.Response.IsSuccess = objSimReplacement.BlockSIM(MSISDN, block, otp, ClientContext.Instance["Email"], Convert.ToInt32(ClientContext.Instance["RegId"]), out code);
                if (result.Response.IsSuccess == true && code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return result;
                }
                else if (code == 3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SUBSCRIPTION_NOT_FOUND].Result;
                    return result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return result;
                }
                else if (code == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FaildToUpdateInCRM].Result;
                    return result;
                }
                else if (code == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SimIsAlreadyBlocked].Result;
                    return result;
                }
                else if (code == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SimIsNotBlocked].Result;
                    return result;
                }
                else if (code == -6)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }




        public booleanResult Request(string MSISDN)
        {
            booleanResult Results = new booleanResult();
            string verficationCode = string.Empty;

            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            WSCEntities db = new WSCEntities();
            Booked_Numbers numbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
            if (numbersDetails != null)
            {
                VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
                if (ExistVerification != null)
                {
                    if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                        return Results;
                    }
                    ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                    if (ExistVerification.RetryCount > RetryRequestOTPCount)
                    {
                        ExistVerification.RetryCount = 1;
                    }
                    ExistVerification.LastRetryDatetime = DateTime.Now;
                    verficationCode = ExistVerification.Code;
                    db.SaveChanges();

                }

                else
                {
                    int retryCount = 1;
                    VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                    if (oldVerification != null)
                    {
                        if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            return Results;
                        }
                        retryCount = (oldVerification.RetryCount ?? 1) + 1;
                        if (retryCount > RetryRequestOTPCount)
                        {
                            retryCount = 1;
                        }
                    }

                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    VerificationOTP verficationOTPTbl = (new VerificationOTP
                    {
                        MSISDN = MSISDN,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1,
                        RetryCount = retryCount,
                        LastRetryDatetime = DateTime.Now
                    });
                    db.VerificationOTP.Add(verficationOTPTbl);
                    db.SaveChanges();
                }


                NotificationEngine notification = new NotificationEngine();
                List<EventParam> parameterList = new List<EventParam>();

                parameterList = new List<EventParam>();
                parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
                //parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });

                notification.CallNotification("Check/SendOTP", MSISDN, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;


            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            return Results;
        }





    }
}
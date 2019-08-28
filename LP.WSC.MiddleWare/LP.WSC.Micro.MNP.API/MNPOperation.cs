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
    public class MNPOperation : OperationBase
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString();
        private static string TestingOTP = ConfigurationManager.AppSettings["TestingOTP"].ToString();
        
        public MNPResponse GetMNPOTP(string MSISDN )
        {
            string verficationCode = string.Empty;
            MNPResponse MNPResult = new MNPResponse();
          if( MSISDN.StartsWith(COUNTRY_CODE) && MSISDN.Length == 12)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1 );
                    if (ExistVerification != null)
                        verficationCode = ExistVerification.Code;
                    else
                    {
                        verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLE
                        VerificationOTP verficationTbl = (new VerificationOTP
                        {
                            MSISDN = MSISDN,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1
                        });
                        db.VerificationOTP.Add(verficationTbl);
                        db.SaveChanges();
                    }

                }
                HttpClientContext.Add("ResponseCode", "MNPOTP");
                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                HttpClientContext.Add("VerficationCode", verficationCode);
                HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

                MNPResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return MNPResult;
            }

            MNPResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            return MNPResult;
           


        }

        public OperatorsInfoResponse GetOperatorsInfo()
        {
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                OperatorsInfoResponse Result = new OperatorsInfoResponse();
                List<ListOfOperators> ListOfOperators = new List<ListOfOperators>();
                string lang = HttpClientContext.Get("Lang").ToLower();
                var Results = client.GetServiceProviders();
                if (lang == "ar")
                {
                    foreach (var result in Results)
                    {
                        ListOfOperators Operator = new ListOfOperators()
                        {
                            Id = result.ID,
                            Operator = result.NameAr
                        };
                        ListOfOperators.Add(Operator);
                    }
                }
                else
                {
                    foreach (var result in Results)
                    {
                        ListOfOperators Operator = new ListOfOperators()
                        {
                            Id = result.ID,
                            Operator = result.NameEn
                        };
                        ListOfOperators.Add(Operator);

                    }
                }
                Result.Operators = ListOfOperators;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }
         
        }

        public MNPStatusResponse CheckStatus(string MSISDN)
        {
            MNPStatusResponse Result = new MNPStatusResponse();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers MNPStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus==1||x.ReservationStatus==3)&& x.IsMNP==true);
                if (MNPStatus != null)
                {
                    Result.MNPStatus = MNPStatus.MNPStatusID;
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
                
            }
        }

        public SubmitFormAndVerifyResponse SubmitFormAndVerify(string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            DateTime  InitialexpiryDate = Intervalfun(InitialReservePeriod);
            SubmitFormAndVerifyResponse Result = new SubmitFormAndVerifyResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
               
                if (MNPNumber.StartsWith(COUNTRY_CODE) && MNPNumber.Length == 12)
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var ValidateOTP = db.VerificationOTP.Any(x => x.Code == OTP && x.ExpiryDate >= DateTime.Now);
                        if ( ValidateOTP || OTP == TestingOTP)
                        {
                            Booked_Numbers MNPBookedNumber = new Booked_Numbers
                            {
                                RegId = regId,
                                BookedNumber = MNPNumber,
                                OperatorId= OperatorId,
                                IsMNP=true,
                                ReservationStatus= (int)ReservationType.initial,
                                BookingExpiryDate = InitialexpiryDate,
                                UserIP = (string)HttpClientContext.Get("UserIP"),
                                ProductCode = "1",
                                VanityLevelId = 0,
                                MNPContactNumber = ContactNumber


                            };
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            return Result;
                        }
                    }
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
            }
            else { 
            Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return Result;
            }
        }

        public DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }
    }
}
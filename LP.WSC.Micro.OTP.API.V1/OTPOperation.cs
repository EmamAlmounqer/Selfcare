using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.OTP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static System.Net.WebRequestMethods;
using System.Web.Script.Serialization;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.OTP.API.V1
{
    public class OTPOperation : IDisposable
    {
        private readonly string _expiryPeriodForOTP = System.Configuration.ConfigurationManager.AppSettings["ExpiryPeriodForOTP"];
        private readonly string _expiryPeriodForOTPinMin = System.Configuration.ConfigurationManager.AppSettings["ExpiryPeriodForOTPinMin"];
        private readonly bool _enableTestOTP = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableTestOTP"]);
        private readonly string _testOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public RequestOTPResponse Request(Request request)
        {
            RequestOTPResponse response = new RequestOTPResponse();
            if(request == null)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }
            if (string.IsNullOrEmpty(request.Email) && string.IsNullOrEmpty(request.MSISDN))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }
            if (!string.IsNullOrEmpty(request.MSISDN) && !request.MSISDN.StartsWith(COUNTRY_CODE))
            {
                request.MSISDN = CommonUtilites.AddCountryCodeToMSISDN(request.MSISDN);
            }
            if (!string.IsNullOrEmpty(request.MSISDN) && ((request.MSISDN.StartsWith(COUNTRY_CODE) && request.MSISDN.Length != 12) || (request.MSISDN.StartsWith("05") && request.MSISDN.Length != 10)))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }

            // if they call the service for the same number and email and still not expired and not used we will return the time
            using (WSCEntities db = new WSCEntities())
            {
                var existingOTP = db.OTP.Where(x => (x.Email == request.Email || x.MSISDN == request.MSISDN) && !x.IsUsed && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (existingOTP != null)
                {
                    response.RemainigTime = CalculateTimeDifference(DateTime.Now, existingOTP.ExpiryDate);

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }
                else
                {
                    LP.WSC.DataAccess.OTP newOTP = new LP.WSC.DataAccess.OTP();
                    newOTP.Code = _enableTestOTP ? _testOTP : GeneratePin();
                    newOTP.Email = request.Email;
                    newOTP.MSISDN = request.MSISDN;
                    newOTP.CreationDate = DateTime.Now;
                    newOTP.ExpiryDate = DateTime.Now.Add(ConvertToTimeSpan(_expiryPeriodForOTP));
                    db.OTP.Add(newOTP);
                    db.SaveChanges();

                    response.RemainigTime = CalculateTimeDifference(newOTP.CreationDate, newOTP.ExpiryDate);

                    // NETriggers
                    if (!string.IsNullOrEmpty(request.MSISDN))
                    {
                        NotificationEngine notification = new NotificationEngine();
                        List<EventParam> parameterList = new List<EventParam>();

                        parameterList = new List<EventParam>();
                        parameterList.Add(new EventParam() { Name = "VerficationCode", Value = newOTP.Code });
                        parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                        notification.CallNotification("Auction/OTP", request.MSISDN, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();
                    }
                    if (!string.IsNullOrEmpty(request.Email))
                    {
                        NotificationEngine notification = new NotificationEngine();
                        List<EventParam> parameterList = new List<EventParam>();

                        parameterList = new List<EventParam>();
                        parameterList.Add(new EventParam() { Name = "VerficationCode", Value = newOTP.Code });
                        parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                        notification.CallNotification("Auction/OTP", request.Email, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                    }
                }
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }

        }

        public booleanResult Verify(Verify verify)
        {
            booleanResult response = new booleanResult();
            if (verify == null)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }
            if (string.IsNullOrEmpty(verify.Email) && string.IsNullOrEmpty(verify.MSISDN))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }
            if (!string.IsNullOrEmpty(verify.MSISDN) && !verify.MSISDN.StartsWith(COUNTRY_CODE))
            {
                verify.MSISDN = CommonUtilites.AddCountryCodeToMSISDN(verify.MSISDN);
            }
            if (!string.IsNullOrEmpty(verify.MSISDN) && ((verify.MSISDN.StartsWith(COUNTRY_CODE) && verify.MSISDN.Length != 12) || (verify.MSISDN.StartsWith("05") && verify.MSISDN.Length != 10)))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                var existingOTP = db.OTP.Where(x => x.Code == verify.OTP && (x.Email == verify.Email || x.MSISDN == verify.MSISDN) && !x.IsUsed && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (existingOTP != null)
                {
                    existingOTP.IsUsed = true;
                    db.SaveChanges();
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;

                }
                return response;
            }

        }
        public static TimeSpan ConvertToTimeSpan(string timeString)
        {
            string[] parts = timeString.Split(' ');

            string[] firstPart = parts[0].Split(':');
            int days = int.Parse(firstPart[0]);
            int hours = int.Parse(firstPart[1]);

            string[] secondPart = parts[1].Split(':');
            int minutes = int.Parse(secondPart[0]);
            int seconds = int.Parse(secondPart[1]);

            return new TimeSpan(days, hours, minutes, seconds);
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
        public static string GeneratePin()
        {
            Random generator = new Random();
            String r = generator.Next(10000, 99999).ToString();
            // String r = generator.Next(0, 1000000).ToString("D5");
            return r;
        }
        public static string CalculateTimeDifference(DateTime startDateTime, DateTime endDateTime)
        {
            // DateTime dateTime = endDateTime - startDateTime;
            TimeSpan timeDifference = endDateTime - startDateTime;
            return $"{(int)timeDifference.TotalMinutes:00}:{timeDifference.Seconds:00}";
        }
        public void Dispose()
        {
        }
    }
}
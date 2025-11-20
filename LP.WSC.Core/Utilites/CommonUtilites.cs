using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.Integration;
using LP.WSC.Core.NotificationContract;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Mandrill;
using Newtonsoft.Json.Linq;
using SocialMediaProxy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LP.WSC.Core.Utilites
{
    public class CommonUtilites
    {
        private static string SMTP_USERNAME = string.Empty;
        private static string SMTP_PASSWORD = string.Empty;
        private static string SENDER_EMAIL = string.Empty;
        private static string WSC_SMTP_HOST = string.Empty;
        private static string WSC_SMTP_PORT = string.Empty;
        private static string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.4.1.41/LP.Virgin.NE.ExSystemAPI.UAT/";
        private static string Blacklisted = ConfigurationManager.AppSettings["Blacklisted"] ?? "osama@mailinator.com";
        private static string Suspicious = ConfigurationManager.AppSettings["Suspicious"] ?? "habash@mailinator.com";
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);

        private static int PASSWORD_MIN_LENGTH = Convert.ToInt32(ConfigurationManager.AppSettings["PASSWORD_MIN_LENGTH"]);
        private static int PASSWORD_MAX_LENGTH = Convert.ToInt32(ConfigurationManager.AppSettings["PASSWORD_MAX_LENGTH"]);
        private static int SuspensionDateAddDays = Convert.ToInt32(ConfigurationManager.AppSettings["SuspensionDate"] ?? "30");
        private static int IDRenewDateAddDays = Convert.ToInt32(ConfigurationManager.AppSettings["SuspensionDate"] ?? "90");
        private static bool AccountSuspendedFlag = Convert.ToBoolean(ConfigurationManager.AppSettings["AccountSuspendedFlag"]);

        private static int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        private static int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        private static int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);
        private static int _idStatusForPending = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["IdStatusForPending"] ?? "2");
        private static int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private static string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private static string DateFormat = System.Configuration.ConfigurationManager.AppSettings["DateFormat"] ?? "dd-MM-yyyy HH:mm:ss";
        private static bool SkipVerificationEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        private static bool Dislable_3ds = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["dislable_3ds"]);

        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public static string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public static string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        public static string UpdateCustomerPreferencesUrl = System.Configuration.ConfigurationManager.AppSettings["UpdateCustomerPreferencesUrl"];
        public static string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"];
        private static string NumPrefix = ConfigurationManager.AppSettings["NumPrefix"] ?? "0";

        private static string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        private static string NotificationProductCodeKey = ConfigurationManager.AppSettings["NotificationProductCodeKey"] ?? "ProductCode";
        private static string NotificationProductCode = ConfigurationManager.AppSettings["NotificationProductCode"] ?? "1";
        private static string NotificationBrandKey = ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private static string NotificationSystemKey = ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";
        private static int NumberOfRetries = Convert.ToInt16(ConfigurationManager.AppSettings["NumberOfRetries"]);
        private static bool IsKSA = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKSA"]);
        private static string _customerTagName = ConfigurationManager.AppSettings["CustomerTagName"];
        private static List<int> _MBBproductCodes = System.Configuration.ConfigurationManager.AppSettings["MBBProductCodes"].ToIntegerList();
        private static List<string> _eligibileTypesForCustomCreatonMeassage = System.Configuration.ConfigurationManager.AppSettings["EligibileTypesForCustomCreatonMeassage"].ToStringList();
        #region =============== Members ================

        // private string htmlpathEn = ConfigurationManager.AppSettings.Get(@"htmlpathEn");
        //   private string htmlpathAr = ConfigurationManager.AppSettings.Get(@"htmlpathAr");
        private string TamplatepathServer = ConfigurationManager.AppSettings.Get(@"NumberTamplatePathEmailPath");
        // private string TamplatepathLocal = ConfigurationManager.AppSettings.Get(@"TamplatepathLocal");
        // private string ImagePath = ConfigurationManager.AppSettings.Get(@"ImagesPath");
        // private string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        // private string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        // private string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        // private string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");
        // private string SENDER_EMAIL = ConfigurationManager.AppSettings.Get("EMAIL_SENDER_Address");
        private string SubjectArabic = ConfigurationManager.AppSettings.Get("EMAIL_SUBJECT_AR");
        private string SubjectEnglish = ConfigurationManager.AppSettings.Get("EMAIL_SUBJECT_EN");
        private static int ImageWidth = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageWidth"));
        private static int ImageHeight = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageHeight"));

        private static bool DislableMNPOTPValidation = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["DislableMNPOTPValidation"] ?? "false");

        //private string UPCOMING = DeliveryCommunicator.del CallDeliveryAPIs.DeliverBookingStatus.UPCOMING.ToString().ToLower();
        #endregion =============== Members ================


        public static string GeneratePin()
        {
            Random generator = new Random();
            String r = generator.Next(0, 1000000).ToString("D6");
            return r;
        }
        public static bool sendEmail(string mailBody, string Subject, string MailTo)//HTML EMAIL
        {
            MailMessage mail = new MailMessage();
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin X");
            MailAddressCollection mailto = new MailAddressCollection();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD)
            };
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.IsBodyHtml = true;
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                try
                {
                    if (isWhiteListedEmail(MailTo))
                        objSmtpClient.Send(mail);
                }
                catch { }
                //  MessageBox.Show("The Email is Send successfully.");
                return true;
            }
            catch (Exception)
            {
                LP.Core.Utilities.Logging.LPLogger.Information("Exception in sendEmail,Email=" + MailTo);
                return false;
            }
        }

        public static bool sendEmailText(string mailBody, string Subject, string MailTo)//Normal EMAIL
        {
            MailMessage mail = new MailMessage();
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin Mobile");
            MailAddressCollection mailto = new MailAddressCollection();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD)
            };
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.IsBodyHtml = false;
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                try
                {
                    if (isWhiteListedEmail(MailTo))
                        objSmtpClient.Send(mail);
                }
                catch { }
                //  MessageBox.Show("The Email is Send successfully.");
                return true;
            }
            catch (Exception)
            {
                LP.Core.Utilities.Logging.LPLogger.Information("Exception in sendEmailText,Email=" + MailTo);
                return false;
            }
        }


        public static bool CheckIsBlocked(int regId, BusinessProcess businessProcessID, out int blockDurationInMin)
        {
            using (WSCEntities db = new WSCEntities())
            {
                MonitoredProcessBlocking monitoredProcessBlocking = db.MonitoredProcessBlocking.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.MonitoredProcess.IsActive && p.MonitoredProcess.BusinessProcessID == (int)businessProcessID);
                if (monitoredProcessBlocking == null)
                {
                    blockDurationInMin = 0;
                    return false;
                }

                blockDurationInMin = monitoredProcessBlocking.ExpiryDate.Subtract(DateTime.Now).Minutes;
                blockDurationInMin = blockDurationInMin + 1;
                return true;
            }
        }

        public static bool ValidateTheSelectedPlanWithTheNumberVanity(string planIds, int regId)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                List<PlanServices.Service> availableServices = null;
                Booked_Numbers bookedNumber;
                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                    bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                else
                    bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));

                if (bookedNumber != null)

                {
                    using (PlanServices.PlanServices planServices = new PlanServices.PlanServices())
                    {
                        var resultCode = planServices.GetEnabledServices(Plan_Type.ToIntegerList(), bookedNumber.VanityLevelId.ToString(), out availableServices);
                        if (resultCode.ErrorCode == "000")
                        {

                            var planResult = planIds.ToIntegerList().Except(availableServices.Select(x => x.Id).ToList());
                            if (planResult.Count() == 0 || (planResult.Count() == 1 && planResult.Any(x => x.Equals(UpSellingBoosterIds))))
                            {
                                result = true;
                            }
                        }
                    }

                }

            }
            return result;
        }

        public static async Task SaveBlocked(int regId, BusinessProcess businessProcessID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    MonitoredProcessBlocking monitoredProcessBlockingCheck = await db.MonitoredProcessBlocking.OrderByDescending(p => p.ID).FirstOrDefaultAsync(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.MonitoredProcess.IsActive && p.MonitoredProcess.BusinessProcessID == (int)businessProcessID);
                    if (monitoredProcessBlockingCheck == null)
                    {
                        MonitoredProcess monitoredProcess = await db.MonitoredProcess.FirstOrDefaultAsync(p => p.BusinessProcessID == (int)businessProcessID && p.IsActive);
                        if (monitoredProcess != null)
                        {
                            bool isSequenceActions = monitoredProcess.CheckSequenceActions;
                            int MaxActionOccurrences = 0;
                            DateTime checkDateTime = DateTime.Now.AddMinutes(monitoredProcess.MonitorDurationMinutes * -1);
                            List<ScUsersAccessInfo> usersAccessInfo = null;
                            if (businessProcessID == BusinessProcess.Login)
                            {
                                usersAccessInfo = await db.ScUsersAccessInfo.OrderByDescending(p => p.ID).Where(p => p.ServiceName == businessProcessID.ToString() && p.DateTime.Value > checkDateTime
                                && p.RegID == regId && (p.CountableForBlocking.HasValue ? p.CountableForBlocking.Value : false)).ToListAsync();
                            }
                            else if (businessProcessID == BusinessProcess.SendResetPasswordEmail)
                            {
                                usersAccessInfo = await db.ScUsersAccessInfo.OrderByDescending(p => p.ID).Where(p => p.ServiceName == businessProcessID.ToString() && p.DateTime.Value > checkDateTime
                                && p.RegID == regId).ToListAsync();
                                // MaxActionOccurrences = usersAccessInfo.Count;
                            }
                            else if (businessProcessID == BusinessProcess.ValidateAndReservePromoCode)
                            {
                                usersAccessInfo = await db.ScUsersAccessInfo.OrderByDescending(p => p.ID).Where(p => p.ServiceName == businessProcessID.ToString() && p.DateTime.Value > checkDateTime
                                && p.RegID == regId).ToListAsync();
                            }
                            else if (businessProcessID == BusinessProcess.UpdateEmailRequest)
                            {
                                usersAccessInfo = await db.ScUsersAccessInfo.OrderByDescending(p => p.ID).Where(p => p.ServiceName == businessProcessID.ToString() && p.DateTime.Value > checkDateTime
                                && p.RegID == regId).ToListAsync();
                            }
                            else if (businessProcessID == BusinessProcess.SendVerificationCode)
                            {
                                usersAccessInfo = await db.ScUsersAccessInfo.OrderByDescending(p => p.ID).Where(p => p.ServiceName == businessProcessID.ToString() && p.DateTime.Value > checkDateTime
                                && p.RegID == regId).ToListAsync();
                            }
                            if (isSequenceActions)
                                MaxActionOccurrences = GetCountOfSequenceActions(usersAccessInfo, (int)monitoredProcess.MonitoringTypeID);
                            else
                                MaxActionOccurrences = usersAccessInfo.Count;

                            if (MaxActionOccurrences >= monitoredProcess.MaxActionOccurrences)
                            {
                                MonitoredProcessBlocking monitoredProcessBlocking = new MonitoredProcessBlocking
                                {
                                    CreationDate = DateTime.Now,
                                    ExpiryDate = DateTime.Now.AddMinutes(monitoredProcess.BlockDurationMinutes),
                                    MonitoredProcessID = monitoredProcess.ID,
                                    RegID = regId
                                };
                                db.MonitoredProcessBlocking.Add(monitoredProcessBlocking);
                                await db.SaveChangesAsync();
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    LP.Core.Utilities.Logging.LPLogger.Information("Exception in SaveBlocked");
                }
            }
        }

        private static int GetCountOfSequenceActions(List<ScUsersAccessInfo> usersAccessInfo, int monitoringType)
        {
            int numberOfSequenceActions = 0;
            if (monitoringType == (int)MonitoringType.FailedAndSuccess)
            {
                numberOfSequenceActions = usersAccessInfo.Count;
                return numberOfSequenceActions;
            }
            bool IsSuccess = false;
            if (monitoringType == (int)MonitoringType.Success)
                IsSuccess = true;
            else if (monitoringType == (int)MonitoringType.Failed)
                IsSuccess = false;
            foreach (ScUsersAccessInfo item in usersAccessInfo.OrderBy(p => p.DateTime))
            {
                if (item.IsSuccess == IsSuccess)
                {
                    numberOfSequenceActions = numberOfSequenceActions + 1;
                }
                else
                {
                    numberOfSequenceActions = 0;
                }
            }
            return numberOfSequenceActions;
        }

        public static bool isWhiteListedEmail(string toEmail)
        {
            bool isEmail = Regex.IsMatch(toEmail, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
            if (toEmail.ToLower().Contains("virginmobilemea.com") || toEmail.ToLower().Contains("startappz.com") || toEmail.ToLower().Contains("virginmobile.ae") || toEmail.ToLower().Contains("leading-point.com") || (isEmail && toEmail.ToLower().StartsWith("vm.") && toEmail.ToLower().Contains("sharklasers.com")))
                return true;
            using (var db = new WSCEntities())
            {
                var email = db.WhiteListEmails.FirstOrDefault(e => e.Email.ToLower() == toEmail);

                if (email != null)
                    return true;
            }

            return false;
        }

        public static string AddCountryCodeToMSISDN(string MSISDN)
        {
            if (!string.IsNullOrEmpty(MSISDN))
            {
                while (MSISDN.StartsWith("0"))
                    MSISDN = MSISDN.Remove(0, 1);
                if (!MSISDN.StartsWith(System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"]))
                {
                    MSISDN = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"] + MSISDN;
                }
            }
            return MSISDN;
        }

        #region ======== Send Confirmation Email =======

        public void SendConfirmationEmail(string MSISDN, bool IsSubscribed, string CardType, string CARDNO)
        {
            #region ============== declare variable =============

            string Name = String.Empty;
            string ID = String.Empty;
            string NumberBookingCode = String.Empty;
            string Date = string.Empty;
            string NMSISDN = String.Empty;
            string MailTo = String.Empty;
            string lang = String.Empty;
            string Subject = SubjectEnglish;
            string Price = String.Empty;
            int VanityId = 0;
            string expiryPeriod = "";

            #endregion ============== declare variable =============

            #region ======== Get data And fill in variable ======

            VanityLevels vanitylevels = null;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(n => n.BookedNumber == MSISDN && n.ReservationStatus == (int)ReservationType.commit);
                if (bookedNumbers == null) throw new Exception("there is no bookedNumbers with msisdn = +" + MSISDN);

                Name = bookedNumbers.Name;
                ID = bookedNumbers.IDNumber;
                NumberBookingCode = bookedNumbers.NumberBookingCode;
                Date = bookedNumbers.CommitReservationTime.HasValue ? bookedNumbers.CommitReservationTime.Value.ToString("dd.MM.yyyy") : string.Empty;
                Price = bookedNumbers.VanityLevels.Price.ToString();
                NMSISDN = MSISDN;
                MailTo = bookedNumbers.Email;
                lang = bookedNumbers.Language.ToLower();
                VanityId = (int)bookedNumbers.VanityLevelId;
                vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == bookedNumbers.VanityLevelId);
                expiryPeriod = Intervalfun(vanitylevels.CommitPeriod);

            }

            #endregion ======== Get data And fill in variable ======

            #region ================= Send Email ================

            #region Set Sender Email Info
            string mailBody = string.Empty;
            MailMessage mail = new MailMessage();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD)
            };
            #endregion

            #region replacement if English template
            string TamplatePath = TamplatepathServer;
            if (lang == "en")
            {
                Subject = SubjectEnglish;
                //switch (VanityId)
                switch (vanitylevels.VanityID)
                {
                    case (int)VanityLevel.Free:
                        if (IsSubscribed)
                        {
                            TamplatePath += "NumberBookingEnFree";
                        }
                        else
                        {
                            TamplatePath += "NumberBookingEnPayment";

                        }
                        break;


                }
            }
            else if (lang == "ar")
            {
                Subject = SubjectArabic;
                //switch (VanityId)
                switch (vanitylevels.VanityID)
                {

                    case (int)VanityLevel.Free:
                        if (IsSubscribed)
                        {
                            TamplatePath += "NumberBookingArFree";
                        }
                        else
                        {
                            TamplatePath += "NumberBookingArPayment";
                        }
                        break;


                }
            }

            #endregion replacement if English template

            #region Replacement if Arabic Template


            using (StreamReader reader = File.OpenText(TamplatePath + ".html"))// Path to your
            {                                                         // HTML file
                mail.IsBodyHtml = true;

                mailBody = reader.ReadToEnd();  // Load the content from your file...
            }
            #endregion Replacement if Arabic Template

            NMSISDN = NumPrefix + NMSISDN.Substring(3);
            string[] myArray = new string[NMSISDN.Length];
            for (int i = 0; i < NMSISDN.Length; i++)
            {
                myArray[i] = NMSISDN[i].ToString();
            }

            #region replace Numbers

            mailBody = mailBody.Replace("[FirstDigit]", myArray[0]).Replace("[SecondDigit]", myArray[1]).Replace("[ThirdDigit]", myArray[2]).Replace("[FourthDigit]", myArray[3]).
            Replace("[FivethDigit]", myArray[4]).
            Replace("[SixthDigit]", myArray[5]).
            Replace("[SeventhDigit]", myArray[6]).
            Replace("[EighthDigit]", myArray[7]).
            Replace("[NinthDigit]", myArray[8]).
            Replace("[TenthDigit]", myArray[9]).
            Replace("[BookingRef]", NumberBookingCode).
            Replace("[Date]", Date).
            Replace("[CardType]", CardType).
            Replace("[CARDNO]", CARDNO).
            Replace("[BookingFee]", Price);

            #endregion replace Numbers


            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(mailBody, null, "text/html");
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin X");
            MailAddressCollection mailto = new MailAddressCollection();
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                try
                {
                    if (isWhiteListedEmail(MailTo))
                        objSmtpClient.Send(mail);
                }
                catch { }
            }
            catch (Exception ex)
            {
                LPLogger.Information("6-Email To: " + mailto + Environment.NewLine + ex);
            }

            #endregion ================= Send Email ================
        }

        #endregion ======== Send Confirmation Email =======

        #region ========= Resend Booking Codes Email ============

        public void ResendBookingCodesEmail(string MSISDN)
        {
            #region ============== declare variable =============

            string Name = String.Empty;
            string ID = String.Empty;
            string NumberBookingCode = String.Empty;
            string NMSISDN = String.Empty;
            string MailTo = String.Empty;
            string lang = String.Empty;
            string Subject = SubjectEnglish;
            string ExpiryPeriod = string.Empty;




            #endregion ============== declare variable =============

            #region ======== Get data And fill in variable ======


            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(n => n.BookedNumber == MSISDN && n.ReservationStatus == (int)ReservationType.commit);
                if (bookedNumbers == null) throw new Exception("there is no bookedNumbers with msisdn = +" + MSISDN);
                Name = bookedNumbers.Name;
                ID = bookedNumbers.IDNumber;
                NumberBookingCode = bookedNumbers.NumberBookingCode;
                NMSISDN = MSISDN;
                MailTo = bookedNumbers.Email;
                lang = bookedNumbers.Language.ToLower();
                var expiryDays = Math.Round(bookedNumbers.BookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays);
                ExpiryPeriod = expiryDays < 0 ? "0" : expiryDays.ToString();
            }

            #endregion ======== Get data And fill in variable ======

            #region ================= Send Email ================

            #region Set Sender Email Info
            string mailBody = string.Empty;
            MailMessage mail = new MailMessage();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD)
            };
            #endregion

            #region replacement if English template
            string TamplatePath = TamplatepathServer;
            if (lang.ToLower() == "ar")
            {
                Subject = SubjectEnglish;
                TamplatePath += "ArResendBookingCodes";
            }
            else
            {
                Subject = SubjectArabic;
                TamplatePath += "EnResendBookingCodes";
            }

            #endregion replacement if English template

            #region Replacement if Arabic Template


            using (StreamReader reader = File.OpenText(TamplatePath + ".html"))// Path to your
            {                                                         // HTML file
                mail.IsBodyHtml = true;

                mailBody = reader.ReadToEnd();  // Load the content from your file...
            }
            #endregion Replacement if Arabic Template

            NMSISDN = NumPrefix + NMSISDN.Substring(3);


            #region replace Numbers

            mailBody = mailBody
                .Replace("[Name]", Name)
                .Replace("[VMNumber]", NMSISDN)
                .Replace("[ActivationCode]", NumberBookingCode)
                .Replace("[Days]", ExpiryPeriod);

            #endregion replace Numbers


            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(mailBody, null, "text/html");
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin Mobile");
            MailAddressCollection mailto = new MailAddressCollection();
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                try
                {
                    if (isWhiteListedEmail(MailTo))
                        objSmtpClient.Send(mail);
                }
                catch { }
            }
            catch (Exception ex)
            {
                LPLogger.Information("6-Email To: " + mailto + Environment.NewLine + ex);
            }

            #endregion ================= Send Email ================
        }

        #endregion ========= Resend Booking Codes Email ============

        #region ==============Interval Function ================
        public static string Intervalfun(string resarvationPeriod)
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
            string ExpiryPeriod = (MonthS > 0 ? ((MonthS * 30) + DayS) : DayS).ToString();

            return ExpiryPeriod;
        }

        #endregion

        public static string ArabicConverter(string Digits)
        {
            if (!string.IsNullOrEmpty(Digits))
            {
                if (!Regex.IsMatch(Digits, "^[a-zA-Z0-9]*$"))
                {
                    string EnglishNumbers = "";

                    for (int i = 0; i < Digits.Length; i++)
                    {
                        if (Char.IsDigit(Digits[i]))
                        {
                            EnglishNumbers += char.GetNumericValue(Digits, i);
                        }
                        else
                        {
                            EnglishNumbers += Digits[i].ToString();
                        }
                    }
                    return EnglishNumbers;


                }
                else
                    return Digits;
            }
            else
            {
                return Digits;
            }

        }


        public static bool ValidPassword(string password)
        {
            string hasUpperCase = @"[A-Z]";
            string hasNumbers = @"[\d]";
            bool result = false;
            if ((password.Length >= PASSWORD_MIN_LENGTH || PASSWORD_MIN_LENGTH == -1) && (password.Length <= PASSWORD_MAX_LENGTH || PASSWORD_MAX_LENGTH == -1))
            {
                if (Convert.ToInt32(new Regex(hasUpperCase).IsMatch(password))
                    + Convert.ToInt32(new Regex(hasNumbers).IsMatch(password)) >= 2)
                {
                    result = true;
                }
            }
            return result;
        }


        public static int GetFlowStatus(int RegId, out ReadCustomerResponse Response, bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int status = (int)FlowStatus.StatusNotSet;
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId);
                DeliveryRequest delivery = null;
                bool IsCustomerBlacklisted = false;
                bool isSocialLogin = false;
                Response = null; //
                string flagName = FlowStatusFlags.IsCreditCardSkipped.ToString().ToLower();
                bool isCreditCardSkipped = db.CustomerFlowStatusFlags.Any(x => x.RegId == RegId && x.FlagCode.Equals(flagName, StringComparison.OrdinalIgnoreCase) && x.Value == true);
                //bool enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value);

                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    CRMWrapper CRMIntegration = new CRMWrapper();
                    Response = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID });
                    //--------------------------------------------------------------------
                    //string message = string.Empty;
                    //CheckBlackList checkBlackList = new CheckBlackList();
                    //bool result = checkBlackList.BlackListChecking(user.CustomerID, out message);
                    //if (result)
                    //{
                    //    if (Response.Data?.verificationstatus?.ToLower() == Utilites.CommonUtilites.VerificationStatus.Blacklisted.ToString().ToLower())
                    //    {
                    //        IsCustomerBlacklisted = true;
                    //    }

                    //}
                    delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                }
                #region CheckDeliveryInfo
                bool IsTripEnded = false;

                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        delivery = null;
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                    {
                        try
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                        }
                        catch (Exception ex)
                        {
                            delivery = null;
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                        }
                    }
                }
                #endregion

                string StrRegId = RegId.ToString();

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && ((p.ReservationStatus == (int)ReservationType.commit && p.BookingExpiryDate > DateTime.Now) || (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1) || p.ReservationStatus == (int)ReservationType.commitToChangeNumber || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (number == null)
                    number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.BookingExpiryDate > DateTime.Now);

                if (number == null)
                {
                    status = (int)FlowStatus.NoNumberSelected;
                    return status;
                }
                else if (!db.UserSelectedPlan.Any(p => p.RegId == RegId) && !db.UserSelectedBundle.Any(p => p.RegId == StrRegId))
                {
                    status = (int)FlowStatus.NoPlanSelected;
                    return status;
                }
                else if (((!user.IsEmailVerified && !isSocialLogin && !SkipVerificationEmail && string.IsNullOrEmpty(user.Password))))
                {
                    status = (int)FlowStatus.EmailNotVerified;
                    return status;
                }
                else if (string.IsNullOrEmpty(user.Password) && !isSocialLogin)
                {
                    status = (int)FlowStatus.PasswordNotSet;
                    return status;
                }
                //else if ((!db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) || number.ReservationStatus != (int)ReservationType.commit) && !isCreditCardSkipped)
                //{
                //    if (db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) && number.ReservationStatus == (int)ReservationType.initial)
                //    {
                //        //if (commitReservation(number) && !isLogin)
                //        //    status = GetFlowStatus(RegId, out Response);
                //        //else if (enableuploaddocument)
                //        //    status = (int)FlowStatus.IDDetailsNotUploaded;
                //        //else
                //        //    status = (int)FlowStatus.SIMNotDelivered;
                //        //return status;
                //    }
                //    else
                //    {
                //        status = (int)FlowStatus.NoCCRegistered;
                //        return status;
                //    }
                //}
                //------------------------------------------------------------------------------------------------------------------------------------------------------
                //else if ((Response == null || Response.Data == null || string.IsNullOrEmpty(Response.Data.idnumber) && enableuploaddocument))
                //{
                //    status = (int)FlowStatus.IDDetailsNotUploaded;
                //    return status;
                //}

                //else if (GetSubscribtionStatus(number.BookedNumber) == NobillCommunicator.VMNobillAPIs.status.activeCold && AccountSuspendedFlag)
                //{
                //    status = (int)FlowStatus.AccountSuspended;
                //    return status;
                //}
                //else if (IsCustomerBlacklisted || user.Email == Blacklisted || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "fraud"))
                //{
                //    status = (int)FlowStatus.CustomerBlacklisted;
                //    return status;
                //}
                //// check Verification Suspicious
                //else if (user.Email == Suspicious || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "suspicious"))
                //{
                //    status = (int)FlowStatus.VerificationSuspicious;
                //    return status;
                //}

                // No delivery Request
                else if ((delivery == null) || IsTripEnded)
                {
                    //isIDVerified = true 
                    //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                    //  Registration reg = db.Registration.FirstOrDefault(p => p.ID == RegId);

                    //if (CallCAS.IsIdVerification(reg.CustomerID).Isverified)
                    //{
                    //no active sim 
                    if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                    {
                        //if ((CallCAS.IsIdVerification(reg.CustomerID).CustomerStatus == 0 && IsEnableVideoVerification()))
                        //{
                        //    status = (int)FlowStatus.IDVerified;
                        //}
                        //else
                        //{
                        status = (int)FlowStatus.SIMNotDelivered;
                        //}
                        return status;
                    }
                    else if (number.ReservationStatus == (int)ReservationType.Termination)
                    {
                        status = (int)FlowStatus.SIMTerminated;
                        return status;
                    }
                    else if (number.ReservationStatus != (int)ReservationType.Termination)
                    {
                        status = (int)FlowStatus.SIMActivated;
                        return status;
                    }
                    //}
                    //else
                    //{
                    //    status = (int)FlowStatus.SIMNotDelivered;
                    //    return status;
                    //}
                }
                //is delivery in progress
                else
                {
                    //delivery not in progress
                    if (IsTripEnded && delivery == null)
                    {
                        status = (int)FlowStatus.SIMNotDelivered;
                        return status;
                    }
                    //delivery in progress
                    else
                    {
                        // is driver not arrived
                        if (!IsTripEnded && delivery != null)
                        {
                            status = (int)FlowStatus.DeliveryInProgress;
                            return status;
                        }
                        // driver arrived
                        else
                        {
                            // sim not activated
                            if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                            {
                                status = (int)FlowStatus.DeliveryArrived;
                                return status;
                            }
                            // sim activated
                            else
                            {
                                //is sim Terminated
                                if (number.ReservationStatus == (int)ReservationType.Termination)
                                {
                                    status = (int)FlowStatus.SIMTerminated;
                                    return status;
                                }
                                //is sim not Terminated
                                else if (number.ReservationStatus != (int)ReservationType.Termination)
                                {
                                    status = (int)FlowStatus.SIMActivated;
                                    return status;
                                }
                            }
                        }
                    }

                }
                return status;
            }
        }

        public static int GetFamilyFlowStatus(int RegId, out ReadCustomerResponse Response, bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int status = (int)FlowStatus.StatusNotSet;
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId);
                DeliveryRequest delivery = null;
                bool IsCustomerBlacklisted = false;
                bool isSocialLogin = false;
                Response = null; //
                string flagName = FlowStatusFlags.IsCreditCardSkipped.ToString().ToLower();
                bool isCreditCardSkipped = db.CustomerFlowStatusFlags.Any(x => x.RegId == RegId && x.FlagCode.Equals(flagName, StringComparison.OrdinalIgnoreCase) && x.Value == true);
                //bool enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value);

                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    CRMWrapper CRMIntegration = new CRMWrapper();
                    Response = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID });
                    //--------------------------------------------------------------------
                    //string message = string.Empty;
                    //CheckBlackList checkBlackList = new CheckBlackList();
                    //bool result = checkBlackList.BlackListChecking(user.CustomerID, out message);
                    //if (result)
                    //{
                    //    if (Response.Data?.verificationstatus?.ToLower() == Utilites.CommonUtilites.VerificationStatus.Blacklisted.ToString().ToLower())
                    //    {
                    //        IsCustomerBlacklisted = true;
                    //    }

                    //}
                    delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                }
                #region CheckDeliveryInfo
                bool IsTripEnded = false;

                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        delivery = null;
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                    {
                        try
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                        }
                        catch (Exception ex)
                        {
                            delivery = null;
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                        }
                    }
                }
                #endregion

                string StrRegId = RegId.ToString();

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && ((p.ReservationStatus == (int)ReservationType.commit && p.BookingExpiryDate > DateTime.Now) || (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1)));
                if (number == null)
                    number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.BookingExpiryDate > DateTime.Now);

                //if (number == null)
                //{
                //    status = (int)FlowStatus.NoNumberSelected;
                //    return status;
                //}
                //else if (!db.UserSelectedPlan.Any(p => p.RegId == RegId) && !db.UserSelectedBundle.Any(p => p.RegId == StrRegId))
                //{
                //    status = (int)FlowStatus.NoPlanSelected;
                //    return status;
                //}
                //else if (((!user.IsEmailVerified && !isSocialLogin && !SkipVerificationEmail && string.IsNullOrEmpty(user.Password))))
                //{
                //    status = (int)FlowStatus.EmailNotVerified;
                //    return status;
                //}
                //else if (string.IsNullOrEmpty(user.Password) && !isSocialLogin)
                //{
                //    status = (int)FlowStatus.PasswordNotSet;
                //    return status;
                //}
                //else if ((!db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) || number.ReservationStatus != (int)ReservationType.commit) && !isCreditCardSkipped)
                //{
                //    if (db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) && number.ReservationStatus == (int)ReservationType.initial)
                //    {
                //        //if (commitReservation(number) && !isLogin)
                //        //    status = GetFlowStatus(RegId, out Response);
                //        //else if (enableuploaddocument)
                //        //    status = (int)FlowStatus.IDDetailsNotUploaded;
                //        //else
                //        //    status = (int)FlowStatus.SIMNotDelivered;
                //        //return status;
                //    }
                //    else
                //    {
                //        status = (int)FlowStatus.NoCCRegistered;
                //        return status;
                //    }
                //}
                //------------------------------------------------------------------------------------------------------------------------------------------------------
                //else if ((Response == null || Response.Data == null || string.IsNullOrEmpty(Response.Data.idnumber) && enableuploaddocument))
                //{
                //    status = (int)FlowStatus.IDDetailsNotUploaded;
                //    return status;
                //}

                //else if (GetSubscribtionStatus(number.BookedNumber) == NobillCommunicator.VMNobillAPIs.status.activeCold && AccountSuspendedFlag)
                //{
                //    status = (int)FlowStatus.AccountSuspended;
                //    return status;
                //}
                //else if (IsCustomerBlacklisted || user.Email == Blacklisted || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "fraud"))
                //{
                //    status = (int)FlowStatus.CustomerBlacklisted;
                //    return status;
                //}
                //// check Verification Suspicious
                //else if (user.Email == Suspicious || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "suspicious"))
                //{
                //    status = (int)FlowStatus.VerificationSuspicious;
                //    return status;
                //}

                // No delivery Request
                //else if ((delivery == null) || IsTripEnded)
                //{
                //    //isIDVerified = true 
                //    //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                //    //  Registration reg = db.Registration.FirstOrDefault(p => p.ID == RegId);

                //    //if (CallCAS.IsIdVerification(reg.CustomerID).Isverified)
                //    //{
                //    //no active sim 
                //    if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                //    {
                //        //if ((CallCAS.IsIdVerification(reg.CustomerID).CustomerStatus == 0 && IsEnableVideoVerification()))
                //        //{
                //        //    status = (int)FlowStatus.IDVerified;
                //        //}
                //        //else
                //        //{
                //        status = (int)FlowStatus.SIMNotDelivered;
                //        //}
                //        return status;
                //    }
                //    else if (number.ReservationStatus == (int)ReservationType.Termination)
                //    {
                //        status = (int)FlowStatus.SIMTerminated;
                //        return status;
                //    }
                //    else if (number.ReservationStatus != (int)ReservationType.Termination)
                //    {
                //        status = (int)FlowStatus.SIMActivated;
                //        return status;
                //    }
                //    //}
                //    //else
                //    //{
                //    //    status = (int)FlowStatus.SIMNotDelivered;
                //    //    return status;
                //    //}
                //}
                ////is delivery in progress
                //else
                //{
                //    //delivery not in progress
                //    if (IsTripEnded && delivery == null)
                //    {
                //        status = (int)FlowStatus.SIMNotDelivered;
                //        return status;
                //    }
                //    //delivery in progress
                //    else
                //    {
                //        // is driver not arrived
                //        if (!IsTripEnded && delivery != null)
                //        {
                //            status = (int)FlowStatus.DeliveryInProgress;
                //            return status;
                //        }
                //        // driver arrived
                //        else
                //        {
                //            // sim not activated
                //            if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                //            {
                //                status = (int)FlowStatus.DeliveryArrived;
                //                return status;
                //            }
                //            // sim activated
                //            else
                //            {
                //                //is sim Terminated
                //                if (number.ReservationStatus == (int)ReservationType.Termination)
                //                {
                //                    status = (int)FlowStatus.SIMTerminated;
                //                    return status;
                //                }
                //                //is sim not Terminated
                //                else if (number.ReservationStatus != (int)ReservationType.Termination)
                //                {
                //                    status = (int)FlowStatus.SIMActivated;
                //                    return status;
                //                }
                //            }
                //        }
                //    }

                //}
                return status;
            }
        }


        private class Code
        {
            public int ProductCode { get; set; }
        }
        public static Dictionary<string, bool> GetFlowStatusFlags(int RegId, /*out ReadCustomerResponse Response,*/ bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                Dictionary<string, bool> flowStatusFlags = new Dictionary<string, bool>();
                List<DataAccess.FlowStatusFlags> flowStatusFlagsList = db.FlowStatusFlags.Where(x => x.IsVisible == true).ToList();
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId && p.IsActive);
                //List<DeliveryRequest> deliveries = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).Where(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID)).ToList();
                DeliveryRequest delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                //CRMWrapper CRMIntegration = new CRMWrapper();
                //subscribtionStatus = new status();
                POPlanServices.POPlanServices POPlanServices = new POPlanServices.POPlanServices();

                var POFamilyProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                var PostoaidFamilyProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyPostpaidAttribute"]);
                var Family5GFamilyProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyFiveGAttribute"]);


                var PORegularProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);
                var POPostpaidRegularProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["PostpaidAttribute"] ?? null);
                var PO5GRegularProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FiveGProductCodes"] ?? null);
                List<Code> regularCodes = new List<Code>();
                regularCodes.AddRange(PORegularProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());
                regularCodes.AddRange(POPostpaidRegularProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());
                regularCodes.AddRange(PO5GRegularProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());

                List<Code> familyCodes = new List<Code>();
                regularCodes.AddRange(POFamilyProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());
                regularCodes.AddRange(PostoaidFamilyProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());
                regularCodes.AddRange(Family5GFamilyProdact.Select(x => x.ProductCode).Select(x => new Code() { ProductCode = x }).ToList());

                var POiotProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"]*/);
                //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                #region CheckDeliveryInfo
                //bool enableuploaddocument = false;
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                bool isSocialLogin = false;
                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    Parallel.Invoke(() =>
                    {
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                delivery = null;
                            if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                            {
                                try
                                {
                                    IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                                    tripInfo = Client.GetTripInformation(delivery.CareemBookingID, RegId);
                                }
                                catch (Exception ex)
                                {
                                    delivery = null;
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                            }
                        }
                    }
                    //, () => { readCustomerResponse = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID }); }
                    //, () => { enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value); }
                    );
                }
                //Response = readCustomerResponse;
                #endregion
                List<Booked_Numbers> number = user.Booked_Numbers.ToList();
                List<Access> Accesses = db.Access.Include(p => p.Booked_Numbers).Where(p => p.RegID == user.ID && p.AccessTypeID == 1).ToList();
                foreach (var item in flowStatusFlagsList)
                {
                    try
                    {
                        switch (item.ID)
                        {
                            case (int)FlowStatusFlags.NumberSelected:
                                //// check on expiryDate
                                if (number.Any(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate >= DateTime.Now) || number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingExpiryDate >= DateTime.Now) || number.Any(x => x.ReservationStatus == (int)ReservationType.InitialToChangeNumber && x.BookingExpiryDate >= DateTime.Now) || number.Any(x => x.ReservationStatus == (int)ReservationType.commitToChangeNumber && x.BookingExpiryDate >= DateTime.Now))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsCustomerAssisted:
                                //    if (user?.ChannelID == "DST" || (!db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) && user.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)))
                                //        flowStatusFlags.Add(item.FlagsName, true);
                                //    else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.PlanSelected:

                                if (db.UserSelectedPlan.Any(p => p.RegId == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsProductSelected:

                                if (db.Registration.Any(p => p.ID == RegId && !string.IsNullOrEmpty(p.ProductCode)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.EmailVerified:

                                if (user.IsEmailVerified || isSocialLogin)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.CreditCardRegistered:

                                if (db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IDDetailsUploaded:

                                //if (!string.IsNullOrEmpty(Response?.Data?.idnumber) && enableuploaddocument)
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //if (user.Booked_Numbers.Any(p => p.ReservationStatus == 3 && p.BookingStatus == 1))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.SIMDelivered:

                                if (IsTripEnded && delivery != null)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsDeliveryRequested:
                                if (tripInfo != null && tripInfo.status != null)
                                {
                                    if ((tripInfo.status.ToUpper() == "UPCOMING") && !(number.Any(x => x.BookingStatus == 1)))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.DeliveryInProgress:

                                if (!IsTripEnded && delivery != null && !(number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.FamilyDeliveryInProgress:

                                if (!IsTripEnded && delivery != null && (number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.FamilyDeliveryRequested:
                                if (tripInfo != null && tripInfo.status != null)
                                {
                                    if ((tripInfo.status.ToUpper() == "UPCOMING") && (number.Any(x => x.BookingStatus == 1)))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }

                                break;
                            case (int)FlowStatusFlags.DeliveryArrived:

                                if ((IsTripEnded && delivery != null) && !(number.Any(x => x.ReservationStatus == (int)ReservationType.commit) && number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.HasSocialPlan:
                                //string bookedNumber = number.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber ?? string.Empty;
                                //string userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == RegId)?.SubscriptionTypeIDs ?? string.Empty;
                                POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                                ////if (!string.IsNullOrEmpty(bookedNumber))
                                ////{
                                ////    using (POPlanServices.POPlanServices planServices = new POPlanServices.POPlanServices())
                                ////    {

                                ////        CustomerSubscriptionInfo customerService = new CustomerSubscriptionInfo();
                                ////        customerService = planServices.GetCustomerSubscriptionInfo(bookedNumber, out resultCode);
                                ////        if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && customerService?.CustomerServices != null && customerService.CustomerServices.Any(x => x.IsSocial))
                                ////            flowStatusFlags.Add(item.FlagsName, true);
                                ////        else
                                ////            flowStatusFlags.Add(item.FlagsName, false);
                                ////    }
                                ////}
                                ////else 
                                //if (!string.IsNullOrEmpty(userSelectedPlan))
                                //{
                                //    List<POPlanServices.Service> Service = POPlanServices.GetServices(new ServiceRequest { ServiceIds = userSelectedPlan.ToIntegerList(), ProductCode = POPlanServices.GetProductCode(RegId) }, out resultCode);
                                //    if (Service.Any(x => x.ServiceType == Core.POPlanServices.eServiceType.DATA_SOCIAL))
                                //    {
                                //        flowStatusFlags.Add(item.FlagsName, true);
                                //    }
                                //}
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsLoggedIn:
                                if (RegId > 0)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsLoggedInViaEmail:
                                if (RegId > 0 && !string.IsNullOrEmpty(user.Email))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsMnp:
                                //if (number.Any(x => x.ReservationStatus == (int)ReservationType.MNPInitial))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsVip:
                                //if (number.Any(x => x.VanityLevelId > (int)VanityLevelId.Bronze && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.initial)))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SIMActivated:
                                if (number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SIMTerminated:
                                //if (number.Any(x => x.ReservationStatus == (int)ReservationType.Termination) && number.Any(x => x.ReservationStatus != (int)ReservationType.commit && x.BookingStatus == 1))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.VerificationSuspicious:

                                //if (user.Email == Suspicious || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "suspicious"))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.PasswordSet:

                                if (string.IsNullOrEmpty(user.Password) && !isSocialLogin)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.AccountSuspended:

                                //  status status = GetSubscribtionStatus(number.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber ?? string.Empty);
                                //subscribtionStatus = status;
                                //if (status == NobillCommunicator.VMNobillAPIs.status.activeCold && AccountSuspendedFlag)
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IDVerified:

                                //if (!(number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)))
                                //    if ((CallCAS.IsIdVerification(user.CustomerID)?.CustomerStatus == 0 && IsEnableVideoVerification()))
                                //        flowStatusFlags.Add(item.FlagsName, true);
                                //    else
                                //        flowStatusFlags.Add(item.FlagsName, false);
                                //else
                                flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.CustomerBlacklisted:
                                //if (Response?.Data?.verificationstatus == VerificationStatus.Blacklisted.ToString())
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.IsPlanPaid:
                                if (db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) || Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(user?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsCreditCardSkipped:
                                //string flagCode = FlowStatusFlags.IsCreditCardSkipped.ToString();
                                //if (db.CustomerFlowStatusFlags.Count() > 0 && db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == flagCode))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.FamilyPaymentCompleted:
                                List<ServicePayment> payments = db.ServicePayment.Where(p => p.RegId == RegId && p.ServiceId == (int)Services.FamilyPayment).OrderByDescending(p => p.CreationDate).ToList();

                                foreach (ServicePayment payment in payments)
                                {
                                    if (payment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed)
                                    {
                                        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus != 1 && p.ServicePaymentId == payment.ID) || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus != 1 && p.Booked_Numbers.ServicePaymentId == payment.ID)))
                                        {
                                            if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (regularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)) || POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                                 || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (regularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)) || POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)))))
                                                 && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                                            {
                                                flowStatusFlags.Add(item.FlagsName, true);
                                                break;
                                            }
                                            else
                                                flowStatusFlags.Add(item.FlagsName, false);
                                            break;

                                        }
                                        else
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        break;
                                    }
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    break;
                                }

                                //flowStatusFlags.Add(item.FlagsName, false);
                                break;
                                if (!flowStatusFlags.ContainsKey(item.FlagsName))
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);

                                }
                                break;
                            case (int)FlowStatusFlags.IoTPaymentCompleted:
                                Booked_Numbers IoTnumber = number.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && POiotProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)));
                                ServicePayment IoTpayment = db.ServicePayment.Where(p => p.RegId == RegId && p.ServiceId == (int)Services.FamilyPayment).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                                if (IoTnumber != null && IoTpayment != null)
                                {
                                    //if (!(db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit && p.ServicePaymentId == IoTpayment.ID)))
                                    //    flowStatusFlags.Add(item.FlagsName, true);
                                    //else
                                    //    flowStatusFlags.Add(item.FlagsName, false);
                                    if (IoTpayment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed)
                                    {
                                        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (POiotProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                                && (number.Count(p => p.BookingStatus == 1) >= 1)))
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        else
                                            flowStatusFlags.Add(item.FlagsName, false);

                                    }
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.HasCompletedFamilyActivation:
                                if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (PORegularProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)) || POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                    || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (PORegularProdact.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)) || POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)))))
                                    && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                                    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.HasCompletedIoTActivation:
                                if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (POiotProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                    && (number.Count(p => p.BookingStatus == 1) >= 1)))
                                    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;

                            case (int)FlowStatusFlags.HasPendingFamilyReservation:
                                if (number.Any(p => p.ReservationStatus == (int)ReservationType.initial && p.BookingExpiryDate > DateTime.Now && POiotProdact.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))) || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.initial && p.Booked_Numbers.BookingExpiryDate > DateTime.Now))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            default:
                                if (db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.HasPendingMNPApproval:
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.BookingExpiryDate >= DateTime.Now && x.IsMNP == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.OCRSubmitted:
                                var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.OCR);
                                if (identity != null)
                                {
                                    if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.FrontPageDocument))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                else
                                {
                                    if (db.UserIdentity.Any(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.PACI))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }

                                break;
                            case (int)FlowStatusFlags.SignatureSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.AddressSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        flowStatusFlags.Add(item.FlagsName, false);
                        LP.WSC.Core.Logs.Logs.IntegrationError("GetFlowStatusFlags", "regID:" + RegId, ex);
                    }
                }
                return flowStatusFlags;
            }
        }

        public static Dictionary<string, bool> GetFlowStatusFlagsForV3(int RegId, /*out ReadCustomerResponse Response,*/ bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest delivery = new DeliveryRequest();
                //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                Dictionary<string, bool> flowStatusFlags = new Dictionary<string, bool>();
                List<DataAccess.FlowStatusFlags> flowStatusFlagsList = db.FlowStatusFlags.Where(x => x.IsVisible == true).ToList();
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId && p.IsActive);
                List<CustomerFlowStatusFlags> CustomerFlowStatusFlagsList = db.CustomerFlowStatusFlags.Where(x => x.RegId == RegId).ToList();
                //List<DeliveryRequest> deliveries = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).Where(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID)).ToList();
                delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                //CRMWrapper CRMIntegration = new CRMWrapper();
                //subscribtionStatus = new status();
                POPlanServices.POPlanServices POPlanServices = new POPlanServices.POPlanServices();
                //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                #region CheckDeliveryInfo
                //bool enableuploaddocument = false;
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                bool isSocialLogin = false;
                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    Parallel.Invoke(() =>
                    {
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                delivery = null;
                            if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                            {
                                try
                                {
                                    IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                                    tripInfo = Client.GetTripInformation(delivery.CareemBookingID, RegId);
                                }
                                catch (Exception ex)
                                {
                                    delivery = null;
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                            }
                        }
                    }
                    //, () => { readCustomerResponse = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID }); }
                    //, () => { enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value); }
                    );
                }
                //Response = readCustomerResponse;
                #endregion
                List<Booked_Numbers> number = db.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                List<Access> Accesses = db.Access.Include(p => p.Booked_Numbers).Where(p => p.RegID == user.ID && p.AccessTypeID == 1).ToList();
                bool SimActivated = false;
                if (number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 1 && p.AccessTypeID == 1))
                {
                    SimActivated = true;
                }
                foreach (var item in flowStatusFlagsList)
                {
                    try
                    {
                        switch (item.ID)
                        {
                            case (int)FlowStatusFlags.NumberSelected:
                                //// check on expiryDate
                                if (number.Any(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate >= DateTime.Now) || number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingExpiryDate >= DateTime.Now))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsCustomerAssisted:
                                //    if (user?.ChannelID == "DST" || (!db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) && user.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)))
                                //        flowStatusFlags.Add(item.FlagsName, true);
                                //    else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.PlanSelected:

                                if (db.UserSelectedPlan.Any(p => p.RegId == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsProductSelected:

                                if (db.Registration.Any(p => p.ID == RegId && !string.IsNullOrEmpty(p.ProductCode)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.EmailVerified:

                                if (user.IsEmailVerified || isSocialLogin)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.CreditCardRegistered:

                                if (db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IDDetailsUploaded:

                                //if (!string.IsNullOrEmpty(Response?.Data?.idnumber) && enableuploaddocument)
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //if (user.Booked_Numbers.Any(p => p.ReservationStatus == 3 && p.BookingStatus == 1))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.SIMDelivered:

                                if (IsTripEnded && delivery != null)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsDeliveryRequested:
                                if (tripInfo != null && tripInfo.status != null)
                                {
                                    if ((tripInfo.status.ToUpper() == "UPCOMING") && !(number.Any(x => x.BookingStatus == 1)))

                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.DeliveryInProgress:

                                if (!IsTripEnded && delivery != null && !(number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.DeliveryArrived:

                                if ((IsTripEnded && delivery != null) && !(number.Any(x => x.ReservationStatus == (int)ReservationType.commit) && number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.HasSocialPlan:

                                POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();

                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsLoggedIn:
                                if (RegId > 0)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsLoggedInViaEmail:
                                if (RegId > 0 && !string.IsNullOrEmpty(user.Email))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsMnp:
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate >= DateTime.Now || x.ReservationStatus == (int)ReservationType.commit) && x.IsMNP == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsVip:
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SIMActivated:
                                if (number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 1 && p.AccessTypeID == 1))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SIMTerminated:
                                //if (number.Any(x => x.ReservationStatus == (int)ReservationType.Termination) && number.Any(x => x.ReservationStatus != (int)ReservationType.commit && x.BookingStatus == 1))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.VerificationSuspicious:

                                //if (user.Email == Suspicious || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "suspicious"))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.PasswordSet:

                                if (string.IsNullOrEmpty(user.Password) && !isSocialLogin)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.AccountSuspended:

                                //  status status = GetSubscribtionStatus(number.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber ?? string.Empty);
                                //subscribtionStatus = status;
                                //if (status == NobillCommunicator.VMNobillAPIs.status.activeCold && AccountSuspendedFlag)
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IDVerified:

                                //if (!(number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)))
                                //    if ((CallCAS.IsIdVerification(user.CustomerID)?.CustomerStatus == 0 && IsEnableVideoVerification()))
                                //        flowStatusFlags.Add(item.FlagsName, true);
                                //    else
                                //        flowStatusFlags.Add(item.FlagsName, false);
                                //else
                                flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.CustomerBlacklisted:
                                //if (Response?.Data?.verificationstatus == VerificationStatus.Blacklisted.ToString())
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.IsPlanPaid:
                                if (db.UserSelectedPlan.Any(x => x.RegId == RegId && x.ServicePaymentId != null)/*db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive)*/ || Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(user?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsCreditCardSkipped:
                                //string flagCode = FlowStatusFlags.IsCreditCardSkipped.ToString();
                                //if (db.CustomerFlowStatusFlags.Count() > 0 && db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == flagCode))
                                //    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            //case (int)FlowStatusFlags.FamilyPaymentCompleted:
                            //    //List<ServicePayment> payments = db.ServicePayment.Where(p => p.RegId == RegId && p.ServiceId == (int)Services.FamilyPayment).OrderByDescending(p => p.CreationDate).ToList();
                            //    //foreach (ServicePayment payment in payments)
                            //    //{
                            //    //    if (payment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed)
                            //    //    {
                            //    //        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus != 1 && p.ServicePaymentId == payment.ID) || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus != 1 && p.Booked_Numbers.ServicePaymentId == payment.ID)))
                            //    //        {
                            //    //            if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (p.ProductCode == "1" || p.ProductCode == "2"))
                            //    //                 || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (p.Booked_Numbers.ProductCode == "1" || p.Booked_Numbers.ProductCode == "2")))
                            //    //                 && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                            //    //            {
                            //    //                flowStatusFlags.Add(item.FlagsName, true);
                            //    //                break;
                            //    //            }
                            //    //            //else
                            //    //            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //            //break;

                            //    //        }
                            //    //        //else
                            //    //        //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //        //break;
                            //    //    }
                            //    //    //else
                            //    //    //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //    //break;
                            //    //}
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;
                            //    //if (!flowStatusFlags.ContainsKey(item.FlagsName))
                            //    //{
                            //    //    flowStatusFlags.Add(item.FlagsName, false);

                            //    //}
                            //    //break;
                            //case (int)FlowStatusFlags.IoTPaymentCompleted:
                            //    //Booked_Numbers IoTnumber = number.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && p.ProductCode == "3");
                            //    //ServicePayment IoTpayment = db.ServicePayment.Where(p => p.RegId == RegId && p.ServiceId == (int)Services.FamilyPayment).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                            //    //if (IoTnumber != null && IoTpayment != null)
                            //    //{
                            //    //    //if (!(db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit && p.ServicePaymentId == IoTpayment.ID)))
                            //    //    //    flowStatusFlags.Add(item.FlagsName, true);
                            //    //    //else
                            //    //    //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //    if (IoTpayment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed)
                            //    //    {
                            //    //        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (p.ProductCode == "3"))
                            //    //                && (number.Count(p => p.BookingStatus == 1) >= 1)))
                            //    //            flowStatusFlags.Add(item.FlagsName, true);
                            //    //        else
                            //    //            flowStatusFlags.Add(item.FlagsName, false);

                            //    //    }
                            //    //    else
                            //    //        flowStatusFlags.Add(item.FlagsName, false);
                            //    //}
                            //    //else
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;

                            //case (int)FlowStatusFlags.HasCompletedFamilyActivation:
                            //    //if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (p.ProductCode == "1" || p.ProductCode == "2"))
                            //    //    || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (p.Booked_Numbers.ProductCode == "1" || p.Booked_Numbers.ProductCode == "2")))
                            //    //    && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                            //    //    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                            //    //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //else
                            //    //    flowStatusFlags.Add(item.FlagsName, true);
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;
                            //case (int)FlowStatusFlags.HasCompletedIoTActivation:
                            //    //if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (p.ProductCode == "3"))
                            //    //    && (number.Count(p => p.BookingStatus == 1) >= 1)))
                            //    //    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                            //    //    flowStatusFlags.Add(item.FlagsName, false);
                            //    //else
                            //    //    flowStatusFlags.Add(item.FlagsName, true);
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;

                            //case (int)FlowStatusFlags.HasPendingFamilyReservation:
                            //    //if (number.Any(p => p.ReservationStatus == (int)ReservationType.initial && p.BookingExpiryDate > DateTime.Now && p.ProductCode != "3") || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.initial && p.Booked_Numbers.BookingExpiryDate > DateTime.Now))
                            //    //    flowStatusFlags.Add(item.FlagsName, true);
                            //    //else
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;

                            case (int)FlowStatusFlags.HasPendingInitialReservation:
                                if (number.Any(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate >= DateTime.Now && x.IsMNP == false))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.disable_online_payment:
                                flowStatusFlags.Add(item.FlagsName, Dislable_3ds);
                                break;

                            case (int)FlowStatusFlags.HasPendingMNPApproval:
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.BookingExpiryDate >= DateTime.Now && x.IsMNP == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.IsEligible:
                                if (db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.hasSim:
                                if (db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.Show_Cancel_button:
                                if (SimActivated == true)
                                    break;
                                else if (db.UserSelectedPlan.Any(x => x.RegId == RegId && (x.IsPlanPaid == false && (x.ServicePaymentId == 0 || x.ServicePaymentId == null))))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.IsPrimary == true && p.BookingStatus == 0 && p.ServicePaymentId == null))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.HasPromoCode:
                                if (db.PromoForLater.Any(p => p.RegID == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.PayInStore:
                                if (db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.EsimSelected:

                                if (db.ESimDetails.Any(p => p.RegID == RegId && p.IsESIM == true && p.IsValid == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.OCRSubmitted:
                                var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.OCR);
                                if (identity != null)
                                {
                                    if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.FrontPageDocument))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                else
                                {
                                    if (db.UserIdentity.Any(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.PACI))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                break;

                            case (int)FlowStatusFlags.SignatureSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.UserContactSubmitted:
                                if (db.CustomerContactInfo.Any(p => p.RegId == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.AddressSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            default:
                                if (CustomerFlowStatusFlagsList.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                //    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                        }
                    }
                    catch (Exception ex)
                    {
                        flowStatusFlags.Add(item.FlagsName, false);
                        LP.WSC.Core.Logs.Logs.IntegrationError("GetFlowStatusFlags", "regID:" + RegId, ex);
                    }
                }
                return flowStatusFlags;
            }
        }
        public static Dictionary<string, bool> GetFlowStatusFlagsForV4(int RegId, /*out ReadCustomerResponse Response,*/ bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                DeliveryRequest delivery = new DeliveryRequest();
                Dictionary<string, bool> flowStatusFlags = new Dictionary<string, bool>();
                List<DataAccess.FlowStatusFlags> flowStatusFlagsList = db.FlowStatusFlags.Where(x => x.IsVisible == true).ToList();
                List<CustomerFlowStatusFlags> CustomerFlowStatusFlagsList = db.CustomerFlowStatusFlags.Where(x => x.RegId == RegId).ToList();
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId && p.IsActive);
                delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                POPlanServices.POPlanServices POPlanServices = new POPlanServices.POPlanServices();
                #region CheckDeliveryInfo
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                bool isSocialLogin = false;
                bool SimActivated = false;
                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    Parallel.Invoke(() =>
                    {
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                delivery = null;
                            if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                            {
                                try
                                {
                                    IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                                    tripInfo = Client.GetTripInformation(delivery.CareemBookingID, RegId);
                                }
                                catch (Exception ex)
                                {
                                    delivery = null;
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                            }
                        }
                    }
                    //, () => { readCustomerResponse = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID }); }
                    //, () => { enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value); }
                    );
                }

                #endregion
                List<Booked_Numbers> number = user.Booked_Numbers.ToList();
                List<Access> Accesses = db.Access.Include(p => p.Booked_Numbers).Where(p => p.RegID == user.ID && p.AccessTypeID == 1).ToList();
                var IdType = (db.Registration.Where(x => x.ID == RegId).FirstOrDefault()?.CustomerEligibililty?.IDType);
                if (number.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 1 && p.AccessTypeID == 1))
                {
                    SimActivated = true;
                }
                foreach (var item in flowStatusFlagsList)
                {
                    try
                    {
                        switch (item.ID)
                        {
                            case (int)FlowStatusFlags.SIMActivated:
                                if (SimActivated == true)
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.NumberSelected:
                                if (SimActivated == true)
                                    break;
                                else if (number.Any(x => x.ReservationStatus == (int)ReservationType.initial /*&& x.BookingExpiryDate >= DateTime.Now*/) || number.Any(x => x.ReservationStatus == (int)ReservationType.commit /*&& x.BookingExpiryDate >= DateTime.Now*/) || number.Any(x => x.ReservationStatus == (int)ReservationType.commitToChangeNumber) || number.Any(x => x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) || number.Any(x => x.ReservationStatus == (int)ReservationType.cancel && x.IsMNP == true && x.IsHidden == false))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.PlanSelected:
                                if (SimActivated == true)
                                    break;
                                else if (SimActivated == false && db.UserSelectedPlan.Any(p => p.RegId == RegId && (p.SubscriptionTypeIDs != "2,1" && p.SubscriptionTypeIDs != "1,2")))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.IsLoggedInViaEmail:
                                if (RegId > 0 && !string.IsNullOrEmpty(user.Email))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.IsMnp:
                                if (SimActivated == true)
                                    break;
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.IsMNP == false))
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else if (number.Any(x => ((/*x.ReservationStatus == (int)ReservationType.cancel ||*/ x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.IsMNP == true)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;

                            case (int)FlowStatusFlags.HasPendingInitialReservation:

                                if (SimActivated == false && number.Any(x => x.ReservationStatus == (int)ReservationType.initial/* && x.BookingExpiryDate >= DateTime.Now*/ && x.IsMNP == false))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.HasPendingMNPApproval:
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) /*&& x.BookingExpiryDate >= DateTime.Now */&& x.IsMNP == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            //case (int)FlowStatusFlags.is_eligible:
                            //    if (user.CustomerEligibililtyID != null && user.CustomerEligibililty != null)
                            //        flowStatusFlags.Add(item.FlagsName, true);
                            //    else
                            //        flowStatusFlags.Add(item.FlagsName, false);
                            //    break;

                            //case (int)FlowStatusFlags.choose_need_sim:
                            //    //if (db.CustomerFlowStatusFlags.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                            //    //    flowStatusFlags.Add(item.FlagsName, true);
                            //    //else
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //    break;

                            case (int)FlowStatusFlags.Show_Cancel_button:
                                if (SimActivated == true)
                                    break;
                                else if (db.UserSelectedPlan.Any(x => x.RegId == RegId && (x.IsPlanPaid == false && (x.ServicePaymentId == 0 || x.ServicePaymentId == null))))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.IsPrimary == true && p.BookingStatus == 0 && p.ServicePaymentId == null))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.HasPromoCode:
                                if (db.PromoForLater.Any(p => p.RegID == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;


                            //New Flags To Be ImplemEnted 
                            case (int)FlowStatusFlags.SimImsiScaned:
                                if (SimActivated == true)
                                    break;
                                else if (db.ESimDetails.Any(p => p.RegID == RegId && p.IMSI != null && p.IsValid == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            //Ask Adham on servise payment or Number with initial reservation  
                            case (int)FlowStatusFlags.PaymentPending:
                                if (SimActivated == true)
                                    break;
                                else if (db.UserSelectedPlan.Any(x => x.RegId == RegId && (x.IsPlanPaid == false && (x.ServicePaymentId == 0 || x.ServicePaymentId == null))))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.IsPrimary == true && p.BookingStatus == 0 && (p.VanityLevels.Price != 0 || p.IsMNP) && p.ServicePaymentId == null))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);


                                break;
                            case (int)FlowStatusFlags.NumberPaymentPending:
                                if (SimActivated == true)
                                    break;

                                var num = number.FirstOrDefault(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit) && (x.BookingExpiryDate > DateTime.Now || x.BookingExpiryDate == null));

                                if (num != null)
                                {
                                    if (num.ServicePaymentId != null)
                                    {
                                        if (db.ServicePayment.Any(x => x.ID == num.ServicePaymentId && (x.IsConfirmed ?? false) && x.IsServiceDelivered))
                                        {
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        }
                                        else
                                        {
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        }
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.UserContactSubmitted:
                                if (SimActivated == true)
                                    break;
                                if (db.CustomerContactInfo.Any(p => p.RegId == RegId))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.EsimSelected:
                                if (SimActivated == true)
                                    break;
                                else if (db.ESimDetails.Any(p => p.RegID == RegId && p.IsESIM == true && p.IsValid == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.AbsherEligible:
                                if (SimActivated == true)
                                    break;
                                else if (user.CustomerEligibililtyID != null && user.CustomerEligibililtyID != 0 && user.CustomerEligibililty.IsEligibleForAbsher == true)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.AbsherTokenIsValid:
                                if (SimActivated == true)
                                    break;
                                else if (db.AbsherDetails.Any(p => p.RegID == RegId && p.IsValid == true && p.Token != null && p.ExpiryTime > DateTime.Now))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.ActivationInProgress:
                                if (SimActivated == true)
                                    break;
                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && (p.ReservationStatus == 3 || p.ReservationStatus == 1) && p.IsPrimary == true && (p.ActivationState != null && p.ActivationState == 1 || (p.IsMNP && p.BookingStatus == 0 && p.ActivationState != null && p.ActivationState == 2))))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.AbsherNeeded:

                                if (!db.AbsherDetails.Any(p => p.RegID == RegId && p.IsValid == true && (p.Token != null && p.AbsherToken != null) && p.ExpiryTime > DateTime.Now) && (user.CustomerEligibililtyID != null && user.CustomerEligibililtyID != 0 && user.CustomerEligibililty.IsEligibleForAbsher == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.SimAttached:
                                if (SimActivated == true)
                                    break;
                                if (db.ESimDetails.Any(p => p.RegID == RegId && p.IsESIM == true && p.IsValid == true) || db.ESimDetails.Any(p => p.RegID == RegId && p.IMSI != null && p.IsValid == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.ActivationFailed:
                                if (SimActivated == true)
                                    break;
                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && (p.ReservationStatus == 3 || p.ReservationStatus == 1) && p.IsPrimary == true && (p.ActivationState != null && p.ActivationState == 3)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.IsPlanPaid:
                                if (db.UserSelectedPlan.Any(x => x.RegId == RegId && (x.ServicePaymentId != null || x.IsPlanPaid))/*db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive)*/ || Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(user?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.OCRSubmitted:
                                var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.OCR);
                                if (identity != null)
                                {
                                    if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.FrontPageDocument)/* && (identity.Channel.ToLower() != "web" || ClientContext.Instance["ChannelID"].ToLower() == "web")*/)
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                else
                                {
                                    if (db.UserIdentity.Any(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.PACI))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                break;

                            case (int)FlowStatusFlags.SignatureSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.AddressSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;

                            case (int)FlowStatusFlags.IdentityVerified:

                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (userIdentity.Channel == "DST")
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else if (userIdentity.Provider == 2)
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.MigrationPaymentDone:
                                var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == 3 && p.IsPrimary == true && p.BookingStatus == 1);
                                if (bookedNumber != null)
                                {
                                    var ServicePayment = db.ServicePayment.Where(x => x.RegId == RegId && x.MSISDN == bookedNumber.BookedNumber && x.ServiceId == (int)Services.subscribBilling).OrderByDescending(x => x.ID).FirstOrDefault();
                                    if (ServicePayment != null && ServicePayment.PaymentTransactionId != null)
                                    {
                                        PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                                        var result = paymentGateWayAPIs.CheckPaymentStatus((int)ServicePayment.PaymentTransactionId);
                                        if (result.PaymentStatus == wsPaymentGateWay.PaymentStatus.PaymentConfirmed)
                                        {
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        }
                                        else
                                        {
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        }
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.HasValidMNPOTP:
                                if (SimActivated == true)
                                    break;
                                if (DislableMNPOTPValidation)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                {
                                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == RegId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                    if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.onboardingChargeCaptured:
                               
                                ServicePayment AuthorizeForOnboardingPayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == RegId && x.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding);

                                if (AuthorizeForOnboardingPayment != null && AuthorizeForOnboardingPayment.PaymentTransactionId != null
                                    && AuthorizeForOnboardingPayment.PaymentStatus == (int)Core.Utilites.PaymentStatus.PaymentConfirmed)
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.PaymentPendingForonboarding:
                                if (SimActivated == true)
                                    break;
                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.BookingStatus == 0))
                                {
                                    if (db.ServicePayment.Any(x => x.RegId == RegId &&  x.PaymentStatus != (int)Core.Utilites.PaymentStatus.Void && (x.IsConfirmed == false || x.IsConfirmed == null) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment)))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.onboardingPaymentExpired:
                                if (SimActivated == true)
                                    break;
                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit) && p.BookingStatus == 0))
                                {
                                    var AuthorizePayment=db.ServicePayment.Where(x => x.RegId == RegId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding
                                    || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard
                                    || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding
                                    || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment)).OrderByDescending(x => x.ID).FirstOrDefault();

                                    if(AuthorizePayment!=null && AuthorizePayment.PaymentStatus==(int)Core.Utilites.PaymentStatus.Void)
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.ActivationContactMemberCareButton:
                                if (SimActivated == true)
                                    break;
                                var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus==0);
                                if (BookedNumber != null)
                                {
                                    if (BookedNumber.ActivationState == 2)
                                    {
                                        break;
                                    }
                                    else if (BookedNumber.ActivationState == 3)
                                    {
                                        var RetryActivationCount = int.Parse(System.Configuration.ConfigurationManager.AppSettings["RetryActivationCount"]??"0");
                                        if(RetryActivationCount==0 || BookedNumber.RetryActivationCount >= RetryActivationCount)
                                        {
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        }
                                        else
                                        {
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        }
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                   
                                break;
                                
                            //case (int)FlowStatusFlags.Tahaqoq_Reached_max_number_of_retries:
                            //    if (SimActivated == true && IsKSA==true)
                            //        break;
                            //    else if (db.ContactNumberValidation.FirstOrDefault(x=>x.RegId == RegId)!=null && db.ContactNumberValidation.FirstOrDefault(x => x.RegId == RegId).CNCounterOfRetry.CountOfRetry >= NumberOfRetries)
                            //        flowStatusFlags.Add(item.FlagsName, true);
                            //    else
                            //        flowStatusFlags.Add(item.FlagsName, false);
                            //    break;
                            case (int)FlowStatusFlags.ShowCustomAccountCreationMessage:
                                if ((_MBBproductCodes.Any(value => value == Convert.ToInt32(db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)ReservationType.initial).FirstOrDefault().ProductCode))) && _eligibileTypesForCustomCreatonMeassage.Any(value=> value == IdType))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            default:
                                if (CustomerFlowStatusFlagsList.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;

                        }
                    }
                    catch (Exception ex)
                    {
                        flowStatusFlags.Add(item.FlagsName, false);
                        LP.WSC.Core.Logs.Logs.IntegrationError("GetFlowStatusFlags", "regID:" + RegId, ex);
                    }
                }
                return flowStatusFlags;
            }
        }
        /**/
        /**/
        public static Dictionary<string, bool> GetFamilyFlowStatusFlags(int RegId, /*out ReadCustomerResponse Response,*/ bool isLogin = false)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                Dictionary<string, bool> flowStatusFlags = new Dictionary<string, bool>();
                List<DataAccess.FlowStatusFlags> flowStatusFlagsList = db.FlowStatusFlags.Where(x => x.IsVisible == true).ToList();
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId && p.IsActive);
                List<CustomerFlowStatusFlags> CustomerFlowStatusFlagList = db.CustomerFlowStatusFlags.Where(x => x.RegId == RegId).ToList();
                //List<DeliveryRequest> deliveries = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).Where(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID)).ToList();
                DeliveryRequest delivery = user.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == RegId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                //CRMWrapper CRMIntegration = new CRMWrapper();
                //subscribtionStatus = new status();
                POPlanServices.POPlanServices POPlanServices = new POPlanServices.POPlanServices();
                var FamilyProductCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"] ?? null);
                var RegularProductCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);

                var IOTProductCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"] ?? null);
                var FiveGProductCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FiveGProductCodes"] ?? null);
                var Family5GCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyFiveGAttribute"] ?? null);

                var PostpaidCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["PostpaidAttribute"] ?? null);
                var FamilyPostpaidCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyPostpaidAttribute"] ?? null);
                //var FamilyFiveGProductCodes = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyFiveGProductCodes"] ?? null);
                //FamilyProductCodes.AddRange(FamilyFiveGProductCodes);

                List<Code> reqularCodes = new List<Code>();
                reqularCodes.AddRange(RegularProductCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());
                reqularCodes.AddRange(FiveGProductCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());
                reqularCodes.AddRange(PostpaidCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());


                List<Code> familyCodes = new List<Code>();
                familyCodes.AddRange(FamilyProductCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());
                familyCodes.AddRange(Family5GCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());
                familyCodes.AddRange(FamilyPostpaidCodes.Select(x => new Code() { ProductCode = x.ProductCode }).ToList());



                //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                #region CheckDeliveryInfo
                //bool enableuploaddocument = false;
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                bool isSocialLogin = false;
                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    Parallel.Invoke(() =>
                    {
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                delivery = null;
                            if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                            {
                                try
                                {
                                    IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, RegId);
                                    tripInfo = Client.GetTripInformation(delivery.CareemBookingID, RegId);
                                }
                                catch (Exception ex)
                                {
                                    delivery = null;
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                            }
                        }
                    }
                    //, () => { readCustomerResponse = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID }); }
                    //, () => { enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value); }
                    );
                }
                //Response = readCustomerResponse;
                #endregion
                //var POFamilyProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                //var PORegularProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                //var POiotProdact = POPlanServices.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"]*/);
                CustomerAgeRange customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == RegId && x.TagName == _customerTagName).FirstOrDefault();
                CustomerAgeRange existAgeRange = db.CustomerAgeRange.Include(x => x.Booked_Numbers).Where(x => x.MainRegId == RegId).OrderByDescending(x => x.Id).FirstOrDefault();

                List<Booked_Numbers> numberList = db.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == 1).ToList();
                UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.Where(x => x.RegId == RegId && x.BookedNumberId == null).FirstOrDefault();
                UserSelectedPlan lastActiveChild = null;
                if (existAgeRange != null && existAgeRange.BookedNumberId != null)
                    lastActiveChild = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).Where(x => x.RegId == RegId && x.BookedNumberId == existAgeRange.BookedNumberId).FirstOrDefault();

                List<Booked_Numbers> number = db.Booked_Numbers.Where(x => x.RegId == RegId).ToList();
                CustomerAgeRange AgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == RegId);
                List<Access> Accesses = db.Access.Include(p => p.Booked_Numbers).Where(p => p.RegID == user.ID && p.AccessTypeID == 1).ToList();
                foreach (var item in flowStatusFlagsList)
                {
                    try
                    {
                        switch (item.ID)
                        {
                            case (int)FlowStatusFlags.FamilyDeliveryInProgress:

                                if (!IsTripEnded && delivery != null && (number.Any(x => x.BookingStatus == 1)))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.FamilyDeliveryRequested:
                                if (tripInfo != null && tripInfo.status != null)
                                {
                                    if ((tripInfo.status.ToUpper() == "UPCOMING") && (number.Any(x => x.BookingStatus == 1)))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }

                                break;


                            case (int)FlowStatusFlags.disable_online_payment:
                                flowStatusFlags.Add(item.FlagsName, Dislable_3ds);
                                break;


                            case (int)FlowStatusFlags.FamilyPaymentCompleted:
                                List<ServicePayment> payments = db.ServicePayment.Where(p => p.RegId == RegId && (p.ServiceId == (int)Services.FamilyPayment || p.ServiceId == (int)Services.VerifyCCWithPayment || p.ServiceId == (int)Services.AuthorizeForFamilyPayment || p.ServiceId == (int)Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(p => p.CreationDate).ToList();

                                foreach (ServicePayment payment in payments)
                                {
                                    if (payment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed || (payment.IsServiceDelivered == true && payment.IsConfirmed == true))
                                    {
                                        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus != 1 && p.ServicePaymentId == payment.ID) || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus != 1 && p.Booked_Numbers.ServicePaymentId == payment.ID)))
                                        {
                                            if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (familyCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)) || reqularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                                 || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (familyCodes.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)) || reqularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)))))
                                                 && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                                            {
                                                flowStatusFlags.Add(item.FlagsName, true);
                                                break;
                                            }
                                            else
                                                flowStatusFlags.Add(item.FlagsName, false);
                                            break;

                                        }
                                        else
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        break;
                                    }
                                    //else
                                    //    flowStatusFlags.Add(item.FlagsName, false);
                                    //break;

                                }

                                //flowStatusFlags.Add(item.FlagsName, false);
                                //break;
                                if (!flowStatusFlags.ContainsKey(item.FlagsName))
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);

                                }
                                break;
                            case (int)FlowStatusFlags.IoTPaymentCompleted:
                                Booked_Numbers IoTnumber = number.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)));
                                ServicePayment IoTpayment = db.ServicePayment.Where(p => p.RegId == RegId && (p.ServiceId == (int)Services.FamilyPayment || p.ServiceId == (int)Services.AuthorizeForFamilyPayment || p.ServiceId == (int)Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                                if (IoTnumber != null && IoTpayment != null)
                                {
                                    //if (!(db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit && p.ServicePaymentId == IoTpayment.ID)))
                                    //    flowStatusFlags.Add(item.FlagsName, true);
                                    //else
                                    //    flowStatusFlags.Add(item.FlagsName, false);
                                    if (IoTpayment.PaymentStatus == (int)PaymentStatus.PaymentConfirmed)
                                    {
                                        if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                                && (number.Count(p => p.BookingStatus == 1) >= 1)))
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        else
                                            flowStatusFlags.Add(item.FlagsName, false);

                                    }
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.HasCompletedFamilyActivation:
                                if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (familyCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)) || reqularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                    || Accesses.Any(p => p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0 && p.Booked_Numbers.BookingExpiryDate > DateTime.Now && (familyCodes.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)) || reqularCodes.Any(x => x.ProductCode == Convert.ToInt32(p.Booked_Numbers.ProductCode)))))
                                    && (number.Count(p => p.BookingStatus == 1) + Accesses.Count(p => p.Booked_Numbers.BookingStatus == 1) >= 1))
                                    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;
                            case (int)FlowStatusFlags.HasCompletedIoTActivation:
                                if ((number.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0 && p.BookingExpiryDate > DateTime.Now && (IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                    && (number.Count(p => p.BookingStatus == 1) >= 1)))
                                    //|| (db.Booked_Numbers.Count(p => p.RegId == RegId && p.BookingStatus == 1) + db.Access.Count(p => p.RegID == RegId && p.Booked_Numbers.BookingStatus == 1)) <= 1)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else
                                    flowStatusFlags.Add(item.FlagsName, true);

                                break;

                            case (int)FlowStatusFlags.HasPendingFamilyReservation:
                                //if (number.Any(p => (p.ReservationStatus == (int)ReservationType.initial || (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0)) && p.BookingExpiryDate > DateTime.Now && !(IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)))) || Accesses.Any(p => (p.Booked_Numbers.ReservationStatus == (int)ReservationType.initial || (p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0)) && p.Booked_Numbers.BookingExpiryDate > DateTime.Now))
                                if (number.Any(p => (p.ReservationStatus == (int)ReservationType.initial || (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 0)) && p.BookingExpiryDate > DateTime.Now && !(IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode)))) || Accesses.Any(p => (p.Booked_Numbers.ReservationStatus == (int)ReservationType.initial || (p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.Booked_Numbers.BookingStatus == 0)) && p.Booked_Numbers.BookingExpiryDate > DateTime.Now))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.HasPendingIoTReservation:
                                if (number.Any(p => p.ReservationStatus == (int)ReservationType.initial && p.BookingExpiryDate > DateTime.Now && IOTProductCodes.Any(x => x.ProductCode == Convert.ToInt32(p.ProductCode))))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.IsFamilyPlanSelected:
                                if (AgeRange != null)
                                {
                                    if (existAgeRange?.Booked_Numbers?.ReservationStatus == 3 && existAgeRange?.Booked_Numbers?.BookingStatus == 1)
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                    else
                                    {
                                        if (AgeRange.MainRegId != AgeRange.SubRegId)
                                        {
                                            if (db.UserSelectedPlan.Any(x => x.RegId == AgeRange.SubRegId))
                                            {
                                                flowStatusFlags.Add(item.FlagsName, true);
                                            }
                                            else
                                            {
                                                flowStatusFlags.Add(item.FlagsName, false);
                                            }
                                        }
                                        else
                                        {
                                            UserSelectedPlan userPlanDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == AgeRange.MainRegId);
                                            if (userPlanDetails != null)
                                            {
                                                if (userPlanDetails.BookedNumberId == null)
                                                {
                                                    flowStatusFlags.Add(item.FlagsName, true);
                                                }
                                                else
                                                {
                                                    Booked_Numbers SubNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == userPlanDetails.BookedNumberId && x.BookingStatus == 0);
                                                    if (SubNumberDetails != null)
                                                    {
                                                        flowStatusFlags.Add(item.FlagsName, true);
                                                    }
                                                    else
                                                    {
                                                        flowStatusFlags.Add(item.FlagsName, false);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                flowStatusFlags.Add(item.FlagsName, false);
                                            }
                                        }
                                    }
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.IsAgeRangeSelected:
                                if (existAgeRange != null && (existAgeRange?.Booked_Numbers?.ReservationStatus == 3 && existAgeRange?.Booked_Numbers?.BookingStatus == 1))
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName == _customerTagName /*&& existAgeRange.BookedNumberId == null*/)
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName != _customerTagName)
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else
                                if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange?.Booked_Numbers?.ServicePaymentId != null) && (existAgeRange.Booked_Numbers != null && existAgeRange.Booked_Numbers?.ReservationStatus != 3 && existAgeRange?.Booked_Numbers?.BookingStatus != 1))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName != _customerTagName && existAgeRange.BookedNumberId == null)
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName == _customerTagName && (existAgeRange.BookedNumberId != null && userSelectedPlan != null))
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null && lastActiveChild != null && existAgeRange?.Booked_Numbers?.ReservationStatus != 3))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null && lastActiveChild != null && existAgeRange?.Booked_Numbers?.ReservationStatus == 3))
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null || userSelectedPlan != null))
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else if (AgeRange != null && AgeRange.TagName == _customerTagName)
                                    flowStatusFlags.Add(item.FlagsName, false);
                                else if (AgeRange != null && AgeRange.BookedNumberId == null)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else if (AgeRange != null && AgeRange.Booked_Numbers.BookingStatus == 0)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.EsimSelected:

                                if (AgeRange != null && AgeRange.Booked_Numbers != null && AgeRange.Booked_Numbers.BookingStatus == 0)
                                {
                                    bool hadSimDetails = db.ESimDetails.Any(x => x.BookedNumberID == AgeRange.BookedNumberId && x.IsValid == true && x.IsESIM == true);
                                    flowStatusFlags.Add(item.FlagsName, hadSimDetails);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SimImsiScaned:
                                if (AgeRange != null && AgeRange.Booked_Numbers != null && AgeRange.Booked_Numbers.BookingStatus == 0)
                                {
                                    bool hadSimDetails = db.ESimDetails.Any(x => x.BookedNumberID == AgeRange.BookedNumberId && x.IsValid == true && x.IMSI != null);
                                    flowStatusFlags.Add(item.FlagsName, hadSimDetails);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.AbsherTokenIsValid:
                                if (AgeRange != null)
                                {
                                    bool ValidAbsher = db.AbsherDetails.Any(x => x.RegID == user.ID && x.IsValid == true && x.ExpiryTime >= DateTime.Now);
                                    flowStatusFlags.Add(item.FlagsName, ValidAbsher);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);

                                break;
                            case (int)FlowStatusFlags.AbsherNeeded:
                                if (AgeRange != null)
                                {
                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsAbsherNeededForKuwait"]))
                                    {
                                        bool NeededAbsher = !(db.AbsherDetails.Any(x => x.RegID == user.ID && x.IsValid == true && x.ExpiryTime >= DateTime.Now));
                                        flowStatusFlags.Add(item.FlagsName, NeededAbsher);
                                    }

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.AbsherEligible:
                                if (user.CustomerEligibililtyID != null && user.CustomerEligibililtyID != 0 && user.CustomerEligibililty.IsEligibleForAbsher == true)
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.SimAttached:
                                if (AgeRange != null && AgeRange.Booked_Numbers != null && AgeRange.Booked_Numbers.BookingStatus == 0)
                                {
                                    if (db.ESimDetails.Any(p => p.RegID == AgeRange.SubRegId && p.IsESIM == true && p.IsValid == true && p.BookedNumberID == AgeRange.BookedNumberId) || db.ESimDetails.Any(p => p.RegID == AgeRange.SubRegId && p.IMSI != null && p.IsValid == true && p.BookedNumberID == AgeRange.BookedNumberId))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.OCRSubmitted:
                                var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.OCR);
                                if (identity != null)
                                {
                                    if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.FrontPageDocument))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                else
                                {
                                    if (db.UserIdentity.Any(x => x.RegId == RegId && x.Provider == (int)IdentityProvider.PACI))
                                    {
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    }
                                    else
                                    {
                                        flowStatusFlags.Add(item.FlagsName, false);
                                    }
                                }
                                break;
                            case (int)FlowStatusFlags.SignatureSubmitted:
                                if (db.UserIdentity.Any(x => x.RegId == RegId))
                                {
                                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);

                                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);
                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }
                                break;
                            case (int)FlowStatusFlags.IsMnp:
                                if (number.Any(x => (x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate >= DateTime.Now || x.ReservationStatus == (int)ReservationType.commit) && x.IsMNP == true))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.HasValidMNPOTP:
                                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == RegId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.onboardingChargeCaptured:
                                ServicePayment AuthorizeForOnboardingPayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == RegId && x.ServiceId == (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment);
                                if (AuthorizeForOnboardingPayment != null && AuthorizeForOnboardingPayment.PaymentTransactionId != null
                                    && AuthorizeForOnboardingPayment.PaymentStatus == (int)Core.Utilites.PaymentStatus.PaymentConfirmed)
                                {
                                    flowStatusFlags.Add(item.FlagsName, true);
                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            //if (AuthorizeForOnboardingPayment != null && AuthorizeForOnboardingPayment.PaymentTransactionId != null
                            //    && AuthorizeForOnboardingPayment.PaymentStatus == (int)Core.Utilites.PaymentStatus.PaymentConfirmed)
                            //{
                            //    flowStatusFlags.Add(item.FlagsName, true);
                            //}
                            //else
                            //{
                            //    flowStatusFlags.Add(item.FlagsName, false);
                            //}
                            //break;
                            case (int)FlowStatusFlags.PaymentPendingForonboarding:
                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial && p.BookingStatus == 0))
                                {
                                    if (db.ServicePayment.Any(x => x.RegId == RegId && x.PaymentStatus != (int)Core.Utilites.PaymentStatus.Void && x.IsConfirmed == false && (x.ServiceId == (int)Services.FamilyPayment || x.ServiceId == (int)Services.VerifyCCWithPayment || x.ServiceId == (int)Services.AuthorizeForFamilyPayment || x.ServiceId == (int)Services.AuthorizeForFamilyPaymentWithSaveCard)))
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                            case (int)FlowStatusFlags.onboardingPaymentExpired:

                                if (db.Booked_Numbers.Any(p => p.RegId == RegId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit) && p.BookingStatus == 0))
                                {
                                    var AuthorizePayment = db.ServicePayment.Where(x => x.RegId == RegId && (x.ServiceId == (int)Services.FamilyPayment 
                                    || x.ServiceId == (int)Services.VerifyCCWithPayment 
                                    || x.ServiceId == (int)Services.AuthorizeForFamilyPayment 
                                    || x.ServiceId == (int)Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();

                                    if (AuthorizePayment != null && AuthorizePayment.PaymentStatus == (int)Core.Utilites.PaymentStatus.Void)
                                        flowStatusFlags.Add(item.FlagsName, true);
                                    else
                                        flowStatusFlags.Add(item.FlagsName, false);

                                }
                                else
                                    flowStatusFlags.Add(item.FlagsName, false);
                                break;
                            case (int)FlowStatusFlags.ActivationContactMemberCareButton:
                                var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus==0 && x.ActivationState == 3);
                                if (BookedNumber != null)
                                {
                                    var RetryActivationCount = int.Parse(System.Configuration.ConfigurationManager.AppSettings["RetryActivationCount"] ?? "0");
                                    if (RetryActivationCount == 0 ||BookedNumber.RetryActivationCount >= RetryActivationCount)
                                        {
                                            flowStatusFlags.Add(item.FlagsName, true);
                                        }
                                        else
                                        {
                                            flowStatusFlags.Add(item.FlagsName, false);
                                        }

                                }
                                else
                                {
                                    flowStatusFlags.Add(item.FlagsName, false);
                                }

                                    break;
                            default:
                                if (CustomerFlowStatusFlagList.Any(p => p.RegId == RegId && p.Value == true && p.FlagCode == item.FlagsName))
                                    flowStatusFlags.Add(item.FlagsName, true);
                                //else
                                //    flowStatusFlags.Add(item.FlagsName, false);
                                break;

                        }
                    }
                    catch (Exception ex)
                    {
                        flowStatusFlags.Add(item.FlagsName, false);
                        LP.WSC.Core.Logs.Logs.IntegrationError("GetFlowStatusFlags", "regID:" + RegId, ex);
                    }
                }
                return flowStatusFlags;
            }
        }
        public static string GenerateQRCode(string email)
        {
            QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrCode = qrEncoder.Encode(email.Trim());
            GraphicsRenderer renderer = new GraphicsRenderer(new FixedModuleSize(20, QuietZoneModules.Two), Brushes.Black, Brushes.White);
            using (MemoryStream memoryStream = new MemoryStream())
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, memoryStream);
                var image = new Bitmap(Image.FromStream(memoryStream), new Size(new Point(ImageWidth, ImageHeight)));
                ImageConverter converter = new ImageConverter();
                string base64String = Convert.ToBase64String((byte[])converter.ConvertTo(image, typeof(byte[])), Base64FormattingOptions.None);
                memoryStream.Flush();
                return "data:image/png;base64," + base64String;
            }
        }
        [DataContract]
        public enum VerificationStatus
        {
            [EnumMember]
            Pending = 1,
            [EnumMember]
            Verified = 2,
            [EnumMember]
            Rejected = 3,
            [EnumMember]
            Fraud = 4,
            [EnumMember]
            Suspicious = 5,
            [EnumMember]
            Blacklisted = 6
        }

        public static int GetFlowStatusLight(int RegId/*, out ReadCustomerResponse Response*/)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int status = (int)FlowStatus.StatusNotSet;
                Registration user = db.Registration.FirstOrDefault(p => p.ID == RegId);
                DeliveryRequest delivery = null;
                CRMWrapper CRMIntegration = new CRMWrapper();
                //Response = null;
                string flowstatus = FlowStatusFlags.IsCreditCardSkipped.ToString().ToLower();
                bool isCreditCardSkipped = db.CustomerFlowStatusFlags.Any(x => x.RegId == RegId && x.FlagCode.ToLower() == flowstatus && x.Value == true);
                //if (!string.IsNullOrEmpty(user.CustomerID))
                //{
                //    Response = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID });
                //}
                #region CheckDeliveryInfo
                // bool enableuploaddocument = Convert.ToBoolean(GetBusinessSettingsByID((int)eBusinessSettings.ForceIDUploadInSignUp).Value);
                bool IsTripEnded = false;
                bool isSocialLogin = false;
                if (ClientContext.Instance != null && !string.IsNullOrEmpty(ClientContext.Instance["IsSocialLogin"]) && Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]))
                {
                    isSocialLogin = true;
                }
                #endregion
                Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ReservationTime).FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                    number = db.Booked_Numbers.OrderByDescending(p => p.ReservationTime).FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial);

                string strRegID = RegId.ToString();
                if (number == null)
                {
                    status = (int)FlowStatus.NoNumberSelected;
                    return status;
                }
                else if (!db.UserSelectedPlan.Any(p => p.RegId == RegId) && !db.UserSelectedBundle.Any(p => p.RegId == strRegID))
                {
                    status = (int)FlowStatus.NoPlanSelected;
                    return status;
                }
                else if (!user.IsEmailVerified && !isSocialLogin && !SkipVerificationEmail)
                {
                    status = (int)FlowStatus.EmailNotVerified;
                    return status;
                }
                else if (string.IsNullOrEmpty(user.Password) && !isSocialLogin)
                {
                    status = (int)FlowStatus.PasswordNotSet;
                    return status;
                }
                else if ((!db.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) || number.ReservationStatus != (int)ReservationType.commit) && !isCreditCardSkipped)
                {
                    status = (int)FlowStatus.NoCCRegistered;
                    return status;
                }
                //else if ((Response == null || Response.Data == null || string.IsNullOrEmpty(Response.Data.idnumber) && enableuploaddocument))
                //{
                //    status = (int)FlowStatus.IDDetailsNotUploaded;
                //    return status;
                //}
                //else if (user.Email == Suspicious || (Response != null && Response.Data != null && !string.IsNullOrEmpty(Response.Data.verificationstatus) && Response.Data.verificationstatus.ToLower() == "suspicious"))
                //{
                //    status = (int)FlowStatus.VerificationSuspicious;
                //    return status;
                //}

                // No delivery Request
                else if ((delivery == null) || IsTripEnded)
                {
                    //isIDVerified = true 
                    //LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
                    Registration reg = db.Registration.FirstOrDefault(p => p.ID == RegId);

                    //if (CallCAS.IsIdVerification(reg.CustomerID).Isverified)
                    //{
                    //no active sim 
                    //if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                    //{
                    //    if ((CallCAS.IsIdVerification(reg.CustomerID).CustomerStatus == 0 && IsEnableVideoVerification()))
                    //    {
                    //        status = (int)FlowStatus.IDVerified;
                    //    }
                    //    else
                    //    {
                    //        status = (int)FlowStatus.SIMNotDelivered;
                    //    }
                    //    return status;
                    //}
                    if (number.ReservationStatus == (int)ReservationType.Termination)
                    {
                        status = (int)FlowStatus.SIMTerminated;
                        return status;
                    }
                    else if (number.ReservationStatus != (int)ReservationType.Termination)
                    {
                        status = (int)FlowStatus.SIMActivated;
                        return status;
                    }
                    //}
                    else
                    {
                        status = (int)FlowStatus.SIMNotDelivered;
                        return status;
                    }
                }
                //is delivery in progress
                else
                {
                    //delivery not in progress
                    if (IsTripEnded && delivery == null)
                    {
                        status = (int)FlowStatus.SIMNotDelivered;
                        return status;
                    }
                    //delivery in progress
                    else
                    {
                        // is driver not arrived
                        if (!IsTripEnded && delivery != null)
                        {
                            status = (int)FlowStatus.DeliveryInProgress;
                            return status;
                        }
                        // driver arrived
                        else
                        {
                            // sim not activated
                            if (!(number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1))
                            {
                                status = (int)FlowStatus.DeliveryArrived;
                                return status;
                            }
                            // sim activated
                            else
                            {
                                //is sim Terminated
                                if (number.ReservationStatus == (int)ReservationType.Termination)
                                {
                                    status = (int)FlowStatus.SIMTerminated;
                                    return status;
                                }
                                //is sim not Terminated
                                else if (number.ReservationStatus != (int)ReservationType.Termination)
                                {
                                    status = (int)FlowStatus.SIMActivated;
                                    return status;
                                }
                            }
                        }
                    }

                }
                return status;
            }
        }

        //Notification Api
        public bool SendDirectNotification(int eventID, string userIdentifier, PostEventData postEventData, string ChannelName = "Email", string userIdentifierType = "Email", string lang = "en")
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(NotificationURL);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/SendDirectNotification?eventID={0}&ChannelName={1}&userIdentifier={2}&userIdentifierType={3}&lang={4}", eventID, ChannelName, userIdentifier, userIdentifierType, lang), postEventData);

                    var response2 = response.GetAwaiter().GetResult();
                    if (response2.IsSuccessStatusCode)
                    {
                        var result = response2.Content.ReadAsStringAsync();
                        result.Wait();

                        return Convert.ToBoolean(result.Result);
                    }
                    else
                    {
                        return false;
                    }

                }
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool UpdateNotification(int regId, string DeviceId, string Operation, string externalNumber = null, string newEamil = null, string lang = null, string brand = "")
        {
            NotificationWrapper NotificationWrapperobj = new NotificationWrapper();

            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (Operation != "UnRegister")
                {
                    List<string> MSISDN = new List<string>();
                    var userdevices = db.UserDevices.Where(x => x.ID == DeviceId).ToList();
                    if (!string.IsNullOrEmpty(externalNumber))
                    {
                        MSISDN.Add(externalNumber);
                    }
                    else
                    {
                        MSISDN = userreg.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1).Select(x => x.BookedNumber).ToList();
                    }

                    NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest UpdateCustomerPreferencesRequestobj = new NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest
                    {
                        Email = newEamil ?? userreg.Email,
                        DeviceId = userdevices.Count() > 0 ? userdevices.Select(x => x.ID).ToList() : new List<string>() { DeviceId },
                        IOSToken = userdevices.Where(x => x.ChannelID == "iOS").Select(x => x.Token).ToList(),
                        AndroidToken = userdevices.Where(x => x.ChannelID == "Android").Select(x => x.Token).ToList(),
                        MSISDN = MSISDN,
                        Lang = lang,

                        //SMSIsEnable = true,
                        OperationType = Operation,
                        ExternalMSISDN = externalNumber
                    };
                    if (UpdateCustomerPreferencesRequestobj.MSISDN == null)
                    {
                        UpdateCustomerPreferencesRequestobj.MSISDN = new List<string>();
                    }
                    Task.Run(() => NotificationWrapperobj.UpdateCustomerPreferences(UpdateCustomerPreferencesRequestobj, brand));
                    return true;
                }
                else
                {
                    Task.Run(() => NotificationWrapperobj.UpdateCustomerPreferences(new NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest { Email = userreg.Email, OperationType = Operation }, brand));
                    return true;
                }
            }

        }
        public static int GetVanityLevelsMapping(int vanityId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                return db.VanityLevels.FirstOrDefault(x => x.VanityID == vanityId).Id;
            }
        }
        public bool SendEmailCriticalError(int eventID, string userIdentifier, PostEventData postEventData, string ChannelName = "Email", string userIdentifierType = "Email", string lang = "en")
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(NotificationURL);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/SendDirectNotification?eventID={0}&ChannelName={1}&userIdentifier={2}&userIdentifierType={3}&lang={4}", eventID, ChannelName, userIdentifier, userIdentifierType, lang), postEventData);

                    var response2 = response.GetAwaiter().GetResult();
                    if (response2.IsSuccessStatusCode)
                    {
                        var result = response2.Content.ReadAsStringAsync();
                        result.Wait();

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public static bool IsEnableVideoVerification()
        {
            bool flag = false;
            using (WSCEntities db = new WSCEntities())
            {
                if (db.BusinessSettings.Any(x => x.Key == "Enable-Video-Verification-iOS" && x.Value.ToLower() == "true") && db.BusinessSettings.Any(x => x.Key == "Enable-Video-Verification-Android" && x.Value.ToLower() == "true"))
                {
                    flag = true;
                }
                return flag;
            }
        }


        public static BusinessSettings GetBusinessSettingsByID(int id)
        {
            BusinessSettings businesssettings = new BusinessSettings();
            using (WSCEntities db = new WSCEntities())
            {
                businesssettings = db.BusinessSettings.FirstOrDefault(x => x.ID == id);
                return businesssettings;
            }
        }

        public static string GenerateRefererCodeAndSave(string customerFullName, int regId)
        {
            Random rand = new Random();
            string refererCode = string.Empty;
            string randomCode;
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                for (int retry = 1; retry <= 20; retry++)
                {
                    randomCode = string.Empty;
                    for (int item = 1; item <= 5; item++)
                    {
                        randomCode = randomCode + rand.Next(1, 9);
                    }

                    refererCode = customerFullName.Substring(0, 5).ToUpper() + randomCode;
                    PromoCode promoCode = db.PromoCode.FirstOrDefault(x => x.Code == refererCode);
                    if (promoCode == null && registration != null)
                    {
                        db.PromoCode.Add(new PromoCode
                        {
                            Code = refererCode,
                            MaxNumberOfUses = MaxNumberOfUses,
                            ExpiryDate = DateTime.Now.AddYears(ExpiryDateYear),
                            //PromoDiscountID = PromoDiscountID,
                            Status = 1,
                        });
                        db.SaveChanges();
                        PromoCode refererPromoCode = db.PromoCode.FirstOrDefault(x => x.Code == refererCode);
                        registration.RefererCode = refererPromoCode.ID;
                        db.SaveChanges();
                        break;
                    }
                }
                return refererCode;
            }

        }
        public static string exceptionToString(Exception exception)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("ErrorDetails:");
            sb.AppendLine("ErrorMessage=" + exception);
            sb.AppendLine("ErrorTrace=" + FlattenException(exception));
            sb.Append("----------------------------------------------------------------------");
            return sb.ToString();
        }
        public static string FlattenException(System.Exception exception)
        {
            var stringBuilder = new StringBuilder();

            while (exception != null)
            {
                stringBuilder.AppendLine(exception.Message).AppendLine(exception.StackTrace);
                exception = exception.InnerException;
            }
            return stringBuilder.ToString();
        }

        public static int getRegId()
        {
            try
            {
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    return int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                return 0;
            }
            catch (Exception)
            {
                return 0;

            }
        }

        public static bool CustomerIsUnderage(string birthDate)
        {
            //DateTime birthdate = DateTime.ParseExact(birthDate, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
            DateTime birthdate = DateTime.ParseExact(birthDate, new string[] { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss" }, null, System.Globalization.DateTimeStyles.None);

            var today = DateTime.Today;
            int age = today.Year - birthdate.Year;
            if (age >= Convert.ToInt32(CommonUtilites.GetBusinessSettingsByID((int)eBusinessSettings.MinCustomerAge).Value) && age <= Convert.ToInt32(CommonUtilites.GetBusinessSettingsByID((int)eBusinessSettings.MinRecurringPaymentAge).Value))
                return true;
            else
                return false;
        }

        public static async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1)
        {
            string Brand = string.Empty;
            if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
            {
                Brand = HttpClientContext.Get("Virgin-Brand");
            }
            else Brand = NotificationBrandVirgin;
            string ProductCode = string.Empty;
            if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
            {
                ProductCode = HttpClientContext.Get("ProductCode");
            }
            else ProductCode = NotificationProductCode;

            var dateTime = DateTime.Now;
            string CorrelationId = "WSC-" + Guid.NewGuid().ToString();
            using (WSCEntities db = new WSCEntities())
            {
                // CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                NETrigger neTrigger = new NETrigger();
                neTrigger.APIName = apiName;
                neTrigger.Datetime = dateTime;
                neTrigger.CorrelationId = CorrelationId;
                neTrigger.PostEventData = new JavaScriptSerializer().Serialize(postEventData);
                neTrigger.ResponseStatusCode = responseStatusCode;
                neTrigger.IsSuccess = false;
                neTrigger.UniqueDeviceId = uniqueDeviceId;
                neTrigger.SystemCallerId = systemCallerId;

                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (!string.IsNullOrWhiteSpace(NotificationUser) && !string.IsNullOrWhiteSpace(NotificationPassword))
                        {
                            var authenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", NotificationUser, NotificationPassword)));
                            //var authenticationString = $"{NotificationUser}:{NotificationPassword}";
                            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
                        }
                        client.DefaultRequestHeaders.Add("RequestDate", dateTime.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                        client.DefaultRequestHeaders.Add(NotificationBrandKey, Brand);
                        client.DefaultRequestHeaders.Add(NotificationProductCodeKey, ProductCode);
                        client.DefaultRequestHeaders.Add(NotificationSystemKey, NotificationSystem);
                        neTrigger.PostEventData += new JavaScriptSerializer().Serialize(client.DefaultRequestHeaders);
                        HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format(SendNotificationByApiNameUrl + "?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}&CorrelationId={4}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId, CorrelationId), postEventData);
                        response.EnsureSuccessStatusCode();


                        neTrigger.Result = response.StatusCode.ToString();
                        if (response.IsSuccessStatusCode)
                        {
                            neTrigger.IsSuccess = true;
                            db.NETrigger.Add(neTrigger);
                            //    db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            return true;
                        }



                        db.NETrigger.Add(neTrigger);
                        //  db.CustomerPreferencesLogs.Add(log);
                        db.SaveChanges();
                        return false;
                    }
                }
                catch (HttpRequestException e)
                {
                    neTrigger.ErrorDetails = e.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }
                catch (Exception ex)
                {
                    neTrigger.ErrorDetails = ex.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }

            }

        }

        public static bool commitReservation(Booked_Numbers bookednumber, string SessionId = null)
        {
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    VanityLevels vanitylevels = new VanityLevels();
                    var booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == bookednumber.BookedNumber && x.RegId == bookednumber.RegId && x.ReservationStatus == 1);
                    var extaernlNumber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 11 && x.RegId == booked_numbers.RegId && x.MNPReferenceId == bookednumber.ID);
                    if (booked_numbers != null)
                    {
                        using (CommitReservation.SCCommitReservationClient client = new CommitReservation.SCCommitReservationClient())
                        {
                            string SessionID = "";
                            string SecTokn = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
                            string UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
                            string LoginId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
                            string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? "";
                            if (string.IsNullOrEmpty(SessionId))
                                SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionID"] ?? "";
                            else
                                SessionID = SessionId ?? "";

                            using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                            {

                                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
                                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", SessionID);
                                System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
                                if (extaernlNumber != null)
                                    client.commitReservationForMNPAsync(booked_numbers.NumberBookingCode, extaernlNumber.BookedNumber, (int)extaernlNumber.OperatorId);
                                else
                                    client.commitReservationAsync(booked_numbers.NumberBookingCode);

                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("commitReservation-CommonUtilites:", bookednumber?.BookedNumber, ex);
                    return false;
                }
                return true;
            }
        }

        public static DateTime IntervalfunForcommit(string resarvationPeriod)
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

        public static status GetSubscribtionStatus(string msisdn)
        {
            status AccountStatus = status.activeBeforeFirstUse;
            SubscribtionData subscribtionDataDetails = null;
            NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDataDetails);
            if (subscribtionDataDetails != null)
            {
                AccountStatus = subscribtionDataDetails.status;
            }
            return AccountStatus;
        }

        public static string GetNobillAccountNumber(string msisdn, out string subscriptionType)
        {
            string AccountNumber = "";
            subscriptionType = "";
            SubscribtionData subscribtionDataDetails = null;
            NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDataDetails);
            if (subscribtionDataDetails != null)
            {
                AccountNumber = subscribtionDataDetails.account_number;
                subscriptionType = subscribtionDataDetails.subscriptiontype;
            }

            return AccountNumber;
        }


        public static string GetNobillAccountNumberV2(string msisdn, out SubscribtionData subscribtionDataDetails)
        {
            string AccountNumber = "";
            //subscriptionType = "";
            subscribtionDataDetails = null;
            NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDataDetails);
            if (subscribtionDataDetails != null)
            {
                AccountNumber = subscribtionDataDetails.account_number;
                //subscriptionType = subscribtionDataDetails.subscriptiontype;
            }
            return AccountNumber;
        }

        public static CheckIdStatus CheckIdStatus(string msisdn, string verificationdate, string idExpiryDate, int idType, string customerId)
        {
            CheckIdStatus checkidstatus = new CheckIdStatus();
            DateTime TodayDate = DateTime.Now;
            double numberOfDays = 0;
            SubscribtionData subscribtionDetails = null;

            if (!string.IsNullOrEmpty(msisdn))
            {
                NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            }

            //using (ExtendedService.ExtendedServiceClient client = new ExtendedService.ExtendedServiceClient())
            //{
            //    if (client.GetCustomerRequests(customerId, null).Any(p => p.Status == _idStatusForPending))
            //    {
            //        return checkidstatus;
            //    }
            //}

            if (idType == (int)IdType.EID)
            {
                numberOfDays = (DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null) - TodayDate).TotalDays;
                checkidstatus.IDRenewDate = idExpiryDate != null ? DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null).ToString(DateFormat) : null;
                if (subscribtionDetails != null && subscribtionDetails?.blocked == blocked.chargeActivityBlocked)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.CustomerIsSuspended;
                    checkidstatus.SuspensionDate = idExpiryDate != null ? DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null).AddDays(SuspensionDateAddDays).ToString(DateFormat) : null;
                    checkidstatus.INTerminationDate = subscribtionDetails.expiry_date.ToString(DateFormat);
                }
                else if (DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null).AddDays(1) <= DateTime.Now)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.IDExpiredAndWaitSuspension;
                    checkidstatus.SuspensionDate = idExpiryDate != null ? DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null).AddDays(SuspensionDateAddDays).ToString(DateFormat) : null;
                }
                else if (numberOfDays <= 1)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.DayForExpiry;
                }
                else if (numberOfDays <= 30)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.LessThan30DaysForExpiry;
                }

            }
            else
            {

                DateTime IDRenewDate = DateTime.ParseExact(verificationdate, "dd/MM/yyyy HH:mm:ss", null).Date.AddDays(IDRenewDateAddDays);
                if (DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null) < IDRenewDate)
                {
                    IDRenewDate = DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy HH:mm:ss", null);
                }
                numberOfDays = (IDRenewDate - TodayDate).TotalDays;
                checkidstatus.IDRenewDate = IDRenewDate.ToString(DateFormat);
                if (subscribtionDetails?.blocked == blocked.chargeActivityBlocked)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.CustomerIsSuspended;
                    checkidstatus.SuspensionDate = IDRenewDate.AddDays(SuspensionDateAddDays).ToString(DateFormat);
                    checkidstatus.INTerminationDate = subscribtionDetails.expiry_date.ToString(DateFormat);
                }
                else if (IDRenewDate.AddDays(1) <= DateTime.Now)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.IDExpiredAndWaitSuspension;
                    checkidstatus.SuspensionDate = IDRenewDate.AddDays(SuspensionDateAddDays).ToString(DateFormat);
                }
                else if (numberOfDays <= 1)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.DayForExpiry;
                }
                else if (numberOfDays <= 30)
                {
                    checkidstatus.IDStatus = (int)eIDStatus.LessThan30DaysForExpiry;
                }

            }

            return checkidstatus;
        }

        public static void HomeNotificationStatusId(int regId, string dependNotificationIDs, int homeScreenNotificationID)
        {

            //using (WSCEntities db = new WSCEntities())
            //{
            //    if (dependNotificationIDs != null)
            //    {
            //        List<RegistrationHomeScreenNotification> registrationHomeScreenNotifications = db.RegistrationHomeScreenNotification.OrderByDescending(x => x.ID).Where(x => x.RegID == regId && x.StatusId != (int)eHomeNotificationStatusId.Invisible).ToList();

            //        foreach (RegistrationHomeScreenNotification notification in registrationHomeScreenNotifications)
            //        {
            //            if (notification != null && notification.HomeScreenNotification.DependNotificationIDs.ToIntegerList().Any(p => p.Equals(homeScreenNotificationID)))
            //            {
            //                notification.StatusId = (int)eHomeNotificationStatusId.Invisible;
            //                db.SaveChanges();
            //            }
            //        }
            //    }
            //}
        }

    }
    public enum BusinessProcess
    {
        Login = 1,
        SendResetPasswordEmail = 2,
        ValidateAndReservePromoCode = 3,
        SendVerificationCode = 4,
        UpdateEmailRequest = 5,
    }

    public enum MonitoringType
    {
        Failed = 1,
        Success = 2,
        FailedAndSuccess = 3
    }


    #region SystemTypesAndStatuses
    [Serializable]
    [DataContract]
    public enum VanityLevel
    {
        [EnumMember(Value = "Free")]
        Free = 0,
        [EnumMember(Value = "Special")]
        Special = 1,
        [EnumMember(Value = "Silver")]
        Silver = 2,
        [EnumMember(Value = "ClassicSilver")]
        ClassicSilver = 3,
        [EnumMember(Value = "Gold")]
        Gold = 4,
        //[EnumMember(Value = "All")]
        All = -2,
    }

    public enum ReservationType
    {
        [EnumMember]
        initial = 1,
        [EnumMember]
        extend = 2,
        [EnumMember]
        commit = 3,
        [EnumMember]
        cancel = 4,
        [EnumMember]
        autoCancel = 5,
        [EnumMember]
        Return = 6,
        [EnumMember]
        CommitedWaitingPayment = 7,
        [EnumMember]
        Termination = 8,
        [EnumMember]
        Activated = 9,
        [EnumMember]
        InitialToChangeNumber = 10,
        [EnumMember]
        MNPInitial = 11,
        [EnumMember]
        MNPRejected = 12,
        [EnumMember]
        Recovery = 13,
        [EnumMember]
        MNPActivated = 14,
        [EnumMember]
        commitToChangeNumber = 15,
    }

    [Serializable]
    public enum MNPStatus
    {
        [EnumMember]
        Pending = 1,
        [EnumMember]
        Submitted = 2,
        [EnumMember]
        FailedToSubmit = 3,
        [EnumMember]
        Rejected = 4,
        [EnumMember]
        Approved = 5,

    }

    [Serializable]
    public enum TransferStatus
    {
        [EnumMember]
        noSubmitted = 1,
        [EnumMember]
        InProgress = 2,
        [EnumMember]
        Expired = 3,
        [EnumMember]
        Rejected = 4,
        [EnumMember]
        Approved = 5,
    }

    public enum NumberStatus
    {
        [EnumMember]
        NotBookedYet = 1,
        [EnumMember]
        NotActiveYet = 2,
        [EnumMember]
        active = 3,
        [EnumMember]
        Deactivated = 4,
        [EnumMember]
        Terminated = 5,
    }

    public enum NumberBookingStatus
    {
        [EnumMember]
        Initial = 1,
        [EnumMember]
        Committed = 2,
        [EnumMember]
        Canceled = 3,
        [EnumMember]
        AutoCanceled = 4,
        [EnumMember]
        Activated = 5,
        [EnumMember]
        Frozen = 6,
        [EnumMember]
        Deactivated = 7,
        [EnumMember]
        Terminated = 8,
        [EnumMember]
        InitialNChange = 9,
        [EnumMember]
        InitialMNP = 10,
        [EnumMember]
        LostSIM = 11,
        [EnumMember]
        CommitNChange = 12
    }

    public enum SubscriptionStatus
    {
        [EnumMember]
        active = 1,
        [EnumMember]
        Frozen = 2,
        [EnumMember]
        Terminated = 3,
    }

    public enum FlowStatus
    {
        [EnumMember]
        StatusNotSet = -1,
        [EnumMember]
        NoNumberSelected = 1,
        [EnumMember]
        NoPlanSelected = 2,
        [EnumMember]
        EmailNotVerified = 3,
        [EnumMember]
        PasswordNotSet = 4,
        [EnumMember]
        NoCCRegistered = 5,
        [EnumMember]
        IDDetailsNotUploaded = 6,
        [EnumMember]
        SIMNotDelivered = 7,
        [EnumMember]
        DeliveryInProgress = 8,
        [EnumMember]
        DeliveryArrived = 9,
        [EnumMember]
        IDVerified = 10,
        [EnumMember]
        SIMActivated = 11,
        [EnumMember]
        SIMTerminated = 12,
        [EnumMember]
        CustomerBlacklisted = 13,
        [EnumMember]
        VerificationSuspicious = 14,
        [EnumMember]
        AccountSuspended = 15,
        [EnumMember]
        IsMnp = 16,
        [EnumMember]
        IsVip = 17,
        [EnumMember]
        IsLoggedIn = 18,
        [EnumMember]
        HasSocialPlan = 19,
        [EnumMember]
        NoProductSelected = 20,


    }

    public enum FlowStatusFlags
    {

        [EnumMember]
        NumberSelected = 1,
        [EnumMember]
        PlanSelected,
        [EnumMember]
        EmailVerified,
        [EnumMember]
        PasswordSet,
        [EnumMember]
        CreditCardRegistered,
        [EnumMember]
        IDDetailsUploaded,
        [EnumMember]
        SIMDelivered,
        [EnumMember]
        DeliveryInProgress,
        [EnumMember]
        DeliveryArrived,
        [EnumMember]
        IDVerified,
        [EnumMember]
        SIMActivated,
        [EnumMember]
        SIMTerminated,
        [EnumMember]
        CustomerBlacklisted,
        [EnumMember]
        VerificationSuspicious,
        [EnumMember]
        AccountSuspended,
        [EnumMember]
        IsMnp,
        [EnumMember]
        IsVip,
        [EnumMember]
        IsLoggedIn,
        [EnumMember]
        HasSocialPlan,
        [EnumMember]
        IsProductSelected,
        [EnumMember]
        IsCustomerAssisted,
        [EnumMember]
        IsLoggedInViaEmail,
        [EnumMember]
        IsPlanPaid = 23,
        [EnumMember]
        IsCreditCardSkipped = 24,
        [EnumMember]
        IsDeliveryRequested = 27,
        [EnumMember]
        FamilyDeliveryInProgress = 28,
        [EnumMember]
        FamilyPaymentCompleted = 29,
        [EnumMember]
        HasPendingFamilyReservation = 30,
        [EnumMember]
        FamilyDeliveryRequested = 31,
        [EnumMember]
        FamilyUsingAbsher = 32,
        [EnumMember]
        HasCompletedFamilyActivation = 33,
        [EnumMember]
        HasCompletedIoTActivation = 34,
        [EnumMember]
        IoTPaymentCompleted = 35,
        [EnumMember]
        disable_online_payment = 39,
        [EnumMember]
        HasPendingInitialReservation = 40,
        [EnumMember]
        IsEligible = 41,
        [EnumMember]
        HasPendingMNPApproval = 42,
        [EnumMember]
        HasPendingIoTReservation = 43,
        [EnumMember]
        PayInStore = 44,
        [EnumMember]
        hasSim = 45,
        [EnumMember]
        HasPromoCode = 46,
        [EnumMember]
        SimImsiScaned = 47,
        [EnumMember]
        PaymentPending = 48,
        [EnumMember]
        UserContactSubmitted = 49,
        [EnumMember]
        EsimSelected = 50,
        [EnumMember]
        AbsherEligible = 51,
        [EnumMember]
        AbsherTokenIsValid = 52,
        [EnumMember]
        ActivationInProgress = 53,
        [EnumMember]
        AbsherNeeded = 54,
        [EnumMember]
        SimAttached = 55,
        [EnumMember]
        is_eligible = 57,
        [EnumMember]
        choose_delivery = 58,
        [EnumMember]
        choose_pay_later = 59,
        [EnumMember]
        choose_store = 60,
        [EnumMember]
        choose_need_sim = 61,
        [EnumMember]
        choose_mnp = 63,
        [EnumMember]
        choose_esim = 64,
        [EnumMember]
        choose_random_number = 65,
        [EnumMember]
        choose_qsa = 66,
        [EnumMember]
        ActivationFailed = 67,
        [EnumMember]
        IsAgeRangeSelected = 68,
        [EnumMember]
        IsFamilyPlanSelected = 69,
        [EnumMember]
        OCRSubmitted = 70,
        [EnumMember]
        SignatureSubmitted = 71,

        [EnumMember]
        AddressSubmitted = 72,
        [EnumMember]
        NumberPaymentPending = 76,
        [EnumMember]
        IdentityVerified = 77,

        [EnumMember]
        is_family_broadband_plan_selected = 78,
        [EnumMember]
        is_broadband_plan_selected = 79,

        [EnumMember]
        plan_type_selected = 80,

        [EnumMember]
        Tahaqoq_Reached_max_number_of_retries = 81,

        [EnumMember]
        plan_selection_started = 82,
        [EnumMember]
        postpaid_eligible = 83,
        [EnumMember]
        HasValidMNPOTP = 84,
        [EnumMember]
        is_SEMA_data_updated = 85,
        [EnumMember]
        Show_Cancel_button = 86,
        [EnumMember]
        MigrationPaymentDone = 87,
        [EnumMember]
        onboardingChargeCaptured = 88,
        [EnumMember]
        PaymentPendingForonboarding = 89,
        [EnumMember]
        ShowCustomAccountCreationMessage = 90,
        [EnumMember]
        is_not_eligible_for_postpaid = 91,
        [EnumMember]
        onboardingPaymentExpired = 92,
        [EnumMember]
        ActivationContactMemberCareButton = 93,
        [EnumMember]
        IsEsimInstalled = 94
    }
    public enum ScannedDocumentPageID
    {
        [EnumMember]
        EIDFrontSide = 1,
        [EnumMember]
        EIDBackSide = 2,
        [EnumMember]
        PassportFirstPage = 3,
        [EnumMember]
        PassportStampPage = 4

    }

    public enum IdType
    {
        [EnumMember]
        EID = 1,
        [EnumMember]
        Passport = 2,
        [EnumMember]
        GCC = 3
    }

    public enum eIDStatus
    {
        [EnumMember]
        LessThan30DaysForExpiry = 1,
        [EnumMember]
        DayForExpiry = 2,
        [EnumMember]
        IDExpiredAndWaitSuspension = 3,
        [EnumMember]
        CustomerIsSuspended = 4
    }

    [Serializable]
    [DataContract]
    public enum BookingQueueStatus
    {
        [EnumMember]
        initial = 1,
        [EnumMember]
        DeliveryNotRequested = 2,
        [EnumMember]
        DeliveryRequestedNotDelivered = 3,
        [EnumMember]
        RequestedAndActivated = 4,
    }

    [Serializable]
    [DataContract]
    public enum OperatorType
    {
        [EnumMember]
        du = 1,
        [EnumMember]
        etisalat = 2,
    }



    [Serializable]
    [DataContract]
    public enum eScheduledAction
    {
        [EnumMember]
        Termination = 1,
        [EnumMember]
        Hibernation = 2
    }

    #endregion

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class WSCEnumAttribute : System.Attribute
    {
        public WSCEnumAttribute(string value)
        {
            this.Value = value;
        }

        public string Value { get; private set; }
    }


    public struct Described<T> where T : struct
    {
        private T _value;
        public Described(T value) { _value = value; }
        /// <summary>
        ///  Get the Description attribute of an item.
        /// </summary>
        /// <returns>The string from the Description attribute.</returns>
        public override string ToString()
        {
            try
            {
                string text = _value.ToString();
                object[] attr = typeof(T).GetField(text).GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attr.Length == 1)
                {
                    text = ((DescriptionAttribute)attr[0]).Description;
                }
                return text;
            }
            catch
            {
                return "";
            }
        }
        public static implicit operator Described<T>(T value)
        {
            return new Described<T>(value);
        }
        public static implicit operator T(Described<T> value)
        {
            return value._value;
        }
    }



    public class RegexUtilities
    {
        bool invalid = false;

        public bool IsValidEmail(string strIn)
        {
            strIn = strIn.Replace("+", "");
            invalid = false;
            if (String.IsNullOrEmpty(strIn))
                return false;

            // Use IdnMapping class to convert Unicode domain names.
            try
            {
                strIn = Regex.Replace(strIn, @"(@)(.+)$", this.DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }

            if (invalid)
                return false;

            // Return true if strIn is in valid e-mail format.
            try
            {
                //return Regex.IsMatch(strIn,
                //      @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                //      @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                //      RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
                return true;
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private string DomainMapper(Match match)
        {
            // IdnMapping class with default property values.
            IdnMapping idn = new IdnMapping();

            string domainName = match.Groups[2].Value;
            try
            {
                domainName = idn.GetAscii(domainName);
            }
            catch (ArgumentException)
            {
                invalid = true;
            }
            return match.Groups[1].Value + domainName;
        }

        public bool IsSocialLoginExpired(string RegID)
        {
            int regid = Convert.ToInt32(RegID);
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var regLoginProvider = db.RegistrationLoginProvider
                        .Include("RegistrationLoginProviderDetails")
                        .Where(x => x.Registration.IsActive && x.RegId == regid).FirstOrDefault();

                    if (regLoginProvider != null && (ClientContext.Instance != null && ClientContext.Instance["IsSocialLogin"] != null) && ClientContext.Instance["IsSocialLogin"] == "True")
                    {
                        int maxID = regLoginProvider.RegistrationLoginProviderDetails.Max(det => det.Id);
                        var loginDetails = regLoginProvider.RegistrationLoginProviderDetails.SingleOrDefault(y => y.Id == maxID);

                        UserSocialProfile SocialLoginResult = new UserSocialProfile();

                        switch ((SocialMediaType)regLoginProvider.ProviderId)
                        {
                            case SocialMediaType.facebook:
                                var provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.facebook);
                                string AppID = provider.ApplicationId;
                                string SecretID = provider.SecretId;

                                SocialLoginResult = FaceBook.GetFaceBookUserData(loginDetails.Token, AppID, SecretID);
                                break;
                            case SocialMediaType.google:

                                var googleProvider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.google);
                                SocialLoginResult = Google.GetGoogleUserInfo(loginDetails.Token, googleProvider.ApplicationId);
                                break;
                        }

                        if (SocialLoginResult == null)
                        {
                            LogoutUser(db, regLoginProvider);
                            return false;
                        }


                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }

        private static void LogoutUser(WSCEntities db, RegistrationLoginProvider regLoginProviderItem)
        {
            //---------------------Old Table--------------------
            //var userSession = db.WSCAPISession.FirstOrDefault(z => z.APIValue == regLoginProviderItem.RegId.ToString() && z.APIKey == "RegId");
            //--------------------------------------------------
            //-------------------New Table----------------------
            var userSession = db.WSCSession./*Include("WSCSessionData").*/FirstOrDefault(z => z.WSCSessionData.FirstOrDefault(y => y.APIValue == regLoginProviderItem.RegId.ToString()) != null && z.WSCSessionData.FirstOrDefault(x => x.APIKey == "RegId") != null);
            //--------------------------------------------------

            if (userSession != null)
            {
                SessionsManagement.CommonSession.ClearSessionsDB(userSession.WSCAPISessionID);
            }
        }





    }

    [Serializable]
    public enum PaymentStatus
    {
        Initiated = 1,
        PaymentSent = 2,
        WaitingPINVerification = 3,
        PaymentConfirmed = 4,
        PaymentError = 5,
        PaymentResent = 6,
        PaymentRefunded = 7,
        PaymentRefundRefused = 8,
        PaymentRefundError = 9,
        PaymentDeclined = 10,
        WaitingPINVerification_Extended_IncompleteInvalid = 11,
        WaitingPINVerification_Extended_PaymentUncertain = 12,
        AuthorizeDeletionWaiting = 13,
        AuthorisedAndCancelled = 14,
        AuthorDeletionRefused = 15,
        OrderNotFound = 16,
        PaymentIdNotFound = 17,
        WaitingForVerification = 18,
        PaymentRefundPending = 19,
        Authorised = 20,
        Void = 21
    }


    public class CheckIdStatus
    {

        [DataMember]
        public int IDStatus { get; set; }
        [DataMember]
        public string IDRenewDate { get; set; }
        [DataMember]
        public string IDExpiryDate { get; set; }
        [DataMember]
        public string SuspensionDate { get; set; }
        [DataMember]
        public string INTerminationDate { get; set; }
    }

    [Serializable]
    public enum Services
    {
        BookingNumber = 1,
        OneTimeRecharge = 2,
        RecurrentRecharge = 3,
        ThresholdRecharge = 4,
        subscribBilling = 5,
        PayPostPaidBill = 6,
        IncreaseCreditLimit = 7,
        VerifyCC = 8,
        ExchangePP = 9,
        TopUp = 10,
        PlanSubscription = 11,
        PaymentVerification = 12,
        NumbeChangeFee = 13,
        SIMChangeFee = 14,
        CancellationDeliveryFees = 15,
        SubscribeBooster = 16,
        SubscribeRoaming = 17,
        SubscribeResumePlan = 18,
        RetryRenewal = 19,
        VerifyCCWithPayment = 20,
        ExtrasPayment = 21,
        FamilyPayment = 22,
        VerifyCCWithRecharge = 23,
        QuickRecharge = 24,
        EsimPayment = 25,
        Onboarding = 26,
        KNetOnboarding = 27,
        KNetPayment = 28,
        AuthorizeForOnboarding = 29,
        CaptureForOnboarding = 30,
        AuthorizeForOnboardingWithSaveCard = 31,
        AuthorizeForFamilyPayment = 32,
        AuthorizeForFamilyPaymentWithSaveCard = 33,
        CaptureForFamilyPayment = 34
    }


    [Serializable]
    [DataContract]
    public enum eReviewType
    {
        [EnumMember]
        Approved = 1,
        [EnumMember]
        PartialApproval = 2,
        [EnumMember]
        Rejected = 3,
        [EnumMember]
        Expired = 4,
        [EnumMember]
        Canceled = 5,

    }
    [Serializable]
    [DataContract]
    public enum eHomeNotification
    {
        [EnumMember]
        IdUnderReview = 1,
        [EnumMember]
        IdRejected = 2,
        [EnumMember]
        IdApproved = 3,
        [EnumMember]
        IDAboutToExpire = 4,
        [EnumMember]
        IdExpired = 5,
        [EnumMember]
        MNPRejected = 6,
        [EnumMember]
        MNPApproved = 7,
        [EnumMember]
        MNPInProgress = 8,
        [EnumMember]
        OneDayForExpiry = 9,
        [EnumMember]
        OneDayForSuspension = 10,
        [EnumMember]
        CC_About_To_Expire = 14,
        [EnumMember]
        CC_Expired = 15,
    }



    public enum eMNPstatus
    {
        MNPRejected,
        MNPApproved
    }

    [Serializable]
    [DataContract]
    public enum eHomeNotificationStatusId
    {
        [EnumMember]
        Visible = 1,
        [EnumMember]
        Invisible = 2,

    }

    [Serializable]
    public enum eTransactionTypes
    {
        [EnumMember]
        Booster = 1,
        [EnumMember]
        Roaming = 2,
        [EnumMember]
        ResumePlan = 3,
        [EnumMember]
        RetryRenewal = 4
    }

    [Serializable]
    public enum settings
    {
        FacebookSharingWeight = 1,
        GoogleSharingWeight = 2,
        QueueStartFrom = 3,
        CountOfHaveTopPositionInQueue = 4,
        ResetQueuePositionWhenCancelReservationAllBookedNumbers = 5,
        IsEnableQueuing = 6,
        InstagramSharingWeight = 7,
        TwitterSharingWeight = 8,
        WhatsAppSharingWeight = 9,
        ViberSharingWeight = 10,
        EmailSharingWeight = 11,
        SMSSharingWeight = 12,
        FacebookMessengerSharingWeight = 13,
        SnapChatSharingWeight = 14,
        StarterPlan_Name = 15,
        StarterPlan_Type = 16,
        StarterPlan_Value = 17,
        StarterPlan_Price = 18,
        StarterPlan_Validity = 19,
        StarterPlan_Unit = 20,

    }
    public enum settingsCategory
    {
        QueuingSettings = 1,
        QueuingSocialSharing = 2,
        StarterPlan = 3
    }

    public enum ePaymentTypes
    {
        CreditCardPayfort = 1,
        Shop = 2,
        CreditCardPayPal = 3,
        ApplePay = 4,
        COD = 5,
        KNet = 6

    }

    public enum ePaymentStatus
    {

        COMPLETED = 1,

        DECLINED = 2,
    }



    [Serializable]
    public enum PlanType
    {
        VOICE_LCL = 1,
        SMS_LCL = 2,
        DATA = 3,
        VOICE_INT = 4,
        SMS_INT = 5,
        DATA_ROM = 6,
        SMS_ROM = 7,
        VOICE_IN_ROM = 8,
        VOICE_OUT_ROM = 9,
        DATA_SOCIAL = 10,
        VOICE_ON_NET = 13,
        all = 0,
        VOICE_OUT_ROM_LOCAL = 15,
        VOICE_OUT_ROM_HOME = 16,
        VOICE_OUT_ROM_INT = 17,
        ANGHAMI = 18,
        STARZPLAY = 19,
        OSN = 25,
        UFC = 26,
        Discovery = 27,
        BluTV = 28,
        VOICE_FLEXI=29,
        STC = 35,

    }

    [Serializable]
    public enum PAYGPlanType
    {
        PAYG_VOICE_LCL = 1,
        PAYG_SMS_LCL = 2,
        PAYG_DATA = 3,
        PAYG_VOICE_INT = 4,
        PAYG_SMS_INT = 5,
        PAYG_DATA_ROM = 6,
        PAYG_SMS_ROM = 7,
        PAYG_VOICE_IN_ROM = 8,
        PAYG_VOICE_OUT_ROM = 9,
        PAYG_DATA_SOCIAL = 10
    }

    [Serializable]
    public enum RewnewalPlanType
    {
        [EnumMember]
        LocalMinutes = 1,
        [EnumMember]
        InternationalMinutes = 2,
        [EnumMember]
        LocalData = 3,
        [EnumMember]
        LocalSMS = 4,
        [EnumMember]
        InternationalSMS = 5,
        [EnumMember]
        RoamingSMS = 6,
        [EnumMember]
        RoamingData = 7,
        [EnumMember]
        RoamingMinutesIn = 8,
        [EnumMember]
        RoamingMinutesOut = 9
    }

    [Serializable]
    public enum OperationType
    {
        [EnumMember]
        ChangeNumber = 1,
        [EnumMember]
        MNPChangeNumber = 2,
        [EnumMember]
        VerificationOnly = 3,
        [EnumMember]
        LostSIM = 4,
        [EnumMember]
        ActivationSIM = 5,
        [EnumMember]
        SIMOnly = 6,
        [EnumMember]
        CustomerHasSIM = 7,
        [EnumMember]
        LostSIMAndReactivate = 8,
        [EnumMember]
        SimReplacement = 9,


    }

    [Serializable]
    [DataContract]
    public enum eScheduledActionHistory
    {
        [EnumMember]
        RequestTermination = 1,
        [EnumMember]
        CancelTermination = 2,
        [EnumMember]
        RequestHibernation = 3,
        [EnumMember]
        CancelHibernation = 4,
        [EnumMember]
        ResumePausedPlan = 5,
    }

    public enum VanityLevelId
    {
        [EnumMember]
        Free = 0,
        [EnumMember]
        Bronze = 1,
        [EnumMember]
        Silver = 2,
        [EnumMember]
        Gold = 3,
        [EnumMember]
        SilverPlus = 4,
        [EnumMember]
        Diamond = 6,
        [EnumMember]
        Platinum = 7,
    }


    [Serializable]
    [DataContract]
    public enum NumberManagementVanityLevelIds
    {
        [EnumMember]
        Free = 1,
        [EnumMember]
        Bronze = 2,
        [EnumMember]
        Silver = 3,
        [EnumMember]
        Gold = 4,
        [EnumMember]
        SilverPlus = 12,
        [EnumMember]
        Diamond = 13,
        [EnumMember]
        Platinum = 14,
    }


    [Serializable]
    [DataContract]
    public enum MonitoredProcesses
    {
        [EnumMember]
        resetPassword = 1,
        [EnumMember]
        changePassword = 2,
        [EnumMember]
        login = 3,
        [EnumMember]
        UpdateEamil = 4,
        [EnumMember]
        VerificationCode = 5,
        [EnumMember]
        CreditTransfer = 6,
        [EnumMember]
        SendOTPCodeToMSISDN = 7,
        [EnumMember]
        ResetPasswordOTP = 8,
        [EnumMember]
        ActivationOTP = 9,
        [EnumMember]
        MNP_OTP = 10,
        [EnumMember]
        CreatePassword = 11,
        [EnumMember]
        SIMDeactivation = 12,
        [EnumMember]
        FamilyMNP = 13,
        [EnumMember]
        AddFriend = 14,
        [EnumMember]
        InternationalCreditTransfer = 15,
        [EnumMember]
        SIMEligibility = 16,
        [EnumMember]
        SimReplacement = 17,
        [EnumMember]
        SignupUserContact = 18,
        [EnumMember]
        ChangePlan = 19,
        [EnumMember]
        SetEmailAndPassword = 20,
        [EnumMember]
        TwoFactorAuthentication = 21,
        [EnumMember]
        NumberSwitcher = 22,
        [EnumMember]
        Family = 23,
        [EnumMember]
        Complaints = 24,
        [EnumMember]
        RegisterToSC = 25,
        [EnumMember]
        SwitchSimReplacement = 26,
        [EnumMember]
        CreditLimit = 27,
        [EnumMember]
        MigrateToPostpaid = 28,
        [EnumMember]
        ChangePostPaidPlan = 29,
    }

    [Serializable]
    [DataContract]
    public enum eAction
    {
        [EnumMember]
        Cancel = 1,
        [EnumMember]
        Schedule = 2,
    }

    [Serializable]
    [DataContract]
    public enum eAutoRenewalScheduledActions
    {
        [EnumMember]
        Suspend = 1,
        [EnumMember]
        Hibernate = 2,
        [EnumMember]
        CancelSchedule = 2,
    }

    [Serializable]
    [DataContract]
    public enum ServiceStatus
    {
        [EnumMember]
        Success = 1,
        [EnumMember]
        FailedPermanently = 2,
        [EnumMember]
        FailedTemporary = 3,
    }

    [Serializable]
    [DataContract]
    public enum eBusinessSettings
    {
        ListOfRecharges = 1,
        MinRechargeAmount = 2,
        MaxRechargeAmount = 3,
        DataPayAsYouGoRates = 4,
        CCexpirydayofmonthcheck = 5,
        ValidationrulesforSIMcardcode = 6,
        ListOfAutoRecharges = 7,
        AutoRechargeTrigger = 8,
        MaxSpendLimit = 9,
        MinSpendLimit = 10,
        DefaultSubscriptions = 11,
        SupportEmailSubject = 12,
        SuppertEmailAddress = 13,
        SupportEmailBody = 14,
        ID_Verification_Expiry_Hours = 15,
        free_balance_value = 16,
        free_balance_flag = 17,
        DataPayAsYouGoUnits = 18,
        LocalPayAsYouGoUnits = 19,
        LocalPayAsYouGoRates = 20,
        SMSPerMinuteRating = 21,
        VoucherLength = 22,
        MNCCode = 23,
        MNCCodeSearchKey = 24,
        ShowVoucher = 25,
        EnableDataPayAsYouGo = 26,
        EnableVideoVerificationiOS = 27,
        EnableVideoVerificationAndroid = 28,
        EnableMNP = 29,
        EnableDataDoubling = 30,
        DefaultSelectedPlan = 31,
        EnableStoreLocator = 32,
        DefaultAutorechargeValue = 33,
        DefaultAutorechargeTrigger = 34,
        IsOfferActive = 35,
        EnablePromoCodeFeature = 36,
        MinPromoCodeLength = 37,
        MaxPromoCodeLength = 38,
        EnableVFF = 39,
        DeliveryTimeFrom = 40,
        DeliveryTimeTo = 41,
        EnableDeliveryTimeCheck = 42,
        PausePlanFee = 43,
        SignupSupportNumber = 44,
        ForceIDUploadInSignUp = 45,
        EnableNPS,
        MinCustomerAge,
        MinRecurringPaymentAge,
        EnableRecurringPaymentAgeCheck

    }

    public enum ePaymentMethodServiceType
    {
        AutomaticRecharge,
        Recharge,
        Plans,
        Booster,
        Roaming,
        HibernateCharge,
        Other,
        CreditTransfer,
        DataTransfer
    }

    public enum ePaymentGatewayMethodServiceType
    {
        [Description("NumberBooking")]
        NumberBooking = 1,
        [Description("WalletRecharge")]
        OneTimeRecharge = 2,
        [Description("WalletRecharge")]
        RecurrentRecharge = 3,
        [Description("WalletRecharge")]
        ThresholdRecharge = 4,
        [Description("subscribBilling")]
        subscribBilling = 5,
        [Description("PayPostPaidBill")]
        PayPostPaidBill = 6,
        [Description("IncreaseCreditLimit")]
        IncreaseCreditLimit = 7,
        [Description("VerifyCC")]
        VerifyCC = 8,
        [Description("ExchangePricePlan")]
        ExchangePricePlan = 9,
        [Description("WalletRecharge")]
        TOPUP = 10,
        [Description("PlanSubscription")]
        PLAN_SUBSCRIPTION = 11,
        [Description("Payment_Verification")]
        Payment_Verification = 12,
        [Description("NumbeChangeFee")]
        NumbeChangeFee = 13,
        [Description("SIMChangeFee")]
        SIMChangeFee = 14,
        [Description("CancellationDeliveryFees")]
        CancellationDeliveryFees = 15,
        [Description("SubscribeBooster")]
        SubscribeBooster = 16,
        [Description("SubscribeRoaming")]
        SubscribeRoaming = 17,
        [Description("SubscribeResumePlan")]
        SubscribeResumePlan = 18,
        [Description("RetryRenewal")]
        RetryRenewal = 19,
        [Description("PLAN_RENEWAL")]
        PLAN_RENEWAL = 20,
        [Description("REFUND")]
        REFUND = 21,
        [Description("BOOSTER")]
        BOOSTER = 22,
        [Description("ROAMING")]
        ROAMING = 23,
        [Description("RESUME_PLAN")]
        RESUME_PLAN = 24,
        [Description("VOIP_SUBSCRIPTION")]
        VOIP_SUBSCRIPTION = 25,
        [Description("VOIP_RENEWAL")]
        VOIP_RENEWAL = 26,
        [Description("PAUSE_PLAN")]
        PAUSE_PLAN = 27,
        [Description("VOUCHER_RECHARGE")]
        VOUCHER_RECHARGE = 28,
        [Description("NETFLIX")]
        NETFLIX = 29,
        [Description("POS_PAYMENT")]
        POS_PAYMENT = 30,
        [Description("ACCOUNT_DEPOSIT")]
        ACCOUNT_DEPOSIT = 31,
        [Description("Wallet Recharge")]
        EXTRAS_TOPUP = 32,
        [Description("SIMCost")]
        SIM_PRICE = 33,
        [Description("VanityNumber")]
        VANITY_NUMBER = 34,
        [Description("FamilyAllowance")]
        FAMILY_ALLOWANCE = 35,
        [Description("FamilyNumber")]
        FAMILY_NUMBER = 36,
        [Description("ChildSubscription")]
        ChildSubscription = 37,
        [Description("DevicePrice")]
        DEVICE_PRICE = 38,
        [Description("ESIM_PRICE")]
        ESIM_PRICE = 39,
        [Description("QUICK_RECHARGE")]
        QUICK_RECHARGE = 40

    }
    public enum ePaymentMethod
    {
        Voucher,
        CreditTransfer,
        CreditCard,
        Balance
    }

    public enum AccountStatus
    {
        Active = 1,
        Terminated = 2,
        AccountRecovery = 3,
        AccountRecoveryWithNewSIMActivation = 4,
    }


    public enum UIGroupingKey
    {
        Paid,
        Spent,
        Received
    }

    [Serializable]
    [DataContract]
    public enum ePromotionCategory
    {
        [EnumMember]
        None = 0,
        [EnumMember]
        AmountDiscount = 1,
        [EnumMember]
        PercentDiscount = 2,
        [EnumMember]
        FreePlan = 3,
        [EnumMember]
        CashBack = 4

    }

    [Serializable]
    [DataContract]
    public enum IdentityImageType
    {
        [EnumMember]
        SignatureOnID = 1,
        [EnumMember]
        FrontPageDocument = 2,
        [EnumMember]
        BackPageDocument = 3,
        [EnumMember]
        UserSignature = 4
    }

    [Serializable]
    [DataContract]
    public enum IdentityProvider
    {
        [EnumMember]
        OCR = 1,
        [EnumMember]
        PACI = 2,
    }

    public enum ereplacementOperation
    {
        SIM,
        eSIM
    }

    public static class SREPaymentActions
    {
        public const string DirectSubscribe = "directsubscribe";
        public const string Subscribe = "subscribe";
        public const string Renew = "renew";
        public const string HibernateCharge = "hibernate charge";
        public const string PauseCharging = "pausecharging";
        public const string Resume = "resume";
        public const string AutoResume = "autoresume";
        public const string autoRenew = "autorenew";
        public const string ActivateChangedPlanWithRefund = "activatechangedplanwithrefund";
        public const string EarlyRenew = "earlyrenew";
        public const string SupportRenew = "supportrenew";


    }

    public static class ExtensionMethods
    {
        public static List<int> ToIntegerList(this String str)
        {
            List<int> intList = new List<int>();
            if (!string.IsNullOrEmpty(str))
            {
                string[] strList = str.Split(',');

                for (int i = 0; i < strList.Length; i++)
                {
                    intList.Add(Int32.Parse(strList[i].Trim()));
                }
            }
            return intList;
        }


        public static List<double> ToDoubleList(this String str)
        {
            string[] strList = str.Split(',');
            List<double> DoubleList = new List<double>();

            for (int i = 0; i < strList.Length; i++)
            {
                DoubleList.Add(double.Parse(strList[i].Trim()));
            }

            return DoubleList;
        }

        public static List<string> ToStringList(this String str)
        {
            List<string> stringList = new List<string>();
            if (!string.IsNullOrEmpty(str))
            {
                string[] strList = str.Split(',');


                for (int i = 0; i < strList.Length; i++)
                {
                    stringList.Add(strList[i].Trim());
                }

            }
            return stringList;
        }

        public static List<string> ToStringListwithSpecialChar(this String str)
        {
            List<string> stringList = new List<string>();
            if (!string.IsNullOrEmpty(str))
            {
                string[] strList = str.Split('-');
                for (int i = 0; i < strList.Length; i++)
                {
                    stringList.Add(strList[i].Trim());
                }
            }
            return stringList;
        }



        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }

        public static IQueryable<TSource> DistinctBy<TSource, TKey>(this IQueryable<TSource> source, Expression<Func<TSource, TKey>> keySelector)
        {
            return source.GroupBy(keySelector).Select(x => x.FirstOrDefault());
        }




    }




}

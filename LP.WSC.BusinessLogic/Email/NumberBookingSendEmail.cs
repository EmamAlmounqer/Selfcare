using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using LP.WSC.BusinessLogic.Modules.NumberBooking;

namespace LP.WSC.BusinessLogic.SendEmail
{
    public class NumberBookingSendEmail
    {
        #region =============== Members ================

        private string htmlpathEn = ConfigurationManager.AppSettings.Get(@"htmlpathEn");
        private string htmlpathAr = ConfigurationManager.AppSettings.Get(@"htmlpathAr");
        private string TamplatepathServer = ConfigurationManager.AppSettings.Get(@"TamplatepathServer");
        private string TamplatepathLocal = ConfigurationManager.AppSettings.Get(@"TamplatepathLocal");
        private string ImagePath = ConfigurationManager.AppSettings.Get(@"ImagesPath");
        private string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        private string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        private string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        private string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");
        private string SENDER_EMAIL = ConfigurationManager.AppSettings.Get("EMAIL_SENDER_Address");
        private string SubjectArabic = ConfigurationManager.AppSettings.Get("EMAIL_SUBJECT_AR");
        private string SubjectEnglish = ConfigurationManager.AppSettings.Get("EMAIL_SUBJECT_EN");

        #endregion =============== Members ================

        #region ======== Send Confirmation Email =======

        public void SendConfirmationEmail(string MSISDN)
        {
            #region ============== declare variable =============

            string Name = String.Empty;
            string ID = String.Empty;
            string NumberBookingCode = String.Empty;
            string NMSISDN = String.Empty;
            string MailTo = String.Empty;
            string lang = String.Empty;
            string Subject = SubjectEnglish;
            string Price = String.Empty;
            int VanityId = 0;
            bool isPaymentAtShop = false;
            string expiryPeriod = "";
  
            #endregion ============== declare variable =============

            #region ======== Get data And fill in variable ======

            VanityLevels vanitylevels = null;
            bool requiredDelivery = false;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(n => n.BookedNumber == MSISDN && (n.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.commit || n.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.CommitedWaitingPayment));
                if (bookedNumbers == null) throw new Exception("there is no bookedNumbers with msisdn = +"+MSISDN);
                requiredDelivery = db.ShipmentDetails.Any(n => n.Booked_Numbers.BookedNumber == MSISDN && (n.Booked_Numbers.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.commit || n.Booked_Numbers.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.CommitedWaitingPayment) && !n.IsSend);
                Name = bookedNumbers.Name;
                ID = bookedNumbers.IDNumber;
                NumberBookingCode = bookedNumbers.NumberBookingCode;
                Price = bookedNumbers.VanityLevels.Price.ToString();
                NMSISDN = MSISDN;
                MailTo = bookedNumbers.Email;
                lang = bookedNumbers.Language.ToLower();
                VanityId = (int)bookedNumbers.VanityLevelId;
                vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == bookedNumbers.VanityLevelId);
                isPaymentAtShop = bookedNumbers.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.CommitedWaitingPayment ? true : false;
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
                Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD)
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
                            TamplatePath += "EnFree";
                        break;

                    case (int)VanityLevel.Special:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Special_En_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Special_En_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "EnSilver";
                            else TamplatePath += "EnWaitingSpecial";
                        }
                        break;
                    case (int)VanityLevel.ClassicSilver:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Classic_Silver_En_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Classic_Silver_En_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "EnSilver";
                            else TamplatePath += "EnWaitingClassicSilver";
                        }
                        break;
                    case (int)VanityLevel.Silver:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Silver_En_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Silver_En_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "EnSilver";
                            else TamplatePath += "EnWaitingSilver";
                        }
                        break;
                    case (int)VanityLevel.Gold:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Gold_En_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Gold_En_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "EnGold";
                            else TamplatePath += "EnWaitingGold";
                        }
                        break;
                    default:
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
                        TamplatePath += "ArFree";
                        break;
                    case (int)VanityLevel.Special:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Special_Ar_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Special_Ar_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "ArSilver";
                            else TamplatePath += "ArWaitingSpecial";
                        }
                        break;
                    case (int)VanityLevel.Silver:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Silver_Ar_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Silver_Ar_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "ArSilver";
                            else TamplatePath += "ArWaitingSilver";
                        }
                        break;
                    case (int)VanityLevel.ClassicSilver:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Classic_Silver_Ar_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Classic_Silver_Ar_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "ArSilver";
                            else TamplatePath += "ArWaitingClassicSilver";
                        }
                        break;
                    case (int)VanityLevel.Gold:
                        if (requiredDelivery)
                        {
                            if (!isPaymentAtShop) TamplatePath += "Confirmation_Gold_Ar_Credit_Card_RequiredDelivery";
                            else TamplatePath += "Confirmation_Gold_Ar_COD_RequiredDelivery";
                        }
                        else
                        {
                            if (!isPaymentAtShop) TamplatePath += "ArGold";
                            else TamplatePath += "ArWaitingGold";
                        }
                        break;
                    default:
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

            NMSISDN = "0" + NMSISDN.Substring(3);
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
            Replace("[ActivationCode]", NumberBookingCode).
            Replace("[Name]", Name).
            Replace("[Days]", expiryPeriod).
            Replace("[Amount]", Price!=string.Empty?Convert.ToDecimal(Price).ToString("#####.##"):string.Empty);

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
                objSmtpClient.Send(mail);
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
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(n => n.BookedNumber == MSISDN && (n.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.commit || n.ReservationStatus == (int)LP.WSC.DataContracts.ReservationType.CommitedWaitingPayment));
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
                Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD)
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

            NMSISDN = "0" + NMSISDN.Substring(3);
        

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
                objSmtpClient.Send(mail);
            }
            catch (Exception ex)
            {
                LPLogger.Information("6-Email To: " + mailto + Environment.NewLine + ex);
            }

            #endregion ================= Send Email ================
        }

        #endregion ========= Resend Booking Codes Email ============

        #region ==============Interval Function ================
        public string Intervalfun(string resarvationPeriod)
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
    }
}
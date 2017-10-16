//**************************************************************************************//
//*Class Name    :  SmsOperation.cs                                                  *//
//*Created By    :  Osama alkhalaf [abu zaid]                                          *//
//*Creation Date  :  15/04/2015                                                        *//
//*Comment       : SmsOperation to send batch of sms                                 *//
//**************************************************************************************//
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using LP.Core.Utilities.Logging;
using ReminderDb;
using ReminderAlertEmailAndSms.clientNumberBookingProxy;
using ReminderAlertEmailAndSms.SMSGateway;

namespace ReminderAlertEmailAndSms
{

    public enum SMSMessageType
    {
        Normal = 0,
        Flash = 1
    }
    public enum SMSMessagePriority
    {
        High = 0,
        Normal = 1,
        Low = 2
    }
    public enum eTransactionStatus
        {
            Waiting = 0,
            Sent = 1,
            Canceled = 2,
            Failed = 3,
        Expired = 4
        }
    public class SmsOperation : IDisposable
    {
      
        #region Private Member

        public SmsOperation()
        {
            this.Db = new ReminderAlertsSchedulerEntities();
            this.AllSmsTemplateses = Db.SMS_Templates.ToList();
        }

        private static readonly int NumberOfRecord = Convert.ToInt32(GetValue("numberofrecord"));
        private string countrycode = GetValue("countrycode");
        public string oneDayAr = GetValue("oneDayAr");
        public string graterThanTenDaysAr = GetValue("graterThanTenDaysAr");
        public string LessThanTenDaysAr = GetValue("LessThanTenDaysAr");


        private static readonly string _from = GetValue("fromsms");

        public ReminderAlertsSchedulerEntities Db { get; set; }

        public List<SMS_Templates> AllSmsTemplateses { get; set; }

        public SMS_Templates Template { get; set; }

        private List<SMS_Transactions> SmsTransactionses { get; set; }

        public List<string> ListOfEmsisdn { get; set; }

        public List<List<string>> ListOfParaStrings { get; set; }

        private void PreperingData()
        {
            string ArDays = string.Empty;
            string currentMSISDN = string.Empty;
            var finaList = new List<List<string>>();
            var lstmsisdn = new List<string>();
            this.SmsTransactionses = Db.SMS_Transactions.Where(x => x.StatusID == (int)eTransactionStatus.Waiting && x.SMS_Template_Id == Template.ID).Take(NumberOfRecord).ToList();
            using (var client = new NumberBookingProxyClient())
            {
                // finaList.AddRange(from a in this.SmsTransactionses where a != null select client.GetReservationByBookedNumberID(Convert.ToInt32(a.BookedNumber_ID)) into result select new List<string> {result..Subtract(DateTime.Now) });
                foreach (var smsTrancation in SmsTransactionses)
                {
                    if (smsTrancation != null)
                    {
                        var numberBookingObj = client.GetReservationByBookedNumberID(Convert.ToInt32(smsTrancation.BookedNumber_ID));
                        if (smsTrancation.ExpiryDate.Value <= DateTime.Now)
                        {
                            smsTrancation.StatusID = (int)eTransactionStatus.Expired;
                            smsTrancation.UpdateDate = DateTime.Now;
                            Db.SaveChanges();
                        }
                        else if ((numberBookingObj.ReservationStatus != 3 && numberBookingObj.ReservationStatus != 5) || numberBookingObj.BookingStatus == 1 ||
                            numberBookingObj.BookingExpiryDate != smsTrancation.NumberBookingExpiryDate)
                        {
                            smsTrancation.StatusID = (int)eTransactionStatus.Canceled;
                            smsTrancation.UpdateDate = DateTime.Now;
                            Db.SaveChanges();
                        }
                        else
                        {
                             currentMSISDN = numberBookingObj.CurrentMSISDN.TrimStart('0');
                            if (currentMSISDN.Length == 9)
                                currentMSISDN = countrycode + currentMSISDN;
                            else if (currentMSISDN.Length == 10 && currentMSISDN.StartsWith("0"))
                                currentMSISDN = countrycode + currentMSISDN.Substring(1, 9);

                            lstmsisdn.Add(currentMSISDN);
                            if (smsTrancation.NumberBookingExpiryDate != null)
                            {
                                if (numberBookingObj.Language.ToLower() == "ar")
                                {
                                    if (Math.Round(smsTrancation.NumberBookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays) > 10)
                                    {
                                        ArDays = graterThanTenDaysAr;
                                    }
                                    else
                                    {
                                        if (Math.Round(smsTrancation.NumberBookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays) == 1)
                                        {
                                            ArDays = oneDayAr;
                                        }
                                        else
                                        {
                                            ArDays = LessThanTenDaysAr;
                                        }
                                    }
                                    finaList.Add(
                                   new List<string>
                                        {
                                         Math.Round(smsTrancation.NumberBookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays).ToString() + " " + ArDays 
                                        });
                                }
                                else
                                {
                                    finaList.Add(
                                 new List<string>
                                        {
                                            Math.Round(smsTrancation.NumberBookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays).ToString()
                                        });
                                }
                            }
                        }
                    }
                }
                this.ListOfEmsisdn = lstmsisdn;
                this.ListOfParaStrings = finaList;
            }
        }

        private string From { get { return _from; } }

        public List<bool> ResultOfBatch { get; set; }

        #endregion

        public void SendSmsBatch()
        {
            using (var client = new SMSGatewayExtServiceClient())
            {
                foreach (var item in this.AllSmsTemplateses)
                {
                    this.Template = item;
                    PreperingData();
                    if (this.ListOfEmsisdn.Count>0)
                    {
                        //LPLogger.Information(" SendSMSBatchWithTemplateName starting  internal....................this.Template.TemplateKey" + this.Template.TemplateKey + "ListOfParaStrings" + ListOfParaStrings.Count + " this.ListOfEmsisd ");
                        this.ResultOfBatch = client.SendSMSBatchWithTemplateName((int)SMSMessagePriority.High, (int)SMSMessageType.Normal, this.From, this.ListOfEmsisdn, this.Template.TemplateKey, ListOfParaStrings);
                        //LPLogger.Information(" ResultOfBatch :: " + ResultOfBatch.Count + " ResultOfBatch" + ResultOfBatch[0].ToString());
                        SetSmsTransactioAsSent();
                        //LPLogger.Information(" SendSMSBatchWithTemplateName end ....................");
                    }
                }

            }

        }

        private void SetSmsTransactioAsSent()
        {
            for (int i = 0; i < this.ResultOfBatch.Count; i++)
            {
                SmsTransactionses[i].StatusID = this.ResultOfBatch[i] == true ? (int)eTransactionStatus.Sent : (int)eTransactionStatus.Failed;
                SmsTransactionses[i].UpdateDate = DateTime.Now;
                this.Db.SaveChanges();

            }
        }

        #region Method :: GetValue

        private static string GetValue(string key)
        {
            var value = ConfigurationManager.AppSettings.Get(key);
            if (value == null)
            {
                value = string.Empty;
                LPLogger.Error(string.Format("cant find key in web config with key name is : <<{0}>>", key));
            }
            return value;
        }

        #endregion

        #region Method :: Dispose
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
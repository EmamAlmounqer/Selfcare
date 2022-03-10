//**************************************************************************************//
//*Class Name    :  EmailOperation.cs                                                  *//
//*Created By    :  Osama alkhalaf [abu zaid]                                          *//
//*Creation Date  :  15/04/2015                                                        *//
//*Comment       : EmailOperation to send batch of email                               *//
//**************************************************************************************//

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;
//using Mandrill;
using ReminderAlertEmailAndSms.clientNumberBookingProxy;
using ReminderDb;

namespace ReminderAlertEmailAndSms
{
    public class EmailOperation : IDisposable
    {
        public EmailOperation()
        {
            this.Db = new ReminderAlertsSchedulerEntities();
            this.AllEmailTemplateses = Db.Email_Templates.ToList();

        }


        public string ToEmail { get; set; }
        public string FromEmail { get { return _FromEmail; } }
        public string FromName { get { return _FromName; } }
        public string Subject { get { return _Subject; } }
        public string CountryCode { get { return _CountryCode; } }

        public ReminderAlertsSchedulerEntities Db { get; set; }

        private List<Email_Templates> AllEmailTemplateses { get; set; }

        public Email_Templates Template { get; set; }

        public List<Email_Transactions> ListOfEmailTransaction { get; set; }

    //    public List<EmailAddress> ListOfEmailAddresses { get; set; }

        public List<int?> ListOfNumberBooking
        {

            get
            {
                return this.ListOfEmailTransaction.Select(x => x.BookedNumber_ID).ToList();
            }
        }

        //public EmailMessage EmailMessage { get; set; }

        //public EmailMessage EmailMessageWhithTemplateContent
        //{
        //    get
        //    ;
        //    set;
        //}

    //    public Task<List<EmailResult>> ResultOfBatch { get; set; }

        public void SendBatch()
        {

        //    var manDrill = new MandrillApi(ApiKey);
            foreach (var item in this.AllEmailTemplateses)
            {
                this.Template = item;
             //   this.EmailMessageWhithTemplateContent = 
                try
                {
                    PrepareEmailTemplate();
                }
                catch (Exception ex)
                {
                    LPLogger.Error("Exception while send email using Notification Engine ex=" + ex.ToString());
                }
                //if (this.ListOfEmailTransaction.Count > 0)
                //{
              //      ResultOfBatch = manDrill.SendMessageAsync(this.EmailMessageWhithTemplateContent, this.Template.TemplateKey, null);
                        
              //  }
                //   var resultOfBatchObj = manDrill.SendMessage(this.EmailMessageWhithTemplateContent, this.Template.TemplateKey, null);


            }
        }

        private void PrepareEmailTemplate()
        {

            //var ListOfEmailTransactionBefore = this.Db.Email_Transactions.Where(x => x.StatusID == (int)eTransactionStatus.Waiting && x.Email_Template_Id == Template.ID).OrderBy(x => x.CreationDate).Take(NumberOfRecord).ToList();
            this.ListOfEmailTransaction = this.Db.Email_Transactions.Where(x => x.StatusID == (int)eTransactionStatus.Waiting && x.Email_Template_Id == Template.ID ).OrderBy(x => x.CreationDate).Take(NumberOfRecord).GroupBy(grp => grp.ToEmail).Select(g => g.OrderBy(x => x.ID).FirstOrDefault()).ToList();
            //this.ListOfEmailAddresses = new List<EmailAddress>();
           // this.EmailMessage = new EmailMessage { to = ListOfEmailAddresses, from_email = FromEmail, subject = Subject , from_name = FromName };
            using (var client = new NumberBookingProxyClient())
            {
                var listOfEmailTransaction = this.ListOfEmailTransaction;
                foreach (var emailTansaction in listOfEmailTransaction)
                {
                   
                    var numberBookingObj = client.GetReservationByBookedNumberID(Convert.ToInt32(emailTansaction.BookedNumber_ID));
                    if (emailTansaction.ExpiryDate.Value <= DateTime.Now)
                    {
                        emailTansaction.StatusID = (int)eTransactionStatus.Expired;
                        emailTansaction.UpdateDate = DateTime.Now;
                        Db.SaveChanges();
                    }
                    else if ((numberBookingObj.ReservationStatus != 3 && numberBookingObj.ReservationStatus != 5) || numberBookingObj.BookingStatus == 1 || numberBookingObj.BookingExpiryDate != emailTansaction.NumberBookingExpiryDate)
                    {
                        
                        emailTansaction.StatusID = (int)eTransactionStatus.Canceled;
                        emailTansaction.UpdateDate = DateTime.Now;
                        Db.SaveChanges();
                     
                    }
                    else
                    {
                      
                        //ListOfEmailAddresses.Add(new EmailAddress
                        //{
                        //    email = numberBookingObj.Email
                        //    ,
                        //    name = numberBookingObj.Name
                        //});

                        //EmailMessage.AddRecipientVariable(numberBookingObj.Email, "VMNUMBER", numberBookingObj.BookedNumber.Replace(CountryCode, "0"));
                        //this.EmailMessage.AddRecipientVariable(numberBookingObj.Email, "ACTIVATION", numberBookingObj.NumberBookingCode);
                        //this.EmailMessage.AddRecipientVariable(numberBookingObj.Email, "FNAME", numberBookingObj.Name);
                        //if (numberBookingObj.BookingExpiryDate != null)
                        //    this.EmailMessage.AddRecipientVariable(numberBookingObj.Email, "DAYS", Math.Round(numberBookingObj.BookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays).ToString());



                         bool result=false;
                        using (NotificationEngineProxy.LPNotificationClient notificationClient = new NotificationEngineProxy.LPNotificationClient())
                        {
                            NotificationEngineProxy.NotificationMessage message = new NotificationEngineProxy.NotificationMessage();
                            message.NotificationType = NotificationEngineProxy.NotificationType.Email;
                            message.EmailMessage = new NotificationEngineProxy.EmailContant();
                            message.EmailMessage.From = FromEmail;
                            message.EmailMessage.Subject = Subject;
                            message.EmailMessage.TemplateName = Template.TemplateKey;
                            message.EmailMessage.To = new string[] { numberBookingObj.Email };
                            message.EmailMessage.TemplateParam = new NotificationEngineProxy.EmailTemplateParam[] { 
                                new NotificationEngineProxy.EmailTemplateParam { Name = "VMNUMBER", Value = numberBookingObj.BookedNumber.Replace(CountryCode, "0") },
                                new NotificationEngineProxy.EmailTemplateParam { Name = "ACTIVATION", Value = numberBookingObj.NumberBookingCode },
                                new NotificationEngineProxy.EmailTemplateParam { Name = "FNAME", Value = numberBookingObj.Name },
                                new NotificationEngineProxy.EmailTemplateParam { Name = "DAYS", Value = Math.Round(numberBookingObj.BookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays).ToString()}                        
                            };
                            result = notificationClient.SendNotification(message);
                        }

                        if (result)
                        {
                            emailTansaction.StatusID = (int)eTransactionStatus.Sent;
                            emailTansaction.UpdateDate = DateTime.Now;
                            Db.SaveChanges();
                        }
                        else
                        {
                            LPLogger.Information("the Notification Engine is not send Email for this BookedNumberID=" + numberBookingObj.UserBookedNumberId.ToString() +"at DateTime="+DateTime.Now.ToString());
                        }
   
                    }
                }
            }
          //  return this.EmailMessage;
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

        private static readonly string ApiKey = GetValue("apikey");

        private static readonly int NumberOfRecord = Convert.ToInt32(GetValue("numberofrecord"));

        private static readonly string _FromEmail = GetValue("fromEmail");

        private static readonly string _FromName = GetValue("fromName");

        private static readonly string _Subject = GetValue("Emailsubject");

        private static readonly string _CountryCode = GetValue("countrycode");

        private static readonly string empty = GetValue("Emailsubject");

        #region Method :: Dispose
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
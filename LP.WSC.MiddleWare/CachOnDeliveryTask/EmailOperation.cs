using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.DataAccess;
using Mandrill;

namespace CachOnDeliveryTask
{
    public class EmailOperation
    {

        private static string ApiKey = ConfigurationManager.AppSettings.Get("apikey");

        private static int NumberOfRecord = Convert.ToInt32(ConfigurationManager.AppSettings.Get("numberofrecord"));

        private static readonly string FromEmail = ConfigurationManager.AppSettings.Get("fromEmail");

        private static readonly string FromName = ConfigurationManager.AppSettings.Get("fromName");

        private static readonly string Subject = ConfigurationManager.AppSettings.Get("Emailsubject");

        private static readonly string CountryCode = ConfigurationManager.AppSettings.Get("countrycode");

        private static readonly string empty = ConfigurationManager.AppSettings.Get("Emailsubject");

        public EmailMessage PrepareEmailTemplate(ShipmentDetails ShipmentDetailsObj)
        {

            //var ListOfEmailTransactionBefore = this.Db.Email_Transactions.Where(x => x.StatusID == (int)eTransactionStatus.Waiting && x.Email_Template_Id == Template.ID).OrderBy(x => x.CreationDate).Take(NumberOfRecord).ToList();
            //  this.ListOfEmailTransaction = this.Db.Email_Transactions.Where(x => x.StatusID == (int)eTransactionStatus.Waiting && x.Email_Template_Id == Template.ID).OrderBy(x => x.CreationDate).Take(NumberOfRecord).GroupBy(grp => grp.ToEmail).Select(g => g.OrderBy(x => x.ID).FirstOrDefault()).ToList();
            // this.ListOfEmailAddresses = new List<EmailAddress>();
            // var ListOfEmailTransaction = ShipmentDetailsList.Where(x => x.Booked_Numbers.VanityLevels.Id == 1).OrderBy(x => x.CreationDate);

            // List<EmailAddress> ListOfEmailAddresses = new List<EmailAddress>();
            EmailMessage emailMessage = new EmailMessage { to = new List<EmailAddress> { new EmailAddress { email = ShipmentDetailsObj.Booked_Numbers.Email } }, from_email = FromEmail, from_name = FromName, subject = Subject };
            //ListOfEmailAddresses.Add(new EmailAddress
            //{
            //    email = ShipmentDetailsObj.Booked_Numbers.Email
            //    ,
            //    name = ShipmentDetailsObj.Booked_Numbers.Name
            //});
            emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "VMNUMBER", ShipmentDetailsObj.Booked_Numbers.BookedNumber.Replace(CountryCode, "0"));
            emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "ACTIVATION", ShipmentDetailsObj.Booked_Numbers.NumberBookingCode);
            emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "NAME", ShipmentDetailsObj.Booked_Numbers.Name);
            emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "ORDER", ShipmentDetailsObj.ID.ToString());
            if (ShipmentDetailsObj.Address != null)
                emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "ADDRESS", ShipmentDetailsObj.Address);
            if (ShipmentDetailsObj.Landmark != null)
                emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "LANDMARK", ShipmentDetailsObj.Landmark);
            if (ShipmentDetailsObj.BuildingNumber == null || ShipmentDetailsObj.BuildingNumber == string.Empty)
            {
                emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "BULIDINGNUMBER","-");
            }
            else
            {
                emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "BULIDINGNUMBER", ShipmentDetailsObj.BuildingNumber == string.Empty ? "-" : ShipmentDetailsObj.BuildingNumber);
            }
                if (ShipmentDetailsObj.Booked_Numbers.CurrentMSISDN != null)
                emailMessage.AddRecipientVariable(ShipmentDetailsObj.Booked_Numbers.Email, "CURRENTMSISDN", ShipmentDetailsObj.Booked_Numbers.BookedNumber);
            return emailMessage;
        }

        public void SendBatch(EmailMessage EmailMessageWhithTemplateContent, string TemplateKey)
        {
         

                var manDrill = new MandrillApi(ApiKey);
                //Task.Factory.StartNew(() =>
                //{
                //    var result = manDrill.SendMessage(EmailMessageWhithTemplateContent, TemplateKey, null);
                //    int x = 0;
                //});
             var result = manDrill.SendMessage(EmailMessageWhithTemplateContent, TemplateKey, null);
            //   var resultOfBatchObj = manDrill.SendMessage(this.EmailMessageWhithTemplateContent, this.Template.TemplateKey, null);
        }
    }
}


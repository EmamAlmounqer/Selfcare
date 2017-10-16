using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.UpdateEmail
{
    public class UpdateEmail
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();

        public int UpdateEmailRequest(string newEmail)
        {
            string verficationCode = string.Empty;
            Registration reg;
            RegexUtilities regUtil = new RegexUtilities();
            if (!regUtil.IsValidEmail(newEmail))
            {
                return -3;
            }
            using (WSCEntities db = new WSCEntities())
            {
                reg = db.Registration.FirstOrDefault(p => p.Email == newEmail);
                if (reg != null)
                {
                    return 1;//the new email already exists
                }
                int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegId && x.IsActive);
                DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();

                UpdateEmailRequest ExistVerification = db.UpdateEmailRequest.OrderByDescending(p => p.CodeExpiryDate).FirstOrDefault(p => p.RegId == RegId && p.RegId != 0 && p.CodeExpiryDate > DateTime.Now);
                if (ExistVerification != null)
                {
                    ExistVerification.NewEmail = newEmail;
                    db.SaveChanges();
                }
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    UpdateEmailRequest verficationTbl = (new UpdateEmailRequest
                    {
                        Code = verficationCode,
                        Email = registration.Email,
                        NewEmail = newEmail,
                        RegId = RegId,
                        RequestDate = DateTime.Now,
                        CodeExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                    });
                    db.UpdateEmailRequest.Add(verficationTbl);
                    db.SaveChanges();
                }

                List<@params> param = new List<@params>();
                param.Add(new @params { key = "email", value = registration.Email });
                param.Add(new @params { key = "code", value = verficationCode });
                string Url = deepLinkingGeneration.GetDeepLinking("update_email", "update_email", param);
                string DeviceId = string.Empty;
                if (!string.IsNullOrEmpty(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                    DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                else
                {
                    if (reg != null && !string.IsNullOrEmpty(reg.DeviceId))
                        DeviceId = reg.DeviceId;
                }
                HttpClientContext.Add("URl_UpdateEmail_DP", Url);
                HttpClientContext.Add("NewEmail", newEmail);
                HttpClientContext.Add("OldEmail", registration.Email);
                HttpClientContext.Add("uniqueDeviceId", DeviceId);
                HttpClientContext.Add("SensitiveActionName", "Change Email");
                return 0;
            }
        }

        public static string GeneratePin()
        {
            Random generator = new Random();
            String r = generator.Next(0, 1000000).ToString("D6");
            return r;
        }

        public int ConfirmUpdateEmail(string code, string oldEmail)
        {
            using (WSCEntities db = new WSCEntities())
            {
                DataAccess.UpdateEmailRequest updateEmailRequest = db.UpdateEmailRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.Code == code && p.Registration.IsActive && p.Email == oldEmail);
                List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.Email == oldEmail).ToList();

                if (updateEmailRequest == null)
                {
                    return 1;//you must request Update Email first
                }
                else if (updateEmailRequest.CodeExpiryDate <= DateTime.Now)
                {
                    return 2;//the code is expired
                }
                else if (updateEmailRequest.Code != code)
                {
                    return 3;//invalid code
                }
                else
                {
                    Registration reg = db.Registration.FirstOrDefault(p => p.Email == oldEmail && p.IsActive);
                    if (reg == null)
                    {
                        return 4;//falied
                    }
                    reg.Email = updateEmailRequest.NewEmail;
                    updateEmailRequest.CodeExpiryDate = DateTime.Now.AddMinutes(-1);
                    updateEmailRequest.UpdateEmailDate = DateTime.Now;

                    foreach (var item in bookednumber)
                    {
                        item.Email = updateEmailRequest.NewEmail;
                    }
                    //update email in CAS and SRE
                    Core.Integration.CAS_ServicesIntegration CAS = new Core.Integration.CAS_ServicesIntegration();
                    Booked_Numbers ActiveNumber = bookednumber.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                    if (ActiveNumber != null)
                    {
                        CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, updateEmailRequest.NewEmail);
                    }

                    CommonSession.ClearSessionsDBExceptSessionID(updateEmailRequest.NewEmail, string.Empty);

                    db.SaveChanges();
                    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { contactid = reg.CustomerID, emailaddress = updateEmailRequest.NewEmail });
                    if (!string.IsNullOrWhiteSpace(reg.DeviceId))
                    {
                        if (!CommonUtilites.UpdateNotification(reg.ID, reg.DeviceId, "UpdateEmail"))
                        {
                            LP.Core.Utilities.Logging.LPLogger.Error("UpdateNotificationFailed,UpdateEmail");
                        }
                    }
                    return 0;
                }
            }
        }

        public bool CancelEmailRequest(string newEmail, out int code)
        {
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                var updateEmailRequest = db.UpdateEmailRequest.OrderByDescending(x => x.ID).FirstOrDefault(x => x.NewEmail == newEmail && x.Registration.ID == RegId);
                if (updateEmailRequest != null)
                {
                    updateEmailRequest.CodeExpiryDate = new DateTime(1999, 01, 01);
                    db.SaveChanges();
                    code = 0;
                    return true;
                }
                else
                {
                    code = -1;
                    return true;
                }
            }
        }
    }
}
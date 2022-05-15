using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using MailChimpHelper;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using VMKSAWSCWindowsHost;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.WindowsHost
{
    internal class NumberBooking : LP.Core.Utilities.IO.FileSystemWatcherService
    {

        private string ReservationCustomerNumber = ConfigurationManager.AppSettings.Get("RESERVATION_CUSTOMERNO");
        
        
        protected override string ServiceConfigurationName
        {
            get { return "NumberBookingThreadService"; }
        }

        protected override void Initialize()
        {
        }

        protected override void Deinitialize()
        {
        }

        protected override void ProcessFile(LP.Core.Utilities.IO.LPFileInfo lpFileInfo)
        {
        }

        #region Method :: PeriodicCheck

        protected override bool PeriodicCheck()
        {

            try
            {
                string BookedMSISDN = string.Empty;
                int responseCode = 0;
                using (WSCEntities context = new WSCEntities())
                {
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    List<Booked_Numbers> reservedNumbers =
                        context.Booked_Numbers/*.Include("Registration")*/.Where(
                            x =>
                                x.BookingExpiryDate < DateTime.Now &&
                               (x.ReservationStatus == (int)ReservationType.initial ||
                               x.ReservationStatus == (int)ReservationType.InitialToChangeNumber ||
                               x.ReservationStatus == (int)ReservationType.MNPInitial
                              || x.ReservationStatus == (int)ReservationType.commit
               ) &&
                x.BookingStatus == 0).Take(500).ToList();

                    foreach (Booked_Numbers number in reservedNumbers)
                    {
                        if (context.Booked_Numbers.Where(y => y.BookedNumber == number.BookedNumber && y.ReservationStatus == (int)ReservationType.commit).Count() <= 1)
                        {
                            BookedMSISDN = number.BookedNumber;
                            CancelReservationFree(context, number, BookedMSISDN, BookedMSISDN, out responseCode);
                        }
                        else
                        {
                            LPLogger.Error("there is more than one commit reservation for this  number==>" + number.BookedNumber);
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }

        }

        #endregion Method :: PeriodicCheck

        #region Method :: UnSubscribeEmail
        public void UnSubscribeEmail(Booked_Numbers booked_numbers)
        {
            try
            {
                SubscriberDetails subscriberDetails = new SubscriberDetails
                {
                    Email = booked_numbers.Email,
                    FirstName = booked_numbers.Name,
                    LastName = "",
                    VanityLevel = booked_numbers.VanityLevels.VanitLevel,
                    Province = booked_numbers.Province1.EnglishDescription,
                    ExistingPhoneNumber = booked_numbers.CurrentMSISDN,
                    VirginNumber = booked_numbers.BookedNumber,
                    ActivationCode = booked_numbers.NumberBookingCode,
                    Validity = booked_numbers.VanityLevels.Price > 0 ? "60" : "30",
                    ProvinceId = booked_numbers.Province.Value.ToString(),
                };

                //To Add Email into province 1
                MailChimpHelper.Helper.Unsubscribe(subscriberDetails);
            }
            catch (Exception ex)
            {

                LPLogger.Information(string.Format("this number {0} failed to UnSubscribeEmail", booked_numbers.BookedNumber));
                LPLogger.Error(ex);
            }

        }
        #endregion

        #region Method :: SubscribeEmail

        private void SubscribeEmail(Booked_Numbers booked_numbers)
        {
            try
            {
                SubscriberDetails subscriberDetails = new SubscriberDetails
                {
                    Email = booked_numbers.Email,
                    FirstName = booked_numbers.Name,
                    LastName = "",
                    VanityLevel = booked_numbers.VanityLevels.VanitLevel,
                    Province = booked_numbers.Province1.EnglishDescription,
                    ExistingPhoneNumber = booked_numbers.CurrentMSISDN,
                    VirginNumber = booked_numbers.BookedNumber,
                    ActivationCode = booked_numbers.NumberBookingCode,
                    Validity = booked_numbers.VanityLevels.Price > 0 ? "60" : "30",
                    ProvinceId = booked_numbers.Province.Value.ToString(),
                };

                //To Add Email into province 1
                MailChimpHelper.Helper.Subscribe(subscriberDetails);
            }
            catch (Exception ex)
            {
                LPLogger.Information(string.Format("this number {0} failed to send SubscribeEmail", booked_numbers.BookedNumber));
                LPLogger.Error(ex);
            }
        }

        #endregion Method :: SubscribeEmail

        #region Method :: CancelReservation

        private void CancelReservation(WSCEntities context, Booked_Numbers number, string BookedMSISDN1, string BookedMSISDN2, out int responseCode)
        {
            responseCode = -1;
            Booked_Numbers bookedNumberLatest = context.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID);
            if (bookedNumberLatest.ReservationStatus == number.ReservationStatus)
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (!number.IsMNP)
                {
                    responseCode = NumberBookingAPIs.UnReserveNumber(BookedMSISDN1);
                    if (responseCode == 0 || responseCode == 5)
                    {
                        try
                        {
                            sw.Reset();
                            sw.Start();
                            bool IsSendEmailNeeded = (number.ReservationStatus == (int)ReservationType.commit || number.ReservationStatus == (int)ReservationType.CommitedWaitingPayment);
                            number.ReservationStatus = (int)ReservationType.autoCancel;
                            number.CancelReservationTime = DateTime.Now;


                            CancelUserSelectedPlanWithVanityNumber(number.RegId);
                            if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AllowRemovePlanForExpiredNumber"] ?? "false"))
                            {
                                CancelUserSelectedPlan(number.Registration);
                            }
                            //  number.PaymentTransactions.StatusID = (int)LP.WSC.BusinessLogic.Modules.PaymentStatus.PaymentDeclined;
                            context.SaveChanges();
                            //string CRMNUmberExpiered = ConfigurationManager.AppSettings["CRMNUmberExpiered"];

                            //if (number.Registration.CustomerID != null)
                            //    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = number.Registration.CustomerID.ToString(), customerjourneystatus = CRMNUmberExpiered, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN" + number.BookedNumber });

                            // elapsed = sw.Elapsed;
                            //LPLogger.Information("MSISDN=" + BookedMSISDN1 +"Update Status Call:" + elapsed.ToString());
                            if (IsSendEmailNeeded) UnSubscribeEmail(number);
                        }
                        catch (Exception ex)
                        {
                            LPLogger.Information("MSISDN=" + BookedMSISDN1 + "ex = " + ex.ToString());
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                        }
                    }
                }
                else
                {
                    number.ReservationStatus = (int)ReservationType.autoCancel;
                    number.CancelReservationTime = DateTime.Now;

                    CancelUserSelectedPlanWithVanityNumber(number.RegId);
                    context.SaveChanges();
                }
            }
        }

        public static bool CancelUserSelectedPlanWithVanityNumber(int? regId)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userOldPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && p.PromotionId != null);

                    int? promoID = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial).VanityLevels.PromotionID;

                    if (userOldPlan != null && userOldPlan.ServicePaymentId == null && (userOldPlan.PromotionId != null && userOldPlan?.PromotionId == promoID))
                    {
                        db.UserSelectedPlan.Remove(userOldPlan);
                        db.SaveChanges();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                return true;
            }

        }

        #endregion Method :: CancelReservation

        #region Method :: CancelReservationFree

        private void CancelReservationFree(WSCEntities context, Booked_Numbers number, string BookedMSISDN1, string BookedMSISDN2, out int responseCode)
        {
            responseCode = -1;
            Booked_Numbers bookedNumberLatest = context.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID);
            Booked_Numbers activeNumber = null;
            if (bookedNumberLatest.ReservationStatus == (int)ReservationType.MNPInitial || bookedNumberLatest.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
            {
                activeNumber = context.Booked_Numbers.FirstOrDefault(p => p.RegId == bookedNumberLatest.RegId && (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1));
            }
            if (bookedNumberLatest.ReservationStatus == (int)ReservationType.MNPInitial)
            {
                number.ReservationStatus = (int)ReservationType.autoCancel;
                number.CancelReservationTime = DateTime.Now;
                context.SaveChanges();

                //string CRMNUmberExpiered = ConfigurationManager.AppSettings["CRMNUmberExpiered"];
                //if (number.Registration.CustomerID != null)
                //    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = number.Registration.CustomerID.ToString(), customerjourneystatus = CRMNUmberExpiered, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN" + number.BookedNumber });

            }
            else if (bookedNumberLatest.ReservationStatus == number.ReservationStatus)
            {
                if (!number.IsMNP)
                {
                    responseCode = NumberBookingAPIs.UnReserveNumber(BookedMSISDN1);
                    if (responseCode == 0)
                    {
                        try
                        {
                            if (activeNumber != null)
                            {
                                UpdatePromoCode(activeNumber.PromotionID ?? 0);
                                activeNumber.PromotionID = null;
                            }
                            number.ReservationStatus = (int)ReservationType.autoCancel;
                            number.CancelReservationTime = DateTime.Now;

                            CancelUserSelectedPlanWithVanityNumber(number.RegId);
                            //UpdatePromoCode(number.PromotionID ?? 0);
                            //that was Commited becuse the Change that Happend On the App Flow Select plan first 
                            //if (number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2")
                            //{
                            //    CancelUserSelectedPlan(number.Registration);
                            //}

                            if(Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AllowRemovePlanForExpiredNumber"] ?? "false"))
                            {
                                CancelUserSelectedPlan(number.Registration);
                            }
                            context.SaveChanges();
                            //using (VMKSAWSCWindowsHost.NotificationIntegration notification = new VMKSAWSCWindowsHost.NotificationIntegration())
                            //{
                            //    notification.CallNotification("CancelReservation", number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" ? number.Email : number.Registration.DeviceId);
                            //}

                            bool IsKWT = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKWT"] ?? "false");
                            if (IsKWT)
                            {
                                using (VMKSAWSCWindowsHost.NotificationIntegration notification = new VMKSAWSCWindowsHost.NotificationIntegration())
                                {
                                    if (String.IsNullOrEmpty(number.Email))
                                        notification.CallNotification("CancelReservation", number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" ? number.Email : number.Registration.DeviceId);
                                    else
                                        notification.CallNotification("CancelReservationAfterSingUp", number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" ? number.Email : number.Registration.DeviceId);
                                }
                            }
                            else
                            {
                                using (VMKSAWSCWindowsHost.NotificationIntegration notification = new VMKSAWSCWindowsHost.NotificationIntegration())
                                {
                                    notification.CallNotification("CancelReservation", number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" ? number.Email : number.Registration.DeviceId);
                                }
                            }

                        }
                        catch (Exception)
                        {
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                        }
                    }
                }
                else
                {
                    number.ReservationStatus = (int)ReservationType.autoCancel;
                    number.CancelReservationTime = DateTime.Now;

                    CancelUserSelectedPlanWithVanityNumber(number.RegId);
                    context.SaveChanges();
                    using (VMKSAWSCWindowsHost.NotificationIntegration notification = new VMKSAWSCWindowsHost.NotificationIntegration())
                    {
                        notification.CallNotification("CancelReservationMNP", number.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" ? number.Email : number.Registration.DeviceId);
                    }
                }
            }
        }
        #endregion Method :: CancelReservationFree

        #region Method :: UpdatePromoCode

        public bool UpdatePromoCode(int promoCodeId)
        {
            if (promoCodeId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == promoCodeId);
                    if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
                    {
                        if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
                        {
                            promoCode.Status = 1;
                            db.SaveChanges();
                            return true;
                        }
                        return true;
                    }
                    return false;
                }
            }
            return false;
        }

        #endregion Method :: UpdatePromoCode

        public bool CancelUserSelectedPlan(Registration registration)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == registration.ID);
                UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(p => p.RegID == registration.ID && p.IsActive);
                if (userOldPlan != null && usercreditcard == null)
                {
                    db.UserSelectedPlan.Remove(userOldPlan);
                    db.SaveChanges();
                }
                return true;
            }
        }

        protected override void OnBadFileException(LP.Core.Utilities.IO.BadFileException bfEx)
        {
        }

        protected override void OnFileAbortException(LP.Core.Utilities.IO.FileAbortException faEx)
        {
        }

        protected override void OnGenericException(Exception ex, string fileName)
        {
        }


    }

}
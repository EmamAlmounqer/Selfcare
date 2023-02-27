using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.NBO.CommitReservation
{
    public class NumberBooking
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private string ExtendReservePeriod_paymentfalid = System.Configuration.ConfigurationManager.AppSettings["ExtendReservePeriod_paymentfalid"];
        private string TransferPeriod = System.Configuration.ConfigurationManager.AppSettings["TransferPeriod"];
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        private int MNPRejected = (int)ReservationType.MNPRejected;
        private static string VATApplied = ConfigurationManager.AppSettings["VATApplied"];
        private string DoubleDataIDs = System.Configuration.ConfigurationManager.AppSettings["DoubleDataIDs"];
        public CommitResult commitReservation(string bookingCode, out int responseCode)
        {
            #region ----------- members ----------
            CommitResult commitResult = new CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            CommonUtilites commonUtilites = new CommonUtilites();
            Booked_Numbers booked_numbers = null;
            string MSISDN = "";
            responseCode = 1;
            string templet = string.Empty;
            #endregion

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string Email = ClientContext.Instance["Email"].Trim();
            using (WSCEntities db = new WSCEntities())
            {

                Registration registrationTbl = db.Registration.OrderByDescending(p => p.ID).FirstOrDefault(x => x.ID == regId);
                var bookednumbersisactive = registrationTbl.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                var Commitnumber = registrationTbl?.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.PromotionID != null);
                //if (Commitnumber != null && Commitnumber?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.RefererCode)
                //{
                //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(Commitnumber?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                //}
                //else if (Commitnumber != null && Commitnumber?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.Recurring)
                //{
                //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(Commitnumber?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                //}
                if (bookednumbersisactive != null)
                {
                    HttpClientContext.Add("BookedNumber", bookednumbersisactive.BookedNumber);
                    //if (registrationTbl.ChannelID.ToUpper() == "DST")
                    //{
                    //    if (bookednumbersisactive.PromotionID != null && bookednumbersisactive?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true);
                    //    else
                    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true);
                    //}
                    //else
                    //{
                    //    if (bookednumbersisactive.PromotionID != null && bookednumbersisactive?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false);
                    //    else
                    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false);
                    //}
                    responseCode = 13;
                    return commitResult;
                }

                #region ************************ fix change number error ************************

                if (registrationTbl.ChannelID.ToUpper() == "DST" && registrationTbl.Booked_Numbers.Any(p => p.NumberBookingCode == bookingCode && p.ReservationStatus == (int)ReservationType.Termination) && registrationTbl.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1))
                {
                    responseCode = 0;
                    HttpClientContext.Add("ResponseCode", "-1");
                    return commitResult;
                }

                #endregion ************************ fix change number error ************************

                booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regId && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination && n.ReservationStatus != MNPRejected) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                if (booked_numbers != null)
                {
                    bool isSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                    if (registrationTbl.Password == null && !isSocialLogin)
                    {
                        responseCode = 14;//NOT VERFIED USER
                        return commitResult;
                    }
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                    {

                        responseCode = 7;
                        return commitResult;
                    }
                    #region ---------- select email template ----------

                    //string searchSmSkey = "BOOKING_MESSAGE";
                    //string period = "";
                    //searchSmSkey = "BOOKING_MESSAGE";
                    //templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                    //period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();
                    //templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode, period);

                    #endregion

                    #region ---------------- members ------------------
                    const int resType = (int)ReservationType.initial;
                    const int InitialToChangeNumberType = (int)ReservationType.InitialToChangeNumber;
                    const int commitResType = (int)ReservationType.commit;
                    const int commitToChangeNumberType = (int)ReservationType.commitToChangeNumber;
                    bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                    #endregion

                    if (booked_numbers != null && !paymentProcessed)
                    {
                        #region ----------------- if reservation status is initial ------------------
                        if (booked_numbers.ReservationStatus == resType || booked_numbers.ReservationStatus == InitialToChangeNumberType)
                        {
                            #region ----------------- if number is free committed directly --------------------
                            Commit(booked_numbers, db, out MSISDN);
                            //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                            //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false);
                            // else
                            GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false);
                            responseCode = 0;
                            #endregion
                        }
                        #endregion

                        #region ------------------ if reservation status is committed --------------
                        else if (booked_numbers.ReservationStatus == commitResType || booked_numbers.ReservationStatus == commitToChangeNumberType)
                        {
                            if (booked_numbers.BookingStatus == 1)
                            {
                                HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                                if (registrationTbl.ChannelID.ToUpper() == "DST")
                                    //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                                    //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true);
                                    //else
                                    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true);
                                else
                                {
                                    //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                                    //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false);
                                    //else
                                    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false);
                                }
                                responseCode = 13;
                            }
                            else
                            {
                                if (registrationTbl.ChannelID.ToUpper() == "DST")
                                    //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                                    //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true);
                                    //else
                                    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true);
                                else
                                {
                                    //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                                    //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false);
                                    //else
                                    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false);
                                }
                                responseCode = 13;
                            }
                        }
                        #endregion
                        #region ---------- if reservation status is not committed or initial --------
                        else
                        {
                            responseCode = 2;
                        }
                        #endregion
                    }
                    else if (paymentProcessed)
                    {
                        responseCode = 8;
                    }
                }
                else
                {
                    responseCode = 2;
                    return commitResult;
                }
                return commitResult;
            }
        }

        public CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator, out int responseCode)
        {
            #region ----------- members ----------
            CommitResult commitResult = new CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            CommonUtilites commonUtilites = new CommonUtilites();
            Booked_Numbers booked_numbers = null;
            Booked_Numbers ExternalNumber = null;
            string MSISDN = "";
            string currentMSISDN = "";
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            bool result = false;
#pragma warning restore CS0219 // Variable is assigned but its value is never used
            responseCode = 1;
            #endregion
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string Email = ClientContext.Instance["Email"].Trim();
            using (WSCEntities db = new WSCEntities())
            {
                if (!externalNumber.StartsWith(COUNTRY_CODE))
                    externalNumber = COUNTRY_CODE + externalNumber;
                booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regId && (((n.ReservationStatus == (int)ReservationType.initial || n.ReservationStatus == (int)ReservationType.commit || n.ReservationStatus == (int)ReservationType.InitialToChangeNumber || n.ReservationStatus == (int)ReservationType.commitToChangeNumber) && n.BookingExpiryDate > DateTime.Now) || (n.ReservationStatus == (int)ReservationType.commit && n.BookingStatus == 1))).FirstOrDefault();
                ExternalNumber = db.Booked_Numbers.Where(n => n.BookedNumber == externalNumber && n.RegId == regId && (n.ReservationStatus == (int)ReservationType.MNPInitial) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                //if (booked_numbers != null && booked_numbers?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.RefererCode)
                //{
                //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(booked_numbers?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                //}
                //else if (booked_numbers != null && booked_numbers?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.Recurring)
                //{
                //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(booked_numbers?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                //}
                if (booked_numbers != null || ExternalNumber != null)
                {

                    if (ExternalNumber == null || booked_numbers == null || (ExternalNumber.MNPReferenceId != booked_numbers.ID))
                    {
                        responseCode = 15;
                        return commitResult;
                    }
                    Registration registrationTbl = db.Registration.OrderByDescending(p => p.ID).FirstOrDefault(x => x.ID == regId);
                    bool isSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                    if (registrationTbl.Password == null && !isSocialLogin)
                    {
                        responseCode = 14;
                        return commitResult;
                    }

                    bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);

                    if (booked_numbers != null && !paymentProcessed)
                    {
                        #region ----------------- if reservation status is initial ------------------
                        if (booked_numbers.ReservationStatus == (int)ReservationType.initial || booked_numbers.ReservationStatus == (int)ReservationType.commit || booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber || booked_numbers.ReservationStatus == (int)ReservationType.commitToChangeNumber)
                        {
                            currentMSISDN = booked_numbers.CurrentMSISDN;
                            #region ----------------- if number is free committed directly --------------------

                            DateTime commitexpiryDate = Intervalfun(TransferPeriod);
                            booked_numbers.CommitReservationTime = DateTime.Now;

                            booked_numbers.ReservationStatus = booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? (int)ReservationType.commitToChangeNumber : (int)ReservationType.commit;
                            booked_numbers.BookingExpiryDate = commitexpiryDate;
                            ExternalNumber.CommitReservationTime = DateTime.Now;
                            ExternalNumber.BookingStatus = 0;
                            ExternalNumber.ReservationStatus = (int)ReservationType.MNPInitial;
                            ExternalNumber.BookingExpiryDate = commitexpiryDate;
                            db.SaveChanges();
                            MSISDN = booked_numbers.BookedNumber;

                            Booked_Numbers activeNumber = registrationTbl?.Booked_Numbers.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                            if (activeNumber == null && registrationTbl.ChannelID != "DST")
                            {
                                MNPStaging MNPStagingobj = new MNPStaging() { CreationDate = DateTime.Now, MSISDN = ExternalNumber.BookedNumber, RegId = regId, BookedNumberId = booked_numbers.ID, Opreator = (byte)Operator, Status = (byte)MNPStatus.Pending };
                                MNPChangeNumberLog MNPChangeNumberLogObj = new MNPChangeNumberLog()
                                {
                                    BookedNumbers = booked_numbers.BookedNumber,
                                    DataTime = DateTime.Now,
                                    ExternalNumber = externalNumber,
                                    Operator = Operator,
                                    RegId = regId,
                                    // SignatureId = Signature.ContentBase64,//to do call mnp system
                                };
                                db.MNPChangeNumberLog.Add(MNPChangeNumberLogObj);
                                db.MNPStaging.Add(MNPStagingobj);
                            }
                            db.SaveChanges();

                            HomeScreenNotification homeNotification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.MNPInProgress);
                            CommonUtilites.HomeNotificationStatusId(regId, homeNotification.DependNotificationIDs, homeNotification.ID);
                            if (homeNotification != null)
                            {
                                db.RegistrationHomeScreenNotification.Add(new RegistrationHomeScreenNotification()
                                {
                                    ActiveOn = DateTime.Now,
                                    HSNID = (int)eHomeNotification.MNPInProgress,
                                    IsDissmissed = false,
                                    RegID = regId,
                                    ValidUntil = DateTime.Now.AddHours(homeNotification.ValidUntilInHours ?? 24),
                                });
                            }
                            db.SaveChanges();

                            responseCode = 0;
                            //if (booked_numbers.PromotionID != null && booked_numbers?.PromoCode?.PromoDiscount?.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.AmountDiscount)
                            //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false);
                            //else
                            GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false);

                            #endregion
                        }
                        #endregion

                        #region ---------- if reservation status is not committed or initial --------
                        else
                        {
                            responseCode = 2;
                        }
                        #endregion
                    }
                    else if (paymentProcessed)
                    {
                        responseCode = 8;
                    }
                }
                else
                {
                    responseCode = 2;
                    return commitResult;
                }
                if (!CommonUtilites.UpdateNotification(regId, System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"], "UpdatePortInMSISDN", externalNumber))
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("commitReservationForMNP-UpdateNotification", "false");
                }
                return commitResult;
            }
        }

        public int Intervalfun_GetDays(string resarvationPeriod)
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
            int ExpiryPeriod = MonthS > 0 ? ((MonthS * 30) + DayS) : DayS;

            return ExpiryPeriod;
        }

        private void Commit(Booked_Numbers booked_numbers, WSCEntities db, out string MSISDN)
        {
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            booked_numbers.ReservationStatus = booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? (int)ReservationType.commitToChangeNumber : (int)ReservationType.commit;
            booked_numbers.BookingExpiryDate = commitexpiryDate;
            db.SaveChanges();
            //HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
            //if (!string.IsNullOrEmpty(WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
            //    HttpClientContext.Add("uniqueDeviceId", WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]);
            //else
            //{
            //    HttpClientContext.Add("uniqueDeviceId", booked_numbers.Registration.DeviceId);
            //}

            //LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
            //LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = booked_numbers.Registration.CustomerID, description = "Booked Number: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });

            MSISDN = booked_numbers.BookedNumber;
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

        public bool ConfirmCommitReservationPaymentCallBack(int PaymentTransactionId, string orderId, ePaymentStatus status, out int responseCode)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            string MSISDN = "";
            string bookingCode = "";
            string period = "";
            bool result = false;
            responseCode = 0;
            Booked_Numbers booked_numbers = null;
            if (status == ePaymentStatus.COMPLETED)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicePayment = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(p => p.PaymentTransactionId == PaymentTransactionId);
                    Booked_Numbers booked_NumbersObj = db.Booked_Numbers.FirstOrDefault(p => p.ServicePaymentId == servicePayment.ID);
                    Registration user = db.Registration.FirstOrDefault(p => p.ID == servicePayment.RegId);
                    if (booked_NumbersObj != null)
                    {
                        bookingCode = booked_NumbersObj.NumberBookingCode;
                        booked_numbers = db.Booked_Numbers.FirstOrDefault(n => n.NumberBookingCode == bookingCode && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination));
                        if (booked_numbers != null && paymentsManagement.ConfirmPaymentByPaymentTransactionId(booked_numbers.ServicePayment.PaymentTransactionId ?? -1, db))
                        {
                            using (var pay = new PaymentGateWayAPIs())
                            {
                                var payment = (pay.GetPaymentTransactionById(PaymentTransactionId));
                                using (WSCEntities db1 = new WSCEntities())
                                {
                                    var _MSISDN = db1.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == payment.ID);

                                    var regId = booked_numbers.RegId ?? 0;
                                    paymentsManagement.SaveCreditCard_Payfort(db, payment.CardALIAS, payment.CardNumber, regId, payment.CardBrand, "name", user.AccountNumber);
                                }
                                period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();
                                int InitialResType = (int)ReservationType.initial;
                                int ChangeNumberResType = (int)ReservationType.InitialToChangeNumber;
                                int CommitResType = (int)ReservationType.commit;
                                int CommitoChangeNumberResType = (int)ReservationType.commitToChangeNumber;
                                if (booked_numbers != null)
                                {
                                    if (booked_numbers.ReservationStatus == InitialResType || booked_numbers.ReservationStatus == ChangeNumberResType)
                                    {
                                        try
                                        {
                                            Commit(booked_numbers, db, out MSISDN);
                                            booked_numbers.PaymentStatus = (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentConfirmed;
                                            booked_numbers.ServicePayment.IsConfirmed = true;
                                            booked_numbers.ServicePayment.IsServiceDelivered = true;
                                            responseCode = 0;
                                            result = true;
                                            CommonUtilites EmailObj = new CommonUtilites();
                                            EmailObj.SendConfirmationEmail(MSISDN, false, payment.CardBrand, payment.CardNumber);
                                        }
                                        catch (Exception)
                                        {

                                            booked_numbers.PaymentStatus = (int)LP.WSC.Core.Utilites.PaymentStatus.Initiated;
                                            booked_numbers.ServicePayment.IsConfirmed = false;
                                            booked_numbers.ServicePayment.IsServiceDelivered = false;
                                            result = false;
                                        }
                                        db.SaveChanges();
                                    }
                                    else if (booked_numbers.ReservationStatus == CommitResType || booked_numbers.ReservationStatus == CommitoChangeNumberResType)
                                    {
                                        if (booked_numbers.BookingStatus == 1)
                                        {
                                            responseCode = 13;
                                            result = true;
                                        }
                                        else
                                        {
                                            responseCode = 3;
                                            result = true;
                                        }
                                    }
                                    else
                                    {
                                        responseCode = 2;
                                        result = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            result = true;
                        }
                    }
                    else
                    {

                        LP.Core.Utilities.Logging.LPLogger.Information("there is no booking number have payment transation=" + PaymentTransactionId.ToString());
                        responseCode = 0;
                        result = true;
                    }
                    return result;
                }
            }
            else
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicePayment = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(p => p.PaymentTransactionId == PaymentTransactionId);
                    bookingCode = db.Booked_Numbers.FirstOrDefault(p => p.ServicePaymentId == servicePayment.ID).NumberBookingCode;
                    Booked_Numbers bookedNumberLatest = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.BookingStatus == 0 && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.extend || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                    if (bookedNumberLatest != null)
                    {
                        DateTime ReservePeriodDate = Intervalfun(ExtendReservePeriod_paymentfalid);
                        bookedNumberLatest.BookingExpiryDate = ReservePeriodDate;
                        bookedNumberLatest.ServicePaymentId = null;
                        bookedNumberLatest.PaymentStatus = (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentDeclined;
                        db.SaveChanges();
                    }
                }
                result = true;
            }
            return result;
        }
        /// <summary>
        /// to check if the customer uesed social paln or booster data 
        /// </summary>
        /// <param name="planIDs">user selcted plan </param>
        /// <param name="planWithPromo">uthis uesr uesed promo or not </param>
        /// <returns></returns>
        private bool GetNotificationResponse(List<int> planIDs, bool planWithPromo, bool startFromDST)
        {
            bool result = false;
            using (PlanServices planServices = new PlanServices())
            {
                List<Service> services;
                HttpClientContext.Add("VATApplied", VATApplied);
                planServices.GetAvailableServices(new List<int> { 1, 3, 4, 6 }, out services);
                services = services.Where(x => planIDs.Contains(x.Id)).ToList();
                //List<int> lDoubleDataIDs = DoubleDataIDs.ToIntegerList();
                //var doubleDataAllow = lDoubleDataIDs.Where(x => planIDs.Contains(x)).ToList();
                //if (doubleDataAllow.Count() > 0)
                //{
                //    HttpClientContext.Add("IsDoubleData", "True");
                //}
                //else
                //{
                //    HttpClientContext.Add("IsDoubleData", "False");
                //}
                if (services.Any(x => x.IsBooster) && services.Any(x => x.IsSocial))
                {
                    if (planWithPromo)
                        if (startFromDST)
                            HttpClientContext.Add("ResponseCode", "19");//Social with Booster and Promo Start From DST
                        else
                            HttpClientContext.Add("ResponseCode", "15");//Social with Booster and Promo 
                    else
                    {
                        if (startFromDST)
                            HttpClientContext.Add("ResponseCode", "18");//Social with Booster Start From DST
                        else
                            HttpClientContext.Add("ResponseCode", "14");//Social with Booster
                    }
                    result = true;
                }
                else if (services.Any(x => x.IsSocial))
                {
                    if (planWithPromo)
                        if (startFromDST)
                            HttpClientContext.Add("ResponseCode", "17");//Social with Promo Start From DST
                        else
                            HttpClientContext.Add("ResponseCode", "13");//Social with Promo
                    else
                    {
                        if (startFromDST)
                            HttpClientContext.Add("ResponseCode", "16");//Social Start From DST
                        else
                            HttpClientContext.Add("ResponseCode", "12");//Social 
                    }
                    result = true;
                }
                else
                {
                    if (startFromDST)
                        if (planWithPromo)
                            HttpClientContext.Add("ResponseCode", "11");//Ues Promo and Start From DST
                        else
                            HttpClientContext.Add("ResponseCode", "9"); //Start From DST
                    else
                    {
                        if (planWithPromo)
                            HttpClientContext.Add("ResponseCode", "10"); //Ues Promo
                        else
                            HttpClientContext.Add("ResponseCode", "8"); //default scenario  
                    }

                }
            }
            return result;
        }


        private Service GetPlanById(int id)
        {
            List<Service> lservice;
            Service service = new Service();
            using (PlanServices planServices = new PlanServices())
            {
                var result = planServices.GetAvailableServices(null, out lservice);
                if (result.ResultStatus == ResultCodeStatus.Success)
                {
                    return lservice.FirstOrDefault(x => x.Id == id);
                }
            }
            return service;
        }

        public bool commitReservationForCallBack(int PaymentTransactionId, string orderId, ePaymentStatus status, out int responseCode)
        {
            #region ----------- members ----------
            CommitResult commitResult = new CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            CommonUtilites commonUtilites = new CommonUtilites();
            Booked_Numbers booked_numbers = null;
            string MSISDN = "";
            responseCode = 1;
            string templet = string.Empty;
            #endregion

            using (WSCEntities db = new WSCEntities())
            {

                ServicePayment Paymentdetails = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId && x.IsConfirmed == true && x.IsServiceDelivered == true && x.PaymentTransactionId == PaymentTransactionId);
                if (Paymentdetails == null)
                {
                    responseCode = 2;
                    return false;
                }
                var bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.ServicePaymentId == Paymentdetails.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));



                if (bookingNumber == null)
                {
                    responseCode = 2;
                    return true;
                }

                int regid = (Int32)bookingNumber.RegId;

                booked_numbers = db.Booked_Numbers.Where(n => n.ServicePaymentId == Paymentdetails.ID && n.RegId == regid && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination && n.ReservationStatus != MNPRejected) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                if (booked_numbers != null)
                {

                    #region ---------------- members ------------------
                    const int initialResType = (int)ReservationType.initial;
                    const int ChangeNumberResType = (int)ReservationType.InitialToChangeNumber;
                    bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                    #endregion
                    if (booked_numbers != null && !paymentProcessed)
                    {

                        if (booked_numbers.ReservationStatus == initialResType || booked_numbers.ReservationStatus == ChangeNumberResType)
                        {

                            Commit(booked_numbers, db, out MSISDN);
                            if (db.CustomerAgeRange.Any(x => x.BookedNumberId == booked_numbers.ID && x.MainRegId == Paymentdetails.RegId))
                            {
                                var oCustomerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.BookedNumberId == booked_numbers.ID);
                                Registration FatherRegistrtationdetails = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.MainRegId);
                                try
                                {
                                    AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = booked_numbers.Email, ContactID = Convert.ToInt32(FatherRegistrtationdetails.CustomerID) });

                                    if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Family PaymentCallBack API , Email=" + booked_numbers.Registration.Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                        throw new ApplicationException();
                                    }
                                    booked_numbers.CRMAccountID = AddAccounts.Data.AccountNo;
                                    db.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Family PaymentCallBack API , Email=" + booked_numbers.Registration.Email, null);
                                    throw new ApplicationException();
                                }
                                LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                                LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = FatherRegistrtationdetails.CustomerID, description = "Booked Number: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                            }
                            responseCode = 0;

                        }

                        #region ---------- if reservation status is not committed or initial --------
                        else
                        {
                            responseCode = 2;
                        }
                        #endregion
                    }
                    else if (paymentProcessed)
                    {
                        responseCode = 8;
                    }
                }

                else
                {
                    responseCode = 2;
                    return false;
                }
                //}
                //else
                //{
                //    responseCode = 2;
                //    return commitResult;
                //}
                return true;
            }
        }
    }
}
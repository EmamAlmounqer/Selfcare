using LP.WSC.DataAccess;
using System;
using System.Linq;
using LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
namespace LP.WSC.Micro.NBO.CommitReservationWithoutCheck
{
    public class NumberBooking
    {
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private string ExtendReservePeriod_paymentfalid = System.Configuration.ConfigurationManager.AppSettings["ExtendReservePeriod_paymentfalid"];
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;

        public CommitResult commitReservationWithoutCheck(string bookingCode, out int responseCode)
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
                booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regId&& (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                if (booked_numbers != null)
                {
                    Registration registrationTbl = db.Registration.OrderByDescending(p => p.ID).FirstOrDefault(x => x.Email == Email);
                    bool isSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                    if (registrationTbl.Password == null && !isSocialLogin)
                    {
                        responseCode = 14;//NOT VERFIED USER
                        return commitResult;
                    }
                    #region ---------------- members ------------------
                    const int resType = (int)ReservationType.InitialToChangeNumber;
                    const int commitResType = (int)ReservationType.commit;
                    bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                    #endregion

                    if (booked_numbers != null && !paymentProcessed)
                    {
                        if (booked_numbers.ReservationStatus == resType)
                        {
                            Commit(booked_numbers, db, out MSISDN);

                            CommonUtilites EmailObj = new CommonUtilites();


                            responseCode = 0;

                        }

                        #region ------------------ if reservation status is committed --------------
                        else if (booked_numbers.ReservationStatus == commitResType)
                        {
                            responseCode = 3;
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

        private void Commit(Booked_Numbers booked_numbers, WSCEntities db,out string MSISDN)
        {
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            booked_numbers.ReservationStatus = (int)ReservationType.commit;
            booked_numbers.BookingExpiryDate = commitexpiryDate;
            db.SaveChanges();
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

        public bool ConfirmCommitReservationPaymentCallBack(int PaymentTransactionId, int newCreditCardID, string orderId, ePaymentStatus status, out int responseCode)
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
                                    paymentsManagement.SaveCreditCard_Payfort(db, payment.CardALIAS, payment.CardNumber, regId, payment.CardBrand, "name", booked_NumbersObj.Registration.AccountNumber);
                                }
                                period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();
                                int resType = (int)ReservationType.initial;
                                int CommitResType = (int)ReservationType.commit;
                                if (booked_numbers != null)
                                {
                                    if (booked_numbers.ReservationStatus == resType)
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
                                    else if (booked_numbers.ReservationStatus == CommitResType)
                                    {
                                        responseCode = 3;
                                        result = true;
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
                        LP.Core.Utilities.Logging.LPLogger.Information("there is no booking number have payment transation="+PaymentTransactionId.ToString());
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
                    Booked_Numbers bookedNumberLatest = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.BookingStatus == 0 && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.extend || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment));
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
    }
}
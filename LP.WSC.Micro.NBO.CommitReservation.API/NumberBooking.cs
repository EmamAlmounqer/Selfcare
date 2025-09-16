using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;

namespace LP.WSC.Micro.NBO.CommitReservation.API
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
        private string CommitexpiryDateWithPromo = System.Configuration.ConfigurationManager.AppSettings["commitexpiryDateWithPromo"];
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        private int MNPRejected = (int)ReservationType.MNPRejected;
        private static string VATApplied = ConfigurationManager.AppSettings["VATApplied"];
        private string DoubleDataIDs = System.Configuration.ConfigurationManager.AppSettings["DoubleDataIDs"];
        private bool _enableVatCalculation = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableVatCalculation"]);
        private decimal _vatPercentage = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VatPercentage"]);
        private List<int> _eligibleCodesForVAT = System.Configuration.ConfigurationManager.AppSettings["EligibleCodesForVAT"].ToIntegerList();
        bool VatCalculation = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableVatCalculation"]);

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

                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");

                var bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));

                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);

                if (bookingNumber == null)
                {
                    //bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);
                    //bookingCode = bookingNumber.NumberBookingCode;
                    //if (bookingNumber == null)
                    //{
                    responseCode = 2;
                    return commitResult;
                    //}

                }
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == bookingNumber.ID && x.AccessTypeID == 1);
                if (access != null || bookingNumber.RegId == regId)
                {
                    int regid = (Int32)bookingNumber.RegId;
                    var Commitnumber = registrationTbl?.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.PromotionID != null);


                    #region ************************ fix change number error ************************

                    if (registrationTbl.ChannelID.ToUpper() == "DST" && registrationTbl.Booked_Numbers.Any(p => p.NumberBookingCode == bookingCode && p.ReservationStatus == (int)ReservationType.Termination) && registrationTbl.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1))
                    {
                        responseCode = 0;
                        HttpClientContext.Add("ResponseCode", "-1");
                        return commitResult;
                    }

                    #endregion ************************ fix change number error ************************

                    booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regid && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination && n.ReservationStatus != MNPRejected) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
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
                        const int commitResType = (int)ReservationType.commit;
                        bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                        #endregion

                        if (booked_numbers != null && !paymentProcessed)
                        {
                            #region ----------------- if reservation status is initial ------------------
                            if (booked_numbers.ReservationStatus == resType || booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                            {
                                #region ----------------- if number is free committed directly --------------------
                                Commit(booked_numbers, db, out MSISDN);
                                //if (booked_numbers.PromotionID != null)
                                //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                                //else
                                //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                                responseCode = 0;
                                #endregion
                            }
                            #endregion

                            //#region ------------------ if reservation status is committed --------------
                            //else if (booked_numbers.ReservationStatus == commitResType)
                            //{
                            //    if (booked_numbers.BookingStatus == 1)
                            //    {
                            //        HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                            //        if (registrationTbl.ChannelID.ToUpper() == "DST")
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true, regId);
                            //        else
                            //        {
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                            //        }
                            //        responseCode = 13;
                            //    }
                            //    else
                            //    {
                            //        if (registrationTbl.ChannelID.ToUpper() == "DST")
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true, regId);
                            //        else
                            //        {
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                            //        }
                            //        responseCode = 13;
                            //    }
                            //}
                            //#endregion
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
                booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regId && (((n.ReservationStatus == (int)ReservationType.initial || n.ReservationStatus == (int)ReservationType.commit) && n.BookingExpiryDate > DateTime.Now) || (n.ReservationStatus == (int)ReservationType.commit && n.BookingStatus == 1))).FirstOrDefault();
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
                        if (booked_numbers.ReservationStatus == (int)ReservationType.initial || booked_numbers.ReservationStatus == (int)ReservationType.commit)
                        {
                            currentMSISDN = booked_numbers.CurrentMSISDN;
                            #region ----------------- if number is free committed directly --------------------

                            DateTime commitexpiryDate = Intervalfun(TransferPeriod);
                            booked_numbers.CommitReservationTime = DateTime.Now;
                            booked_numbers.ReservationStatus = (int)ReservationType.commit;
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
                            if (booked_numbers.PromotionID != null)
                                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                            else
                                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);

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
                if (!CommonUtilites.UpdateNotification(regId, HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/, "UpdatePortInMSISDN", externalNumber))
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
            List<Service> AvailableService = null;
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            booked_numbers.ReservationStatus = booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? (int)ReservationType.commitToChangeNumber : (int)ReservationType.commit;
            booked_numbers.BookingExpiryDate = commitexpiryDate;
            string Language = HttpClientContext.Get("Lang");
            string data = null;
            string voice_LCL = null;
            string voice_INT = null;
            string data_SOCIAL = null;
            string voice_FLIXE = null;
            decimal totalamount = 0;
            decimal DevicePrice;
            string price = "0";
            string Premium_MSISDN = null;
            string Allowance = "0";
            if (booked_numbers.VanityLevelId != 0)
            {
                Premium_MSISDN = booked_numbers.BookedNumber;
            }

            if (Premium_MSISDN != null)
            {
                price = vanitylevels.Price.ToString();
                //price = db.VanityLevels.FirstOrDefault(x => x.VanityID == booked_numbers.VanityLevelId).Price.ToString();
            }
            string notificationResponse = "8";
            //we call the  ExternalProductAPIs to get the prodact category and the device price for the iot Account
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductCode.ToString() == booked_numbers.ProductCode);
                if (product != null && product.ProductAttributes != null)
                {
                    if (product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory") != null)
                        notificationResponse = product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory").Value;
                    if (notificationResponse == "Family") HttpClientContext.Add("ResponseCode", "Family_Father");
                    else HttpClientContext.Add("ResponseCode", notificationResponse);

                }
                DevicePrice = product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0;
            }
            CustomerSubscriptionInfo customerSubscriptionInfo = new CustomerSubscriptionInfo();
            //we call the PlanServiceClient Api to get the plan by the MSISDN and the product code


            var plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).ToList();

            if (!(notificationResponse == "Digital"))
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    AvailableService = client.GetServices(new ServiceRequest { MSISDN = booked_numbers.BookedNumber, ProductCode = int.Parse(booked_numbers.ProductCode), IncludeDisabledServices = true });
                }
                foreach (var subscription in AvailableService)
                {

                    if (subscription.ServiceType.ToString() == "DATA")
                    {
                        data = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_INT")
                    {
                        voice_INT = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                    {
                        voice_LCL = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                    {
                        data_SOCIAL = subscription.Name;
                    }


                    totalamount = +subscription.CostVATExc;

                }

                if (DevicePrice != 0)
                {
                    totalamount = DevicePrice;
                }
            }


            if (notificationResponse == "Digital")
            {
                ResultCode resultCode;
                if (!db.Booked_Numbers.Any(x => x.RegId == booked_numbers.RegId && x.BookingStatus == 1))
                {
                    try
                    {
                        var planId = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == booked_numbers.ID)?.SubscriptionTypeIDs ?? null;

                        if ((planId != null))
                        {
                            List<int> intPlanID = planId.ToIntegerList();

                            using (PlanServiceClient client = new PlanServiceClient())
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceIds = intPlanID, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle }, IncludeDisabledServices = true });
                            }

                            if (AvailableService != null && AvailableService.Count > 0)
                            {
                                foreach (var subscription in AvailableService)
                                {

                                    if (subscription.ServiceType.ToString() == "DATA")
                                    {
                                        data = subscription.NotificationName;
                                    }
                                    else if (subscription.ServiceType.ToString() == "VOICE_INT")
                                    {
                                        voice_INT = subscription.NotificationName;
                                    }
                                    else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                                    {
                                        voice_LCL = subscription.NotificationName;
                                    }
                                    else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                                    {
                                        data_SOCIAL = subscription.NotificationName;
                                    }
                                    else if (subscription.ServiceType.ToString() == "VOICE_FLEXI")
                                    {
                                        voice_FLIXE = subscription.NotificationName;
                                    }

                                    totalamount = totalamount + subscription.CostVATExc;

                             
                                }
                            }

                            if (_enableVatCalculation && _eligibleCodesForVAT.Any(x => x == Convert.ToInt16(booked_numbers.ProductCode)))
                                totalamount = totalamount + (totalamount * _vatPercentage);
                        }
                    }
                    catch { }
                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "VOICE_FLEXI", Value = voice_FLIXE });

                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });

                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Father");
                }
                else
                {

                    var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                    if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                    {
                        int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                        Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                    }

                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });



                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Child");
                    HttpClientContext.Add("uniqueDeviceId", booked_numbers.BookedNumber);

                    //NotificationEngine notification = new NotificationEngine();
                    //notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                }
            }

            else
            {

                var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                {
                    int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                    Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                }

                List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });


                HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                HttpClientContext.Add("plans", param);
                if (Convert.ToInt32(ClientContext.Instance["RegId"]) != booked_numbers.RegId)
                {
                    List<EventParam> paramFamily = new List<EventParam>();
                    paramFamily.Add(new EventParam { Name = "RT7_Data", Value = data });
                    paramFamily.Add(new EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    paramFamily.Add(new EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    paramFamily.Add(new EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    paramFamily.Add(new EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    paramFamily.Add(new EventParam { Name = "Allowance", Value = Allowance });
                    paramFamily.Add(new EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    paramFamily.Add(new EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    paramFamily.Add(new EventParam { Name = "lang", Value = Language });


                    NotificationEngine notification = new NotificationEngine();
                    notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                }
                ;

            }






            //IF The Number Had PromoId The Expirey Date Extend To 30 Dayes

            //UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID);
            //if (userSelectedPlan != null && userSelectedPlan.IsPlanPaid)
            //{
            //    DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
            //    booked_numbers.BookingExpiryDate = commitexpiryDateWithPromo;
            //}


            LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
            Task.Run(() =>
            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = booked_numbers.Registration.CustomerID, description = "Number Commited: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
            MSISDN = booked_numbers.BookedNumber;
            db.SaveChanges();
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
        /// <summary>
        /// to check if the customer uesed social paln or booster data 
        /// </summary>
        /// <param name="planIDs">user selcted plan </param>
        /// <param name="planWithPromo">uthis uesr uesed promo or not </param>
        /// <returns></returns>
        private bool GetNotificationResponse(List<int> planIDs, bool planWithPromo, bool startFromDST, int regId)
        {
            bool result = false;
            using (POPlanServices planServices = new POPlanServices())
            {
                List<Service> services;
                HttpClientContext.Add("VATApplied", VATApplied);
                ResultCode resultCode;
                services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId) }, out resultCode);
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
                if (services.Any(x => x.ChargingType == eServiceChargingType.Booster) && services.Any(x => x.ServiceType == eServiceType.DATA_SOCIAL))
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
                else if (services.Any(x => x.ServiceType == eServiceType.DATA_SOCIAL))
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
            ResultCode result;
            Service service = new Service();
            using (POPlanServices client = new POPlanServices())
            {
                lservice = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { id } }, out result);
                if (result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    return lservice.FirstOrDefault(x => x.Id == id);
                }
            }
            return service;
        }
    }
}
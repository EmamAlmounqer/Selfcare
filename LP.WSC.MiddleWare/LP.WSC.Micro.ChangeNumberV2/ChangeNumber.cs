using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.ChangeNumber;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.Micro.ChangeNumberV2
{
    public class ChangeNumber
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string ExternalNumberExpiryDateInDays = ConfigurationManager.AppSettings.Get("ExternalNumberExpiryDateInDays");
        private static int EventId = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventId_NumberChangeFee"]);
        private bool IsCustomerAllowedFlag = Convert.ToBoolean(ConfigurationManager.AppSettings["IsCustomerAllowedFlag"]);
        /// <summary>
        /// change number
        /// </summary>
        /// <param name="oldnumber"></param>
        /// <param name="newnumber">new number status resvtion 10</param>
        /// <param name="regID"></param>
        /// <param name="Email"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool _ChangeNumber(string oldnumber, string newnumber, int regID, string Email, out int code)
        {
            PaymentGateWayAPIs paymentGateWayAPIsObj = new PaymentGateWayAPIs();
            string ChannelID = "Web";
            decimal CreditCard = 0;
            decimal Balance = 0;
            ResultCode resultCode;
            int priceByEventId;
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (oldnumber.StartsWith("0"))
            {
                oldnumber = oldnumber.Remove(0, 1);
            }
            if (newnumber.StartsWith("0"))
            {
                newnumber = newnumber.Remove(0, 1);
            }
            oldnumber = oldnumber.StartsWith(COUNTRY_CODE) ? oldnumber : COUNTRY_CODE + oldnumber;
            newnumber = newnumber.StartsWith(COUNTRY_CODE) ? newnumber : COUNTRY_CODE + newnumber;


            using (WSCEntities db = new WSCEntities())
            {
                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);

                Booked_Numbers Number = (from p in db.Booked_Numbers where p.BookedNumber == oldnumber && p.ReservationStatus == (int)ReservationType.commit && p.RegId == regID && p.BookingStatus == 1 select p).FirstOrDefault();
                if (Number != null)
                {
                    if (!IsCustomerAllowedToChangeNumber(oldnumber, regID, out code))
                    {
                        code = -10; // old num
                        return false;
                    }
                    Booked_Numbers NewNum = (from p in db.Booked_Numbers where p.BookedNumber == newnumber && p.ReservationStatus == (int)ReservationType.InitialToChangeNumber && p.RegId == regID && p.BookingExpiryDate > DateTime.Now select p).FirstOrDefault();
                    if (NewNum != null)
                    {
                        bool ChangeNumberFees = GetEventPaymentDetails(EventId, out priceByEventId);
                        int ChangeNumberLog = db.ChangeNumberLog.Where(x => x.RegId == regID).Count();
                        if (ChangeNumberLog > 0 && ChangeNumberFees && priceByEventId > 0)
                        {
                            var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == (int)ePaymentTypes.CreditCardPayfort);
                            if (usercredit != null)
                            {
                                int check = paymentGateWayAPIsObj.CheckAndDeleteExpiredCreditCard(usercredit.CreditID);
                                if (check == (int)eCheckAndDeleteExpiredCreditCard.CardValid || check == (int)eCheckAndDeleteExpiredCreditCard.Success)
                                {

                                    using (POPlanServices client = new POPlanServices())
                                    {
                                         client.PayForEvent(new SRECustomerInfo() {MSISDN= oldnumber,CardId= usercredit.ID,Email=Email } , EventId, Core.POPlanServices.eServiceTypes.NumbeChangeFee.ToString(), Core.POPlanServices.eServiceTypes.NumbeChangeFee, out resultCode);

                                        if (resultCode.ErrorCode == "000")
                                        {
                                            if (notifyChangeNumber(Number, NewNum, db, Email))
                                            {
                                                //UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db);
                                                code = 0; // Success
                                                return true;
                                            }
                                            else
                                            {
                                                code = -7;  //notifyChangeNumber
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            code = Convert.ToInt32(resultCode.ErrorCode); // Payment error
                                            LP.WSC.Core.Logs.Logs.IntegrationError("ChangeNumber-PayForEvent", "MSISDN=" + oldnumber + ", Code=" + resultCode.ErrorCode + "MessageDetails=" + resultCode.MessageDetails);
                                            return false;
                                        }
                                    }
                                }
                                else
                                {
                                    code = -5; // credit card Expired
                                    return false;
                                }
                            }
                            else
                            {
                                code = -6; // credit card not found 
                                return false;
                            }
                        }
                        else
                        {
                            if (notifyChangeNumber(Number, NewNum, db, Email))
                            {
                                code = 0; // Success
                                return true;
                            }
                            else
                            {
                                code = -7; // not change num
                                return false;
                            }

                        }
                    }
                    else
                    {
                        code = -8; // new num
                        return false;
                    }
                }
                else
                {
                    code = -9; // old num
                    return false;
                }
            }


        }
        /// <summary>
        /// Updateservice And Confirm Delivery
        /// </summary>
        /// <param name="PaymentTransactionId"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public bool UpdateserviceAndConfirmDelivery(int PaymentTransactionId, WSCEntities db)
        {
            bool result = false;

            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == PaymentTransactionId);
            if (paymentTransaction != null)
            {
                paymentTransaction.IsServiceDelivered = true;
                paymentTransaction.IsConfirmed = true;
                result = true;
            }
            else
            {
                result = false;
            }

            db.SaveChanges();

            return result;
        }
        /// <summary>
        /// ingration with cas system
        /// </summary>
        /// <param name="OldNumber"></param>
        /// <param name="NewNumber"></param>
        /// <param name="db"></param>
        /// <param name="Email"></param>
        /// <returns></returns>
        public bool notifyChangeNumber(Booked_Numbers OldNumber, Booked_Numbers NewNumber, WSCEntities db, string Email)
        {
            bool result;
            Core.CASService.BusinessBaseResponse NumberChangeResult = null;
            OldNumber.BookedNumber = OldNumber.BookedNumber.StartsWith(COUNTRY_CODE) ? OldNumber.BookedNumber : COUNTRY_CODE + OldNumber.BookedNumber;
            NewNumber.BookedNumber = NewNumber.BookedNumber.StartsWith(COUNTRY_CODE) ? NewNumber.BookedNumber : COUNTRY_CODE + NewNumber.BookedNumber;

            Core.CASService.NumberChangeRequest NumberChangeRequestobj = new Core.CASService.NumberChangeRequest()
            {
                CustomerId = OldNumber.Registration.CustomerID == null ? OldNumber.Registration.CustomerID = "0" : OldNumber.Registration.CustomerID,
                NewNumber = NewNumber.BookedNumber,
                OldNumber = OldNumber.BookedNumber,
            };
            LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
            NumberChangeResult = CAS_ServicesIntegrationobj.NumberChange(NumberChangeRequestobj);
            if (NumberChangeResult.Code == "0") //to do  status provisioning 
            {
                ResultCode resultCode;
                using (POPlanServices Client = new POPlanServices())
                {
                    Client.UpdateCustomerInfo(new SRECustomerInfo() {MSISDN = OldNumber.BookedNumber,UpdatedMSISDN= NewNumber.BookedNumber },out resultCode);
                }
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }
        /// <summary>
        /// MNP Change Number can be use after comlet actvtion
        /// </summary>
        /// <param name="oldnumber"></param>
        /// <param name="ExternalNumber">number from du or etsalat </param>
        /// <param name="Operator"> du or etsailat</param>
        /// <param name="Signature"></param>
        /// <param name="RegId"></param>
        /// <param name="Code"></param>
        /// <returns></returns>
        public bool MNPChangeNumber(string oldnumber, string ExternalNumber, int Operator, Signature Signature, int RegId, out int Code)
        {

            if (ExternalNumber.StartsWith("0"))
            {
                ExternalNumber = ExternalNumber.Remove(0, 1);
            }
            if (oldnumber.StartsWith("0"))
            {
                oldnumber = oldnumber.Remove(0, 1);
            }
            ExternalNumber = ExternalNumber.StartsWith(COUNTRY_CODE) ? ExternalNumber : COUNTRY_CODE + ExternalNumber;
            using (WSCEntities db = new WSCEntities())
            {
                if (!oldnumber.StartsWith(COUNTRY_CODE))
                {
                    oldnumber = COUNTRY_CODE + oldnumber;
                }

                if (ExternalNumber.Length != 12)
                {
                    Code = -7;
                    return false;
                }
                if (oldnumber.Length != 12)
                {
                    Code = -8;
                    return false;
                }
                Booked_Numbers BookedNumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => (p.ReservationStatus == (int)ReservationType.commit) && p.RegId == RegId && p.BookedNumber == oldnumber && p.BookingStatus == 1);
                if (BookedNumber != null)
                {
                    Booked_Numbers external = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.BookedNumber == ExternalNumber);

                    if (external != null)
                    {
                        if (external.BookingExpiryDate > DateTime.Now && external.ReservationStatus == (int)ReservationType.MNPInitial)
                        {
                            Code = -6;
                            return false;
                        }
                    }
                    Core.CASService.BusinessBaseResponse NumberChangeResult = null;
                    Registration reg = db.Registration.FirstOrDefault(p => p.ID == RegId);
                    LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
                    Booked_Numbers externalNumber = new Booked_Numbers();
                    externalNumber.RegId = BookedNumber.RegId;
                    externalNumber.BookedNumber = ExternalNumber;
                    externalNumber.ReservationTime = DateTime.Now;
                    externalNumber.ReservationStatus = (int)ReservationType.MNPInitial;
                    externalNumber.BookingStatus = 0;
                    externalNumber.NumberBookingCode = BookedNumber.NumberBookingCode;
                    externalNumber.BookingExpiryDate = DateTime.Now.AddDays(Convert.ToInt32(ExternalNumberExpiryDateInDays));
                    externalNumber.Email = BookedNumber.Email;
                    externalNumber.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                    externalNumber.VanityLevelId = 1;
                    externalNumber.Language = "en";
                    externalNumber.MNPReferenceId = BookedNumber.ID;
                    db.Booked_Numbers.Add(externalNumber);
                    db.SaveChanges();
                    if (true) //to do  call mnp system change number  Is Success true
                    {

                        switch (Operator)
                        {
                            case (int)OperatorType.du:

                            case (int)OperatorType.etisalat:
                                break;
                        }

                        MNPStaging MNPStagingobj = new MNPStaging() { CreationDate = DateTime.Now, MSISDN = externalNumber.BookedNumber, RegId = externalNumber.RegId, BookedNumberId = BookedNumber.ID, Opreator = (byte)Operator, Status = (byte)MNPStatus.Pending };

                        MNPChangeNumberLog MNPChangeNumberLogObj = new MNPChangeNumberLog()
                        {
                            BookedNumbers = oldnumber,
                            DataTime = DateTime.Now,
                            ExternalNumber = externalNumber.BookedNumber,
                            Operator = Operator,
                            RegId = RegId,
                            SignatureId = Signature.ContentBase64,//to do call mnp system
                        };
                        db.MNPChangeNumberLog.Add(MNPChangeNumberLogObj);
                        db.MNPStaging.Add(MNPStagingobj);
                        db.SaveChanges();

                    
                        Code = 0;
                        NumberChangeResult = CAS_ServicesIntegrationobj.NumberChangeWithMNP(reg.Email);
                        if (NumberChangeResult.Code != "0") //to do  status provisioning 
                        {
                            Code = -2;
                            return false;
                        }

                        HomeScreenNotification homeNotification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.MNPInProgress);
                        CommonUtilites.HomeNotificationStatusId(RegId, homeNotification.DependNotificationIDs, homeNotification.ID);
                        if (homeNotification != null)
                        {
                            db.RegistrationHomeScreenNotification.Add(new RegistrationHomeScreenNotification()
                            {
                                ActiveOn = DateTime.Now,
                                HSNID = (int)eHomeNotification.MNPInProgress,
                                IsDissmissed = false,
                                RegID = RegId,
                                ValidUntil = DateTime.Now.AddHours(homeNotification.ValidUntilInHours ?? 24),
                            });
                        }
                        db.SaveChanges();

                        if (!CommonUtilites.UpdateNotification(RegId, WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"], "UpdatePortInMSISDN", ExternalNumber))
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("ReserveRandomForMNP-UpdateNotification", "false");
                        }
                        return true;
                    }


                }
                else
                {
                    Code = -1;// External Number NOT Found
                    return false;
                }
            }
        }
        /// <summary>
        /// Is Customer Allowed To ChangeNumber
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool IsCustomerAllowedToChangeNumber(string MSISDN, int regId, out int code)
        {
            bool IsCustomerAllowed = false;
            if (MSISDN.StartsWith("0"))
            {
                MSISDN = MSISDN.Remove(0, 1);
            }
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    code = -1;
                    return IsCustomerAllowed;
                }
                else
                {
                    if (!IsCustomerAllowedFlag)
                    {
                        Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive && x.ChannelID.ToUpper() == "DST" && x.ChangeNumberLog.Count == 0);
                        UserCreditCard UserCreditCard = db.UserCreditCard.OrderBy(x => x.CreationDate).FirstOrDefault(x => x.RegID == regId);
                        if (registration != null && UserCreditCard != null && UserCreditCard.CreationDate.Value.AddMinutes(30) >= DateTime.Now)
                        {
                            code = 0;
                            return true;
                        }
                        else
                        {
                            code = 0;
                            return IsCustomerAllowed;
                        }
                    }
                    else
                    {

                        code = 0;
                        return IsCustomerAllowedFlag;
                    }
                }

            }
        }

        private bool GetEventPaymentDetails(int eventId, out int priceByEventId)
        {
            ResultCode resultCode;
            using (POPlanServices client = new POPlanServices())
            {
                var price = client.GetEventChargingDetails(eventId, out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    priceByEventId = 0;
                    //return eventpaymentdetails.Enabled;
                    if (price != null && price.Price > 0)
                    {
                        priceByEventId = Convert.ToInt32(price.Price);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("ChangeNumber-GetEventPaymentDetails", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message);
                    priceByEventId = 0;
                    return true;
                }
            }
        }
        /// <summary>
        /// Change Number OnlinePayment
        /// </summary>
        /// <param name="oldMSISDN"></param>
        /// <param name="newMSISDN"></param>
        /// <param name="CVV"></param>
        /// <param name="regID"></param>
        /// <param name="Email"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePayment(string oldMSISDN, string newMSISDN, string CVV, int regID, string Email, out int code)
        {
            ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePaymentobj = new ChangeNumberOnlinePaymentResponse();
            PaymentGateWayAPIs paymentGateWayAPIsObj = new PaymentGateWayAPIs();
            string ChannelID = "Web";
            int priceByEventId;
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (oldMSISDN.StartsWith("0"))
            {
                oldMSISDN = oldMSISDN.Remove(0, 1);
            }
            if (newMSISDN.StartsWith("0"))
            {
                newMSISDN = newMSISDN.Remove(0, 1);
            }
            oldMSISDN = oldMSISDN.StartsWith(COUNTRY_CODE) ? oldMSISDN : COUNTRY_CODE + oldMSISDN;
            newMSISDN = newMSISDN.StartsWith(COUNTRY_CODE) ? newMSISDN : COUNTRY_CODE + newMSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);

                Booked_Numbers Number = (from p in db.Booked_Numbers where p.BookedNumber == oldMSISDN && p.ReservationStatus == (int)ReservationType.commit && p.RegId == regID && p.BookingStatus == 1 select p).FirstOrDefault();
                if (Number != null)
                {
                    if (!IsCustomerAllowedToChangeNumber(oldMSISDN, regID, out code))
                    {
                        code = -10; // old num
                        return ChangeNumberOnlinePaymentobj;
                    }
                    Booked_Numbers NewNum = (from p in db.Booked_Numbers where p.BookedNumber == newMSISDN && p.ReservationStatus == (int)ReservationType.InitialToChangeNumber && p.RegId == regID && p.BookingExpiryDate > DateTime.Now select p).FirstOrDefault();
                    if (NewNum != null)
                    {
                        bool ChangeNumberFees = GetEventPaymentDetails(EventId, out priceByEventId);
                        int ChangeNumberLog = db.ChangeNumberLog.Where(x => x.RegId == regID).Count();
                        if (ChangeNumberLog > 0 && ChangeNumberFees && priceByEventId > 0)
                        {
                            var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == (int)ePaymentTypes.CreditCardPayfort);
                            if (usercredit != null)
                            {
                                int check = paymentGateWayAPIsObj.CheckAndDeleteExpiredCreditCard(usercredit.CreditID);
                                if (check == (int)eCheckAndDeleteExpiredCreditCard.CardValid || check == (int)eCheckAndDeleteExpiredCreditCard.Success)
                                {
                                    string userIp = "10.10.10.10";
                                    if (HttpContext.Current != null)
                                    {
                                        HttpContext.Current.Items["UserIP"].ToString();
                                    }
                                    string DeviceId = string.Empty;
                                    if (HttpContext.Current != null)
                                    {
                                        DeviceId = HttpContext.Current.Items["Virgin-Device-Id"].ToString();
                                    }
                                    string MSISDN = string.Empty;
                                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == 3 || p.ReservationStatus == 1);
                                    if (number != null)
                                    {
                                        MSISDN = number.BookedNumber;
                                    }
                                    var paymentgateway = new PaymentGateWayAPIs();
                                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = priceByEventId, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.NumbeChangeFee } };
                                    PaymentClientResponse paymentresponse = paymentgateway.PaymentOnline(usercredit.CreditID, CVV, "ChangeNumber", Email, -1, "", DeviceId, MSISDN, "", userIp, "", lstpayment.ToArray(), Number.Registration.AccountNumber);

                                    if (Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        code = -27;
                                        return ChangeNumberOnlinePaymentobj;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
                                    {
                                        code = -7;
                                        return ChangeNumberOnlinePaymentobj;
                                    }
                                    var obj = new ServicePayment
                                    {
                                        ServiceId = (int)Core.wsPaymentGateWay.eServiceTypes.NumbeChangeFee,
                                        MSISDN = MSISDN,
                                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                        Amount = Convert.ToDecimal(priceByEventId),
                                        ChannelId = ChannelID,
                                        CreationDate = DateTime.Now,
                                        RegId = regID,
                                        PAYID = paymentresponse.PAYID,
                                        PaymentTypeId = 1,

                                    };
                                    db.ServicePayment.Add(obj);
                                    db.SaveChanges();
                                    ChangeNumberOnlinePaymentobj.Status = paymentresponse.Status;
                                    try
                                    {
                                        if (Convert.ToInt32(paymentresponse.Status) == 9)
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("ChangeNumberOnlinePayment", "Error while Call payment online, RegId=" + regID.ToString() + ", PaymentTransactionsId=" + paymentresponse.PaymentTransactionsId);
                                        }
                                        else if (Convert.ToInt32(paymentresponse.Status) == 20)
                                        {
                                            code = 1000;
                                            ChangeNumberOnlinePaymentobj.HTML_ANSWER = paymentresponse.HtmlAnswer;
                                            ChangeNumberOnlinePaymentobj.OrderID = paymentresponse.OrderId;
                                            ChangeNumberOnlinePaymentobj.Status = "2";
                                            db.SaveChanges();
                                        }
                                        else if (Convert.ToInt32(paymentresponse.Status) == 5)
                                        {
                                            ChangeNumberOnlinePaymentobj.Response.ErrorMessage = paymentresponse.Ncerrorplus;
                                            db.SaveChanges();
                                            code = 4;
                                        }
                                        else
                                        {
                                            ChangeNumberOnlinePaymentobj.Response.ErrorMessage = paymentresponse.Ncerrorplus;
                                            code = 4;
                                            db.SaveChanges();
                                        }

                                        return ChangeNumberOnlinePaymentobj;
                                    }

                                    catch (Exception ex)
                                    {
                                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                                        code = -99;
                                        return ChangeNumberOnlinePaymentobj;
                                    }
                                }
                                else
                                {
                                    code = -5; // credit card Expired
                                    return ChangeNumberOnlinePaymentobj;
                                }
                            }
                            else
                            {
                                code = -6; // credit card not found 
                                return ChangeNumberOnlinePaymentobj;
                            }
                        }
                        else
                        {
                            if (notifyChangeNumber(Number, NewNum, db, Email))
                            {
                                code = 0; // Success
                                return ChangeNumberOnlinePaymentobj;
                            }
                            else
                            {
                                code = -7; // not change num
                                return ChangeNumberOnlinePaymentobj;
                            }
                        }
                    }
                    else
                    {
                        code = -8; // new num
                        return ChangeNumberOnlinePaymentobj;
                    }
                }
                else
                {
                    code = -9; // old num
                    return ChangeNumberOnlinePaymentobj;
                }
            }
        }
        /// <summary>
        /// CallBack from ESB
        /// </summary>
        /// <param name="PaymentTransactionId"></param>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ConfirmChangeNumberOnlinePaymentCallBack(int PaymentTransactionId, string orderId, ePaymentStatus status, out int responseCode)
        {
            responseCode = 0;
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(p => p.PaymentTransactionId == PaymentTransactionId);

                Booked_Numbers Number = (from p in db.Booked_Numbers where p.ReservationStatus == (int)ReservationType.commit && p.RegId == servicePayment.RegId && p.BookingStatus == 1 select p).OrderByDescending(p => p.ID).FirstOrDefault();
                if (Number != null)
                {
                    Booked_Numbers NewNum = (from p in db.Booked_Numbers where p.ReservationStatus == (int)ReservationType.InitialToChangeNumber && p.RegId == servicePayment.RegId && p.BookingExpiryDate > DateTime.Now select p).OrderByDescending(p => p.ID).FirstOrDefault();
                    if (NewNum != null)
                    {

                        PaymentsManagement paymentsManagement = new PaymentsManagement();
                        PaymentGateWayAPIs paymentGateWayAPIsObj = new PaymentGateWayAPIs();

                        if (status == ePaymentStatus.COMPLETED)
                        {
                            if (paymentGateWayAPIsObj.ConfirmPaymentByOrderId(orderId))
                            {
                                Registration user = db.Registration.FirstOrDefault(p => p.ID == servicePayment.RegId);
                                UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == user.ID && p.IsActive && p.PaymentType == 1);
                                string MSISDN = string.Empty;
                                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == 3 || p.ReservationStatus == 1);
                                if (number != null)
                                {
                                    MSISDN = number.BookedNumber;
                                }
                                using (var pay = new PaymentGateWayAPIs())
                                {
                                    var payment = (pay.GetPaymentTransactionById(PaymentTransactionId));
                                    try
                                    {
                                        if (notifyChangeNumber(Number, NewNum, db, user.Email))
                                        {
                                            using (POPlanServices client = new POPlanServices())
                                            {
                                                ResultCode resultCode=new ResultCode();
                                                //resultCode = client.PayForEventByTxdId(MSISDN, user.Email, userCreditCard.ID, EventId, PlanServices.eServiceTypes.NumbeChangeFee.ToString(), PlanServices.eServiceTypes.NumbeChangeFee, PaymentTransactionId);
                                                if (resultCode.ErrorCode != "000")
                                                {
                                                    LP.WSC.Core.Logs.Logs.IntegrationError("RenewalSubscription-PayForEventByTxdId, API name=ConfirmChangeNumberOnlinePaymentCallBack", "MSISDN=" + MSISDN + ", Code=" + resultCode.ErrorCode + "MessageDetails=" + resultCode.MessageDetails);
                                                }
                                                servicePayment.IsConfirmed = true;
                                                servicePayment.IsServiceDelivered = true;
                                                responseCode = 0;
                                                result = true;
                                            }
                                        }
                                        else
                                        {
                                            responseCode = -7; // not change num
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Core.Logs.Logs.Error(ex, "methodName=ConfirmChangeNumberOnlinePaymentCallBack,regid=" + servicePayment.RegId + ",PaymentTransactionId=" + PaymentTransactionId);
                                        servicePayment.IsConfirmed = false;
                                        servicePayment.IsServiceDelivered = false;
                                        result = false;
                                    }
                                    db.SaveChanges();
                                }
                            }

                        }
                        else
                        {
                            responseCode = -8; // new num
                            result = false;
                        }
                    }
                    else
                    {
                        responseCode = -9; // old num
                        result = false;
                    }
                }
                else
                {
                    Core.Logs.Logs.Error(null, "methodName = ConfirmChangeNumberOnlinePaymentCallBack,payment doesn't completed yet, PaymentTransactionId = " + PaymentTransactionId);
                    responseCode = 0;
                    result = true;
                }
                return result;
            }
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using LP.WSC.Core;
using System.Runtime.Remoting.Messaging;
using System.Configuration;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.NBO.CancelReservation.API
{
    public class CancelReservationOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];

        public booleanResult CancelReservation(string MSISDN)
        {
            booleanResult Result = new booleanResult();
            int regId = 0;
            string DeviceID = null;
            string Email = null;
            Registration user = null;
            using (WSCEntities db = new WSCEntities())
            {
                if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
                {
                    Email = ClientContext.Instance["Email"];
                    regId = int.Parse(ClientContext.Instance["RegId"]);
                    user = db.Registration.FirstOrDefault(x => x.ID == regId);
                }
                else if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id");
                    user = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (user != null)
                    {
                        regId = user.ID;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                    return Result;
                }
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == MSISDN && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
                    //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                if (ActiveNumber != null && MSISDN == ActiveNumber.BookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
                    if (MNPNumber != null)
                    {
                        MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                        MNPNumber.CancelReservationTime = DateTime.Now;
                        db.SaveChanges();
                    }
                }

                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                int responseCode = -1;
                //bool isNumberReserved = false;
                foreach (var number in bookedNumber)
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    //Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                    if ((number.ReservationStatus == (int)ReservationType.initial ||
                        number.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                        && (registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase)
                        || registration.DeviceId == DeviceID || number.RegId == regId))
                    {
                        if (number.DeliveryRequestId != null)
                        {
                            DataAccess.DeliveryRequest DeliveryDetails = db.DeliveryRequest.FirstOrDefault(x => x.ID == number.DeliveryRequestId);
                            if (DeliveryDetails != null && (DeliveryDetails.RequestStatus != (int)DataContract.NBO.CancelReservation.DeliveryRequestStatus.Canceled || DeliveryDetails.RequestStatus != (int)DataContract.NBO.CancelReservation.DeliveryRequestStatus.AutoCanceled))
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.YouAlreadyRequestedDeliveryYourDeliveryInProgress].Result;
                                return Result;
                            }
                        }
                        if (!number.IsMNP)
                        {
                            responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                            if (responseCode == 0)
                            {
                                try
                                {
                                    if (ActiveNumber != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
                                    {
                                        UpdatePromoCode(ActiveNumber.PromotionID ?? 0);
                                        ActiveNumber.PromotionID = null;
                                    }
                                    //isNumberReserved = true;
                                    number.ReservationStatus = (int)ReservationType.cancel;
                                    number.CancelReservationTime = DateTime.Now;

                                    bool bIsKWT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKWT"]);
                                    if (bIsKWT)
                                        ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
                                    //if (MNPNumber != null)
                                    //{
                                    //    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                    //    MNPNumber.CancelReservationTime = DateTime.Now;
                                    //}
                                    //UpdatePromoCode(number.PromotionID ?? 0);
                                    db.SaveChanges();

                                    string CRMNUmberCancellation = ConfigurationManager.AppSettings["CRMNUmberCancellation"];
                                    if (user.CustomerID != null)
                                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMNUmberCancellation, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + number.BookedNumber + " IsMNP: " + number.IsMNP });
                                }


                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                                    number.ReservationStatus = (int)ReservationType.initial;
                                    db.SaveChanges();

                                }
                            }

                        }
                        else
                        {
                            number.ReservationStatus = (int)ReservationType.cancel;
                            number.MNPStatusID = 4;
                            number.CancelReservationTime = DateTime.Now;
                            db.SaveChanges();

                            string CRMNUmberCancellation = ConfigurationManager.AppSettings["CRMNUmberCancellation"];
                            if (user.CustomerID != null)
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMNUmberCancellation, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + number.BookedNumber + " IsMNP: " + number.IsMNP });
                        }
                    }
                }



                //if (isNumberReserved)
                //{
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
                //}
                //else
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
                //    return Result;
                //}
            }
        }

        public bool UpdatePromoCode(int promoCodeId)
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
    }
}
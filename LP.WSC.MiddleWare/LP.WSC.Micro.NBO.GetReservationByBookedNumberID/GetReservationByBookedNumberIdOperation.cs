using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.GetReservationByBookedNumberID;

namespace LP.WSC.Micro.NBO.GetReservationByBookedNumberID
{
    public class GetReservationByBookedNumberIdOperation:OperationBase
    {
        public ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID)
        {
            ReservationByBookedNumberID ReservationByBookedNumberIDObj = null;
          using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == bookedNumberID);

                if (numbers != null)
                {


                    VanityLevels vanityLevelObject = db.VanityLevels.FirstOrDefault(p => p.Id == numbers.VanityLevelId);
                    string[] CRMDiscountPlanArray = vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray();
                    string[] ExpectedSubscriptionTypeArray = vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();
                    string SubscriptionType = string.Empty;
                    if (string.IsNullOrEmpty(numbers.ExpectedSubscriptionType))
                    {
                        SubscriptionType = ExpectedSubscriptionTypeArray[0];
                    }
                    else
                    {
                        SubscriptionType = numbers.ExpectedSubscriptionType;
                    }


                    ReservationByBookedNumberIDObj = new ReservationByBookedNumberID
                    {
                        UserBookedNumberId = numbers.ID,
                        BookedNumber = numbers.BookedNumber,
                        Salutation = numbers.Salutation,
                        Name = numbers.Name,
                        IDNumber = numbers.IDNumber,
                        IDType = numbers.IDType,
                        CurrentMSISDN = numbers.CurrentMSISDN,
                        Email = numbers.Email,
                        Aaddress = numbers.Address,
                        City = numbers.City,
                        ReservationStatus = numbers.ReservationStatus,
                        ReservationTime = numbers.ReservationTime,
                        BookingStatus = numbers.BookingStatus,
                        NumberBookingCode = numbers.NumberBookingCode,
                        VanityLevelId = numbers.VanityLevelId,
                        BookingExpiryDate = numbers.BookingExpiryDate,
                        Language = numbers.Language,
                        ExtendReservationTime = numbers.ExtendReservationTime,
                        CommitReservationTime = numbers.CommitReservationTime,
                        Nationality = numbers.Nationality,
                        Province = numbers.Province,
                        UserIP = numbers.UserIP,
                     //   PaymentTransactionId = numbers.ServicePaymentId,
                        CancelReservationTime = numbers.CancelReservationTime,
                        RedemptionTime = numbers.RedemptionTime,
                        CancellationUser = numbers.CancellationUser,
                        CancellationReason = numbers.CancellationReason,
                        RedeemBy = numbers.RedeemBy,
                        RedemptionChannel = numbers.RedemptionChannel,
                        TerminationTime = numbers.TerminationTime,
                        ExpectedSubscriptionType = SubscriptionType.ToLower()

                    };
                }
            }
           // return ReservationByBookingCodeObj;
            if (ReservationByBookedNumberIDObj != null)
            {
                ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                ReservationByBookedNumberIDObj.Response.IsSuccess = true;
            }
            else
            {
                ReservationByBookedNumberIDObj = new ReservationByBookedNumberID();
                ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                ReservationByBookedNumberIDObj.Response.IsSuccess = false;
            }
            return ReservationByBookedNumberIDObj;
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.Family.Cart
{
    public class Cart
    {
        public List<FamilySimCard> GetNumberDetails(int RegId)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<FamilySimCard> response = new List<FamilySimCard>(); 
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            VanityLevels vanity = new VanityLevels();
            Threshold threshold = new Threshold();




            using (WSCEntities context = new WSCEntities())
            {
                var numbersCheck = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.BookingStatus==1).ToList<Booked_Numbers>();
                if (numbersCheck != null)
                {
                    var numbersForOwner = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial ).ToList<Booked_Numbers>();
                    if (numbersForOwner != null)
                    {
                        numbers.AddRange(numbersForOwner);
                    }
                    List<int> numbersforAccess = context.Access.Where(z => z.RegID == RegId).Select(b => b.BookedNumberID).ToList();
                    if (numbersforAccess.Count > 0)
                    {
                        numbersWitheAcces = context.Booked_Numbers.Include("Registration").Where(y => numbersforAccess.Contains(y.ID) && (y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber) && y.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
                        if (numbersWitheAcces.Count > 0) { 
                        numbers.AddRange(numbersWitheAcces);
                        }
                        else
                        {
                            response = null;
                        }
                    }
                    //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();
                    foreach (Booked_Numbers number in numbers)
                    {
                        threshold = context.Threshold.FirstOrDefault(x => x.BookedNumberID == number.ID);
                        vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.VanityID == number.VanityLevelId).FirstOrDefault();
                        FamilySimCard bookedNumber = new FamilySimCard();

                        bookedNumber.Name = number.Name;
                        bookedNumber.MSISDN = number.BookedNumber;
                        bookedNumber.BookingCode = number.NumberBookingCode;
                        bookedNumber.VanityId = vanity.VanityID;
                        bookedNumber.NumberPrice = vanity.Price;
                        if (threshold != null)
                        {
                            bookedNumber.IsMonthlyTopup = true;
                            bookedNumber.Allowance = (decimal)threshold.Amount;
                            bookedNumber.total = vanity.Price + (decimal)threshold.Amount;
                        }
                        else
                        {
                            bookedNumber.IsMonthlyTopup = false;
                            bookedNumber.Allowance = 0;
                            bookedNumber.total = vanity.Price + 0;
                        }

                        response.Add(bookedNumber);
                        //};

                    }
                }
                else
                {
                    response = null;
                }
            }
           
            return response;
        }

    
}
    }

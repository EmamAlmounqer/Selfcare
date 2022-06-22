using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.PlanServices;
using System.Configuration;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.Family.Cart.V2
{
    public class CartOperation : OperationBase
    {

        public CartSummary Summary(string UIProcess)
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            CartSummary Response = new CartSummary();

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Cart CartObj = new Cart();
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);

                    List<FamilySimCard> details = new List<FamilySimCard>();
                    List<SubscriptionType> Promotions = new List<SubscriptionType>();
                    details = CartObj.GetNumberDetails(FatherRegidInt, UIProcess);

                    if (details == null)
                    {

                        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Response;
                    }
                    decimal TotalnumberPrice = 0;
                    CartTotal payment = new CartTotal();
                    foreach (FamilySimCard numberPrice in details)
                    {

                        TotalnumberPrice = numberPrice.total + TotalnumberPrice;
                    }
                    decimal _paymnetAmount = Math.Ceiling((TotalnumberPrice) * multiplier) / multiplier;
                    decimal _vatAmount = Math.Ceiling(((_paymnetAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                    decimal _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;

                    Response.Payment = new CartTotal
                    {
                        PaymnetAmount = _paymnetAmount,
                        VatAmount = _vatAmount,
                        TotalVatIncluded = _totalVatIncluded
                    };
                    Response.SimCards = details;
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }
                catch (Exception ex)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Response;
                }

                return Response;
            }
        }

        public FamilyPendingReservationRsponse FamilyPendingReservation(string process)
        {
            int regId = 0;
            FamilyPendingReservationRsponse Results = new FamilyPendingReservationRsponse();
            //---------------------------------------------------------------Object reference fix Error------------------------------------------------------------------ -
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return Results;
            }

            //--------------------------------------------------------------- Object reference fix Error -------------------------------------------------------------------
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                    List<int> UserSubAccount = UserRegistrationDetails.Access.Where(x => x.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();
                    List<Booked_Numbers> UserBookedNumbers = db.Booked_Numbers.Include("VanityLevels").Where(x => (x.RegId == regId || UserSubAccount.Contains(x.ID)) && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0))).ToList();

                    List<string> productcodes = new List<string>();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
                    {
                        if (process.ToLower() == "family")
                        {
                            POPlanServices POClient = new POPlanServices();
                            var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                            productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                            product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == "family");
                            productcodes = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8" };
                        }
                        else
                        {
                            product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == process.ToLower());
                            productcodes.Add(product.ProductCode.ToString());
                        }


                    }

                    List<Booked_Numbers> listOfNumberDetailsFilteredbasedonTheProcess = UserBookedNumbers.Where(x => productcodes.Contains(x.ProductCode)).ToList();


                    if (listOfNumberDetailsFilteredbasedonTheProcess != null)
                    {
                        List<int> BookedNumberIds = listOfNumberDetailsFilteredbasedonTheProcess.Select(x => x.ID).ToList();
                        List<int> DeliveryRequestId = listOfNumberDetailsFilteredbasedonTheProcess.Select(x => x.DeliveryRequestId ?? 0).ToList();
                        List<ESimDetails> _EismDetails = db.ESimDetails.Where(x => BookedNumberIds.Contains(x.BookedNumberID ?? 0) && x.IsValid == true).ToList();
                        List<DeliveryRequest> deliveryDetails = db.DeliveryRequest.Where(x => DeliveryRequestId.Contains(x.ID)).ToList();
                        foreach (Booked_Numbers number in listOfNumberDetailsFilteredbasedonTheProcess)
                        {
                            bool IsMain = true;
                            ESimDetails SimDetails = _EismDetails.FirstOrDefault(x => x.BookedNumberID == number.ID);
                            DeliveryRequest deliveryDetail = deliveryDetails.FirstOrDefault(x => x.ID == number.DeliveryRequestId);
                            FamilyBookedNumber BookedNumber = new FamilyBookedNumber();
                            BookedNumber.MSISDN = number.BookedNumber;
                            if (number.RegId != regId) BookedNumber.Name = number.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1).TagName;
                            else BookedNumber.Name = number.TagName;
                            BookedNumber.VanityLevelId = number.VanityLevels.VanityID;
                            BookedNumber.Email = number.Email;
                            if (number.RegId != regId) IsMain = false;
                            BookedNumber.isMain = IsMain;
                            BookedNumber.Status = GetStatus(number);
                            BookedNumber.VanityLevelId = number.VanityLevels.VanityID;
                            if (SimDetails != null)
                            {
                                BookedNumber.IMSI = SimDetails.IMSI ?? "";
                                BookedNumber.IsEsim = SimDetails.IsESIM ?? false;
                                BookedNumber.IsSimAttached = true;
                            }
                            else
                            {
                                BookedNumber.IMSI = null;
                                BookedNumber.IsEsim = false;
                                BookedNumber.IsSimAttached = false;
                            }
                            if (deliveryDetail != null && deliveryDetail.DeliveryStatusId == 3) BookedNumber.IsDelivered = true;
                            else BookedNumber.IsDelivered = false;
                            Results.ListResult.Add(BookedNumber);
                        }
                        
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;

                    }
                    else
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        return Results;
                    }
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public int GetStatus(Booked_Numbers booked_numbers)
        {
            int StatusResult = 1;
            string msisdn = booked_numbers.BookedNumber;


            if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
            {
                StatusResult = (int)NumberBookingStatus.Initial;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.commit)
            {
                StatusResult = (int)NumberBookingStatus.Committed;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.cancel)
            {
                StatusResult = (int)NumberBookingStatus.Canceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.autoCancel)
            {
                StatusResult = (int)NumberBookingStatus.AutoCanceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.MNPInitial)
            {
                StatusResult = (int)NumberBookingStatus.InitialMNP;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
            {
                StatusResult = (int)NumberBookingStatus.InitialNChange;
            }

            return StatusResult;
        }
    }
}
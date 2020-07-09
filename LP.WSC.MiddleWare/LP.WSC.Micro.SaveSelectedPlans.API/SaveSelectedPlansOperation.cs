using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using RestSharp;
using LP.WSC.Micro.DataContract.Extras;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.SaveSelectedPlans.API
{
    public class SaveSelectedPlansOperation : OperationBase
    {
        private static string _summaryAPIURL = ConfigurationManager.AppSettings["SummaryAPIURL"];
        public SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs /*,string productCode*/)
        {
            SaveSelectedPlanResponse Response = new SaveSelectedPlanResponse();

            string Email = null;
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }


            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            Response = SaveSelectedPlansObj.SaveUserSelectedPlans(RegID, selectedSubscriptionTypeIDs/*, productCode*/, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                return Response;
            }
            if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                return Response;
            }
            if (responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidNumberOfPlans].Result;
                return Response;
            }
            if (responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisUserPayingAndSavedAPlanFromBefore].Result;
                return Response;
            }
            if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNumberVanityNotSameVanityPlan].Result;
                return Response;
            }
            if (responseCode == 8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThePromoIsNotApplicableWithSocialPlan].Result;
                return Response;
            }
            if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public SavedPlanResponse GetSavedPlans()
        {
            SavedPlanResponse Response = new SavedPlanResponse();

            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Response;
            //}


            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            // bool isPlansPaid;
            Response.SavePlans = SaveSelectedPlansObj.GetSavedPlans(RegID, out responseCode);

            if (Response != null && responseCode == 0)
            {

                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Nosavedplanforthisuser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }


        }

        public ConfirmationResponse Confirmation()
        {

            decimal multiplier = (decimal)Math.Pow(10, 2);

            ConfirmationResponse Response = new ConfirmationResponse();

            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Response;
            //}


            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            bool isPlansPaid;
            Response.SavedPlans = SaveSelectedPlansObj.GetSavedPlans(RegID, out responseCode);

            BookedNumber details = new BookedNumber();
            List<SubscriptionType> Promotions = new List<SubscriptionType>();
            bool isPlanPaid = false;
            Response.NumberDetails = SaveSelectedPlansObj.GetNumberDetails(RegID, out Promotions, out isPlanPaid).FirstOrDefault();
            Response.Promotions = Promotions;
            Response.isPlanPaid = isPlanPaid;
            if (Response.NumberDetails == null)
            {
                Response.NumberDetails = new BookedNumber();
                //Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                //return Response;
            }
            if (Response != null && responseCode == 0)
            {
                decimal planCost = (decimal)Response.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                Response.TotalAmountVatExcluded = Math.Ceiling(((planCost + (planCost == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price)+ ( Response.NumberDetails.IsEsim==true ? Response.NumberDetails.SimPrice : 0 ) ) * multiplier)) / multiplier;
                Response.VATAmount = Math.Ceiling(((Response.TotalAmountVatExcluded * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                Response.TotalAmountVatIncluded = Math.Ceiling((Response.TotalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;
               if (Response.NumberDetails.MSISDN == null)
                {
                    Response.NumberDetails = null;
                }

                 //Response.NumberDetails.Price = Response.NumberDetails.Price;
                 //Response.NumberDetails.SimPrice = (planCost == 0 ? Response.NumberDetails.PriceWithoutPlan : 0);
                 // Get Extras

                 var summary = GetSummary();
                if (summary != null)
                {
                    Response.Extras = summary.Extras;
                    if (summary.CostVATex + summary.VATAmount > 0)
                    {
                        Response.TotalAmountVatExcluded += summary.CostVATex;
                        Response.VATAmount += Math.Ceiling((summary.VATAmount * multiplier)) / multiplier;
                        Response.TotalAmountVatIncluded += Math.Ceiling((summary.TotalCost * multiplier)) / multiplier;
                    }
                }


                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Nosavedplanforthisuser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }


        }

        private SummaryResult GetSummary()
        {
            SummaryResult summaryResult = null;
            var client = new RestClient(_summaryAPIURL);
            var request = new RestRequest(Method.GET);
            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            IRestResponse response = client.Execute(request);
            if (response.IsSuccessful)
            {
                summaryResult = Newtonsoft.Json.JsonConvert.DeserializeObject<SummaryResult>(response.Content);
            }
            return summaryResult;
        }

        public SaveSelectedPlanResponse SetRenewal(string subscriptionID)
        {
            ResultCode result = new ResultCode();
            try
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                using (WSCEntities db = new WSCEntities())
                {
                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.BookingStatus == 1);
                    if (bookednumber == null)
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result };
                    }
                    using (POPlanServices Client = new POPlanServices())
                    {
                        Client.ManageSubscription(new ManageSubscriptionRequest { MSISDN = bookednumber.BookedNumber, SubscriptionID = int.Parse(subscriptionID), SubscriptionAction = eSubscriptionAction.CancelScheduled }, out result);
                    }

                    if (result.ErrorCode == "000")
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                    }
                    else
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                    }
                }
            }
            catch
            {
                return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
            }


        }

        public SaveSelectedPlanResponse DeleteRenewal(string subscriptionID)
        {
            ResultCode result = new ResultCode();
            try
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                using (WSCEntities db = new WSCEntities())
                {
                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.BookingStatus == 1);
                    if (bookednumber == null)
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result };
                    }
                    using (POPlanServices Client = new POPlanServices())
                    {
                        Client.ManageSubscription(new ManageSubscriptionRequest { MSISDN = bookednumber.BookedNumber, SubscriptionID = int.Parse(subscriptionID), SubscriptionAction = eSubscriptionAction.Pause }, out result);
                    }

                    if (result.ErrorCode == "000")
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                    }
                    else
                    {
                        return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                    }
                }
            }
            catch
            {
                return new SaveSelectedPlanResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
            }


        }

        public PlanSubscriptionResponse Subscription(string MSISDN, int PlanID, string CountryCode, int ZoneID, bool IsRenewable)
        {
            ResultCode result = new ResultCode();
            try
            {
                PlanSubscriptionResponse response = new PlanSubscriptionResponse();
                response.Payments = new List<PaymemtMethod>();
                List<PaymentHistory> payments = new List<PaymentHistory>();
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                using (WSCEntities db = new WSCEntities())
                {
                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.BookingStatus == 1);
                    if (bookednumber == null)
                    {
                        return new PlanSubscriptionResponse { Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result };
                    }
                    using (POPlanServices Client = new POPlanServices())
                    {
                        payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { PlanID }, CountryCode = CountryCode, ZoneID = ZoneID, PostSubscriptionActions = (IsRenewable ? null : new List<eSubscriptionAction> { eSubscriptionAction.Pause }) }, out result);
                    }

                    if (result.ErrorCode == "000")
                    {
                        if (payments != null && payments.Count > 0)
                        {
                            foreach (PaymentHistory payment in payments)
                            {
                                response.Payments.Add(new PaymemtMethod { Amount = payment.PaidAmount, PaymentMethod = payment.PaymentMethod.ToString() });
                            }

                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }
                        else
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        }

                        return response;
                    }
                    else
                    {
                        return new PlanSubscriptionResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                    }
                }
            }
            catch
            {
                return new PlanSubscriptionResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
            }


        }

        public CartItemsCountResponse CartItemsCount()
        {
            CartItemsCountResponse _cartItemsCountResponse = new CartItemsCountResponse();
            _cartItemsCountResponse.CartItemsCount = 0;
            try
            {
                ConfirmationResponse response = Confirmation();
                _cartItemsCountResponse.CartItemsCount += response.isPlanPaid ? 0 : 1;
                _cartItemsCountResponse.CartItemsCount += response.Extras.Where(e => e.Ispaid = false).Count();
            }
            catch
            {

            }
            _cartItemsCountResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return _cartItemsCountResponse;
        }


        //public ConfirmationResponse ConfirmationByMSISDN_Internal(string MSISDN)
        //{

        //    decimal multiplier = (decimal)Math.Pow(10, 2);

        //    ConfirmationResponse Response = new ConfirmationResponse();
        //    WSCEntities db = new WSCEntities();
        //    Booked_Numbers BookedNumberDetails=db.Booked_Numbers.FirstOrDefault(x=>x.BookedNumber == MSISDN && (x.ReservationStatus==1 || (x.ReservationStatus==3 && x.BookingStatus==0)))
        //    SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
        //    int responseCode = -1;
        //    bool isPlansPaid;
        //    Response.SavedPlans = SaveSelectedPlansObj.GetSavedPlansByMSISDN(RegID, out responseCode);

        //    BookedNumber details = new BookedNumber();
        //    List<SubscriptionType> Promotions = new List<SubscriptionType>();
        //    bool isPlanPaid = false;
        //    Response.NumberDetails = SaveSelectedPlansObj.GetNumberDetailsByMSISDN(RegID, out Promotions, out isPlanPaid).FirstOrDefault();
        //    Response.Promotions = Promotions;
        //    Response.isPlanPaid = isPlanPaid;
        //    if (Response.NumberDetails == null)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //        return Response;
        //    }
        //    if (Response != null && responseCode == 0)
        //    {
        //        decimal planCost = (decimal)Response.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
        //        Response.TotalAmountVatExcluded = Math.Ceiling(((planCost + (planCost == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price)) * multiplier)) / multiplier;
        //        Response.VATAmount = Math.Ceiling(((Response.TotalAmountVatExcluded * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
        //        Response.TotalAmountVatIncluded = Math.Ceiling((Response.TotalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;


        //        //Response.NumberDetails.Price = Response.NumberDetails.Price;
        //        //Response.NumberDetails.SimPrice = (planCost == 0 ? Response.NumberDetails.PriceWithoutPlan : 0);
        //        // Get Extras

        //        var summary = GetSummary();
        //        if (summary != null)
        //        {
        //            Response.Extras = summary.Extras;
        //            if (summary.CostVATex + summary.VATAmount > 0)
        //            {
        //                Response.TotalAmountVatExcluded += summary.CostVATex;
        //                Response.VATAmount += Math.Ceiling((summary.VATAmount * multiplier)) / multiplier;
        //                Response.TotalAmountVatIncluded += Math.Ceiling((summary.TotalCost * multiplier)) / multiplier;
        //            }
        //        }


        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Response;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Nosavedplanforthisuser].Result;
        //        return Response;
        //    }
        //    if (responseCode == 3)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
        //        return Response;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        return Response;
        //    }


        //}



    }
}
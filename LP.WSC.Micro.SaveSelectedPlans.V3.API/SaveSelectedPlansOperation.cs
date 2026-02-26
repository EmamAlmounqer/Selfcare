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
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.MNPIntegration;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.SaveSelectedPlans.API
{
    public class SaveSelectedPlansOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string _summaryAPIURL = ConfigurationManager.AppSettings["SummaryAPIURL"];
        private bool IsITGMAConnection = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsITGMAConnection") ?? "false");
        private static bool IsOutStandingOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IsOutStandingOTP"] ?? "false");

        public SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs, string PromotionCodes)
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
            Response = SaveSelectedPlansObj.SaveUserSelectedPlans(RegID, selectedSubscriptionTypeIDs, PromotionCodes, out responseCode);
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

        //public SavedPlanResponse GetSavedPlans()
        //{
        //    SavedPlanResponse Response = new SavedPlanResponse();

        //    int RegID = 0;
        //    if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
        //    {
        //        RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    }
        //    //else
        //    //{
        //    //    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //    //    return Response;
        //    //}


        //    SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
        //    int responseCode = -1;
        //    // bool isPlansPaid;
        //    Response.SavePlans = SaveSelectedPlansObj.GetSavedPlans(RegID, out responseCode);

        //    if (Response != null && responseCode == 0)
        //    {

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

        public ConfirmationResponse Confirmation(bool isIncludePromotion)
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
            Response.SavedPlans = SaveSelectedPlansObj.GetSavedPlans(RegID, isIncludePromotion, out responseCode);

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
                decimal planCost = 0;
                decimal OriginalplanCost = 0;
                //if (!isPlanPaid || (isPlanPaid && Response.NumberDetails.IsNumberPaid))
                planCost = (decimal)Response.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                OriginalplanCost = (decimal)Response.SavedPlans.Sum(p => p.OriginalPriceVATExc);

                // we need to add flge to return the price in ksa and not kwat Afer the payment 

                Response.TotalAmountVatExcluded = 0;
                if (!Response.NumberDetails.IsNumberPaid)
                {
                    Response.TotalAmountVatExcluded += Math.Ceiling(Response.NumberDetails.DiscountedPrice * multiplier) / multiplier;
                    Response.TotalOriginalAmountVatExcluded += Math.Ceiling(((planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier) / multiplier;
                }
                if (!isPlanPaid)
                {
                    Response.TotalAmountVatExcluded += Math.Ceiling(planCost * multiplier) / multiplier;
                    Response.TotalOriginalAmountVatExcluded += Math.Ceiling(OriginalplanCost * multiplier) / multiplier;
                }
                else
                {
                    Response.TotalAmountVatExcluded = Math.Ceiling(((planCost + (planCost == 0 ? (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.DiscountedPrice) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.DiscountedPrice)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier)) / multiplier;
                    Response.TotalOriginalAmountVatExcluded = Math.Ceiling(((OriginalplanCost + (planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier)) / multiplier;
                }
                Response.VATAmount = Math.Ceiling(((Response.TotalAmountVatExcluded * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                Response.TotalAmountVatIncluded = Math.Ceiling((Response.TotalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;
                Response.TotalOriginalAmountVatIncluded = Math.Ceiling((Response.TotalOriginalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;
                Response.TotalDiscountAmount = Response.TotalOriginalAmountVatIncluded - Response.TotalAmountVatIncluded;
                // fix to return the full Amount After Success Payment for display purposes
                if (planCost == 0 && Response.NumberDetails.IsNumberPaid)
                {
                    using (WSCEntities context = new WSCEntities())
                    {
                        UserSelectedPlan userSelectedPlan = context.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
                        ServicePayment PaymentDetails = context.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == RegID && x.IsServiceDelivered == true && x.IsConfirmed == true && (x.ServiceId == 20 || x.ServiceId == 26));

                        if (PaymentDetails != null && userSelectedPlan != null && userSelectedPlan.ServicePayment != null && userSelectedPlan.ServicePaymentId == PaymentDetails.ID)
                        {
                            Response.VATAmount = Math.Ceiling(((PaymentDetails.Amount ?? 0 * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            Response.TotalAmountVatIncluded = Math.Ceiling((PaymentDetails.Amount ?? 0 + Response.VATAmount) * multiplier) / multiplier;
                            Response.TotalAmountVatExcluded = Math.Ceiling((PaymentDetails.Amount ?? 0 - Response.VATAmount) * multiplier) / multiplier;

                        }

                    }
                }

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


                if (Response.NumberDetails != null)
                {
                    Response.IsNumberPaid = Response.NumberDetails.IsNumberPaid;

                    if (Response.NumberDetails.IsMNP)
                    {
                        Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);
                        string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

                        if (IseNET)
                        {
                            if (Response.NumberDetails.MSISDN != null)
                            {
                                string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                Dictionary<string, string> dict = new Dictionary<string, string>();
                                foreach (var item in prefixesList)
                                {
                                    dict.Add(item[0], item[1]);
                                }

                                string MSISDNWithoutCountry = Response.NumberDetails.MSISDN;

                                if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                {
                                    MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                }
                                string donorID = string.Empty;
                                List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                var donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[Response.NumberDetails.MSISDN[3].ToString()]);


                                MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDNWithoutCountry });
                                if (broadcast.recipientId != null)
                                {
                                    donorID = broadcast.recipientId;
                                    string mapping = ConfigurationManager.AppSettings["MNPEnetMapping"].ToString();
                                    var mappingList = mapping.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                                    Dictionary<string, string> mapDict = new Dictionary<string, string>();
                                    foreach (var item in mappingList)
                                    {
                                        mapDict.Add(item[0], item[1]);
                                    }
                                    donorID = mapDict[donorID];
                                    donor = donorsList.FirstOrDefault(x => x.DonorId == Convert.ToInt16(donorID));
                                }
                                else
                                {
                                    donorID = donor.DonorId.ToString();
                                }
                                string OTP = "";
                                if (IsOutStandingOTP)
                                {
                                    using (WSCEntities db = new WSCEntities())
                                    {
                                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == RegID && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                        if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                        {
                                            OTP = ExistVerification.Code;
                                        }
                                        else
                                        {
                                            Response.Response = (new ValidationMsg())[ResponseCode.MNPOTPExpired].Result;
                                            return Response;
                                        }
                                    }
                                }
                                if (!string.IsNullOrEmpty(OTP) && IsOutStandingOTP)
                                {
                                    eNETAccountVerificationResponse accountVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString(), OTP = OTP });
                                    Response.OutstandingAmount = accountVerification.CurrentBalance;
                                    Response.MNPServiceCharge = accountVerification.ServiceCharge;
                                    Response.MNPOperatorName = accountVerification.Company;
                                    if (Response.OutstandingAmount < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                        Response.OutstandingAmount = 0;

                                    if (!Response.IsNumberPaid)
                                    {
                                        Response.TotalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.VATAmount = Math.Ceiling(((((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                        Response.TotalAmountVatIncluded += Math.Ceiling(((decimal)Response.OutstandingAmount + +(decimal)Response.MNPServiceCharge + Response.VATAmount) * multiplier) / multiplier;
                                        Response.TotalOriginalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.TotalOriginalAmountVatIncluded = Math.Ceiling((Response.TotalOriginalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;
                                    }

                                }
                                else if (!IsOutStandingOTP)
                                {
                                    eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });
                                    Response.OutstandingAmount = accountVerification.CurrentBalance;
                                    Response.MNPServiceCharge = accountVerification.ServiceCharge;
                                    Response.MNPOperatorName = accountVerification.Company;
                                    if (Response.OutstandingAmount < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                        Response.OutstandingAmount = 0;

                                    if (!Response.IsNumberPaid)
                                    {
                                        Response.TotalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.VATAmount = Math.Ceiling(((((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                        Response.TotalAmountVatIncluded += Math.Ceiling(((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge + Response.VATAmount) * multiplier) / multiplier;
                                        Response.TotalOriginalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.TotalOriginalAmountVatIncluded = Math.Ceiling((Response.TotalOriginalAmountVatExcluded + Response.VATAmount) * multiplier) / multiplier;
                                    }
                                }
                            }
                        }
                    }

                }

                using (POPlanServices client = new POPlanServices())
                {
                    string prodCode = (Response.SavedPlans.Any() ? (Response.SavedPlans.FirstOrDefault().ProductCode != null ? Response.SavedPlans.FirstOrDefault().ProductCode : "1") : "1"); ;
                    ResultCode Result;
                    List<PlanPrice> packagePriceList = client.GetPackagePriceList(int.Parse(prodCode), isIncludePromotion, out Result);

                    if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        if (packagePriceList.Count() > 0)
                            Response.PlanCommitmentPeriod = packagePriceList.FirstOrDefault().CommitmentPeriod;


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
            var request = new RestRequest(RestSharp.Method.GET);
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

        public PlanSubscriptionResponse Subscription(string MSISDN, int PlanID, string PromotionCodes)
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
                    List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                    if (PromotionCodes != null)
                    {
                        List<string> promolist = PromotionCodes.ToStringList();
                        foreach (string promo in promolist)
                        {
                            string[] strList = promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strList.Length; i++)
                            {
                                PromoDetailsList.Add(strList[i].Trim());
                            }
                            PromotionRequest promoRequest = new PromotionRequest();
                            promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                            promoRequest.PluginCode = PromoDetailsList[1];
                            promotionRequest.Add(promoRequest);
                        }

                    }



                    using (POPlanServices Client = new POPlanServices())
                    {
                        payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { PlanID }, Promotions = promotionRequest }, out result);
                    }

                    if (result.ErrorCode == "000")
                    {
                        //if (payments != null && payments.Count > 0)
                        //{
                        foreach (PaymentHistory payment in payments)
                        {
                            response.Payments.Add(new PaymemtMethod { Amount = payment.PaidAmount, PaymentMethod = payment.PaymentMethod.ToString() });
                        }

                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        //}
                        //else
                        //{
                        //    response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        //}

                        return response;
                    }
                    else
                    {

                        if (payments == null && result.ErrorCode == "015")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                        }
                        else if (result.ErrorCode == "004")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;

                        }
                        else if (result.ErrorCode == "008")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                        }
                        else if (result.ErrorCode == "009")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;

                        }
                        else if (result.ErrorCode == "017")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;

                        }
                        else if (result.ErrorCode == "001")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;

                        }
                        else if (result.ErrorCode == "016")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;

                        }
                        else if (result.ErrorCode == "014")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;

                        }
                        else if (result.ErrorCode == "015")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;

                        }
                        else if (result.ErrorCode == "069")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;

                        }
                        else if (result.ErrorCode == "002")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;

                        }
                        else if (result.ErrorCode == "018")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;

                        }
                        else if (result.ErrorCode == "019")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                        }
                        else if (result.ErrorCode == "020")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                        }
                        else if (result.ErrorCode == "061" || result.ErrorCode == "067" || result.ErrorCode == "072" || result.ErrorCode == "101")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                        }
                        else if (result.ErrorCode == "062")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                        }
                        else if (result.ErrorCode == "084")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                        }
                        else if (result.ErrorCode == "085")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                        }
                        else if (result.ErrorCode == "086")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                        }
                        else if (result.ErrorCode == "177")
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.CustomerhasreachedhislimitfortheinternationalPlan].Result;
                        }
                        else
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        }
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + result.ErrorCode + ",MessageDetails=" + result.ErrorCode);
                        //return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        return response;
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
                ConfirmationResponse response = Confirmation(false);
                _cartItemsCountResponse.CartItemsCount += response.isPlanPaid ? 0 : 1;
                _cartItemsCountResponse.CartItemsCount += response.Extras.Where(e => e.Ispaid = false).Count();
            }
            catch
            {

            }
            _cartItemsCountResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return _cartItemsCountResponse;
        }


        public DataContract.SaveSelectedPlansV3.PackSubscribeResponse PackSubscribe(string MSISDN, string packCode, bool AutoRenew)
        {
            ResultCode result = new ResultCode();

            try
            {
                DataContract.SaveSelectedPlansV3.PackSubscribeResponse response = new DataContract.SaveSelectedPlansV3.PackSubscribeResponse();
                response.AddedPromotions = new List<AddedPromotions>();
                List<PaymentHistory> payments = new List<PaymentHistory>();
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                using (WSCEntities db = new WSCEntities())
                {
                    //------------------------------

                    string[] strList = packCode.Split('_');

                    List<string> PromoDetailsList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromoDetailsList.Add(strList[i].Trim());
                    }
                    int planId = 0;
                    string Code = string.Empty;

                    if (PromoDetailsList[0] == "Mix" || PromoDetailsList[0] == "Pack") Code = PromoDetailsList[1];
                    else planId = Convert.ToInt16(PromoDetailsList[1]);

                    //------------------------------
                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID && x.IsActive);
                    //var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1));


                    //----------Security check to ensure the MSISDN is associated with the regId assigned to the session ID

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1) && x.BookedNumber == MSISDN);

                    if (bookednumber == null)
                    {
                        return new DataContract.SaveSelectedPlansV3.PackSubscribeResponse
                        {
                            Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumber].Result
                        };
                    }
                    //------------------------------------------------------------------------------------------------------------

                    using (POPlanServices Client = new POPlanServices())
                    {
                        ResultCode Plansresult = new ResultCode();
                        if (PromoDetailsList[0] == "Mix" || PromoDetailsList[0] == "Pack")
                        {
                            var lstGetPredefinedPlans = Client.GetPredefinedPlans(new ServiceRequest() { ProductCode = Convert.ToInt32(bookednumber.ProductCode), PackageTypeID = 7 }, out Plansresult);
                            var Plan = lstGetPredefinedPlans.FirstOrDefault(x => x.Code == Code);
                            if (Plan == null)
                            {
                                lstGetPredefinedPlans = Client.GetPredefinedPlans(new ServiceRequest() { ProductCode = Convert.ToInt32(bookednumber.ProductCode), PackageTypeID = 7, ChannelID = 99 }, out Plansresult);
                                Plan = lstGetPredefinedPlans.FirstOrDefault(x => x.Code == Code);
                            }
                            var lstChargingType = Plan.ServiceList.Select(x => x.ChargingType);
                            if (!lstChargingType.All(x => x == eServiceChargingType.StandaloneRenewable || x == eServiceChargingType.ConsumptionBasedRenewable))
                            {
                                AutoRenew = true;
                            }
                        }
                        else
                        {
                            var lstServicesList = Client.GetServices(new ServiceRequest()
                            {
                                ProductCode = Convert.ToInt32(bookednumber.ProductCode),
                                ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.ConsumptionBasedOnetime, eServiceChargingType.ConsumptionBasedRenewable,
                                                                                       eServiceChargingType.NonRenewableBundle, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable}
                            }, out Plansresult);
                            var service = lstServicesList.Where(x => x.Id == planId).FirstOrDefault();

                            if (service.ChargingType != eServiceChargingType.StandaloneRenewable && service.ChargingType != eServiceChargingType.ConsumptionBasedRenewable)
                            {
                                AutoRenew = true;
                            }

                        }


                        if (Code != string.Empty)
                        {
                            if (AutoRenew)
                                payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int>(), PackCode = Code }, out result);
                            else// Change requsted by osama to kwt and KSA
                                payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int>(), PackCode = Code, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause } }, out result);
                        }

                        else
                        {
                            if (AutoRenew)
                                payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { planId } }, out result);
                            else// Change requsted by osama to kwt and KSA
                                payments = Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.DirectSubscribe, CustomerInfo = new SRECustomerInfo { Email = registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(RegID) }, ServiceIds = new List<int> { planId }, PostSubscriptionActions = new List<eSubscriptionAction>() { eSubscriptionAction.Pause } }, out result);
                        }



                        if (result.ErrorCode == "000")
                        {
                            //MGM
                            try
                            {
                                var promoForLater = db.PromoForLater.FirstOrDefault(x => x.RegID == RegID && x.IsReserved == true && x.BookedNumberID == bookednumber.ID);

                                if (promoForLater != null)
                                {

                                    var promoCode = db.PromoCode.FirstOrDefault(x => x.ID == promoForLater.PromoCodeID && x.IsMGM == true && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                                    if (promoCode != null && promoCode.PluginCode != null/* && promoForLater.ExpiryTime > DateTime.Now*/)
                                    {
                                        SubscribtionData subscribtionDetails = null;
                                        DateTime UserActivationDateTime;
                                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                                        if (NobillResult == 0)
                                        {
                                            string accountNumber = subscribtionDetails.account_number;
                                            #region KSA
                                            //ActivationService.ActivationServiceClient ActivatioClient = new ActivationService.ActivationServiceClient();
                                            //try
                                            //{
                                            //    UserActivationDateTime = Convert.ToDateTime(ActivatioClient.GetActivationDateByAccountNo(accountNumber));

                                            #endregion
                                            if (IsITGMAConnection)
                                            {
                                                using (ITGMAActivationService.ActivationServiceClient ActivatioClient = new ITGMAActivationService.ActivationServiceClient())
                                                {

                                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                                    {
                                                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                                        ActivatioClient.ClientCredentials.UserName.UserName = _activationUsername;
                                                        ActivatioClient.ClientCredentials.UserName.Password = _activationPassword;
                                                    }

                                                    try
                                                    {
                                                        UserActivationDateTime = Convert.ToDateTime(ActivatioClient.GetActivationDateByAccountNo(accountNumber));
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                                        return response;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                ActivationService.GetClient ActivatioClient = new ActivationService.GetClient();
                                                try
                                                {
                                                    // Only for Oman
                                                    var ActivationDetails = ActivatioClient.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                                    UserActivationDateTime = Convert.ToDateTime(ActivationDetails.ActivationDate);
                                                }
                                                catch
                                                {
                                                    LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                    return response;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + bookednumber.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                                            response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                            return response;
                                        }

                                        if ((DateTime.Now.AddDays(Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays")) * -1)) > UserActivationDateTime)
                                        {
                                            response.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                                            return response;
                                        }

                                        var generatorCustomer = db.Booked_Numbers.FirstOrDefault(x => x.ID == promoCode.BookedNumberId);

                                        Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                        if (!((promoCode.MaxNumberOfUses != 0 && promoCode.MaxNumberOfUses != -1) && db.RedeemedPromotion.Count(x => x.PromoCodeID == promoCode.ID) >= promoCode.MaxNumberOfUses))
                                        {
                                            bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == bookednumber.RegId && x.BookedNumberID == bookednumber.ID && x.PromoCodeID == promoCode.ID);
                                            if (!UserHadPromo)
                                            {
                                                using (PromotionService.PromotionServiceClient promoClient = new PromotionService.PromotionServiceClient())
                                                {
                                                    using (new OperationContextScope(promoClient.InnerChannel))
                                                    {
                                                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                                        Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                                                        promotionDetails.Add("ReferrerMSISDN", generatorCustomer.BookedNumber);
                                                        promotionDetails.Add("PlanID", planId.ToString());
                                                        promotionDetails.Add("PlanCode", packCode);
                                                        PromotionService.PromotionBenefit EvaluatePromotion = new PromotionService.PromotionBenefit();
                                                        try
                                                        {
                                                            EvaluatePromotion = promoClient.EvaluatePromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promoCode.PromoID), null, bookednumber.BookedNumber, null, promotionDetails);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            LP.WSC.Core.Logs.Logs.IntegrationError("EvaluatePromotion-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                            return response;
                                                        }
                                                        PromotionService.PromotionBenefit AddPromoresult = new PromotionService.PromotionBenefit();
                                                        try
                                                        {
                                                            AddPromoresult = promoClient.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promoCode.PromoID), null, bookednumber.BookedNumber, null, promotionDetails);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            LP.WSC.Core.Logs.Logs.IntegrationError("RedeemPromotion-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                            return response;
                                                        }
                                                        RedeemedPromotion UserPromoData = new RedeemedPromotion()
                                                        {
                                                            BookedNumberID = bookednumber.ID,
                                                            RedumptionTime = DateTime.Now,
                                                            RegID = bookednumber?.RegId ?? 0,
                                                            PromoCodeID = promoCode.ID
                                                        };
                                                        db.RedeemedPromotion.Add(UserPromoData);
                                                        promoForLater.IsReserved = false;
                                                        db.SaveChanges();

                                                        response.AddedPromotions.Add(new AddedPromotions()
                                                        {
                                                            Type = AddPromoresult.PromotionDTO.Type,
                                                            Value = AddPromoresult.PromotionDTO.Value
                                                        });
                                                        //-------------Send Notification if the referrer exceeds the max number of redeemed promotions---------//
                                                    }
                                                    try
                                                    {

                                                        if (promoCode.IsMGM == true && promoCode.BookedNumberId != null)
                                                        {
                                                            NotificationEngine notification = new NotificationEngine();
                                                            string referrerNumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == promoCode.BookedNumberId).BookedNumber;
                                                            if (referrerNumber != null)
                                                            {
                                                                List<EventParam> parameterList = new List<EventParam>();
                                                                parameterList = new List<EventParam>();
                                                                parameterList.Add(new EventParam() { Name = "MGMCode", Value = promoCode.Code });
                                                                notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "Canceled").GetAwaiter().GetResult();

                                                                POPlanServices POclient = new POPlanServices();
                                                                var currents = POclient.GetRecentMGMReferees(referrerNumber, out resultCode);
                                                                if (resultCode.ErrorCode == "000" && currents != null && currents.RemainingReferees == 0)
                                                                {

                                                                    parameterList = new List<EventParam>();
                                                                    parameterList = new List<EventParam>();
                                                                    parameterList.Add(new EventParam() { Name = "MGMCode", Value = promoCode.Code });
                                                                    parameterList.Add(new EventParam() { Name = "Message", Value = "max number of referrals has been reached" });
                                                                    parameterList.Add(new EventParam() { Name = "MSISDN", Value = referrerNumber });

                                                                    notification.CallNotification("MGM/ReachedMaxNumber", referrerNumber, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                                                }
                                                            }

                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);
                                                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                        return response;
                                                    }

                                                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                    return response;

                                                }
                                            }
                                        }

                                    }
                                }

                                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return response;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("PackSubscribe-MGM", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex.Message + ",MessageDetails=" + result.ErrorCode);
                                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return response;
                            }
                        }
                        else
                        {

                            if (payments == null && result.ErrorCode == "015")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            }
                            else if (result.ErrorCode == "004")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;

                            }
                            else if (result.ErrorCode == "008")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                            }
                            else if (result.ErrorCode == "009")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;

                            }
                            else if (result.ErrorCode == "017")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;

                            }
                            else if (result.ErrorCode == "001")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;

                            }
                            else if (result.ErrorCode == "016")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;

                            }
                            else if (result.ErrorCode == "014")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;

                            }
                            else if (result.ErrorCode == "015")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;

                            }
                            else if (result.ErrorCode == "069")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;

                            }
                            else if (result.ErrorCode == "002")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;

                            }
                            else if (result.ErrorCode == "018")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;

                            }
                            else if (result.ErrorCode == "019")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                            }
                            else if (result.ErrorCode == "020")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                            }
                            else if (result.ErrorCode == "061" || result.ErrorCode == "067" || result.ErrorCode == "072" || result.ErrorCode == "101")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                            }
                            else if (result.ErrorCode == "062")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            }
                            else if (result.ErrorCode == "084")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                            }
                            else if (result.ErrorCode == "085")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                            }
                            else if (result.ErrorCode == "086")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            }
                            else if (result.ErrorCode == "098")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Notallowedbecuaseofthresholdvalidation].Result;
                            }
                            else if (result.ErrorCode == "161" || result.ErrorCode == "160")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.Notallowedbecuaseofthresholdvalidation].Result;
                            }
                            else if (result.ErrorCode == "183")
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.CutomerReachedMaxNumberOfStandaloneSubscriptions].Result;
                            }
                            else
                            {
                                response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            }
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + result.ErrorCode + ",MessageDetails=" + result.ErrorCode);

                            return response;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + result.ErrorCode + ",Message=" + ex);
                return new DataContract.SaveSelectedPlansV3.PackSubscribeResponse { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
            }
        }

        public DataContract.SaveSelectedPlansV3.booleanResult RetrySubscriptionRenewal(string MSISDN, int SubscriptionId)
        {
            DataContract.SaveSelectedPlansV3.booleanResult Response = new DataContract.SaveSelectedPlansV3.booleanResult();
            ResultCode result = new ResultCode();
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumber == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }

            using (POPlanServices Client = new POPlanServices())
            {
                Client.ManageSubscription(new ManageSubscriptionRequest { MSISDN = MSISDN, SubscriptionID = SubscriptionId, SubscriptionAction = eSubscriptionAction.RetrySubscription }, out result);
            }

            if (result.ErrorCode == "000")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (result.ErrorCode == "015")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }

        }

        public DataContract.SaveSelectedPlansV3.booleanResult ActivatePromotionNow(string MSISDN, string PromotionId)
        {
            Booked_Numbers bookednumber;
            DataContract.SaveSelectedPlansV3.booleanResult Response = new DataContract.SaveSelectedPlansV3.booleanResult();
            ResultCode result = new ResultCode();
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumber == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }


            using (POPlanServices Client = new POPlanServices())
            {
                List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                PromotionRequest promoRequest = new PromotionRequest();
                List<int> promotionIDs = new List<int>();
                if (PromotionId != null)
                {
                    PromotionId.Trim();
                    List<string> promolist = PromotionId.ToStringList();
                    foreach (string promo in promolist)
                    {
                        string[] strList = promo.Split('_');

                        List<string> PromoDetailsList = new List<string>();
                        for (int i = 0; i < strList.Length; i++)
                        {
                            PromoDetailsList.Add(strList[i].Trim());
                        }

                        promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                        if (PromoDetailsList.Count > 1)
                            promoRequest.PluginCode = PromoDetailsList[1];
                        promotionRequest.Add(promoRequest);
                    }

                }
                Client.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), promoRequest.PromotionId, promoRequest.PluginCode, MSISDN, null, out result);
            }
            if (result.ErrorCode == "000")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }

        }


        public DataContract.SaveSelectedPlansV3.booleanResult ActivateServiceBundle(string MSISDN, int ServiceID)
        {
            Booked_Numbers bookednumber;
            DataContract.SaveSelectedPlansV3.booleanResult Response = new DataContract.SaveSelectedPlansV3.booleanResult();
            ResultCode result = new ResultCode();
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumber == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }


            using (POPlanServices Client = new POPlanServices())
            {
                List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                PromotionRequest promoRequest = new PromotionRequest();
                List<int> promotionIDs = new List<int>();

                Client.ActivateInactiveSubscriptionService(MSISDN, 0, ServiceID, out result);
            }
            if (result.ErrorCode == "000")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }

        }

        public DataContract.SaveSelectedPlansV3.booleanResult UpdateAutoRenewStatus(string MSISDN, string SubscriptionId, bool IsEnable)
        {
            DataContract.SaveSelectedPlansV3.booleanResult Response = new DataContract.SaveSelectedPlansV3.booleanResult();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.ManageSubscription(new ManageSubscriptionRequest() { MSISDN = MSISDN, SubscriptionAction = IsEnable ? eSubscriptionAction.CancelScheduled : eSubscriptionAction.Pause, SubscriptionID = Convert.ToInt32(SubscriptionId) }, out resultCode);
                    if (resultCode.MessageDetails == LP.WSC.Core.PlanServices.ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-StopSubscriptionRenewal", "MSISDN=" + MSISDN + ",serviceTypes=" + SubscriptionId + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using RestSharp;
using LP.WSC.Micro.DataContract.Extras;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.MNPIntegration;
using LP.WSC.Core.CRMIntegration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace LP.WSC.Micro.SaveSelectedPlans.API.V6
{
    public class SaveSelectedPlansOperation : OperationBase
    {
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private static List<string> mbbProducts = System.Configuration.ConfigurationManager.AppSettings["MBBProductCodes"].ToStringList();

        private static decimal CreditLimitRatio = Convert.ToDecimal(ConfigurationManager.AppSettings["CreditLimitRatio"]);
        private static bool IsOutStandingOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IsOutStandingOTP"] ?? "false");

        private static string _summaryAPIURL = ConfigurationManager.AppSettings["SummaryAPIURL"];
        private static string _randomNumberApiUrl = ConfigurationManager.AppSettings["RandomNumberAPIURL"];
        private static string _bookedNumbersApiUrl = ConfigurationManager.AppSettings["BookedNumberAPIURL"];
        public ConfirmationResponse Confirmation(string deliveryMethod, bool isIncludePromotion)
        {
            EvaluateCustomerResponse evaluateCustomerResponse = null;
            decimal multiplier = (decimal)Math.Pow(10, 2);

            ConfirmationResponse Response = new ConfirmationResponse();

            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            bool isPlansPaid;
            Response.SavedPlans = SaveSelectedPlansObj.GetSavedPlans(RegID, isIncludePromotion, out responseCode);

            BookedNumber details = new BookedNumber();
            List<DataContract.SaveSelectedPlansV3.SubscriptionType> Promotions = new List<DataContract.SaveSelectedPlansV3.SubscriptionType>();
            bool isPlanPaid = false;
            Response.NumberDetails = SaveSelectedPlansObj.GetNumberDetails(RegID, out Promotions, out isPlanPaid).FirstOrDefault();
            Response.Promotions = Promotions;
            Response.isPlanPaid = isPlanPaid;
            if (Response.NumberDetails == null)
            {
                Response.NumberDetails = new BookedNumber();
            }
            if (Response != null && responseCode == 0)
            {
                string prodCode = (Response.SavedPlans.Any() ? (Response.SavedPlans.FirstOrDefault().ProductCode != null ? Response.SavedPlans.FirstOrDefault().ProductCode : "1") : "1");
                decimal planCost = 0;
                decimal OriginalplanCost = 0;
                planCost = (decimal)Response.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                OriginalplanCost = (decimal)Response.SavedPlans.Sum(p => p.OriginalPriceVATExc);

                decimal vatMultiplier = decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
                PriceBreakdown priceBreakdown = new PriceBreakdown();
                priceBreakdown.PlanPriceVatExcluded = planCost;
                priceBreakdown.PlanVat = Math.Round((planCost * vatMultiplier), 3);
                priceBreakdown.PlanPriceVatIncluded = Math.Round((planCost + priceBreakdown.PlanVat), 3);
                if (Response.NumberDetails != null && Response.NumberDetails.MSISDN != null)
                {
                    priceBreakdown.NumberPriceVatExcluded = Math.Round(Response.NumberDetails.DiscountedPrice * multiplier, 3) / multiplier;
                    priceBreakdown.NumberVat = Math.Round((priceBreakdown.NumberPriceVatExcluded * vatMultiplier), 3);
                    priceBreakdown.NumberPriceVatIncluded = Math.Round((priceBreakdown.NumberPriceVatExcluded + priceBreakdown.NumberVat), 3);
                }
                else
                {
                    priceBreakdown.NumberPriceVatExcluded = 0.000m;
                    priceBreakdown.NumberVat = 0.000m;
                    priceBreakdown.NumberPriceVatIncluded = 0.000m;
                }

                Response.PriceBreakdown = priceBreakdown;

                if (postpaidproducts.Contains(prodCode))
                {
                    planCost = 0;
                    OriginalplanCost = 0;
                    Response.NumberDetails.PriceWithoutPlan = 0;
                }
                Response.TotalAmountVatExcluded = 0;
                if (!Response.NumberDetails.IsNumberPaid)
                {
                    Response.TotalAmountVatExcluded += Math.Round(Response.NumberDetails.DiscountedPrice * multiplier, 3) / multiplier;
                    Response.TotalOriginalAmountVatExcluded += Math.Round(((planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier, 3) / multiplier;
                }
                if (!isPlanPaid)
                {
                    Response.TotalAmountVatExcluded += ((planCost) * multiplier) / multiplier;
                    Response.TotalOriginalAmountVatExcluded += Math.Round(OriginalplanCost * multiplier, 3) / multiplier;
                }
                else
                {
                    Response.TotalAmountVatExcluded = Math.Round(((planCost + (planCost == 0 ? (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.DiscountedPrice) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.DiscountedPrice)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier), 3) / multiplier;
                    Response.TotalOriginalAmountVatExcluded = Math.Round(((OriginalplanCost + (planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier), 3) / multiplier;
                }
                Response.VATAmount = Math.Round((Response.TotalAmountVatExcluded * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3);
                if (postpaidproducts.Contains(prodCode))
                {
                    Response.VATAmount = Response.VATAmount - ((Math.Round(planCost * multiplier, 3) / multiplier) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]));
                }
                var originalVAT = Math.Round((Response.TotalOriginalAmountVatExcluded * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3);
                Response.OriginalVATAmount = originalVAT;
                Response.TotalAmountVatIncluded = Math.Round((Response.TotalAmountVatExcluded + Response.VATAmount) * multiplier, 3) / multiplier;
                Response.TotalOriginalAmountVatIncluded = Math.Round((Response.TotalOriginalAmountVatExcluded + originalVAT) * multiplier, 3) / multiplier;
                Response.TotalDiscountAmount = Response.TotalOriginalAmountVatIncluded - Response.TotalAmountVatIncluded;

                if (planCost == 0 && Response.NumberDetails.IsNumberPaid)
                {
                    using (WSCEntities context = new WSCEntities())
                    {
                        DeliveryMethods deliveryMethods = context.DeliveryMethods.FirstOrDefault(x => x.Type.ToLower() == deliveryMethod.ToLower());
                        UserSelectedPlan userSelectedPlan = context.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
                        ServicePayment PaymentDetails = context.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == RegID && x.IsServiceDelivered == true && x.IsConfirmed == true && (x.ServiceId == 20 || x.ServiceId == 26));

                        if (PaymentDetails != null && userSelectedPlan != null && userSelectedPlan.ServicePayment != null && userSelectedPlan.ServicePaymentId == PaymentDetails.ID)
                        {
                            Response.VATAmount = Math.Round(((PaymentDetails.Amount ?? 0) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3);
                            Response.TotalAmountVatIncluded = Math.Round((PaymentDetails.Amount ?? 0 + Response.VATAmount) * multiplier, 3) / multiplier;
                            Response.TotalAmountVatExcluded = Math.Round((PaymentDetails.Amount ?? 0 - Response.VATAmount) * multiplier, 3) / multiplier;
                        }
                    }
                }

                if (Response.NumberDetails.MSISDN == null)
                {
                    Response.NumberDetails = null;
                }

                var summary = GetSummary();
                if (summary != null)
                {
                    Response.Extras = summary.Extras;
                    if (summary.CostVATex + summary.VATAmount > 0)
                    {
                        Response.VATAmount += Math.Round((summary.VATAmount * multiplier), 3) / multiplier;
                        Response.TotalAmountVatIncluded += Math.Round((summary.TotalCost * multiplier), 3) / multiplier;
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
                                        Response.VATAmount = Math.Round(((((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier), 3) / multiplier;
                                        Response.TotalAmountVatIncluded += Math.Round(((decimal)Response.OutstandingAmount + +(decimal)Response.MNPServiceCharge + Response.VATAmount) * multiplier, 3) / multiplier;
                                        Response.TotalOriginalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.TotalOriginalAmountVatIncluded = Math.Round((Response.TotalOriginalAmountVatExcluded + Response.VATAmount) * multiplier, 3) / multiplier;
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
                                        Response.VATAmount = Math.Round(((((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier), 3) / multiplier;
                                        Response.TotalAmountVatIncluded += Math.Round(((decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge + Response.VATAmount) * multiplier, 3) / multiplier;
                                        Response.TotalOriginalAmountVatExcluded += (decimal)Response.OutstandingAmount + (decimal)Response.MNPServiceCharge;
                                        Response.TotalOriginalAmountVatIncluded = Math.Round((Response.TotalOriginalAmountVatExcluded + Response.VATAmount) * multiplier, 3) / multiplier;
                                    }
                                }
                            }
                        }
                    }
                }

                Core.POPlanServices.PredefinedPlan predefinedPlan = null;

                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode Result;
                    List<PlanPrice> packagePriceList = client.GetPackagePriceList(int.Parse(prodCode), isIncludePromotion, out Result);

                    if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        if (packagePriceList.Count() > 0)
                            Response.PlanCommitmentPeriod = packagePriceList.FirstOrDefault().CommitmentPeriod;
                    }
                    if (Response.SavedPlans.Any(x => x.Plans != null))
                    {
                        List<int> planIds = Response.SavedPlans.FirstOrDefault().Plans.Select(x => x.ID).ToList();
                        predefinedPlan = client.GetPredefinedPlans(
                            new ServiceRequest { ProductCode = Convert.ToInt16(prodCode), ServiceIds = planIds }, 
                            out ResultCode resultCode).FirstOrDefault();
                    }
                }

                if (postpaidproducts.Contains(prodCode))
                {
                    
                    if (Response.SavedPlans.Any(x => x.Plans != null))
                    {
                        //
                        WSCEntities context = new WSCEntities();
                        Registration userAccount = context.Registration.FirstOrDefault(x => x.ID == RegID);
                        CustomerEligibililty customerEligibililtyInfo = context.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                        //POPlanServices POclient = new POPlanServices();
                        
                        
                        if (customerEligibililtyInfo != null)
                        {
                            evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = predefinedPlan.Code, TransactionType = 1 });
                        }
                        if (evaluateCustomerResponse != null)
                        {
                            Response.AdvancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                            Response.Deposit = evaluateCustomerResponse.DepositAmount;
                            Response.CreditLimit = (evaluateCustomerResponse.AdvancePaymentAmount * CreditLimitRatio) / 100;

                            if (Response.AdvancePayment != 0)
                            {
                                Response.TotalAmountVatExcluded = (decimal)Response.AdvancePayment;
                                Response.TotalAmountVatIncluded = (decimal)Response.AdvancePayment;
                                Response.TotalOriginalAmountVatExcluded = (decimal)Response.AdvancePayment;
                                Response.TotalOriginalAmountVatIncluded = (decimal)Response.AdvancePayment;

                                if (Response.NumberDetails != null)
                                {
                                   
                                    Response.TotalAmountVatExcluded += Math.Round(Response.NumberDetails.DiscountedPrice * multiplier, 3) / multiplier;
                                    Response.TotalOriginalAmountVatExcluded += Math.Round(((planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) * multiplier, 3) / multiplier;

                                    Response.TotalAmountVatIncluded += Math.Round((Response.NumberDetails.DiscountedPrice + Response.VATAmount) * multiplier, 3) / multiplier;
                                    Response.TotalOriginalAmountVatIncluded += Math.Round((((planCost == 0 ? (Response.NumberDetails.Price == 0 ? Response.NumberDetails.PriceWithoutPlan : Response.NumberDetails.Price) : (Response.NumberDetails.DiscountedPrice == 0 ? Response.NumberDetails.Price : Response.NumberDetails.Price)) + (Response.NumberDetails.IsEsim == true ? Response.NumberDetails.SimPrice : 0)) + Response.VATAmount) * multiplier, 3) / multiplier;
                                }
                            }
                        }
                    }
                }

                using (WSCEntities context = new WSCEntities())
                {
                    DeliveryMethods deliveryMethods = context.DeliveryMethods.FirstOrDefault(x => x.Type.ToLower() == deliveryMethod.ToLower());

                    if (deliveryMethods != null)
                    {
                        Response.EnablePayLater = deliveryMethods.EnablePayLater;
                        Response.EnablePayNow = deliveryMethods.EnablePayNow;
                    }
                    else
                    {
                        Response.EnablePayLater = false;
                        Response.EnablePayNow = false;
                    }
                }

                // Recalculate discount amount with restored original values
                Response.TotalDiscountAmount = Response.TotalOriginalAmountVatIncluded - Response.TotalAmountVatIncluded;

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

        public async Task<OverviewResponse> GetOverview(string deliveryMethod, bool isIncludePromotion)
        {
            ConfirmationResponse confirmationResponse = this.Confirmation(deliveryMethod, isIncludePromotion);
            OverviewResponse response = OverviewResponse.From(confirmationResponse);

            if (!response.Response.IsSuccess)
                return response;

            string prodCode = response.SavedPlans.FirstOrDefault()?.ProductCode;

            if (prodCode == null)
                return response;
            
            bool isMbb = mbbProducts.Contains(prodCode);
            
            if (isMbb)
                return response;

            BookedNumberOverview numberOverview = new BookedNumberOverview();
            BookedNumber numberDetails = new BookedNumber();
            BookedNumberOld numberMetadata = new BookedNumberOld();

            //if there's no number assigned to user at this point,
            //reserve a free random number, save metadata, fetch numberdetails from db
            if (string.IsNullOrWhiteSpace(confirmationResponse.NumberDetails?.MSISDN)) 
            {
                numberMetadata = 
                    await MakeHttpRequestAsync<BookedNumberOld>(_randomNumberApiUrl, RestSharp.Method.POST, "RandomNumberDetails");

                if (numberMetadata.MSISDN == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.NewNumberNotreserved].Result;
                    return response;
                }

                List<DataContract.SaveSelectedPlansV3.SubscriptionType> promotionsIgnored = new List<DataContract.SaveSelectedPlansV3.SubscriptionType>();
                bool isPlanPaidIgnored;
                numberDetails = new SaveSelectedPlans().GetNumberDetails(GetRegId(), out promotionsIgnored, out isPlanPaidIgnored).FirstOrDefault();
            }
            else
            {
                //if user has a number, fetch metadatata from bookedNumbers api
                List<BookedNumberOld> numbers =
                    await MakeHttpRequestAsync<List<BookedNumberOld>>(_bookedNumbersApiUrl,
                        RestSharp.Method.GET, "ListResult"
                        , new Dictionary<string, string>() { { "reservationTypes", ((int)ReservationType.initial).ToString() } });

                //there can only be 1 initial number reservation for user.
                //ideally there should be a check (n => n.msisdn == confirmationResponse.numberDetails.msisdn
                //but since data on UAT is masked, it won't work on UAT.
                numberMetadata = numbers.FirstOrDefault();
                numberDetails = confirmationResponse.NumberDetails;
            }

            response.NumberDetails = BookedNumberOverview.From(numberDetails,numberMetadata);
    
            return response;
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

        private async Task<T> MakeHttpRequestAsync<T>(string url, RestSharp.Method method, string specificObj=null, Dictionary<string, string> queryParams = null) where T : new()
        {
            var client = new RestClient(url);
            var request = new RestRequest(method);

            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

            foreach (var param in queryParams ?? Enumerable.Empty<KeyValuePair<string, string>>())
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            IRestResponse response = client.Execute(request);

            if (!response.IsSuccessful)
                return new T();


            var jObject = JObject.Parse(response.Content);
            string jsonString = jObject.ToString();

            try
            {
                if (!string.IsNullOrEmpty(specificObj))
                    jsonString = jObject[specificObj].ToString();

                return JsonConvert.DeserializeObject<T>(jsonString);
            }
            catch
            {
                return new T();
            }
        }

        private int GetRegId()
        {
            int regId = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            return regId;
        }
    }
}
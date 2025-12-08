using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace LP.WSC.Micro.PaymentManagement.API.V4
{
    public class PaymentManagement
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool IsKSA= bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IsKSA"] ??"false");
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();

        private string TicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureTicketCategory"];
        private string SubTicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureSubTicketCategory"];
        private string contactNumberForCRMTicket = System.Configuration.ConfigurationManager.AppSettings["contactNumberForCRMTicket"];
        /// <summary>
        /// Submit Plan Transaction Online Payment
        /// </summary>
        /// <param name="planIds">ex:101,99,104</param>
        /// <param name="MSISDN"></param>
        /// <param name="CVV"> ex: 123</param>
        /// <param name="transactionType"> Booster = 1,Roaming = 2,ResumePlan = 3,RetryRenewal = 4</param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public SubmitFamilyTransactionOnlinePaymentResult SubmitFamilyTransactionOnlinePayment(string CVV, string process, int regId, int PaymentMethodId, out int responseCode)
        {
            SubmitFamilyTransactionOnlinePaymentResult paymentonetimeresults = new SubmitFamilyTransactionOnlinePaymentResult();
            decimal amount = 0;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string SimsList = "Payment For ";
            POPlanServices planServices = new POPlanServices();
            List<Service> Services = null;
            ResultCode resultCode = null;
            List<eServiceChargingType> serviceChargingType = new List<eServiceChargingType>();
            serviceChargingType.Add(eServiceChargingType.Booster);
            serviceChargingType.Add(eServiceChargingType.RenewableBundle);
            serviceChargingType.Add(eServiceChargingType.NonRenewableBundle);
            Services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId), ServiceChargingType = serviceChargingType }, out resultCode);

            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            decimal planprice = 0;
            PaymentClientResponse paymentresponse;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CartAPIURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);
                    request.AddParameter("UIProcess", "Family", ParameterType.QueryString);
                    request.AddParameter("deliveryMethod", "", ParameterType.QueryString);
                    

                    response = client.Execute(request);
                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        responseCode = (int)ResponseCode.InvalidMSISDN;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }

                    var cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = cartResponse.Payment.TotalVatIncluded;

                        foreach (FamilySimCard sim in cartResponse.SimCards)
                        {
                            SimsList += "--" + sim.MSISDN;

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;

                            }

                            if (sim.PlanPrice != 0)
                            {
                                if (!postpaidproducts.Contains(sim.SavedPlans.FirstOrDefault().ProductCode))
                                {
                                    planprice = (decimal)sim.PlanPrice;
                                    decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                    decimal PlanPriceVATAmount = Math.Ceiling(((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                    decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                    lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                    amount += PlanPriceCostVatIncluded;
                                }
                                else
                                {
                                    if (cartResponse.AdvancePayment == 0)
                                    {
                                        planprice = (decimal)sim.PlanPrice;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;
                                    }
                                    else if (cartResponse.AdvancePayment != 0)
                                    {
                                        planprice = (decimal)cartResponse.AdvancePayment;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;

                                    }
                                }
                            }

                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                            }


                            if (sim.Extras != null && sim.Extras.Count > 0)
                            {
                                decimal Extras = (decimal)sim.Extras.Sum(n => n.Price);
                                decimal ExtrasFinalCost = Math.Ceiling((Extras * multiplier)) / multiplier;
                                decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal ExtrasPriceCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = ExtrasPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = sim.MSISDN });
                                amount += ExtrasPriceCostVatIncluded;
                            }

                            decimal NumberCost = sim.NumberDiscountedPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            if (sim.SimPrice != 0 && sim.DevicePrice == 0)
                            {
                                decimal SIMCost = !isPlansSelected ? (decimal)sim.SimPrice : 0;
                                decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                                decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                                if (SIMCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = sim.MSISDN });
                                amount += SIMCost;
                            }
                        }
                    }

                    if (cartResponse.OutstandingAmount != 0)
                    {
                        decimal OutstandingPrice = (decimal)cartResponse.OutstandingAmount;
                        decimal OutstandingFinalCost = Math.Ceiling((OutstandingPrice * multiplier)) / multiplier;
                        decimal OutstandingVATAmount = Math.Ceiling(((OutstandingFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal OutstandingVatIncluded = Math.Ceiling((OutstandingFinalCost + OutstandingVATAmount) * multiplier) / multiplier;

                        lstpayment.Add(new PaymentItem() { Amount = OutstandingVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = cartResponse.SimCards.FirstOrDefault().MSISDN });
                        amount += OutstandingVatIncluded;
                    }
                    if (cartResponse.Deposit != 0)
                    {
                        amount += cartResponse.Deposit;
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = (int)ResponseCode.EmailIsNullOrEmpty;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }
                    else
                    {
                        responseCode = (int)ResponseCode.InvalidCreditCard;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }

                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                    Registration userReg = db.Registration.Where(p => p.ID == regId && p.IsActive == true).FirstOrDefault();
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();

                    if (number == null)
                    {
                        number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 8 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();
                    }
                    //string BenefitedUID = userReg.AccountNumber;
                    //if (number != null && (number.CRMAccountID != null || number.CRMAccountID != string.Empty))
                    //{
                    //    BenefitedUID = number.CRMAccountID;
                    //}

                    string MainUaid = userReg.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = number.CRMAccountID;
                    }

                    // here
                    //    var savedPlanList = cartResponse.SimCards.SelectMany(x => x.SavedPlans).ToList();
                    //    string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

                    //if (postpaidproducts.Contains(productCode))
                    //{

                    //    EvaluateCustomerResponse evaluateCustomerResponse = null;

                    //    Registration userAccount = db.Registration.FirstOrDefault(x => x.ID == regId);
                    //    CustomerEligibililty customerEligibililtyInfo = db.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                    //    if (customerEligibililtyInfo != null)
                    //    {
                    //        evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = planprice.ToString(), TransactionType = 1 });
                    //    }
                    //    if (evaluateCustomerResponse != null)
                    //    {
                    //        decimal advancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                    //        decimal deposit = evaluateCustomerResponse.DepositAmount;

                    //        if (deposit != 0)
                    //        {
                    //            amount = amount + deposit;
                    //        }
                    //        if (advancePayment != 0)
                    //        {
                    //            amount = amount + advancePayment;
                    //        }
                    //    }
                    //}
                    //--------------------------------------------------------------------------
                    int? PaymentTransactionsId = null;
                    string PAYID = "";
                    string Status = "";
                    string OrderId = "";
                    string HtmlAnswer = "";
                    string Acquirer_Response_Code = "";
                    string Processor_Response_Code = "";
                    string NCERROR = "";
                    string ErrorMessage = "";
                    if (IsKSA)
                    {
                        AuthorizeRequest authorizeRequest = new AuthorizeRequest();
                       
                            authorizeRequest.Items = lstpayment.ToArray();
                            authorizeRequest.EmailAddresss = emailAddresss;
                            authorizeRequest.UserIp = userIp;
                            authorizeRequest.UID = MainUaid;
                            authorizeRequest.Channel = ChannelID;
                            authorizeRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                            authorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString() + "_Auth";
                            authorizeRequest.CardId = credit.CreditID;
                            authorizeRequest.PaymentTransActionId = -1;
                            authorizeRequest.IsOnlinePayment = true;
                            authorizeRequest.Benefited_UID = MainUaid;
                            authorizeRequest.CVV = CVV;
                        var cardInfo = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) authorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                        else authorizeRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        authorizeRequest.CVV = "";

                        
                        var Authpaymentresponse = paymentgateway.Authorize(authorizeRequest, number.BookedNumber);
                        PaymentTransactionsId = Authpaymentresponse.PaymentTransactionsId;
                        PAYID = Authpaymentresponse.PAYID;
                        OrderId = Authpaymentresponse.OrderId;
                        Status = Authpaymentresponse.Status;
                        HtmlAnswer = Authpaymentresponse.HtmlAnswer;
                        NCERROR = Authpaymentresponse.NCERROR;
                        Acquirer_Response_Code = Authpaymentresponse?.Acquirer_Response_Code;
                        Processor_Response_Code= Authpaymentresponse?.Processor_Response_Code;
                        ErrorMessage = Authpaymentresponse.response?.ErrorMessage;
                    }
                    else
                    {
                        PaymentRequest paymentRequest = new PaymentRequest();
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = emailAddresss;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = MainUaid;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                        var cardInfo = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                        else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                        paymentRequest.CardId = credit.CreditID;
                        paymentRequest.PaymentTransActionId = -1;
                        paymentRequest.IsOnlinePayment = true;
                        paymentRequest.Benefited_UID = MainUaid;
                        paymentRequest.CVV = CVV;
                        paymentresponse = paymentgateway.Pay(paymentRequest, number.BookedNumber);
                        PaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                        PAYID = paymentresponse.PAYID;
                        OrderId = paymentresponse.OrderId;
                        Status = paymentresponse.Status;
                        HtmlAnswer = paymentresponse.HtmlAnswer;
                        NCERROR = paymentresponse.NCERROR;
                        Acquirer_Response_Code = paymentresponse?.Acquirer_Response_Code;
                        Processor_Response_Code = paymentresponse?.Processor_Response_Code;
                        ErrorMessage = paymentresponse.response?.ErrorMessage;
                    }





                    //paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), emailAddresss, -1, string.Empty, DeviceID, number.BookedNumber, string.Empty, string.Empty, userIp, lstpayment.ToArray(), userReg.AccountNumber);
                    int ServiceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                    if (IsKSA) ServiceId= (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment;

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = PaymentTransactionsId,
                        ServiceId = ServiceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = amount,
                        PAYID = PAYID,
                        OrderID = OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();
                    foreach (FamilySimCard sim in cartResponse.SimCards)
                    {
                        //SimsList += "--" + sim.MSISDN + " -NumberPrice " + sim.NumberPrice + " -Allowance: " + sim.Allowance;

                        if (/*sim.IsMonthlyTopup && */sim.Allowance != 0)
                        {
                            var oneTimeRecharge = new OneTimeRechargeByCardLog
                            {
                                ServicePayment = servicePayment,
                                MSISDN = sim.MSISDN,
                                Status = 1,
                                CreationDate = DateTime.Now,
                                CheckPaymentDate = DateTime.Now,
                                Amount = sim.Allowance
                            };
                            db.OneTimeRechargeByCardLog.Add(oneTimeRecharge);
                        }
                        // string cartNUmber = sim.MSISDN.StartsWith(COUNTRY_CODE) ? sim.MSISDN : (sim.MSISDN.StartsWith("0") ? COUNTRY_CODE + sim.MSISDN.Substring(1) : COUNTRY_CODE + sim.MSISDN);
                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(n => n.BookedNumber == sim.MSISDN && n.ReservationStatus == 1 && n.BookingStatus == 0).FirstOrDefault();
                        paidNumber.ServicePayment = servicePayment;
                        paidNumber.ServicePaymentId = servicePayment.ID;
                        //Add Payment on the user selected plan table 
                        UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == paidNumber.ID && x.RegId == paidNumber.RegId);
                        if (UserPlan != null && UserPlan.ServicePaymentId == null)
                            UserPlan.ServicePayment = servicePayment;
                        else if (UserPlan != null && UserPlan.ServicePaymentId != null && !(db.ServicePayment.Any(x => x.ID == UserPlan.ServicePaymentId && x.ServiceId == 22 && x.IsServiceDelivered == true && x.IsConfirmed == true)))
                            UserPlan.ServicePayment = servicePayment;

                    }
                    db.SaveChanges();

                    if (Convert.ToInt32(Status) == 0 && !string.IsNullOrEmpty(HtmlAnswer))
                    {
                        responseCode = 0;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == 20)
                    {
                        paymentonetimeresults.HTML_ANSWER = HtmlAnswer;
                        paymentonetimeresults.OrderID = OrderId;
                        paymentonetimeresults.Status = "2";
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.WaitingPaymentIdentification;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == 5)
                    {
                        paymentonetimeresults.Response.ErrorMessage = NCERROR;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.Thecardisalreadyinuse;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == -11 || Convert.ToInt32(Status) == 302)
                    {
                        paymentonetimeresults.Response.ErrorMessage = ErrorMessage;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.CardExpired;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == 301)
                    {
                        paymentonetimeresults.Response.ErrorMessage = ErrorMessage;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.CardIsRemoved;
                        return paymentonetimeresults;
                    }
                    else if (!string.IsNullOrWhiteSpace(Acquirer_Response_Code) && (Acquirer_Response_Code == "0" || Acquirer_Response_Code == "00"))
                    {
                        paymentonetimeresults.Response.ErrorMessage = Acquirer_Response_Code;
                        db.SaveChanges();
                        responseCode = paymentgateway.AcurierPaymnetResponseCode(Acquirer_Response_Code);
                        return paymentonetimeresults;
                    }
                    else
                    {
                        paymentonetimeresults.Response.ErrorMessage = NCERROR;
                        db.SaveChanges();
                        if (!string.IsNullOrEmpty(Processor_Response_Code))
                        {

                            var ErrorMappingResponseCode = paymentgateway.ErrorMapping(int.Parse(Processor_Response_Code));
                            responseCode = (int)ErrorMappingResponseCode;
                            if (IsKSA)
                            {
                                var Msg = (new Described<ResponseCode>(ErrorMappingResponseCode)).ToString();
                                var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).OrderByDescending(x => x.Id).FirstOrDefault();
                                string Summary = $"Email: {customerAgeRange.Booked_Numbers.Email} , MSISDN: {customerAgeRange.Booked_Numbers.BookedNumber} , reason: {Msg}(errorcode: {Processor_Response_Code})";
                                string description = "Failed to authorize the payment details of the customer.";
                                paymentgateway.AddCRMTicketWhenPaymentFailed(Processor_Response_Code, contactNumberForCRMTicket, number.BookedNumber, customerAgeRange.Booked_Numbers.Email, TicketCategory, SubTicketCategory, Summary, description);

                            }
                        }
                        else
                        {
                            responseCode = (int)ResponseCode.PaymentError;
                        }
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return paymentonetimeresults;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
                    responseCode = (int)ResponseCode.FAILED;
                    return paymentonetimeresults;
                }
            }
        }

        /// <summary>
        /// Process Payment Response From External Party (check Payment Status)
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {
                        PlanTransactionHistory PlanTransactionHistory = db.PlanTransactionHistory.FirstOrDefault(x => x.PaymentTransactionsID == servicepayment.PaymentTransactionId);
                        using (POPlanServices POPlanServices = new POPlanServices())
                        {
                            servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                            planservices.NotifyOnlinePaymentSREProcessStartAsync(servicepayment.MSISDN, servicepayment.ServiceId, PlanTransactionHistory?.PlanID?.ToIntegerList(), out resultCode);
                            if (PlanTransactionHistory != null)
                            {
                                switch (servicepayment.ServiceId)
                                {
                                    case (int)eTransactionType.Booster:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeBooster;
                                        break;

                                    case (int)eTransactionType.ResumePlan:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeResumePlan;
                                        break;

                                    case (int)eTransactionType.Roaming:
                                        //POPlanServices.Subscribe(new SubscribeRequest {PayId= PlanTransactionHistory.PAYID,ServiceIds=PlanTransactionHistory.PlanID.ToIntegerList(),ProcessAction=eProcessAction.Subscribe,TransactionId=(int)PlanTransactionHistory.PaymentTransactionsID,CustomerInfo=new SRECustomerInfo { UID=PlanTransactionHistory.Registration.AccountNumber,ProductCode= Convert.ToInt32(PlanTransactionHistory.Registration.ProductCode),MSISDN=PlanTransactionHistory.MSISDN} }, out resultCode);
                                        break;

                                    case (int)eTransactionType.RetryRenewal:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.RetryRenewal;
                                        break;
                                }
                                db.SaveChanges();
                            }
                        }
                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                    responseCode = -1;
                else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    responseCode = -8;
                else if (!string.IsNullOrEmpty(result?.Processor_Response_Code) || result.response?.Code != null)
                {
                    int Response_Code = 0;
                    if (!string.IsNullOrEmpty(result?.Processor_Response_Code))
                    {
                        Response_Code = int.Parse(result.Processor_Response_Code);
                    }
                    else
                    {
                        Response_Code = result.response.Code;

                    }
                    responseCode =(int)paymentGateWayAPIs.ErrorMapping(Response_Code);
                }
                else
                    responseCode = -2;
                return false;
            }
        }

        /// <summary>
        /// Get Plan Price in case Booster = 1,Roaming = 2,ResumePlan = 3
        /// </summary>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetPlanPrice(List<int> planIds, int regId)
        {
            PlanPrice planPrice;
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            planPrice = planservices.GetPackagePrice(new SubscribeRequest { ServiceIds = planIds, CustomerInfo = new SRECustomerInfo { ProductCode = planservices.GetProductCode(regId) } }, true, out resultCode);
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                return planPrice.NetCost;
            }
            return -1;
        }

        /// <summary>
        /// Get Next Renewable Plans Price in case  RetryRenewal = 4
        /// </summary>
        /// <param name="msisdn"></param>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetNextRenewablePlansPrice(string msisdn, out List<int> planIds)
        {
            PlanPrice packageprice = new PlanPrice();
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            packageprice = planservices.GetNextRenewablePlansPrice(msisdn, out resultCode);
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                if (packageprice != null)
                {
                    planIds = packageprice.ServiceIds;
                    return packageprice.NetCost;
                }
                else
                {
                    planIds = new List<int>();
                    return 0;
                }
            }
            planIds = new List<int>();
            return -1;
        }

        /// <summary>
        /// Get Pending Payments
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        public bool GetPendingPayments(int serviceType, int regId)
        {
            bool result = false;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            result = paymentsmanagement.CheckPendingPayments(serviceType, regId, false);
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        {
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            var paymentTransactions = paymentgateway.ConfirmUIPaymentAsync(orderID, string.Empty);
            if (paymentTransactions.ID > 0)
            {
                return new PaymentTransactionByOrderIDResult
                {
                    Response = (new ValidationMsg())[ResponseCode.Success].Result,
                    PaymentStatus = Convert.ToInt32(Core.Utilites.PaymentStatus.PaymentConfirmed),
                    PaymentStatusDec = Core.Utilites.PaymentStatus.PaymentConfirmed.ToString()
                };
            }
            else
            {
                var paymentTransactionsByOrderID = paymentgateway.GetPaymentTransactionsByOrderIDs(new List<string> { orderID });
                if (paymentTransactionsByOrderID.Count > 0)
                {
                    var paymentTransaction = paymentTransactionsByOrderID.FirstOrDefault();
                    return new PaymentTransactionByOrderIDResult
                    {
                        Response = (new ValidationMsg())[ResponseCode.Success].Result,
                        PaymentStatus = Convert.ToInt32(paymentTransaction.PaymentStatus),
                        PaymentStatusDec = paymentTransaction.PaymentStatus.ToString()
                    };
                }
                else
                {
                    return new PaymentTransactionByOrderIDResult { Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result };
                }
            }
        }

        public SubmitFamilyTransOnlinePaymentResponse SubmitFamilyTransApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string process, int regId, out int responseCode)
        {
            SubmitFamilyTransOnlinePaymentResponse paymentonetimeresults = new SubmitFamilyTransOnlinePaymentResponse();
            decimal amount = 0;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string SimsList = "Payment For ";
            POPlanServices planServices = new POPlanServices();
            List<Service> Services = null;
            ResultCode resultCode = null;
            List<eServiceChargingType> serviceChargingType = new List<eServiceChargingType>();
            serviceChargingType.Add(eServiceChargingType.Booster);
            serviceChargingType.Add(eServiceChargingType.RenewableBundle);
            serviceChargingType.Add(eServiceChargingType.NonRenewableBundle);
            Services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId), ServiceChargingType = serviceChargingType }, out resultCode);

            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            decimal planprice = 0;
            PaymentClientResponse paymentresponse;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CartAPIURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);
                    request.AddParameter("UIProcess", process, ParameterType.QueryString);
                    request.AddParameter("deliveryMethod", null, ParameterType.QueryString);

                    response = client.Execute(request);
                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        responseCode = (int)ResponseCode.InvalidMSISDN;
                        return new SubmitFamilyTransOnlinePaymentResponse();
                    }

                    var cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = cartResponse.Payment.TotalVatIncluded;

                        foreach (FamilySimCard sim in cartResponse.SimCards)
                        {
                            SimsList += "--" + sim.MSISDN;

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;
                            }
                            //adding plan price
                            if (sim.PlanPrice != 0)
                            {
                                // for prepaid
                                if (!postpaidproducts.Contains(sim.SavedPlans.FirstOrDefault().ProductCode))
                                {
                                    planprice = (decimal)sim.PlanPrice;
                                    decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                    decimal PlanPriceVATAmount = Math.Ceiling(((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                    decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                    lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                    amount += PlanPriceCostVatIncluded;
                                }
                                else
                                {
                                    // for postpaid we're ignoring the vat amount for the plan
                                    if (cartResponse.AdvancePayment == 0)
                                    {
                                        planprice = (decimal)sim.PlanPrice;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;
                                    }
                                    else if (cartResponse.AdvancePayment != 0)
                                    {
                                        planprice = (decimal)cartResponse.AdvancePayment;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;

                                    }
                                }
                            }
                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                            }

                            if (sim.Extras != null && sim.Extras.Count > 0)
                            {
                                decimal ExtrasPrice = (decimal)sim.Extras.Sum(n => n.Price);
                                decimal ExtrasPriceFinalCost = Math.Ceiling((ExtrasPrice * multiplier)) / multiplier;
                                decimal ExtrasPriceVATAmount = Math.Ceiling(((ExtrasPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal ExtrasPriceCostVatIncluded = Math.Ceiling((ExtrasPriceFinalCost + ExtrasPriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = ExtrasPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = sim.MSISDN });
                                amount += ExtrasPriceCostVatIncluded;
                            }

                            decimal NumberCost = sim.NumberDiscountedPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            if (sim.SimPrice != 0 && sim.DevicePrice == 0)
                            {
                                decimal SIMCost = !isPlansSelected ? (decimal)sim.SimPrice : 0;
                                decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                                decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                                if (SIMCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = sim.MSISDN });
                                amount += SIMCost;
                            }
                        }
                    }
                    if (cartResponse.Deposit != 0)
                    {
                        amount += cartResponse.Deposit;
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = (int)ResponseCode.EmailIsNullOrEmpty;
                        return new SubmitFamilyTransOnlinePaymentResponse();
                    }
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }
                    else
                    {
                        responseCode = (int)ResponseCode.InvalidCreditCard;
                        return new SubmitFamilyTransOnlinePaymentResponse();
                    }

                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                    Registration userReg = db.Registration.Where(p => p.ID == regId && p.IsActive == true).FirstOrDefault();
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();



                    string MainUaid = number.Registration.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = number.CRMAccountID;
                    }

                    //var savedPlanList = cartResponse.SimCards.SelectMany(x => x.SavedPlans).ToList();
                    //string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

                    //if (postpaidproducts.Contains(productCode))
                    //{

                    //    EvaluateCustomerResponse evaluateCustomerResponse = null;

                    //    Registration userAccount = db.Registration.FirstOrDefault(x => x.ID == regId);
                    //    CustomerEligibililty customerEligibililtyInfo = db.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                    //    if (customerEligibililtyInfo != null)
                    //    {
                    //        evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = planprice.ToString(), TransactionType = 1 });
                    //    }
                    //    if (evaluateCustomerResponse != null)
                    //    {
                    //        decimal advancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                    //        decimal deposit = evaluateCustomerResponse.DepositAmount;

                    //        if (deposit != 0)
                    //        {
                    //            amount = amount + deposit;
                    //        }
                    //        if (advancePayment != 0)
                    //        {
                    //            amount = amount + advancePayment;
                    //        }
                    //    }
                    //}
                    int? PaymentTransactionsId = null;
                    string PAYID = "";
                    string Status = "";
                    string OrderId = "";
                    int serviceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                    if (IsKSA)
                    {
                        serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment;
                        AuthorizeRequest paymentRequest = new AuthorizeRequest();
                        paymentRequest.Apple_Header = new AppleHeader();
                        paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
                        paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                        paymentRequest.Apple_Data = apple_data;
                        paymentRequest.Apple_Signature = apple_signature;
                        paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                        paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                        paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                        paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                        paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                        paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = emailAddresss;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = MainUaid;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.IsOnlinePayment = false;
                        paymentRequest.Benefited_UID = MainUaid;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString()+ "_Auth";
                        var Authpaymentresponse = paymentgateway.Authorize(paymentRequest, number.BookedNumber);
                        PaymentTransactionsId = Authpaymentresponse.PaymentTransactionsId;
                        PAYID = Authpaymentresponse.PAYID;
                        Status= Authpaymentresponse.Status;
                        OrderId = Authpaymentresponse.OrderId;
                    }
                    else
                    {
                        PaymentRequest paymentRequest = new PaymentRequest();
                        paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                        paymentRequest.Apple_Data = apple_data;
                        paymentRequest.Apple_Signature = apple_signature;
                        paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                        paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                        paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                        paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                        paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                        paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                        //paymentRequest.Apple_PaymentMethod = Payment_type;
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = emailAddresss;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = MainUaid;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                        paymentRequest.Device = DeviceID;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.IsOnlinePayment = false;
                        paymentRequest.Benefited_UID = MainUaid;

                        paymentresponse = paymentgateway.Pay(paymentRequest, number.BookedNumber);
                        //paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), emailAddresss, -1, string.Empty, DeviceID, number.BookedNumber, string.Empty, string.Empty, userIp, lstpayment.ToArray(), userReg.AccountNumber);
                        PaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                        PAYID = paymentresponse.PAYID;
                        Status = paymentresponse.Status;
                        OrderId = paymentresponse.OrderId;
                    }
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = PaymentTransactionsId,
                        ServiceId = serviceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.ApplePay,
                        Amount = amount,
                        PAYID = PAYID,
                        OrderID = OrderId
                    };
                    db.ServicePayment.Add(servicePayment);

                    foreach (FamilySimCard sim in cartResponse.SimCards)
                    {
                        //SimsList += "--" + sim.MSISDN + " -NumberPrice " + sim.NumberPrice + " -Allowance: " + sim.Allowance;

                        if (/*sim.IsMonthlyTopup && */sim.Allowance != 0)
                        {
                            var oneTimeRecharge = new OneTimeRechargeByCardLog
                            {
                                ServicePayment = servicePayment,
                                MSISDN = sim.MSISDN,
                                Status = 1,
                                CreationDate = DateTime.Now,
                                CheckPaymentDate = DateTime.Now,
                                Amount = sim.Allowance
                            };
                            db.OneTimeRechargeByCardLog.Add(oneTimeRecharge);
                        }
                        // string cartNUmber = sim.MSISDN.StartsWith(COUNTRY_CODE) ? sim.MSISDN : (sim.MSISDN.StartsWith("0") ? COUNTRY_CODE + sim.MSISDN.Substring(1) : COUNTRY_CODE + sim.MSISDN);
                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(n => n.BookedNumber == sim.MSISDN && n.ReservationStatus == 1 && n.BookingStatus == 0).FirstOrDefault();
                        paidNumber.ServicePayment = servicePayment;
                        //Add Payment on the user selected plan table 
                        UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == paidNumber.ID && x.RegId == paidNumber.RegId);
                        if (UserPlan != null)
                            UserPlan.ServicePayment = servicePayment;
                    }
                    db.SaveChanges();
                    //LP.WSC.Micro.PaymentManagement.API.PaymentManagement paymentManagement = new LP.WSC.Micro.PaymentManagement.API.PaymentManagement();
                    //bool confirmationResult = ConfirmOnlinePaymentTransaction(OrderId, Status, out responseCode);
                    bool confirmationResult = ConfirmOnlinePaymentTransactionApplePay(OrderId, Status, out responseCode);
                    
                    return (new SubmitFamilyTransOnlinePaymentResponse { Response = new Core.General.ResponseResult { Code = responseCode, IsSuccess = confirmationResult } });

                    //if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    //{
                    //    responseCode = 0;
                    //    return paymentonetimeresults;
                    //}
                    //else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    //{
                    //    paymentonetimeresults.HTML_ANSWER = paymentresponse.HtmlAnswer;
                    //    paymentonetimeresults.OrderID = paymentresponse.OrderId;
                    //    paymentonetimeresults.Status = "2";
                    //    db.SaveChanges();
                    //    responseCode = (int)ResponseCode.WaitingPaymentIdentification;
                    //    return paymentonetimeresults;
                    //}
                    //else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    //{
                    //    paymentonetimeresults.Response.ErrorMessage = paymentresponse.NCERROR;
                    //    db.SaveChanges();
                    //    responseCode = (int)ResponseCode.Thecardisalreadyinuse;
                    //    return paymentonetimeresults;
                    //}
                    //else if (string.IsNullOrWhiteSpace(paymentresponse?.Acquirer_Response_Code))
                    //{
                    //    paymentonetimeresults.Response.ErrorMessage = paymentresponse.Acquirer_Response_Code;
                    //    db.SaveChanges();
                    //    responseCode = paymentgateway.AcurierPaymnetResponseCode(paymentresponse.Acquirer_Response_Code);
                    //    return paymentonetimeresults;
                    //}
                    //else
                    //{
                    //    paymentonetimeresults.Response.ErrorMessage = paymentresponse.NCERROR;
                    //    db.SaveChanges();
                    //    responseCode = (int)ResponseCode.PaymentError;
                    //    HttpClientContext.Add("ResponseCode", "PaymentError");
                    //    return paymentonetimeresults;
                    //}
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "SubmitFamilyTransApplePay");
                    responseCode = (int)ResponseCode.FAILED;
                    return paymentonetimeresults;
                }
            }
        }


        public SubmitFamilyTransactionOnlinePaymentResult PayFamily(string Alias, string CustomerName, string CVV, string process, bool SaveCard, int regId, out int responseCode)
        {
            SubmitFamilyTransactionOnlinePaymentResult paymentonetimeresults = new SubmitFamilyTransactionOnlinePaymentResult();
            decimal amount = 0;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string SimsList = "Payment For ";
            POPlanServices planServices = new POPlanServices();
            List<Service> Services = null;
            ResultCode resultCode = null;
            List<eServiceChargingType> serviceChargingType = new List<eServiceChargingType>();
            serviceChargingType.Add(eServiceChargingType.Booster);
            serviceChargingType.Add(eServiceChargingType.RenewableBundle);
            serviceChargingType.Add(eServiceChargingType.NonRenewableBundle);
            Services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId), ServiceChargingType = serviceChargingType }, out resultCode);

            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            decimal planprice = 0;
            PaymentClientResponse paymentresponse;
            AuthorizeClientResponse Authpaymentresponse;
            using (WSCEntities db = new WSCEntities())
            {
                ////----------------------Check for Anouther Payment For done For The Same Type ------------------------------
                //ServicePayment oldPayment = db.ServicePayment.FirstOrDefault(x => x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.FamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment));
                //if (oldPayment != null)
                //{
                //    if (oldPayment.IsServiceDelivered == true && oldPayment.IsConfirmed == true && oldPayment.CreationDate.AddSeconds(30)>DateTime.Now)
                //    {
                //        responseCode = (int)ResponseCode.ThereIsASuccessPaymentForthisUser;
                //        return new SubmitFamilyTransactionOnlinePaymentResult();
                //    }

                //    if (oldPayment.IsServiceDelivered != true && oldPayment.IsConfirmed != true && (oldPayment.PaymentTransactionId != 0 && oldPayment.PaymentTransactionId != null))
                //    {
                //        var pay = new PaymentGateWayAPIs();
                //        var payment = pay.GetPaymentTransactionById(oldPayment.PaymentTransactionId ?? 0);

                //        if (payment.StatusID == 3)
                //        {
                //            responseCode = (int)ResponseCode.ThereIsAPendingPaymentforthisUser;
                //            return new SubmitFamilyTransactionOnlinePaymentResult();

                //        }
                //        else if (payment.StatusID == 4)
                //        {
                //            //ConfiermPaymentAndCommitNumber(oldPayment.PaymentTransactionId ?? 0, oldPayment.OrderID, ePaymentStatus.COMPLETED);
                //            responseCode = (int)ResponseCode.ThereIsASuccessPaymentForthisUser;
                //            return new SubmitFamilyTransactionOnlinePaymentResult();
                //        }

                //    }
                //}

                ////----------------------------------------------------------------------------------------------------------
                try
                {
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CartAPIURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);
                    request.AddParameter("UIProcess", process, ParameterType.QueryString);
                    request.AddParameter("deliveryMethod", null, ParameterType.QueryString);

                    response = client.Execute(request);
                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        responseCode = (int)ResponseCode.InvalidMSISDN;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }

                    var cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = cartResponse.Payment.TotalVatIncluded;

                        foreach (FamilySimCard sim in cartResponse.SimCards)
                        {
                            SimsList += "--" + sim.MSISDN;

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;
                            }

                            //adding plan price
                            if (sim.PlanPrice != 0)
                            {
                                // for prepaid
                                if (!postpaidproducts.Contains(sim.SavedPlans.FirstOrDefault().ProductCode))
                                {
                                    planprice = (decimal)sim.PlanPrice;
                                    decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                    decimal PlanPriceVATAmount = Math.Ceiling(((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                    decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                    lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                    amount += PlanPriceCostVatIncluded;
                                }
                                else
                                {
                                    // for postpaid we're ignoring the vat amount for the plan
                                    if (cartResponse.AdvancePayment == 0)
                                    {
                                        planprice = (decimal)sim.PlanPrice;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;
                                    }
                                    else if (cartResponse.AdvancePayment != 0)
                                    {
                                        planprice = (decimal)cartResponse.AdvancePayment;
                                        decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                        decimal PlanPriceVATAmount = 0;
                                        decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;

                                    }
                                }
                            }
                            //if (sim.PlanPrice != 0)
                            //{
                            //    planprice = (decimal)sim.PlanPrice;
                            //    decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                            //    decimal PlanPriceVATAmount = Math.Ceiling(((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            //    decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                            //    lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                            //    amount += PlanPriceCostVatIncluded;
                            //}

                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                            }

                            if (sim.Extras != null && sim.Extras.Count > 0)
                            {
                                decimal Extras = (decimal)sim.Extras.Sum(n => n.Price);
                                decimal ExtrasFinalCost = Math.Ceiling((Extras * multiplier)) / multiplier;
                                decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal ExtrasPriceCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = ExtrasPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = sim.MSISDN });
                                amount += ExtrasPriceCostVatIncluded;
                            }

                            decimal NumberCost = sim.NumberDiscountedPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            if (sim.SimPrice != 0 && sim.DevicePrice == 0)
                            {
                                decimal SIMCost = !isPlansSelected ? (decimal)sim.SimPrice : 0;
                                decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                                decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                                if (SIMCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = sim.MSISDN });
                                amount += SIMCost;
                            }
                        }



                        if (cartResponse.OutstandingAmount != 0)
                        {
                            decimal OutstandingPrice = (decimal)cartResponse.OutstandingAmount;
                            decimal OutstandingFinalCost = Math.Ceiling((OutstandingPrice * multiplier)) / multiplier;
                            decimal OutstandingVATAmount = Math.Ceiling(((OutstandingFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal OutstandingVatIncluded = Math.Ceiling((OutstandingFinalCost + OutstandingVATAmount) * multiplier) / multiplier;

                            lstpayment.Add(new PaymentItem() { Amount = OutstandingVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = cartResponse.SimCards.FirstOrDefault().MSISDN });
                            amount += OutstandingVatIncluded;
                        }

                        if (cartResponse.Deposit != 0)
                        {
                            amount += cartResponse.Deposit;
                        }

                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = (int)ResponseCode.EmailIsNullOrEmpty;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }
                    int currentCreditCardId = -99;
                    //UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    //if (credit != null)
                    //{
                    //    currentCreditCardId = credit.CreditID;
                    //}
                    //else
                    //{
                    //    responseCode = (int)ResponseCode.InvalidCreditCard;
                    //    return new SubmitFamilyTransactionOnlinePaymentResult();
                    //}

                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                    Registration userReg = db.Registration.Where(p => p.ID == regId && p.IsActive == true).FirstOrDefault();
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();

                    if (number == null)
                    {
                        number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 8 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();
                    }
                    //string BenefitedUID = userReg.AccountNumber;
                    //if (number != null && (number.CRMAccountID != null || number.CRMAccountID != string.Empty))
                    //{
                    //    BenefitedUID = number.CRMAccountID;
                    //}

                    string MainUaid = userReg.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = number.CRMAccountID;
                    }
                    // fpr postpaid
                    //var savedPlanList = cartResponse.SimCards.SelectMany(x => x.SavedPlans).ToList();
                    //string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

                    //if (postpaidproducts.Contains(productCode))
                    //{

                    //    EvaluateCustomerResponse evaluateCustomerResponse = null;

                    //    Registration userAccount = db.Registration.FirstOrDefault(x => x.ID == regId);
                    //    CustomerEligibililty customerEligibililtyInfo = db.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                    //    if (customerEligibililtyInfo != null)
                    //    {
                    //        evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = planprice.ToString(), TransactionType = 1 });
                    //    }
                    //    if (evaluateCustomerResponse != null)
                    //    {
                    //        decimal advancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                    //        decimal deposit = evaluateCustomerResponse.DepositAmount;

                    //        if (deposit != 0)
                    //        {
                    //            amount = amount + deposit;
                    //        }
                    //        if (advancePayment != 0)
                    //        {
                    //            amount = amount + advancePayment;
                    //        }
                    //    }
                    //}
                    // New Implementation //
                    int? PaymentTransactionsId = null;
                    string PAYID = "";
                    string Status = "";
                    string OrderId = "";
                    string HtmlAnswer = "";
                    string Acquirer_Response_Code = "";
                    string Processor_Response_Code = "";
                    string NCERROR = "";
                    if (IsKSA)
                    {
                        AuthorizeRequest authorizeRequest = new AuthorizeRequest();
                        if (SaveCard)
                        {

                            authorizeRequest.Items = lstpayment.ToArray();
                            authorizeRequest.EmailAddresss = emailAddresss;
                            authorizeRequest.UserIp = userIp;
                            authorizeRequest.UID = MainUaid;
                            authorizeRequest.Channel = ChannelID;
                            authorizeRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                            authorizeRequest.CardAlias = Alias;
                            authorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString()+"_Auth";

                            authorizeRequest.Benefited_UID = MainUaid;
                            authorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            authorizeRequest.rememberCard = true;
                        }
                        else
                        {

                            authorizeRequest.Items = lstpayment.ToArray();
                            authorizeRequest.EmailAddresss = emailAddresss;
                            authorizeRequest.UserIp = userIp;
                            authorizeRequest.UID = MainUaid;
                            authorizeRequest.Channel = ChannelID;
                            authorizeRequest.PaymentMethodID = eMethodID.PURCHASE;
                            authorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString()+"_Auth";
                            authorizeRequest.CardAlias = Alias;
                            authorizeRequest.PaymentTransActionId = -1;
                            authorizeRequest.IsOnlinePayment = true;
                            authorizeRequest.Benefited_UID = MainUaid;
                            authorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            authorizeRequest.CVV = "";

                        }
                        Authpaymentresponse = paymentgateway.Authorize(authorizeRequest, number.BookedNumber);
                        PaymentTransactionsId = Authpaymentresponse.PaymentTransactionsId;
                        PAYID = Authpaymentresponse.PAYID;
                        OrderId = Authpaymentresponse.OrderId;
                        Status= Authpaymentresponse.Status;
                        HtmlAnswer=Authpaymentresponse.HtmlAnswer;
                        NCERROR=Authpaymentresponse.NCERROR;
                        Acquirer_Response_Code = Authpaymentresponse?.Acquirer_Response_Code;
                        Processor_Response_Code=Authpaymentresponse?.Processor_Response_Code;
                    }
                    else
                    {
                        if (SaveCard)
                        {
                            RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                            paymentRequest.CardAlias = Alias;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                            //paymentRequest.PaymentTransActionId = -1;
                            //paymentRequest.IsOnlinePayment = true;
                            paymentRequest.Benefited_UID = MainUaid;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            //paymentRequest.CVV = "";

                            paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);
                            PaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                            PAYID = paymentresponse.PAYID;
                            OrderId = paymentresponse.OrderId;
                            Status = paymentresponse.Status;
                            HtmlAnswer = paymentresponse.HtmlAnswer;
                            NCERROR = paymentresponse.NCERROR;
                            Acquirer_Response_Code = paymentresponse?.Acquirer_Response_Code;
                            Processor_Response_Code = paymentresponse?.Processor_Response_Code;
                            //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                        }

                        else
                        {
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                            paymentRequest.CardAlias = Alias;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = true;
                            paymentRequest.Benefited_UID = MainUaid;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            //paymentRequest.CVV = CVV;





                            paymentresponse = paymentgateway.Pay(paymentRequest, number.BookedNumber);
                            PaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                            PAYID = paymentresponse.PAYID;
                            OrderId = paymentresponse.OrderId;
                            Status = paymentresponse.Status;
                            HtmlAnswer = paymentresponse.HtmlAnswer;
                            NCERROR = paymentresponse.NCERROR;
                            Acquirer_Response_Code = paymentresponse?.Acquirer_Response_Code;
                            Processor_Response_Code = paymentresponse?.Processor_Response_Code;

                            //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                        }
                    }
                    //--------------------------------------------------------------------------
                    ////--------------------------------------------------------------------------
                    //PaymentRequest paymentRequest = new PaymentRequest();
                    //paymentRequest.Items = lstpayment.ToArray();
                    //paymentRequest.EmailAddresss = emailAddresss;
                    //paymentRequest.UserIp = userIp;
                    //paymentRequest.UID = MainUaid;
                    //paymentRequest.Channel = ChannelID;
                    //paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                    //var cardInfo = paymentgateway.GetCreditCardInfo(credit.CreditID);
                    //if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    //else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                    //paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                    //paymentRequest.CardId = credit.CreditID;
                    //paymentRequest.PaymentTransActionId = -1;
                    //paymentRequest.IsOnlinePayment = true;
                    //paymentRequest.Benefited_UID = MainUaid;
                    //paymentRequest.CVV = CVV;



                    //paymentresponse = paymentgateway.Pay(paymentRequest, number.BookedNumber);
                    //paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), emailAddresss, -1, string.Empty, DeviceID, number.BookedNumber, string.Empty, string.Empty, userIp, lstpayment.ToArray(), userReg.AccountNumber);
                    int serviceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                    if (SaveCard)
                        serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;
                    else
                        serviceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                    if (IsKSA)
                    {
                        if (SaveCard)
                            serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard;
                        else
                            serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment;

                    }
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = PaymentTransactionsId,
                        ServiceId = serviceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = amount,
                        PAYID = PAYID,
                        OrderID = OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();
                    foreach (FamilySimCard sim in cartResponse.SimCards)
                    {
                        //SimsList += "--" + sim.MSISDN + " -NumberPrice " + sim.NumberPrice + " -Allowance: " + sim.Allowance;

                        if (/*sim.IsMonthlyTopup && */sim.Allowance != 0)
                        {
                            var oneTimeRecharge = new OneTimeRechargeByCardLog
                            {
                                ServicePayment = servicePayment,
                                MSISDN = sim.MSISDN,
                                Status = 1,
                                CreationDate = DateTime.Now,
                                CheckPaymentDate = DateTime.Now,
                                Amount = sim.Allowance
                            };
                            db.OneTimeRechargeByCardLog.Add(oneTimeRecharge);
                        }
                        // string cartNUmber = sim.MSISDN.StartsWith(COUNTRY_CODE) ? sim.MSISDN : (sim.MSISDN.StartsWith("0") ? COUNTRY_CODE + sim.MSISDN.Substring(1) : COUNTRY_CODE + sim.MSISDN);
                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(n => n.BookedNumber == sim.MSISDN && n.ReservationStatus == 1 && n.BookingStatus == 0).FirstOrDefault();
                        paidNumber.ServicePayment = servicePayment;
                        paidNumber.ServicePaymentId = servicePayment.ID;
                        //Add Payment on the user selected plan table 
                        UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == paidNumber.ID && x.RegId == paidNumber.RegId);
                        if (UserPlan != null && UserPlan.ServicePaymentId == null)
                            UserPlan.ServicePayment = servicePayment;
                        else if (UserPlan != null && UserPlan.ServicePaymentId != null && !(db.ServicePayment.Any(x => x.ID == UserPlan.ServicePaymentId && (x.ServiceId == 22|| x.ServiceId==32) && x.IsServiceDelivered == true && x.IsConfirmed == true)))
                        {
                            UserPlan.ServicePayment = servicePayment;
                            UserPlan.ServicePaymentId = servicePayment.ID;
                        }
                    }
                    db.SaveChanges();

                    if (Convert.ToInt32(Status) == 0 && !string.IsNullOrEmpty(HtmlAnswer))
                    {
                        responseCode = 0;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == 20)
                    {
                        paymentonetimeresults.HTML_ANSWER = HtmlAnswer;
                        paymentonetimeresults.OrderID = OrderId;
                        paymentonetimeresults.Status = "2";
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.WaitingPaymentIdentification;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(Status) == 5)
                    {
                        paymentonetimeresults.Response.ErrorMessage = NCERROR;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.Thecardisalreadyinuse;
                        return paymentonetimeresults;
                    }
                    else if (!string.IsNullOrWhiteSpace(Acquirer_Response_Code) && (Acquirer_Response_Code == "0" || Acquirer_Response_Code == "00"))
                    {
                        paymentonetimeresults.Response.ErrorMessage = Acquirer_Response_Code;
                        db.SaveChanges();
                        responseCode = paymentgateway.AcurierPaymnetResponseCode(Acquirer_Response_Code);
                        return paymentonetimeresults;
                    }
                    else
                    {
                        paymentonetimeresults.Response.ErrorMessage = NCERROR;
                        db.SaveChanges();
                        if (!string.IsNullOrEmpty(Processor_Response_Code))
                        {

                            var ErrorMappingResponseCode = paymentgateway.ErrorMapping(int.Parse(Processor_Response_Code));
                            responseCode = (int)ErrorMappingResponseCode;
                            if (IsKSA)
                            {
                                var Msg = (new Described<ResponseCode>(ErrorMappingResponseCode)).ToString();
                                var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).OrderByDescending(x => x.Id).FirstOrDefault();
                                string Summary = $"Email: {customerAgeRange.Booked_Numbers.Email} , MSISDN: {customerAgeRange.Booked_Numbers.BookedNumber} , reason: {Msg}(errorcode: {Processor_Response_Code})";
                                string description = "Failed to authorize the payment details of the customer.";
                                paymentgateway.AddCRMTicketWhenPaymentFailed(Processor_Response_Code, contactNumberForCRMTicket, number.BookedNumber, customerAgeRange.Booked_Numbers.Email, TicketCategory, SubTicketCategory, Summary, description);
                            }
                        }
                        else
                        {
                            responseCode = (int)ResponseCode.PaymentError;
                        }
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return paymentonetimeresults;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
                    responseCode = (int)ResponseCode.FAILED;
                    return paymentonetimeresults;
                }
            }
        }

        public SubmitFamilyTransactionOnlinePaymentResult FamilyKNET(int regId, out int responseCode)
        {
            SubmitFamilyTransactionOnlinePaymentResult paymentonetimeresults = new SubmitFamilyTransactionOnlinePaymentResult();
            decimal amount = 0;
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string SimsList = "Payment For ";
            POPlanServices planServices = new POPlanServices();
            List<Service> Services = null;
            ResultCode resultCode = null;
            List<eServiceChargingType> serviceChargingType = new List<eServiceChargingType>();
            serviceChargingType.Add(eServiceChargingType.Booster);
            serviceChargingType.Add(eServiceChargingType.RenewableBundle);
            serviceChargingType.Add(eServiceChargingType.NonRenewableBundle);
            Services = planServices.GetServices(new ServiceRequest { ProductCode = planServices.GetProductCode(regId), ServiceChargingType = serviceChargingType }, out resultCode);

            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CartAPIURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);
                    request.AddParameter("UIProcess", "Family", ParameterType.QueryString);

                    response = client.Execute(request);
                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        responseCode = (int)ResponseCode.InvalidMSISDN;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }

                    var cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = cartResponse.Payment.TotalVatIncluded;
                        lstpayment.Add(new PaymentItem() { Amount = paymentAmount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = "" });

                        foreach (FamilySimCard sim in cartResponse.SimCards)
                        {
                            SimsList += "--" + sim.MSISDN;

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;
                            }

                            if (sim.PlanPrice != 0)
                            {
                                decimal planprice = (decimal)sim.PlanPrice;
                                decimal PlanPriceFinalCost = Math.Ceiling((planprice * multiplier)) / multiplier;
                                decimal PlanPriceVATAmount = Math.Ceiling(((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal PlanPriceCostVatIncluded = Math.Ceiling((PlanPriceFinalCost + PlanPriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += PlanPriceCostVatIncluded;
                            }

                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                            }

                            decimal NumberCost = sim.NumberDiscountedPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            if (sim.SimPrice != 0 && sim.DevicePrice == 0)
                            {
                                decimal SIMCost = !isPlansSelected ? (decimal)sim.SimPrice : 0;
                                decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                                decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                                if (SIMCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = sim.MSISDN });
                                amount += SIMCost;
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = (int)ResponseCode.EmailIsNullOrEmpty;
                        return new SubmitFamilyTransactionOnlinePaymentResult();
                    }

                    Registration userReg = db.Registration.Where(p => p.ID == regId && p.IsActive == true).FirstOrDefault();
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1).FirstOrDefault();

                    if (number == null)
                    {
                        number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 8 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();
                    }
                    string MainUaid = userReg.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = number.CRMAccountID;
                    }
                    //--------------------------------------------------------------------------
                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CardAlias = "";
                    paymentRequest.CVV = "";
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.KNet;
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = MainUaid;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.KNetTap;

                    paymentresponse = paymentgateway.Pay(paymentRequest, number.BookedNumber);

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.KNet,
                        Amount = amount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();
                    foreach (FamilySimCard sim in cartResponse.SimCards)
                    {
                        if (/*sim.IsMonthlyTopup && */sim.Allowance != 0)
                        {
                            var oneTimeRecharge = new OneTimeRechargeByCardLog
                            {
                                ServicePayment = servicePayment,
                                MSISDN = sim.MSISDN,
                                Status = 1,
                                CreationDate = DateTime.Now,
                                CheckPaymentDate = DateTime.Now,
                                Amount = sim.Allowance
                            };
                            db.OneTimeRechargeByCardLog.Add(oneTimeRecharge);
                        }
                        // string cartNUmber = sim.MSISDN.StartsWith(COUNTRY_CODE) ? sim.MSISDN : (sim.MSISDN.StartsWith("0") ? COUNTRY_CODE + sim.MSISDN.Substring(1) : COUNTRY_CODE + sim.MSISDN);
                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(n => n.BookedNumber == sim.MSISDN && n.ReservationStatus == 1 && n.BookingStatus == 0).FirstOrDefault();
                        paidNumber.ServicePayment = servicePayment;
                        paidNumber.ServicePaymentId = servicePayment.ID;
                        //Add Payment on the user selected plan table 
                        UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == paidNumber.ID && x.RegId == paidNumber.RegId);
                        if (UserPlan != null)
                            UserPlan.ServicePayment = servicePayment;

                    }
                    db.SaveChanges();

                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        paymentonetimeresults.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        paymentonetimeresults.OrderID = paymentresponse.OrderId;
                        paymentonetimeresults.Status = "2";
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.WaitingPaymentIdentification;
                        return paymentonetimeresults;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        paymentonetimeresults.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.Thecardisalreadyinuse;
                        return paymentonetimeresults;
                    }
                    else if (string.IsNullOrWhiteSpace(paymentresponse?.Acquirer_Response_Code))
                    {
                        paymentonetimeresults.Response.ErrorMessage = paymentresponse.Acquirer_Response_Code;
                        db.SaveChanges();
                        responseCode = paymentgateway.AcurierPaymnetResponseCode(paymentresponse.Acquirer_Response_Code);
                        return paymentonetimeresults;
                    }
                    else
                    {
                        paymentonetimeresults.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = (int)ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return paymentonetimeresults;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
                    responseCode = (int)ResponseCode.FAILED;
                    return paymentonetimeresults;
                }
            }
        }
        public bool ConfirmOnlinePaymentTransactionApplePay(string orderId, string status, out int responseCode)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            POPlanServices planservices = new POPlanServices();
            ResultCode resultCode = null;
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                      
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            foreach (var recharge in recharges)
                            {
                                recharge.Status = 3;
                            }
                            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                            if (IseNET)
                            {
                                var user = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId);
                                var CustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == servicepayment.RegId);
                                var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == CustomerAgeRange.SubRegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.BookingStatus == 0);

                                if (number != null)
                                {
                                    using (var pay = new PaymentGateWayAPIs())
                                    {
                                        var paymentTransactions = pay.GetPaymentTransactionsAllStatusesWithDetailsByUID(user.AccountNumber, servicepayment.CreationDate.AddMinutes(-10), servicepayment.CreationDate.AddMinutes(30));
                                        var transaction = paymentTransactions.FirstOrDefault(x => x.paymentTransactionID == servicepayment.PaymentTransactionId);
                                        if (transaction != null)
                                        {
                                            if (number.IsMNP)
                                            {

                                                var payment = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding);

                                                if (payment != null)
                                                {
                                                    var amount = payment.Amount;
                                                    if (amount > 0)
                                                    {

                                                        string MSISDNWithoutCountry = number.BookedNumber;

                                                        if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                        {
                                                            MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                        }

                                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == "");


                                                        string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                        if (!string.IsNullOrEmpty(transactionId))
                                                            eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });



                                                    }

                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }


                        PlanTransactionHistory PlanTransactionHistory = db.PlanTransactionHistory.FirstOrDefault(x => x.PaymentTransactionsID == servicepayment.PaymentTransactionId);
                        using (POPlanServices POPlanServices = new POPlanServices())
                        {
                            planservices.NotifyOnlinePaymentSREProcessStartAsync(servicepayment.MSISDN, servicepayment.ServiceId, PlanTransactionHistory?.PlanID?.ToIntegerList(), out resultCode);
                            if (PlanTransactionHistory != null)
                            {
                                switch (servicepayment.ServiceId)
                                {
                                    case (int)eTransactionType.Booster:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeBooster;
                                        break;
                                    case (int)eTransactionType.ResumePlan:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeResumePlan;
                                        break;
                                    case (int)eTransactionType.Roaming:
                                        //POPlanServices.Subscribe(new SubscribeRequest {PayId= PlanTransactionHistory.PAYID,ServiceIds=PlanTransactionHistory.PlanID.ToIntegerList(),ProcessAction=eProcessAction.Subscribe,TransactionId=(int)PlanTransactionHistory.PaymentTransactionsID,CustomerInfo=new SRECustomerInfo { UID=PlanTransactionHistory.Registration.AccountNumber,ProductCode= Convert.ToInt32(PlanTransactionHistory.Registration.ProductCode),MSISDN=PlanTransactionHistory.MSISDN} }, out resultCode);
                                        break;
                                    case (int)eTransactionType.RetryRenewal:
                                        //serviceType = Core.wsPaymentGateWay.eServiceTypes.RetryRenewal;
                                        break;

                                }

                            }

                            db.SaveChanges();
                        }


                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {
                    //if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                    //{
                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                        responseCode = -10;
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        responseCode = -8;
                    else if (!string.IsNullOrEmpty(result?.Processor_Response_Code) || result.response?.Code != null)
                    {
                        int Response_Code = 0;
                        if (!string.IsNullOrEmpty(result?.Processor_Response_Code))
                        {
                            Response_Code = int.Parse(result.Processor_Response_Code);
                        }
                        else
                        {
                            Response_Code = result.response.Code;

                        }
                        responseCode = (int)paymentGateWayAPIs.ErrorMapping(Response_Code);
                    }
                    else
                        responseCode = -70;
                    return false;
                }

            }
        }

        [Serializable]
        public enum Services
        {
            BookingNumber = 1,
            OneTimeRecharge = 2,
            RecurrentRecharge = 3,
            ThresholdRecharge = 4,
            subscribBilling = 5,
            PayPostPaidBill = 6,
            IncreaseCreditLimit = 7,
            VerifyCC = 8,
            ExchangePP = 9,
            TopUpForSubAccount = 10

        }
    }
}
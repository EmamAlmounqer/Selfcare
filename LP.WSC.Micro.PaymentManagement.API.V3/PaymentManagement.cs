using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TraccarProxy;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;

namespace LP.WSC.Micro.PaymentManagement.API.V3
{
    public class PaymentManagement
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private bool IsKSA = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IsKSA"] ?? "false");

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
        public SubmitFamilyTransactionOnlinePaymentResult SubmitFamilyTransactionOnlinePayment(string CVV, string process, int regId, out int responseCode)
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
                    request.AddParameter("UIProcess", process, ParameterType.QueryString);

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

                            if (sim.PlanPrice != 0)
                            {
                                planprice = (decimal)sim.PlanPrice;
                            }

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;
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

                            decimal NumberCost = sim.NumberPrice;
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
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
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
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1).FirstOrDefault();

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
                    var savedPlanList = cartResponse.SimCards.SelectMany(x => x.SavedPlans).ToList();
                    string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

                    if (postpaidproducts.Contains(productCode))
                    {

                        EvaluateCustomerResponse evaluateCustomerResponse = null;

                        Registration userAccount = db.Registration.FirstOrDefault(x => x.ID == regId);
                        CustomerEligibililty customerEligibililtyInfo = db.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                        if (customerEligibililtyInfo != null)
                        {
                            evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = planprice.ToString(), TransactionType = 1 });
                        }
                        if (evaluateCustomerResponse != null)
                        {
                            decimal advancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                            decimal deposit = evaluateCustomerResponse.DepositAmount;

                            if (deposit != 0)
                            {
                                amount = amount + deposit;
                            }
                            if (advancePayment != 0)
                            {
                                amount = amount + advancePayment;
                            }
                        }
                    }
                    //--------------------------------------------------------------------------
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




                    //paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString(), emailAddresss, -1, string.Empty, DeviceID, number.BookedNumber, string.Empty, string.Empty, userIp, lstpayment.ToArray(), userReg.AccountNumber);

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = amount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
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

        public ConfirmOnlinePaymentTransactionResult SubmitFamilyTransApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string process, int regId, out int responseCode)
        {
            ConfirmOnlinePaymentTransactionResult paymentonetimeresults = new ConfirmOnlinePaymentTransactionResult();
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
                        return new ConfirmOnlinePaymentTransactionResult();
                    }

                    var cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    decimal planprice = 0;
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
                        if (cartResponse.Deposit != 0)
                        {
                            amount += cartResponse.Deposit;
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
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = (int)ResponseCode.EmailIsNullOrEmpty;
                        return new ConfirmOnlinePaymentTransactionResult();
                    }
                    int currentCreditCardId = -99;
                    //UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                    //if (credit != null)
                    //{
                    //    currentCreditCardId = credit.CreditID;
                    //}
                    //else
                    //{
                    //    responseCode = (int)ResponseCode.InvalidCreditCard;
                    //    return new ConfirmOnlinePaymentTransactionResult();
                    //}

                    //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                    Registration userReg = db.Registration.Where(p => p.ID == regId && p.IsActive == true).FirstOrDefault();
                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 3 && n.BookingStatus == 1).FirstOrDefault();



                    string MainUaid = number.Registration.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = number.CRMAccountID;
                    }
                    var savedPlanList = cartResponse.SimCards.SelectMany(x => x.SavedPlans).ToList();
                    string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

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
                    string Processor_Response_Code = "";
                    int? Code = null;
                    int serviceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                    if (IsKSA)
                    {
                        var Authpaymentresponse = AuthorizePayment(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, userIp, emailAddresss, MainUaid, ChannelID, number.BookedNumber, lstpayment);
                        
                        PaymentTransactionsId = Authpaymentresponse.PaymentTransactionsId;
                        PAYID = Authpaymentresponse.PAYID;
                        Status = Authpaymentresponse.Status;
                        OrderId = Authpaymentresponse.OrderId;
                        Processor_Response_Code = Authpaymentresponse.Processor_Response_Code;
                        Code = Authpaymentresponse.response?.Code;
                    }
                    else
                    {
                        paymentresponse= ConfirmPayment(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, userIp, emailAddresss, MainUaid, ChannelID, number.BookedNumber, lstpayment, DeviceID);
                        PaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                        PAYID = paymentresponse.PAYID;
                        Status = paymentresponse.Status;
                        OrderId = paymentresponse.OrderId;
                        Processor_Response_Code = paymentresponse.Processor_Response_Code;
                        Code = paymentresponse.response?.Code;
                    }
                   
                   
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = PaymentTransactionsId,
                        ServiceId = (int)serviceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.ApplePay,
                        Amount = amount,
                        PAYID = PAYID,
                        OrderID = OrderId
                    };
                    db.ServicePayment.Add(servicePayment);

                    if (!string.IsNullOrWhiteSpace(OrderId))
                    {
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
                        bool confirmationResult = ConfirmOnlinePaymentTransaction(OrderId, Status, out responseCode);

                        return (new ConfirmOnlinePaymentTransactionResult { Response = new Core.General.ResponseResult { Code = responseCode, IsSuccess = confirmationResult } });
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(Processor_Response_Code) || Code != null)
                        {
                            int Response_Code = 0;
                            if (!string.IsNullOrEmpty(Processor_Response_Code))
                            {
                                Response_Code = int.Parse(Processor_Response_Code);
                            }
                            else
                            {
                                Response_Code = Code?? 0;

                            }
                            var ErrorMappingResponseCode = paymentgateway.ErrorMapping(Response_Code);
                            responseCode = (int)ErrorMappingResponseCode;
                            if (IsKSA)
                            {
                                var Msg = (new Described<ResponseCode>(ErrorMappingResponseCode)).ToString();
                                var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).OrderByDescending(x => x.Id).FirstOrDefault();
                                string Summary = $"Email: {customerAgeRange.Booked_Numbers.Email} , MSISDN: {customerAgeRange.Booked_Numbers.BookedNumber} , reason: {Msg}(errorcode: {(int)responseCode})";
                                
                                paymentgateway.AddCRMTicketWhenPaymentFailed(Response_Code.ToString(), contactNumberForCRMTicket, number.BookedNumber, customerAgeRange.Booked_Numbers.Email, TicketCategory, SubTicketCategory, Summary);

                            }
                        }
                        else
                        {
                            responseCode = -30;
                        }
                        HttpClientContext.Add("ResponseCode", "PaymentError");

                        return (new ConfirmOnlinePaymentTransactionResult { Response = new Core.General.ResponseResult { Code = responseCode, IsSuccess = false } });
                    }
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
        private AuthorizeClientResponse AuthorizePayment(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string userIp
            , string emailAddresss, string MainUaid, string ChannelID, string MSISDN, List<PaymentItem> lstpayment)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            int serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment;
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
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString() + "_Auth";
            var Authpaymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
            return Authpaymentresponse;
        }

        private PaymentClientResponse ConfirmPayment(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string userIp
            , string emailAddresss, string MainUaid, string ChannelID, string MSISDN, List<PaymentItem> lstpayment,string DeviceID)
        {
            var paymentgateway = new PaymentGateWayAPIs();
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

            var paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
            return paymentresponse;
        }

        /// <summary>
        /// Process Payment Response From External Party (check Payment Status)
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        //public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        //{
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    POPlanServices planservices = new POPlanServices();
        //    ResultCode resultCode = null;
        //    CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
        //    if (result.ID != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

        //            if (servicepayment != null)
        //            {
        //                PlanTransactionHistory PlanTransactionHistory = db.PlanTransactionHistory.FirstOrDefault(x => x.PaymentTransactionsID == servicepayment.PaymentTransactionId);
        //                using (POPlanServices POPlanServices = new POPlanServices())
        //                {
        //                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
        //                    planservices.NotifyOnlinePaymentSREProcessStartAsync(servicepayment.MSISDN, servicepayment.ServiceId, PlanTransactionHistory?.PlanID?.ToIntegerList(), out resultCode);
        //                    if (PlanTransactionHistory != null)
        //                    {
        //                        switch (servicepayment.ServiceId)
        //                        {
        //                            case (int)eTransactionType.Booster:
        //                                //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeBooster;
        //                                break;

        //                            case (int)eTransactionType.ResumePlan:
        //                                //serviceType = Core.wsPaymentGateWay.eServiceTypes.SubscribeResumePlan;
        //                                break;

        //                            case (int)eTransactionType.Roaming:
        //                                //POPlanServices.Subscribe(new SubscribeRequest {PayId= PlanTransactionHistory.PAYID,ServiceIds=PlanTransactionHistory.PlanID.ToIntegerList(),ProcessAction=eProcessAction.Subscribe,TransactionId=(int)PlanTransactionHistory.PaymentTransactionsID,CustomerInfo=new SRECustomerInfo { UID=PlanTransactionHistory.Registration.AccountNumber,ProductCode= Convert.ToInt32(PlanTransactionHistory.Registration.ProductCode),MSISDN=PlanTransactionHistory.MSISDN} }, out resultCode);
        //                                break;

        //                            case (int)eTransactionType.RetryRenewal:
        //                                //serviceType = Core.wsPaymentGateWay.eServiceTypes.RetryRenewal;
        //                                break;
        //                        }
        //                        db.SaveChanges();
        //                    }
        //                }
        //            }
        //        }
        //        responseCode = 0;
        //        return true;
        //    }
        //    else
        //    {
        //        if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
        //            responseCode = -1;
        //        else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
        //            responseCode = -8;
        //        else
        //            responseCode = -2;
        //        return false;
        //    }
        //}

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

        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
                if (result.ID != 0)
                {

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;

                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPayment || servicepayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            foreach (var recharge in recharges)
                            {
                                recharge.Status = 3;
                            }
                        }
                        db.SaveChanges();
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
                            var ErrorMappingResponseCode = paymentGateWayAPIs.ErrorMapping(Response_Code);
                            responseCode = (int)ErrorMappingResponseCode;
                            var Msg = (new Described<ResponseCode>(ErrorMappingResponseCode)).ToString();
                            var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == servicepayment.RegId).OrderByDescending(x => x.Id).FirstOrDefault();
                            string Summary = $"Email: {customerAgeRange.Booked_Numbers.Email} , MSISDN: {customerAgeRange.Booked_Numbers.BookedNumber} , reason: {Msg}(errorcode: {(int)responseCode})";
                            Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == servicepayment.RegId && n.ReservationStatus == 3 && n.BookingStatus == 1).FirstOrDefault();
                            paymentGateWayAPIs.AddCRMTicketWhenPaymentFailed(Response_Code.ToString(), contactNumberForCRMTicket, number.BookedNumber, customerAgeRange.Booked_Numbers.Email, TicketCategory, SubTicketCategory, Summary);
                        }
                        else
                            responseCode = -30;
                        return false;
                    }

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
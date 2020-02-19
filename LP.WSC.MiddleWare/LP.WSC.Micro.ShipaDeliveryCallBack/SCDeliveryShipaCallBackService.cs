using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.ExternalApis;
using VMSA.Common.AuditLog;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Linq;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContact.DeliveryShipaCallBackService;
using System.ServiceModel.Description;
using LP.WSC.DataAccess;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;

namespace LP.WSC.Micro.DeliveryShipaCallBackService
{

    public class SCDeliveryShipaCallBackService : SCDeliveryShipaCallBackServicecs
    {


        public Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected)
        {
            using (cs.DeliveryCallBack.DeliveryCallbackClient client = new cs.DeliveryCallBack.DeliveryCallbackClient())
            {
                client.ClientCredentials.UserName.UserName = "Shipa";
                client.ClientCredentials.UserName.Password = "$=9u,F#v";
                client.UpdateDeliveryRequest(deliverybookingID, status, eta, Longitude, Latitude, CancellationReason, CODAmountCollected);
            }

            //------------------------------------Add payment record in Delivery Arrived And it is COD ----------------------------------------------------

            using (WSCEntities db = new WSCEntities())
            {
                int Int_deliverybookingID = Convert.ToInt16(deliverybookingID);
                DeliveryRequest DeliveryInformation = db.DeliveryRequest.FirstOrDefault(x => x.ID == Int_deliverybookingID && x.AmountToCollect > 0);
                if (DeliveryInformation != null && status.ToLower() == "delivered")
                {
                    logPaymentRecord(DeliveryInformation);
                }
            }


                return true;

        }

        private void logPaymentRecord(DeliveryRequest delivery)
        {
            using (PaymentGateWayAPIs Client = new PaymentGateWayAPIs())
            {
                List<string> FamilyNumbers = new List<string>();
                int serviceId = 0;
                string plansList = string.Empty;
                string SimsList = "Payment For ";
                decimal amount = 0;
                decimal paymentAmount = 0;
                var lstpayment = new List<PaymentItem>();
                decimal multiplier = (decimal)Math.Pow(10, 2);
                bool isPlansSelected = false;
                WSCEntities db = new WSCEntities();
                Registration UserInformation = db.Registration.FirstOrDefault(x => x.ID == delivery.RegID);
                string OrderDescription = "ActivationType" + ":" + "Digital activation Cash On Delivery" + "MSISDN" + ":" + UserInformation.Booked_Numbers.FirstOrDefault(x => x.IsPrimary == true).BookedNumber + "TotalTransactionAmount" + ":" + delivery.AmountToCollect;
                LP.WSC.Core.wsPaymentGateWay.PaymentItem[] PaymentItems = new Core.wsPaymentGateWay.PaymentItem[0];
                Booked_Numbers number = UserInformation.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);

                if (delivery.OperationType != (int)Core.Utilites.OperationType.CustomerHasSIM)//------- Main Account to Activate ------------------------
                {
                    List<string> ListOfMSISDN = new List<string>();
                    RestClient ConfirmationClient = new RestClient(ConfigurationManager.AppSettings["SCAPIConfirmationURL"]);
                    RestRequest ConfirmationRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                    ConfirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    ConfirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    ConfirmationRequest.AddHeader("Content-Type", "application/json");
                    ConfirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    ConfirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    ConfirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    ConfirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    ConfirmationRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    IRestResponse ConfirmationResponse = ConfirmationClient.Execute(ConfirmationRequest);
                    if (ConfirmationResponse.IsSuccessful)
                    {
                        ConfirmationResponse Results = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(ConfirmationResponse.Content);
                        paymentAmount = Results.TotalAmountVatIncluded;
                        isPlansSelected = Results.SavedPlans.Count() > 0 && Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        plansList = Results.NumberDetails.Cateogry;
                        plansList += "-" + string.Join("-", Results.SavedPlans[0].Plans.Select(p => p.Name).ToList());

                        if (Results.SavedPlans != null && Results.SavedPlans.Count > 0)
                        {
                            decimal planCost = (decimal)Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
                            decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

                            if (plansCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = number.BookedNumber });
                        }
                        if (Results.Extras != null && Results.Extras.Count > 0)
                        {
                            decimal ExtrasCost = (decimal)Results.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
                            decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        decimal NumberCost = (decimal)Results.NumberDetails.Price;
                        decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                        decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                        if (NumberCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                        decimal SIMCost = !isPlansSelected ? (decimal)Results.NumberDetails.SimPrice : 0;
                        decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                        decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                        if (SIMCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                    }

                }
                else//------------------------------Sub Accounts to Activate-----------
                {
                    List<string> ListOfMSISDN = new List<string>();
                    CartSummary Results;
                    RestClient SummaryClient = new RestClient(ConfigurationManager.AppSettings["PendingReservationApiURL"]);
                    RestRequest SummaryRequest = new RestRequest(ConfigurationManager.AppSettings["SummaryApiURL"], Method.GET);
                    SummaryRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    SummaryRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    SummaryRequest.AddHeader("Content-Type", "application/json");
                    SummaryRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    SummaryRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    SummaryRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    SummaryRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    SummaryRequest.AddParameter("UIProcess", "family,iot", ParameterType.QueryString);
                    SummaryRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    IRestResponse ConfirmationResponse = SummaryClient.Execute(SummaryRequest);
                    if (ConfirmationResponse.IsSuccessful)
                    {
                        Results = Newtonsoft.Json.JsonConvert.DeserializeObject<CartSummary>(ConfirmationResponse.Content);


                        paymentAmount = Results.Payment.TotalVatIncluded;

                        foreach (FamilySimCard sim in Results.SimCards)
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
                                FamilyNumbers.Add(sim.MSISDN);
                            }

                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                                FamilyNumbers.Add(sim.MSISDN);
                            }

                            decimal NumberCost = sim.NumberPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            FamilyNumbers.Add(sim.MSISDN);
                        }
                    }
                    serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                }


                if (UserInformation != null)
                {
                    //--------------------------------------------------Add payment transactions ----------------------------------------------------------------------
                    PaymentClientResponse paymentLog = Client.LogPayment(UserInformation.AccountNumber + "-" + delivery.ID, LP.WSC.Core.wsPaymentGateWay.eMethodID.COD_PAYMENT, UserInformation.Email, string.Empty, string.Empty, string.Empty, UserInformation.AccountNumber, OrderDescription, lstpayment.ToArray(), string.Empty);

                    //-------------------------------------------------Add Service Payment ---------------------------------------------------------------------------
                    if (paymentLog.response.IsSuccess)
                    {
                        ServicePayment servicePayment = new ServicePayment
                        {
                            PaymentTransactionId = paymentLog.PaymentTransactionsId,
                            ServiceId = serviceId,
                            MSISDN = number.BookedNumber,
                            CreationDate = DateTime.Now,
                            RegId = UserInformation.ID,
                            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                            Amount = amount,
                            PAYID = paymentLog.PAYID,
                            OrderID = UserInformation.AccountNumber + "-" + delivery.ID,
                            IsConfirmed = true,
                            IsServiceDelivered = true,
                            PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed
                        };
                        db.ServicePayment.Add(servicePayment);
                       
                        if (delivery.OperationType == (int)Core.Utilites.OperationType.CustomerHasSIM)
                        {
                            number.ServicePayment = servicePayment;
                            UserSelectedPlan savedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId && x.BookedNumberId == number.ID);
                            savedPlan.ServicePayment = servicePayment;
                        }
                        else
                        {
                            List<Booked_Numbers> paidNumbers = db.Booked_Numbers.Where(n => FamilyNumbers.Contains(n.BookedNumber) && n.ReservationStatus == 1 && n.BookingStatus == 0).ToList<Booked_Numbers>();
                            foreach (Booked_Numbers paidNumber in paidNumbers)
                            {
                                paidNumber.ServicePayment = servicePayment;
                            }

                        }
                        db.SaveChanges();
                    }
                    else
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("PaymentGetWay-LogPayment", "ErrorCode: " + paymentLog.response.Code + " message: " + paymentLog.response.ErrorMessage);

                    }

                }

            }
        }
    }
}

using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.MNPIntegration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Cart;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Remoting.Contexts;

namespace LP.WSC.Micro.Family.Cart.V3
{
    public class CartOperation : OperationBase
    {
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private static decimal CreditLimitRatio = Convert.ToDecimal(ConfigurationManager.AppSettings["CreditLimitRatio"]);

        public CartSummary Summary(string UIProcess, string deliveryMethod)
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            CartSummary Response = new CartSummary();
            EvaluateCustomerResponse evaluateCustomerResponse = null;

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Cart CartObj = new Cart();
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);

                    List<FamilySimCard> details = new List<FamilySimCard>();
                    List<SubscriptionType> Promotions = new List<SubscriptionType>();
                    bool isPlanPaid = false;
                    details = CartObj.GetNumberDetails(FatherRegidInt, UIProcess, out isPlanPaid);

                    //plan Price Detaile 
                    decimal planCost = 0;
                    decimal planCostwithDisc = 0;
                    ResultCode priceResultCode;
                    List<int> ListIDs = new List<int>();

                    using (WSCEntities entities = new WSCEntities())
                    {

                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == FatherRegidInt);
                        if (oCustomerAgeRange != null)
                        {
                            UserSelectedPlan PlanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == oCustomerAgeRange.BookedNumberId && x.RegId == oCustomerAgeRange.SubRegId);
                            if (PlanDetails != null)
                            {
                                ListIDs = PlanDetails.SubscriptionTypeIDs.ToIntegerList();
                            }

                            using (POPlanServices client1 = new POPlanServices())
                            {
                                if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                {
                                    planCost = 0;
                                    planCostwithDisc = 0;
                                    foreach (var Simplan in details)
                                    {
                                        if (postpaidproducts.Contains(Simplan.SavedPlans.FirstOrDefault().ProductCode))
                                        {

                                            Registration userAccount = entities.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                                            CustomerEligibililty customerEligibililtyInfo = entities.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                                            if (customerEligibililtyInfo != null)
                                            {
                                                evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = Simplan.SavedPlans.FirstOrDefault().PlanCode.ToString(), TransactionType = 1 });
                                            }
                                            if (evaluateCustomerResponse.AdvancePaymentAmount == 0)
                                            {
                                                Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();
                                            }
                                            if (evaluateCustomerResponse.AdvancePaymentAmount != 0)
                                            {
                                                Simplan.PlanPrice = evaluateCustomerResponse.AdvancePaymentAmount;
                                                planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();

                                                Response.AdvancePayment = Response.AdvancePayment + evaluateCustomerResponse.AdvancePaymentAmount;

                                            }
                                            if (evaluateCustomerResponse.DepositAmount != 0)
                                            {
                                                Response.Deposit = Response.Deposit + evaluateCustomerResponse.DepositAmount;
                                            }
                                        }
                                        else
                                        {
                                            Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                            planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                            planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();

                                        }
                                    }
                                }
                                else
                                {
                                    if (oCustomerAgeRange.BookedNumberId != null)
                                    {

                                        if (!isPlanPaid)
                                        {
                                            var planprice = client1.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = Convert.ToInt16(oCustomerAgeRange.Booked_Numbers.ProductCode), MSISDN = oCustomerAgeRange.Booked_Numbers?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = PlanDetails?.PromotionId ?? 0 } }, true, out priceResultCode);
                                            if (priceResultCode.ErrorCode == "000")
                                            {
                                                planCost = (decimal)planprice.NetCostVATExc;
                                                planCostwithDisc = (decimal)planprice.TotalCost;
                                                foreach (var Simplan in details)
                                                {
                                                    if (postpaidproducts.Contains(Simplan.SavedPlans.FirstOrDefault().ProductCode))
                                                    {

                                                        Registration userAccount = entities.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                                                        CustomerEligibililty customerEligibililtyInfo = entities.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                                                        if (customerEligibililtyInfo != null)
                                                        {
                                                            string thePlanCode = Simplan.SavedPlans != null && Simplan.SavedPlans.Count() > 0 && Simplan.SavedPlans.FirstOrDefault() != null ? Simplan.SavedPlans.FirstOrDefault().PlanCode : string.Empty;
                                                            evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = thePlanCode == null ? string.Empty : thePlanCode, TransactionType = 1 });
                                                        }
                                                        if (evaluateCustomerResponse.AdvancePaymentAmount == 0)
                                                        {
                                                            Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                            planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                            planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();
                                                        }
                                                        if (evaluateCustomerResponse.AdvancePaymentAmount != 0)
                                                        {
                                                            Simplan.PlanPrice = evaluateCustomerResponse.AdvancePaymentAmount;
                                                            planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                            planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();

                                                            Response.AdvancePayment = Response.AdvancePayment + evaluateCustomerResponse.AdvancePaymentAmount;

                                                        }
                                                        if (evaluateCustomerResponse.DepositAmount != 0)
                                                        {
                                                            Response.Deposit = Response.Deposit + evaluateCustomerResponse.DepositAmount;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                        planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                        planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();

                                                    }
                                                    //planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                    //Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                    //planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();
                                                }

                                            }
                                        }
                                    }
                                }

                            }
                        }

                        if (details == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                            return Response;
                        }
                        decimal TotalExtrasPrice = 0;
                        decimal TotalnumberPrice = 0;
                        decimal TotalnumberPriceWithoutDiscount = 0;
                        decimal TotalnumberPriceWithoutDisc = 0;
                        CartTotal payment = new CartTotal();
                        if (details.Any(x => x.Extras != null) && details.Any(x => x.Extras.Count > 0))
                        {
                            List<Extra> LExtra = details.Select(x => x.Extras).FirstOrDefault();
                            if (LExtra.Count > 0)
                                TotalExtrasPrice = LExtra.Sum(x => x.Price);
                        }
                        decimal numberDiscountedAmount = 0;
                        foreach (FamilySimCard numberPrice in details)
                        {
                            TotalnumberPrice = numberPrice.total + TotalnumberPrice;
                            numberDiscountedAmount = numberPrice.NumberPrice - numberPrice.NumberDiscountedPrice;
                        }

                        foreach (FamilySimCard numberPrice in details)
                        {
                            TotalnumberPriceWithoutDisc = numberPrice.totalWithoutDisc + TotalnumberPriceWithoutDiscount;
                        }


                        decimal _paymnetAmount = Math.Ceiling(((TotalnumberPrice) + planCost + TotalExtrasPrice) * multiplier) / multiplier;
                        decimal _vatAmount = Math.Ceiling(((_paymnetAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;
                        decimal _totalOriginalAmountVatIncluded = Math.Ceiling(((TotalnumberPriceWithoutDisc) + planCostwithDisc + TotalExtrasPrice) * multiplier) / multiplier;

                        if (details != null && details.Count() > 0 && details.FirstOrDefault().SavedPlans != null && postpaidproducts.Contains(details.FirstOrDefault().SavedPlans.FirstOrDefault().ProductCode))
                        {
                            _vatAmount = 0;
                            // var _allowanceVat = Math.Ceiling((((details.FirstOrDefault().Allowance) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;
                            //if (details.FirstOrDefault().VanityId > 0)
                            //{
                                _vatAmount = Math.Ceiling(((TotalnumberPrice * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;
                                _totalOriginalAmountVatIncluded = Math.Ceiling(((TotalnumberPriceWithoutDisc) + planCostwithDisc + TotalExtrasPrice + _vatAmount) * multiplier) / multiplier;
                            //}
                            //else
                            //{
                            //    _vatAmount = Math.Ceiling((((details.FirstOrDefault().NumberPrice) * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            //    _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;
                            //    _totalOriginalAmountVatIncluded = Math.Ceiling(((TotalnumberPriceWithoutDisc) + planCostwithDisc + TotalExtrasPrice + _vatAmount) * multiplier) / multiplier;

                            //}
                        }



                        Response.Payment = new CartTotal
                        {
                            PaymnetAmount = _paymnetAmount,
                            VatAmount = _vatAmount,
                            TotalVatIncluded = _totalVatIncluded,
                            TotalOriginalAmountVatIncluded = _totalOriginalAmountVatIncluded,
                            TotalDiscountAmount = (planCostwithDisc - planCost) + numberDiscountedAmount

                        };
                        Response.SimCards = details;

                        using (POPlanServices client = new POPlanServices())
                        {
                            if (Response.SimCards.Count > 0)
                            {
                                string prodCode = (Response.SimCards.FirstOrDefault().SavedPlans.Any() ? Response.SimCards.FirstOrDefault().SavedPlans.FirstOrDefault().ProductCode : "1");
                                ResultCode Result;
                                List<PlanPrice> packagePriceList = client.GetPackagePriceList(int.Parse(prodCode), true, out Result);

                                if (Result.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                                {
                                    if (packagePriceList.Count() > 0)
                                        Response.PlanCommitmentPeriod = packagePriceList.FirstOrDefault().CommitmentPeriod;
                                }
                            }
                        }
                        if (Response.SimCards != null && Response.SimCards.Count() > 0)
                        {

                            if (Response.SimCards.FirstOrDefault().IsMNP)
                            {
                                Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);
                                string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

                                if (IseNET)
                                {
                                    if (Response.SimCards.FirstOrDefault().MSISDN != null)
                                    {
                                        string MSISDN = (Response.SimCards.FirstOrDefault().MSISDN);
                                        string MSISDN_To_Send = MSISDN.Remove(0, 3);
                                        string donorID = string.Empty;
                                        string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                        var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                                        Dictionary<string, string> dict = new Dictionary<string, string>();
                                        foreach (var item in prefixesList)
                                        {
                                            dict.Add(item[0], item[1]);
                                        }

                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                        eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MSISDN[3].ToString()]);
                                        MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDN_To_Send });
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


                                        //string donorID;
                                        //List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                        //eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[Response.SimCards.FirstOrDefault().MSISDN[3].ToString()]);
                                        //MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDNWithoutCountry });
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

                                        eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID.ToString() });

                                        if (accountVerification.MobileType == "PostPaid")
                                        {
                                            Response.OutstandingAmount = accountVerification.CurrentBalance;
                                            if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                            {
                                                accountVerification.CurrentBalance = 0;
                                                Response.OutstandingAmount = 0;
                                            }


                                            if (!Response.SimCards.FirstOrDefault().IsNumberPaid)
                                            {
                                                //Response.Payment.TotalVatIncluded += (decimal)Response.OutstandingAmount;
                                                Response.Payment.VatAmount = Math.Ceiling((((decimal)Response.OutstandingAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                                Response.Payment.TotalVatIncluded += Math.Ceiling(((decimal)Response.OutstandingAmount + Response.Payment.VatAmount) * multiplier) / multiplier;
                                                Response.Payment.PaymnetAmount = Response.Payment.TotalVatIncluded;
                                            }
                                        }
                                    }
                                }
                            }
                        }


                        var savedPlanList = Response.SimCards.SelectMany(x => x.SavedPlans).ToList();
                        var planCode = Response.SimCards.SelectMany(x => x.SavedPlans).FirstOrDefault()?.PlanCode;
                        string productCode = (savedPlanList.Any() ? (savedPlanList.FirstOrDefault().ProductCode != null ? savedPlanList.FirstOrDefault().ProductCode : "1") : "1");

                        //if (postpaidproducts.Contains(productCode))
                        //{
                        //    //Registration userAccount = entities.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                        //    //CustomerEligibililty customerEligibililtyInfo = entities.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                        //    //if (customerEligibililtyInfo != null)
                        //    //{
                        //    //    evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = planCode.ToString(), TransactionType = 1 });
                        //    //}
                        //    if (evaluateCustomerResponse != null)
                        //    {
                        //        Response.AdvancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                        //        Response.Deposit = evaluateCustomerResponse.DepositAmount;
                        //        Response.CreditLimit = (planCost * CreditLimitRatio) / 100;

                        //        if (Response.Deposit != 0)
                        //        {
                        //            Response.Payment.TotalVatIncluded += (decimal)Response.Deposit;
                        //        }
                        //        //if (Response.AdvancePayment != 0)
                        //        //{
                        //        //    Response.Payment.TotalVatIncluded += (decimal)Response.AdvancePayment;
                        //        //}

                        //    }
                        //}

                        /********************************************************/

                        if (postpaidproducts.Contains(productCode))
                        {
                            ResultCode resultCode;
                            if (Response.SimCards.SelectMany(x=>x.SavedPlans).Any(x => x.Plans != null))
                            {
                                List<int> planIds = Response.SimCards.SelectMany(x => x.SavedPlans).FirstOrDefault().Plans.Select(x => x.ID).ToList();
                                WSCEntities context = new WSCEntities();
                                Registration userAccount = context.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                                CustomerEligibililty customerEligibililtyInfo = context.CustomerEligibililty.FirstOrDefault(x => x.ID == userAccount.CustomerEligibililtyID);
                                POPlanServices POclient = new POPlanServices();
                                PredefinedPlan predefinedPlan = POclient.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(productCode), ServiceIds = planIds }, out resultCode).FirstOrDefault();
                                if (customerEligibililtyInfo != null)
                                {
                                    evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = customerEligibililtyInfo.IDNumber, MSISDN = null, PPLCode = predefinedPlan.Code, TransactionType = 1 });
                                }
                                if (evaluateCustomerResponse != null)
                                {
                                    Response.AdvancePayment = evaluateCustomerResponse.AdvancePaymentAmount;
                                    Response.Deposit = evaluateCustomerResponse.DepositAmount;
                                    Response.CreditLimit = (evaluateCustomerResponse.AdvancePaymentAmount * CreditLimitRatio) / 100;

                                    //if (Response.Deposit != 0)
                                    //{
                                    //    Response.TotalAmountVatExcluded += (decimal)Response.Deposit;
                                    //    //Response.VATAmount = Math.Ceiling((((decimal)Response.OutstandingAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                    //    Response.TotalAmountVatIncluded += (decimal)Response.Deposit;//+= Math.Ceiling(((decimal)Response.OutstandingAmount + Response.VATAmount) * multiplier) / multiplier;
                                    //}
                                    if (Response.AdvancePayment != 0)
                                    {
                                       // Response.Payment.tota += (decimal)Response.AdvancePayment;
                                        //Response.VATAmount = Math.Ceiling((((decimal)Response.OutstandingAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                       // Response.Payment.TotalVatIncluded += (decimal)Response.AdvancePayment;
                                        //+= Math.Ceiling(((decimal)Response.OutstandingAmount + Response.VATAmount) * multiplier) / multiplier;


                                       // Response.Payment..TotalOriginalAmountVatExcluded += (decimal)Response.AdvancePayment;
                                        //Response.VATAmount = Math.Ceiling((((decimal)Response.OutstandingAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                        //Response.Payment.TotalOriginalAmountVatIncluded += (decimal)Response.AdvancePayment;
                                        //+= Math.Ceiling(((decimal)Response.OutstandingAmount + Response.VATAmount) * multiplier) / multiplier;
                                    }

                                }
                            }

                        }






                        //***************************************************


                        DeliveryMethods deliveryMethods = entities.DeliveryMethods.FirstOrDefault(x => x.Type.ToLower() == deliveryMethod.ToLower());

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
    }
}
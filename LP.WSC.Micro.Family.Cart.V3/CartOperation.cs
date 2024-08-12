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

namespace LP.WSC.Micro.Family.Cart.V3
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
                    bool isPlanPaid = false;
                    details = CartObj.GetNumberDetails(FatherRegidInt, UIProcess, out isPlanPaid);

                    //plan Price Detaile 
                    decimal planCost = 0;
                    decimal planCostwithDisc = 0;
                    ResultCode priceResultCode;
                    List<int> ListIDs = new List<int>();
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
                                    Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                    planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                    planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();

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
                                                planCost = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                Simplan.PlanPrice = (decimal)Simplan.SavedPlans.Select(x => x.DiscountedPrice).FirstOrDefault();
                                                planCostwithDisc = (decimal)Simplan.SavedPlans.Select(x => x.OriginalPrice).FirstOrDefault();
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
                        numberDiscountedAmount =  numberPrice.NumberPrice - numberPrice.NumberDiscountedPrice;
                    }

                    foreach (FamilySimCard numberPrice in details)
                    {
                        TotalnumberPriceWithoutDisc = numberPrice.totalWithoutDisc + TotalnumberPriceWithoutDiscount;
                    }
                    decimal _paymnetAmount = Math.Ceiling(((TotalnumberPrice) + planCost + TotalExtrasPrice) * multiplier) / multiplier;
                    decimal _vatAmount = Math.Ceiling(((_paymnetAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                    decimal _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;


                    decimal _totalOriginalAmountVatIncluded = Math.Ceiling(((TotalnumberPriceWithoutDisc) + planCostwithDisc + TotalExtrasPrice) * multiplier) / multiplier;

                    Response.Payment = new CartTotal
                    {
                        PaymnetAmount = _paymnetAmount,
                        VatAmount = _vatAmount,
                        TotalVatIncluded = _totalVatIncluded,
                        // TotalOriginalAmountVatIncluded= _totalVatIncluded,
                        TotalOriginalAmountVatIncluded = _totalOriginalAmountVatIncluded,
                        // TotalDiscountAmount= _totalVatIncluded
                        //TotalDiscountAmount= _totalVatIncluded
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

        public List<FamilyBookedNumber> FamilyPendingReservation(string process, out ResponseResult ListResult)
        {
            List<FamilyBookedNumber> Results = new List<FamilyBookedNumber>();
            string IOTProdactCode = string.Empty;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                    List<int> UserSubAccount = UserRegistrationDetails.Access.Where(x => x.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();
                    List<Booked_Numbers> UserBookedNumbers = db.Booked_Numbers.Include("VanityLevels").OrderByDescending(x => x.ReservationTime).Where(x => (x.RegId == regId || UserSubAccount.Contains(x.ID)) && ((x.ReservationStatus == (int)ReservationType.autoCancel) || x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit || (x.ReservationStatus == (int)ReservationType.cancel && x.IsMNP)))).ToList();
                    UserBookedNumbers = UserBookedNumbers.DistinctBy(x => x.BookedNumber).ToList();

                    //--------------------------------------------------if the Account has expired number and the same number   re reserved Again and Activated , the Pending reservation must not return the Expired one ------------------------------

                    UserBookedNumbers = UserBookedNumbers.Where(x => x.BookingStatus == 0 && !x.IsHidden).ToList();

                    //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
                    List<string> productcodes = new List<string>();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    if (!process.Contains(','))
                    {
                        using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
                        {
                            if (process.ToLower() == "family")
                            {
                                CustomerAgeRange customerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).Where(x => x.MainRegId == regId).FirstOrDefault();
                                POPlanServices POClient = new POPlanServices();
                                if (customerAgeRange != null)
                                {
                                    if (regId == customerAgeRange.SubRegId)
                                    {

                                        var POProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"]);
                                        var PO5GProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["5GAttribute"]);
                                        var RegularPostPaid = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["RegularPostPaid"]);

                                        productcodes = POProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                        productcodes.AddRange(PO5GProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                        productcodes.AddRange(RegularPostPaid.ConvertAll<string>(y => y.ProductCode.ToString()));
                                    }
                                    else
                                    {
                                        var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                                        var PO5GFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["Family5G"]);
                                        var POFamilyPostpaidProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyPostPaid"]);

                                        productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                        productcodes.AddRange(PO5GFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                        productcodes.AddRange(POFamilyPostpaidProdact.ConvertAll<string>(y => y.ProductCode.ToString()));
                                    }
                                }
                            }
                            else
                            {
                                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == process.ToLower());
                                IOTProdactCode = product.ProductCode.ToString();
                                productcodes.Add(product.ProductCode.ToString());
                            }
                        }
                    }
                    //------------------------------------------Process with Comma Separated for delivery request ---------------------------------------------------------
                    else
                    {
                        List<string> ProcessList = process.Split(',').ToList();
                        using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
                        {
                            foreach (var Process in ProcessList)
                            {
                                if (Process.ToLower() == "family")
                                {
                                    POPlanServices POClient = new POPlanServices();
                                    var POProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"]);
                                    var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                                    productcodes = POProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                                    productcodes.AddRange(POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString()));


                                }
                                else
                                {
                                    product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == Process.ToLower());
                                    productcodes.Add(product.ProductCode.ToString());
                                }
                            }
                        }
                    }
                    //------------------------------------------ Process with Comma Separated for delivery request ---------------------------------------------------------
                    List<Booked_Numbers> listOfNumberDetailsFilteredbasedonTheProcess = UserBookedNumbers.Where(x => productcodes.Contains(x.ProductCode)).ToList();

                    if (listOfNumberDetailsFilteredbasedonTheProcess != null && listOfNumberDetailsFilteredbasedonTheProcess.Count > 0)
                    {
                        List<int> BookedNumberIds = listOfNumberDetailsFilteredbasedonTheProcess.Select(x => x.ID).ToList();
                        List<int> DeliveryRequestId = listOfNumberDetailsFilteredbasedonTheProcess.Select(x => x.DeliveryRequestId ?? 0).ToList();
                        List<ESimDetails> _EismDetails = db.ESimDetails.Where(x => BookedNumberIds.Contains(x.BookedNumberID ?? 0) && x.IsValid == true).ToList();
                        List<DeliveryRequest> deliveryDetails = db.DeliveryRequest.Where(x => DeliveryRequestId.Contains(x.ID)).ToList();
                        foreach (Booked_Numbers number in listOfNumberDetailsFilteredbasedonTheProcess)
                        {
                            bool IsMain = true;
                            ESimDetails SimDetails = _EismDetails.FirstOrDefault(x => x.BookedNumberID == number.ID && x.IsValid == true);
                            ServicePayment payment = number.ServicePayment;
                            if (payment == null && (number.ServicePaymentId != null && number.ServicePaymentId != 0))
                                payment = db.ServicePayment.FirstOrDefault(x => x.ID == number.ServicePaymentId);
                            DeliveryRequest deliveryDetail = deliveryDetails.FirstOrDefault(x => x.ID == number.DeliveryRequestId);
                            FamilyBookedNumber BookedNumber = new FamilyBookedNumber();
                            BookedNumber.MSISDN = number.BookedNumber;
                            if (number.RegId != regId) BookedNumber.Name = number.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1).TagName;
                            else BookedNumber.Name = number.TagName;
                            BookedNumber.VanityLevelId = number.VanityLevels.VanityID;
                            BookedNumber.Email = number.Email;
                            BookedNumber.IsMNP = number.IsMNP;
                            BookedNumber.MNPStatus = number.MNPStatusID;
                            if (number.RegId != regId) IsMain = false;
                            BookedNumber.isMain = IsMain;
                            BookedNumber.Status = GetStatus(number);
                            if (number.ActivationState != null) BookedNumber.ActivationState = number.ActivationState ?? 0;
                            else BookedNumber.ActivationState = 0;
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

                            if (payment != null && payment.PaymentStatus == 4 && number.ReservationStatus != (int)ReservationType.autoCancel)
                                BookedNumber.IsPaid = true;
                            else
                                BookedNumber.IsPaid = false;

                            if (process.ToLower() == "iot" && SimDetails != null && SimDetails.IsValid == true)
                            {
                                BookedNumber.IsPaid = true;
                            }

                            if (deliveryDetail != null /*&& deliveryDetail.DeliveryStatusId == 3*/ && number.ReservationStatus != (int)ReservationType.autoCancel)
                            {
                                DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient();
                                bool IsTripCompleted = Client.IsTripCompleted(deliveryDetail.CareemBookingID, deliveryDetail.RegID);
                                BookedNumber.IsDelivered = IsTripCompleted;
                            }
                            else BookedNumber.IsDelivered = false;
                            Results.Add(BookedNumber);
                        }
                        ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                }
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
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
using LP.WSC.Core;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.DeliveryCommunicator;
using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.ExternalApis;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using Service = LP.WSC.Core.POPlanServices.Service;

namespace LP.WSC.Micro.ExternalApisV2
{
    public class ExternalApis
    {
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        private string customerjourneystatus = ConfigurationManager.AppSettings["customerjourneystatus"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string Plan_Type = ConfigurationManager.AppSettings["Plan_Type"];
        private string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private static string Response_Code = ConfigurationManager.AppSettings["Response_Code"];
        private string InitialReservePeriod = ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string ReservationCustomerNumber = ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private string APIKey = ConfigurationManager.AppSettings["APIKey"];
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        private int NumberOfDeliveryRequest = Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfDeliveryRequest"] ?? "25");
        private int ExtendInitialNumberToChangeInDays = Convert.ToInt32(ConfigurationManager.AppSettings["ExtendInitialNumberToChangeInDays"] ?? "7");
        private int goingDeliveryDataInHours = Convert.ToInt32(ConfigurationManager.AppSettings["goingDeliveryDataInHours"]);
        private int PremiumNumbersReservationPeriodDays = Convert.ToInt32(ConfigurationManager.AppSettings["PremiumNumbersReservationPeriodDays"]);
        private static string SocialServiceIDs = ConfigurationManager.AppSettings["DataSocialServiceIDs"];
        private string DefaultProduct = ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1";
        private int _timeOfDeliveryInMinForCustomerHasSIM = Convert.ToInt32(ConfigurationManager.AppSettings.Get("TimeOfDeliveryInMinForCustomerHasSIM") ?? "240");
        private const int _zero = 0;
        private static bool SkipVerificationEmail = Convert.ToBoolean(ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        private string VVIPReservePeriod = ConfigurationManager.AppSettings["VVIPReservePeriod"];
        private string _URLForVerificationVVIP = ConfigurationManager.AppSettings["URLForVerificationVVIP"];
        private static string _verficationCodeForVVIPExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeForVVIPExpiryPeriod"].ToString();
        private static decimal VATAmount = Convert.ToDecimal(ConfigurationManager.AppSettings["VATPercent"]);
        private static int DefultExtensionPeriodinDays = Convert.ToInt32(ConfigurationManager.AppSettings["DefultExtensionPeriodinDays"]);
        private string period = ConfigurationManager.AppSettings["period"];
        private DateTime VantiyCheckDate = Convert.ToDateTime(ConfigurationManager.AppSettings["VantiyCheckDate"]);
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private string CURRENCY = ConfigurationManager.AppSettings["CURRENCY"] ?? "SAR";

        private APIResponse APIResultResponse = null;
        private ValidationMsg validationMsg = new ValidationMsg();

        public SavedPlanResponse GetSavesdPlan(string MSISDN, out int responseCode)
        {
            List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
            SavedPlanResponse SavedPlanResponseObj = new SavedPlanResponse();
            //Booked_Numbers bookednumberwithpromo = null;
            Booked_Numbers promoCode = null;

            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = -2;//phone number is empty
                return SavedPlanResponseObj;
            }
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 3 || x.ReservationStatus == 1));

                    if (bookednumbers != null)
                    {
                        var usercard = db.UserCreditCard.FirstOrDefault(x => x.RegID == bookednumbers.RegId && x.IsActive && x.PaymentType == 1);
                        var saveplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == bookednumbers.RegId && (x.BookedNumberId == bookednumbers.ID || x.BookedNumberId == null));
                        var extras = db.UserSelectedAddOns.Where(p => p.RegID == bookednumbers.RegId && (p.BookedNumberId == bookednumbers.ID || p.BookedNumberId == null) && ((p.ProcessID == 1 && p.StatusId == 1) || (p.ProcessID == 2 && p.StatusId == 1))).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        if (saveplan != null)
                        {
                            //var list = GetSubscriptionId(saveplan.SubscriptionTypeIDs);
                            SavedPlanResponseObj.Plan = new Plan
                            {
                                Ids = saveplan.SubscriptionTypeIDs,
                                IsDiscounted = saveplan.IsDiscounted,
                                PromotionId = saveplan?.PromotionId ?? 0
                            };
                            SavedPlanResponseObj.IsProductB = saveplan.IsProductB;
                            if (bookednumbers.PromotionID != null)
                            {
                                SavedPlanResponseObj.Promotion = new List<Promotion>();
                                // SavedPlanResponseObj.Promotion.Add(GetPromotionEquation(bookednumbers.PromoCode.PromoDiscount));
                                promoCode = bookednumbers;
                            }
                            if (!string.IsNullOrEmpty(bookednumbers?.Registration.ProductCode))
                            {
                                SavedPlanResponseObj.ProductCode = bookednumbers.Registration.ProductCode;
                            }
                            else
                            {
                                SavedPlanResponseObj.ProductCode = DefaultProduct;
                            }
                            //else
                            //{
                            //    bookednumberwithpromo = db.Booked_Numbers.FirstOrDefault(x => x.RegId == bookednumbers.RegId && x.PromotionID != null);
                            //    if (bookednumberwithpromo != null)
                            //    {
                            //        SavedPlanResponseObj.Promotion = GetPromotionEquation(bookednumberwithpromo.PromoCode.PromoDiscount);
                            //        bookednumbers.PromotionID = bookednumberwithpromo.PromotionID;
                            //        bookednumbers.IDNumber = bookednumberwithpromo.IDNumber;
                            //        promoCode = bookednumberwithpromo;
                            //        db.SaveChanges();
                            //    }
                            //}
                            if (promoCode != null && promoCode.PromoCode.Code.Count() == 10)
                            {
                                Registration refererCustomerDetails = db.Registration.FirstOrDefault(x => x.RefererCode == promoCode.PromotionID && x.IsActive);
                                if (refererCustomerDetails != null)
                                {
                                    SavedPlanResponseObj.RefererCustomer = new RefererCustomer
                                    {
                                        Email = refererCustomerDetails.Email,
                                        MSISDN = refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber
                                    };

                                    Promotion promo = new Promotion();
                                    promo.PromotionDetails.Add("Email", refererCustomerDetails.Email);
                                    promo.PromotionDetails.Add("MSISDN", refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber);
                                    SavedPlanResponseObj.Promotion = new List<Promotion>();
                                    SavedPlanResponseObj.Promotion.Add(promo);
                                    //SavedPlanResponseObj.Promotion.PromotionDetails.Add("Email", refererCustomerDetails.Email);
                                    //SavedPlanResponseObj.Promotion.PromotionDetails.Add("MSISDN", refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber);
                                }
                            }
                        }
                        else
                        {
                            int RenewalPolicyServiceTypesCounter = 0;
                            ResultCode resultCode = null;
                            bool DiscountFlag = false;
                            ExternalProductAPIsClient ProductClinet = new ExternalProductAPIsClient();
                            Core.ExternalProductAPIs.Product ProductDtails = ProductClinet.GetProductDetailsByCode(int.Parse(bookednumbers.ProductCode));
                            List<RenewalPolicy> ListOfRenewalPolicy = ProductDtails.RenewalPolicy;
                            foreach (var _listOfRenewalPolicy in ListOfRenewalPolicy)
                            {
                                RenewalPolicyServiceTypesCounter = _listOfRenewalPolicy.RenewalPolicyServiceTypes.Count();
                            }
                            using (POPlanServices client1 = new POPlanServices())
                            {
                                if (!string.IsNullOrEmpty(MSISDN))
                                {
                                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                                    AvailableService = client1.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = null, ProductCode = int.Parse(bookednumbers.ProductCode) }, out resultCode);

                                    if (AvailableService.Count > 3) //many services allowed, will go with PAYG
                                    {
                                        AvailableService = AvailableService.Where(p => p.ChargingType == eServiceChargingType.PAYG).ToList();
                                        if (AvailableService.Count == 0)
                                        {
                                            AvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);
                                        }
                                    }
                                    if (RenewalPolicyServiceTypesCounter == AvailableService.Count)
                                    {
                                        List<int> subscriptionId = AvailableService.Select(x => x.Id).ToList<int>();
                                        string subscriptionIds = string.Join<int>(",", subscriptionId);
                                        SavedPlanResponseObj.Plan = new Plan
                                        {
                                            Ids = subscriptionIds,
                                            IsDiscounted = DiscountFlag,
                                            PromotionId = saveplan?.PromotionId ?? 0
                                        };
                                        // SavedPlanResponseObj.IsProductB = saveplan.IsProductB;
                                        if (bookednumbers.PromotionID != null)
                                        {
                                            SavedPlanResponseObj.Promotion = new List<Promotion>();
                                            //SavedPlanResponseObj.Promotion.Add(GetPromotionEquation(bookednumbers.PromoCode.PromoDiscount));
                                            promoCode = bookednumbers;
                                        }
                                        if (!string.IsNullOrEmpty(bookednumbers?.Registration?.ProductCode))
                                        {
                                            SavedPlanResponseObj.ProductCode = bookednumbers.ProductCode;
                                        }
                                        else
                                        {
                                            SavedPlanResponseObj.ProductCode = DefaultProduct;
                                        }
                                        if (promoCode != null && promoCode.PromoCode.Code.Count() == 10)
                                        {
                                            Registration refererCustomerDetails = db.Registration.FirstOrDefault(x => x.RefererCode == promoCode.PromotionID && x.IsActive);
                                            if (refererCustomerDetails != null)
                                            {
                                                SavedPlanResponseObj.RefererCustomer = new RefererCustomer
                                                {
                                                    Email = refererCustomerDetails.Email,
                                                    MSISDN = refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber
                                                };

                                                Promotion promo = new Promotion();
                                                promo.PromotionDetails.Add("Email", refererCustomerDetails.Email);
                                                promo.PromotionDetails.Add("MSISDN", refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber);
                                                SavedPlanResponseObj.Promotion = new List<Promotion>();
                                                SavedPlanResponseObj.Promotion.Add(promo);
                                                //SavedPlanResponseObj.Promotion.PromotionDetails.Add("Email", refererCustomerDetails.Email);
                                                //SavedPlanResponseObj.Promotion.PromotionDetails.Add("MSISDN", refererCustomerDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        var savebundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == bookednumbers.RegId.ToString());
                        if (savebundle != null)
                        {
                            SavedPlanResponseObj.Bundle = new Bundle
                            {
                                Ids = savebundle.BundleID,
                                IsDiscounted = savebundle.IsDiscounted
                            };
                        }

                        //Fill extras part
                        if (extras != null && extras.UserSelectedAddOnsDetails.Count > 0)
                        {
                            if (SavedPlanResponseObj == null) SavedPlanResponseObj = new SavedPlanResponse();
                            SavedPlanResponseObj.ExtrasSummary = new DataContract.Extras.SummaryResult() { Extras = new List<DataContract.Extras.Extra>(), Response = SavedPlanResponseObj.Response };
                            extras.UserSelectedAddOnsDetails.ToList().ForEach(p => SavedPlanResponseObj.ExtrasSummary.Extras.Add(new LP.WSC.Micro.DataContract.Extras.Extra() { Type = p.AddOn.AddOnType.Name, Value = p.Value, Price = p.AddOn.Price }));

                            var priceBaseAddOnsPrice = 0;// extras.UserSelectedAddOnsDetails.Where(p => p.AddOnDetails != null).Sum(p => p.AddOnDetails.Price);
                            var valueBaseAddOnsPrice = extras.UserSelectedAddOnsDetails.Where(p => p.AddOn.IsRootItem).Sum(p => decimal.Parse(p.Value));

                            SavedPlanResponseObj.ExtrasSummary.CostVATex = priceBaseAddOnsPrice + valueBaseAddOnsPrice;
                            SavedPlanResponseObj.ExtrasSummary.VATAmount = SavedPlanResponseObj.ExtrasSummary.CostVATex * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
                        }

                        var numbertochange = db.Booked_Numbers.FirstOrDefault(x => x.RegId == bookednumbers.RegId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber);
                        if (usercard != null)
                        {
                            var paymentgateway = new PaymentGateWayAPIs();
                            var paymentresponse = paymentgateway.GetCreditCardInfo(usercard.CreditID);
                            if (paymentresponse != null)
                                SavedPlanResponseObj.CardNumber = paymentresponse.CARDNO;
                            SavedPlanResponseObj.CreditID = usercard.CreditID;
                        }
                        if (numbertochange != null)
                        {
                            SavedPlanResponseObj.NumberToChange = numbertochange.BookedNumber;
                        }
                        if (saveplan != null && saveplan.ServicePaymentId != null)
                        {
                            SavedPlanResponseObj.PaymentTransactionId = saveplan.ServicePayment.PaymentTransactionId;
                        }
                        else
                        {
                            if (bookednumbers.ServicePaymentId != 0 && bookednumbers.ServicePaymentId != null)
                                SavedPlanResponseObj.PaymentTransactionId = bookednumbers.ServicePayment.PaymentTransactionId;
                            else
                            {
                                ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == bookednumbers.RegId && (x.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || x.ServiceId == (int)Core.Utilites.Services.FamilyPayment) && x.IsConfirmed == true && x.IsServiceDelivered == true);//geting the save payment id by the main MSISDN
                                if (servicePayment != null && saveplan != null)
                                {
                                    if (saveplan.ServicePaymentId == servicePayment.PaymentTransactionId) SavedPlanResponseObj.PaymentTransactionId = servicePayment.PaymentTransactionId;
                                }
                                //else
                                //{
                                //    if (db.Access.FirstOrDefault(x => x.BookedNumberID == bookednumbers.ID && x.Booked_Numbers.IsDealerReg == false) != null)
                                //    {
                                //        int AcessRegid = db.Access.FirstOrDefault(x => x.BookedNumberID == bookednumbers.ID).RegID; //geting the save payment id by the child MSISDN
                                //        servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == AcessRegid && x.ServiceId == (int)Core.Utilites.Services.FamilyPayment && x.IsConfirmed == true && x.IsServiceDelivered == true);
                                //        if (servicePayment != null)
                                //        {
                                //            SavedPlanResponseObj.PaymentTransactionId = servicePayment.PaymentTransactionId;
                                //        }
                                //    }
                                //}
                            }
                        }

                        responseCode = 0;
                        return SavedPlanResponseObj;
                    }
                    else
                    {
                        responseCode = -2;
                        return SavedPlanResponseObj;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("ExternalApis-GetSavesdPlan", "MSISDN=" + MSISDN + ",ex=" + ex);
                    responseCode = -3;
                    return SavedPlanResponseObj;
                }
            }
        }

        public List<DataContact.ExternalApis.BookedNumberV2> GetUserBookedNumbersV2(string Email, out int result)
        {
            string _vanityNobillCS = null;
            int _eventId = 0;
            int _promoId = 0;
            Dictionary<string, string> _promoDetails = new Dictionary<string, string>();
            bool IsUserHasActiveNumber;
            decimal _simPrice;
            decimal _vanityPrice;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> AllBookedNumberId = new List<Booked_Numbers>();
            List<Access> accesses = new List<Access>();
            SREServices.PlanPrice price = new SREServices.PlanPrice();
            Dictionary<string, string> _PromoDetails = new Dictionary<string, string>();
            result = 0;
            using (WSCEntities context = new WSCEntities())
            {
                var UserReg = context.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (UserReg == null)
                {
                    return new List<DataContact.ExternalApis.BookedNumberV2>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3)).ToList<Booked_Numbers>();
                accesses = context.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();
                IsUserHasActiveNumber = context.Booked_Numbers.Any(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                List<ESimDetails> _esimDetails = context.ESimDetails.Where(x => x.RegID == UserReg.ID).ToList<ESimDetails>();

                POPlanServices clientPoplan = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                List<DataContact.ExternalApis.BookedNumberV2> response = new List<DataContact.ExternalApis.BookedNumberV2>();
                foreach (var number in numbers)
                {
                    int productId = int.Parse(number.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(number.ProductCode);
                    }

                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(number.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        if (SavedPlanResponse.Plan != null)
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
                                }
                            }
                        }
                    }

                    VanityLevels vanitydetails = new VanityLevels();
                    if (number.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), number.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = number.ReservationTime.ToWSCFormat();

                    if (IsUserHasActiveNumber)
                    {
                        if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                        {
                            _simPrice = vanitydetails.PriceWithoutPlan;
                        }
                        else
                        {
                            _simPrice = 0;
                        }
                    }
                    else
                    {
                        if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                        {
                            _simPrice = vanitydetails.PriceWithoutPlan;
                        }
                        else
                        {
                            _simPrice = 0;
                        }
                    }
                    /* Promation cheking Date */
                    if (number.ReservationTime < VantiyCheckDate)
                    {
                        _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
                    }
                    else
                    {
                        _eventId = vanitydetails.EventID;
                        _promoId = vanitydetails.PromotionID;
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
                    }
                    bool hasLostSIM = context.LostSIMsLogs.Any(x => x.BookedNumberId == number.ID && x.IsReplaced != true);
                    DataContact.ExternalApis.BookedNumberV2 bookedNumber = new DataContact.ExternalApis.BookedNumberV2()
                    {
                        MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                        BookingCode = number.NumberBookingCode,
                        ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = number?.PromoCode?.Code,
                        VanityID = number.VanityLevelId,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = vanitydetails.Price,
                        SimPrice = _simPrice,
                        VanityNobillCS = _vanityNobillCS,/*vanitydetails.NOBILL_CS_Name*/
                        VanityCommitmentPeriod = vanitydetails.CommitmentPeriod,
                        Email = UserReg.Email,
                        CRMAccountNo = number.CRMAccountID,
                        ProductCode = number.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        IsPrimary = number.IsPrimary,
                        PaymentTransactionID = number.ServicePayment?.PAYID,
                        TagName = number.TagName,
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        IsDealerReg = number.IsDealerReg,
                        EventId = _eventId,/*vanitydetails.EventID,*/
                        PromoId = _promoId,/*vanitydetails.PromotionID,*/
                        PromoDetails = _promoDetails,//new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },
                        IsMNP = number.IsMNP,
                        IsEsim = _esimDetails.Any(x => x.BookedNumberID == number.ID && x.IsESIM == true && x.IsValid == true),
                        OperatorId = number.OperatorId ?? 0,
                        IMSI = _esimDetails.FirstOrDefault(x => x.RegID == number.RegId && (x.BookedNumberID == number.ID || x.BookedNumberID == 0))?.IMSI,
                        IsNumberPaid = number.ServicePaymentId == null ? false : true,
                        IsPlanPaid = context.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId)?.IsPlanPaid ?? false,
                        HasLostSIM = hasLostSIM,

                    };
                    response.Add(bookedNumber);
                }

                foreach (var access in accesses)
                {
                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                        if (savedPlansIds != null)
                        {
                            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                            {

                                price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
                            }

                        }
                    }
                    int productId = int.Parse(access.Booked_Numbers.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(access.Booked_Numbers.ProductCode);
                    }
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                    VanityLevels vanitydetails = new VanityLevels();
                    if (access.Booked_Numbers.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == access.Booked_Numbers.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), access.Booked_Numbers.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = access.Booked_Numbers.ReservationTime.ToWSCFormat();
                    if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                    {
                        _simPrice = vanitydetails.PriceWithoutPlan;
                        _vanityPrice = vanitydetails.PriceWithoutPlan;
                    }
                    else
                    {
                        _simPrice = 0;
                        _vanityPrice = 0;
                    }

                    if (access.Booked_Numbers.ReservationTime < VantiyCheckDate)
                    {
                        _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
                    }
                    else
                    {
                        _eventId = vanitydetails.EventID;
                        _promoId = vanitydetails.PromotionID;
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
                    }
                    DataContact.ExternalApis.BookedNumberV2 bookedNumber = new DataContact.ExternalApis.BookedNumberV2()
                    {
                        MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
                        BookingCode = access.Booked_Numbers.NumberBookingCode,
                        ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = access.Booked_Numbers?.PromoCode?.Code,
                        VanityID = access.Booked_Numbers.VanityLevelId,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = _vanityPrice,//price.NetCost != 0 ? vanitydetails.Price : vanitydetails.PriceWithoutPlan,
                        SimPrice = _simPrice,
                        VanityNobillCS = _vanityNobillCS,//vanitydetails.NOBILL_CS_Name,
                        Email = access.Booked_Numbers.Registration.Email,
                        CRMAccountNo = access.Booked_Numbers.CRMAccountID?.ToString(),
                        ProductCode = access.Booked_Numbers.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        PaymentTransactionID = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
                        TopupAmount = 0,
                        IsPrimary = access.Booked_Numbers.IsPrimary,
                        TagName = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.TagName : "",
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        EventId = _eventId,//vanitydetails.EventID,
                        PromoId = _promoId,//vanitydetails.PromotionID,
                        PromoDetails = _promoDetails,//new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },
                        IsDealerReg = access.Booked_Numbers.IsDealerReg,
                        IsMNP = access.Booked_Numbers.IsMNP,
                        IsEsim = _esimDetails.Any(x => x.BookedNumberID == access.Booked_Numbers.ID && x.IsESIM == true && x.IsValid == true),
                        OperatorId = access.Booked_Numbers.OperatorId ?? 0,
                        IMSI = _esimDetails.FirstOrDefault(x => x.RegID == access.Booked_Numbers.RegId && x.BookedNumberID == access.Booked_Numbers.ID)?.IMSI,
                        IsNumberPaid = access.Booked_Numbers.ServicePaymentId == null ? false : true,
                        IsPlanPaid = SavedPlanResponse.PaymentTransactionId == null ? false : true,
                    };
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }
        }

        public List<DataContact.ExternalApis.BookedNumber> GetUserBookedNumbers(string Email, out int result)
        {
            decimal _simPrice;
            decimal _vanityPrice;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Access> accesses = new List<Access>();
            SREServices.PlanPrice price = new SREServices.PlanPrice();
            result = 0;
            using (WSCEntities context = new WSCEntities())
            {
                var UserReg = context.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (UserReg == null)
                {
                    return new List<DataContact.ExternalApis.BookedNumber>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3)).ToList<Booked_Numbers>();
                accesses = context.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();

                POPlanServices clientPoplan = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                List<DataContact.ExternalApis.BookedNumber> response = new List<DataContact.ExternalApis.BookedNumber>();
                foreach (var number in numbers)
                {
                    int productId = int.Parse(number.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(number.ProductCode);
                    }

                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(number.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        if (SavedPlanResponse.Plan != null)
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    int ProductCode = 0;
                                    if (UserReg.ProductCode == null) ProductCode = int.Parse(number.ProductCode);
                                    else ProductCode = int.Parse(UserReg.ProductCode);
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = ProductCode } });
                                }
                            }
                        }
                    }

                    VanityLevels vanitydetails = new VanityLevels();
                    if (number.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), number.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = number.ReservationTime.ToWSCFormat();
                    if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                    {
                        _simPrice = vanitydetails.PriceWithoutPlan;
                    }
                    else
                    {
                        _simPrice = 0;
                    }
                    DataContact.ExternalApis.BookedNumber bookedNumber = new DataContact.ExternalApis.BookedNumber()
                    {
                        MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                        BookingCode = number.NumberBookingCode,
                        ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = number?.PromoCode?.Code,
                        VanityID = number.VanityLevels.VanityID,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = vanitydetails.Price,
                        SimPrice = _simPrice,
                        VanityNobillCS = vanitydetails.NOBILL_CS_Name,
                        VanityCommitmentPeriod = vanitydetails.CommitmentPeriod,
                        Email = UserReg.Email,
                        CRMAccountNo = number.CRMAccountID,
                        ProductCode = number.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        IsPrimary = number.IsPrimary,
                        PaymentTransactionID = number.ServicePayment?.PAYID,
                        TagName = number.TagName,
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        IsDealerReg = number.IsDealerReg
                    };
                    response.Add(bookedNumber);
                }

                foreach (var access in accesses)
                {
                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                        if (savedPlansIds != null)
                        {
                            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                            {
                                price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
                            }
                        }
                    }
                    int productId = int.Parse(access.Booked_Numbers.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(access.Booked_Numbers.ProductCode);
                    }
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                    VanityLevels vanitydetails = new VanityLevels();
                    if (access.Booked_Numbers.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == access.Booked_Numbers.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), access.Booked_Numbers.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = access.Booked_Numbers.ReservationTime.ToWSCFormat();
                    if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                    {
                        _simPrice = vanitydetails.PriceWithoutPlan;
                        _vanityPrice = vanitydetails.PriceWithoutPlan;
                    }
                    else
                    {
                        _simPrice = 0;
                        _vanityPrice = 0;
                    }
                    DataContact.ExternalApis.BookedNumber bookedNumber = new DataContact.ExternalApis.BookedNumber()
                    {
                        MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
                        BookingCode = access.Booked_Numbers.NumberBookingCode,
                        ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = access.Booked_Numbers?.PromoCode?.Code,
                        VanityID = access.Booked_Numbers.VanityLevels.VanityID,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = _vanityPrice,// price.NetCost != 0 ? vanitydetails.Price : vanitydetails.PriceWithoutPlan,
                        SimPrice = _simPrice,
                        VanityNobillCS = vanitydetails.NOBILL_CS_Name,
                        Email = access.Booked_Numbers.Registration.Email,
                        CRMAccountNo = access.Booked_Numbers.CRMAccountID?.ToString(),
                        ProductCode = access.Booked_Numbers.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        PaymentTransactionID = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
                        TopupAmount = 0,
                        IsPrimary = false,
                        TagName = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.TagName : "",
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0)
                    };
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }
        }

        public CustomerDetailsResponse GetCustomerDetails(string Email, out int responseCode)
        {
            CustomerDetailsResponse CustomerDetailsResponseobj = new CustomerDetailsResponse();
            var paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email & x.IsActive);
                Booked_Numbers userbookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email && x.ReservationStatus == 3);
                if (UserReg != null)
                {
                    Core.CRMIntegration.ReadCustomerResponse customerData;
                    CustomerDetailsResponseobj.FlowStatus = CommonUtilites.GetFlowStatus(UserReg.ID, out customerData);
                    if (UserReg.IDType == null)
                    {
                        CustomerDetailsResponseobj.IDType = 0;
                    }
                    else
                    {
                        CustomerDetailsResponseobj.IDType = UserReg.IDType;
                    }
                    if (UserReg.CustomerID == null)
                    {
                        CustomerDetailsResponseobj.CustomerID = "0";
                    }
                    else
                    {
                        CustomerDetailsResponseobj.CustomerID = UserReg.CustomerID;
                        if (UserReg.AccountNumber == null)
                        {
                            CustomerDetailsResponseobj.AccountID = userbookingNumber.CRMAccountID;
                        }
                        else
                        {
                            CustomerDetailsResponseobj.AccountID = UserReg.AccountNumber;
                        }
                    }
                    var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == UserReg.ID && x.IsActive && x.PaymentType == 1);
                    if (usercredit != null)
                    {
                        var cardInfo = paymentgateway.GetCreditCardInfo(usercredit.CreditID);
                        CustomerDetailsResponseobj.ExpiryDate = cardInfo.ExpiryDate;
                        CustomerDetailsResponseobj.CardNo = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4));
                        CustomerDetailsResponseobj.CardId = usercredit.CreditID;
                    }
                    if (!string.IsNullOrEmpty(UserReg?.ProductCode))
                    {
                        CustomerDetailsResponseobj.ProductCode = UserReg.ProductCode;
                    }
                    else
                    {
                        CustomerDetailsResponseobj.ProductCode = DefaultProduct;
                    }

                    responseCode = 0;
                    CustomerDetailsResponseobj.RegistrationDate = UserReg.DateTime;
                    CustomerDetailsResponseobj.DeviceId = UserReg.DeviceId;
                    CustomerDetailsResponseobj.IsAccountRecovery = UserReg.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation || UserReg.AccountStatus == (int)AccountStatus.AccountRecovery ? true : false;
                    CustomerDetailsResponseobj.ChannelId = GetCustomerChannel(Email);
                    CustomerDetailsResponseobj.CustomerHasSIM = IsCustomerHasSIM(UserReg);
                    CustomerDetailsResponseobj.Relatives = new List<Relative>();
                    int result = 0;
                    List<DataContact.ExternalApis.BookedNumber> numbersResponse = GetUserBookedNumbers(Email, out result);

                    foreach (DataContact.ExternalApis.BookedNumber number in numbersResponse)
                    {
                        if (number.IsPrimary == false)
                        {
                            Relative relatie = new Relative();
                            relatie.Email = number.Email;
                            // if (number.ProductCode == "2")
                            relatie.Type = RelativeType.SubAccount;
                            //else
                            //    relatie.Type = RelativeType.Regular;
                            relatie.Status = number.StatusID == ReservationType.Activated ? RelativeStatus.Active : (number.StatusID == ReservationType.commit || number.StatusID == ReservationType.initial ? RelativeStatus.Pending : RelativeStatus.Canceled);
                            CustomerDetailsResponseobj.Relatives.Add(relatie);
                        }
                    }
                    List<Access> Parents = new List<Access>();
                    Parents = UserReg.Booked_Numbers.Where(b => (b.ReservationStatus == (int)ReservationType.initial || b.ReservationStatus == (int)ReservationType.commit) && (b.BookingExpiryDate > DateTime.Now || b.BookingStatus == 1)).Select(b => b.Access.Where(x => x.AccessTypeID == 1).ToList()).FirstOrDefault();
                    if (Parents != null)
                    {
                        foreach (Access parent in Parents)
                        {
                            Relative relatie = new Relative();
                            relatie.Email = parent.Registration.Email;
                            relatie.Type = RelativeType.Parent;
                            relatie.Status = RelativeStatus.Active;
                            CustomerDetailsResponseobj.Relatives.Add(relatie);
                        }
                    }
                    return CustomerDetailsResponseobj;
                }
                else
                {
                    responseCode = -3;
                    return CustomerDetailsResponseobj;
                }
            }
        }

        public RegisterResponse Register(string email, string password, string lang, string productCode, out int responseCode, string channelId = "DST")
        {
            RegisterResponse RegisterResponseobj = new RegisterResponse();
            string CustomerId = string.Empty;
            string AccountNumber = string.Empty;
            bool verifiEmail = VerifiEmailAddress(email);
            if (!verifiEmail)
            {
                responseCode = -3;
                return null;
            }
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.Email == email);
                if (userreg == null)
                {
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRegisterURL"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterApiURL"], Method.POST);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    request.AddParameter("Email", email, ParameterType.QueryString);
                    request.AddParameter("password", "", ParameterType.QueryString);
                    request.AddParameter("lang", "", ParameterType.QueryString);
                    request.AddParameter("ChannelID", channelId, ParameterType.QueryString);
                    request.AddParameter("DeviceID", "", ParameterType.QueryString);
                    request.AddParameter("isSocial", false, ParameterType.QueryString);
                    response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var newreg = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                        RegisterResponseobj.CustomerId = newreg.CustomerID;
                        RegisterResponseobj.AccountNo = newreg.AccountNumber;
                        newreg.ProductCode = string.IsNullOrEmpty(productCode) ? DefaultProduct : productCode;
                        db.SaveChanges();
                        responseCode = 0;
                        return RegisterResponseobj;
                    }
                    else
                    {
                        responseCode = -1;
                        return RegisterResponseobj;
                    }
                }
                else if (!userreg.IsActive)
                {
                    responseCode = -4;
                    return RegisterResponseobj;
                }
                else
                {
                    responseCode = -2;

                    RegisterResponseobj.CustomerId = userreg.CustomerID;
                    RegisterResponseobj.AccountNo = userreg.AccountNumber;
                    return RegisterResponseobj;
                }
            }
        }

        public string GetEmailByMsisdin(string MSISDN, out int responseCode)
        {
            string email = "";
            using (WSCEntities db = new WSCEntities())
            {
                var numberDeta = db.Booked_Numbers.Where(x => x.BookedNumber == MSISDN).ToList();
                if (numberDeta.Count > 0)
                {
                    var usernumber = numberDeta.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial);
                    if (usernumber != null)
                    {

                        if (usernumber.Registration.Email == string.Empty || usernumber.Registration.Email == null) email = usernumber.Registration.DeviceId;
                        else email = usernumber.Registration.Email;
                    }

                    else
                    {
                        usernumber = numberDeta.OrderByDescending(y => y.ReservationTime).FirstOrDefault();
                        if (usernumber.Registration.Email == string.Empty || usernumber.Registration.Email == null) email = usernumber.Registration.DeviceId;
                        else email = usernumber.Registration.Email;
                    }
                }

                responseCode = 0;
                return email;
            }
        }

        private List<VanityLevels> GetAllVanityLevel()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true).ToList();
                return vanitLevel;
            }
        }

        public DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        public bool VerifiEmailAddress(string email)
        {
            bool issuccess = false;
            var requestUrl = string.Format("{0}?e={1}&k={2}", APIURl, email, APIKey);

            var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

            WebResponse webResponse = null;
            APIResultResponse = new APIResponse();
            try
            {
                webResponse = myRequest.GetResponse();
                using (var reader = new StreamReader(webResponse.GetResponseStream()))
                {
                    dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
                    APIResultResponse.result = result["result"];
                }

                if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                {
                    issuccess = true;
                }
                else
                {
                    issuccess = false;
                }
            }
            catch (Exception exception)
            {
                LP.WSC.Core.Logs.Logs.Error(exception, null);
            }
            finally
            {
                if (webResponse != null)
                {
                    webResponse.Dispose();
                }
            }
            return issuccess;
        }

        public bool UpdatePromoCode(int promoCodeId)
        {
            if (promoCodeId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == promoCodeId);
                    if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
                    {
                        if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
                        {
                            promoCode.Status = 1;
                            db.SaveChanges();
                            return true;
                        }
                        return true;
                    }
                    return false;
                }
            }
            return true;
        }

        public bool CancelCommitedNumber(string MSISDN, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit));
                if (number != null)
                {
                    int unReserveNumber = 0;

                    if (number.IsMNP == false) unReserveNumber = NumberBookingAPIs.UnReserveNumber(number.BookedNumber);
                    if (unReserveNumber == 0)
                    {
                        try
                        {
                            //var MNPnumber = db.Booked_Numbers.FirstOrDefault(x => x.MNPReferenceId == number.ID);
                            //if (MNPnumber != null)
                            //{
                            //    MNPnumber.ReservationStatus = (int)ReservationType.cancel;
                            //}
                            number.ReservationStatus = (int)ReservationType.cancel;
                            number.CancelReservationTime = DateTime.Now;
                            responseCode = 0;
                            UpdatePromoCode(number.PromotionID ?? 0);
                            db.SaveChanges();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = -2;
                            return true;
                        }
                    }
                    else
                    {
                        responseCode = -2;
                        return true;
                    }
                }
                else
                {
                    responseCode = -1;
                    return true;
                }
            }
        }

        public bool TerminationAccount(string email, out int responseCode, string terminationReason = "")
        {
            using (var db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.Email == email);
                if (registration == null)
                {
                    responseCode = -1;
                    return false;
                }
                var bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.commit).ToList();
                if (bookedNumbers != null && bookedNumbers.Any())
                {
                    foreach (var bookedNumber in bookedNumbers)
                    {
                        if (bookedNumber.BookingStatus == 1)
                        {
                            var casService = new Core.Integration.CAS_ServicesIntegration();
                            var terminateCustomerResponse = casService.TerminateCustomer(bookedNumber.BookedNumber);
                            if (terminateCustomerResponse == null || string.IsNullOrEmpty(terminateCustomerResponse.Code) || terminateCustomerResponse.Code != "0")
                            {
                                responseCode = -2;
                                return false;
                            }
                        }
                        else
                        {
                            CancelCommitedNumber(bookedNumber.BookedNumber, out responseCode);
                        }
                    }
                }
                registration.IsActive = false;
                registration.TerminationDate = DateTime.Now;
                registration.AccountStatus = (int)AccountStatus.Terminated;
                registration.TerminationReason = terminationReason;

                var userCreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == registration.ID && x.IsActive);
                if (userCreditcard != null)
                {
                    userCreditcard.IsActive = false;
                }
                db.SaveChanges();
                CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
                CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                CRMWrapper.DeleteCustomer(new DeleteCustomerRequest { contactid = registration?.CustomerID ?? "" });
                responseCode = 0;
                return true;
            }
        }

        public List<TerminationResult> TerminationAccounts(List<AccountDetails> accounts)
        {
            List<TerminationResult> Results = new List<TerminationResult>();
            int responseCode = 0;
            bool firstMatch = false;
            using (var db = new WSCEntities())
            {
                foreach (var account in accounts)
                {
                    var registration = db.Registration.FirstOrDefault(x => x.Email == account.Email);
                    if (registration == null)
                    {
                        Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result });
                        continue;
                    }
                    var bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.commit).ToList();
                    if (bookedNumbers != null && bookedNumbers.Any())
                    {
                        foreach (var bookedNumber in bookedNumbers)
                        {
                            if (bookedNumber.BookingStatus == 1)
                            {
                                var casService = new Core.Integration.CAS_ServicesIntegration();
                                var terminateCustomerResponse = casService.TerminateCustomer(bookedNumber.BookedNumber);
                                if (terminateCustomerResponse == null || string.IsNullOrEmpty(terminateCustomerResponse.Code) || terminateCustomerResponse.Code != "0")
                                {
                                    Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.ActiveNumberWasNotTerminated].Result });
                                    firstMatch = true;
                                    break;
                                }
                            }
                            else
                            {
                                CancelCommitedNumber(bookedNumber.BookedNumber, out responseCode);
                            }
                        }
                        if (firstMatch)
                        {
                            continue;
                        }
                    }
                    registration.IsActive = false;
                    registration.TerminationDate = DateTime.Now;
                    registration.AccountStatus = (int)AccountStatus.Terminated;
                    registration.TerminationReason = account.TerminationReason;
                    var userCreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == registration.ID && x.IsActive);
                    if (userCreditcard != null)
                    {
                        userCreditcard.IsActive = false;
                    }
                    db.SaveChanges();
                    CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
                    CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                    CRMWrapper.DeleteCustomer(new DeleteCustomerRequest { contactid = registration?.CustomerID ?? "" });
                    Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.Success].Result });
                }
                return Results;
            }
        }

        public CustomerScheduledActionResponse GetCustomerScheduledActions(string email, out ResponseCode responseCode)
        {
            CustomerScheduledActionResponse CustomerScheduledActionObj = new CustomerScheduledActionResponse();
            CustomerScheduledActionObj.currentScheduledAction = new CurrentScheduledAction();
            CustomerScheduledActionObj.CurrentStatus = new CurrentStatus();
            CustomerScheduledActionObj.ScheduledActionHistory = new List<ScheduledActionHistory>();
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
                if (user != null)
                {
                    if (user.ScheduledActionDate != null)
                    {
                        if (user.IsTerminationScheduled == true)
                        {
                            if (user.ScheduledActionDate > DateTime.Now)
                            {
                                CustomerScheduledActionObj.currentScheduledAction.Name = eScheduledAction.Termination.ToString();
                                CustomerScheduledActionObj.currentScheduledAction.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToString()));
                            }
                            if (!user.IsActive)
                            {
                                CustomerScheduledActionObj.CurrentStatus.Name = eScheduledAction.Termination.ToString();
                                CustomerScheduledActionObj.CurrentStatus.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.TerminationDate));
                            }
                        }
                        else if (user.IsPlanPaused == true)
                        {
                            string nextRenewalDate = string.Empty;
                            string bookednumber = user.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1).BookedNumber;
                            if (user.ScheduledActionDate > DateTime.Now)
                            {
                                CustomerScheduledActionObj.currentScheduledAction.Name = eScheduledAction.Hibernation.ToString();
                                CustomerScheduledActionObj.currentScheduledAction.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToString()));
                            }
                            else
                            {
                                PlanServices.NextRenewalDetails renewalDetail = GetNextPlanRenewalDetail(bookednumber);
                                if (renewalDetail.CurrentPlansStatus == PlanServices.PlansStatus.Hibernated)
                                {
                                    CustomerScheduledActionObj.CurrentStatus.Name = eScheduledAction.Hibernation.ToString();
                                    CustomerScheduledActionObj.CurrentStatus.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(renewalDetail.HibernateStartDate));
                                }
                            }
                        }
                    }
                    ScheduledActionHistory scheduledActionHistory = null;
                    foreach (ScheduleHistory action in db.ScheduleHistory.Where(p => p.RegId == user.ID).OrderBy(p => p.DateTime))
                    {
                        if (action.Action.Contains("Request"))
                        {
                            scheduledActionHistory = new ScheduledActionHistory();
                            scheduledActionHistory.Name = (action.Action == eScheduledActionHistory.RequestHibernation.ToString() || action.Action == eScheduledActionHistory.CancelHibernation.ToString()) ? eScheduledAction.Hibernation.ToString() : eScheduledAction.Termination.ToString();
                            scheduledActionHistory.RequestDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(action.DateTime.Value.ToString()));
                        }
                        else
                        {
                            if (scheduledActionHistory != null && action.Action.Contains(scheduledActionHistory.Name))
                            {
                                scheduledActionHistory.CancelDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(action.DateTime.Value.ToString()));
                                CustomerScheduledActionObj.ScheduledActionHistory.Add(scheduledActionHistory);
                            }
                            else
                            {
                                CustomerScheduledActionObj.ScheduledActionHistory.Add(scheduledActionHistory);
                            }
                        }
                    }
                }
            }
            responseCode = ResponseCode.Success;
            return CustomerScheduledActionObj;
        }

        private bool GetNextPlanRenewal(string MSISDN, out string nextRenewalDate)
        {
            nextRenewalDate = string.Empty;

            bool IsHibernate = false;

            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
            {
                try
                {
                    var response = client.GetNextRenewalDetails(MSISDN, 0);
                    if (response != null)
                    {
                        nextRenewalDate = response.NextRenewalDate.ToWSCFormat();
                        IsHibernate = response.IsPaused;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextPlanRenewal", " ex: " + ex);
                }
            }
            return IsHibernate;
        }

        private PlanServices.NextRenewalDetails GetNextPlanRenewalDetail(string MSISDN)
        {
            PlanServices.NextRenewalDetails nextrenewaldetails = null;
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    resultcode = client.GetNextRenewalDetails(MSISDN, out nextrenewaldetails);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return nextrenewaldetails;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextRenewalDate", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return nextrenewaldetails;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextPlanRenewal", " ex: " + ex);
                    return nextrenewaldetails;
                }
            }
        }

        public bool ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate, out ResponseCode responseCode)
        {
            SREServices.eAutoRenewalScheduledActions scheduledActionMAP;
            //if (scheduledAction== eScheduledAction.Hibernation)
            //{
            //    scheduledActionMAP = SREServes.eAutoRenewalScheduledActions.Hibernate;
            //}
            //else if(scheduledAction == eScheduledAction.Termination)
            //{
            //    scheduledActionMAP = SREServes.eAutoRenewalScheduledActions.CancelSchedule;
            //}
            PlanServices.NextRenewalDetails nextrenewaldetails = null;
            using (WSCEntities db = new WSCEntities())
            {
                bool resultcode = false;
                Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if (registration == null)
                {
                    responseCode = ResponseCode.EmailNotregistered;
                    return false;
                }
                Booked_Numbers number = registration.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (registration != null && number != null)
                {
                    #region CancelHibernation

                    if (action == eAction.Cancel && scheduledAction == eScheduledAction.Hibernation)
                    {
                        bool IsPlanPaused = registration.IsPlanPaused ?? false;
                        if (registration.ScheduledActionDate != null && IsPlanPaused)
                        {
                            if (registration.ScheduledActionDate < DateTime.Now)
                            {
                                responseCode = ResponseCode.Success;
                                return true;
                            }
                            scheduledActionMAP = SREServices.eAutoRenewalScheduledActions.CancelSchedule;
                            resultcode = ApplyCustomerPlansScheduleStatus(number.BookedNumber, scheduledActionMAP);
                            if (resultcode == true)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.CancelHibernation.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = registration.ID
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsPlanPaused = false;
                                registration.ScheduledActionDate = null;
                                db.SaveChanges();
                                responseCode = ResponseCode.Success;
                                return true;
                            }
                            //else if (resultcode.ErrorCode == "070")
                            //{
                            //    responseCode = ResponseCode.Accountnotfound;
                            //    return false;
                            //}
                            else
                            {
                                responseCode = ResponseCode.FAILED;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = ResponseCode.Success;
                            return true;
                        }
                    }

                    #endregion CancelHibernation

                    #region CancelTermination

                    else if (action == eAction.Cancel && scheduledAction == eScheduledAction.Termination)
                    {
                        bool IsTerminationScheduled = registration.IsTerminationScheduled ?? false;
                        if (registration.ScheduledActionDate != null && IsTerminationScheduled)
                        {
                            scheduledActionMAP = SREServices.eAutoRenewalScheduledActions.CancelSchedule;
                            resultcode = ApplyCustomerPlansScheduleStatus(number.BookedNumber, scheduledActionMAP);
                            if (resultcode == true)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.CancelTermination.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = registration.ID
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsTerminationScheduled = false;
                                registration.ScheduledActionDate = null;
                                registration.TerminationReason = null;
                                db.SaveChanges();
                                responseCode = ResponseCode.Success;
                                return true;
                            }
                            //else if (resultcode.ErrorCode == "070")
                            //{
                            //    responseCode = ResponseCode.Accountnotfound;
                            //    return false;
                            //}
                            else
                            {
                                responseCode = ResponseCode.FAILED;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = ResponseCode.Success;
                            return true;
                        }
                    }

                    #endregion CancelTermination

                    #region scheduledHibernation

                    else if (action == eAction.Schedule && scheduledAction == eScheduledAction.Hibernation)
                    {
                        if (registration.IsTerminationScheduled != true)
                        {
                            var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
                            string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                            string nextrenewaldatetime = string.Empty;
                            GetNextPlanRenewal(msisdn, out nextrenewaldatetime);
                            if (!string.IsNullOrEmpty(nextrenewaldatetime))
                            {
                                bool result = false;
                                if (!string.IsNullOrEmpty(autoResumePlanDate))
                                {
                                    DateTime resumeplandate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(autoResumePlanDate));

                                    result = ApplyCustomerPlansScheduleStatusWithAutoCancel(msisdn, resumeplandate);
                                }
                                else
                                {
                                    result = ApplyCustomerPlansScheduleStatus(msisdn, SREServices.eAutoRenewalScheduledActions.Hibernate);
                                }
                                if (result)
                                {
                                    ScheduleHistory schedulehistory = new ScheduleHistory()
                                    {
                                        Action = eScheduledActionHistory.RequestHibernation.ToString(),
                                        DateTime = DateTime.Now,
                                        RegId = registration.ID
                                    };
                                    db.ScheduleHistory.Add(schedulehistory);
                                    registration.IsPlanPaused = true;
                                    registration.IsTerminationScheduled = false;
                                    registration.TerminationReason = null;
                                    registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldatetime);
                                    db.SaveChanges();
                                    responseCode = ResponseCode.Success;
                                    return true;
                                }
                                else
                                {
                                    responseCode = ResponseCode.FAILED;
                                    return false;
                                }
                            }
                            else
                            {
                                responseCode = ResponseCode.FAILED;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = ResponseCode.Success;
                            return true;
                        }
                    }

                    #endregion scheduledHibernation

                    #region scheduledTermination

                    else if (action == eAction.Schedule && scheduledAction == eScheduledAction.Termination)
                    {
                        if (registration.IsTerminationScheduled != true)
                        {
                            nextrenewaldetails = GetNextPlanRenewalDetail(number.BookedNumber);
                            if (!string.IsNullOrEmpty(nextrenewaldetails.NextRenewalDate.ToString()))
                            {
                                if (ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Suspend))
                                {
                                    if (nextrenewaldetails.LastRenewalStatus == PlanServices.RenewalStatus.Failed || nextrenewaldetails.LastRenewalStatus == PlanServices.RenewalStatus.FailedAndOfflinePaymentNotSupported || nextrenewaldetails.CurrentPlansStatus == PlanServices.PlansStatus.Hibernated)
                                    {
                                        HttpClientContext.Add("ResponseCode", "9");
                                        HttpClientContext.Add("uniqueDeviceId", email);
                                        ScheduleHistory schedulehistory = new ScheduleHistory()
                                        {
                                            Action = eScheduledActionHistory.RequestTermination.ToString(),
                                            DateTime = DateTime.Now,
                                            RegId = registration.ID
                                        };
                                        db.ScheduleHistory.Add(schedulehistory);
                                        registration.IsTerminationScheduled = true;
                                        registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
                                        if (registration.IsPlanPaused == true)
                                        {
                                            ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Suspend);
                                            registration.IsPlanPaused = false;
                                        }
                                        db.SaveChanges();
                                        int Code = 0;
                                        TerminationAccount(registration.Email, out Code);
                                        if (Code != 0)
                                        {
                                            responseCode = ResponseCode.FAILED;
                                            return false;
                                        }
                                        else
                                        {
                                            responseCode = ResponseCode.Success;
                                            return true;
                                        }
                                    }
                                    else if (AddToQueue(registration.Email, DateTimeOffset.Parse(nextrenewaldetails.NextRenewalDate.ToString()).UtcDateTime))
                                    {
                                        HttpClientContext.Add("SCHEDULEDTERMINATIONDATE", Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString()).ToString("dd/MM/yyyy HH:mm:ss"));
                                        ScheduleHistory schedulehistory = new ScheduleHistory()
                                        {
                                            Action = eScheduledActionHistory.RequestTermination.ToString(),
                                            DateTime = DateTime.Now,
                                            RegId = registration.ID
                                        };
                                        db.ScheduleHistory.Add(schedulehistory);
                                        registration.IsTerminationScheduled = true;
                                        registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
                                        if (registration.IsPlanPaused == true)
                                        {
                                            ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Hibernate);
                                            registration.IsPlanPaused = false;
                                        }
                                        db.SaveChanges();
                                        responseCode = ResponseCode.Success;
                                        return true;
                                    }
                                    else
                                    {
                                        responseCode = ResponseCode.FAILED;
                                        return false;
                                    }
                                }
                                else
                                {
                                    responseCode = ResponseCode.FAILED;
                                    return false;
                                }
                            }
                            else
                            {
                                responseCode = ResponseCode.FAILED;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = ResponseCode.Success;
                            return true;
                        }
                    }

                    #endregion scheduledTermination

                    else
                    {
                        responseCode = ResponseCode.FAILED;
                        return false;
                    }
                }
                else
                {
                    responseCode = ResponseCode.FAILED;
                    return false;
                }
            }
        }

        private bool ApplyCustomerPlansScheduleStatus(string MSISDN, SREServices.eAutoRenewalScheduledActions scheduledActions)
        {
            SREServices.ResultCode resultcode = null;
            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
            {
                try
                {
                    client.ApplyCustomerPlansScheduleStatus(MSISDN, scheduledActions, null, 0);

                    //if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
                    //{ }
                    //else
                    //{
                    //    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                    //    return false;
                    //}
                }
                //catch(System.ServiceModel.FaultException faultException)
                //{
                //    //resultcode = (SREServes.ResultCode)faultException.
                //}
                catch (Exception ex) when (ex is Exception || ex is System.ServiceModel.FaultException)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", " ex: " + ex);
                    return false;
                }
            }
            return true;
        }

        private bool ApplyCustomerPlansScheduleStatusWithAutoCancel(string MSISDN, DateTime autoCancelDate)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    resultcode = client.ApplyCustomerPlansScheduleStatusWithAutoCancel(MSISDN, PlanServices.eScheduledActions.Hibernate, autoCancelDate);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", " ex: " + ex);
                    return false;
                }
            }
        }

        private bool AddToQueue(string email, DateTime scheduleDate)
        {
            try
            {
                using (AddToQueue.CSesbAddToQueueClient client = new AddToQueue.CSesbAddToQueueClient())
                {
                    if (client.AddScheduleAccountTermination(email, scheduleDate))
                        return true;
                    else
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-AddToQueue", " email: " + email);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", " ex: " + ex);
                return false;
            }
        }

        /// <summary>
        /// Get registration info
        /// If registration is not exist - register
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="responseCode">Response code</param>
        /// <returns>Registered customer info</returns>
        public GetRegistrationInfoResponse GetRegistrationInfo(string email, out ResponseCode responseCode)
        {
            var responseCodeInt = 0;
            var response = new GetRegistrationInfoResponse();
            Register(email, string.Empty, string.Empty, string.Empty, out responseCodeInt);
            if (responseCodeInt == -1)
            {
                responseCode = ResponseCode.NotRegisteredInWSC;
                return response;
            }
            using (var db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if (registration == null)
                {
                    responseCode = ResponseCode.NotRegisteredInWSC;
                    return response;
                }
                response.Email = registration.Email;
                response.RegisterDate = registration.DateTime.HasValue ? registration.DateTime.Value : DateTime.Now;
                var bookedNumber = db.Booked_Numbers
                    .FirstOrDefault(x => x.RegId == registration.ID &&
                        (x.ReservationStatus == (int)ReservationType.commit ||
                         x.ReservationStatus == (int)ReservationType.initial ||
                         x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (bookedNumber != null)
                {
                    response.CurrentReservedPhone = bookedNumber.BookedNumber;
                    response.IsCurrentPhoneIsActivated = bookedNumber.BookingStatus == 1
                        && bookedNumber.ReservationStatus == (int)ReservationType.commit;
                }
            }
            responseCode = ResponseCode.Success;
            return response;
        }

        /// <summary>
        /// Get number info
        /// </summary>
        /// <param name="msisdn">Phone number</param>
        /// <param name="responseCode">Response code</param>
        /// <returns>Phone number info</returns>
        public GetNumberInfoResponse GetNumberInfo(string msisdn, out ResponseCode responseCode)
        {
            var response = new GetNumberInfoResponse() { Phone = msisdn, IsAvailableForReservation = true };
            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            if (msisdn.Length != 12)
            {
                responseCode = ResponseCode.InvalidMSISDN;
                return response;
            }
            using (var db = new WSCEntities())
            {
                var alreadyBooked = db.Booked_Numbers
                    .Any(x => x.BookedNumber == msisdn &&
                        (x.ReservationStatus == (int)ReservationType.commit ||
                         x.ReservationStatus == (int)ReservationType.initial ||
                         x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                response.IsAvailableForReservation = !alreadyBooked;
            }
            var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(msisdn);
            if (numberDetailsResponse != null && numberDetailsResponse.Number != null)
            {
                response.IsAvailableForReservation = numberDetailsResponse.Number.BookingStatus == 1;
                response.VanityLevel = numberDetailsResponse.Number.Category;
            }
            responseCode = ResponseCode.Success;
            return response;
        }

        /// <summary>
        /// Reserve special number for customer
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="msisdn">Phone number</param>
        /// <param name="vanityLevel">Vanity level</param>
        /// <param name="responseCode">Response code</param>
        /// <returns>Reservation response</returns>
        public void ReserveNumber(string email, string msisdn, int vanityLevel, out ResponseCode responseCode)
        {
            var getNumberInfoResponse = GetNumberInfo(msisdn, out responseCode);
            if (responseCode != ResponseCode.Success)
            {
                return;
            }
            getNumberInfoResponse.VanityLevel = getNumberInfoResponse.VanityLevel > 0 ? getNumberInfoResponse.VanityLevel : vanityLevel;
            if (getNumberInfoResponse == null || getNumberInfoResponse.IsAvailableForReservation == false)
            {
                responseCode = ResponseCode.MsisdnAlreadyRegistered;
                return;
            }
            var registrationId = PrepareCustomerForSettingBookedNumber(email, out responseCode);
            if (registrationId <= 0)
            {
                return;
            }
            try
            {
                var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(getNumberInfoResponse.Phone);
                if (numberDetailsResponse != null && numberDetailsResponse.Number != null && numberDetailsResponse.Number.BookingStatus == 1)
                {
                    var reserveNumberResponse = NumberBookingAPIs.ReserveSpecialNumber("0", getNumberInfoResponse.Phone);
                    if (reserveNumberResponse != 0)
                    {
                        responseCode = ResponseCode.ThisNumberIsNotReserved;
                        return;
                    }
                }
                using (var db = new WSCEntities())
                {
                    //vanity change 
                    VanityLevels vanityDetails = db.VanityLevels.FirstOrDefault(x => x.VanityID == getNumberInfoResponse.VanityLevel && x.Version == VanityVersion);
                    //------------------------------
                    var bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(msisdn.Substring(msisdn.Length - 7, 7));
                    var bookedNumber = new Booked_Numbers()
                    {
                        RegId = registrationId,
                        BookedNumber = getNumberInfoResponse.Phone,
                        ReservationTime = DateTime.Now,
                        ReservationStatus = (int)ReservationType.initial,
                        BookingStatus = 0,
                        NumberBookingCode = bookingCode,
                        BookingExpiryDate = DateTime.Now.AddDays(PremiumNumbersReservationPeriodDays),
                        Email = email,
                        UserIP = "10.10.10.10",
                        VanityLevelId = vanityDetails.Id,
                        Language = "en"
                    };
                    db.Booked_Numbers.Add(bookedNumber);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                responseCode = ResponseCode.FAILED;
                return;
            }
            responseCode = ResponseCode.Success;
        }

        /// <summary>
        /// Checking if customer available for setting a booked number
        /// </summary>
        /// <param name="email">Customer email</param>
        /// <param name="responseCode">Response code</param>
        /// <returns>Registration id</returns>
        private int PrepareCustomerForSettingBookedNumber(string email, out ResponseCode responseCode)
        {
            using (var db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if (registration == null)
                {
                    responseCode = ResponseCode.NotRegisteredInWSC;
                    return 0;
                }
                var currentBookedNumber = db.Booked_Numbers
                    .FirstOrDefault(x => x.RegId == registration.ID &&
                        (x.ReservationStatus == (int)ReservationType.commit ||
                         x.ReservationStatus == (int)ReservationType.initial ||
                         x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (currentBookedNumber != null)// Try to cancel reservation
                {
                    if (currentBookedNumber.BookingStatus == 1 && currentBookedNumber.ReservationStatus == (int)ReservationType.commit)
                    {
                        responseCode = ResponseCode.CustomerHasActivatedNumber;
                        return 0;
                    }
                    var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(currentBookedNumber.BookedNumber);
                    if (numberDetailsResponse != null && numberDetailsResponse.Number != null && numberDetailsResponse.Number.BookingStatus != 1)
                    {
                        var unReserveNumberResponse = NumberBookingAPIs.UnReserveNumber(currentBookedNumber.BookedNumber);
                        if (unReserveNumberResponse != 0)
                        {
                            responseCode = ResponseCode.SelectedPhoneNumberCanNotBeUnreserved;
                            return 0;
                        }
                    }
                    try
                    {
                        var mnpNumber = db.Booked_Numbers.FirstOrDefault(x => x.MNPReferenceId == currentBookedNumber.ID);
                        if (mnpNumber != null)
                        {
                            mnpNumber.ReservationStatus = (int)ReservationType.autoCancel;
                            mnpNumber.CancelReservationTime = DateTime.Now;
                        }
                        currentBookedNumber.ReservationStatus = (int)ReservationType.autoCancel;
                        currentBookedNumber.CancelReservationTime = DateTime.Now;
                        UpdatePromoCode(currentBookedNumber.PromotionID ?? 0);
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                        responseCode = ResponseCode.FAILED;
                        return 0;
                    }
                }
                responseCode = ResponseCode.Success;
                return registration.ID;
            }
        }

        /// <summary>
        /// to retrieve the customer platform (Android, iOS)
        /// </summary>
        /// <param name="email">email address</param>
        /// <returns></returns>
        public string GetCustomerChannel(string email)
        {
            string ChannelId = null;
            using (var db = new WSCEntities())
            {
                //-------------------------Old table-------------
                //WSCAPISession session = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.APIKey == "Email" && p.APIValue == email);
                //if (session != null)
                //{
                //    WSCAPISession channel = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.WSCAPISessionID == session.WSCAPISessionID && p.APIKey == "ChannelID");
                //    if (channel != null && channel.APIValue != null)
                //    {
                //        ChannelId = channel.APIValue;
                //    }
                //}
                //--------------------------------------
                //-----------------New Table---------------------
                WSCSession session = db.WSCSession.Include("WSCSessionData").FirstOrDefault(p => (p.WSCSessionData.Any(x => x.APIKey == "Email")) && (p.WSCSessionData.Any(x => x.APIValue == email)));

                if (session != null)
                {
                    //WSCSession channel = db.WSCSession.Include("WSCSessionData").OrderByDescending(p => p.ID).FirstOrDefault(p => p.WSCAPISessionID == session.WSCAPISessionID && p.WSCSessionData.FirstOrDefault(x=>x.APIKey== "ChannelID")!=null );
                    List<WSCSessionData> channel = session.WSCSessionData.ToList();
                    if (channel.Count > 0 && channel.FirstOrDefault(x => x.APIKey == "ChannelID") != null)
                    {
                        ChannelId = channel.FirstOrDefault(x => x.APIKey == "ChannelID").APIValue;
                    }
                }
                //--------------------------------------

                return ChannelId;
            }
        }

        private bool IsCustomerHasSIM(Registration user)
        {
            DataAccess.DeliveryRequest deliveryRequest = user.DeliveryRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.OperationType == (int)Core.Utilites.OperationType.CustomerHasSIM && p.RequestStatus == 3);
            if (deliveryRequest != null && deliveryRequest.RequestDateTime.AddMinutes(_timeOfDeliveryInMinForCustomerHasSIM) > DateTime.Now)
            {
                return true;
            }
            return false;
        }

        public DataContact.ExternalApis.booleanResult CancelReservation(string MSISDN)
        {
            DataContact.ExternalApis.booleanResult Result = new DataContact.ExternalApis.booleanResult();
            int regId = 0;
            string DeviceID = null;
            string Email = null;
            Registration user = null;
            using (WSCEntities db = new WSCEntities())
            {
                if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
                {
                    Email = ClientContext.Instance["Email"];
                    regId = int.Parse(ClientContext.Instance["RegId"]);
                    user = db.Registration.FirstOrDefault(x => x.ID == regId);
                }
                else if (!string.IsNullOrEmpty(WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                {
                    DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                    user = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (user != null)
                    {
                        regId = user.ID;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                    return Result;
                }
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == MSISDN && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
                    //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                if (ActiveNumber != null && MSISDN == ActiveNumber.BookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
                    if (MNPNumber != null)
                    {
                        MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                        MNPNumber.CancelReservationTime = DateTime.Now;
                        db.SaveChanges();
                    }
                }

                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                int responseCode = -1;
                bool isNumberReserved = false;
                foreach (var number in bookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                    if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && (number.Registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) || number.Registration.DeviceId == DeviceID || number.RegId == regId))
                    {
                        responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                        if (responseCode == 0)
                        {
                            try
                            {
                                if (ActiveNumber != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
                                {
                                    UpdatePromoCode(ActiveNumber.PromotionID ?? 0);
                                    ActiveNumber.PromotionID = null;
                                }
                                isNumberReserved = true;
                                number.ReservationStatus = (int)ReservationType.cancel;
                                number.CancelReservationTime = DateTime.Now;
                                //ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
                                if (MNPNumber != null)
                                {
                                    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                    MNPNumber.CancelReservationTime = DateTime.Now;
                                }
                                UpdatePromoCode(number.PromotionID ?? 0);
                                db.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                                number.ReservationStatus = (int)ReservationType.initial;
                                db.SaveChanges();
                            }
                        }
                    }
                }
                //if (isNumberReserved)
                //{
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
                //}
                //else
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
                //    return Result;
                //}
            }
        }

        public booleanResult ChangeEmail(string OldEmail, string NewEmail, out int responseCode)
        {
            List<string> productcategory = new List<string>();
            POPlanServices client = new POPlanServices();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
            booleanResult ChangeEmail = new booleanResult();
            RegexUtilities regUtil = new RegexUtilities();
            string verficationCode = string.Empty;
            Core.Integration.CAS_ServicesIntegration CAS = new Core.Integration.CAS_ServicesIntegration();
            string AccountNumber = null;
            NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.Email == OldEmail);
                if (user == null) { responseCode = -7; return ChangeEmail; }
                List<Booked_Numbers> bookednumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                bool iSEmailUpdatedInCAS = false;
                bool iSEmailUpdatedInNotificationEngine = true;
                HttpClientContext.Add("RegId", user.ID);
                var readCustomerObj = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = user.CustomerID });

                List<string> listOfProdactCodes = bookednumber.Select(x => x.ProductCode).Distinct().ToList();
                foreach (var listOfProdactCode in listOfProdactCodes)
                {
                    int productId = int.Parse(listOfProdactCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(user.ProductCode);
                    }
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                    productcategory.Add(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value);
                }

                #region ---------Validations----------

                if (!regUtil.IsValidEmail(NewEmail))
                {
                    responseCode = -3;
                    return ChangeEmail;
                }
                else
                {
                    VerifiEmailAddress(NewEmail);
                }
                if (!AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                {
                    responseCode = -3;
                    return ChangeEmail;
                }
                else if (db.Registration.Any(p => p.Email.Equals(NewEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
                {
                    responseCode = -2;
                    return ChangeEmail;
                }
                else if (db.Registration.Any(p => p.Email.Equals(NewEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive)))
                {
                    //responseCode = -4;
                    //return ChangeEmail;
                    var regold = db.Registration.FirstOrDefault(p => p.Email.Equals(NewEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive));
                    regold.Email = "";
                    foreach (LP.WSC.DataAccess.Booked_Numbers number in regold.Booked_Numbers)
                    {
                        number.Email = "";
                    }

                }

                #endregion ---------Validations----------

                Booked_Numbers ActiveNumber = bookednumber.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);

                #region ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------

                #region ---------Update email in CAS & SRE----------

                if (ActiveNumber != null)
                {
                    iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, NewEmail);
                }

                #endregion ---------Update email in CAS & SRE----------

                if (iSEmailUpdatedInCAS || ActiveNumber == null)
                {
                    // string InvokedMethodName = string.IsNullOrEmpty(ClientContext.InvokedMethodName()) ? System.Web.HttpContext.Current.Items["MethodName"].ToString() : ClientContext.InvokedMethodName();
                    NotificationEngine notification = new NotificationEngine();
                    List<EventParam> parameterList = new List<EventParam>();
                    parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = OldEmail });
                    parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "FALSE" });
                    parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "TRUE" });
                    parameterList.Add(new EventParam() { Name = "NewEmail", Value = NewEmail });
                    notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", OldEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.OldEmail").GetAwaiter().GetResult();

                    if (!CommonUtilites.UpdateNotification(user.ID, OldEmail, "UpdateEmail", null, NewEmail))
                    {
                        LP.Core.Utilities.Logging.LPLogger.Error("UpdateNotificationFailed,UpdateEmail");
                        iSEmailUpdatedInNotificationEngine = false;
                    }

                    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                    List<@params> param = new List<@params>();
                    param.Add(new @params { key = "email", value = NewEmail });
                    param.Add(new @params { key = "code", value = verficationCode });
                    string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);

                    parameterList = new List<EventParam>();
                    parameterList.Add(new EventParam() { Name = "URL_VerificationCode_DP", Value = Url });
                    parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = NewEmail });
                    parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "TRUE" });
                    parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "FALSE" });
                    parameterList.Add(new EventParam() { Name = "ScheduleTime", Value = "0.00:00:01" });
                    parameterList.Add(new EventParam() { Name = "NewEmail", Value = NewEmail });
                    notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", NewEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.NewEmail").GetAwaiter().GetResult();

                    #endregion ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------

                    if (iSEmailUpdatedInNotificationEngine)
                    {

                        #region ---------Update email in TaxInvoiceSystem----------

                        //TaxInvoiceSystemWrapper.Customer(new Core.TaxInvoiceSystemIntegration.CustomerRequest { CRMCustomerID = user.CustomerID, Email = updateEmailRequest.NewEmail, MSISDN = ActiveNumber.BookedNumber, Name = readCustomerObj?.Data?.firstname });

                        #endregion ---------Update email in TaxInvoiceSystem----------

                        #region ---------Update email in SRE----------
                        if (ActiveNumber != null)
                            client.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = ActiveNumber.BookedNumber, Email = NewEmail }, out resultCode);

                        #endregion ---------Update email in SRE----------

                        #region ---------Update email in CRM----------

                        if (user.AccountNumber != null)
                        {
                            AccountNumber = user.AccountNumber;
                        }
                        else
                        {
                            AccountNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID).CRMAccountID;
                        }

                        if (!productcategory.Contains("Family"))
                        {
                            CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = NewEmail, Action_Level = 1 });
                        }
                        else
                        {
                            CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = NewEmail, accountno = AccountNumber, Action_Level = 2 });
                        }

                        // NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                        UpdateCustomerPreferences.ChangeEmail(new Core.NotificationIntegration.NotificationContract.ChangEmailRequest()
                        {
                            oldEmail = OldEmail,
                            NewEmail = NewEmail,
                            WaitResponse = true
                        }
                       );

                        //     UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                        //     {
                        //         Email = NewEmail,
                        //         MSISDN = new List<string>() { ActiveNumber.BookedNumber }
                        //,
                        //         OperationType = "UPDATEEMAIL",
                        //         WaitResponse = false
                        //     }
                        //);

                        #endregion ---------Update email in CRM----------

                        #region ---------Update email in selfCare DB----------

                        user.Email = NewEmail;
                        user.IsEmailVerified = false;
                        foreach (var item in bookednumber)
                        {
                            item.Email = NewEmail;
                        }
                        string CurrentsessionID = ClientContext.APISessionId();
                        System.Threading.Tasks.Task.Run(() => CommonSession.ClearSessionsDBExceptSessionID(OldEmail, CurrentsessionID));
                        //----------old Table----------------------
                        var currentSession = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(z => z.APIKey == "Email" && (z.APIValue == OldEmail) && z.WSCAPISessionID == CurrentsessionID);
                        if (currentSession != null)
                        {
                            currentSession.APIValue = NewEmail;
                        }
                        //----------old Table----------------------
                        //----------New Table----------------------
                        //var currentSession = db.WSCSession.Include("WSCSessionData").OrderByDescending(p => p.ID).FirstOrDefault(z => z.WSCSessionData.FirstOrDefault(c=>c.APIKey == "Email")!=null && (z.WSCSessionData.FirstOrDefault(x=>x.APIValue == OldEmail)!=null ) && z.WSCAPISessionID == CurrentsessionID);
                        //if (currentSession != null && currentSession.WSCSessionData.Count > 0)
                        //{
                        //    currentSession.WSCSessionData.FirstOrDefault().APIValue = NewEmail;
                        //}
                        //--------------------------------
                        db.SaveChanges();

                        #endregion ---------Update email in selfCare DB----------
                    }
                    else if (ActiveNumber != null)
                    {
                        // CAS-Rollback
                        iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, OldEmail);
                        responseCode = -6;
                        return ChangeEmail;
                    }
                }
                else
                {
                    responseCode = -6;
                    return ChangeEmail;
                }

                responseCode = 0;
                return ChangeEmail;
            }
        }

        public DataContact.ExternalApis.booleanResult CancelInitialReservation(string MSISDN, string Email)
        {
            DataContact.ExternalApis.booleanResult Result = new DataContact.ExternalApis.booleanResult();
            Registration user = null;
            using (WSCEntities db = new WSCEntities())
            {
                user = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (user == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Result;
                }

                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }

                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId == user.ID && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                int responseCode = -1;

                if (bookedNumber == null || bookedNumber.Count < 1)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }
                foreach (var number in bookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                    if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                    {
                        responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                        if (responseCode == 0)
                        {
                            try
                            {
                                number.ReservationStatus = (int)ReservationType.cancel;
                                number.CancelReservationTime = DateTime.Now;
                                // ValidateVanityNumberWithPlans.CancelUserSelectedPlan(user.ID);
                                if (MNPNumber != null)
                                {
                                    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                    MNPNumber.CancelReservationTime = DateTime.Now;
                                }
                                UpdatePromoCode(number.PromotionID ?? 0);
                                db.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                                number.ReservationStatus = (int)ReservationType.initial;
                                db.SaveChanges();
                            }
                        }
                    }
                }
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        }

        public DataContact.ExternalApis.booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        {
            DataContact.ExternalApis.booleanResult Result = new DataContact.ExternalApis.booleanResult();
            //int regId = 0;
            //string DeviceID = null;
            //string Email = null;
            Registration user = null;
            using (WSCEntities db = new WSCEntities())
            {
                user = db.Registration.FirstOrDefault(x => x.Email == Email);

                if (user == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Result;
                }

                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }

                var bookedNumber = user.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.commit || z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                int responseCode = -1;

                if (bookedNumber == null || bookedNumber.Count < 1)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }
                foreach (var number in bookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                    if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.commit))
                    {
                        try
                        {
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddDays(ExtensionPeriodinDays);
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                            number.ReservationStatus = (int)ReservationType.initial;
                            db.SaveChanges();
                        }
                    }
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        }

        public List<DataContact.ExternalApis.BookedNumberV2> GetAllUserBookedNumbers(string Email, out int result)
        {
            string _vanityNobillCS = null;
            int _eventId = 0;
            int _promoId = 0;
            Dictionary<string, string> _promoDetails = new Dictionary<string, string>();

            bool IsUserHasActiveNumber;
            decimal _simPrice;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> AllBookedNumberId = new List<Booked_Numbers>();
            List<Access> accesses = new List<Access>();
            SREServices.PlanPrice price = new SREServices.PlanPrice();
            Dictionary<string, string> _PromoDetails = new Dictionary<string, string>();
            result = 0;
            using (WSCEntities context = new WSCEntities())
            {
                var UserReg = context.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (UserReg == null)
                {
                    return new List<DataContact.ExternalApis.BookedNumberV2>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == 4 || x.ReservationStatus == 5)).ToList<Booked_Numbers>();
                accesses = context.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial || x.Booked_Numbers.ReservationStatus == 4 || x.Booked_Numbers.ReservationStatus == 5)/* && x.Booked_Numbers.BookingExpiryDate > DateTime.Now*/) && x.AccessTypeID == 1).ToList();
                IsUserHasActiveNumber = context.Booked_Numbers.Any(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                List<ESimDetails> _esimDetails = context.ESimDetails.Where(x => x.RegID == UserReg.ID).ToList<ESimDetails>();
                POPlanServices clientPoplan = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                List<DataContact.ExternalApis.BookedNumberV2> response = new List<DataContact.ExternalApis.BookedNumberV2>();
                foreach (var number in numbers)
                {
                    int productId = int.Parse(number.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(number.ProductCode);
                    }

                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(number.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        if (SavedPlanResponse.Plan != null)
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
                                }
                            }
                        }
                    }

                    VanityLevels vanitydetails = new VanityLevels();
                    if (number.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), number.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = number.ReservationTime.ToWSCFormat();

                    if (IsUserHasActiveNumber)
                    {
                        if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                        {
                            _simPrice = vanitydetails.PriceWithoutPlan;
                        }
                        else
                        {
                            _simPrice = 0;
                        }
                    }
                    else
                    {
                        if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                        {
                            _simPrice = vanitydetails.PriceWithoutPlan;
                        }
                        else
                        {
                            _simPrice = 0;
                        }
                    }

                    if (number.ReservationTime < VantiyCheckDate)
                    {
                        _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
                    }
                    else
                    {
                        _eventId = vanitydetails.EventID;
                        _promoId = vanitydetails.PromotionID;
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
                    }

                    DataContact.ExternalApis.BookedNumberV2 bookedNumber = new DataContact.ExternalApis.BookedNumberV2()
                    {
                        MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                        BookingCode = number.NumberBookingCode,
                        ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = number?.PromoCode?.Code,
                        VanityID = number.VanityLevelId,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = vanitydetails.Price,
                        SimPrice = _simPrice,
                        VanityNobillCS = _vanityNobillCS,/*vanitydetails.NOBILL_CS_Name*/
                        VanityCommitmentPeriod = vanitydetails.CommitmentPeriod,
                        Email = UserReg.Email,
                        CRMAccountNo = number.CRMAccountID,
                        ProductCode = number.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        IsPrimary = number.IsPrimary,
                        PaymentTransactionID = number.ServicePayment?.PAYID,
                        TagName = number.TagName,
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        IsDealerReg = number.IsDealerReg,
                        EventId = _eventId/*vanitydetails.EventID*/,
                        PromoId = _promoId,/*vanitydetails.PromotionID,*/
                        PromoDetails = _promoDetails, /*/*new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },*/
                        IsMNP = number.IsMNP,
                        IsEsim = _esimDetails.Any(x => x.BookedNumberID == number.ID && x.IsESIM == true && x.IsValid == true),
                        OperatorId = number.OperatorId ?? 0,
                        CancelReservationTime = number.CancelReservationTime.ToWSCFormat()
                    };
                    response.Add(bookedNumber);
                }

                foreach (var access in accesses)
                {
                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavesdPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

                    if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
                    {
                        int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                        if (savedPlansIds != null)
                        {
                            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                            {
                                price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
                            }
                        }
                    }
                    int productId = int.Parse(access.Booked_Numbers.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(access.Booked_Numbers.ProductCode);
                    }
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                    VanityLevels vanitydetails = new VanityLevels();
                    if (access.Booked_Numbers.VanityLevelId.HasValue)
                        vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == access.Booked_Numbers.VanityLevelId).FirstOrDefault();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), access.Booked_Numbers.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = access.Booked_Numbers.ReservationTime.ToWSCFormat();
                    if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
                    {
                        _simPrice = vanitydetails.PriceWithoutPlan;
                    }
                    else
                    {
                        _simPrice = 0;
                    }
                    if (access.Booked_Numbers.ReservationTime < VantiyCheckDate)
                    {
                        _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
                    }
                    else
                    {
                        _eventId = vanitydetails.EventID;
                        _promoId = vanitydetails.PromotionID;
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
                    }
                    DataContact.ExternalApis.BookedNumberV2 bookedNumber = new DataContact.ExternalApis.BookedNumberV2()
                    {
                        MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
                        BookingCode = access.Booked_Numbers.NumberBookingCode,
                        ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = access.Booked_Numbers?.PromoCode?.Code,
                        VanityID = access.Booked_Numbers.VanityLevelId,
                        VanityDesc = vanitydetails.Description,
                        VanityPrice = price.NetCost != 0 ? vanitydetails.Price : vanitydetails.PriceWithoutPlan,
                        SimPrice = _simPrice,
                        VanityNobillCS = _vanityNobillCS,/*vanitydetails.NOBILL_CS_Name*/
                        Email = access.Booked_Numbers.Registration.Email,
                        CRMAccountNo = access.Booked_Numbers.CRMAccountID?.ToString(),
                        ProductCode = access.Booked_Numbers.ProductCode,
                        PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
                        PaymentTransactionID = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
                        TopupAmount = 0,
                        IsPrimary = access.Booked_Numbers.IsPrimary,
                        TagName = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.TagName : "",
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        EventId = _eventId/*vanitydetails.EventID*/,
                        PromoId = _promoId,/*vanitydetails.PromotionID,*/
                        PromoDetails = _promoDetails, /*/*new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },*/
                        IsDealerReg = access.Booked_Numbers.IsDealerReg,
                        IsMNP = access.Booked_Numbers.IsMNP,
                        IsEsim = _esimDetails.Any(x => x.BookedNumberID == access.Booked_Numbers.ID && x.IsESIM == true && x.IsValid == true),
                        OperatorId = access.Booked_Numbers.OperatorId ?? 0,
                        CancelReservationTime = access.Booked_Numbers.CancelReservationTime.ToWSCFormat()
                    };
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }
        }

        public booleanResult ReBookExpiredNumber(string expiredMSISDN, string email, int extensionPeriodinDays)
        {
            DataContact.ExternalApis.booleanResult Result = new DataContact.ExternalApis.booleanResult();
            Booked_Numbers ModifyBookNumberRecord = new Booked_Numbers();
            int responseCode = -1;
            if (extensionPeriodinDays == 0)
            {
                extensionPeriodinDays = DefultExtensionPeriodinDays;
            }
            RegexUtilities regUtil = new RegexUtilities();
            if (!regUtil.IsValidEmail(email))
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                return Result;
            }
            using (WSCEntities context = new WSCEntities())
            {
                Registration UserReg = context.Registration.Include("Booked_Numbers").FirstOrDefault(x => x.Email == email && x.IsActive);
                if (UserReg == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Result;
                }
                else
                {
                    if (!expiredMSISDN.StartsWith(COUNTRY_CODE))
                    {
                        expiredMSISDN = COUNTRY_CODE + expiredMSISDN;
                    }
                    List<Booked_Numbers> UserBookedNumbers = UserReg.Booked_Numbers.Select(x => x).ToList<Booked_Numbers>();
                    if (UserBookedNumbers.Any(x => x.ReservationStatus == 3 && x.BookingStatus == 1))
                    {
                        if (UserBookedNumbers.Any(x => x.BookedNumber == expiredMSISDN))
                        {
                            NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(expiredMSISDN);

                            if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                            {
                                responseCode = NumberBookingAPIs.ReserveVanityNumber(expiredMSISDN, numberResponse.Number.Category);
                                if (responseCode != 0)
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                                    return Result;
                                }
                                else
                                {
                                    // bool CheckPaymentFromServicePayment = false;
                                    ModifyBookNumberRecord = UserBookedNumbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN);
                                    //Booked_Numbers ModifyBookNumberRecord = context.Booked_Numbers.OrderByDescending(x=>x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN && x.RegId==UserReg.ID);
                                    bool CheckPayment = context.UserSelectedPlan.Any(x => x.BookedNumberId == ModifyBookNumberRecord.ID && x.ServicePaymentId != null);
                                    //if (CheckPayment!=null) CheckPaymentFromServicePayment = context.ServicePayment.Any(x => x.ID == CheckPayment.ServicePaymentId && x.IsConfirmed == true && x.IsServiceDelivered == true);
                                    if (CheckPayment) ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.commit;
                                    else ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.initial;
                                    ModifyBookNumberRecord.BookingExpiryDate = DateTime.Now.AddDays(extensionPeriodinDays);
                                    if (ModifyBookNumberRecord.CancelReservationTime != null) { ModifyBookNumberRecord.CancelReservationTime = null; }

                                    context.SaveChanges();
                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        if (!UserBookedNumbers.Any(x => x.ReservationStatus == 3 || x.ReservationStatus == 1))
                        {
                            if (UserBookedNumbers.Any(x => x.BookedNumber == expiredMSISDN))
                            {
                                NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(expiredMSISDN);

                                if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                                {
                                    responseCode = NumberBookingAPIs.ReserveVanityNumber(expiredMSISDN, numberResponse.Number.Category);
                                    if (responseCode != 0)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                                        return Result;
                                    }
                                    else
                                    {
                                        ModifyBookNumberRecord = context.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN && x.RegId == UserReg.ID);
                                        // Booked_Numbers ModifyBookNumberRecord = UserBookedNumber.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN);
                                        bool CheckPayment = context.UserSelectedPlan.Any(x => x.BookedNumberId == ModifyBookNumberRecord.ID && x.ServicePaymentId != null);

                                        if (CheckPayment) ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.commit;
                                        else ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.initial;
                                        ModifyBookNumberRecord.BookingExpiryDate = DateTime.Now.AddDays(extensionPeriodinDays);
                                        if (ModifyBookNumberRecord.CancelReservationTime != null) { ModifyBookNumberRecord.CancelReservationTime = null; }
                                        context.SaveChanges();
                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                            return Result;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Getting a credit cards ids by emails
        /// </summary>
        /// <param name="emails">Emails for searching</param>
        /// <returns></returns>
        public List<CreditCardIDAndEmail> GetCreditCardIDsByEmails(List<string> emails)
        {
            if (emails == null || !emails.Any())
            {
                return new List<CreditCardIDAndEmail>();
            }
            emails = emails.Where(Helpers.IsValidEmailAddress).Select(e => e.ToLower()).ToList();
            if (!emails.Any())
            {
                return new List<CreditCardIDAndEmail>();
            }
            using (var db = new WSCEntities())
            {
                var creditCardIDsWithEmails =
                    (from registration in db.Registration
                     join userCredit in db.UserCreditCard on registration.ID equals userCredit.RegID
                     where emails.Contains(registration.Email.ToLower())
                     select new CreditCardIDAndEmail
                     {
                         CreditCardID = userCredit.CreditID,
                         Email = registration.Email
                     }).ToList();
                return creditCardIDsWithEmails;
            }
        }

        public int CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        {
            int result = 0;
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
                if (user != null)
                {
                    if (user.ScheduledActionDate != null)
                    {
                        if (user.ScheduledActionDate < DateTime.Now)
                        {
                            result = 0;
                        }
                        ScheduleHistory schedulehistory = new ScheduleHistory()
                        {
                            Action = eScheduledActionHistory.CancelHibernation.ToString(),
                            DateTime = DateTime.Now,
                            RegId = user.ID
                        };
                        db.ScheduleHistory.Add(schedulehistory);
                        user.IsPlanPaused = false;
                        user.ScheduledActionDate = null;
                        db.SaveChanges();
                        result = 0;
                    }
                }
                else
                {
                    result = -2;//email not exist
                }

            }
            return result;
        }

        public GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email, out int result)
        {
            double DAmount = 0;
            List<string> Promotions = new List<string>();
            PromoForLater userPromo = new PromoForLater();
            PromoCode UserPromoCode = new PromoCode();
            GetOnboardingFulfillmentsResponse Results = new GetOnboardingFulfillmentsResponse();
            Results.Fulfilments = new List<Fulfilment>();
            Booked_Numbers UserBookedNumbers = new Booked_Numbers();
            Registration UserRegistrationDetails = new Registration();
            UserSelectedPlan UserSelectedPlanDetails = new UserSelectedPlan();
            ServicePayment UserPaymentDetails = new ServicePayment();
            DeliveryRequest UserDeliveryDetails = new DeliveryRequest();
            ESimDetails SimDetails = new ESimDetails();
            List<Verification> UserActiveOTP = new List<Verification>();
            List<VerificationOTP> UserActiveOTPWithMSISDN = new List<VerificationOTP>();
            CallDeliveryAPIs.TrackInformationResponse trackinformation;
            using (WSCEntities db = new WSCEntities())
            {
                UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if (UserRegistrationDetails == null)
                {
                    result = -3;
                    return Results;
                }

                UserBookedNumbers = UserRegistrationDetails.Booked_Numbers.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.IsPrimary == true);
                //if (UserBookedNumbers == null && UserRegistrationDetails.Booked_Numbers.Any(x => x.RegId == UserRegistrationDetails.ID && x.BookingStatus == 1))
                //{
                //    result = -4;
                //    return Results;
                //}
                //else if (UserBookedNumbers == null)
                //{
                //    result = -5;
                //    return Results;
                //}
                UserSelectedPlanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID);
                UserPaymentDetails = db.ServicePayment.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID /*&& x.PaymentStatus == 4*/ && x.IsConfirmed == true);
                SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.IsValid == true);
                userPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID);
                UserActiveOTP = db.Verification.Where(x => x.RegID == UserRegistrationDetails.ID && x.ExpiryDate >= DateTime.Now && x.Status == 1).ToList();

                if (UserBookedNumbers != null) UserActiveOTPWithMSISDN = db.VerificationOTP.Where(x => x.MSISDN == UserBookedNumbers.BookedNumber && x.ExpiryDate >= DateTime.Now).ToList();
                //if(userPromo!=null)
                //{
                //    UserPromoCode = db.PromoCode.FirstOrDefault(x => x.ID == userPromo.PromoCodeID);
                //}
                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == UserRegistrationDetails.ID && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                //---------------------------------------------Numbers Selection Details -------------------------------------------------------------
                Fulfilment NumberSelctionDetails = new Fulfilment();
                Fulfilment PlanSelection = new Fulfilment();
                Fulfilment AccountCreated = new Fulfilment();
                Fulfilment Payment = new Fulfilment();
                Fulfilment Delivery = new Fulfilment();
                Fulfilment SIMScan = new Fulfilment();
                Fulfilment ActiveOTP = new Fulfilment();

                if (UserBookedNumbers != null)
                {

                    NumberSelctionDetails.OnboardingItemType = "Number Selection";

                    if (UserBookedNumbers != null && UserBookedNumbers.ReservationStatus == (int)ReservationType.commit)
                    {
                        if (UserPaymentDetails == null)
                            UserPaymentDetails = db.ServicePayment.FirstOrDefault(x => x.ID == UserBookedNumbers.ServicePaymentId /*&& x.PaymentStatus == 4*/ && x.IsConfirmed == true);
                        NumberSelctionDetails.Key = null;
                    }
                    else NumberSelctionDetails.Key = UserBookedNumbers.ID.ToString();
                    NumberSelctionDetails.ExtraData = new Dictionary<string, string>() { { "MSISDN", UserBookedNumbers.BookedNumber }, { "Vanity level", UserBookedNumbers.VanityLevels.Description }, { "Reservation Date", UserBookedNumbers.ReservationTime.ToString() }, { "Expiry Date", UserBookedNumbers.BookingExpiryDate.ToString() } };
                    NumberSelctionDetails.IsFulfilled = true;
                    Results.Fulfilments.Add(NumberSelctionDetails);
                }
                else
                {
                    NumberSelctionDetails.OnboardingItemType = "Number Selection";
                    NumberSelctionDetails.IsFulfilled = false;
                    Results.Fulfilments.Add(NumberSelctionDetails);

                }

                if (UserSelectedPlanDetails != null)
                {
                    ResultCode resultCode;
                    List<int> ListIDs = UserSelectedPlanDetails.SubscriptionTypeIDs.ToIntegerList();
                    POPlanServices clinet = new POPlanServices();
                    PlanPrice planPrice;
                    planPrice = clinet.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = clinet.GetProductCode(UserRegistrationDetails.ID) } }, true, out resultCode);
                    var promotions = planPrice.Promotions.Select(x => x.PromotionDTO).ToList<PromotionDTO>();
                    if (promotions != null)
                    {
                        foreach (var promotion in promotions)
                        {

                            if (promotion != null) Promotions.Add(promotion.Type + "-" + promotion.Value + " ");
                        }
                    }
                    PlanSelection.OnboardingItemType = "Plan Selection";
                    if (UserBookedNumbers != null && UserBookedNumbers.ReservationStatus == (int)ReservationType.commit) PlanSelection.Key = null;
                    else PlanSelection.Key = UserRegistrationDetails.ID.ToString();
                    double dplanPrice = (double)planPrice.NetCostVATExc;

                    List<Service> AvailableService = clinet.GetServices(new ServiceRequest { /* ProductCode = int.Parse(booked_numbers.ProductCode),*/ IncludeDisabledServices = true, ServiceIds = ListIDs }, out resultCode);

                    string planList = string.Empty;
                    foreach (var subscription in AvailableService)
                    {
                        if (subscription != null)
                        {
                            planList = planList + subscription.Name + ",";

                        }
                    }
                    planList = planList.Remove(planList.Length - 1);


                    PlanSelection.ExtraData = new Dictionary<string, string>() { { "Plans", planList }, { "Price", string.Format("{0:0.00}", dplanPrice) + " " + CURRENCY }, { "Promotions", string.Join("/", Promotions) }, { "Promo Id", userPromo?.PromoCodeID.ToString() ?? null } };
                    PlanSelection.IsFulfilled = true;
                    Results.Fulfilments.Add(PlanSelection);
                }
                else
                {
                    PlanSelection.OnboardingItemType = "Plan Selection";
                    PlanSelection.IsFulfilled = false;
                    Results.Fulfilments.Add(PlanSelection);
                }

                string AccountType;
                POPlanServices PoClient = new POPlanServices();
                var POFamilyProdact = PoClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);

                if (POFamilyProdact.Any(y => y.ProductCode == Convert.ToInt16(UserRegistrationDetails.ProductCode)))
                {
                    AccountType = "Main Account";
                }
                else
                {
                    AccountType = "Family Account";
                }

                AccountCreated.OnboardingItemType = "Account Created";
                if (UserBookedNumbers != null && UserBookedNumbers.ReservationStatus == (int)ReservationType.commit) AccountCreated.Key = null;
                else AccountCreated.Key = UserRegistrationDetails.ID.ToString();
                AccountCreated.ExtraData = new Dictionary<string, string>() { { "Email", UserRegistrationDetails.Email }, { "Registration Date", UserRegistrationDetails.DateTime.ToString() }, { "Account Type", AccountType } };
                AccountCreated.IsFulfilled = true;
                Results.Fulfilments.Add(AccountCreated);

                if (UserPaymentDetails != null)
                {
                    UserCreditCard userCard = db.UserCreditCard.OrderByDescending(p => p.CreationDate).FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.IsActive == true);
                    var paymentgateway = new PaymentGateWayAPIs();
                    string _method = null;
                    PaymentMethod _paymentmethode = new PaymentMethod();
                    if (userCard != null)
                    {
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(userCard.CreditID);
                        if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = "CreditCard";
                        else _method = ePaymentTypes.ApplePay.ToString();
                    }

                    else
                    {
                        if ((ePaymentTypes)Convert.ToInt32(UserPaymentDetails.PaymentTypeId) == ePaymentTypes.Shop)
                            if (UserPaymentDetails.OrderID.StartsWith("CASH_SHOP_"))
                                _method = "DA Cash";
                            else
                                _method = "DA " + UserPaymentDetails.OrderID.Split('-')[1];

                        else

                            _method = ((ePaymentTypes)Convert.ToInt32(UserPaymentDetails.PaymentTypeId)).ToString();


                    }


                    Payment.OnboardingItemType = "Payment";
                    Payment.Key = null;
                    if (UserPaymentDetails?.Amount != null) DAmount = (double)UserPaymentDetails?.Amount;

                    Payment.ExtraData = new Dictionary<string, string>() { { "Amount", string.Format("{0:0.00}", DAmount) + " " + CURRENCY ?? null }, { "Payment Date", UserPaymentDetails.CreationDate.ToString() ?? null }, { "payment method", _method } };
                    Payment.IsFulfilled = true;
                    Results.Fulfilments.Add(Payment);
                }
                else
                {
                    Payment.OnboardingItemType = "Payment";
                    Payment.IsFulfilled = false;
                    Results.Fulfilments.Add(Payment);
                }
                if (delivery != null)
                {
                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {
                        trackinformation = Client.GetTrackInformation(delivery.CareemBookingID, delivery.RegID);
                    }
                    Delivery.OnboardingItemType = "Delivery";
                    if (UserBookedNumbers != null && UserBookedNumbers.ReservationStatus == (int)ReservationType.commit) Delivery.Key = null;
                    else Delivery.Key = delivery.CareemBookingID;
                    Delivery.ExtraData = new Dictionary<string, string>() { { "Request Time", delivery.RequestDateTime.ToString() }, { "Driver Name", delivery.DriverName }, { "Request Status", trackinformation.status } };
                    Delivery.IsFulfilled = true;
                    Results.Fulfilments.Add(Delivery);
                }
                else
                {
                    Delivery.OnboardingItemType = "Delivery";
                    Delivery.IsFulfilled = false;
                    Results.Fulfilments.Add(Delivery);
                }

                if (SimDetails != null)
                {
                    string SimType;
                    if (SimDetails.IsESIM == true)
                    {
                        SimType = "E-Sim";
                    }
                    else
                    {
                        SimType = "Normal";
                    }

                    SIMScan.OnboardingItemType = "SIM Scan";
                    SIMScan.Key = UserRegistrationDetails.ID.ToString();
                    SIMScan.ExtraData = new Dictionary<string, string>() { { "IMSI", SimDetails.IMSI }, { "Sim Type", SimType } };
                    SIMScan.IsFulfilled = true;
                    Results.Fulfilments.Add(SIMScan);
                }
                else
                {
                    SIMScan.OnboardingItemType = "SIM Scan";
                    SIMScan.IsFulfilled = false;
                    Results.Fulfilments.Add(SIMScan);
                }

                if (UserActiveOTP.Count > 0 && UserActiveOTP != null)
                {
                    ActiveOTP.OnboardingItemType = "Active OTP";
                    ActiveOTP.Key = null;
                    ActiveOTP.ExtraData = new Dictionary<string, string>();

                    foreach (var OTP in UserActiveOTP.OrderByDescending(x => x.CodeDateTime).DistinctBy(x => x.MonitoredProcessID))
                    {
                        //Enum.GetName(typeof(MonitoredProcesses), OTP.MonitoredProcessID);
                        ActiveOTP.ExtraData.Add(Enum.GetName(typeof(MonitoredProcesses), OTP.MonitoredProcessID), OTP.Code);
                        //ActiveOTP.ExtraData.Add(OTPDictinary);
                    }

                    ActiveOTP.IsFulfilled = true;
                    Results.Fulfilments.Add(ActiveOTP);
                }
                //if (UserActiveOTPWithMSISDN.Count > 0 && UserActiveOTPWithMSISDN != null)
                //{
                //    ActiveOTP.OnboardingItemType = "Active OTP";
                //    ActiveOTP.Key = null;
                //    ActiveOTP.ExtraData = new Dictionary<string, string>();

                //    foreach (var OTP in UserActiveOTPWithMSISDN)
                //    {
                //        Enum.GetName(typeof(MonitoredProcesses), OTP);
                //        ActiveOTP.ExtraData.Add(Enum.GetName(typeof(MonitoredProcesses), OTP.MonitoredProcessID), OTP.Code);
                //        //ActiveOTP.ExtraData.Add(OTPDictinary);
                //    }

                //    ActiveOTP.IsFulfilled = true;
                //    Results.Fulfilments.Add(ActiveOTP);
                //}

                //add Identity info
                UserIdentity identity = db.UserIdentity.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID);

                if (identity != null)
                {

                    Results.Fulfilments.Add(new Fulfilment()
                    {
                        OnboardingItemType = "Customer Identity",
                        IsFulfilled = true,
                        Key = "CustomerIdentity",
                        ExtraData = new Dictionary<string, string>()
                        {
                            {"IDNumber",identity.IDNumber},
                            {"IDType",Enum.GetName(typeof(IdTypeDisplay),identity.IDType.Value).ToString()},
                            {"FirstName", identity.FirstName},
                            {"SecondName", identity.SecondName},
                            {"ThirdName", identity.ThirdName},
                            {"LastName", identity.LastName},
                            {"NationalityID", identity.NationalityID},
                            {"NationalityName", identity.NationalityName},
                            {"DateOfBirth", identity.DateOfBirth.GetValueOrDefault().ToString()},
                            {"ExpiryDate", identity.ExpiryDate.GetValueOrDefault().ToString()},
                            {"Gender", identity.Gender.GetValueOrDefault().ToString() == "1" ? "Male" :identity.Gender.GetValueOrDefault().ToString() == "2" ? "Female":"" },
                            {"ContactNumber", identity.ContactNumber},
                            {"PACINumber", identity.PACINumber},

                        }
                    });


                    List<IdentityImages> images = db.IdentityImages.Where(x => x.UserIdentityID == identity.ID).ToList();
                    if (images.Count > 0)
                    {
                        Results.CustomerDocuments = new List<CustomerDocuments>();

                        foreach (IdentityImages img in images)
                        {
                            Results.CustomerDocuments.Add(new CustomerDocuments()
                            {
                                Type = ((DataContact.ExternalApis.IdentityImageType)img.Type).ToString(),
                                DocumentId = img.Base64String
                            });
                        }
                    }

                    IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == identity.ID);
                    if (address != null)
                    {
                        List<Governorates> governorates = db.Governorates.ToList();
                        string Address = address.GovernorateAreas.Name;
                        Results.Fulfilments.Add(new Fulfilment()
                        {
                            OnboardingItemType = "Customer Address",
                            IsFulfilled = true,
                            Key = "CustomerAddress",
                            ExtraData = new Dictionary<string, string>()
                        {
                            //{"GovernorateID",address.GovernorateID.ToString()},
                             {"Governorate",governorates.FirstOrDefault(x=>x.ID==address.GovernorateID).Name},
                            //{"AreaID",address.AreaID.ToString()},
                            {"Area",address.Area},
                            {"Block",address.Block},
                            {"Street",address.Street},
                            {"Building",address.Building},
                            {"Floor",address.Floor},
                            {"Direction",address.Direction},

                        }
                        });
                    }
                }



                result = 0;
                return Results;

            }


        }

        public booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key, out int responseCode)
        {
            booleanResult Results = new booleanResult();
            Booked_Numbers UserBookedNumbers = new Booked_Numbers();
            Registration UserRegistrationDetails = new Registration();
            UserSelectedPlan UserSelectedPlanDetails = new UserSelectedPlan();
            ServicePayment UserPaymentDetails = new ServicePayment();
            DeliveryRequest UserDeliveryDetails = new DeliveryRequest();
            ESimDetails SimDetails = new ESimDetails();
            CallDeliveryAPIs.TrackInformationResponse trackinformation;
            using (WSCEntities db = new WSCEntities())
            {
                UserRegistrationDetails = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (UserRegistrationDetails == null)
                {
                    responseCode = -3;
                    return Results;
                }

                if (OnboardingItemType == "Number Selection" && Key != null)
                {
                    UserBookedNumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID && x.ReservationStatus == (int)ReservationType.initial);
                    if (UserBookedNumbers != null)
                    {
                        Results = CancelInitialReservation(UserBookedNumbers.BookedNumber, Email);
                        responseCode = 0;
                        return Results;
                    }
                    responseCode = 0;
                    return Results;

                }
                else if (OnboardingItemType == "Plan Selection" && Key != null)
                {
                    UserSelectedPlanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == UserRegistrationDetails.ID);
                    if (UserSelectedPlanDetails != null)
                    {

                        db.UserSelectedPlan.Remove(UserSelectedPlanDetails);
                        db.SaveChanges();
                        responseCode = 0;
                        return Results;

                    }
                    responseCode = 0;
                    return Results;
                }
                else if (OnboardingItemType == "Account Created" && Key != null)
                {

                    int regId = UserRegistrationDetails.ID;
                    Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);
                    CancelReservation(bookednumber.BookedNumber);
                    CommonSession.ClearSessionsDBExceptSessionID(UserRegistrationDetails.Email, string.Empty);
                    UserRegistrationDetails.IsActive = false;
                    UserRegistrationDetails.TerminationDate = DateTime.Now;
                    UserRegistrationDetails.AccountStatus = (int)AccountStatus.Terminated;
                    db.SaveChanges();


                    responseCode = 0;
                    return Results;

                }
                else if (OnboardingItemType == "Payment" && Key != null)
                {
                    responseCode = 0;
                    return Results;
                }
                else if (OnboardingItemType == "Delivery" && Key != null)
                {
                    DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient();

                    var responseresultobj = Client.BookingCancellation(Key, UserRegistrationDetails.ID, "");
                    if (string.IsNullOrEmpty(responseresultobj.code))
                    {
                        Response_Code = responseresultobj.code;
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "Code=" + responseresultobj.code + ",Message=" + responseresultobj.message /*+ ",Elapsed=" + sw_BookingCancellation.Elapsed.TotalMilliseconds, responseresultobj*/);
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "booing already canceled.", null);
                        Response_Code = "BK-0016";//booking canceled

                    }
                    responseCode = 0;
                    return Results;
                }
                else if (OnboardingItemType == "SIM Scan" && Key != null)
                {
                    SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == UserRegistrationDetails.ID && x.IsValid);
                    if (SimDetails != null)
                    {
                        SimDetails.IsValid = false;
                        db.SaveChanges();
                    }
                    responseCode = 0;
                    return Results;
                }
                else
                {
                    responseCode = -4;
                    return Results;
                }
            }
        }

        public void OnbordingRefund(string email)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);

                if (registration != null)
                {
                    int regId = registration.ID;
                    ServicePayment UserPayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == regId /*&& x.PaymentStatus == 4*/ && x.IsConfirmed == true);
                    Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);

                    CancelReservation(bookednumber.BookedNumber);
                    CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
                    registration.IsActive = false;
                    registration.TerminationDate = DateTime.Now;
                    registration.AccountStatus = (int)AccountStatus.Terminated;
                    if (UserPayment != null)
                    {
                        UserPayment.PaymentStatus = 7;
                        UserPayment.IsConfirmed = false;
                    }
                    db.SaveChanges();

                }
            }
        }

        public DevicePropertiesResponse GetDevicePropertyByEmail(string Email, out int responseCode)
        {
            DevicePropertiesResponse Results = new DevicePropertiesResponse();

            if (Email != null && Email != string.Empty)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserEmail = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive == true);
                    if (UserEmail != null)
                    {
                        List<string> _userDevice = db.UserDevices.Where(x => x.RegID == UserEmail.ID).Select(x => x.ID).ToList();
                        DataAccess.DeviceProperty UserDeviceProperty = db.DeviceProperty.Where(x => _userDevice.Contains(x.DeviceId)).FirstOrDefault();
                        List<DataAccess.DeviceProperty> UserDeviceProperties = db.DeviceProperty.Where(x => x.DeviceId == UserDeviceProperty.DeviceId).ToList();

                        Results.DeviceProperties = new List<DataContact.ExternalApis.DeviceProperty>();

                        foreach (var Property in UserDeviceProperties)
                        {
                            DataContact.ExternalApis.DeviceProperty _deviceProperty = new DataContact.ExternalApis.DeviceProperty();
                            _deviceProperty.Type = Property.Key;
                            _deviceProperty.Value = Property.Value;
                            Results.DeviceProperties.Add(_deviceProperty);
                        }
                        responseCode = 0;
                        return Results;
                    }
                    else
                    {
                        responseCode = -3;
                        return Results;
                    }
                }
            }
            else
            {
                responseCode = -3;
                return Results;
            }
        }

        public DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId, out int responseCode)
        {
            DevicePropertiesResponse Results = new DevicePropertiesResponse();


            using (WSCEntities db = new WSCEntities())
            {
                List<DataAccess.DeviceProperty> UserDeviceProperties = db.DeviceProperty.Where(x => x.DeviceId == deviceId).ToList();

                Results.DeviceProperties = new List<DataContact.ExternalApis.DeviceProperty>();
                if (UserDeviceProperties.Count != 0 && UserDeviceProperties != null)
                {
                    foreach (var Property in UserDeviceProperties)
                    {
                        DataContact.ExternalApis.DeviceProperty _deviceProperty = new DataContact.ExternalApis.DeviceProperty();
                        _deviceProperty.Type = Property.Key;
                        _deviceProperty.Value = Property.Value;
                        Results.DeviceProperties.Add(_deviceProperty);
                    }
                }
                responseCode = 0;
                return Results;
            }
        }

        public CustomerDetailsAllStatusResponse GetCustomerDetailsAllStatus(string Email, out int responseCode)
        {
            CustomerDetailsAllStatusResponse CustomerDetailsResponseobj = new CustomerDetailsAllStatusResponse();
            var paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserReg = db.Registration.OrderByDescending(x => x.DateTime).FirstOrDefault(x => x.Email == Email);
                Booked_Numbers userbookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email && x.ReservationStatus == 3);
                if (UserReg != null)
                {
                    Core.CRMIntegration.ReadCustomerResponse customerData;
                    CustomerDetailsResponseobj.FlowStatus = CommonUtilites.GetFlowStatus(UserReg.ID, out customerData);
                    if (UserReg.IDType == null)
                    {
                        CustomerDetailsResponseobj.IDType = 0;
                    }
                    else
                    {
                        CustomerDetailsResponseobj.IDType = UserReg.IDType;
                    }
                    if (UserReg.CustomerID == null)
                    {
                        CustomerDetailsResponseobj.CustomerID = "0";
                    }
                    else
                    {
                        CustomerDetailsResponseobj.CustomerID = UserReg.CustomerID;
                        if (UserReg.AccountNumber == null)
                        {
                            CustomerDetailsResponseobj.AccountID = userbookingNumber.CRMAccountID;
                        }
                        else
                        {
                            CustomerDetailsResponseobj.AccountID = UserReg.AccountNumber;
                        }
                    }
                    var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == UserReg.ID && x.IsActive && x.PaymentType == 1);
                    if (usercredit != null)
                    {
                        var cardInfo = paymentgateway.GetCreditCardInfo(usercredit.CreditID);
                        CustomerDetailsResponseobj.ExpiryDate = cardInfo.ExpiryDate;
                        CustomerDetailsResponseobj.CardNo = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4));
                        CustomerDetailsResponseobj.CardId = usercredit.CreditID;
                    }
                    if (!string.IsNullOrEmpty(UserReg?.ProductCode))
                    {
                        CustomerDetailsResponseobj.ProductCode = UserReg.ProductCode;
                    }
                    else
                    {
                        CustomerDetailsResponseobj.ProductCode = DefaultProduct;
                    }

                    responseCode = 0;
                    CustomerDetailsResponseobj.RegistrationDate = UserReg.DateTime;
                    CustomerDetailsResponseobj.DeviceId = UserReg.DeviceId;
                    CustomerDetailsResponseobj.IsAccountRecovery = UserReg.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation || UserReg.AccountStatus == (int)AccountStatus.AccountRecovery ? true : false;
                    CustomerDetailsResponseobj.ChannelId = GetCustomerChannel(Email);
                    CustomerDetailsResponseobj.CustomerHasSIM = IsCustomerHasSIM(UserReg);
                    CustomerDetailsResponseobj.IsActive = UserReg.IsActive;
                    CustomerDetailsResponseobj.TerminationDate = UserReg.TerminationDate.ToString();
                    CustomerDetailsResponseobj.Relatives = new List<Relative>();
                    int result = 0;
                    List<DataContact.ExternalApis.BookedNumber> numbersResponse = GetUserBookedNumbers(Email, out result);

                    foreach (DataContact.ExternalApis.BookedNumber number in numbersResponse)
                    {
                        if (number.IsPrimary == false)
                        {
                            Relative relatie = new Relative();
                            relatie.Email = number.Email;
                            // if (number.ProductCode == "2")
                            relatie.Type = RelativeType.SubAccount;
                            //else
                            //    relatie.Type = RelativeType.Regular;
                            relatie.Status = number.StatusID == ReservationType.Activated ? RelativeStatus.Active : (number.StatusID == ReservationType.commit || number.StatusID == ReservationType.initial ? RelativeStatus.Pending : RelativeStatus.Canceled);
                            CustomerDetailsResponseobj.Relatives.Add(relatie);
                        }
                    }
                    List<Access> Parents = new List<Access>();
                    Parents = UserReg.Booked_Numbers.Where(b => (b.ReservationStatus == (int)ReservationType.initial || b.ReservationStatus == (int)ReservationType.commit) && (b.BookingExpiryDate > DateTime.Now || b.BookingStatus == 1)).Select(b => b.Access.Where(x => x.AccessTypeID == 1).ToList()).FirstOrDefault();
                    if (Parents != null)
                    {
                        foreach (Access parent in Parents)
                        {
                            Relative relatie = new Relative();
                            relatie.Email = parent.Registration.Email;
                            relatie.Type = RelativeType.Parent;
                            relatie.Status = RelativeStatus.Active;
                            CustomerDetailsResponseobj.Relatives.Add(relatie);
                        }
                    }
                    return CustomerDetailsResponseobj;
                }
                else
                {
                    responseCode = -3;
                    return CustomerDetailsResponseobj;
                }
            }
        }

        public PaymentTransactionsLogs GetPaymentTransactions(string FromDate, string ToDate, string MSISDN, out int responseCode)
        {
            PaymentTransactionsLogs Response = new PaymentTransactionsLogs();
            WSCEntities oWSCEntities = new WSCEntities();
            Booked_Numbers oBooked_Numbers = oWSCEntities.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.BookingStatus == 1 && x.ReservationStatus == 3);
            if (oBooked_Numbers != null)
            {

                int nRegId = (int)oBooked_Numbers.RegId;
                var Query = (from ReqSession in oWSCEntities.WSCSessionData
                             join EmailSession in oWSCEntities.WSCSessionData
                             on ReqSession.SessionID equals EmailSession.SessionID
                             join WSC_Session in oWSCEntities.WSCSession
                             on ReqSession.SessionID equals WSC_Session.ID
                             where ReqSession.APIKey == "RegId" && ReqSession.APIValue == nRegId.ToString()
                    && EmailSession.APIKey == "Email" && !string.IsNullOrEmpty(EmailSession.APIValue)
                             select new
                             {
                                 SessionID = ReqSession.SessionID,
                                 creationDate = WSC_Session.CreationDate,
                                 WSCAPISessionID = WSC_Session.WSCAPISessionID
                             }).OrderByDescending(e => e.creationDate).FirstOrDefault();

                int nSessionID = Query.SessionID;
                List<WSCSessionData> lstWSCSessionData = oWSCEntities.WSCSessionData.Where(p => p.SessionID == nSessionID).ToList();
                string WSCAPISessionID = Query.WSCAPISessionID;
                IRestResponse response = null;
                RestClient client1 = new RestClient(ConfigurationManager.AppSettings["MicroPaymentHistory"]);
                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["PaymentHistoryAPIURL"], Method.GET);
                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                request.AddHeader("Sessionid", WSCAPISessionID); // unauth
                request.AddHeader("Loginid", ConfigurationManager.AppSettings["LoginId"]);
                request.AddHeader("Sectokn", ConfigurationManager.AppSettings["Sectokn"]);
                request.AddHeader("Userip", ConfigurationManager.AppSettings["UserIP"]);
                request.AddHeader("Channelid", lstWSCSessionData.FirstOrDefault(e => e.APIKey == "ChannelID").APIValue);
                request.AddHeader("Virgin-Device-Id", lstWSCSessionData.FirstOrDefault(e => e.APIKey == "DeviceID").APIValue); //invalid input value
                request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
                request.AddParameter("fromDate", FromDate, ParameterType.QueryString);
                request.AddParameter("toDate", ToDate, ParameterType.QueryString);
                response = client1.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    PaymentTransactionsLogs oPaymentTransactionsLogs = JsonConvert.DeserializeObject<PaymentTransactionsLogs>(response.Content);
                    Response.PaymentTransaction = new List<DataContact.ExternalApis.PaymentTransactions>();
                    foreach (var item in oPaymentTransactionsLogs.PaymentTransaction)
                    {
                        Response.PaymentTransaction.Add(item);
                    }
                    Response.SpendingAverage = oPaymentTransactionsLogs.SpendingAverage;
                    responseCode = 0;
                }
                else
                    responseCode = 1;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                responseCode = -3;
            }
            return Response;
        }


        #region Methods :: OffersDetails
        public GetOffersDetailsResponse GetOffersDetails()
        {
            GetOffersDetailsResponse oGetOffersDetailsResponse = new GetOffersDetailsResponse();
            using (WSCEntities db = new WSCEntities())
            {
                oGetOffersDetailsResponse.OffersDetails = new List<OffersDetails>();
                List<OffersDetail> lstOffersDetail = db.OffersDetail.ToList();
                OffersDetails oOffersDetails = null;
                foreach (OffersDetail item in lstOffersDetail)
                {
                    oOffersDetails = new OffersDetails();
                    oOffersDetails.ID = item.Id;
                    oOffersDetails.PromotionId = item.PromotionId;
                    oOffersDetails.PluginCode = item.PluginCode;
                    oOffersDetails.OfferType = item.OfferType;
                    oOffersDetails.NavigationKey = item.NavigationKey;
                    oOffersDetails.PreRequisite = item.PreRequisite;
                    oOffersDetails.GroupName = item.GroupName;
                    oOffersDetails.IsAdvertising = item.IsAdvertising;
                    oGetOffersDetailsResponse.OffersDetails.Add(oOffersDetails);
                }
                oGetOffersDetailsResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return oGetOffersDetailsResponse;
            }
        }

        public booleanResult AddOfferDetails(int promotionId, string pluginCode, string offerType, string groupName, string preRequisite, bool? isAdvertising, string navigationKey)
        {
            booleanResult Result = new booleanResult();

            if (promotionId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    OffersDetail oOffersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == promotionId);
                    if (oOffersDetail == null)
                    {
                        OffersDetail AddOffersDetail = new OffersDetail()
                        {
                            PromotionId = promotionId,
                            PluginCode = pluginCode,
                            GroupName = groupName,
                            OfferType = offerType,
                            PreRequisite = preRequisite,
                            IsAdvertising = isAdvertising,
                            NavigationKey = navigationKey,
                        };
                        db.OffersDetail.Add(AddOffersDetail);
                    }
                    else
                    {
                        oOffersDetail.PromotionId = promotionId != 0 ? promotionId : oOffersDetail.PromotionId;
                        oOffersDetail.PluginCode = /*!string.IsNullOrEmpty(pluginCode) ? pluginCode :*/ oOffersDetail.PluginCode;
                        oOffersDetail.GroupName = !string.IsNullOrEmpty(groupName) ? groupName : oOffersDetail.GroupName;
                        oOffersDetail.OfferType = !string.IsNullOrEmpty(offerType) ? offerType : oOffersDetail.OfferType;
                        oOffersDetail.PreRequisite = !string.IsNullOrEmpty(preRequisite) ? preRequisite : oOffersDetail.PreRequisite;
                        oOffersDetail.IsAdvertising = isAdvertising != null ? isAdvertising : oOffersDetail.IsAdvertising;
                        oOffersDetail.NavigationKey = !string.IsNullOrEmpty(navigationKey) ? navigationKey : oOffersDetail.NavigationKey;
                    }

                    db.SaveChanges();
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                return Result;
            }
        }

        public booleanResult DeleteOfferDetails(int PromotionId)
        {
            booleanResult Result = new booleanResult();
            if (PromotionId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    OffersDetail oOffersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == PromotionId);
                    if (oOffersDetail != null)
                    {
                        db.OffersDetail.Remove(oOffersDetail);
                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                return Result;
            }
        }
        #endregion


    }

}

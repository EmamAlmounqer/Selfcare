using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using System.Configuration;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.DealerAppOnboarding;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.NBO.ReserveNumbers;
using System.Net;
using System.IO;
using CallDeliveryAPIs;
using System.Data.SqlClient;
using System.Data;
using LP.WSC.Core;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System.ServiceModel.Web;
using RestSharp;
using LP.WSC.Core.POPlanServices;
using System.Web.Http;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.eNETIntegration;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace LP.WSC.Micro.DealerAppOnboarding
{

    public class DealerAppOnboarding
    {
        private string DefaultProduct = ConfigurationManager.AppSettings.Get("DefaultProduct") ?? "1";
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int _timeOfDeliveryInMinForCustomerHasSIM = Convert.ToInt32(ConfigurationManager.AppSettings.Get("TimeOfDeliveryInMinForCustomerHasSIM") ?? "240");
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["Response_Code"];
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private DateTime VantiyCheckDate = Convert.ToDateTime(System.Configuration.ConfigurationManager.AppSettings["VantiyCheckDate"]);
        private static bool EnableEnet = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableEnet"]);
        private decimal ESIMPrice = Convert.ToDecimal(ConfigurationManager.AppSettings.Get("ESIMPrice"));
        private decimal FamilyESIMPrice = Convert.ToDecimal(ConfigurationManager.AppSettings.Get("FamilyESIMPrice"));
        private string InitialReserveUsingdeviceIdPeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReserveUsingdeviceIdPeriod"];
        private string InitialReservePeriodBeforConfirmation = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriodBeforConfirmation"];
        private string CommitexpiryDateWithPromo = System.Configuration.ConfigurationManager.AppSettings["commitexpiryDateWithPromo"];
        private string InitialReserveAfterAccountCreation = System.Configuration.ConfigurationManager.AppSettings["InitialReserveAfterAccountCreation"];
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int NumberPlansCanBeSelectedFromUser = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberPlansCanBeSelectedFromUser"]);
        private Boolean ReplaceSubscriptionTypeIDsWith50 = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ReplaceSubscriptionTypeIDsWith50"]);
        private string IsProductB = System.Configuration.ConfigurationManager.AppSettings["IsProductB"];
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static bool IgnoreOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IgnoreOTP"]);
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private string APIKey = ConfigurationManager.AppSettings["APIKey"];
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');

        APIResponse APIResultResponse = null;

        public OnboardingDetailsResponse GetOnboardingDetails(string Email, out int responseCode)
        {
            OnboardingDetailsResponse OnboardingDetailsResponseobj = new OnboardingDetailsResponse();
            int responseCode1 = -1;
            int responseCode2 = -1;
            int responseCode3 = -1;
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email & x.IsActive);
                Booked_Numbers userbookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (UserReg != null)
                {
                    if (userbookingNumber != null)
                    {
                        OnboardingDetailsResponseobj.BookedNumber = GetUserBookedNumbersV2(Email, out responseCode1);
                        OnboardingDetailsResponseobj.CustomerDetails = GetCustomerDetails(Email, out responseCode2);
                        OnboardingDetailsResponseobj.SavedPlan = GetSavedPlan(userbookingNumber.BookedNumber, out responseCode3);

                        if (responseCode1 != 0 || responseCode2 != 0 || responseCode3 != 0)
                        {
                            responseCode = -3;
                            return OnboardingDetailsResponseobj;
                        }
                        else
                        {
                            responseCode = 0;
                            return OnboardingDetailsResponseobj;
                        }
                    }
                    else
                    {
                        responseCode = -2;
                        return OnboardingDetailsResponseobj;
                    }
                }
                else
                {
                    responseCode = -3;
                    return OnboardingDetailsResponseobj;
                }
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
                    List<DataContact.DealerAppOnboarding.BookedNumber> numbersResponse = GetUserBookedNumbers(Email, out result);

                    foreach (DataContact.DealerAppOnboarding.BookedNumber number in numbersResponse)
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


        public List<DataContact.DealerAppOnboarding.BookedNumber> GetUserBookedNumbers(string Email, out int result)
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
                    return new List<DataContact.DealerAppOnboarding.BookedNumber>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3)).ToList<Booked_Numbers>();
                accesses = context.Access/*.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog")*/.Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();

                POPlanServices clientPoplan = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                List<DataContact.DealerAppOnboarding.BookedNumber> response = new List<DataContact.DealerAppOnboarding.BookedNumber>();
                foreach (var number in numbers)
                {

                    int productId = int.Parse(number.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(number.ProductCode);
                    }

                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavedPlan(number.BookedNumber, out SavedPlanResponseCode);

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
                    DataContact.DealerAppOnboarding.BookedNumber bookedNumber = new DataContact.DealerAppOnboarding.BookedNumber()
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
                        IsDealerReg = number.IsDealerReg,
                        PromotedESIM = true



                    };
                    response.Add(bookedNumber);
                }

                foreach (var access in accesses)
                {

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavedPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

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
                    DataContact.DealerAppOnboarding.BookedNumber bookedNumber = new DataContact.DealerAppOnboarding.BookedNumber()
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
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        PromotedESIM = true
                    };
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }

        }


        ///// <summary>
        ///// to retrieve the customer platform (Android, iOS)
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        public string GetCustomerChannel(string email)
        {
            string ChannelId = null;
            using (var db = new WSCEntities())
            {
                //---------------Old Table----------------------
                // WSCAPISession session = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.APIKey == "Email" && p.APIValue == email);
                // ----------------------------------------------

                //if (session != null)
                //{
                //    WSCAPISession channel = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.WSCAPISessionID == session.WSCAPISessionID && p.APIKey == "ChannelID");
                //    if (channel != null && channel.APIValue != null)
                //    {
                //        ChannelId = channel.APIValue;
                //    }
                //}
                //----------------------------------------------
                //---------------New Table----------------------
                //WSCSession session = db.WSCSession.Include("WSCSessionData")./*OrderByDescending(p => p.ID).*/FirstOrDefault(p => (p.WSCSessionData.FirstOrDefault(c => c.APIKey == "Email") != null) && (p.WSCSessionData.FirstOrDefault(x => x.APIValue == email) != null));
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
                //------------------------------------------
                return ChannelId;
            }
        }


        public SavedPlanResponse GetSavedPlan(string MSISDN, out int responseCode)
        {
            List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
            SavedPlanResponse SavedPlanResponseObj = new SavedPlanResponse();
            //Booked_Numbers bookednumberwithpromo = null;
            Booked_Numbers promoCode = null;
            POPlanServices clinet = new POPlanServices();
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
                                SavedPlanResponseObj.ProductCode = bookednumbers?.Registration.ProductCode;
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



                            if (saveplan.PromotionIDs != null)
                            {
                                SavedPlanResponseObj.PromotionIDs = new List<PromotionIDs>();
                                saveplan.PromotionIDs.Trim();
                                List<string> promolist = saveplan.PromotionIDs.ToStringList();
                                foreach (string promo in promolist)
                                {
                                    PromotionIDs Promotion = new PromotionIDs();
                                    string[] strList = promo.Split('_');

                                    List<string> PromoDetailsList = new List<string>();
                                    for (int i = 0; i < strList.Length; i++)
                                    {
                                        PromoDetailsList.Add(strList[i].Trim());
                                    }
                                    PromotionRequest promoRequest = new PromotionRequest();
                                    Promotion.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    if (PromoDetailsList.Count > 1)
                                        Promotion.PluginCode = PromoDetailsList[1];

                                    SavedPlanResponseObj.PromotionIDs.Add(Promotion);
                                }
                            }

                            PromoForLater UserPromation = db.PromoForLater.FirstOrDefault(x => /*x.BookedNumberID == number.ID &&*/ x.RegID == bookednumbers.RegId && x.IsReserved == true);
                            if (UserPromation != null)
                            {

                                PromoCode promocode = db.PromoCode.FirstOrDefault(x => x.ID == UserPromation.PromoCodeID && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                                if (promocode != null/* && promocode.PluginCode != null*/)
                                {
                                    if (SavedPlanResponseObj.PromotionIDs != null && saveplan.PromotionIDs != null)
                                    {
                                        PromotionIDs Promotion = new PromotionIDs();
                                        Promotion.PluginCode = promocode.PluginCode;
                                        Promotion.PromotionId = promocode.PromoID;
                                        SavedPlanResponseObj.PromotionIDs.Add(Promotion);

                                    }
                                    else
                                    {
                                        SavedPlanResponseObj.PromotionIDs = new List<PromotionIDs>();
                                        PromotionIDs Promotion = new PromotionIDs();
                                        Promotion.PluginCode = promocode.PluginCode;
                                        Promotion.PromotionId = promocode.PromoID;
                                        SavedPlanResponseObj.PromotionIDs.Add(Promotion);
                                    }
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
                                        //if (!string.IsNullOrEmpty(bookednumbers?.Registration?.ProductCode))
                                        //{
                                        //    SavedPlanResponseObj.ProductCode = clinet.GetProductCodeByMSISDN(bookednumbers.RegId??0, bookednumbers.BookedNumber).ToString();
                                        //}
                                        //else
                                        //{
                                        //    SavedPlanResponseObj.ProductCode = clinet.GetProductCodeByMSISDN(bookednumbers.RegId ?? 0, bookednumbers.BookedNumber).ToString();
                                        //}
                                        SavedPlanResponseObj.ProductCode = clinet.GetProductCodeByMSISDN(bookednumbers.RegId ?? 0, bookednumbers.BookedNumber).ToString();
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

        private bool IsCustomerHasSIM(Registration user)
        {
            DataAccess.DeliveryRequest deliveryRequest = user.DeliveryRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.OperationType == (int)Core.Utilites.OperationType.CustomerHasSIM && p.RequestStatus == 3);
            if (deliveryRequest != null && deliveryRequest.RequestDateTime.AddMinutes(_timeOfDeliveryInMinForCustomerHasSIM) > DateTime.Now)
            {
                return true;
            }
            return false;
        }



        public RandomNumberResponse GetRandomNumber(string email, out int responseCode)
        {
            RandomNumberResponse RandomNumbersResponseobj = new RandomNumberResponse();
            string MSISDN = string.Empty;

            using (WSCEntities db = new WSCEntities())
            {
                var registrationTbl = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if (registrationTbl != null)
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registrationTbl.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (bookednumber == null)
                    {
                        var numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "ExternalApis_GetRandomNumber", null, email);
                        if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                        {
                            if (numberCollection.Numbers[0].Value != null)
                            {
                                MSISDN = numberCollection.Numbers[0].Value;
                                if (MSISDN.StartsWith("0")) MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
                                DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);

                                string bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                                Booked_Numbers RandomNumbers = new Booked_Numbers();
                                RandomNumbers.RegId = registrationTbl.ID;
                                RandomNumbers.BookedNumber = MSISDN;
                                RandomNumbers.ReservationTime = DateTime.Now;
                                RandomNumbers.ReservationStatus = (int)ReservationType.initial;
                                RandomNumbers.BookingStatus = 0;
                                RandomNumbers.NumberBookingCode = bookingCode;
                                RandomNumbers.BookingExpiryDate = InitialexpiryDate;
                                RandomNumbers.Email = email;
                                RandomNumbers.UserIP = "10.10.10.10";
                                RandomNumbers.VanityLevelId = (int)VanityLevelId.Free;
                                RandomNumbers.Language = "en";
                                db.Booked_Numbers.Add(RandomNumbers);
                                db.SaveChanges();
                                responseCode = 0;
                                RandomNumbersResponseobj.RandomNumber = MSISDN;
                                return RandomNumbersResponseobj;
                            }


                            else
                            {
                                responseCode = -1;
                                return RandomNumbersResponseobj;
                            }

                        }
                        else
                        {
                            responseCode = -1;
                            return RandomNumbersResponseobj;
                        }
                    }
                    else
                    {
                        if (bookednumber.BookingStatus != 1)
                        {
                            responseCode = 0;
                            RandomNumbersResponseobj.RandomNumber = bookednumber.BookedNumber;
                            return RandomNumbersResponseobj;
                        }
                        else
                        {
                            responseCode = -2;
                            return RandomNumbersResponseobj;
                        }
                    }
                }
                else
                {
                    responseCode = -1;
                    return RandomNumbersResponseobj;
                }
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


        public List<DataContact.DealerAppOnboarding.BookedNumberV2> GetUserBookedNumbersV2(string Email, out int result)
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
                    return new List<DataContact.DealerAppOnboarding.BookedNumberV2>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3)).ToList<Booked_Numbers>();
                accesses = context.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();
                IsUserHasActiveNumber = context.Booked_Numbers.Any(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                List<ESimDetails> _esimDetails = context.ESimDetails.Where(x => x.RegID == UserReg.ID).ToList<ESimDetails>();

                POPlanServices clientPoplan = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                List<DataContact.DealerAppOnboarding.BookedNumberV2> response = new List<DataContact.DealerAppOnboarding.BookedNumberV2>();
                foreach (var number in numbers)
                {
                    int eNETTransactionCode = 0;

                    if (EnableEnet)
                    {
                        if (number.IsMNP)
                        {
                            string MSISDN = number.BookedNumber.Replace(COUNTRY_CODE, "");
                            eNETTransactionResponse res = eNetWrapper.TransactionByMSISDN(new eNETTransactionByMSISDNRequest { MSISDN = MSISDN });
                            eNETTransactionCode = res.TransactionId;
                        }
                    }


                    int productId = int.Parse(number.ProductCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(number.ProductCode);
                    }

                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavedPlan(number.BookedNumber, out SavedPlanResponseCode);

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
                            bool savedPlan = context.UserSelectedPlan.Any(x => x.RegId == UserReg.ID && x.IsPlanPaid && x.PromotionId == -1);
                            if (savedPlan)
                            {
                                _simPrice = 0;
                            }
                            else
                            {
                                _simPrice = vanitydetails.PriceWithoutPlan;
                            }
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
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.VanityID.ToString() } };
                    }

                    //int eNETTransactionCode = 0;
                    //if (number.IsMNP)
                    //{
                    //    string MSISDN = number.BookedNumber.Replace(COUNTRY_CODE, "0");
                    //    eNETTransactionResponse res = eNetWrapper.TransactionByMSISDN(new eNETTransactionByMSISDNRequest { MSISDN = MSISDN });
                    //    eNETTransactionCode = res.TransactionId;
                    //}

                    DataContact.DealerAppOnboarding.BookedNumberV2 bookedNumber = new DataContact.DealerAppOnboarding.BookedNumberV2()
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
                        PromotedESIM = true,
                        eNETTransactionCode = eNETTransactionCode

                    };
                    if (bookedNumber.IsEsim)
                    {
                        bookedNumber.SimPrice = ESIMPrice;
                    }
                    response.Add(bookedNumber);
                }

                foreach (var access in accesses)
                {


                    int SavedPlanResponseCode = 0;
                    SavedPlanResponse SavedPlanResponse = GetSavedPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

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
                        _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.VanityID.ToString() } };
                    }
                    DataContact.DealerAppOnboarding.BookedNumberV2 bookedNumber = new DataContact.DealerAppOnboarding.BookedNumberV2()
                    {
                        MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
                        BookingCode = access.Booked_Numbers.NumberBookingCode,
                        ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = access.Booked_Numbers?.PromoCode?.Code,
                        VanityID = access.Booked_Numbers.VanityLevels.Id,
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
                        PromotedESIM = true
                    };
                    if (bookedNumber.IsEsim)
                    {
                        bookedNumber.SimPrice = FamilyESIMPrice;
                    }
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }
        }



        public bool NumberReservation(string Email, string MSISDN, string lang, out string _bookingCode, out string reservationDate, out int responseCode)
        {
            ReservationResponse CustomerDetailsResponseobj = new ReservationResponse();

            using (WSCEntities db = new WSCEntities())
            {
                reservationDate = string.Empty;
                _bookingCode = string.Empty;
                Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email & x.IsActive);
                Booked_Numbers userbookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email && x.ReservationStatus == 3);
                if (UserReg != null)
                {
                    string IsRandomOrResserveWitheNumber = "InitialReservation";

                    if (string.IsNullOrEmpty(MSISDN))
                    {
                        responseCode = 14;
                        return false;
                    }
                    //DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                    List<@params> param = new List<@params>();
                    string Url = string.Empty;
                    while (MSISDN.StartsWith("0"))
                    {
                        MSISDN = MSISDN.Remove(0, 1);
                    }
                    if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
                    {
                        lang = "en";
                    }

                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    //string MSISDN_returnFromNobill = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN.Remove(0, 3) : MSISDN;
                    //MSISDN_returnFromNobill = "0" + MSISDN_returnFromNobill;

                    Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    if (BookedNumber != null && (BookedNumber.ReservationStatus == (int)ReservationType.initial || BookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                    {
                        responseCode = 3;
                        return false;
                    }
                    else if (BookedNumber != null && BookedNumber.ReservationStatus == (int)ReservationType.commit)
                    {
                        responseCode = 2;
                        return false;
                    }

                    int RegId = UserReg.ID;
                    string DeviceID = null;
                    //if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                    //{
                    //    RegId = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                    //}

                    Registration registrationTbl = db.Registration/*.Include("Booked_Numbers")*/.FirstOrDefault(x => x.ID == RegId);
                    if (registrationTbl != null)
                    {
                        if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate > DateTime.Now) >= MaximumCountOfReservedNumbers)
                        {// MAXIMUM NUMBER OF  Reservation
                            responseCode = 6;
                            return false;
                        }
                        if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                        {// MAXIMUM NUMBER OF  Commit Reservation
                            responseCode = 9;
                            return false;
                        }


                        //Commented out by Adham --will be checked later with promotions release
                        //if (!ValidateVanityNumberWithPlans.ValidateNumberWithPaidPlan(RegId, MSISDN))
                        //{
                        //    responseCode = 11;
                        //    return false;
                        //}

                        responseCode = Reserve(MSISDN, registrationTbl, Email, lang, IsRandomOrResserveWitheNumber, db, true, out _bookingCode, out reservationDate);
                        return true;
                    }
                    else if (!string.IsNullOrEmpty(UserReg.DeviceId/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                    {
                        DeviceID = UserReg.DeviceId;
                        registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && string.IsNullOrEmpty(x.Email));
                        if (registrationTbl == null)
                        {
                            registrationTbl = new Registration
                            {
                                DeviceId = DeviceID,
                                Email = "",
                                IsActive = true,
                            };
                            db.Registration.Add(registrationTbl);
                            db.SaveChanges();
                        }
                        if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                        {
                            responseCode = 9;
                            return false;
                        }

                        responseCode = Reserve(MSISDN, registrationTbl, Email, lang, IsRandomOrResserveWitheNumber, db, false, out _bookingCode, out reservationDate);
                        HttpClientContext.Add("BookingCode", _bookingCode);

                        return true;
                    }
                    else
                    {
                        responseCode = 10;
                        return false;
                    }
                }
                else
                {
                    responseCode = -3;
                    return false;
                }
            }
        }




        private int Reserve(string MSISDN, Registration registration, string Email, string lang, string IsRandomOrResserveWitheNumber, WSCEntities db, bool isUserHaveEmail, out string _bookingCode, out string ReservationDate, bool IsRandomNumber = false)
        {

            int responseCode = -1;
            _bookingCode = string.Empty;
            ReservationDate = string.Empty;
            DateTime InitialexpiryDate;
            if (registration.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now))
            {
                return responseCode = 6;
            }

            string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
            NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(MSISDN);
            if (IsRandomNumber)
            {
                responseCode = 0;
            }
            else
            {
                if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                {
                    responseCode = NumberBookingAPIs.ReserveVanityNumber(MSISDN, numberResponse.Number.Category);
                    if (responseCode != 0)
                    {
                        return responseCode = 2;
                    }
                }
                else
                {
                    return responseCode = 2;
                }
            }

            if (!isUserHaveEmail)
            {

                InitialexpiryDate = Intervalfun(InitialReserveUsingdeviceIdPeriod);
                HttpClientContext.Add("InitialReservePeriod", InitialReserveUsingdeviceIdPeriod);
                var IMSE_Details = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);
                if (IMSE_Details != null)
                {
                    HttpClientContext.Add("ResponseCode", "QuickActivation");
                }
                else
                {
                    HttpClientContext.Add("ResponseCode", "9");
                }

            }
            else
            {
                if (IsRandomOrResserveWitheNumber == "ReservRandomNumber") { InitialexpiryDate = Intervalfun(InitialReservePeriodBeforConfirmation); }
                else
                {
                    if (registration.Email != null/* && registration.Password != null*/) InitialexpiryDate = Intervalfun(InitialReserveAfterAccountCreation);

                    else InitialexpiryDate = Intervalfun(InitialReservePeriod);
                }
                HttpClientContext.Add("InitialReservePeriod", InitialReservePeriod);
                HttpClientContext.Add("BookedNumberExpiresWithin", System.Configuration.ConfigurationManager.AppSettings["BookedNumberExpiresWithin"] ?? string.Empty);
                var IMSE_Details = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);
                if (IMSE_Details != null)
                {
                    HttpClientContext.Add("ResponseCode", "QuickActivation");
                }
            }
            POPlanServices client = new POPlanServices();
            List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
            productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { });
            //vanity change 
            VanityLevels vanityDetails = db.VanityLevels.FirstOrDefault(x => x.VanityID == numberResponse.Number.Category && (x.Version == VanityVersion || x.Version == null));
            //------------------------------
            HttpClientContext.Add("BookedNumber", MSISDN);
            HttpClientContext.Add("uniqueDeviceId", registration?.DeviceId);
            Booked_Numbers booked_numbers = new Booked_Numbers();
            booked_numbers.RegId = registration.ID;
            booked_numbers.BookedNumber = MSISDN;
            booked_numbers.ReservationTime = DateTime.Now;
            booked_numbers.ReservationStatus = (int)ReservationType.initial;
            booked_numbers.BookingStatus = 0;
            booked_numbers.NumberBookingCode = bookingCode;
            booked_numbers.BookingExpiryDate = InitialexpiryDate;
            booked_numbers.Email = Email;
            booked_numbers.UserIP = (string)HttpClientContext.Get("UserIP");/*HttpContext.Current.Items["UserIP"].ToString();*/
            booked_numbers.VanityLevelId = vanityDetails.Id;  // change to save the vanitylevel Table Id insted of the vanity level ID 
            booked_numbers.Language = lang;
            booked_numbers.IsPrimary = true;
            booked_numbers.ProductCode = productList.FirstOrDefault().ProductCode.ToString();//"1";

            db.Booked_Numbers.Add(booked_numbers);
            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == registration.ID);
            if (UserRegistration.ProductCode == null) UserRegistration.ProductCode = "1";

            db.SaveChanges();
            //if ((numberResponse.Number.Category == (int)VanityLevelId.Gold || numberResponse.Number.Category == (int)VanityLevelId.Silver))
            //{
            //  ValidateVanityNumberWithPlans.POSavePlanForTheVanityNumber(registration.ProductCode, MSISDN, registration.ID, db, registration.DeviceId, true, CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category));
            //}
            var SavedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registration.ID);

            if (SavedPlan != null)
            {

                SavedPlan.BookedNumberId = booked_numbers.ID;
                if (SavedPlan.IsPlanPaid)
                {
                    DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
                    booked_numbers.BookingExpiryDate = commitexpiryDateWithPromo;

                }
                db.SaveChanges();

            }

            var SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);

            if (SimDetails != null)
            {

                SimDetails.BookedNumberID = booked_numbers.ID;
                db.SaveChanges();

            }
            List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == registration.ID).ToList();
            if (Customeroffer != null && Customeroffer.Count > 0)
            {
                Customeroffer.ForEach(x => x.BookedNumberId = booked_numbers.ID);
                db.SaveChanges();
            }

            _bookingCode = booked_numbers.NumberBookingCode;
            ReservationDate = booked_numbers.ReservationTime.ToWSCFormat();


            try
            {
                using (PromotionService.PromotionServiceClient promotionService = new PromotionService.PromotionServiceClient())
                {
                    int productCode = productList.FirstOrDefault().ProductCode;
                    PromotionService.PromotionDetails promotionDetails = promotionService.GetPromotionDetailsWithFilters(productCode, 7, new Dictionary<string, string> { { "VanityLevelID", vanityDetails.Id.ToString() } });
                    if (promotionDetails.PromotionBenefit.RenewablePackage != null)
                    {
                        string servicesIDs = string.Join(",", promotionDetails.PromotionBenefit.RenewablePackage.ServiceIDs);

                        db.UserSelectedPlan.Add(new UserSelectedPlan()
                        {
                            RegId = registration.ID,
                            MSISDN = MSISDN,
                            BookedNumberId = booked_numbers.ID,
                            CreationDate = DateTime.Now,
                            SubscriptionTypeIDs = servicesIDs,
                            ProductCode = productCode.ToString(),
                            PromotionId = vanityDetails.PromotionID
                        });


                        Booked_Numbers booked_number = db.Booked_Numbers.FirstOrDefault(x => x.ID == booked_numbers.ID && x.RegId == registration.ID);
                        if (booked_number != null)
                        {
                            booked_number.ProductCode = productCode.ToString();
                        }

                        Registration reg = db.Registration.FirstOrDefault(x => x.ID == registration.ID);
                        if (reg != null)
                        {
                            registration.ProductCode = productCode.ToString();
                        }


                        db.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }

            return 0;
        }



        public VanityDetailsResponse VanityDetails(string email, out int responseCode)
        {
            VanityDetailsResponse VanityDetailsResponseobj = new VanityDetailsResponse();

            using (WSCEntities db = new WSCEntities())
            {
                //var registrationTbl = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                //if (registrationTbl != null)
                //{
                List<VanityDetailsData> vanityList = new List<VanityDetailsData>();
                List<VanityLevels> levels = new List<VanityLevels>();

                levels = db.VanityLevels.Include("VanityLevelPromotions").Where(z => z.Version == VanityVersion || z.Version == null).OrderBy(p => p.Ordinal).ToList();
                foreach (VanityLevels level in levels)
                {
                    VanityDetailsData vanity = new VanityDetailsData();

                    vanity.Commitment = level.CommitmentPeriod;
                    vanity.Price = level.Price;
                    vanity.Name = level.VanitLevel;
                    vanity.VanityID = level.VanityID;
                    vanity.Vanity_Name = level.Description;

                    if (level.PromotionID != 0)
                    {
                        using (POPlanServices planServices = new POPlanServices())
                        {

                            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                            {
                                PromotionService.PromotionDetails promotionDetails = client.GetPromotionDetailsWithFilters(1, level.PromotionID, new Dictionary<string, string> { { "VanityLevelID", level.Id.ToString() } });

                                if (promotionDetails != null)
                                {
                                    vanity.Commitment = promotionDetails.PromotionBenefit.RenewablePackage.TotalRenewals.ToString();


                                    ResultCode code = new ResultCode();
                                    List<LP.WSC.Core.POPlanServices.Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, ServiceIds = new List<int>(promotionDetails.PromotionBenefit.RenewablePackage.ServiceIDs) }, out code);
                                    if (services != null && services.Count > 0)
                                    {
                                        string validty = promotionDetails.PromotionBenefit.RenewablePackage.TotalRenewals.ToString() + " " + (services[0].DurationInDays == 30 ? "Month" : "Day");
                                        foreach (LP.WSC.Core.POPlanServices.Service service in services)
                                        {
                                            VanityPlansDetails promotion = new VanityPlansDetails();
                                            string unit = "";
                                            int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                            promotion.ID = service.Id;
                                            promotion.Price = level.Price;
                                            promotion.SubscriptionID = service.Id;
                                            promotion.Validity = validty;
                                            promotion.IsChangeBase = false;
                                            promotion.Name = service.Name;
                                            promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                            promotion.Unit = unit;
                                            promotion.Value = value;
                                            promotion.ChargingType = service.ChargingType.ToString();

                                            vanity.Plans.Add(promotion);
                                        }
                                    }
                                }
                            }
                        }

                        vanityList.Add(vanity);
                    }
                    else
                    {
                        vanityList.Add(vanity);
                    }
                }


                foreach (var vanity in vanityList)
                {
                    VanityDetailsResponseobj.VanityDetailsDataContracts.Add(new VanityDetailsData
                    {
                        Name = vanity.Name,
                        Price = vanity.Price,
                        Commitment = vanity.Commitment,
                        VanityID = vanity.VanityID,
                        Plans = vanity.Plans,
                        Vanity_Name = vanity.Vanity_Name
                    });
                }

                responseCode = 0;
                return VanityDetailsResponseobj;
                //}
                //else
                //{
                //    responseCode = -1;
                //    return VanityDetailsResponseobj;
                //}
            }
        }

        private int ConverterByUnit(LP.WSC.Core.POPlanServices.eMeasurementUnit unit, double size, out string Unit)
        {
            int data = 0;
            Unit = "";
            if (unit == LP.WSC.Core.POPlanServices.eMeasurementUnit.MilliSeconds)
            {
                data = Convert.ToInt32(TimeSpan.FromMilliseconds(size).TotalMinutes);
                Unit = "MINUTE";
                return data;
            }
            else if (unit == LP.WSC.Core.POPlanServices.eMeasurementUnit.SMSs)
            {
                data = 0;
                Unit = "SMS";
                return data;

            }
            else if (unit == LP.WSC.Core.POPlanServices.eMeasurementUnit.BYTES)
            {
                //if (size >= 1073741824.0)
                //{
                data = Convert.ToInt32(size / 1073741824.0);
                Unit = "GB";
                //}
                //else if (size >= 1048576.0)
                //{
                //    data = String.Format("{0:0000}", size / 1048576.0) + " MB";
                //}
                //else if (size >= 1024.0)
                //{
                //    data = String.Format("{0:##.##}", size / 1024.0) + " KB";
                //}
                //else if (size > 0 && size < 1024.0)
                //{
                //    data = size.ToString() + " BYTES";
                //}

            }
            return data;
        }


        public booleanResult CommitReservation(string Email, string MSISDN, out int responseCode)
        {
            booleanResult CommitReservationResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var registrationTbl = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (registrationTbl != null)
                {
                    Booked_Numbers number = db.Booked_Numbers.Where(x => x.BookedNumber == MSISDN && x.RegId == registrationTbl.ID && x.ReservationStatus == 1).OrderByDescending(x => x.ReservationTime).FirstOrDefault();

                    if (number != null)
                    {
                        string bookingCode = number.NumberBookingCode;

                        commitReservation(bookingCode, registrationTbl.ID, Email, out responseCode);

                        return CommitReservationResponseobj;
                    }
                    else
                    {
                        responseCode = -2;
                        return CommitReservationResponseobj;
                    }

                }
                else
                {
                    responseCode = -1;
                    return CommitReservationResponseobj;
                }
            }
        }

        public booleanResult commitReservation(string bookingCode, int regId, string Email, out int responseCode)
        {
            int cancelResID = (int)ReservationType.cancel;
            int autCancelResID = (int)ReservationType.autoCancel;
            int refunded = (int)ReservationType.Return;
            int Termination = (int)ReservationType.Termination;
            int MNPRejected = (int)ReservationType.MNPRejected;

            #region ----------- members ----------
            booleanResult commitResult = new booleanResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            CommonUtilites commonUtilites = new CommonUtilites();
            Booked_Numbers booked_numbers = null;
            string MSISDN = "";
            responseCode = 1;
            string templet = string.Empty;
            #endregion



            using (WSCEntities db = new WSCEntities())
            {

                //string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                var bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.ReservationStatus == (int)ReservationType.initial);
                // var bookednumbersisactive = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);
                //UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                if (bookingNumber == null)
                {
                    responseCode = 2;
                    return commitResult;
                }
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == bookingNumber.ID && x.AccessTypeID == 1);
                if (access != null || bookingNumber.RegId == regId)
                {
                    int regid = (Int32)bookingNumber.RegId;
                    var Commitnumber = registrationTbl?.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.PromotionID != null);
                    //if (Commitnumber != null && Commitnumber?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.RefererCode)
                    //{
                    //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(Commitnumber?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                    //}
                    //else if (Commitnumber != null && Commitnumber?.PromoCode?.PromoDiscount.DiscountTypeID == (int)DataContract.NBO.CommitReservation.PromoDiscountType.Recurring)
                    //{
                    //    HttpClientContext.Add("DATABONUS", GetPlanById(Convert.ToInt32(Commitnumber?.PromoCode?.PromoDiscount.PlanID)).InitialValue.ToString());
                    //}
                    //if (bookednumbersisactive != null)
                    //{
                    //    //HttpClientContext.Add("BookedNumber", bookednumbersisactive.BookedNumber);
                    //    //if (registrationTbl.ChannelID.ToUpper() == "DST")
                    //    //{
                    //    //    if (bookednumbersisactive.PromotionID != null)
                    //    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true, regId);
                    //    //    else
                    //    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true, regId);
                    //    //}
                    //    //else
                    //    //{
                    //    //    if (bookednumbersisactive.PromotionID != null)
                    //    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                    //    //    else
                    //    //        GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                    //    //}
                    //    //responseCode = 13;
                    //    return commitResult;
                    //}

                    #region ************************ fix change number error ************************

                    if (registrationTbl.ChannelID.ToUpper() == "DST" && registrationTbl.Booked_Numbers.Any(p => p.NumberBookingCode == bookingCode && p.ReservationStatus == (int)ReservationType.Termination) && registrationTbl.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1))
                    {
                        responseCode = 0;
                        HttpClientContext.Add("ResponseCode", "-1");
                        return commitResult;
                    }

                    #endregion ************************ fix change number error ************************

                    booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regid && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination && n.ReservationStatus != MNPRejected) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                    if (booked_numbers != null)
                    {
                        //bool isSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                        //if (registrationTbl.Password == null /*&& !isSocialLogin*/)
                        //{
                        //    responseCode = 14;//NOT VERFIED USER
                        //    return commitResult;
                        //}
                        if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                        {

                            responseCode = 7;
                            return commitResult;
                        }
                        #region ---------- select email template ----------

                        //string searchSmSkey = "BOOKING_MESSAGE";
                        //string period = "";
                        //searchSmSkey = "BOOKING_MESSAGE";
                        //templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                        //period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();
                        //templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode, period);

                        #endregion

                        #region ---------------- members ------------------
                        const int resType = (int)ReservationType.initial;
                        const int commitResType = (int)ReservationType.commit;
                        bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                        #endregion

                        if (booked_numbers != null && !paymentProcessed)
                        {
                            #region ----------------- if reservation status is initial ------------------
                            if (booked_numbers.ReservationStatus == resType)
                            {
                                #region ----------------- if number is free committed directly --------------------
                                Commit(booked_numbers, regId, db, out MSISDN);
                                //if (booked_numbers.PromotionID != null)
                                //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                                //else
                                //    GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                                responseCode = 0;
                                #endregion
                            }
                            #endregion

                            //#region ------------------ if reservation status is committed --------------
                            //else if (booked_numbers.ReservationStatus == commitResType)
                            //{
                            //    if (booked_numbers.BookingStatus == 1)
                            //    {
                            //        HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                            //        if (registrationTbl.ChannelID.ToUpper() == "DST")
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true, regId);
                            //        else
                            //        {
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                            //        }
                            //        responseCode = 13;
                            //    }
                            //    else
                            //    {
                            //        if (registrationTbl.ChannelID.ToUpper() == "DST")
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, true, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, true, regId);
                            //        else
                            //        {
                            //            if (booked_numbers.PromotionID != null)
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), true, false, regId);
                            //            else
                            //                GetNotificationResponse(userSelectedPlan?.SubscriptionTypeIDs?.ToIntegerList(), false, false, regId);
                            //        }
                            //        responseCode = 13;
                            //    }
                            //}
                            //#endregion
                            #region ---------- if reservation status is not committed or initial --------
                            else
                            {
                                responseCode = 2;
                            }
                            #endregion
                        }
                        else if (paymentProcessed)
                        {
                            responseCode = 8;
                        }
                    }

                    else
                    {
                        responseCode = 2;
                        return commitResult;
                    }
                }
                else
                {
                    responseCode = 2;
                    return commitResult;
                }
                return commitResult;
            }
        }



        private void Commit(Booked_Numbers booked_numbers, int RegId, WSCEntities db, out string MSISDN)
        {
            List<LP.WSC.Core.POPlanServices.Service> AvailableService = null;
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            booked_numbers.ReservationStatus = (int)ReservationType.commit;
            booked_numbers.BookingExpiryDate = commitexpiryDate;
            string Language = HttpClientContext.Get("Lang");
            string data = null;
            string voice_LCL = null;
            string voice_INT = null;
            string data_SOCIAL = null;
            decimal totalamount = 0;
            decimal DevicePrice;
            string price = "0";
            string Premium_MSISDN = null;
            string Allowance = "0";
            if (booked_numbers.VanityLevelId != 0)
            {
                Premium_MSISDN = booked_numbers.BookedNumber;
            }

            if (Premium_MSISDN != null)
            {
                price = vanitylevels.Price.ToString();
                //price = db.VanityLevels.FirstOrDefault(x => x.VanityID == booked_numbers.VanityLevelId).Price.ToString();
            }
            string notificationResponse = "8";
            //we call the  ExternalProductAPIs to get the prodact category and the device price for the iot Account
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductCode.ToString() == booked_numbers.ProductCode);
                if (product != null && product.ProductAttributes != null)
                {
                    if (product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory") != null)
                        notificationResponse = product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory").Value;
                    if (notificationResponse == "Family") HttpClientContext.Add("ResponseCode", "Family_Father");
                    else HttpClientContext.Add("ResponseCode", notificationResponse);

                }
                DevicePrice = product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0;
            }
            CustomerSubscriptionInfo customerSubscriptionInfo = new CustomerSubscriptionInfo();
            //we call the PlanServiceClient Api to get the plan by the MSISDN and the product code


            var plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).ToList();

            if (!(notificationResponse == "Digital"))
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    AvailableService = client.GetServices(new ServiceRequest { MSISDN = booked_numbers.BookedNumber, ProductCode = int.Parse(booked_numbers.ProductCode), IncludeDisabledServices = true });
                }
                foreach (var subscription in AvailableService)
                {

                    if (subscription.ServiceType.ToString() == "DATA")
                    {
                        data = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_INT")
                    {
                        voice_INT = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                    {
                        voice_LCL = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                    {
                        data_SOCIAL = subscription.Name;
                    }


                    totalamount = +subscription.CostVATExc;

                }

                if (DevicePrice != 0)
                {
                    totalamount = DevicePrice;
                }
            }

            if (notificationResponse == "Digital")
            {
                if (!db.Booked_Numbers.Any(x => x.RegId == booked_numbers.RegId && x.BookingStatus == 1))
                {
                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });

                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Father");
                }
                else
                {

                    var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                    if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                    {
                        int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                        Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                    }

                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });



                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Child");
                    HttpClientContext.Add("uniqueDeviceId", booked_numbers.BookedNumber);

                    //NotificationEngine notification = new NotificationEngine();
                    //notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                }
            }
            else
            {

                var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                {
                    int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                    Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                }

                List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });


                HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                HttpClientContext.Add("plans", param);
                if (RegId != booked_numbers.RegId)
                {
                    List<EventParam> paramFamily = new List<EventParam>();
                    paramFamily.Add(new EventParam { Name = "RT7_Data", Value = data });
                    paramFamily.Add(new EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    paramFamily.Add(new EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    paramFamily.Add(new EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    paramFamily.Add(new EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    paramFamily.Add(new EventParam { Name = "Allowance", Value = Allowance });
                    paramFamily.Add(new EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    paramFamily.Add(new EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    paramFamily.Add(new EventParam { Name = "lang", Value = Language });


                    NotificationEngine notification = new NotificationEngine();
                    notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                };

            }

            //IF The Number Had PromoId The Expirey Date Extend To 30 Dayes
            //UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == booked_numbers.RegId && x.BookedNumberId== booked_numbers.ID);
            //if (userSelectedPlan != null && userSelectedPlan.IsPlanPaid)
            //{
            //    DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
            //    booked_numbers.BookingExpiryDate = commitexpiryDateWithPromo;
            //}


            LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
            Task.Run(() =>
            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = booked_numbers.Registration.CustomerID, description = "Number Commited: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
            MSISDN = booked_numbers.BookedNumber;
            db.SaveChanges();
        }


        public booleanResult CancelReservation(string Email, string MSISDN, out int responseCodeOut)
        {
            booleanResult CancelReservationResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

                if (user != null)
                {
                    int regId = user.ID;

                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = COUNTRY_CODE + MSISDN;
                    }
                    if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == MSISDN && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                    {
                        responseCodeOut = 2;
                        return CancelReservationResponseobj;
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
                    //bool isNumberReserved = false;
                    foreach (var number in bookedNumber)
                    {
                        Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                        //Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                        if ((number.ReservationStatus == (int)ReservationType.initial ||
                            number.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                            && (registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase)
                            /*|| registration.DeviceId == DeviceID*/ || number.RegId == regId))
                        {
                            if (number.DeliveryRequestId != null)
                            {
                                DataAccess.DeliveryRequest DeliveryDetails = db.DeliveryRequest.FirstOrDefault(x => x.ID == number.DeliveryRequestId);
                                if (DeliveryDetails != null && (DeliveryDetails.RequestStatus != (int)LP.WSC.Micro.DataContact.DealerAppOnboarding.DeliveryRequestStatus.Canceled || DeliveryDetails.RequestStatus != (int)LP.WSC.Micro.DataContact.DealerAppOnboarding.DeliveryRequestStatus.AutoCanceled))
                                {
                                    responseCodeOut = 4;
                                    return CancelReservationResponseobj;
                                }
                            }
                            if (!number.IsMNP)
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
                                        //isNumberReserved = true;
                                        number.ReservationStatus = (int)ReservationType.cancel;
                                        number.CancelReservationTime = DateTime.Now;



                                        ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
                                        //if (MNPNumber != null)
                                        //{
                                        //    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                        //    MNPNumber.CancelReservationTime = DateTime.Now;
                                        //}
                                        //UpdatePromoCode(number.PromotionID ?? 0);
                                        db.SaveChanges();

                                        string CRMNUmberCancellation = ConfigurationManager.AppSettings["CRMNUmberCancellation"];
                                        if (user.CustomerID != null)
                                            CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMNUmberCancellation, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + number.BookedNumber + " IsMNP: " + number.IsMNP });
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
                            else
                            {
                                number.ReservationStatus = (int)ReservationType.cancel;
                                number.MNPStatusID = 4;
                                number.CancelReservationTime = DateTime.Now;
                                db.SaveChanges();

                                string CRMNUmberCancellation = ConfigurationManager.AppSettings["CRMNUmberCancellation"];
                                if (user.CustomerID != null)
                                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMNUmberCancellation, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + number.BookedNumber + " IsMNP: " + number.IsMNP });
                            }
                        }
                    }




                    responseCodeOut = 0;
                    return CancelReservationResponseobj;


                }
                else
                {
                    responseCodeOut = -1;
                    return CancelReservationResponseobj;
                }
            }
        }

        public bool UpdatePromoCode(int promoCodeId)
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


        public booleanResult SaveSelectedPlan(int RegID, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode, string deviceId, out int responseCode)
        {
            bool DiscountFlag = false;
            booleanResult saveSelectedPlanResponse = new booleanResult();

            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool vanityCheckResult = false;
            bool promoWithSocialCheckResult = false;

            //vanityCheckResult = ValidateTheSelectedPlanWithTheNumberVanity(selectedSubscriptionTypeIDs, RegID);
            //if (vanityCheckResult != true)
            //{
            //    responseCode = 7;
            //    return saveSelectedPlanResponse;
            //}
            //promoWithSocialCheckResult = ValidateTheSelectedSocialPlanWithPromo(selectedSubscriptionTypeIDs, RegID);
            //if (promoWithSocialCheckResult != true)
            //{
            //    responseCode = 8;
            //    return saveSelectedPlanResponse;
            //}
            if (RegID != 0)
            {
                if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                {
                    responseCode = 1;
                    return saveSelectedPlanResponse;
                }

                if (selectedSubscriptionTypeIDs.Split(',').Count() != NumberPlansCanBeSelectedFromUser)
                {
                    responseCode = 5;
                    LP.WSC.Core.Logs.Logs.Error(null, string.Format("Invalid Number Of selectedSubscriptionTypeIDs regId={0},Plans={1},deviceId={2}", RegID.ToString(), selectedSubscriptionTypeIDs, deviceId));
                    return saveSelectedPlanResponse;
                }

                if (ReplaceSubscriptionTypeIDsWith50)
                {
                    if (selectedSubscriptionTypeIDs != null)
                    {
                        if (selectedSubscriptionTypeIDs == "0,10" || selectedSubscriptionTypeIDs == "10,0")
                        {
                            selectedSubscriptionTypeIDs = "50,10";
                        }
                    }
                }
                using (WSCEntities db = new WSCEntities())
                {
                    int bookedNumberId;
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.ReservationStatus == 1);
                    if (bookednumber == null)
                    {
                        bookedNumberId = 0;
                    }
                    else
                    {
                        bookedNumberId = bookednumber.ID;
                    }
                    string StrRegID = RegID.ToString();
                    if (RegID != 0)
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == StrRegID);
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.RegId == StrRegID).ToList());
                        }
                    }
                    else
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == "0");
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.DeviceId == deviceId).ToList());
                        }
                    }
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        DiscountFlag = true;
                    }
                    if (RegID != 0)
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == RegID);
                        if (userOldPlan != null)
                        {
                            if (userOldPlan.ServicePaymentId == null)
                            {
                                userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                userOldPlan.IsDiscounted = DiscountFlag;
                                userOldPlan.CreationDate = DateTime.Now;
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    userOldPlan.DeviceId = deviceId;
                                }
                                userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                                userOldPlan.PromotionIDs = PromotionCodes;
                                userOldPlan.ProductCode = productCode;
                            }
                            else
                            {
                                responseCode = 6;
                                return saveSelectedPlanResponse;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                UserSelectedPlan userOldPlanBydeviceId = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == 0);
                                if (userOldPlanBydeviceId != null)
                                {
                                    userOldPlanBydeviceId.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                    userOldPlanBydeviceId.IsDiscounted = DiscountFlag;
                                    userOldPlanBydeviceId.CreationDate = DateTime.Now;
                                    userOldPlanBydeviceId.RegId = RegID;
                                    userOldPlanBydeviceId.IsProductB = Convert.ToBoolean(IsProductB);
                                    userOldPlan.PromotionIDs = PromotionCodes;
                                    userOldPlan.ProductCode = productCode;
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = DiscountFlag,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        RegId = RegID,
                                        IsProductB = Convert.ToBoolean(IsProductB),
                                        BookedNumberId = bookedNumberId,

                                    };
                                    if (!string.IsNullOrEmpty(deviceId))
                                    {
                                        UserSelectedPlanobj.DeviceId = deviceId;
                                    }
                                    UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                    UserSelectedPlanobj.ProductCode = productCode;
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                }

                            }
                            else
                            {
                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = RegID,
                                    IsProductB = Convert.ToBoolean(IsProductB),
                                    BookedNumberId = bookednumber.ID,
                                };
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    UserSelectedPlanobj.DeviceId = deviceId;
                                }
                                UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                UserSelectedPlanobj.ProductCode = productCode;
                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                            }
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else if (!string.IsNullOrEmpty(deviceId))
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == -1);
                        if (userOldPlan != null)
                        {
                            userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                            userOldPlan.IsDiscounted = DiscountFlag;
                            userOldPlan.CreationDate = DateTime.Now;
                            userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                            userOldPlan.PromotionIDs = PromotionCodes;
                            userOldPlan.ProductCode = productCode;
                        }
                        else
                        {
                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                            {
                                CreationDate = DateTime.Now,
                                IsDiscounted = DiscountFlag,
                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                RegId = -1,
                                DeviceId = deviceId,
                                IsProductB = Convert.ToBoolean(IsProductB),
                                BookedNumberId = bookednumber.ID,
                                ProductCode = productCode


                            };
                            UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else
                    {
                        responseCode = 3;
                        return saveSelectedPlanResponse;
                    }
                    //if (responseCode == 0)
                    //{
                    //    string BookedNumber = string.Empty;
                    //    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    //    if (number != null)
                    //    {
                    //        BookedNumber = number.BookedNumber;
                    //        HttpClientContext.Add("BookedNumber", BookedNumber);
                    //        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                    //        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = number.Registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                    //    }
                    //}


                    if (bookedNumberId != 0)
                    {
                        var booked_number = db.Booked_Numbers.FirstOrDefault(x => x.ID == bookedNumberId && x.RegId == RegID);
                        if (booked_number != null)
                        {
                            booked_number.ProductCode = productCode;
                            db.SaveChanges();
                        }
                    }

                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
                    if (registration != null)
                    {
                        registration.ProductCode = productCode;
                        db.SaveChanges();
                    }


                    if (!string.IsNullOrEmpty(deviceId))
                        HttpClientContext.Add("uniqueDeviceId", deviceId);
                    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                        param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
                    return saveSelectedPlanResponse;
                }
            }
            else
            {
                responseCode = 9;
                return saveSelectedPlanResponse;
            }
        }

        public booleanResult MNPSubmitFormAndVerify(int regId, string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP, out int responseCode)
        {
            bool IfUserHasBookedNumber = false;
            string contactNumber = null;
            Registration UserRegistration = new Registration();
            string bookingCode = BookingCodeGenerator.GetBookingCode(MNPNumber.Substring(MNPNumber.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            DateTime InitialexpiryDateAfterCreationEmail = Intervalfun(InitialReserveAfterAccountCreation);
            bool IsPrimary = true;
            booleanResult Result = new booleanResult();

            if (regId != 0)
            {
                if (ContactNumber != null)
                {
                    contactNumber = ContactNumber.Replace(" ", string.Empty);
                    ContactNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(ContactNumber);
                }

                // Convert from Arabic Digit to English 
                MNPNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MNPNumber);

                if (!string.IsNullOrEmpty(OTP))
                {
                    OTP = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(OTP);
                }

                ///////////////////////////////////////////////////////////////////////////////////
                //if ((MNPNumber.StartsWith(COUNTRY_CODE) && MNPNumber.Length == 12) || (MNPNumber.StartsWith("05") && MNPNumber.Length == 10))
                //{
                if (!MNPNumber.StartsWith(COUNTRY_CODE))
                {
                    MNPNumber = CommonUtilites.AddCountryCodeToMSISDN(MNPNumber);
                }
                using (WSCEntities db = new WSCEntities())
                {
                    if (Email != null)
                    {
                        UserRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                    }
                    else
                    {
                        UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    }

                    if (UserRegistration != null)
                    {
                        if (process.ToLower() == Enum.GetName(typeof(eprocess), eprocess.regular))
                        {

                            process = "family_same_email_onboarding";


                        }
                        else if (process.ToLower() == Enum.GetName(typeof(eprocess), eprocess.family))
                        {
                            if (UserRegistration.ID == regId)
                            {
                                process = "family_same_email_onboarding";
                            }
                            else
                            {
                                process = "family_new_email_onboarding";
                            }

                        }
                        else
                        {
                            responseCode = 1;
                            return Result;
                        }

                        POPlanServices client = new POPlanServices();
                        List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
                        Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                        dicSelectorConfig["OnBoardingSubflowName"] = process;
                        productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });


                        if (process == "family_new_email_onboarding") IfUserHasBookedNumber = UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == 1 || x.ReservationStatus == 3);
                        if (!IfUserHasBookedNumber || Email == null)
                        {
                            Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MNPNumber && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                            if (CheckIfMNPNumberExist == null)
                            {
                                var verficationCode = db.VerificationOTP.Where(x => x.Code == OTP && x.MSISDN == MNPNumber);


                                if (IgnoreOTP || ((verficationCode.Count() > 0 && verficationCode != null) || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)))
                                {
                                    var ValidateOTP = verficationCode.Any(x => x.Code == OTP && x.MSISDN == MNPNumber && x.ExpiryDate >= DateTime.Now);
                                    if (IgnoreOTP || (ValidateOTP || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)))
                                    {
                                        if (UserRegistration.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now) && !(UserRegistration.Booked_Numbers.Any(x => x.BookingStatus == 1)))
                                        {
                                            responseCode = 2;
                                            return Result;
                                        }
                                        if (UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true))
                                        {
                                            IsPrimary = false;
                                        }


                                        Booked_Numbers MNPBookedNumber = new Booked_Numbers
                                        {
                                            RegId = UserRegistration.ID,
                                            //Email = UserRegistration.Email ?? null,
                                            BookedNumber = MNPNumber,
                                            OperatorId = OperatorId,
                                            IsMNP = true,
                                            ReservationStatus = (int)ReservationType.initial,
                                            BookingExpiryDate = InitialexpiryDate,
                                            UserIP = (string)HttpClientContext.Get("UserIP"),
                                            ProductCode = productList.FirstOrDefault().ProductCode.ToString(),
                                            VanityLevelId = 0,
                                            MNPContactNumber = contactNumber,
                                            ReservationTime = DateTime.Now,
                                            BookingStatus = 0,
                                            MNPStatusID = (int)eMNPStatus.Pending,
                                            IsPrimary = IsPrimary,
                                            NumberBookingCode = bookingCode,

                                        };
                                        if (UserRegistration.Email != null && UserRegistration.Email != "")
                                        {
                                            MNPBookedNumber.Email = UserRegistration.Email;
                                            MNPBookedNumber.BookingExpiryDate = InitialexpiryDateAfterCreationEmail;
                                        };
                                        db.Booked_Numbers.Add(MNPBookedNumber);
                                        if (process == "family_new_email_onboarding")
                                        {
                                            Access MNPAccessDetails = new Access
                                            {
                                                RegID = regId,
                                                //BookedNumberID = MNPBookedNumber.ID,
                                                AccessTypeID = 1
                                            };
                                            MNPAccessDetails.Booked_Numbers = MNPBookedNumber;
                                            db.Access.Add(MNPAccessDetails);
                                            CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == UserRegistration.ID);
                                            if (pendingCustomer != null && pendingCustomer.SubRegId == regId && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                            {
                                                pendingCustomer.BookedNumberId = MNPBookedNumber.ID;
                                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == pendingCustomer.SubRegId).ToList();
                                                ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingCustomer.SubRegId && x.IsValid == true);
                                                if (Customeroffer != null && Customeroffer.Count > 0)
                                                {
                                                    Customeroffer.ForEach(x => x.BookedNumberId = MNPBookedNumber.ID);
                                                    db.SaveChanges();
                                                }
                                                if (SimDetails != null)
                                                {
                                                    SimDetails.BookedNumberID = MNPBookedNumber.ID;
                                                    db.SaveChanges();
                                                }
                                            }

                                        }
                                        db.SaveChanges();
                                        //--------------------------------------------If It is A Main Account And had plan Connect to Expired Number--------------------------------------
                                        if (process == "family_same_email_onboarding")
                                        {
                                            UserSelectedPlan UserplansDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == UserRegistration.ID && x.ServicePayment == null);
                                            //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                                            if (UserplansDetails != null)
                                            {
                                                bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == UserRegistration.ID && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                                if (!IsNumberExpired)
                                                {
                                                    UserplansDetails.BookedNumberId = MNPBookedNumber.ID;

                                                    CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == UserRegistration.ID);
                                                    if (pendingCustomer != null && pendingCustomer.SubRegId == UserRegistration.ID && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                                    {
                                                        pendingCustomer.BookedNumberId = MNPBookedNumber.ID;
                                                        //List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == pendingCustomer.SubRegId).ToList();
                                                        //if (Customeroffer != null && Customeroffer.Count > 0)
                                                        //{
                                                        //    Customeroffer.ForEach(x => x.BookedNumberId = MNPBookedNumber.ID);
                                                        //    db.SaveChanges();
                                                        //}
                                                    }

                                                    List<ESimDetails> SimDetails = db.ESimDetails.Where(x => x.RegID == UserRegistration.ID && x.IsValid == true).ToList();
                                                    List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == UserRegistration.ID).ToList();
                                                    if (Customeroffer != null && Customeroffer.Count > 0)
                                                    {
                                                        foreach (var offer in Customeroffer)
                                                        {
                                                            if (offer.BookedNumberId == null)
                                                                offer.BookedNumberId = MNPBookedNumber.ID;
                                                            else if (offer.BookedNumberId != null)
                                                            {
                                                                Booked_Numbers bookedNumberDetais = db.Booked_Numbers.FirstOrDefault(x => x.ID == offer.BookedNumberId && x.BookingStatus != 1);
                                                                if (bookedNumberDetais != null)
                                                                {
                                                                    offer.BookedNumberId = MNPBookedNumber.ID;
                                                                }
                                                            }
                                                            db.SaveChanges();
                                                        }

                                                    }
                                                    if (SimDetails != null && SimDetails.Count > 0)
                                                    {
                                                        foreach (var sim in SimDetails)
                                                        {
                                                            if (sim.BookedNumberID == null)
                                                                sim.BookedNumberID = MNPBookedNumber.ID;
                                                            else
                                                            {
                                                                Booked_Numbers bookedNumberDetais = db.Booked_Numbers.FirstOrDefault(x => x.ID == sim.BookedNumberID && x.BookingStatus != 1);
                                                                if (bookedNumberDetais != null)
                                                                {
                                                                    sim.BookedNumberID = MNPBookedNumber.ID;
                                                                }
                                                            }
                                                        }

                                                    }

                                                    db.SaveChanges();
                                                }
                                            }
                                        }

                                        //--------------------------------------------------------------------------------------------------------------------------------------------------
                                    }
                                    else
                                    {
                                        responseCode = 3;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    responseCode = 4;
                                    return Result;
                                }
                            }
                            else
                            {
                                responseCode = 5;
                                return Result;
                            }
                        }
                        else
                        {
                            responseCode = 6;
                            return Result;
                        }
                    }
                    else
                    {
                        responseCode = 7;
                        return Result;
                    }
                }
                responseCode = 0;
                return Result;
                //}
                //else
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                //    return Result;
                //}
            }
            else
            {
                responseCode = 9;
                return Result;
            }

        }


        public string RegisterWithContact(string email, string password, string lang, string contactNumber, string productCode, out string AccountNumber, out int responseCode)
        {
            string CustomerId = string.Empty;
            AccountNumber = string.Empty;

            bool verifiEmail = VerifiEmailAddress(email);
            if (!verifiEmail)
            {
                responseCode = -3;
                return CustomerId;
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
                    request.AddParameter("ChannelID", "DST", ParameterType.QueryString);
                    request.AddParameter("DeviceID", "", ParameterType.QueryString);
                    request.AddParameter("isSocial", false, ParameterType.QueryString);
                    response = client.Execute(request);


                    if (response.StatusCode == System.Net.HttpStatusCode.OK)

                    {
                        var newreg = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                        CustomerId = newreg.CustomerID;
                        AccountNumber = newreg.AccountNumber;
                        newreg.ProductCode = string.IsNullOrEmpty(productCode) ? DefaultProduct : productCode;
                        CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { emailaddress = email, contactid = CustomerId, mobilephone = contactNumber });
                        responseCode = 0;
                        db.SaveChanges();
                        return CustomerId;
                    }
                    else
                    {
                        responseCode = -1;
                        return CustomerId;
                    }
                }

                else if (!userreg.IsActive)
                {
                    responseCode = -4;
                    return CustomerId;
                }
                else
                {
                    responseCode = -2;
                    return CustomerId;
                }

            }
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


        public booleanResult Payment(string email, int transactionID, out int responseCodeOut)
        {
            booleanResult PaymentResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);

                if (user != null)
                {
                    int regId = user.ID;

                    ServicePayment servicePayment = null;
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    using (PaymentGateWayAPIs Client = new PaymentGateWayAPIs())
                    {
                        PaymentTransactionsResponse resp = Client.GetPaymentTransactionById(transactionID);

                        if (resp.StatusID == 4)
                        {
                            servicePayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == transactionID && x.PaymentStatus != (int)Core.Utilites.PaymentStatus.PaymentConfirmed);
                            if (servicePayment != null)
                            {
                                servicePayment.IsConfirmed = true;
                                servicePayment.IsServiceDelivered = true;
                                servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                            }
                            else
                            {
                                servicePayment = new ServicePayment
                                {
                                    PaymentTransactionId = transactionID,
                                    ServiceId = (int)LP.WSC.Core.Utilites.Services.Onboarding,
                                    MSISDN = number.BookedNumber,
                                    CreationDate = DateTime.Now,
                                    RegId = regId,
                                    Amount = resp.Amount,
                                    PAYID = resp.PaymentID,
                                    OrderID = resp.OrderID,
                                    IsConfirmed = true,
                                    IsServiceDelivered = true,
                                    PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,
                                    PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.Shop
                                };
                                db.ServicePayment.Add(servicePayment);
                            }


                            if (number != null)
                            {
                                number.ServicePaymentId = servicePayment.ID;
                            }

                            var userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == number.ID);

                            if (userSelectedPlan != null)
                            {
                                userSelectedPlan.ServicePaymentId = servicePayment.ID;
                            }

                            db.SaveChanges();

                            responseCodeOut = 0;
                            return PaymentResponseobj;
                        }


                        //    List<string> FamilyNumbers = new List<string>();
                        //    int serviceId = 0;
                        //    string plansList = string.Empty;
                        //    string SimsList = "Payment For ";
                        //    decimal amount = 0;
                        //    decimal paymentAmount = 0;
                        //    var lstpayment = new List<PaymentItem>();
                        //    decimal multiplier = (decimal)Math.Pow(10, 2);
                        //    bool isPlansSelected = false;
                        //    Registration UserInformation = db.Registration.FirstOrDefault(x => x.ID == regId);
                        //    List<Booked_Numbers> NumberDetails = db.Booked_Numbers.Where(x => x.RegId == UserInformation.ID).ToList();
                        //    string OrderDescription = "ActivationType" + ":" + "Digital activation Cash On Delivery" + "MSISDN" + ":" + NumberDetails.FirstOrDefault(x => x.IsPrimary == true && x.ReservationStatus == (int)ReservationType.initial).BookedNumber + "TotalTransactionAmount" + ":" + delivery.AmountToCollect;
                        //    LP.WSC.Core.wsPaymentGateWay.PaymentItem[] PaymentItems = new Core.wsPaymentGateWay.PaymentItem[0];

                        //    bool ActiveNumber = UserInformation.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                        //    string RequestSecTokn = db.SCChannels.FirstOrDefault(c => c.ChannelName == "Android").ChannelToken;
                        //    string RequestLoginid = db.ConnectedUsers.OrderByDescending(c => c.ExpiryTime).FirstOrDefault().LoginID;
                        //    //-----------------Old Table---------------
                        //    //string RequestSessionid = db.WSCAPISession.OrderByDescending(s => s.ID).FirstOrDefault(s => s.APIValue == UserInformation.ID.ToString() && s.APIKey == "RegId").WSCAPISessionID;
                        //    //string RequestDevice = db.WSCAPISession.FirstOrDefault(s => s.WSCAPISessionID == RequestSessionid && s.APIKey == "DeviceID").APIValue;
                        //    //-----------------------------------------
                        //    //-----------------New Table---------------
                        //    string RequestSessionid = db.WSCSession.Include("WSCSessionData").OrderByDescending(s => s.ID).FirstOrDefault(s => s.WSCSessionData.FirstOrDefault(x => x.APIValue == UserInformation.ID.ToString()) != null && s.WSCSessionData.FirstOrDefault(c => c.APIKey == "RegId") != null).WSCAPISessionID;
                        //    string RequestDevice = db.WSCSession.Include("WSCSessionData").FirstOrDefault(s => s.WSCAPISessionID == RequestSessionid && s.WSCSessionData.FirstOrDefault(x => x.APIKey == "DeviceID") != null).WSCSessionData.FirstOrDefault().APIValue;
                        //    //-----------------------------------------

                        //    if (!ActiveNumber)//------- Main Account to Activate ------------------------
                        //    {
                        //        List<string> ListOfMSISDN = new List<string>();
                        //        RestClient ConfirmationClient = new RestClient(ConfigurationManager.AppSettings["SCAPIConfirmationURL"]);
                        //        RestRequest ConfirmationRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                        //        ConfirmationRequest.AddHeader("Sectokn", RequestSecTokn/* HttpClientContext.Get("SecTokn")*/);
                        //        ConfirmationRequest.AddHeader("Loginid", RequestLoginid/*HttpClientContext.Get("LoginId")*/);
                        //        ConfirmationRequest.AddHeader("Content-Type", "application/json");
                        //        ConfirmationRequest.AddHeader("Virgin-Device-Id", RequestDevice /*HttpClientContext.Get("Virgin-Device-Id")*/);
                        //        ConfirmationRequest.AddHeader("Channelid", "Android" /*HttpClientContext.Get("ChannelID")*/);
                        //        ConfirmationRequest.AddHeader("Sessionid", RequestSessionid /*HttpClientContext.Get("APISessionId")*/);
                        //        ConfirmationRequest.AddHeader("Userip", "1.1.1.1"/*HttpClientContext.Get("UserIP")*/);
                        //        ConfirmationRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                        //        IRestResponse ConfirmationResponse = ConfirmationClient.Execute(ConfirmationRequest);
                        //        if (ConfirmationResponse.IsSuccessful)
                        //        {
                        //            var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(ConfirmationResponse.Content);
                        //            paymentAmount = Results.TotalAmountVatIncluded;
                        //            isPlansSelected = Results.SavedPlans.Count() > 0 && Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        //            plansList = Results.NumberDetails.Cateogry;
                        //            plansList += "-" + string.Join("-", Results.SavedPlans[0].Plans.Select(p => p.Name).ToList());

                        //            if (Results.SavedPlans != null && Results.SavedPlans.Count > 0)
                        //            {
                        //                decimal planCost = (decimal)Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                        //                decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
                        //                decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //                decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

                        //                if (plansCostVatIncluded > 0)
                        //                    lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = number.BookedNumber });
                        //                amount += plansCostVatIncluded;
                        //            }
                        //            if (Results.Extras != null && Results.Extras.Count > 0)
                        //            {
                        //                decimal ExtrasCost = (decimal)Results.Extras.Sum(p => p.Price);
                        //                decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
                        //                decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //                decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;
                        //                amount += ExtrasCostVatIncluded;
                        //                lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        //            }

                        //            decimal NumberCost = (decimal)Results.NumberDetails.Price;
                        //            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                        //            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;
                        //            amount += NumberCostVatIncluded;
                        //            if (NumberCostVatIncluded > 0)
                        //                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                        //            decimal SIMCost = !isPlansSelected ? (decimal)Results.NumberDetails.SimPrice : 0;
                        //            decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                        //            decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //            decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                        //            amount += NumberCostVatIncluded;
                        //            if (SIMCostVatIncluded > 0)
                        //                lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                        //        }
                        //        serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                        //    }
                        //    else//------------------------------Sub Accounts to Activate-----------
                        //    {
                        //        List<string> ListOfMSISDN = new List<string>();
                        //        CartSummary Results;
                        //        RestClient SummaryClient = new RestClient(ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"]);
                        //        RestRequest SummaryRequest = new RestRequest(ConfigurationManager.AppSettings["SummaryApiURL"], Method.GET);
                        //        SummaryRequest.AddHeader("Sectokn", RequestSecTokn /*HttpClientContext.Get("SecTokn")*/);
                        //        SummaryRequest.AddHeader("Loginid", RequestLoginid/*HttpClientContext.Get("LoginId")*/);
                        //        SummaryRequest.AddHeader("Content-Type", "application/json");
                        //        SummaryRequest.AddHeader("Virgin-Device-Id", RequestDevice/*HttpClientContext.Get("Virgin-Device-Id")*/);
                        //        SummaryRequest.AddHeader("Channelid", "Android"/* HttpClientContext.Get("ChannelID")*/);
                        //        SummaryRequest.AddHeader("Sessionid", RequestSessionid/*HttpClientContext.Get("APISessionId")*/);
                        //        SummaryRequest.AddHeader("Userip", "1.1.1.1"/*HttpClientContext.Get("UserIP")*/);
                        //        SummaryRequest.AddParameter("UIProcess", "family,iot", ParameterType.QueryString);
                        //        SummaryRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                        //        IRestResponse ConfirmationResponse = SummaryClient.Execute(SummaryRequest);
                        //        if (ConfirmationResponse.IsSuccessful)
                        //        {
                        //            Results = JsonConvert.DeserializeObject<CartSummary>(ConfirmationResponse.Content);


                        //            paymentAmount = Results.Payment.TotalVatIncluded;

                        //            foreach (FamilySimCard sim in Results.SimCards)
                        //            {
                        //                SimsList += "--" + sim.MSISDN;

                        //                if (sim.Allowance != 0)
                        //                {
                        //                    decimal Allowance = (decimal)sim.Allowance;
                        //                    decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                        //                    decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //                    decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                        //                    lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                        //                    amount += AllowanceCostVatIncluded;
                        //                    FamilyNumbers.Add(sim.MSISDN);
                        //                }

                        //                if (sim.DevicePrice != 0)
                        //                {
                        //                    decimal DevicePrice = (decimal)sim.DevicePrice;
                        //                    decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                        //                    decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //                    decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                        //                    lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                        //                    amount += DevicePriceCostVatIncluded;
                        //                    FamilyNumbers.Add(sim.MSISDN);
                        //                }

                        //                decimal NumberCost = sim.NumberPrice;
                        //                decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                        //                decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        //                decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                        //                if (NumberCostVatIncluded > 0)
                        //                    lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                        //                amount += NumberCostVatIncluded;
                        //                FamilyNumbers.Add(sim.MSISDN);
                        //            }
                        //        }
                        //        serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                        //    }


                        //    if (UserInformation != null)
                        //    {
                        //        //ServicePayment UserServesPayment = db.ServicePayment.OrderByDescending(z => z.CreationDate).FirstOrDefault(x => x.PaymentTypeId == (int)LP.WSC.Core.Utilites.ePaymentTypes.COD && x.RegId == delivery.RegID);
                        //        //if (UserServesPayment == null)
                        //        //{
                        //        //--------------------------------------------------Add payment transactions ----------------------------------------------------------------------
                        //        PaymentClientResponse paymentLog = Client.LogPayment(UserInformation.AccountNumber + "-" + delivery.ID, LP.WSC.Core.wsPaymentGateWay.eMethodID.COD_PAYMENT,
                        //        UserInformation.Email, string.Empty, string.Empty, string.Empty, UserInformation.AccountNumber, OrderDescription, lstpayment.ToArray(), string.Empty);

                        //        //-------------------------------------------------Add Service Payment ---------------------------------------------------------------------------
                        //        if (paymentLog.response.Code == 0)
                        //        {
                        //            var servicePayment = new ServicePayment
                        //            {
                        //                PaymentTransactionId = paymentLog.PaymentTransactionsId,
                        //                ServiceId = serviceId,
                        //                MSISDN = number.BookedNumber,
                        //                CreationDate = DateTime.Now,
                        //                RegId = UserInformation.ID,
                        //                PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.COD,
                        //                Amount = amount,
                        //                PAYID = paymentLog.PAYID,
                        //                OrderID = UserInformation.AccountNumber + "-" + delivery.ID,
                        //                IsConfirmed = true,
                        //                IsServiceDelivered = true,
                        //                PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,

                        //            };
                        //            db.ServicePayment.Add(servicePayment);
                        //            DeliveryRequest userdeliveryRequest = db.DeliveryRequest.FirstOrDefault(x => x.ID == delivery.ID);
                        //            userdeliveryRequest.ServicePaymentId = servicePayment.ID;

                        //            if (!ActiveNumber)
                        //            {
                        //                var savedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId && x.BookedNumberId == number.ID);
                        //                if (savedPlan != null)
                        //                {
                        //                    savedPlan.ServicePayment = servicePayment;
                        //                    number.ServicePayment = servicePayment;

                        //                    var vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == number.VanityLevelId);
                        //                    string commitPeriod = "";
                        //                    commitPeriod = vanitylevels.CommitPeriod;
                        //                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                        //                    number.CommitReservationTime = DateTime.Now;
                        //                    number.BookingStatus = 0;
                        //                    number.ReservationStatus = (int)ReservationType.commit;
                        //                    number.BookingExpiryDate = commitexpiryDate;

                        //                }
                        //            }

                        //            if (FamilyNumbers != null && FamilyNumbers.Count > 0)
                        //            {
                        //                List<VanityLevels> vanitylevels = db.VanityLevels.ToList();
                        //                List<Booked_Numbers> paidNumbers = db.Booked_Numbers.Where(n => FamilyNumbers.Contains(n.BookedNumber) && n.ReservationStatus == 1 && n.BookingStatus == 0).ToList<Booked_Numbers>();
                        //                foreach (var paidNumber in paidNumbers)
                        //                {
                        //                    paidNumber.ServicePayment = servicePayment;
                        //                    var vanitylevel = vanitylevels.FirstOrDefault(x => x.Id == paidNumber.VanityLevelId);
                        //                    string commitPeriod = "";
                        //                    commitPeriod = vanitylevel.CommitPeriod;
                        //                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                        //                    paidNumber.CommitReservationTime = DateTime.Now;
                        //                    paidNumber.BookingStatus = 0;
                        //                    paidNumber.ReservationStatus = (int)ReservationType.commit;
                        //                    paidNumber.BookingExpiryDate = commitexpiryDate;
                        //                }
                        //            }


                        //            db.SaveChanges();
                        //        }
                        //        else
                        //        {

                        //            LP.WSC.Core.Logs.Logs.IntegrationError("PaymentGetWay-LogPayment", "ErrorCode: " + paymentLog.response.Code + " message: " + paymentLog.response.ErrorMessage);

                        //        }


                        //    }

                        //}



                        responseCodeOut = 0;
                        return PaymentResponseobj;
                    }

                }
                else
                {
                    responseCodeOut = -1;
                    return PaymentResponseobj;
                }
            }
        }




        /// <summary>
        /// old Code
        /// </summary>


        //private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        //private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        //private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();

        //private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        //private string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];


        //private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        //private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        //private string APIKey = ConfigurationManager.AppSettings["APIKey"];

        //private int NumberOfDeliveryRequest = Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfDeliveryRequest"] ?? "25");
        //private int ExtendInitialNumberToChangeInDays = Convert.ToInt32(ConfigurationManager.AppSettings["ExtendInitialNumberToChangeInDays"] ?? "7");
        //private int goingDeliveryDataInHours = Convert.ToInt32(ConfigurationManager.AppSettings["goingDeliveryDataInHours"]);
        //private int PremiumNumbersReservationPeriodDays = Convert.ToInt32(ConfigurationManager.AppSettings["PremiumNumbersReservationPeriodDays"]);
        //private static string SocialServiceIDs = System.Configuration.ConfigurationManager.AppSettings["DataSocialServiceIDs"];
        //private string DefaultProduct = ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1";

        //private const int _zero = 0;
        //private static bool SkipVerificationEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        //private string VVIPReservePeriod = System.Configuration.ConfigurationManager.AppSettings["VVIPReservePeriod"];
        //private string _URLForVerificationVVIP = System.Configuration.ConfigurationManager.AppSettings["URLForVerificationVVIP"];
        //private static string _verficationCodeForVVIPExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeForVVIPExpiryPeriod"].ToString();
        //private static decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        //private static int DefultExtensionPeriodinDays = Convert.ToInt32(ConfigurationManager.AppSettings["DefultExtensionPeriodinDays"]);
        //private string period = System.Configuration.ConfigurationManager.AppSettings["period"];



        //private string periodToGetInitialNumbers = System.Configuration.ConfigurationManager.AppSettings["periodToGetInitialNumbers"];



        //private ValidationMsg validationMsg = new ValidationMsg();

        //public bool CheckEmail(string email)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration reg = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
        //        if (reg != null)
        //            return true;
        //        else
        //            return false;
        //    }
        //}

        //public int UpdateEmailRequest(string NewEmail, string Email)
        //{
        //    string verficationCode = string.Empty;
        //    Registration reg;
        //    Registration reg1;
        //    int RegId = 0;
        //    RegexUtilities regUtil = new RegexUtilities();

        //    if (!regUtil.IsValidEmail(NewEmail))
        //    {
        //        return -3;
        //    }
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        reg = db.Registration.FirstOrDefault(p => p.Email == NewEmail);
        //        if (reg != null)
        //        {
        //            return 1;//the new email already exists
        //        }
        //        else
        //        {
        //            reg1 = db.Registration.FirstOrDefault(p => p.Email == Email);
        //            if (reg1 != null)
        //                RegId = reg1.ID;
        //            else
        //                return -3;
        //        }

        //        DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();

        //        UpdateEmailRequest verficationTbl = db.UpdateEmailRequest.OrderByDescending(p => p.CodeExpiryDate).FirstOrDefault(p => p.RegId == RegId && p.RegId != 0 && p.CodeExpiryDate > DateTime.Now);
        //        if (verficationTbl != null)
        //        {
        //            verficationCode = verficationTbl.Code;
        //            verficationTbl.NewEmail = NewEmail;
        //            db.SaveChanges();
        //        }
        //        else
        //        {
        //            verficationCode = CommonUtilites.GeneratePin();
        //            //ADD RECORD TO VERFICATION TABLE
        //            verficationTbl = new UpdateEmailRequest()
        //            {
        //                Code = verficationCode,
        //                Email = Email,
        //                NewEmail = NewEmail,
        //                RegId = RegId,
        //                RequestDate = DateTime.Now,
        //                CodeExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //            };
        //            db.UpdateEmailRequest.Add(verficationTbl);
        //            db.SaveChanges();
        //        }

        //        List<@params> param = new List<@params>();
        //        param.Add(new @params { key = "email", value = Email });
        //        param.Add(new @params { key = "code", value = verficationCode });
        //        string Url = deepLinkingGeneration.GetDeepLinking("update_email", "update_email", param);



        //        HttpClientContext.Add("URl_UpdateEmail_DP", Url);
        //        HttpClientContext.Add("NewEmail", NewEmail);
        //        HttpClientContext.Add("OldEmail", Email);
        //        HttpClientContext.Add("uniqueDeviceId", Email);
        //        HttpClientContext.Add("SensitiveActionName", "Change Email");

        //        return 0;
        //    }
        //}
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="Param"></param>
        ///// <param name="ID"></param>
        ///// <returns></returns>
        //public DetailsResponse GetDetails(string Param, int ID)
        //{
        //    DetailsResponse returnParam = new DetailsResponse();
        //    UserDevices userdevice;
        //    Booked_Numbers Booked;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        switch (ID)
        //        {
        //            case (int)ParamID.DeviceID:
        //                userdevice = db.UserDevices.FirstOrDefault(x => x.ID == Param && x.IsActive);
        //                if (userdevice != null && userdevice.RegID != null)
        //                {
        //                    Booked = db.Booked_Numbers.FirstOrDefault(x => x.RegId == userdevice.RegID && x.ReservationStatus == 3);
        //                    if (Booked == null) returnParam.MSISDN = "";
        //                    else returnParam.MSISDN = Booked.BookedNumber;
        //                    returnParam.DeviceID = userdevice.ID;
        //                    returnParam.Response.IsSuccess = true;
        //                }
        //                else
        //                {
        //                    returnParam.Response.IsSuccess = false;
        //                    returnParam.DeviceID = Param;
        //                }
        //                break;

        //            case (int)ParamID.MSISDN:
        //                Param = Param.StartsWith(COUNTRY_CODE) ? Param : COUNTRY_CODE + Param;
        //                Booked = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == Param && x.ReservationStatus == 3);
        //                if (Booked != null)
        //                {
        //                    userdevice = db.UserDevices.FirstOrDefault(x => x.RegID == Booked.RegId && x.IsActive);
        //                    if (userdevice != null)
        //                    {
        //                        returnParam.DeviceID = userdevice.ID;
        //                        returnParam.MSISDN = Booked.BookedNumber;
        //                        returnParam.Response.IsSuccess = true;
        //                    }
        //                    else
        //                    {
        //                        returnParam.Response.IsSuccess = true;
        //                        returnParam.MSISDN = Param;
        //                    }
        //                }
        //                else
        //                {
        //                    returnParam.Response.IsSuccess = false;
        //                    returnParam.MSISDN = Param;
        //                }
        //                break;
        //        }
        //    }
        //    return returnParam;
        //}







        //public List<int> GetSubscriptionId(string Id)
        //{
        //    List<PlanServices.Service> AvailableService = null;
        //    List<int> SubscriptionTypeIDs = new List<int>();
        //    var ListIDs = Id.ToIntegerList();
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {
        //        client.GetAvailableServices(Plan_Type.ToIntegerList(), out AvailableService);

        //    }

        //    foreach (int planTypeID in ListIDs)
        //    {
        //        foreach (var item in AvailableService)
        //        {
        //            if (item.Id == planTypeID)
        //            {
        //                SubscriptionTypeIDs.Add(item.Id);
        //            }

        //        }
        //    }

        //    return SubscriptionTypeIDs;
        //}

        //public static string GeneratePin()
        //{
        //    Random generator = new Random();
        //    String r = generator.Next(0, 1000000).ToString("D6");
        //    return r;
        //}

        //public GetSavedRequestMNPResponse GetSavedRequestMNP(string Email, out int responseCode)
        //{
        //    GetSavedRequestMNPResponse GetcommitReservationForMNPResponseobj = new GetSavedRequestMNPResponse();
        //    GetcommitReservationForMNPResponseobj.Opreator = OperatorType.du;
        //    GetcommitReservationForMNPResponseobj.Status = MNPStatus.Pending;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email & x.IsActive);
        //        if (UserReg != null)
        //        {
        //            Booked_Numbers MNPBookingNumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == UserReg.ID && x.BookingExpiryDate > DateTime.Now && x.ReservationStatus == (int)ReservationType.MNPInitial);
        //            if (MNPBookingNumber != null)
        //            {
        //                MNPStaging MNPNumber = db.MNPStaging.OrderByDescending(p => p.Id).FirstOrDefault(x => x.RegId == UserReg.ID && x.BookedNumberId == MNPBookingNumber.MNPReferenceId);
        //                if (MNPNumber != null)
        //                {
        //                    Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.ID == MNPNumber.BookedNumberId);
        //                    if (MNPBookingNumber != null && MNPNumber != null)
        //                    {
        //                        GetcommitReservationForMNPResponseobj.CreationDate = MNPBookingNumber.ReservationTime.ToString();
        //                        GetcommitReservationForMNPResponseobj.externalNumber = MNPBookingNumber.BookedNumber;
        //                        GetcommitReservationForMNPResponseobj.CustomerID = UserReg.CustomerID;
        //                        GetcommitReservationForMNPResponseobj.BookedNumber = number.BookedNumber;
        //                        GetcommitReservationForMNPResponseobj.Opreator = (OperatorType)(int)MNPNumber.Opreator;
        //                        GetcommitReservationForMNPResponseobj.Status = (MNPStatus)(int)MNPNumber.Status;
        //                        UserSignature UserSignatureobj = db.UserSignature.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == UserReg.ID && x.OperationType == (int)Core.Utilites.OperationType.MNPChangeNumber && x.CreationDate.Value.Day >= MNPNumber.CreationDate.Value.Day);
        //                        if (UserSignatureobj != null)
        //                        {
        //                            GetcommitReservationForMNPResponseobj.SignatureId = UserSignatureobj.SignatureId;
        //                        }
        //                        responseCode = 0;
        //                        return GetcommitReservationForMNPResponseobj;
        //                    }
        //                    else
        //                    {
        //                        responseCode = -2;
        //                        return GetcommitReservationForMNPResponseobj;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = -55;
        //                    return GetcommitReservationForMNPResponseobj;
        //                }
        //            }
        //            else
        //            {
        //                responseCode = -4;
        //                return GetcommitReservationForMNPResponseobj;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -3;
        //            return GetcommitReservationForMNPResponseobj;
        //        }
        //    }
        //}



        //public CheckOperation checkRequestedOperation(string email, out int responseCode)
        //{
        //    CheckOperation opreation = new CheckOperation();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (user != null)
        //        {
        //            opreation.CustomerHasSIM = IsCustomerHasSIM(user);

        //            if (user.AccountStatus == (int)AccountStatus.AccountRecovery)
        //            {
        //                opreation.Opreation = (int)Core.Utilites.OperationType.LostSIM;
        //                opreation.OpreationDescription = Core.Utilites.OperationType.LostSIM.ToString();
        //                responseCode = 0;
        //                return opreation;
        //            }
        //            if (user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation)
        //            {
        //                opreation.Opreation = (int)Core.Utilites.OperationType.ActivationSIM;
        //                opreation.OpreationDescription = Core.Utilites.OperationType.ActivationSIM.ToString();
        //                responseCode = 0;
        //                return opreation;
        //            }
        //            int result = 0;
        //            SubscribtionData subscribtionDetails = null;
        //            foreach (Booked_Numbers item in db.Booked_Numbers.Where(p => p.RegId == user.ID && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1).ToList())
        //            {
        //                result = NobillCustomerDetails.GetSubscribtionData(item.BookedNumber, out subscribtionDetails);
        //                if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), subscribtionDetails.blocked) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked))
        //                {
        //                    opreation.Opreation = (int)Core.Utilites.OperationType.LostSIM;
        //                    opreation.OpreationDescription = Core.Utilites.OperationType.LostSIM.ToString();
        //                    responseCode = 0;
        //                    return opreation;
        //                }
        //                else
        //                {
        //                    responseCode = -1;
        //                    return new CheckOperation();
        //                }
        //            }
        //            opreation.Opreation = (int)Core.Utilites.OperationType.ActivationSIM;
        //            opreation.OpreationDescription = Core.Utilites.OperationType.ActivationSIM.ToString();
        //            responseCode = 0;
        //            return opreation;
        //        }
        //        else
        //        {
        //            responseCode = -1;
        //            return new CheckOperation();
        //        }
        //    }
        //}



        //public RegisterResponse Register(string email, string password, string lang, string productCode, out int responseCode, string channelId = "DST")
        //{
        //    RegisterResponse RegisterResponseobj = new RegisterResponse();
        //    string CustomerId = string.Empty;
        //    string AccountNumber = string.Empty;
        //    bool verifiEmail = VerifiEmailAddress(email);
        //    if (!verifiEmail)
        //    {
        //        responseCode = -3;
        //        return null;
        //    }
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var userreg = db.Registration.FirstOrDefault(x => x.Email == email);
        //        if (userreg == null)
        //        {
        //            IRestResponse response = null;
        //            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRegisterURL"]);
        //            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterApiURL"], Method.POST);
        //            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

        //            request.AddParameter("Email", email, ParameterType.QueryString);
        //            request.AddParameter("password", "", ParameterType.QueryString);
        //            request.AddParameter("lang", "", ParameterType.QueryString);
        //            request.AddParameter("ChannelID", channelId, ParameterType.QueryString);
        //            request.AddParameter("DeviceID", "", ParameterType.QueryString);
        //            request.AddParameter("isSocial", false, ParameterType.QueryString);
        //            response = client.Execute(request);


        //            if (response.StatusCode == System.Net.HttpStatusCode.OK)
        //            {
        //                var newreg = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //                RegisterResponseobj.CustomerId = newreg.CustomerID;
        //                RegisterResponseobj.AccountNo = newreg.AccountNumber;
        //                newreg.ProductCode = string.IsNullOrEmpty(productCode) ? DefaultProduct : productCode;
        //                db.SaveChanges();
        //                responseCode = 0;
        //                return RegisterResponseobj;
        //            }
        //            else
        //            {
        //                responseCode = -1;
        //                return RegisterResponseobj;
        //            }
        //        }

        //        else if (!userreg.IsActive)
        //        {
        //            responseCode = -4;
        //            return RegisterResponseobj;
        //        }
        //        else
        //        {
        //            responseCode = -2;

        //            RegisterResponseobj.CustomerId = userreg.CustomerID;
        //            RegisterResponseobj.AccountNo = userreg.AccountNumber;
        //            return RegisterResponseobj;
        //        }
        //    }
        //}

        //public bool Terminatenumber(string MSISDN, out int responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        string IMSI = string.Empty;
        //        string ProductCategory;
        //        var number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //        if (number != null)
        //        {
        //            number.ReservationStatus = (int)ReservationType.Termination;
        //            number.TerminationTime = DateTime.Now;
        //            db.SaveChanges();
        //            //-----------------------------------if Account Has Another Number With Same product code set it as primary --------------------------------------
        //            if (number.ProductCode == "1" && number.IsPrimary == true)
        //            {
        //                Booked_Numbers UserBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == number.RegId && (x.ReservationStatus == 3 && x.BookingStatus == 1) && x.ProductCode == "1");
        //                if (UserBookedNumber != null)
        //                {
        //                    UserBookedNumber.IsPrimary = true;
        //                    db.SaveChanges();
        //                }
        //                else if(db.Booked_Numbers.Any(x => x.RegId == number.RegId && (x.ReservationStatus == 3 && x.BookingStatus == 1) && x.ProductCode == "3"))
        //                {
        //                    responseCode = 0;
        //                    return true;
        //                }
        //                else if (db.Access.Any(x => x.RegID == number.RegId))
        //                {
        //                    Access AccessDetails = db.Access.FirstOrDefault(x => x.RegID == number.RegId && x.Booked_Numbers.BookingStatus == 1 && x.AccessTypeID==1);
        //                    if (AccessDetails == null)
        //                    {
        //                        int TerminationAccountresponseCode = 0;
        //                        TerminationAccount(number.Email, out TerminationAccountresponseCode, "TerminateMainnumber");
        //                    }
        //                }
        //                else
        //                {
        //                    int TerminationAccountresponseCode = 0;
        //                    TerminationAccount(number.Email, out TerminationAccountresponseCode, "TerminateMainnumber");
        //                }
        //            }

        //            //----If Number is IOT we will Terminat from the traccer two--------------------------
        //            //try
        //            //{
        //            //    POPlanServices client = new POPlanServices();
        //            //    List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
        //            //    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == Convert.ToInt16(number.ProductCode));

        //            //    ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value;
        //            //    if (ProductCategory.ToLower() == "iot")
        //            //    {
        //            //        ESimDetails NumberIMSI = db.ESimDetails.OrderByDescending(x => x.ID).FirstOrDefault(x => x.BookedNumberID == number.ID && x.RegID == number.RegId && x.IsValid == true);
        //            //        if (NumberIMSI != null)
        //            //        {
        //            //            IMSI = NumberIMSI.IMSI;
        //            //        }
        //            //        using (Core.TraccarProxy.ServiceClient Traccarclient = new Core.TraccarProxy.ServiceClient())
        //            //        {
        //            //            Traccarclient.TerminateLocatorDevice(new Core.TraccarProxy.Locator
        //            //            {
        //            //                CRMAccountNo = number.CRMAccountID,
        //            //                CRMCustID = number.Registration.CustomerID,
        //            //                CustomerName = "",
        //            //                Email = number.Email,
        //            //                MSISDN = number.BookedNumber,
        //            //                IMEI = number.DeviceIdentifier,
        //            //                TagName = number.TagName,
        //            //                IMSI = IMSI
        //            //            });
        //            //        }
        //            //    }

        //            //}
        //            //catch
        //            //{

        //            //}
        //            responseCode = 0;
        //            return true;
        //        }
        //        else
        //        {
        //            responseCode = -1;
        //            return true;
        //        }
        //    }
        //}

        //public bool Redeemnumber(string MSISDN, string token, string deviceIdentifier, out int responseCode)
        //{
        //    CustomerService promoSubscribtionDetails = new CustomerService();
        //    PromotionDetails PromoDetails = new PromotionDetails();
        //    string PromoType = "";
        //    string INTPromoSize = "";
        //    List<int> ServiceId = null;
        //    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
        //    PromotionBenefit AddPromoresult = new PromotionBenefit();
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        var number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.MNPInitial));
        //        if (number != null)
        //        {
        //            if ((token != null && token != string.Empty && token != "") && (deviceIdentifier != string.Empty && deviceIdentifier != null && deviceIdentifier != ""))
        //            {
        //                number.Registration.TrackingToken = token;
        //                number.DeviceIdentifier = deviceIdentifier;
        //            }

        //            number.Registration.AccountStatus = (int)AccountStatus.Active;
        //            number.Registration.IsActive = true;
        //            bool InitialToChangeNumber = number.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? true : false;
        //            if (InitialToChangeNumber)
        //            {
        //                Booked_Numbers OldNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == number.RegId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //                var obj = new ChangeNumberLog
        //                {
        //                    RegId = (int)number.RegId,
        //                    DataTime = DateTime.Now.ToString(),
        //                    NewNumber = MSISDN,
        //                };
        //                if (OldNumber != null)
        //                {
        //                    obj.OldNumber = OldNumber.BookedNumber;
        //                    OldNumber.ReservationStatus = (int)ReservationType.Termination;
        //                    OldNumber.TerminationTime = DateTime.Now;
        //                }



        //                db.ChangeNumberLog.Add(obj);
        //                db.SaveChanges();

        //            }
        //            //---------------------------------------Double check to hide the Cancel And Expired number for the Account if it is the First Activation ---------------------
        //            Boolean UserActiveBookedNumbers = db.Booked_Numbers.Any(x => x.RegId == number.RegId && x.BookingStatus == 1 && x.ReservationStatus != (int)ReservationType.Termination);
        //            if (!UserActiveBookedNumbers)
        //            {
        //                List<Booked_Numbers> UserExpiredAndCanceledNumbers = db.Booked_Numbers.Where(x => x.RegId == number.RegId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel)).ToList();
        //                UserExpiredAndCanceledNumbers.ForEach(z => z.IsHidden = true);
        //            }
        //            if (!number.IsMNP)
        //                number.BookingStatus = 1;
        //            else number.MNPStatusID = (int)eMNPStatus.Submitted;

        //            number.ReservationStatus = 3;
        //            number.RedemptionTime = DateTime.Now;

        //            try
        //            {
        //                NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
        //                bool callNotification;
        //                if (number.ProductCode == "2")
        //                {
        //                    Access AccesDetails = db.Access.First(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1);
        //                    if (AccesDetails != null)
        //                    {
        //                        var FatherDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == AccesDetails.RegID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary);
        //                        if (FatherDetails != null)
        //                        {
        //                            callNotification = UpdateCustomerPreferences.ToParent(FatherDetails.Email, number.BookedNumber, false);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        callNotification = UpdateCustomerPreferences.ToParent(number.Email, number.BookedNumber, false);
        //                    }



        //                }
        //                else
        //                {
        //                    callNotification = UpdateCustomerPreferences.ToParent(number.Email, number.BookedNumber, false);
        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //                LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            }

        //            var threshold = db.Threshold.FirstOrDefault(x => x.RegId == number.RegId && x.TypeID == 3);

        //            if (threshold != null)
        //            {
        //                var Access = db.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1);
        //                UserCreditCard userCreditCard;
        //                int ExpiredCreditCard;
        //                if (Access != null && db.UserCreditCard.Any(x => x.RegID == Access.RegID && x.IsActive && x.PaymentType == 1))
        //                {
        //                    userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == Access.RegID && x.IsActive && x.PaymentType == 1); //option to link with parent card
        //                    ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
        //                    if (ExpiredCreditCard == 3)
        //                    {
        //                        threshold.CardId = userCreditCard.CreditID;
        //                    }

        //                }
        //                else if (db.UserCreditCard.Any(x => x.RegID == number.RegId && x.IsActive && x.PaymentType == 1))
        //                {
        //                    userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == number.RegId && x.IsActive && x.PaymentType == 1); //option to link with parent card
        //                    ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
        //                    if (ExpiredCreditCard == 3)
        //                    {
        //                        threshold.CardId = userCreditCard.CreditID;
        //                    }
        //                }
        //                using (AddToQueue.CSesbAddToQueueClient client = new AddToQueue.CSesbAddToQueueClient())
        //                {
        //                    DateTime FromDateNew = DateTime.Now;
        //                    var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
        //                    DateTime FirstDataOftheNextMonth = firstDayOfMonth.AddMonths(1);
        //                    //int periodInt = Int32.Parse(period);
        //                    bool scheduleResponse = client.ScheduleRecharge(threshold.Id, FirstDataOftheNextMonth);
        //                }
        //            }
        //            db.SaveChanges();
        //            responseCode = 0;
        //            if (InitialToChangeNumber)
        //            {
        //                UserDevices userdevices = db.UserDevices.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegID == number.RegId);
        //                if (userdevices != null && userdevices.ID != null)
        //                {
        //                    if (!CommonUtilites.UpdateNotification(Convert.ToInt32(userdevices.RegID), userdevices.ID, "ChangeNumber"))
        //                    {
        //                        LP.WSC.Core.Logs.Logs.IntegrationError("ExternalApis-Redeemnumber-UpdateNotification", "MSISDN=" + MSISDN);
        //                    }
        //                }
        //            }
        //            Booked_Numbers MNPTampNumber = db.Booked_Numbers.FirstOrDefault(p => p.ID == number.MNPReferenceId && number.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
        //            if (MNPTampNumber != null)
        //            {
        //                HttpClientContext.Add("ResponseCode", "1000");//MNP-Change Occurred
        //                MNPTampNumber.ReservationStatus = (int)ReservationType.Termination;
        //                MNPTampNumber.TerminationTime = DateTime.Now;
        //                //number.PromotionID = MNPTampNumber.PromotionID;
        //                //number.IDNumber = MNPTampNumber.IDNumber;
        //                //MNPTampNumber.IDNumber = null;
        //                //MNPTampNumber.PromotionID = null;
        //                db.SaveChanges();
        //            }
        //            //------------------------------------------PromoRedeemtion------------------------------------------------------------
        //            PromoForLater UserPromation = db.PromoForLater.FirstOrDefault(x => /*x.BookedNumberID == number.ID &&*/ x.RegID == number.RegId && x.IsReserved == true);
        //            if (UserPromation != null)

        //            {

        //                PromoCode promocode = db.PromoCode.FirstOrDefault(x => x.ID == UserPromation.PromoCodeID && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
        //                if (promocode != null && promocode.PluginCode != null)
        //                {
        //                    bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == number.RegId);
        //                    if (!UserHadPromo)
        //                    {
        //                        using (POPlanServices client = new POPlanServices())
        //                        {
        //                            //-------------------------promo Details -------------------------------------------------------------------------
        //                            try
        //                            {
        //                                PromoDetails = client.GetPromotionDetails(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, out resultCode);
        //                                string PromoIDStr = PromoDetails.PromotionBenefit.PromotionDTO.Value;
        //                                string PromoSize = PromoIDStr.Split(':')[4].Split(',')[0];
        //                                PromoSize = PromoSize.Replace("}", "");
        //                                INTPromoSize = PromoSize;
        //                                PromoType = PromoIDStr.Split(':')[2].Split(',')[0];
        //                                PromoType = PromoType.Replace("\"", "");


        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                LP.WSC.Core.Logs.Logs.IntegrationError("Renwal-GetPromotionDetails", "ErrorCode: " + "Unknown" + " message: " + ex);
        //                            }
        //                            //----------------------------------------------------------------------------------------------
        //                            //AddPromoresult = client.RedeemPromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, number.BookedNumber, ServiceId, out resultCode);
        //                            //if (resultCode.ErrorCode == "000")
        //                            //{

        //                            RedeemedPromotion UserPromoData = new RedeemedPromotion()
        //                            {
        //                                BookedNumberID = number.ID,
        //                                RedumptionTime = DateTime.Now,
        //                                RegID = number?.RegId ?? 0,
        //                                PromoCodeID = promocode.ID
        //                            };
        //                            db.RedeemedPromotion.Add(UserPromoData);
        //                            db.SaveChanges();
        //                            if (PromoDetails != null)
        //                            {
        //                                int PromoCurrentId = PromoDetails.PromotionBenefit.FreeServiceId;
        //                                CustomerSubscriptionInfo CustomerSubscriptionDetails = client.GetCustomerSubscriptionInfo(number.BookedNumber, out resultCode);
        //                                promoSubscribtionDetails = CustomerSubscriptionDetails.CustomerServices.FirstOrDefault(x => x.CurrentServiceID == PromoCurrentId);
        //                            }
        //                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
        //                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promocode.PluginCode });
        //                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
        //                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
        //                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
        //                            HttpClientContext.Add("Redeem", param);
        //                            HttpClientContext.Add("ResponseCode", "Success");

        //                            //}
        //                            //else
        //                            //{
        //                            //    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
        //                            //    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promocode.PluginCode });
        //                            //    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
        //                            //    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
        //                            //    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
        //                            //    HttpClientContext.Add("Redeem", param);
        //                            //    HttpClientContext.Add("ResponseCode", "Failed");
        //                            //}
        //                        }
        //                    }

        //                }

        //            }

        //            //------------------------Redeem Extras---------------------------------------------------------------------------------

        //            var lstCustomerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == number.RegId && p.ProcessID == 1 && p.StatusId == 1);
        //            if (lstCustomerAddOns != null)
        //            {
        //                if (lstCustomerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => x.AddOn.TypeID == 3 && (x.ServesPaymentId != 0 || x.AddOn.Price == 0)) != null)
        //                {
        //                    try
        //                    {
        //                        List<int> serviceIds = new List<int>();
        //                        int serviceId = Convert.ToInt16(lstCustomerAddOns.UserSelectedAddOnsDetails.Select(x => x.AddOn.Value).FirstOrDefault());
        //                        serviceIds.Add(serviceId);
        //                        POPlanServices client = new POPlanServices();
        //                        List<Core.POPlanServices.PaymentHistory> paymentHistory = client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { Email = number.Email, CardId = 0, MSISDN = MSISDN, ProductCode = client.GetProductCodeByMSISDN(number.RegId ?? 0, MSISDN) }, ServiceIds = serviceIds, ProcessAction = eProcessAction.DirectSubscribe }, out resultCode);
        //                    }
        //                    catch
        //                    {
        //                        return true;
        //                    };
        //                }
        //            }

        //            return true;
        //        }

        //        else
        //        {
        //            responseCode = -1;
        //            return true;
        //        }

        //    }
        //}

        //private List<DataContact.DealerAppOnboarding.AvailableNumbers> convertToList(string[] numberList)
        //{

        //    List<DataContact.DealerAppOnboarding.AvailableNumbers> AvailableNumbersList = new List<DataContact.DealerAppOnboarding.AvailableNumbers>();
        //    VanityLevels MainVanityLevel = GetAllVanityLevel().FirstOrDefault();

        //    string[] numberArray = Array.FindAll<string>(numberList, delegate (string nameValuePair)
        //    {
        //        string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        //        if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
        //        {
        //            DataContact.DealerAppOnboarding.AvailableNumbers AvailableNumber = new DataContact.DealerAppOnboarding.AvailableNumbers();
        //            string num = "0" + numberArr[0].Substring(3);
        //            AvailableNumber.phoneNumber = num;
        //            AvailableNumber.price = MainVanityLevel.Price.ToString();
        //            AvailableNumber.DeliveryFees = "0";
        //            AvailableNumbersList.Add(AvailableNumber);
        //            return true;
        //        }
        //        return false;
        //    });

        //    return AvailableNumbersList;
        //}

        //public string GetEmailByMsisdin(string MSISDN, out int responseCode)
        //{
        //    string email = "";
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var usernumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
        //        if (usernumber != null)
        //        {
        //            if (usernumber.Registration.Email == string.Empty || usernumber.Registration.Email == null) email = usernumber.Registration.DeviceId;
        //            else email = usernumber.Registration.Email;
        //        }
        //        responseCode = 0;
        //        return email;
        //    }
        //}

        //private List<VanityLevels> GetAllVanityLevel()
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true && v.Version == VanityVersion).ToList();
        //        return vanitLevel;
        //    }
        //}



        //public DateTime IntervalfunOpposite(string resarvationPeriod)
        //{
        //    string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
        //    string partOne = splitSpace[0];
        //    string partTwo = splitSpace[1];
        //    string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
        //    int MonthS = int.Parse(splitColonPartOne[0]);
        //    int DayS = int.Parse(splitColonPartOne[1]);

        //    string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
        //    int HourS = int.Parse(splitColonPartTwo[0]);
        //    int MinuteS = int.Parse(splitColonPartTwo[1]);

        //    DateTime ExpiryreservationDate = DateTime.Now;
        //    ExpiryreservationDate = DateTime.Now.AddMinutes(-MinuteS);
        //    ExpiryreservationDate = ExpiryreservationDate.AddHours(-HourS);
        //    ExpiryreservationDate = ExpiryreservationDate.AddDays(-DayS);
        //    ExpiryreservationDate = ExpiryreservationDate.AddMonths(-MonthS);

        //    return ExpiryreservationDate;
        //}

        //public FlowStatusesResponse FlowStatuses(string Email)
        //{
        //    FlowStatusesResponse response = new FlowStatusesResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == Email && p.IsActive);
        //        if (user != null)
        //        {
        //            Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ReservationTime).FirstOrDefault(p => p.RegId == user.ID && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.initial));
        //            if (number != null)
        //            {
        //                response.NumberReserved = flages.True;
        //                response.MSISDN = number.BookedNumber;
        //            }
        //            if (db.UserSelectedPlan.Any(p => p.RegId == user.ID) || db.UserSelectedBundle.Any(p => p.RegId == user.ID.ToString()))
        //            {
        //                response.PlanSelected = flages.True;
        //            }
        //            if (user.IsEmailVerified || SkipVerificationEmail)
        //            {
        //                response.EmailVerified = flages.True;
        //            }
        //            if (!string.IsNullOrEmpty(user.Password))
        //            {
        //                response.PasswordSet = flages.True;
        //            }
        //            if (db.UserCreditCard.Any(p => p.RegID == user.ID && p.IsActive && p.PaymentType == 1))
        //            {
        //                response.CreditCardRegistered = flages.True;
        //            }
        //            LP.WSC.Core.Integration.CAS_ServicesIntegration CallCAS = new LP.WSC.Core.Integration.CAS_ServicesIntegration();
        //            Registration reg = db.Registration.FirstOrDefault(p => p.ID == user.ID);
        //            if (CallCAS.IsIdVerification(reg.CustomerID).Isverified)
        //            {
        //                response.CustomerValidated = flages.True;
        //                //no active sim 
        //                if (number != null)
        //                {
        //                    if (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1)
        //                    {
        //                        response.SIMActivated = flages.True;
        //                    }
        //                }
        //                else
        //                {
        //                    response.SIMActivated = flages.False;
        //                }
        //            }
        //            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else
        //        {
        //            response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
        //        }
        //    }
        //    return response;
        //}



        //public NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request, out int responseCode)
        //{
        //    responseCode = 0;
        //    NotifiDLGeneratorResponse response = new NotifiDLGeneratorResponse();
        //    response.DeepLinking = new List<NotifiDLGeneratorResult>();
        //    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
        //    List<@params> param = new List<@params>();
        //    string EmailPath = string.Empty;
        //    string Url = string.Empty;
        //    if (request != null && request.Request != null)
        //    {
        //        foreach (NotifiDLGenerator i in request.Request)
        //        {
        //            foreach (DeepLinkingParam item in i.Params)
        //            {
        //                param.Add(new @params { key = item.Name, value = item.Value });
        //            }
        //            Url = deepLinkingGeneration.GetDeepLinking(string.Empty, string.Empty, param);
        //            response.DeepLinking.Add(new NotifiDLGeneratorResult { DeepLinkingName = i.DeepLinkingName, DeepLinkingURL = Url });
        //            param = new List<@params>();
        //        }
        //    }
        //    else
        //    {
        //        responseCode = 1;
        //    }
        //    return response;
        //}

        //public bool UpdateSavedMNP(string email, int status)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration reg = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (reg != null)
        //        {
        //            MNPStaging MNP = db.MNPStaging.OrderByDescending(p => p.Id).FirstOrDefault(p => p.RegId == reg.ID);
        //            if (MNP != null)
        //            {
        //                Booked_Numbers ExternalNumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.MNPReferenceId == MNP.BookedNumberId);
        //                Booked_Numbers Number = db.Booked_Numbers.FirstOrDefault(p => p.ID == MNP.BookedNumberId);
        //                if (ExternalNumber != null && (status == (int)MNPStatus.FailedToSubmit || status == (int)MNPStatus.Rejected))
        //                {
        //                    ExternalNumber.ReservationStatus = (int)ReservationType.MNPRejected;
        //                    ExternalNumber.CancelReservationTime = DateTime.Now;
        //                }
        //                if (status == (int)MNPStatus.Submitted)
        //                {
        //                    HttpClientContext.Add("ResponseCode", "1000");
        //                }
        //                MNP.Status = (byte)status;
        //                HttpClientContext.Add("uniqueDeviceId", email);

        //                if (status == (int)MNPStatus.Rejected || status == (int)MNPStatus.FailedToSubmit)
        //                {
        //                    AddHomeScreenNotification((int)eHomeNotification.MNPRejected, reg.Email, DateTime.Now, null);
        //                }
        //                else if (status == (int)MNPStatus.Approved)
        //                {
        //                    AddHomeScreenNotification((int)eHomeNotification.MNPApproved, reg.Email, DateTime.Now, null);
        //                }
        //                db.SaveChanges();
        //                return true;
        //            }
        //        }
        //    }
        //    return false;
        //}

        //public List<CreditCardIDAndMSISDN> GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    List<CreditCardIDAndMSISDN> list = new List<CreditCardIDAndMSISDN>();
        //    List<string> MSISDNsList = new List<string>();
        //    MSISDNs.ForEach(p =>
        //    {
        //        if (!string.IsNullOrEmpty(p))
        //        {
        //            if (p.StartsWith("0")) p = p.Remove(0, 1);
        //            if (!p.StartsWith(COUNTRY_CODE)) p = COUNTRY_CODE + p;
        //            MSISDNsList.Add(p);
        //        }
        //    });
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<Booked_Numbers> results = db.Booked_Numbers.OrderByDescending(p => p.ID).Where(p => MSISDNsList.Contains(p.BookedNumber) && p.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" && p.BookingStatus == 1 && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.Termination)).Distinct().ToList();
        //        List<int?> RegIDs = new List<int?>();

        //        results.ForEach(p =>
        //        {
        //            RegIDs.Add(p.RegId);
        //        });

        //        if (results != null)
        //        {
        //            List<UserCreditCard> CreditCards = db.UserCreditCard.Where(p => RegIDs.Contains(p.RegID) && p.IsActive).Distinct().ToList();
        //            if (CreditCards != null)
        //            {
        //                foreach (UserCreditCard item in CreditCards)
        //                {
        //                    list.Add(new CreditCardIDAndMSISDN { CreditCardID = item.CreditID, MSISDN = results.FirstOrDefault(p => p.RegId == item.RegID).BookedNumber });
        //                }
        //            }
        //        }
        //    }
        //    return list;
        //}

        //public List<CreditCardIDAndMSISDN> GetCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    List<CreditCardIDAndMSISDN> list = new List<CreditCardIDAndMSISDN>();
        //    List<string> MSISDNsList = new List<string>();
        //    MSISDNs.ForEach(p =>
        //    {
        //        if (!string.IsNullOrEmpty(p))
        //        {
        //            if (p.StartsWith("0")) p = p.Remove(0, 1);
        //            if (!p.StartsWith(COUNTRY_CODE)) p = COUNTRY_CODE + p;
        //            MSISDNsList.Add(p);
        //        }
        //    });
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<Booked_Numbers> results = db.Booked_Numbers.OrderByDescending(p => p.ID).Where(p => MSISDNsList.Contains(p.BookedNumber) && p.Email != "DC58BCCFFAE04B1DA89E76E05BAA54A2" && p.BookingStatus == 1 && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.Termination)).DistinctBy(x => x.BookedNumber).ToList();
        //        List<int?> RegIDs = new List<int?>();

        //        results.ForEach(p =>
        //        {
        //            RegIDs.Add(p.RegId);
        //        });

        //        if (results != null)
        //        {
        //            List<UserCreditCard> CreditCards = db.UserCreditCard.Where(p => RegIDs.Contains(p.RegID)).ToList();
        //            if (CreditCards != null)
        //            {
        //                foreach (UserCreditCard item in CreditCards)
        //                {
        //                    list.Add(new CreditCardIDAndMSISDN { CreditCardID = item.CreditID, MSISDN = results.FirstOrDefault(p => p.RegId == item.RegID).BookedNumber });
        //                }
        //            }
        //        }
        //    }
        //    return list;
        //}

        ///// <summary>
        ///// Getting a credit cards ids by emails
        ///// </summary>
        ///// <param name="emails">Emails for searching</param>
        ///// <returns></returns>
        //public List<CreditCardIDAndEmail> GetCreditCardIDsByEmails(List<string> emails)
        //{
        //    if (emails == null || !emails.Any())
        //    {
        //        return new List<CreditCardIDAndEmail>();
        //    }
        //    emails = emails.Where(Helpers.IsValidEmailAddress).Select(e => e.ToLower()).ToList();
        //    if (!emails.Any())
        //    {
        //        return new List<CreditCardIDAndEmail>();
        //    }
        //    using (var db = new WSCEntities())
        //    {
        //        var creditCardIDsWithEmails =
        //            (from registration in db.Registration
        //             join userCredit in db.UserCreditCard on registration.ID equals userCredit.RegID
        //             where emails.Contains(registration.Email.ToLower())
        //             select new CreditCardIDAndEmail
        //             {
        //                 CreditCardID = userCredit.CreditID,
        //                 Email = registration.Email
        //             }).ToList();
        //        return creditCardIDsWithEmails;
        //    }
        //}

        //public string DeepLinkingGeneratorById(int operationId, string email, out int responseCode)
        //{
        //    string Url = string.Empty;
        //    bool flag = false;
        //    int regId = 0;
        //    string verficationCode = string.Empty;
        //    string BookedNumber = string.Empty;
        //    Registration user = null;
        //    DataContact.DealerAppOnboarding.booleanResult booleanResult = new DataContact.DealerAppOnboarding.booleanResult();

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        #region ---------Getting User Details----------
        //        if (!string.IsNullOrEmpty(email))
        //        {
        //            user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.IsActive);
        //            if (user.IsEmailVerified)
        //            {
        //                responseCode = (int)ResponseCode.Success;
        //            }
        //        }
        //        else
        //        {

        //            responseCode = (int)ResponseCode.NotRegisteredInWSC;

        //        }
        //        regId = user.ID;
        //        #endregion ---------Getting User Details----------

        //        #region --------- Check Is User Blocked ----------

        //        int blockDurationInMin = 0;
        //        if (Core.Utilites.CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendVerificationCode, out blockDurationInMin))
        //        {

        //            responseCode = (int)ResponseCode.Blocked;
        //        }

        //        #endregion --------- Check Is User Blocked ----------

        //        #region --------- Generate verficationCode ----------

        //        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.VerificationCode);
        //        if (ExistVerification != null)
        //            verficationCode = ExistVerification.Code;
        //        else
        //        {
        //            verficationCode = CommonUtilites.GeneratePin();
        //            //ADD RECORD TO VERFICATION TABLE
        //            Verification verficationTbl = (new Verification
        //            {
        //                RegID = regId,
        //                Code = verficationCode,
        //                CodeDateTime = DateTime.Now,
        //                MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.VerificationCode,
        //                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //                Status = 1
        //            });
        //            db.Verification.Add(verficationTbl);
        //            db.SaveChanges();
        //        }

        //        #endregion --------- Generate verficationCode ----------


        //        #region Pin Generation

        //        DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
        //        List<@params> param = new List<@params>();
        //        HttpClientContext.Add("uniqueDeviceId", email);
        //        param.Add(new @params { key = "email", value = email });
        //        param.Add(new @params { key = "code", value = verficationCode });

        //        #endregion


        //        var deeplinkparam = db.DeepLinkingParams.FirstOrDefault(x => x.ID == operationId);
        //        if (deeplinkparam != null)
        //        {
        //            if (!string.IsNullOrEmpty(deeplinkparam.URL))
        //            {
        //                Url = deeplinkparam.URL;
        //                flag = true;
        //            }
        //            else
        //            {
        //                for (int i = 0; i < 9; i++)
        //                {
        //                    if (flag == false)
        //                    {
        //                        try
        //                        {
        //                            Url = deepLinkingGeneration.GetDeepLinking(deeplinkparam.screenName, deeplinkparam.operationType, param);
        //                            flag = true;
        //                        }
        //                        catch
        //                        {
        //                            flag = false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        break;
        //                    }
        //                }
        //            }
        //        }


        //        if (flag)
        //        {
        //            responseCode = 0;
        //            return Url;
        //        }
        //        else
        //        {
        //            responseCode = -1;
        //            return Url;
        //        }
        //    }
        //}

        //public List<CreditCardIDAndMSISDN> GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    List<CreditCardIDAndMSISDN> list = new List<CreditCardIDAndMSISDN>();
        //    List<int?> RegIDs = new List<int?>();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        CreditCardIDs = CreditCardIDs.Where(p => p != 0).ToList();
        //        List<UserCreditCard> crediCards = db.UserCreditCard.Where(p => CreditCardIDs.Contains(p.CreditID)).ToList();

        //        crediCards.ForEach(p =>
        //        {
        //            RegIDs.Add(p.RegID);
        //        });

        //        if (crediCards != null)
        //        {
        //            List<Booked_Numbers> Numbers = db.Booked_Numbers.Where(p => RegIDs.Contains(p.RegId)).Distinct().ToList();
        //            if (Numbers != null)
        //            {
        //                foreach (Booked_Numbers item in Numbers)
        //                {
        //                    list.Add(new CreditCardIDAndMSISDN { CreditCardID = crediCards.FirstOrDefault(p => p.RegID == item.RegId).CreditID, MSISDN = item.BookedNumber });
        //                }
        //            }
        //        }
        //    }
        //    return list;
        //}

        //public List<CreditCardIDAndMSISDN> GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    List<CreditCardIDAndMSISDN> list = new List<CreditCardIDAndMSISDN>();
        //    List<int?> RegIDs = new List<int?>();
        //    string msisdn = string.Empty;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        CreditCardIDs = CreditCardIDs.Where(p => p != 0).ToList();
        //        List<UserCreditCard> crediCards = db.UserCreditCard.Where(p => CreditCardIDs.Contains(p.CreditID)).DistinctBy(x => x.CreditID).ToList();

        //        crediCards.ForEach(p =>
        //        {
        //            RegIDs.Add(p.RegID);
        //        });

        //        if (crediCards != null)
        //        {
        //            List<Booked_Numbers> Numbers = db.Booked_Numbers.Where(p => RegIDs.Contains(p.RegId)).ToList();
        //            if (Numbers != null)
        //            {
        //                foreach (UserCreditCard item in crediCards)
        //                {
        //                    list.Add(new CreditCardIDAndMSISDN { CreditCardID = item.CreditID, MSISDN = Numbers.OrderBy(x => x.ReservationStatus).FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.Termination) && x.RegId == item.RegID)?.BookedNumber ?? "" });
        //                }
        //            }
        //        }
        //    }
        //    return list;
        //}

        //public bool SIMActivated(string MSISDN, string IMSI, string dealerCode, out int code)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var deliveryrequest = db.DeliveryRequest.OrderByDescending(x => x.RequestDateTime).FirstOrDefault(x => x.Booked_Numbers.BookedNumber == MSISDN && x.CourierID == (int)CourierType.Carry);

        //        if (deliveryrequest != null)
        //        {
        //            using (Core.DeliveryCommunicator.DeliveryCommunicatorClient Client = new Core.DeliveryCommunicator.DeliveryCommunicatorClient())
        //            {
        //                var trackinformation = Client.GetTrackInformation(deliveryrequest.CareemBookingID, deliveryrequest.RegID);

        //                if ((trackinformation != null && trackinformation.status != null && (trackinformation.status.ToLower() == "driver_here" || trackinformation.status.ToLower() == "trip_ended")))
        //                {
        //                    var activateorder = Client.ActivateOrder(deliveryrequest.CareemBookingID, IMSI, "0", deliveryrequest.RegID);

        //                    if (string.IsNullOrEmpty(activateorder.code))
        //                    {
        //                        code = 0;
        //                        return true;
        //                    }
        //                    else
        //                    {
        //                        code = -1;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    code = -1;
        //                    return false;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            code = 0;
        //            return true;
        //        }
        //    }
        //}

        //public bool UpdatePromoCode(int promoCodeId)
        //{
        //    if (promoCodeId != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == promoCodeId);
        //            if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
        //            {
        //                if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
        //                {
        //                    promoCode.Status = 1;
        //                    db.SaveChanges();
        //                    return true;
        //                }
        //                return true;
        //            }
        //            return false;
        //        }
        //    }
        //    return true;
        //}

        //public bool CancelCommitedNumber(string MSISDN, out int responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit));
        //        if (number != null)
        //        {
        //            int unReserveNumber = NumberBookingAPIs.UnReserveNumber(number.BookedNumber);
        //            if (unReserveNumber == 0)
        //            {
        //                try
        //                {
        //                    var MNPnumber = db.Booked_Numbers.FirstOrDefault(x => x.MNPReferenceId == number.ID);
        //                    if (MNPnumber != null)
        //                    {
        //                        MNPnumber.ReservationStatus = (int)ReservationType.cancel;
        //                    }
        //                    number.ReservationStatus = (int)ReservationType.cancel;
        //                    number.CancelReservationTime = DateTime.Now;
        //                    responseCode = 0;
        //                    UpdatePromoCode(number.PromotionID ?? 0);
        //                    db.SaveChanges();
        //                    return true;
        //                }
        //                catch (Exception ex)
        //                {
        //                    LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                    responseCode = -2;
        //                    return true;
        //                }
        //            }
        //            else
        //            {
        //                responseCode = -2;
        //                return true;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -1;
        //            return true;
        //        }
        //    }
        //}

        ////private Promotion GetPromotionEquation(PromoDiscount promoDiscount)
        ////{
        ////    PlanServices.PromotionEquation promotionequation = null;
        ////    Promotion promotion = new Promotion();
        ////    switch (promoDiscount.DiscountTypeID)
        ////    {
        ////        case (int)DataContact.DealerAppOnboarding.PromoDiscountType.RefererCode:
        ////            promotion.Type = promoDiscount.Name;
        ////            promotion.Value = Convert.ToInt32(promoDiscount.PromotionPackID);
        ////            break;
        ////        case (int)DataContact.DealerAppOnboarding.PromoDiscountType.Recurring:
        ////            promotion.Type = promoDiscount.Name;
        ////            promotion.Value = Convert.ToInt32(promoDiscount.PromotionPackID);
        ////            break;
        ////        case (int)DataContact.DealerAppOnboarding.PromoDiscountType.AmountDiscount:
        ////            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        ////            {
        ////                var resultCode = client.GetPromotionEquation((int)promoDiscount.PricingEquationID, out promotionequation);
        ////                if (promotionequation != null)
        ////                {
        ////                    if (resultCode.ErrorCode == "000")
        ////                    {
        ////                        switch (promotionequation.Type.ToLower())
        ////                        {
        ////                            case "percentage":
        ////                                promotion.Type = DataContact.DealerAppOnboarding.PromotionType.DiscountEquation.ToString();
        ////                                break;
        ////                            case "fixedamount":
        ////                                promotion.Type = DataContact.DealerAppOnboarding.PromotionType.DiscountEquation.ToString();
        ////                                break;
        ////                            default:
        ////                                promotion.Type = DataContact.DealerAppOnboarding.PromotionType.FreePlan.ToString();
        ////                                break;
        ////                        }
        ////                        promotion.Value = (int)promoDiscount.PricingEquationID;
        ////                    }
        ////                }
        ////                else
        ////                {
        ////                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        ////                }
        ////            }
        ////            break;
        ////    }
        ////    return promotion;
        ////}

        //public GetDeiveryInfoResponse GetDeiveryInfomation(string email, out int responseCode)
        //{
        //    GetDeiveryInfoResponse getDeiveryInfoResponse = new GetDeiveryInfoResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (user == null)
        //        {
        //            responseCode = -1;//email doesn't exist
        //            return getDeiveryInfoResponse;
        //        }
        //        List<DataAccess.DeliveryRequest> AllUserDelivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).Where(p => p.RegID == user.ID).Take(NumberOfDeliveryRequest).ToList();
        //        getDeiveryInfoResponse.GetDeiveryInfo = new List<GetDeiveryInfo>();
        //        foreach (DataAccess.DeliveryRequest item in AllUserDelivery)
        //        {
        //            GetDeiveryInfo DeliveryInfo = new GetDeiveryInfo();
        //            DeliveryInfo.NavigationInstruction = item.NavigationInstructions + " -  https://www.google.com/maps/place/" + item.Latitude + "," + item.Longitude;
        //            DeliveryInfo.CourierId = item.CareemBookingID;
        //            DeliveryInfo.CustomerCancellationReason = item.CustomerCancelationReason;
        //            DeliveryInfo.CustomerCancellationTime = item.CustomerCancelationTime.HasValue ? item.CustomerCancelationTime.ToString() : string.Empty;
        //            DeliveryInfo.CustomerLatitude = item.Latitude;
        //            DeliveryInfo.CustomerLongitude = item.Longitude;
        //            DeliveryInfo.CustomerName = item.CustomerName;
        //            DeliveryInfo.CustomerMobileNumber = item.MobileNumber;
        //            //DeliveryInfo.TripEndDate = item.TripEndedDateTime.HasValue ? item.TripEndedDateTime.ToString() : string.Empty;
        //            DeliveryInfo.DriverCancellationReason = item.DriverCancelationReason;
        //            DeliveryInfo.DriverCancellationTime = item.DriverCancelationTime.HasValue ? item.DriverCancelationTime.ToString() : string.Empty;
        //            DeliveryInfo.DriverName = item.DriverName;
        //            DeliveryInfo.DeriverAssignTime = item.DriverAssignDateTime.HasValue ? item.DriverAssignDateTime.ToString() : string.Empty;
        //            //DeliveryInfo.DriverComingTime = item.DriverComingDateTime.HasValue ? item.DriverComingDateTime.ToString() : string.Empty;
        //            //DeliveryInfo.DriverHereTime = item.DriverHereDateTime.HasValue ? item.DriverHereDateTime.ToString() : string.Empty;
        //            DeliveryInfo.DriverURL = item.DriverImageURL;
        //            DeliveryInfo.RequestDatetime = item.RequestDateTime.ToString();
        //            DeliveryInfo.PlateNumber = item.VehiclePlateNumber;
        //            //DeliveryInfo.DriverArrivingETA = item.DriverArrivingETA.HasValue ? item.DriverArrivingETA.ToString() : string.Empty;
        //            DeliveryInfo.DeliveryRequestType = item.OperationType != null ? Enum.GetName(typeof(Core.Utilites.OperationType), item.OperationType.HasValue ? item.OperationType.Value : (int)Core.Utilites.OperationType.ActivationSIM) : string.Empty;
        //            DeliveryInfo.CourierPartner = (item.CourierID != null ? Enum.GetName(typeof(CourierType), item.CourierID.HasValue ? item.CourierID.Value : (int)CourierType.Carry) : string.Empty) == "Carry" ? "Shipa" : item.CourierID != null ? Enum.GetName(typeof(CourierType), item.CourierID.HasValue ? item.CourierID.Value : (int)CourierType.Carry) : string.Empty;

        //            List<DataAccess.DeliveryRequestTracking> statuses = item.DeliveryRequestTracking.ToList();
        //            //DeliveryInfo.DeriverAssignTime = statuses.FirstOrDefault(p => p.Status == "DRIVER_HERE")?.DateTime.ToString() ?? string.Empty;
        //            DeliveryInfo.DriverComingTime = statuses.FirstOrDefault(p => p.Status == "DRIVER_COMING")?.DateTime.ToString() ?? string.Empty;
        //            DeliveryInfo.DriverHereTime = statuses.FirstOrDefault(p => p.Status == "DRIVER_HERE")?.DateTime.ToString() ?? string.Empty;
        //            DeliveryInfo.TripEndDate = statuses.FirstOrDefault(p => p.Status == "TRIP_ENDED")?.DateTime.ToString() ?? string.Empty;


        //            DataAccess.DeliveryRequestTracking DeliveryTrackingStatus = statuses.OrderByDescending(p => p.DateTime).FirstOrDefault();//db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == item.CareemBookingID);
        //            if (DeliveryTrackingStatus != null)
        //            {
        //                DeliveryInfo.CurrentDeliveryStatus = DeliveryTrackingStatus.Status;
        //                DeliveryInfo.CurrentDriverETA = DeliveryTrackingStatus.ETA;
        //                DeliveryInfo.DriverLongitude = DeliveryTrackingStatus.Longitude;
        //                DeliveryInfo.DriverLatitude = DeliveryTrackingStatus.Latitude;
        //                DeliveryInfo.DriverArrivingETA = double.Parse(DeliveryTrackingStatus.ETA) != -1 ? DateTime.Now.AddSeconds(double.Parse(DeliveryTrackingStatus.ETA)).ToString() : string.Empty;
        //            }

        //            if (!string.IsNullOrWhiteSpace(item.CustomerCancelationReason))
        //                DeliveryInfo.CurrentDeliveryStatus = "CANCELED_BY_CUSTOMER";
        //            else if (DeliveryInfo.CurrentDeliveryStatus == "CANCELED")
        //                DeliveryInfo.CurrentDeliveryStatus = "CANCELED_BY_DRIVER";

        //            getDeiveryInfoResponse.GetDeiveryInfo.Add(DeliveryInfo);
        //        }
        //        responseCode = 0;
        //        return getDeiveryInfoResponse;
        //    }
        //}

        //public bool ExtendInitialNumberToChange(string email, out int responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (user != null)
        //        {
        //            int regId = user.ID;
        //            Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.InitialToChangeNumber);
        //            if (number != null)
        //            {
        //                number.BookingExpiryDate = DateTime.Now.AddDays(ExtendInitialNumberToChangeInDays);
        //                number.IsExtended = true;
        //                number.ExtendReservationTime = DateTime.Now;
        //                db.SaveChanges();
        //                responseCode = 0;
        //                return true;
        //            }
        //            responseCode = -2;// No Reserve Number To Change
        //        }
        //        else
        //        {
        //            responseCode = -1;//InvalidEmail
        //        }
        //    }
        //    return false;
        //}

        //public bool TerminationAccount(string email, out int responseCode, string terminationReason = "")
        //{
        //    using (var db = new WSCEntities())
        //    {
        //        var registration = db.Registration.FirstOrDefault(x => x.Email == email);
        //        if (registration == null)
        //        {
        //            responseCode = -1;
        //            return false;
        //        }
        //        var bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.commit).ToList();
        //        if (bookedNumbers != null && bookedNumbers.Any())
        //        {
        //            foreach (var bookedNumber in bookedNumbers)
        //            {
        //                if (bookedNumber.BookingStatus == 1)
        //                {
        //                    var casService = new Core.Integration.CAS_ServicesIntegration();
        //                    var terminateCustomerResponse = casService.TerminateCustomer(bookedNumber.BookedNumber);
        //                    if (terminateCustomerResponse == null || string.IsNullOrEmpty(terminateCustomerResponse.Code) || terminateCustomerResponse.Code != "0")
        //                    {
        //                        responseCode = -2;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {

        //                    CancelCommitedNumber(bookedNumber.BookedNumber, out responseCode);
        //                }
        //            }
        //        }
        //        registration.IsActive = false;
        //        registration.TerminationDate = DateTime.Now;
        //        registration.AccountStatus = (int)AccountStatus.Terminated;
        //        registration.TerminationReason = terminationReason;

        //        var userCreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == registration.ID && x.IsActive);
        //        if (userCreditcard != null)
        //        {
        //            userCreditcard.IsActive = false;
        //        }
        //        db.SaveChanges();
        //        CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
        //        CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
        //        CRMWrapper.DeleteCustomer(new DeleteCustomerRequest { contactid = registration?.CustomerID ?? "" });
        //        responseCode = 0;
        //        return true;
        //    }
        //}

        //public List<TerminationResult> TerminationAccounts(List<AccountDetails> accounts)
        //{
        //    List<TerminationResult> Results = new List<TerminationResult>();
        //    int responseCode = 0;
        //    bool firstMatch = false;
        //    using (var db = new WSCEntities())
        //    {
        //        foreach (var account in accounts)
        //        {
        //            var registration = db.Registration.FirstOrDefault(x => x.Email == account.Email);
        //            if (registration == null)
        //            {
        //                Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result });
        //                continue;
        //            }
        //            var bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.commit).ToList();
        //            if (bookedNumbers != null && bookedNumbers.Any())
        //            {
        //                foreach (var bookedNumber in bookedNumbers)
        //                {
        //                    if (bookedNumber.BookingStatus == 1)
        //                    {
        //                        var casService = new Core.Integration.CAS_ServicesIntegration();
        //                        var terminateCustomerResponse = casService.TerminateCustomer(bookedNumber.BookedNumber);
        //                        if (terminateCustomerResponse == null || string.IsNullOrEmpty(terminateCustomerResponse.Code) || terminateCustomerResponse.Code != "0")
        //                        {
        //                            Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.ActiveNumberWasNotTerminated].Result });
        //                            firstMatch = true;
        //                            break;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        CancelCommitedNumber(bookedNumber.BookedNumber, out responseCode);
        //                    }
        //                }
        //                if (firstMatch)
        //                {
        //                    continue;
        //                }
        //            }
        //            registration.IsActive = false;
        //            registration.TerminationDate = DateTime.Now;
        //            registration.AccountStatus = (int)AccountStatus.Terminated;
        //            registration.TerminationReason = account.TerminationReason;
        //            var userCreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == registration.ID && x.IsActive);
        //            if (userCreditcard != null)
        //            {
        //                userCreditcard.IsActive = false;
        //            }
        //            db.SaveChanges();
        //            CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
        //            CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
        //            CRMWrapper.DeleteCustomer(new DeleteCustomerRequest { contactid = registration?.CustomerID ?? "" });
        //            Results.Add(new TerminationResult { Email = account.Email, Response = (new ValidationMsg())[ResponseCode.Success].Result });
        //        }
        //        return Results;
        //    }
        //}

        //public GetOngoingDeliveryResponse GetOngoingDeliveryData()
        //{
        //    GetOngoingDeliveryResponse response = new GetOngoingDeliveryResponse();

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<DataAccess.DeliveryRequest> DeliveryRequest = db.DeliveryRequest.Where(p => p.RequestStatus == 3 && p.ClosedDateTime == null).ToList();
        //        foreach (DataAccess.DeliveryRequest item in DeliveryRequest.Where(p => p.RequestDateTime.AddHours(goingDeliveryDataInHours) > DateTime.Now))
        //        {
        //            List<DataAccess.DeliveryRequestTracking> statuses = item.DeliveryRequestTracking.OrderByDescending(p => p.DateTime).ToList();
        //            DataAccess.DeliveryRequestTracking LaststatusUpdated = statuses.FirstOrDefault();
        //            if (LaststatusUpdated != null)
        //            {
        //                if (!(LaststatusUpdated.Status == DeliverBookingStatus.CANCELED.ToString().ToLower() || LaststatusUpdated.Status == DeliverBookingStatus.TRIP_ENDED.ToString().ToLower() || LaststatusUpdated.Status == DeliverBookingStatus.REJECTED_DUE_TO_BLACK_OUT.ToString().ToLower() || LaststatusUpdated.Status == DeliverBookingStatus.REJECTED_DUE_TO_CAPACITY.ToString().ToLower() || LaststatusUpdated.Status == DeliverBookingStatus.REJECTED_DUE_TO_NO_DRIVERS.ToString().ToLower()))
        //                {
        //                    Core.Utilites.OperationType peration = item.OperationType.HasValue ? (Core.Utilites.OperationType)item.OperationType.Value : Core.Utilites.OperationType.ActivationSIM;
        //                    string bookedNumber = string.Empty;
        //                    Booked_Numbers number = item.Registration.Booked_Numbers.FirstOrDefault(p => p.RegId == item.RegID && p.ReservationStatus == 3);
        //                    if (number != null)
        //                    {
        //                        bookedNumber = number.BookedNumber;
        //                    }
        //                    OngoingDriverDetails driverDetails = new OngoingDriverDetails() { CurrentLocation = new Location() { Latitude = LaststatusUpdated.Latitude, Longtiude = LaststatusUpdated.Longitude }, ETA = Convert.ToInt32(LaststatusUpdated.ETA), Name = item.DriverName, PhoneNumber = item.DriverPhoneNumber, VehicleColor = item.VehicleColor, VehicleMake = item.VehicleMake, VehicleModel = item.VehicleModel, VehiclePlateNumber = item.VehiclePlateNumber };
        //                    OngoingCustomerDetails CustomerDetails = new OngoingCustomerDetails() { RequestLocation = new Location() { Latitude = item.Latitude, Longtiude = item.Longitude }, CustomerID = item.CustomerID, Name = item.CustomerName, NavigationInstructions = item.NavigationInstructions, PhoneNumber = item.MobileNumber, Email = item.Registration.Email };
        //                    response.OngoingDeliverys.Add(new OngoingDelivery() { CourierOrderID = item.CareemBookingID, BookedNumber = bookedNumber, Operation = peration.ToString(), MinutesSinceRequested = Convert.ToInt32(DateTime.Now.Subtract(item.RequestDateTime).TotalMinutes), DriverInfo = driverDetails, CustomerInfo = CustomerDetails });
        //                }
        //            }
        //        }
        //        return response;
        //    }
        //}



        //public int CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        //{
        //    int result = 0;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
        //        if (user != null)
        //        {
        //            if (user.ScheduledActionDate != null)
        //            {
        //                if (user.ScheduledActionDate < DateTime.Now)
        //                {
        //                    result = 0;
        //                }
        //                ScheduleHistory schedulehistory = new ScheduleHistory()
        //                {
        //                    Action = eScheduledActionHistory.CancelHibernation.ToString(),
        //                    DateTime = DateTime.Now,
        //                    RegId = user.ID
        //                };
        //                db.ScheduleHistory.Add(schedulehistory);
        //                user.IsPlanPaused = false;
        //                user.ScheduledActionDate = null;
        //                db.SaveChanges();
        //                result = 0;
        //            }
        //        }
        //        else
        //        {
        //            result = -2;//email not exist
        //        }

        //    }
        //    return result;
        //}

        ////public bool UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest, out int responseCode)
        ////{
        ////    using (WSCEntities db = new WSCEntities())
        ////    {
        ////        CustomerIdUpdate CustomerId = db.CustomerIdUpdate.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.DocumentReferencesID == updateIDRequest.refernceCode);
        ////        if (CustomerId != null)
        ////        {
        ////            RegistrationHomeScreenNotification Notification = db.RegistrationHomeScreenNotification.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == CustomerId.RegID && (p.HSNID == (int)eHomeNotification.IdApproved || p.HSNID == (int)eHomeNotification.IdUnderReview || p.HSNID == (int)eHomeNotification.IdRejected || p.HSNID == (int)eHomeNotification.IdExpired || p.HSNID == (int)eHomeNotification.IDAboutToExpire));
        ////            CustomerId.ReviewActionDate = updateIDRequest.ActionDate;
        ////            CustomerId.ReviewAction = (int)updateIDRequest.Action;
        ////            CustomerId.ShowActionStripeUntil = DateTime.Now.AddDays(1);
        ////            CustomerId.ReviewEndDate = DateTime.Now;

        ////            HomeScreenNotification homeScreenNotification = new HomeScreenNotification();
        ////            if (updateIDRequest.Action == eReviewType.Approved)
        ////            {
        ////                homeScreenNotification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.IdApproved);
        ////                Notification.HomeScreenNotification = homeScreenNotification;
        ////                HttpClientContext.Add("ResponseCode", "9");
        ////            }
        ////            else if (updateIDRequest.Action == eReviewType.Rejected)
        ////            {
        ////                homeScreenNotification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.IdRejected);
        ////                Notification.HomeScreenNotification = homeScreenNotification;
        ////                HttpClientContext.Add("ResponseCode", "10");
        ////            }
        ////            else if (updateIDRequest.Action == eReviewType.Expired)
        ////            {
        ////                homeScreenNotification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.IdExpired);
        ////                Notification.HomeScreenNotification = homeScreenNotification;
        ////            }
        ////            string email = string.Empty;
        ////            Registration user = db.Registration.FirstOrDefault(p => p.ID == CustomerId.RegID);
        ////            if (user != null)
        ////            {
        ////                HttpClientContext.Add("uniqueDeviceId", user.Email);
        ////            }
        ////            Notification.ValidUntil = DateTime.Now.AddHours(homeScreenNotification.ValidUntilInHours.Value);
        ////            Notification.ActiveOn = DateTime.Now;
        ////            Notification.StatusId = (int)eHomeNotificationStatusId.Visible;

        ////            db.SaveChanges();
        ////            RegistrationHomeScreenNotification UnderReviewNotification = db.RegistrationHomeScreenNotification.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == CustomerId.RegID && p.HSNID == (int)eHomeNotification.IdUnderReview && p.ValidUntil > DateTime.Now);
        ////            if (UnderReviewNotification != null)
        ////            {
        ////                UnderReviewNotification.ActiveOn = DateTime.Now.AddDays(-1);
        ////                UnderReviewNotification.ValidUntil = DateTime.Now;
        ////                db.SaveChanges();
        ////            }
        ////            responseCode = 0;
        ////            return true;
        ////        }
        ////        responseCode = 1;//document doesn't exist
        ////        return false;
        ////    }
        ////}

        ///// <summary>
        ///// Add Notification in the home screen 
        ///// </summary>
        ///// <param name="notificationId">Notification Id</param>
        ///// <param name="email">User email</param>
        ///// <returns></returns>
        //public bool AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
        //        if (user != null && db.HomeScreenNotification.Any(p => p.ID == notificationId))
        //        {
        //            HomeScreenNotification notification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == notificationId);
        //            if (notification == null)
        //            {
        //                return false;
        //            }
        //            CommonUtilites.HomeNotificationStatusId(user.ID, notification.DependNotificationIDs, notification.ID);
        //            RegistrationHomeScreenNotification obj = new RegistrationHomeScreenNotification
        //            {
        //                ActiveOn = startDate,
        //                IsDissmissed = false,
        //                RegID = user.ID,
        //                ValidUntil = endDate ?? startDate.AddHours(notification.ValidUntilInHours.Value),
        //                HSNID = notificationId,
        //            };

        //            db.RegistrationHomeScreenNotification.Add(obj);
        //            db.SaveChanges();
        //        }
        //        return true;
        //    }
        //}

        //private SizeType GetSizeType(double byteCount)
        //{
        //    SizeType data = new SizeType() { Type = "GB", Size = 0 };
        //    data.Size = byteCount;
        //    data.Type = "bytes";
        //    return data;
        //}

        //public List<UsageHistory> GetUsageHistorySummary(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    List<int> DataSocialServiceIDs = SocialServiceIDs.Split(',').Select(int.Parse).ToList();
        //    History GetDWHData = new History();
        //    GetDWHData.Data = new List<GetDataUsage_Result>();
        //    GetDWHData.InitCalls = new List<GetInternationalCalls_Result>();
        //    GetDWHData.InitSMSs = new List<GetInternationalSMS_Result>();
        //    GetDWHData.LocalCalls = new List<GetLocalCalls_Result>();
        //    GetDWHData.LocalSMSs = new List<GetNationalSMS_Result>();
        //    GetDWHData.RoamData = new List<GetRoamingDataUsage_Result>();
        //    GetDWHData.RoamInCalls = new List<GetRoamInCalls_Result>();
        //    GetDWHData.RoamOutCalls = new List<GetRoamOutCalls_Result>();
        //    GetDWHData.RoamSMSs = new List<GetRoamingSMS_Result>();

        //    var task1 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task2 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task3 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task4 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task5 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task6 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task7 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task8 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task9 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });

        //    System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] { task1, task2, task3, task4, task5, task6, task7, task8, task9 });

        //    List<UsageHistory> usageHistory = new List<UsageHistory>();
        //    List<LP.WSC.DataAccess.PlanType> planType = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        planType = db.PlanType.ToList();
        //    }

        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.LocalCalls.Sum(p => p.duration).Value,
        //        Amount = GetDWHData.LocalCalls.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.InitCalls.Sum(p => p.duration).Value,
        //        Amount = GetDWHData.InitCalls.Sum(p => p.amount).Value

        //    });

        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.RoamOutCalls.Sum(p => p.duration).Value,
        //        Amount = GetDWHData.RoamOutCalls.Sum(p => p.amount).Value
        //    });

        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.RoamInCalls.Sum(p => p.duration).Value,
        //        Amount = GetDWHData.RoamInCalls.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.LocalSMSs.Count,
        //        Amount = GetDWHData.LocalSMSs.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.InitSMSs.Count,
        //        Amount = GetDWHData.InitSMSs.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.RoamSMSs.Count,
        //        Amount = GetDWHData.RoamSMSs.Sum(p => p.amount).Value
        //    });

        //    SizeType data = GetSizeType(Convert.ToDouble(GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
        //        Unit = data.Type,
        //        Value = data.Size,
        //        Amount = GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.amount).Value
        //    });
        //    SizeType dataSocial = GetSizeType(Convert.ToDouble(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
        //        Unit = dataSocial.Type,
        //        Value = dataSocial.Size,
        //        Amount = GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.amount).Value
        //    });
        //    SizeType dataRoam = GetSizeType(Convert.ToDouble(GetDWHData.RoamData.Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
        //        Unit = dataRoam.Type,
        //        Value = dataRoam.Size,
        //        Amount = GetDWHData.RoamData.Sum(p => p.amount).Value
        //    });
        //    return usageHistory;
        //}

        //public List<UsageHistory> GetUsageHistorySummaryForPayAsYouGo(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    List<int> DataSocialServiceIDs = SocialServiceIDs.Split(',').Select(int.Parse).ToList();
        //    History GetDWHData = new History();
        //    GetDWHData.Data = new List<GetDataUsage_Result>();
        //    GetDWHData.InitCalls = new List<GetInternationalCalls_Result>();
        //    GetDWHData.InitSMSs = new List<GetInternationalSMS_Result>();
        //    GetDWHData.LocalCalls = new List<GetLocalCalls_Result>();
        //    GetDWHData.LocalSMSs = new List<GetNationalSMS_Result>();
        //    GetDWHData.RoamData = new List<GetRoamingDataUsage_Result>();
        //    GetDWHData.RoamInCalls = new List<GetRoamInCalls_Result>();
        //    GetDWHData.RoamOutCalls = new List<GetRoamOutCalls_Result>();
        //    GetDWHData.RoamSMSs = new List<GetRoamingSMS_Result>();

        //    var task1 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task2 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task3 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task4 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task5 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task6 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task7 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task8 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });
        //    var task9 = System.Threading.Tasks.Task.Factory.StartNew(() => { using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { GetDWHData.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", msisdn), new SqlParameter("fromDate", fromDate), new SqlParameter("toDate", toDate)).ToList(); } });

        //    System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] { task1, task2, task3, task4, task5, task6, task7, task8, task9 });

        //    List<UsageHistory> usageHistory = new List<UsageHistory>();
        //    List<LP.WSC.DataAccess.PlanType> planType = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        planType = db.PlanType.ToList();
        //    }

        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.LocalCalls.Where(p => p.amount > 0).Sum(p => p.duration).Value,
        //        Amount = GetDWHData.LocalCalls.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.InitCalls.Where(p => p.amount > 0).Sum(p => p.duration).Value,
        //        Amount = GetDWHData.InitCalls.Sum(p => p.amount).Value

        //    });

        //    usageHistory.Add(new UsageHistory()
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.RoamOutCalls.Where(p => p.amount > 0).Sum(p => p.duration).Value,
        //        Amount = GetDWHData.RoamOutCalls.Sum(p => p.amount).Value
        //    });

        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
        //        Unit = "milliseconds",
        //        Value = GetDWHData.RoamInCalls.Where(p => p.amount > 0).Sum(p => p.duration).Value,
        //        Amount = GetDWHData.RoamInCalls.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.LocalSMSs.Where(p => p.amount > 0).Count(),
        //        Amount = GetDWHData.LocalSMSs.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.InitSMSs.Where(p => p.amount > 0).Count(),
        //        Amount = GetDWHData.InitSMSs.Sum(p => p.amount).Value
        //    });
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
        //        Unit = "sms",
        //        Value = GetDWHData.RoamSMSs.Where(p => p.amount > 0).Count(),
        //        Amount = GetDWHData.RoamSMSs.Sum(p => p.amount).Value
        //    });

        //    SizeType data = GetSizeType(Convert.ToDouble(GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0) && p.amount > 0).Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
        //        Unit = data.Type,
        //        Value = data.Size,
        //        Amount = GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.amount).Value
        //    });
        //    SizeType dataSocial = GetSizeType(Convert.ToDouble(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0) && p.amount > 0).Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
        //        Unit = dataSocial.Type,
        //        Value = dataSocial.Size,
        //        Amount = GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.amount).Value
        //    });
        //    SizeType dataRoam = GetSizeType(Convert.ToDouble(GetDWHData.RoamData.Where(p => p.amount > 0).Sum(p => p.usedquota)));
        //    usageHistory.Add(new UsageHistory
        //    {
        //        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
        //        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
        //        Unit = dataRoam.Type,
        //        Value = dataRoam.Size,
        //        Amount = GetDWHData.RoamData.Sum(p => p.amount).Value
        //    });
        //    return usageHistory;
        //}

        //public PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate, out ResponseCode responseCode)
        //{
        //    responseCode = ResponseCode.Success;
        //    PaymentHistoryLogs response = new PaymentHistoryLogs();
        //    response.PaymentHistory = new List<DataContact.DealerAppOnboarding.PaymentHistory>();
        //    Core.wsPaymentGateWay.PaymentTransaction[] allPaymentTransactions;
        //    DataContact.DealerAppOnboarding.PaymentHistory PaymentHistoryObj = new DataContact.DealerAppOnboarding.PaymentHistory();
        //    double TotalAmount = _zero;
        //    string MSISDN = string.Empty;
        //    List<LP.WSC.DataAccess.PlanType> plantypes = new List<DataAccess.PlanType>();
        //    List<PlanServices.SubscriptionPaymentsHistory> SubscriptionHistory = new List<PlanServices.SubscriptionPaymentsHistory>();
        //    List<int> creditCardIDs = new List<int>();
        //    toDate = toDate.AddDays(1);
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        plantypes = db.PlanType.ToList();
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
        //        if (user == null)
        //        {
        //            responseCode = ResponseCode.YourEmailAlreadyTerminated;
        //            return response;
        //        }
        //        creditCardIDs = db.UserCreditCard.Where(p => p.RegID == user.ID).Select(x => x.CreditID).ToList();
        //        Booked_Numbers number = user.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
        //        MSISDN = number != null ? number.BookedNumber : string.Empty;
        //        using (PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs())
        //        {
        //            allPaymentTransactions = paymentgateway.GetPaymentTransactionsAllStatuses(creditCardIDs.ToArray(), user.ID.ToString(), fromDate, toDate).Where(p => p.PaymentStatus == Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed).ToArray();
        //        }
        //        #region Recharge and AutomaticRecharge
        //        foreach (Core.wsPaymentGateWay.PaymentTransaction item in allPaymentTransactions)
        //        {
        //            if (Convert.ToDouble(item.Amount) > _zero)
        //            {
        //                DataContact.DealerAppOnboarding.PaymentHistory paymentHistory = new DataContact.DealerAppOnboarding.PaymentHistory();
        //                paymentHistory.ServiceTypeDetails = null;
        //                paymentHistory.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.TransactionDateTime).ToUniversalTime().ToString()));
        //                paymentHistory.Amount = Convert.ToDouble(item.Amount);
        //                if (item.PaymentService == Core.wsPaymentGateWay.Services.OneTimeRecharge)
        //                {
        //                    paymentHistory.ServiceType = ePaymentMethodServiceType.Recharge.ToString();
        //                    paymentHistory.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
        //                    TotalAmount += Convert.ToDouble(item.Amount);
        //                }
        //                else if (item.PaymentService == Core.wsPaymentGateWay.Services.ThresholdRecharge)
        //                {
        //                    paymentHistory.Amount = Convert.ToDouble(item.Amount);
        //                    paymentHistory.PaymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard.ToString();
        //                    paymentHistory.ServiceType = ePaymentMethodServiceType.AutomaticRecharge.ToString();
        //                    TotalAmount += Convert.ToDouble(item.Amount);
        //                    paymentHistory.ServiceTypeDetails = null;
        //                }
        //                if (!string.IsNullOrEmpty(paymentHistory.ServiceType) && !string.IsNullOrEmpty(paymentHistory.PaymentMethod) && paymentHistory.ServiceTypeDetails.FirstOrDefault()?.Value != 0)
        //                    response.PaymentHistory.Add(paymentHistory);
        //            }
        //        }
        //        #endregion

        //        using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //        {
        //            PlanServices.ResultCode Result = client.GetSubscriptionsPaymentHistory(MSISDN, fromDate, toDate, out SubscriptionHistory);
        //            if (Result.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //            {
        //                SubscriptionHistory = SubscriptionHistory.Where(p => p.BalanceConsumption > _zero || p.CreditCardConsumption > _zero).ToList();
        //                foreach (PlanServices.SubscriptionPaymentsHistory item in SubscriptionHistory)
        //                {
        //                    string GroupingKey = Guid.NewGuid().ToString();
        //                    DataContact.DealerAppOnboarding.PaymentHistory paymentHistory = new DataContact.DealerAppOnboarding.PaymentHistory();
        //                    paymentHistory.ServiceType = ePaymentMethodServiceType.Plans.ToString();
        //                    paymentHistory.Datetime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(Convert.ToDateTime(item.PaymentDate).ToUniversalTime().ToString()));
        //                    TotalAmount = TotalAmount + Convert.ToDouble(item.BalanceConsumption + item.CreditCardConsumption);
        //                    paymentHistory.ServiceTypeDetails = new List<ServiceTypeDetails>();

        //                    foreach (PlanServices.Service service in item.Services)
        //                    {
        //                        ServiceTypeDetails serviceTypeDetails = new ServiceTypeDetails();
        //                        serviceTypeDetails.Name = service.CustomerServiceName;
        //                        serviceTypeDetails.Type = service.IsSocial ? plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name : (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();
        //                        serviceTypeDetails.Value = service.InitialValue;
        //                        serviceTypeDetails.Unit = service.MeasurementUnit.ToString();
        //                        if (service.InitialValue > _zero && service.MeasurementUnit.ToString().ToUpper() == "BYTES")
        //                        {
        //                            serviceTypeDetails.Value = GetSizeType(service.InitialValue).Size;
        //                            serviceTypeDetails.Unit = GetSizeType(service.InitialValue).Type;
        //                        }
        //                        paymentHistory.ServiceTypeDetails.Add(serviceTypeDetails);
        //                    }

        //                    if (item.Services.Count == 1 && (item.Action.ToLower() == SREPaymentActions.DirectSubscribe || item.Action.ToLower() == SREPaymentActions.Subscribe))
        //                    {
        //                        PlanServices.Service plan = item.Services.FirstOrDefault();
        //                        if (plan.IsBooster)
        //                        {
        //                            paymentHistory.ServiceType = ePaymentMethodServiceType.Booster.ToString();
        //                        }
        //                        else if (plan.ServiceType.ToString().ToLower().Contains("rom"))
        //                        {
        //                            paymentHistory.ServiceType = ePaymentMethodServiceType.Roaming.ToString();
        //                        }
        //                        if (item.BalanceConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
        //                        }
        //                        if (item.CreditCardConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
        //                        }
        //                    }
        //                    else if (item.Services.Count >= 1 && (item.Action.ToLower() == SREPaymentActions.Subscribe || item.Action.ToLower() == SREPaymentActions.Renew))
        //                    {

        //                        if (item.BalanceConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
        //                        }
        //                        if (item.CreditCardConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
        //                        }
        //                    }
        //                    else if (item.Action.ToLower() == SREPaymentActions.HibernateCharge || item.Action.ToLower() == SREPaymentActions.PauseCharging)
        //                    {
        //                        paymentHistory.ServiceType = ePaymentMethodServiceType.HibernateCharge.ToString();
        //                        if (item.BalanceConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.Balance.ToString();
        //                        }
        //                        if (item.CreditCardConsumption > _zero)
        //                        {
        //                            paymentHistory.PaymentMethod = Core.Utilites.ePaymentMethod.CreditCard.ToString();
        //                        }
        //                    }

        //                    //if (item.BalanceConsumption > _zero && item.CreditCardConsumption > _zero)
        //                    //{
        //                    //    response.PaymentHistory.Add(new PaymentHistory { Amount = Convert.ToDouble(item.BalanceConsumption), Datetime = paymentHistory.Datetime, PaymentMethod = ePaymentMethod.Balance.ToString(), ServiceType = paymentHistory.ServiceType, ServiceTypeDetails = paymentHistory.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
        //                    //    response.PaymentHistory.Add(new PaymentHistory { Amount = Convert.ToDouble(item.CreditCardConsumption), Datetime = paymentHistory.Datetime, PaymentMethod = ePaymentMethod.CreditCard.ToString(), ServiceType = paymentHistory.ServiceType, ServiceTypeDetails = paymentHistory.ServiceTypeDetails, TransactionGroupingKey = GroupingKey });
        //                    //}
        //                    //else
        //                    //{
        //                    paymentHistory.Amount = Convert.ToDouble(item.BalanceConsumption + item.CreditCardConsumption);
        //                    response.PaymentHistory.Add(paymentHistory);
        //                    //}
        //                }
        //            }
        //        }
        //    }
        //    response.PaymentHistory = response.PaymentHistory.OrderByDescending(p => p.Datetime).ToList();
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        //public void GetCustomerAge(string email, out int age, out ResponseCode responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration != null && !string.IsNullOrEmpty(registration.CustomerID))
        //        {
        //            var result = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = registration.CustomerID });
        //            if (result?.Data != null && !string.IsNullOrEmpty(result.Data.birthdate))
        //            {
        //                DateTime birthdate = Convert.ToDateTime(result.Data.birthdate);
        //                //string test = result.Data.birthdate.ToString();
        //                //String input = result.Data.birthdate.Replace("T", "");
        //                //DateTime birthdate = DateTime.ParseExact(test, "dd/MM/yyyy HH:mm:ss.S", null);
        //                var today = DateTime.Today;
        //                age = today.Year - birthdate.Year;
        //                responseCode = ResponseCode.Success;
        //            }
        //            else
        //            {
        //                age = 0;
        //                responseCode = ResponseCode.FAILED;
        //            }
        //        }
        //        else
        //        {
        //            age = 0;
        //            responseCode = ResponseCode.EmailNotregistered;
        //        }
        //    }
        //}

        //public CustomerPromoCodesResponse GetCustomerPromoCodes(string email, out ResponseCode responseCode)
        //{
        //    CustomerPromoCodesResponse customerPromoCodesResponse = new CustomerPromoCodesResponse();
        //    customerPromoCodesResponse.CustomerPromoCodes = new List<DataContact.DealerAppOnboarding.CustomerPromoCodes>();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        if (!db.Registration.Any(p => p.Email == email && p.IsActive))
        //        {
        //            responseCode = ResponseCode.EmailNotregistered;
        //            return customerPromoCodesResponse;
        //        }
        //        List<Booked_Numbers> numbers = db.Booked_Numbers.OrderByDescending(p => p.ID).Where(p => p.Email == email && p.PromoCode != null && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.Termination)).ToList();
        //        numbers = numbers.GroupBy(x => x.PromotionID).Select(x => x.FirstOrDefault()).ToList();
        //        if (numbers != null)
        //        {
        //            foreach (Booked_Numbers number in numbers)
        //            {
        //                customerPromoCodesResponse.CustomerPromoCodes.Add(new DataContact.DealerAppOnboarding.CustomerPromoCodes() { MSISDN = number.BookedNumber, PromoCodes = number.PromoCode.Code, PromotionID = number.PromotionID ?? 0 });
        //            }
        //        }
        //    }
        //    responseCode = ResponseCode.Success;
        //    return customerPromoCodesResponse;
        //}

        //public CustomerScheduledActionResponse GetCustomerScheduledActions(string email, out ResponseCode responseCode)
        //{
        //    CustomerScheduledActionResponse CustomerScheduledActionObj = new CustomerScheduledActionResponse();
        //    CustomerScheduledActionObj.currentScheduledAction = new CurrentScheduledAction();
        //    CustomerScheduledActionObj.CurrentStatus = new CurrentStatus();
        //    CustomerScheduledActionObj.ScheduledActionHistory = new List<ScheduledActionHistory>();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (user != null)
        //        {
        //            if (user.ScheduledActionDate != null)
        //            {
        //                if (user.IsTerminationScheduled == true)
        //                {
        //                    if (user.ScheduledActionDate > DateTime.Now)
        //                    {
        //                        CustomerScheduledActionObj.currentScheduledAction.Name = eScheduledAction.Termination.ToString();
        //                        CustomerScheduledActionObj.currentScheduledAction.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToString()));
        //                    }
        //                    if (!user.IsActive)
        //                    {
        //                        CustomerScheduledActionObj.CurrentStatus.Name = eScheduledAction.Termination.ToString();
        //                        CustomerScheduledActionObj.CurrentStatus.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.TerminationDate));
        //                    }
        //                }
        //                else if (user.IsPlanPaused == true)
        //                {
        //                    string nextRenewalDate = string.Empty;
        //                    string bookednumber = user.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1).BookedNumber;
        //                    if (user.ScheduledActionDate > DateTime.Now)
        //                    {
        //                        CustomerScheduledActionObj.currentScheduledAction.Name = eScheduledAction.Hibernation.ToString();
        //                        CustomerScheduledActionObj.currentScheduledAction.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToString()));
        //                    }
        //                    else
        //                    {
        //                        PlanServices.NextRenewalDetails renewalDetail = GetNextPlanRenewalDetail(bookednumber);
        //                        if (renewalDetail.CurrentPlansStatus == PlanServices.PlansStatus.Hibernated)
        //                        {
        //                            CustomerScheduledActionObj.CurrentStatus.Name = eScheduledAction.Hibernation.ToString();
        //                            CustomerScheduledActionObj.CurrentStatus.EffectiveDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(renewalDetail.HibernateStartDate));
        //                        }
        //                    }
        //                }
        //            }
        //            ScheduledActionHistory scheduledActionHistory = null;
        //            foreach (ScheduleHistory action in db.ScheduleHistory.Where(p => p.RegId == user.ID).OrderBy(p => p.DateTime))
        //            {
        //                if (action.Action.Contains("Request"))
        //                {
        //                    scheduledActionHistory = new ScheduledActionHistory();
        //                    scheduledActionHistory.Name = (action.Action == eScheduledActionHistory.RequestHibernation.ToString() || action.Action == eScheduledActionHistory.CancelHibernation.ToString()) ? eScheduledAction.Hibernation.ToString() : eScheduledAction.Termination.ToString();
        //                    scheduledActionHistory.RequestDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(action.DateTime.Value.ToString()));
        //                }
        //                else
        //                {
        //                    if (scheduledActionHistory != null && action.Action.Contains(scheduledActionHistory.Name))
        //                    {
        //                        scheduledActionHistory.CancelDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(action.DateTime.Value.ToString()));
        //                        CustomerScheduledActionObj.ScheduledActionHistory.Add(scheduledActionHistory);
        //                    }
        //                    else
        //                    {
        //                        CustomerScheduledActionObj.ScheduledActionHistory.Add(scheduledActionHistory);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    responseCode = ResponseCode.Success;
        //    return CustomerScheduledActionObj;
        //}

        //private bool GetNextPlanRenewal(string MSISDN, out string nextRenewalDate)
        //{
        //    nextRenewalDate = string.Empty;

        //    bool IsHibernate = false;

        //    using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
        //    {
        //        try
        //        {
        //            var response = client.GetNextRenewalDetails(MSISDN, 0);
        //            if (response != null)
        //            {
        //                nextRenewalDate = response.NextRenewalDate.ToWSCFormat();
        //                IsHibernate = response.IsPaused;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextPlanRenewal", " ex: " + ex);

        //        }
        //    }
        //    return IsHibernate;
        //}

        //private PlanServices.NextRenewalDetails GetNextPlanRenewalDetail(string MSISDN)
        //{
        //    PlanServices.NextRenewalDetails nextrenewaldetails = null;
        //    PlanServices.ResultCode resultcode = null;
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {

        //        try
        //        {
        //            resultcode = client.GetNextRenewalDetails(MSISDN, out nextrenewaldetails);
        //            if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //            {
        //                return nextrenewaldetails;
        //            }
        //            else
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextRenewalDate", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
        //                return nextrenewaldetails;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextPlanRenewal", " ex: " + ex);
        //            return nextrenewaldetails;
        //        }
        //    }
        //}

        //public bool ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate, out ResponseCode responseCode)
        //{
        //    SREServices.eAutoRenewalScheduledActions scheduledActionMAP;
        //    //if (scheduledAction== eScheduledAction.Hibernation)
        //    //{
        //    //    scheduledActionMAP = SREServes.eAutoRenewalScheduledActions.Hibernate;
        //    //}
        //    //else if(scheduledAction == eScheduledAction.Termination)
        //    //{
        //    //    scheduledActionMAP = SREServes.eAutoRenewalScheduledActions.CancelSchedule;
        //    //}
        //    PlanServices.NextRenewalDetails nextrenewaldetails = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        bool resultcode = false;
        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration == null)
        //        {
        //            responseCode = ResponseCode.EmailNotregistered;
        //            return false;
        //        }
        //        Booked_Numbers number = registration.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
        //        if (registration != null && number != null)
        //        {
        //            #region CancelHibernation
        //            if (action == eAction.Cancel && scheduledAction == eScheduledAction.Hibernation)
        //            {
        //                bool IsPlanPaused = registration.IsPlanPaused ?? false;
        //                if (registration.ScheduledActionDate != null && IsPlanPaused)
        //                {
        //                    if (registration.ScheduledActionDate < DateTime.Now)
        //                    {
        //                        responseCode = ResponseCode.Success;
        //                        return true;
        //                    }
        //                    scheduledActionMAP = SREServices.eAutoRenewalScheduledActions.CancelSchedule;
        //                    resultcode = ApplyCustomerPlansScheduleStatus(number.BookedNumber, scheduledActionMAP);
        //                    if (resultcode == true)
        //                    {
        //                        ScheduleHistory schedulehistory = new ScheduleHistory()
        //                        {
        //                            Action = eScheduledActionHistory.CancelHibernation.ToString(),
        //                            DateTime = DateTime.Now,
        //                            RegId = registration.ID
        //                        };
        //                        db.ScheduleHistory.Add(schedulehistory);
        //                        registration.IsPlanPaused = false;
        //                        registration.ScheduledActionDate = null;
        //                        db.SaveChanges();
        //                        responseCode = ResponseCode.Success;
        //                        return true;
        //                    }
        //                    //else if (resultcode.ErrorCode == "070")
        //                    //{
        //                    //    responseCode = ResponseCode.Accountnotfound;
        //                    //    return false;
        //                    //}
        //                    else
        //                    {
        //                        responseCode = ResponseCode.FAILED;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = ResponseCode.Success;
        //                    return true;
        //                }
        //            }
        //            #endregion

        //            #region CancelTermination

        //            else if (action == eAction.Cancel && scheduledAction == eScheduledAction.Termination)
        //            {
        //                bool IsTerminationScheduled = registration.IsTerminationScheduled ?? false;
        //                if (registration.ScheduledActionDate != null && IsTerminationScheduled)
        //                {
        //                    scheduledActionMAP = SREServices.eAutoRenewalScheduledActions.CancelSchedule;
        //                    resultcode = ApplyCustomerPlansScheduleStatus(number.BookedNumber, scheduledActionMAP);
        //                    if (resultcode == true)
        //                    {

        //                        ScheduleHistory schedulehistory = new ScheduleHistory()
        //                        {
        //                            Action = eScheduledActionHistory.CancelTermination.ToString(),
        //                            DateTime = DateTime.Now,
        //                            RegId = registration.ID
        //                        };
        //                        db.ScheduleHistory.Add(schedulehistory);
        //                        registration.IsTerminationScheduled = false;
        //                        registration.ScheduledActionDate = null;
        //                        registration.TerminationReason = null;
        //                        db.SaveChanges();
        //                        responseCode = ResponseCode.Success;
        //                        return true;
        //                    }
        //                    //else if (resultcode.ErrorCode == "070")
        //                    //{
        //                    //    responseCode = ResponseCode.Accountnotfound;
        //                    //    return false;
        //                    //}
        //                    else
        //                    {
        //                        responseCode = ResponseCode.FAILED;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = ResponseCode.Success;
        //                    return true;
        //                }
        //            }
        //            #endregion

        //            #region scheduledHibernation
        //            else if (action == eAction.Schedule && scheduledAction == eScheduledAction.Hibernation)
        //            {
        //                if (registration.IsTerminationScheduled != true)
        //                {
        //                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
        //                    string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
        //                    string nextrenewaldatetime = string.Empty;
        //                    GetNextPlanRenewal(msisdn, out nextrenewaldatetime);
        //                    if (!string.IsNullOrEmpty(nextrenewaldatetime))
        //                    {
        //                        bool result = false;
        //                        if (!string.IsNullOrEmpty(autoResumePlanDate))
        //                        {
        //                            DateTime resumeplandate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(autoResumePlanDate));

        //                            result = ApplyCustomerPlansScheduleStatusWithAutoCancel(msisdn, resumeplandate);
        //                        }
        //                        else
        //                        {
        //                            result = ApplyCustomerPlansScheduleStatus(msisdn, SREServices.eAutoRenewalScheduledActions.Hibernate);
        //                        }
        //                        if (result)
        //                        {
        //                            ScheduleHistory schedulehistory = new ScheduleHistory()
        //                            {
        //                                Action = eScheduledActionHistory.RequestHibernation.ToString(),
        //                                DateTime = DateTime.Now,
        //                                RegId = registration.ID
        //                            };
        //                            db.ScheduleHistory.Add(schedulehistory);
        //                            registration.IsPlanPaused = true;
        //                            registration.IsTerminationScheduled = false;
        //                            registration.TerminationReason = null;
        //                            registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldatetime);
        //                            db.SaveChanges();
        //                            responseCode = ResponseCode.Success;
        //                            return true;
        //                        }
        //                        else
        //                        {
        //                            responseCode = ResponseCode.FAILED;
        //                            return false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        responseCode = ResponseCode.FAILED;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = ResponseCode.Success;
        //                    return true;
        //                }
        //            }
        //            #endregion

        //            #region scheduledTermination
        //            else if (action == eAction.Schedule && scheduledAction == eScheduledAction.Termination)
        //            {
        //                if (registration.IsTerminationScheduled != true)
        //                {
        //                    nextrenewaldetails = GetNextPlanRenewalDetail(number.BookedNumber);
        //                    if (!string.IsNullOrEmpty(nextrenewaldetails.NextRenewalDate.ToString()))
        //                    {
        //                        if (ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Suspend))
        //                        {
        //                            if (nextrenewaldetails.LastRenewalStatus == PlanServices.RenewalStatus.Failed || nextrenewaldetails.LastRenewalStatus == PlanServices.RenewalStatus.FailedAndOfflinePaymentNotSupported || nextrenewaldetails.CurrentPlansStatus == PlanServices.PlansStatus.Hibernated)
        //                            {
        //                                HttpClientContext.Add("ResponseCode", "9");
        //                                HttpClientContext.Add("uniqueDeviceId", email);
        //                                ScheduleHistory schedulehistory = new ScheduleHistory()
        //                                {
        //                                    Action = eScheduledActionHistory.RequestTermination.ToString(),
        //                                    DateTime = DateTime.Now,
        //                                    RegId = registration.ID
        //                                };
        //                                db.ScheduleHistory.Add(schedulehistory);
        //                                registration.IsTerminationScheduled = true;
        //                                registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
        //                                if (registration.IsPlanPaused == true)
        //                                {
        //                                    ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Suspend);
        //                                    registration.IsPlanPaused = false;
        //                                }
        //                                db.SaveChanges();
        //                                int Code = 0;
        //                                TerminationAccount(registration.Email, out Code);
        //                                if (Code != 0)
        //                                {
        //                                    responseCode = ResponseCode.FAILED;
        //                                    return false;
        //                                }
        //                                else
        //                                {
        //                                    responseCode = ResponseCode.Success;
        //                                    return true;
        //                                }
        //                            }
        //                            else if (AddToQueue(registration.Email, DateTimeOffset.Parse(nextrenewaldetails.NextRenewalDate.ToString()).UtcDateTime))
        //                            {

        //                                HttpClientContext.Add("SCHEDULEDTERMINATIONDATE", Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString()).ToString("dd/MM/yyyy HH:mm:ss"));
        //                                ScheduleHistory schedulehistory = new ScheduleHistory()
        //                                {
        //                                    Action = eScheduledActionHistory.RequestTermination.ToString(),
        //                                    DateTime = DateTime.Now,
        //                                    RegId = registration.ID
        //                                };
        //                                db.ScheduleHistory.Add(schedulehistory);
        //                                registration.IsTerminationScheduled = true;
        //                                registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
        //                                if (registration.IsPlanPaused == true)
        //                                {
        //                                    ApplyCustomerPlansScheduleStatus(number.BookedNumber, SREServices.eAutoRenewalScheduledActions.Hibernate);
        //                                    registration.IsPlanPaused = false;
        //                                }
        //                                db.SaveChanges();
        //                                responseCode = ResponseCode.Success;
        //                                return true;
        //                            }
        //                            else
        //                            {
        //                                responseCode = ResponseCode.FAILED;
        //                                return false;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            responseCode = ResponseCode.FAILED;
        //                            return false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        responseCode = ResponseCode.FAILED;
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = ResponseCode.Success;
        //                    return true;
        //                }
        //            }
        //            #endregion

        //            else
        //            {
        //                responseCode = ResponseCode.FAILED;
        //                return false;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = ResponseCode.FAILED;
        //            return false;
        //        }
        //    }
        //}

        //private PlanServices.ResultCode CancleCustomerPlansScheduleStatus(string MSISDN, eScheduledAction eAction)
        //{
        //    PlanServices.ResultCode resultcode = null;
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {
        //        try
        //        {

        //            if (eAction == eScheduledAction.Termination)
        //            {
        //                resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Suspend);
        //            }
        //            else
        //            {
        //                resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Hibernate);
        //            }
        //            if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //            {
        //                return resultcode;
        //            }
        //            else
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
        //                return resultcode;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", " ex: " + ex);
        //            return resultcode;
        //        }
        //    }
        //}

        //private bool ApplyCustomerPlansScheduleStatus(string MSISDN, SREServices.eAutoRenewalScheduledActions scheduledActions)
        //{
        //    SREServices.ResultCode resultcode = null;
        //    using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
        //    {
        //        try
        //        {
        //            client.ApplyCustomerPlansScheduleStatus(MSISDN, scheduledActions, null, 0);



        //            //if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
        //            //{ }
        //            //else
        //            //{
        //            //    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
        //            //    return false;
        //            //}
        //        }
        //        //catch(System.ServiceModel.FaultException faultException)
        //        //{
        //        //    //resultcode = (SREServes.ResultCode)faultException.
        //        //}
        //        catch (Exception ex) when (ex is Exception || ex is System.ServiceModel.FaultException)
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", " ex: " + ex);
        //            return false;
        //        }
        //    }
        //    return true;
        //}

        //private bool ApplyCustomerPlansScheduleStatusWithAutoCancel(string MSISDN, DateTime autoCancelDate)
        //{
        //    PlanServices.ResultCode resultcode = null;
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {
        //        try
        //        {
        //            resultcode = client.ApplyCustomerPlansScheduleStatusWithAutoCancel(MSISDN, PlanServices.eScheduledActions.Hibernate, autoCancelDate);
        //            if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //            {
        //                return true;
        //            }
        //            else
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
        //                return false;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", " ex: " + ex);
        //            return false;
        //        }
        //    }
        //}

        //private bool AddToQueue(string email, DateTime scheduleDate)
        //{
        //    try
        //    {
        //        using (AddToQueue.CSesbAddToQueueClient client = new AddToQueue.CSesbAddToQueueClient())
        //        {
        //            if (client.AddScheduleAccountTermination(email, scheduleDate))
        //                return true;
        //            else
        //                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-AddToQueue", " email: " + email);
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", " ex: " + ex);
        //        return false;
        //    }
        //}

        ///// <summary>
        /////  Update Online Payment Status
        ///// </summary>
        ///// <param name="transactionID"></param>
        ///// <param name="status"></param>
        ///// <param name="responseCode"></param>
        //public void UpdateServiceStatus(int transactionID, ServiceStatus status, out ResponseCode responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == transactionID);
        //        if (servicepayment != null)
        //        {
        //            if (status == ServiceStatus.Success)
        //            {
        //                servicepayment.UpdateStatusDate = DateTime.Now;
        //                servicepayment.Status = (int)status;
        //                servicepayment.IsConfirmed = true;
        //                servicepayment.IsServiceDelivered = true;

        //                if (servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.TopUp)
        //                {
        //                    NotificationEngine notification = new NotificationEngine();
        //                    List<EventParam> parameterList = new List<EventParam>();

        //                    decimal AmountWithoutVAT = servicepayment.Amount / (1 + VATAmount) ?? 0;
        //                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicepayment.RegId && x.BookedNumber == servicepayment.MSISDN);
        //                    if (bookednumber == null)
        //                    {
        //                        var FatherNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicepayment.RegId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
        //                        var childNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == servicepayment.MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //                        var Access = db.Access.FirstOrDefault(x => x.BookedNumberID == childNumber.ID && x.RegID == FatherNumber.RegId && x.AccessTypeID == 1);



        //                        parameterList = new List<EventParam>();
        //                        parameterList.Add(new EventParam() { Name = "Amount", Value = AmountWithoutVAT.ToString() });
        //                        parameterList.Add(new EventParam() { Name = "ChildMSISDN", Value = servicepayment.MSISDN });
        //                        parameterList.Add(new EventParam() { Name = "FatherMSISDN", Value = FatherNumber.BookedNumber });
        //                        parameterList.Add(new EventParam() { Name = "TagName", Value = Access.TagName });
        //                        parameterList.Add(new EventParam() { Name = "TopUpType", Value = "ONE-OFF" });
        //                        notification.CallNotification("AccountBalance/RechargeOnlinePayment", bookednumber.Registration.Email, new PostEventData() { EventParam = parameterList }, "FAMILY_ALLOWANCE").GetAwaiter().GetResult();
        //                    }
        //                    else
        //                    {

        //                        parameterList = new List<EventParam>();
        //                        parameterList.Add(new EventParam() { Name = "Amount", Value = AmountWithoutVAT.ToString() });
        //                        parameterList.Add(new EventParam() { Name = "MSISDN", Value = bookednumber.BookedNumber });
        //                        parameterList.Add(new EventParam() { Name = "TagName", Value = bookednumber.TagName });
        //                        parameterList.Add(new EventParam() { Name = "TopUpType", Value = "ONE-OFF" });
        //                        notification.CallNotification("AccountBalance/RechargeOnlinePayment", bookednumber.Registration.Email, new PostEventData() { EventParam = parameterList }, "Recharge").GetAwaiter().GetResult();


        //                    }
        //                }
        //            }
        //            else
        //            {
        //                servicepayment.UpdateStatusDate = DateTime.Now;
        //                servicepayment.Status = (int)status;
        //                servicepayment.IsConfirmed = true;
        //                servicepayment.IsServiceDelivered = false;
        //            }
        //            responseCode = ResponseCode.Success;
        //            db.SaveChanges();
        //        }
        //        else
        //        {
        //            responseCode = ResponseCode.transactionidnotfound;
        //        }
        //    }
        //}

        ///// <summary>
        ///// Get registration info
        ///// If registration is not exist - register
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <param name="responseCode">Response code</param>
        ///// <returns>Registered customer info</returns>
        //public GetRegistrationInfoResponse GetRegistrationInfo(string email, out ResponseCode responseCode)
        //{
        //    var responseCodeInt = 0;
        //    var response = new GetRegistrationInfoResponse();
        //    Register(email, string.Empty, string.Empty, string.Empty, out responseCodeInt);
        //    if (responseCodeInt == -1)
        //    {
        //        responseCode = ResponseCode.NotRegisteredInWSC;
        //        return response;
        //    }
        //    using (var db = new WSCEntities())
        //    {
        //        var registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration == null)
        //        {
        //            responseCode = ResponseCode.NotRegisteredInWSC;
        //            return response;
        //        }
        //        response.Email = registration.Email;
        //        response.RegisterDate = registration.DateTime.HasValue ? registration.DateTime.Value : DateTime.Now;
        //        var bookedNumber = db.Booked_Numbers
        //            .FirstOrDefault(x => x.RegId == registration.ID &&
        //                (x.ReservationStatus == (int)ReservationType.commit ||
        //                 x.ReservationStatus == (int)ReservationType.initial ||
        //                 x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
        //        if (bookedNumber != null)
        //        {
        //            response.CurrentReservedPhone = bookedNumber.BookedNumber;
        //            response.IsCurrentPhoneIsActivated = bookedNumber.BookingStatus == 1
        //                && bookedNumber.ReservationStatus == (int)ReservationType.commit;
        //        }
        //    }
        //    responseCode = ResponseCode.Success;
        //    return response;
        //}

        ///// <summary>
        ///// Get number info
        ///// </summary>
        ///// <param name="msisdn">Phone number</param>
        ///// <param name="responseCode">Response code</param>
        ///// <returns>Phone number info</returns>
        //public GetNumberInfoResponse GetNumberInfo(string msisdn, out ResponseCode responseCode)
        //{
        //    var response = new GetNumberInfoResponse() { Phone = msisdn, IsAvailableForReservation = true };
        //    msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
        //    if (msisdn.Length != 12)
        //    {
        //        responseCode = ResponseCode.InvalidMSISDN;
        //        return response;
        //    }
        //    using (var db = new WSCEntities())
        //    {
        //        var alreadyBooked = db.Booked_Numbers
        //            .Any(x => x.BookedNumber == msisdn &&
        //                (x.ReservationStatus == (int)ReservationType.commit ||
        //                 x.ReservationStatus == (int)ReservationType.initial ||
        //                 x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
        //        response.IsAvailableForReservation = !alreadyBooked;
        //    }
        //    var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(msisdn);
        //    if (numberDetailsResponse != null && numberDetailsResponse.Number != null)
        //    {
        //        response.IsAvailableForReservation = numberDetailsResponse.Number.BookingStatus == 1;
        //        response.VanityLevel = numberDetailsResponse.Number.Category;
        //    }
        //    responseCode = ResponseCode.Success;
        //    return response;
        //}

        ///// <summary>
        ///// Reserve special number for customer
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <param name="msisdn">Phone number</param>
        ///// <param name="vanityLevel">Vanity level</param>
        ///// <param name="responseCode">Response code</param>
        ///// <returns>Reservation response</returns>
        //public void ReserveNumber(string email, string msisdn, int vanityLevel, out ResponseCode responseCode)
        //{
        //    var getNumberInfoResponse = GetNumberInfo(msisdn, out responseCode);
        //    if (responseCode != ResponseCode.Success)
        //    {
        //        return;
        //    }
        //    getNumberInfoResponse.VanityLevel = getNumberInfoResponse.VanityLevel > 0 ? getNumberInfoResponse.VanityLevel : vanityLevel;
        //    if (getNumberInfoResponse == null || getNumberInfoResponse.IsAvailableForReservation == false)
        //    {
        //        responseCode = ResponseCode.MsisdnAlreadyRegistered;
        //        return;
        //    }
        //    var registrationId = PrepareCustomerForSettingBookedNumber(email, out responseCode);
        //    if (registrationId <= 0)
        //    {
        //        return;
        //    }
        //    try
        //    {
        //        var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(getNumberInfoResponse.Phone);
        //        if (numberDetailsResponse != null && numberDetailsResponse.Number != null && numberDetailsResponse.Number.BookingStatus == 1)
        //        {
        //            var reserveNumberResponse = NumberBookingAPIs.ReserveSpecialNumber("0", getNumberInfoResponse.Phone);
        //            if (reserveNumberResponse != 0)
        //            {
        //                responseCode = ResponseCode.ThisNumberIsNotReserved;
        //                return;
        //            }
        //        }
        //        using (var db = new WSCEntities())
        //        {
        //            var bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(msisdn.Substring(msisdn.Length - 7, 7));
        //            var bookedNumber = new Booked_Numbers()
        //            {
        //                RegId = registrationId,
        //                BookedNumber = getNumberInfoResponse.Phone,
        //                ReservationTime = DateTime.Now,
        //                ReservationStatus = (int)ReservationType.initial,
        //                BookingStatus = 0,
        //                NumberBookingCode = bookingCode,
        //                BookingExpiryDate = DateTime.Now.AddDays(PremiumNumbersReservationPeriodDays),
        //                Email = email,
        //                UserIP = "10.10.10.10",
        //                VanityLevelId = getNumberInfoResponse.VanityLevel,
        //                Language = "en"
        //            };
        //            db.Booked_Numbers.Add(bookedNumber);
        //            db.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        responseCode = ResponseCode.FAILED;
        //        return;
        //    }
        //    responseCode = ResponseCode.Success;
        //}

        ///// <summary>
        ///// Checking if customer available for setting a booked number
        ///// </summary>
        ///// <param name="email">Customer email</param>
        ///// <param name="responseCode">Response code</param>
        ///// <returns>Registration id</returns>
        //private int PrepareCustomerForSettingBookedNumber(string email, out ResponseCode responseCode)
        //{
        //    using (var db = new WSCEntities())
        //    {
        //        var registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration == null)
        //        {
        //            responseCode = ResponseCode.NotRegisteredInWSC;
        //            return 0;
        //        }
        //        var currentBookedNumber = db.Booked_Numbers
        //            .FirstOrDefault(x => x.RegId == registration.ID &&
        //                (x.ReservationStatus == (int)ReservationType.commit ||
        //                 x.ReservationStatus == (int)ReservationType.initial ||
        //                 x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
        //        if (currentBookedNumber != null)// Try to cancel reservation
        //        {
        //            if (currentBookedNumber.BookingStatus == 1 && currentBookedNumber.ReservationStatus == (int)ReservationType.commit)
        //            {
        //                responseCode = ResponseCode.CustomerHasActivatedNumber;
        //                return 0;
        //            }
        //            var numberDetailsResponse = NumberBookingAPIs.GetNumberDetails(currentBookedNumber.BookedNumber);
        //            if (numberDetailsResponse != null && numberDetailsResponse.Number != null && numberDetailsResponse.Number.BookingStatus != 1)
        //            {
        //                var unReserveNumberResponse = NumberBookingAPIs.UnReserveNumber(currentBookedNumber.BookedNumber);
        //                if (unReserveNumberResponse != 0)
        //                {
        //                    responseCode = ResponseCode.SelectedPhoneNumberCanNotBeUnreserved;
        //                    return 0;
        //                }
        //            }
        //            try
        //            {
        //                var mnpNumber = db.Booked_Numbers.FirstOrDefault(x => x.MNPReferenceId == currentBookedNumber.ID);
        //                if (mnpNumber != null)
        //                {
        //                    mnpNumber.ReservationStatus = (int)ReservationType.autoCancel;
        //                    mnpNumber.CancelReservationTime = DateTime.Now;
        //                }
        //                currentBookedNumber.ReservationStatus = (int)ReservationType.autoCancel;
        //                currentBookedNumber.CancelReservationTime = DateTime.Now;
        //                UpdatePromoCode(currentBookedNumber.PromotionID ?? 0);
        //                db.SaveChanges();
        //            }
        //            catch (Exception ex)
        //            {
        //                LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                responseCode = ResponseCode.FAILED;
        //                return 0;
        //            }
        //        }
        //        responseCode = ResponseCode.Success;
        //        return registration.ID;
        //    }
        //}

        ///// <summary>
        ///// check is the Account Recovery in mode
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns></returns>
        //public bool IsAccountRecovery(string email, out ResponseCode responseCode)
        //{
        //    using (var db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.FirstOrDefault(p => p.Email == email);
        //        if (user == null)
        //        {
        //            responseCode = ResponseCode.InvalidEmail;
        //            return false;
        //        }
        //        if (user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation || user.AccountStatus == (int)AccountStatus.AccountRecovery)
        //        {
        //            responseCode = ResponseCode.Success;
        //            return true;
        //        }
        //        else
        //        {
        //            responseCode = ResponseCode.FAILED;
        //            return false;
        //        }
        //    }
        //}



        //public string GetCustomerDeviceID(string email)
        //{
        //    string SessionId = null;
        //    using (var db = new WSCEntities())
        //    {
        //        //------------Old Table-------------------
        //        WSCAPISession session = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.APIKey == "Email" && p.APIValue == email);
        //        if (session != null)
        //        {
        //            WSCAPISession Session = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(p => p.WSCAPISessionID == session.WSCAPISessionID && p.APIKey == "DeviceID");
        //            if (Session != null && Session.APIValue != null)
        //            {
        //                SessionId = Session.APIValue;
        //            }
        //        }
        //        //-----------------------------------
        //        //------------New Table-------------------
        //        //WSCSession session = db.WSCSession.Include("WSCSessionData").FirstOrDefault(p => (p.WSCSessionData.Any(x => x.APIKey == "Email")) && (p.WSCSessionData.Any(x => x.APIValue == email)));

        //        //if (session != null)
        //        //{
        //        //    List<WSCSessionData> channel = session.WSCSessionData.ToList();
        //        //    if (channel.Count > 0 && channel.FirstOrDefault(x => x.APIKey == "DeviceID") != null)
        //        //    {
        //        //        SessionId = channel.FirstOrDefault(x => x.APIKey == "DeviceID").APIValue;
        //        //    }
        //        //}
        //        return SessionId;
        //    }
        //}



        //public DataContact.DealerAppOnboarding.booleanResult SendVerificationCode(string email)
        //{
        //    int regId = 0;
        //    string verficationCode = string.Empty;
        //    string BookedNumber = string.Empty;
        //    Registration user = null;
        //    DataContact.DealerAppOnboarding.booleanResult booleanResult = new DataContact.DealerAppOnboarding.booleanResult();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        #region ---------Getting User Details----------
        //        if (!string.IsNullOrEmpty(email))
        //        {
        //            user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.IsActive);
        //            if (user.IsEmailVerified)
        //            {
        //                booleanResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return booleanResult;
        //            }
        //        }
        //        else
        //        {
        //            booleanResult.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //            return booleanResult;
        //        }
        //        regId = user.ID;
        //        #endregion ---------Getting User Details----------

        //        #region --------- Check Is User Blocked ----------

        //        int blockDurationInMin = 0;
        //        if (Core.Utilites.CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendVerificationCode, out blockDurationInMin))
        //        {

        //            booleanResult.Response = (new ValidationMsg())[ResponseCode.Blocked].Result;
        //            return booleanResult;
        //        }

        //        #endregion --------- Check Is User Blocked ----------

        //        #region --------- Generate verficationCode ----------

        //        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.VerificationCode);
        //        if (ExistVerification != null)
        //            verficationCode = ExistVerification.Code;
        //        else
        //        {
        //            verficationCode = CommonUtilites.GeneratePin();
        //            //ADD RECORD TO VERFICATION TABLE
        //            Verification verficationTbl = (new Verification
        //            {
        //                RegID = regId,
        //                Code = verficationCode,
        //                CodeDateTime = DateTime.Now,
        //                MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.VerificationCode,
        //                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //                Status = 1
        //            });
        //            db.Verification.Add(verficationTbl);
        //            db.SaveChanges();
        //        }

        //        #endregion --------- Generate verficationCode ----------

        //    }
        //    #region ---------Generate Deeplink & Notification Parameters----------
        //    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
        //    List<@params> param = new List<@params>();
        //    HttpClientContext.Add("uniqueDeviceId", email);
        //    param.Add(new @params { key = "email", value = email });
        //    param.Add(new @params { key = "code", value = verficationCode });
        //    string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);
        //    HttpClientContext.Add("URl_VerificationCode_DP", Url);
        //    HttpClientContext.Add("ResponseCode", "10");//SendVerificationCode and welcome email 
        //    #endregion ---------Generate Deeplink & Notification Parameters----------
        //    booleanResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return booleanResult;
        //}

        //public SendVerificationCodeForVVIPCustomerResponse SendVerificationCodeForVVIPCustomer(string email)
        //{
        //    int regId = 0;
        //    string verficationCode = string.Empty;
        //    string BookedNumber = string.Empty;
        //    Registration user = null;
        //    SendVerificationCodeForVVIPCustomerResponse result = new SendVerificationCodeForVVIPCustomerResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        #region ---------Getting User Details----------


        //        if (string.IsNullOrEmpty(email))
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //            return result;
        //        }
        //        user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.IsActive);
        //        if (!user.IsActive)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //            return result;
        //        }
        //        regId = user.ID;
        //        #endregion ---------Getting User Details----------

        //        #region --------- Check Is User Blocked ----------

        //        int blockDurationInMin = 0;
        //        if (Core.Utilites.CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendVerificationCode, out blockDurationInMin))
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Blocked].Result;
        //            return result;
        //        }

        //        #endregion --------- Check Is User Blocked ----------

        //        #region --------- Generate verficationCode ----------

        //        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.VerificationCode);
        //        if (ExistVerification != null)
        //            verficationCode = ExistVerification.Code;
        //        else
        //        {
        //            verficationCode = CommonUtilites.GeneratePin();
        //            //ADD RECORD TO VERFICATION TABLE
        //            Verification verficationTbl = (new Verification
        //            {
        //                RegID = regId,
        //                Code = verficationCode,
        //                CodeDateTime = DateTime.Now,
        //                MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.VerificationCode,
        //                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_verficationCodeForVVIPExpiryPeriod)),
        //                Status = 1
        //            });
        //            db.Verification.Add(verficationTbl);
        //            db.SaveChanges();
        //        }

        //        result.Email = email;
        //        result.URLGeneratedForVerification = _URLForVerificationVVIP + verficationCode + "&email=" + email;

        //        #endregion --------- Generate verficationCode ----------
        //    }
        //    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return result;
        //}

        //public DataContact.DealerAppOnboarding.booleanResult VVIPSignUp(string msisdn, string email)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration != null)
        //        {
        //            return ReserveVVIPNumbers(msisdn, email, registration.ID, db, registration.ProductCode);
        //        }
        //        else
        //        {
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result };
        //        }

        //    }
        //}

        //public DataContact.DealerAppOnboarding.booleanResult UpdateProduct(string productCode, string email)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (registration != null)
        //        {
        //            registration.ProductCode = productCode;
        //            db.SaveChanges();
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
        //        }
        //        else
        //        {
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result };
        //        }
        //    }
        //}

        //private DataContact.DealerAppOnboarding.booleanResult ReserveVVIPNumbers(string msisdn, string email, int regId, WSCEntities db, string productCode)
        //{
        //    Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.RegId == regId);
        //    if (bookedNumber != null)
        //    {
        //        if (bookedNumber.BookedNumber == msisdn)
        //        {
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
        //        }
        //        else if (NumberBookingAPIs.UnReserveNumber(bookedNumber.BookedNumber) == 0)
        //        {
        //            bookedNumber.ReservationStatus = (int)ReservationType.cancel;
        //            bookedNumber.CancelReservationTime = DateTime.Now;
        //            ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
        //        }
        //    }
        //    DateTime VVIPInitialexpiryDate;
        //    VVIPInitialexpiryDate = Intervalfun(VVIPReservePeriod);
        //    string bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(msisdn.Substring(msisdn.Length - 7, 7));
        //    NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(msisdn);
        //    if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
        //    {
        //        if (ValidateVanityNumberWithPlans.POSavePlanForTheVanityNumber(productCode, msisdn, regId, db))
        //        {
        //            int responseCode = NumberBookingAPIs.ReserveVanityNumber(msisdn, numberResponse.Number.Category);
        //            if (responseCode != 0)
        //            {
        //                return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result };
        //            }
        //        }
        //        else
        //        {
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.FailedselectaPlan].Result };
        //        }
        //        Booked_Numbers booked_numbers = new Booked_Numbers();
        //        booked_numbers.RegId = regId;
        //        booked_numbers.BookedNumber = msisdn;
        //        booked_numbers.ReservationTime = DateTime.Now;
        //        booked_numbers.ReservationStatus = (int)ReservationType.initial;
        //        booked_numbers.BookingStatus = 0;
        //        booked_numbers.NumberBookingCode = bookingCode;
        //        booked_numbers.BookingExpiryDate = VVIPInitialexpiryDate;
        //        booked_numbers.Email = email;
        //        booked_numbers.UserIP = "10.10.10.10";
        //        booked_numbers.VanityLevelId = CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category) == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category);
        //        booked_numbers.Language = "en";
        //        db.Booked_Numbers.Add(booked_numbers);
        //        db.SaveChanges();
        //        return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
        //    }
        //    else if (numberResponse.Number.BookingStatus == 2)
        //    {
        //        if (ValidateVanityNumberWithPlans.POSavePlanForTheVanityNumber(productCode, msisdn, regId, db))
        //        {
        //            Booked_Numbers booked_numbers = new Booked_Numbers();
        //            booked_numbers.RegId = regId;
        //            booked_numbers.BookedNumber = msisdn;
        //            booked_numbers.ReservationTime = DateTime.Now;
        //            booked_numbers.ReservationStatus = (int)ReservationType.initial;
        //            booked_numbers.BookingStatus = 0;
        //            // booked_numbers.NumberBookingCode = bookingCode;
        //            booked_numbers.BookingExpiryDate = VVIPInitialexpiryDate;
        //            booked_numbers.Email = email;
        //            booked_numbers.UserIP = "10.10.10.10";
        //            booked_numbers.VanityLevelId = CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category) == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category);
        //            booked_numbers.Language = "en";
        //            db.Booked_Numbers.Add(booked_numbers);
        //            db.SaveChanges();
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
        //        }
        //        else
        //        {
        //            return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.FailedselectaPlan].Result };
        //        }

        //    }
        //    else
        //    {
        //        return new DataContact.DealerAppOnboarding.booleanResult { Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result };
        //    }
        //}

        //public DataContact.DealerAppOnboarding.booleanResult CancelReservation(string MSISDN)
        //{
        //    DataContact.DealerAppOnboarding.booleanResult Result = new DataContact.DealerAppOnboarding.booleanResult();
        //    int regId = 0;
        //    string DeviceID = null;
        //    string Email = null;
        //    Registration user = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
        //        {
        //            Email = ClientContext.Instance["Email"];
        //            regId = int.Parse(ClientContext.Instance["RegId"]);
        //            user = db.Registration.FirstOrDefault(x => x.ID == regId);
        //        }
        //        else if (!string.IsNullOrEmpty(WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
        //        {
        //            DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
        //            user = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
        //            if (user != null)
        //            {
        //                regId = user.ID;
        //            }
        //            else
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
        //                return Result;
        //            }
        //        }
        //        else
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
        //            return Result;
        //        }
        //        if (!MSISDN.StartsWith(COUNTRY_CODE))
        //        {
        //            MSISDN = COUNTRY_CODE + MSISDN;
        //        }
        //        if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == MSISDN && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
        //            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return Result;
        //        }
        //        Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

        //        if (ActiveNumber != null && MSISDN == ActiveNumber.BookedNumber)
        //        {
        //            Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
        //            if (MNPNumber != null)
        //            {
        //                MNPNumber.ReservationStatus = (int)ReservationType.cancel;
        //                MNPNumber.CancelReservationTime = DateTime.Now;
        //                db.SaveChanges();
        //            }
        //        }

        //        var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
        //        int responseCode = -1;
        //        bool isNumberReserved = false;
        //        foreach (var number in bookedNumber)
        //        {
        //            Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
        //            if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && (number.Registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) || number.Registration.DeviceId == DeviceID || number.RegId == regId))
        //            {
        //                responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
        //                if (responseCode == 0)
        //                {
        //                    try
        //                    {
        //                        if (ActiveNumber != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
        //                        {
        //                            UpdatePromoCode(ActiveNumber.PromotionID ?? 0);
        //                            ActiveNumber.PromotionID = null;
        //                        }
        //                        isNumberReserved = true;
        //                        number.ReservationStatus = (int)ReservationType.cancel;
        //                        number.CancelReservationTime = DateTime.Now;
        //                        ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
        //                        if (MNPNumber != null)
        //                        {
        //                            MNPNumber.ReservationStatus = (int)ReservationType.cancel;
        //                            MNPNumber.CancelReservationTime = DateTime.Now;
        //                        }
        //                        UpdatePromoCode(number.PromotionID ?? 0);
        //                        db.SaveChanges();
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                        responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
        //                        number.ReservationStatus = (int)ReservationType.initial;
        //                        db.SaveChanges();
        //                    }
        //                }
        //            }
        //        }
        //        //if (isNumberReserved)
        //        //{
        //        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Result;
        //        //}
        //        //else
        //        //{
        //        //    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
        //        //    return Result;
        //        //}
        //    }
        //}

        ///// <summary>
        ///// Checking if customer available for setting a booked number
        ///// </summary>
        ///// <param name="Email">Customer email</param>
        ///// <param name="responseCode">Response code</param>
        ///// <returns>CRMAccountID </returns>
        //public FatherAccountId GetFatherAccountId(string Email, out int responseCode)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<Booked_Numbers> bookingnumber = new List<Booked_Numbers>();
        //        FatherAccountId FatherAccountIdResponseobj = new FatherAccountId();
        //        Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

        //        if (UserReg != null)
        //        {
        //            bookingnumber = db.Booked_Numbers.Where(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 0).ToList();
        //            if (bookingnumber != null)
        //            {
        //                FatherAccountIdResponseobj.RelativeNumbers = new List<RelativesNumbers>();
        //                foreach (Booked_Numbers bookingNumber1 in bookingnumber)
        //                {
        //                    RelativesNumbers relateivs = new RelativesNumbers();
        //                    relateivs.number = bookingNumber1.BookedNumber;
        //                    relateivs.AccountID = bookingNumber1.CRMAccountID;
        //                    FatherAccountIdResponseobj.RelativeNumbers.Add(relateivs);

        //                }
        //                responseCode = 0;
        //                return FatherAccountIdResponseobj;
        //            }


        //            else
        //            {
        //                responseCode = -3;
        //                return FatherAccountIdResponseobj;
        //            }


        //        }
        //        else
        //        {
        //            responseCode = -3;
        //            return FatherAccountIdResponseobj;
        //        }

        //    }


        //}

        //public booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest request, out int responseCode)
        //{
        //    bool DoesntHaveRegistrationRecord = false;
        //    Threshold objThreshold = new Threshold();
        //    Registration reg = new Registration();
        //    POPlanServices client = new POPlanServices();
        //    List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
        //    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
        //    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
        //    booleanResult ValidatAndRegistFMobj = new booleanResult();

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        string Email;
        //        Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == request.MainAccountEmail & x.IsActive);
        //        if (UserReg != null)
        //        {
        //            var UserBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);

        //            if (UserBookedNumber == null)
        //            {
        //                responseCode = -6;
        //                return ValidatAndRegistFMobj;
        //            }

        //            //IRestResponse response = null;
        //            //RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCheckURL"]);
        //            //RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CheckApiURL"], Method.POST);
        //            //request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //            //request.AddHeader("Channelid", ChannelID);
        //            //request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //            //request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //            //request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //            //request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //            //request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
        //            //request.AddParameter("Email", Email, ParameterType.QueryString);

        //            //response = client1.Execute(request);

        //            string SRegId = UserReg.ID.ToString();
        //            //-----------------Old Table-------------------
        //            //var FatherSessionid = db.WSCAPISession.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.APIValue == UserReg.Email);
        //            //--------------------------------------------
        //            //----------------New Table-------------------
        //            var FatherSessionid = db.WSCSession.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.WSCSessionData.FirstOrDefault(m => m.APIValue == UserReg.Email) != null);
        //            //--------------------------------------------
        //            if (request.AccountType.ToLower() == "family")
        //            {
        //                if (request.MainAccountEmail == request.SubAccountEmail)
        //                {
        //                    request.AccountType = "family_same_email_onboarding";
        //                }
        //                else
        //                {
        //                    request.AccountType = "family_new_email_onboarding";
        //                }
        //            }
        //            else
        //            {
        //                request.AccountType = "iot_onboarding";
        //            }
        //            dicSelectorConfig["OnBoardingSubflowName"] = request.AccountType;
        //            productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });
        //            int RegId = UserReg.ID;
        //            if (request.AccountType == "family_new_email_onboarding")
        //            {
        //                reg = db.Registration.FirstOrDefault(x => x.Email == request.SubAccountEmail);
        //                var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == request.SubAccountEmail && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
        //                if (reg == null)
        //                {

        //                    reg = new Registration()
        //                    {
        //                        Email = request.SubAccountEmail,
        //                        AcountStatus = (int)StatusCode.RegisteredInWSC,
        //                        DateTime = DateTime.Now,
        //                        IsActive = true,
        //                        ChannelID = GetCustomerChannel(request.MainAccountEmail),
        //                        ProductCode = productList.FirstOrDefault().ProductCode.ToString(),
        //                        IsDealerReg = true,

        //                    };

        //                    reg.CustomerID = UserReg.CustomerID;
        //                    db.Registration.Add(reg);
        //                    DoesntHaveRegistrationRecord = true;

        //                    string CRMOnboardingType = ConfigurationManager.AppSettings["CRMOnboardingStatus_Type"];
        //                    string CRMChannel = ConfigurationManager.AppSettings["CRMOnboardingStatus_Channel"];
        //                    string CRMEmail = ConfigurationManager.AppSettings["CRMOnboardingStatus_FamilyEmail"];

        //                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMOnboardingType, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Family On-Boarding" });
        //                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMChannel, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = GetCustomerChannel(request.MainAccountEmail) });
        //                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMEmail, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Email: " + reg.Email });
        //                }
        //                else
        //                {
        //                    // we will check on the CRM ID to know if this register email belong the the main Account if he has no sim because if he have no sim then he have no record in the Access table
        //                    if (reg.CustomerID != UserReg.CustomerID && BookedNumber != null)
        //                    {
        //                        responseCode = 1;
        //                        return ValidatAndRegistFMobj;
        //                    }

        //                }

        //            }

        //            Booked_Numbers ReservedNumber = GetRandomNumberForFamily(request.SubAccountEmail, out responseCode);
        //            //db.Booked_Numbers.Add(ReservedNumber);
        //            if (DoesntHaveRegistrationRecord == true)
        //            {

        //                ReservedNumber.Registration = reg;

        //            }
        //            else
        //            {
        //                ReservedNumber.Registration = UserReg;
        //            }
        //            db.Booked_Numbers.Add(ReservedNumber);

        //            if (responseCode == 0)
        //            {
        //                // var setProdactCode = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == ReservedNumber.BookedNumber && x.Email == request.SubAccountEmail && x.ReservationStatus == 1);
        //                ReservedNumber.ProductCode = productList.FirstOrDefault().ProductCode.ToString();
        //                if (request.SubAccountEmail != request.MainAccountEmail)
        //                {
        //                    Access acces = new Access();
        //                    acces.RegID = UserReg.ID;
        //                    acces.BookedNumberID = ReservedNumber.ID;
        //                    acces.AccessTypeID = 1;
        //                    acces.TagName = request.TagName;
        //                    ReservedNumber.IsPrimary = true;
        //                    acces.Booked_Numbers = ReservedNumber;
        //                    db.Access.Add(acces);
        //                    // if the Account family update the tage name in Access table 

        //                }
        //                else
        //                {
        //                    ReservedNumber.TagName = request.TagName; //if the Account Not family update the tage name in Booked Number  table
        //                    ReservedNumber.IsPrimary = false;
        //                }
        //                //db.SaveChanges();

        //                //call commit for the reserved number
        //                VanityLevels vanitylevels = new VanityLevels();
        //                vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == ReservedNumber.VanityLevelId);
        //                string commitPeriod = "";
        //                commitPeriod = vanitylevels.CommitPeriod;
        //                DateTime commitexpiryDate = Intervalfun(commitPeriod);
        //                ReservedNumber.CommitReservationTime = DateTime.Now;
        //                ReservedNumber.BookingStatus = 0;
        //                ReservedNumber.ReservationStatus = (int)ReservationType.commit;
        //                ReservedNumber.BookingExpiryDate = commitexpiryDate;
        //                ReservedNumber.IsDealerReg = true;


        //                AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = request.SubAccountEmail, ContactID = Convert.ToInt32(UserReg.CustomerID) });
        //                if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Register API , Email=" + ReservedNumber.Registration.Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
        //                    throw new ApplicationException();
        //                }

        //                // booked_numbers.Registration.AccountNumber = AddAccounts.Data.AccountNo;
        //                if (DoesntHaveRegistrationRecord == true)
        //                {

        //                    ReservedNumber.Registration.CustomerID = UserReg.CustomerID;
        //                }

        //                ReservedNumber.CRMAccountID = AddAccounts.Data.AccountNo;

        //                LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
        //                LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = UserReg.CustomerID, description = "Booked Number: " + ReservedNumber.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });

        //                //db.SaveChanges();

        //                // call the ScheduleRecharge API for saving the Extra Amout for the sub Accounts in the Extra Table  
        //                if (request.AllowanceAmount != 0)
        //                {
        //                    db.SaveChanges();
        //                    var userAddOn = new UserSelectedAddOns() { RegID = ReservedNumber.RegId ?? UserReg.ID, CreationDate = DateTime.Now, ProcessID = 2, StatusId = 1, BookedNumberId = ReservedNumber.ID };
        //                    userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
        //                    userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
        //                    {
        //                        AddOnID = 2,
        //                        Value = request.AllowanceAmount.ToString()
        //                    });

        //                    db.UserSelectedAddOns.Add(userAddOn);
        //                }
        //                // db.SaveChanges();

        //                // call the AutoRechargeDetails Api For saveing the AutoTopUP value if it Existing
        //                if (request.IsMonthlyAllowance == true)
        //                {
        //                    // var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == UserReg.ID && x.IsActive && x.PaymentType == 1);
        //                    objThreshold = new Threshold()
        //                    {
        //                        RegId = ReservedNumber.RegId ?? UserReg.ID,
        //                        Amount = request.AllowanceAmount,
        //                        //MinimumRechargeBalance = Convert.ToDecimal(10),
        //                        IsActive = 1,
        //                        LastUpdate = DateTime.Now,
        //                        //CardId = userCreditCard.CreditID,
        //                        TypeID = 3,
        //                        BookedNumberID = ReservedNumber.ID

        //                    };
        //                    db.Threshold.Add(objThreshold);

        //                    // 
        //                    db.SaveChanges();

        //                    responseCode = 0;
        //                    return ValidatAndRegistFMobj;
        //                }
        //                else
        //                {
        //                    // db.Booked_Numbers.Add(ReservedNumber);
        //                    db.SaveChanges();
        //                    responseCode = 0;
        //                    return ValidatAndRegistFMobj;
        //                }


        //            }
        //            else
        //            {
        //                responseCode = -8;
        //                return ValidatAndRegistFMobj;
        //            }




        //        }
        //        else
        //        {
        //            responseCode = -5;
        //            return ValidatAndRegistFMobj;
        //        }
        //    }
        //}

        //public booleanResult CancelDealerRegistertion(string MSISDN, out int responseCode)
        //{
        //    booleanResult cancelDelarRegistertion = new booleanResult();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 0 && x.IsDealerReg == true);

        //        if (BookedNumber != null)
        //        {
        //            responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
        //            if (responseCode == 0)
        //            {
        //                BookedNumber.ReservationStatus = (int)ReservationType.cancel;
        //                BookedNumber.CancelReservationTime = DateTime.Now;
        //                var registration = db.Registration.FirstOrDefault(x => x.ID == BookedNumber.RegId && x.IsDealerReg == true);

        //                if (registration != null)
        //                {
        //                    registration.Email = string.Empty;
        //                    registration.DeviceId = string.Empty;

        //                }

        //                db.SaveChanges();

        //            }

        //        }
        //        else
        //        {
        //            responseCode = -3;
        //            return cancelDelarRegistertion;
        //        }
        //        responseCode = 0;
        //        return cancelDelarRegistertion;

        //    }
        //}

        //public Booked_Numbers GetRandomNumberForFamily(string email, out int responseCode)
        //{
        //    Booked_Numbers RandomNumbersResponseobj = new Booked_Numbers();
        //    string MSISDN = string.Empty;

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        //var registrationTbl = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        //if (registrationTbl != null)
        //        //{

        //        var numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "ExternalApis_GetRandomNumberForFamily", null, email);
        //        if (numberCollection.Numbers != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
        //        {
        //            if (numberCollection.Numbers[0].Value != null)
        //            {
        //                MSISDN = numberCollection.Numbers[0].Value;
        //                if (MSISDN.StartsWith("0")) MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
        //                DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);

        //                string bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
        //                Booked_Numbers RandomNumbers = new Booked_Numbers();
        //                // RandomNumbers.RegId = registrationTbl.ID;
        //                RandomNumbers.BookedNumber = MSISDN;
        //                RandomNumbers.ReservationTime = DateTime.Now;
        //                RandomNumbers.ReservationStatus = (int)ReservationType.initial;
        //                RandomNumbers.BookingStatus = 0;
        //                RandomNumbers.NumberBookingCode = bookingCode;
        //                RandomNumbers.BookingExpiryDate = InitialexpiryDate;
        //                RandomNumbers.Email = email;
        //                RandomNumbers.UserIP = "10.10.10.10";
        //                RandomNumbers.VanityLevelId = (int)VanityLevelId.Free;
        //                RandomNumbers.Language = "en";
        //                //db.Booked_Numbers.Add(RandomNumbers);
        //                // db.SaveChanges();
        //                responseCode = 0;
        //                RandomNumbersResponseobj = RandomNumbers;
        //                return RandomNumbersResponseobj;
        //            }


        //            else
        //            {
        //                responseCode = -1;
        //                return RandomNumbersResponseobj;
        //            }

        //        }
        //        //else
        //        //{
        //        //    responseCode = -1;
        //        //    return RandomNumbersResponseobj;
        //        //}


        //        //}
        //        else
        //        {
        //            responseCode = -1;
        //            return RandomNumbersResponseobj;
        //        }
        //    }
        //}

        //public booleanResult ChangeEmail(string OldEmail, string NewEmail, out int responseCode)
        //{
        //    List<string> productcategory = new List<string>();
        //    POPlanServices client = new POPlanServices();
        //    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
        //    List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
        //    booleanResult ChangeEmail = new booleanResult();
        //    RegexUtilities regUtil = new RegexUtilities();
        //    string verficationCode = string.Empty;
        //    Core.Integration.CAS_ServicesIntegration CAS = new Core.Integration.CAS_ServicesIntegration();
        //    string notificationResponse = null;
        //    string AccountNumber = null;
        //    NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.Email == OldEmail);
        //        if (user == null)
        //        {
        //            responseCode = -5;
        //            return ChangeEmail;
        //        }
        //        List<Booked_Numbers> bookednumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
        //        bool iSEmailUpdatedInCAS = false;
        //        bool iSEmailUpdatedInNotificationEngine = true;
        //        HttpClientContext.Add("RegId", user.ID);
        //        var readCustomerObj = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = user.CustomerID });


        //        List<string> listOfProdactCodes = bookednumber.Select(x => x.ProductCode).Distinct().ToList();
        //        foreach (var listOfProdactCode in listOfProdactCodes)
        //        {
        //            int productId = int.Parse(listOfProdactCode);
        //            if (productId == 0)
        //            {
        //                productId = int.Parse(user.ProductCode);
        //            }
        //            Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
        //            productcategory.Add(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value);

        //        }
        //        #region ---------Validations----------


        //        if (!regUtil.IsValidEmail(NewEmail))
        //        {
        //            responseCode = -3;
        //            return ChangeEmail;
        //        }
        //        else
        //        {
        //            VerifiEmailAddress(NewEmail);
        //        }
        //        if (!AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
        //        {
        //            responseCode = -3;
        //            return ChangeEmail;
        //        }

        //        else if (db.Registration.Any(p => p.Email.Equals(NewEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
        //        {
        //            responseCode = -2;
        //            return ChangeEmail;
        //        }
        //        else if (db.Registration.Any(p => p.Email.Equals(NewEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive)))
        //        {
        //            responseCode = -4;
        //            return ChangeEmail;
        //        }



        //        #endregion ---------Validations----------

        //        Booked_Numbers ActiveNumber = bookednumber.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);

        //        #region ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------

        //        #region ---------Update email in CAS & SRE----------

        //        if (ActiveNumber != null)
        //        {
        //            iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, NewEmail);
        //        }

        //        #endregion ---------Update email in CAS & SRE----------

        //        if (iSEmailUpdatedInCAS)
        //        {
        //            //string InvokedMethodName = string.IsNullOrEmpty(ClientContext.InvokedMethodName()) ? System.Web.HttpContext.Current.Items["MethodName"].ToString() : ClientContext.InvokedMethodName();
        //            NotificationEngine notification = new NotificationEngine();
        //            List<EventParam> parameterList = new List<EventParam>();
        //            parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = OldEmail });
        //            parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "FALSE" });
        //            parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "TRUE" });
        //            parameterList.Add(new EventParam() { Name = "NewEmail", Value = NewEmail });
        //            notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", OldEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.OldEmail").GetAwaiter().GetResult();

        //            if (!CommonUtilites.UpdateNotification(user.ID, OldEmail, "UpdateEmail", null, NewEmail))
        //            {
        //                LP.Core.Utilities.Logging.LPLogger.Error("UpdateNotificationFailed,UpdateEmail");
        //                iSEmailUpdatedInNotificationEngine = false;
        //            }

        //            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
        //            List<@params> param = new List<@params>();
        //            param.Add(new @params { key = "email", value = NewEmail });
        //            param.Add(new @params { key = "code", value = verficationCode });
        //            string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);

        //            parameterList = new List<EventParam>();
        //            parameterList.Add(new EventParam() { Name = "URL_VerificationCode_DP", Value = Url });
        //            parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = NewEmail });
        //            parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "TRUE" });
        //            parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "FALSE" });
        //            parameterList.Add(new EventParam() { Name = "ScheduleTime", Value = "0.00:00:01" });
        //            parameterList.Add(new EventParam() { Name = "NewEmail", Value = NewEmail });
        //            notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", NewEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.NewEmail").GetAwaiter().GetResult();


        //            #endregion ---------Send-Notification And Update Email----------

        //            if (iSEmailUpdatedInNotificationEngine)
        //            {




        //                #region ---------Update email in TaxInvoiceSystem----------

        //                //TaxInvoiceSystemWrapper.Customer(new Core.TaxInvoiceSystemIntegration.CustomerRequest { CRMCustomerID = user.CustomerID, Email = updateEmailRequest.NewEmail, MSISDN = ActiveNumber.BookedNumber, Name = readCustomerObj?.Data?.firstname });

        //                #endregion ---------Update email in TaxInvoiceSystem----------

        //                #region ---------Update email in SRE----------

        //                client.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = ActiveNumber.BookedNumber, Email = NewEmail }, out resultCode);

        //                #endregion ---------Update email in SRE----------
        //                #region ---------Update email in CRM----------
        //                if (user.AccountNumber != null)
        //                {
        //                    AccountNumber = user.AccountNumber;
        //                }
        //                else
        //                {
        //                    AccountNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID).CRMAccountID;
        //                }

        //                if (!productcategory.Contains("Family"))
        //                {
        //                    CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = NewEmail, Action_Level = 1 });
        //                }
        //                else
        //                {
        //                    CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = NewEmail, accountno = AccountNumber, Action_Level = 2 });
        //                }

        //                // NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
        //                UpdateCustomerPreferences.ChangeEmail(new Core.NotificationIntegration.NotificationContract.ChangEmailRequest()
        //                {
        //                    oldEmail = OldEmail,
        //                    NewEmail = NewEmail,
        //                    WaitResponse = true
        //                }
        //               );

        //                //     UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
        //                //     {
        //                //         Email = NewEmail,
        //                //         MSISDN = new List<string>() { ActiveNumber.BookedNumber }
        //                //,
        //                //         OperationType = "UPDATEEMAIL",
        //                //         WaitResponse = false
        //                //     }
        //                //);


        //                #endregion ---------Update email in CRM----------

        //                #region ---------Update email in selfCare DB----------

        //                user.Email = NewEmail;
        //                user.IsEmailVerified = false;
        //                foreach (var item in bookednumber)
        //                {
        //                    item.Email = NewEmail;
        //                }
        //                string CurrentsessionID = ClientContext.APISessionId();
        //                CommonSession.ClearSessionsDBExceptSessionID(OldEmail, CurrentsessionID);
        //                //--------------------Old Table--------------
        //                //var currentSession = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(z => z.APIKey == "Email" && (z.APIValue == OldEmail) && z.WSCAPISessionID == CurrentsessionID);
        //                //if (currentSession != null)
        //                //{
        //                //    currentSession.APIValue = NewEmail;
        //                //}
        //                //db.SaveChanges();
        //                //--------------------New Table--------------
        //                var currentSession = db.WSCSession.Include("WSCSessionData").OrderByDescending(p => p.ID).FirstOrDefault(z => /*z.APIKey == "Email" && (z.APIValue == currentEmail) &&*/ z.WSCAPISessionID == CurrentsessionID);
        //                if (currentSession != null && currentSession.WSCSessionData.Count > 0)
        //                {
        //                    currentSession.WSCSessionData.FirstOrDefault(x => x.APIKey == "Email").APIValue = NewEmail;
        //                }
        //                db.SaveChanges();
        //                #endregion ---------Update email in TaxInvoiceSystem DB----------
        //            }
        //            else
        //            {
        //                // CAS-Rollback
        //                iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, OldEmail);
        //                responseCode = -6;
        //                return ChangeEmail;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -6;
        //            return ChangeEmail;
        //        }





        //        responseCode = 0;
        //        return ChangeEmail;
        //    }
        //}

        //public CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber, out int responseCode)
        //{
        //    int RegId;
        //    DateTime? CheckPaymentDate = null;
        //    DateTime? CreationDate = null;
        //    CreditCardDetailsResponse CreditCardDetailsobj = new CreditCardDetailsResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registrationRegId = db.Registration.FirstOrDefault(x => x.AccountNumber == CRMAccountNumber);
        //        if (registrationRegId == null)
        //        {
        //            Booked_Numbers bookedNumberRegId = db.Booked_Numbers.FirstOrDefault(x => x.CRMAccountID == CRMAccountNumber && x.ReservationStatus == 3 && x.BookingStatus == 1);

        //            if (bookedNumberRegId == null)
        //            {
        //                responseCode = -5;
        //                return CreditCardDetailsobj;
        //            }
        //            RegId = bookedNumberRegId.RegId ?? 0;
        //        }
        //        else
        //        {
        //            RegId = registrationRegId.ID;
        //        }
        //        bool IsActive = db.Booked_Numbers.Any(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1);

        //        if (IsActive)
        //        {

        //            UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);

        //            var paymentgateway = new PaymentGateWayAPIs();
        //            if (credit != null)
        //            {
        //                LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
        //                if (!string.IsNullOrWhiteSpace(creditCard.ExpiryDate))
        //                {
        //                    DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
        //                    if (!string.IsNullOrEmpty(creditCard.CheckPaymentDate.ToString())) CheckPaymentDate = (DateTime)creditCard.CheckPaymentDate;
        //                    if (!string.IsNullOrEmpty(creditCard.CreationDate.ToString())) CreationDate = (DateTime)creditCard.CreationDate;


        //                    CreditCardDetailsobj.HolderName = creditCard.HolderName;
        //                    CreditCardDetailsobj.CARDNO = creditCard.CARDNO;
        //                    CreditCardDetailsobj.CardType = creditCard.CardType;
        //                    CreditCardDetailsobj.ExpiryDate = ExpiryDate;
        //                    CreditCardDetailsobj.CheckPaymentDate = CheckPaymentDate;
        //                    CreditCardDetailsobj.CreationDate = CreationDate;

        //                    responseCode = 0;
        //                    return CreditCardDetailsobj;


        //                }
        //                else
        //                {
        //                    responseCode = -3;
        //                    return CreditCardDetailsobj;
        //                }
        //            }
        //            else
        //            {
        //                responseCode = -3;
        //                return CreditCardDetailsobj;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -6;
        //            return CreditCardDetailsobj;
        //        }

        //    }

        //    responseCode = 0;
        //    return CreditCardDetailsobj;

        //}

        //public DataContact.DealerAppOnboarding.booleanResult CancelInitialReservation(string MSISDN, string Email)
        //{
        //    DataContact.DealerAppOnboarding.booleanResult Result = new DataContact.DealerAppOnboarding.booleanResult();
        //    Registration user = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        user = db.Registration.FirstOrDefault(x => x.Email == Email);
        //        if (user == null)
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
        //            return Result;
        //        }

        //        if (!MSISDN.StartsWith(COUNTRY_CODE))
        //        {
        //            MSISDN = COUNTRY_CODE + MSISDN;
        //        }

        //        var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && z.RegId == user.ID).ToList();
        //        int responseCode = -1;

        //        if (bookedNumber == null || bookedNumber.Count < 1)
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //            return Result;
        //        }
        //        foreach (var number in bookedNumber)
        //        {
        //            Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
        //            if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
        //            {
        //                responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
        //                if (responseCode == 0)
        //                {
        //                    try
        //                    {

        //                        number.ReservationStatus = (int)ReservationType.cancel;
        //                        number.CancelReservationTime = DateTime.Now;
        //                        ValidateVanityNumberWithPlans.CancelUserSelectedPlan(user.ID);
        //                        if (MNPNumber != null)
        //                        {
        //                            MNPNumber.ReservationStatus = (int)ReservationType.cancel;
        //                            MNPNumber.CancelReservationTime = DateTime.Now;
        //                        }
        //                        UpdatePromoCode(number.PromotionID ?? 0);
        //                        db.SaveChanges();
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                        responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
        //                        number.ReservationStatus = (int)ReservationType.initial;
        //                        db.SaveChanges();
        //                    }
        //                }

        //            }
        //        }
        //        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Result;
        //    }
        //}

        //public DataContact.DealerAppOnboarding.booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        //{
        //    DataContact.DealerAppOnboarding.booleanResult Result = new DataContact.DealerAppOnboarding.booleanResult();
        //    //int regId = 0;
        //    //string DeviceID = null;
        //    //string Email = null;
        //    Registration user = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        user = db.Registration.FirstOrDefault(x => x.Email == Email);

        //        if (user == null)
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
        //            return Result;
        //        }

        //        if (!MSISDN.StartsWith(COUNTRY_CODE))
        //        {
        //            MSISDN = COUNTRY_CODE + MSISDN;
        //        }

        //        var bookedNumber = user.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.commit || z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
        //        int responseCode = -1;

        //        if (bookedNumber == null || bookedNumber.Count < 1)
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //            return Result;
        //        }
        //        foreach (var number in bookedNumber)
        //        {
        //            Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
        //            if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.commit))
        //            {
        //                try
        //                {
        //                    number.BookingExpiryDate = number.BookingExpiryDate.Value.AddDays(ExtensionPeriodinDays);
        //                    db.SaveChanges();
        //                }
        //                catch (Exception ex)
        //                {
        //                    LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
        //                    number.ReservationStatus = (int)ReservationType.initial;
        //                    db.SaveChanges();
        //                }
        //            }
        //        }

        //        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Result;
        //    }
        //}

        //public List<DataContact.DealerAppOnboarding.BookedNumberV2> GetAllUserBookedNumbers(string Email, out int result)
        //{
        //    string _vanityNobillCS = null;
        //    int _eventId = 0;
        //    int _promoId = 0;
        //    Dictionary<string, string> _promoDetails = new Dictionary<string, string>();

        //    bool IsUserHasActiveNumber;
        //    decimal _simPrice;
        //    List<Booked_Numbers> numbers = new List<Booked_Numbers>();
        //    List<Booked_Numbers> AllBookedNumberId = new List<Booked_Numbers>();
        //    List<Access> accesses = new List<Access>();
        //    SREServices.PlanPrice price = new SREServices.PlanPrice();
        //    Dictionary<string, string> _PromoDetails = new Dictionary<string, string>();
        //    result = 0;
        //    using (WSCEntities context = new WSCEntities())
        //    {
        //        var UserReg = context.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
        //        if (UserReg == null)
        //        {
        //            return new List<DataContact.DealerAppOnboarding.BookedNumberV2>();
        //        }

        //        numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == 4 || x.ReservationStatus == 5)).ToList<Booked_Numbers>();
        //        accesses = context.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial || x.Booked_Numbers.ReservationStatus == 4 || x.Booked_Numbers.ReservationStatus == 5)/* && x.Booked_Numbers.BookingExpiryDate > DateTime.Now*/) && x.AccessTypeID == 1).ToList();
        //        IsUserHasActiveNumber = context.Booked_Numbers.Any(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //        List<ESimDetails> _esimDetails = context.ESimDetails.Where(x => x.RegID == UserReg.ID).ToList<ESimDetails>();
        //        POPlanServices clientPoplan = new POPlanServices();
        //        Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
        //        List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

        //        List<DataContact.DealerAppOnboarding.BookedNumberV2> response = new List<DataContact.DealerAppOnboarding.BookedNumberV2>();
        //        foreach (var number in numbers)
        //        {

        //            int productId = int.Parse(number.ProductCode);
        //            if (productId == 0)
        //            {
        //                productId = int.Parse(number.ProductCode);
        //            }

        //            Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

        //            int SavedPlanResponseCode = 0;
        //            SavedPlanResponse SavedPlanResponse = GetSavesdPlan(number.BookedNumber, out SavedPlanResponseCode);

        //            if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
        //            {
        //                if (SavedPlanResponse.Plan != null)
        //                {
        //                    int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
        //                    if (savedPlansIds != null)
        //                    {
        //                        using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
        //                        {
        //                            price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
        //                        }
        //                    }
        //                }
        //            }

        //            VanityLevels vanitydetails = new VanityLevels();
        //            if (number.VanityLevelId.HasValue)
        //                vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
        //            LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), number.ReservationStatus.ToString());
        //            string reservationDate = string.Empty;
        //            reservationDate = number.ReservationTime.ToWSCFormat();

        //            if (IsUserHasActiveNumber)
        //            {
        //                if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsAdditionalSIMFree").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
        //                {
        //                    _simPrice = vanitydetails.PriceWithoutPlan;
        //                }
        //                else
        //                {
        //                    _simPrice = 0;
        //                }

        //            }
        //            else
        //            {
        //                if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
        //                {
        //                    _simPrice = vanitydetails.PriceWithoutPlan;
        //                }
        //                else
        //                {
        //                    _simPrice = 0;
        //                }
        //            }

        //            if (number.ReservationTime < VantiyCheckDate)
        //            {
        //                _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
        //            }
        //            else
        //            {
        //                _eventId = vanitydetails.EventID;
        //                _promoId = vanitydetails.PromotionID;
        //                _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
        //            }


        //            DataContact.DealerAppOnboarding.BookedNumberV2 bookedNumber = new DataContact.DealerAppOnboarding.BookedNumberV2()
        //            {
        //                MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
        //                BookingCode = number.NumberBookingCode,
        //                ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
        //                ReservationDate = reservationDate,
        //                StatusDesc = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
        //                StatusID = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
        //                PromoCode = number?.PromoCode?.Code,
        //                VanityID = number.VanityLevels.VanityID,
        //                VanityDesc = vanitydetails.Description,
        //                VanityPrice = vanitydetails.Price,
        //                SimPrice = _simPrice,
        //                VanityNobillCS = _vanityNobillCS,/*vanitydetails.NOBILL_CS_Name*/
        //                VanityCommitmentPeriod = vanitydetails.CommitmentPeriod,
        //                Email = UserReg.Email,
        //                CRMAccountNo = number.CRMAccountID,
        //                ProductCode = number.ProductCode,
        //                PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
        //                IsPrimary = number.IsPrimary,
        //                PaymentTransactionID = number.ServicePayment?.PAYID,
        //                TagName = number.TagName,
        //                DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
        //                IsDealerReg = number.IsDealerReg,
        //                EventId = _eventId/*vanitydetails.EventID*/,
        //                PromoId = _promoId,/*vanitydetails.PromotionID,*/
        //                PromoDetails = _promoDetails, /*/*new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },*/
        //                IsMNP = number.IsMNP,
        //                IsEsim = _esimDetails.Any(x => x.BookedNumberID == number.ID && x.IsESIM == true && x.IsValid == true),
        //                OperatorId = number.OperatorId ?? 0,
        //                CancelReservationTime = number.CancelReservationTime.ToWSCFormat()





        //            };
        //            response.Add(bookedNumber);
        //        }

        //        foreach (var access in accesses)
        //        {

        //            int SavedPlanResponseCode = 0;
        //            SavedPlanResponse SavedPlanResponse = GetSavesdPlan(access.Booked_Numbers.BookedNumber, out SavedPlanResponseCode);

        //            if (SavedPlanResponseCode == 0 && SavedPlanResponse.Plan != null)
        //            {
        //                int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
        //                if (savedPlansIds != null)
        //                {
        //                    using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
        //                    {
        //                        price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } });
        //                    }
        //                }
        //            }
        //            int productId = int.Parse(access.Booked_Numbers.ProductCode);
        //            if (productId == 0)
        //            {
        //                productId = int.Parse(access.Booked_Numbers.ProductCode);
        //            }
        //            Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
        //            VanityLevels vanitydetails = new VanityLevels();
        //            if (access.Booked_Numbers.VanityLevelId.HasValue)
        //                vanitydetails = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == access.Booked_Numbers.VanityLevelId).FirstOrDefault();
        //            LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), access.Booked_Numbers.ReservationStatus.ToString());
        //            string reservationDate = string.Empty;
        //            reservationDate = access.Booked_Numbers.ReservationTime.ToWSCFormat();
        //            if (!(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM") != null ? bool.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "IsFreeSIM").Value) : false) && vanitydetails.Price == 0 && price.NetCost == 0)
        //            {
        //                _simPrice = vanitydetails.PriceWithoutPlan;
        //            }
        //            else
        //            {
        //                _simPrice = 0;
        //            }
        //            if (access.Booked_Numbers.ReservationTime < VantiyCheckDate)
        //            {
        //                _vanityNobillCS = vanitydetails.NOBILL_CS_Name;
        //            }
        //            else
        //            {
        //                _eventId = vanitydetails.EventID;
        //                _promoId = vanitydetails.PromotionID;
        //                _promoDetails = new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } };
        //            }
        //            DataContact.DealerAppOnboarding.BookedNumberV2 bookedNumber = new DataContact.DealerAppOnboarding.BookedNumberV2()
        //            {
        //                MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
        //                BookingCode = access.Booked_Numbers.NumberBookingCode,
        //                ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
        //                ReservationDate = reservationDate,
        //                StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
        //                StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
        //                PromoCode = access.Booked_Numbers?.PromoCode?.Code,
        //                VanityID = access.Booked_Numbers.VanityLevels.VanityID,
        //                VanityDesc = vanitydetails.Description,
        //                VanityPrice = price.NetCost != 0 ? vanitydetails.Price : vanitydetails.PriceWithoutPlan,
        //                SimPrice = _simPrice,
        //                VanityNobillCS = _vanityNobillCS,/*vanitydetails.NOBILL_CS_Name*/
        //                Email = access.Booked_Numbers.Registration.Email,
        //                CRMAccountNo = access.Booked_Numbers.CRMAccountID?.ToString(),
        //                ProductCode = access.Booked_Numbers.ProductCode,
        //                PromotionalPlans = vanitydetails.VanityLevelPromotions.Select(x => new PromotionalPlan { Name = x.Name, Type = x.Type, Unit = x.Unit, Value = x.Value }).ToList(),
        //                PaymentTransactionID = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
        //                TopupAmount = 0,
        //                IsPrimary = access.Booked_Numbers.IsPrimary,
        //                TagName = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.TagName : "",
        //                DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
        //                EventId = _eventId/*vanitydetails.EventID*/,
        //                PromoId = _promoId,/*vanitydetails.PromotionID,*/
        //                PromoDetails = _promoDetails, /*/*new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },*/
        //                IsDealerReg = access.Booked_Numbers.IsDealerReg,
        //                IsMNP = access.Booked_Numbers.IsMNP,
        //                IsEsim = _esimDetails.Any(x => x.BookedNumberID == access.Booked_Numbers.ID && x.IsESIM == true && x.IsValid == true),
        //                OperatorId = access.Booked_Numbers.OperatorId ?? 0,
        //                CancelReservationTime = access.Booked_Numbers.CancelReservationTime.ToWSCFormat()
        //            };
        //            response.Add(bookedNumber);
        //        }

        //        result = 0;
        //        return response;
        //    }
        //}

        //public booleanResult ReBookExpiredNumber(string expiredMSISDN, string email, int extensionPeriodinDays)
        //{
        //    DataContact.DealerAppOnboarding.booleanResult Result = new DataContact.DealerAppOnboarding.booleanResult();
        //    Booked_Numbers ModifyBookNumberRecord = new Booked_Numbers();
        //    int responseCode = -1;
        //    if (extensionPeriodinDays == 0)
        //    {
        //        extensionPeriodinDays = DefultExtensionPeriodinDays;
        //    }
        //    RegexUtilities regUtil = new RegexUtilities();
        //    if (!regUtil.IsValidEmail(email))
        //    {
        //        Result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //        return Result;
        //    }
        //    using (WSCEntities context = new WSCEntities())
        //    {

        //        Registration UserReg = context.Registration/*.Include("Booked_Numbers")*/.FirstOrDefault(x => x.Email == email && x.IsActive);
        //        if (UserReg == null)
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
        //            return Result;
        //        }
        //        else
        //        {
        //            if (!expiredMSISDN.StartsWith(COUNTRY_CODE))
        //            {
        //                expiredMSISDN = COUNTRY_CODE + expiredMSISDN;
        //            }
        //            List<Booked_Numbers> UserBookedNumbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID).ToList<Booked_Numbers>();
        //            if (UserBookedNumbers.Any(x => x.ReservationStatus == 3 && x.BookingStatus == 1))
        //            {
        //                if (UserBookedNumbers.Any(x => x.BookedNumber == expiredMSISDN))
        //                {
        //                    NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(expiredMSISDN);

        //                    if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
        //                    {
        //                        responseCode = NumberBookingAPIs.ReserveVanityNumber(expiredMSISDN, numberResponse.Number.Category);
        //                        if (responseCode != 0)
        //                        {
        //                            Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
        //                            return Result;
        //                        }
        //                        else
        //                        {
        //                            // bool CheckPaymentFromServicePayment = false;
        //                            ModifyBookNumberRecord = UserBookedNumbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN);
        //                            //Booked_Numbers ModifyBookNumberRecord = context.Booked_Numbers.OrderByDescending(x=>x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN && x.RegId==UserReg.ID);
        //                            bool CheckPayment = context.UserSelectedPlan.Any(x => x.BookedNumberId == ModifyBookNumberRecord.ID && x.ServicePaymentId != null);
        //                            //if (CheckPayment!=null) CheckPaymentFromServicePayment = context.ServicePayment.Any(x => x.ID == CheckPayment.ServicePaymentId && x.IsConfirmed == true && x.IsServiceDelivered == true);
        //                            if (CheckPayment) ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.commit;
        //                            else ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.initial;
        //                            ModifyBookNumberRecord.BookingExpiryDate = DateTime.Now.AddDays(extensionPeriodinDays);
        //                            if (ModifyBookNumberRecord.CancelReservationTime != null) { ModifyBookNumberRecord.CancelReservationTime = null; }

        //                            context.SaveChanges();
        //                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                            return Result;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
        //                        return Result;
        //                    }

        //                }
        //                else
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //                    return Result;
        //                }
        //            }
        //            else
        //            {
        //                if (!UserBookedNumbers.Any(x => x.ReservationStatus == 3 || x.ReservationStatus == 1))
        //                {
        //                    if (UserBookedNumbers.Any(x => x.BookedNumber == expiredMSISDN))
        //                    {
        //                        NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(expiredMSISDN);

        //                        if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
        //                        {
        //                            responseCode = NumberBookingAPIs.ReserveVanityNumber(expiredMSISDN, numberResponse.Number.Category);
        //                            if (responseCode != 0)
        //                            {
        //                                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
        //                                return Result;
        //                            }
        //                            else
        //                            {
        //                                ModifyBookNumberRecord = context.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN && x.RegId == UserReg.ID);
        //                                // Booked_Numbers ModifyBookNumberRecord = UserBookedNumber.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == expiredMSISDN);
        //                                bool CheckPayment = context.UserSelectedPlan.Any(x => x.BookedNumberId == ModifyBookNumberRecord.ID && x.ServicePaymentId != null);

        //                                if (CheckPayment) ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.commit;
        //                                else ModifyBookNumberRecord.ReservationStatus = (int)ReservationType.initial;
        //                                ModifyBookNumberRecord.BookingExpiryDate = DateTime.Now.AddDays(extensionPeriodinDays);
        //                                if (ModifyBookNumberRecord.CancelReservationTime != null) { ModifyBookNumberRecord.CancelReservationTime = null; }
        //                                context.SaveChanges();
        //                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                                return Result;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
        //                            return Result;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //                        return Result;
        //                    }
        //                }
        //                else
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
        //                    return Result;
        //                }
        //            }
        //        }
        //    }

        //}

        //public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        //{
        //    bool result = false;
        //    responseCode = 1;
        //    string comment = string.Empty;
        //    ResponseCode responseCode1;
        //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        try
        //        {

        //            NobillRechargeConfiguration nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Amount_From_Card);
        //            ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
        //            OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
        //            PostEventData postEventData = new PostEventData();


        //            if (status == ePaymentStatus.COMPLETED)
        //            {
        //                if (servicepayment != null)
        //                {
        //                    if (!servicepayment.IsServiceDelivered /*|| servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge*/)
        //                    {
        //                        var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
        //                        Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
        //                        //paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
        //                        if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
        //                        {
        //                            var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
        //                            if (cardInfo.CARDNO != null)
        //                            {
        //                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
        //                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
        //                            }
        //                            else
        //                            {
        //                                comment = "ApplePay;" + servicepayment.PAYID;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            comment = "ApplePay;" + servicepayment.PAYID;
        //                        }
        //                        responseCode = CreditManagementAPIs.AccountAdjustment(servicepayment.MSISDN, Convert.ToDecimal(servicepayment.Amount), Guid.NewGuid().ToString(), nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
        //                        if (responseCode == 0)
        //                        {

        //                            /*if (*/
        //                            UpdateServiceStatus(paymentTransactionId, ServiceStatus.Success, out responseCode1);/*)*/
        //                                                                                                                //{
        //                            if (responseCode == 0)
        //                            {
        //                                onetimerechargebycardlog.Status = 1;

        //                                db.SaveChanges();
        //                                return true;
        //                            }
        //                            //}
        //                        }
        //                        else
        //                        {
        //                            responseCode = -1;
        //                            UpdateServiceStatus(paymentTransactionId, ServiceStatus.Success, out responseCode1);
        //                            //UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.FailedPermanently);
        //                            return false;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        responseCode = 0;
        //                        return true;
        //                    }
        //                }
        //                else
        //                {
        //                    responseCode = -2;
        //                    return false;
        //                }
        //            }
        //            else if (status == ePaymentStatus.DECLINED)
        //            {

        //                var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
        //                if (oneTimeRechargeByCardLog != null)
        //                    oneTimeRechargeByCardLog.Status = 0;//(int)RechargServiceStatus.Failed;
        //                db.SaveChanges();
        //                responseCode = 5;
        //                return true;
        //            }
        //            else
        //            {
        //                responseCode = 5;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
        //        }

        //    }
        //    return result;
        //}

        //public GetInitialCustomersForCertainPeriodResponse GetInitialCustomersForCertainPeriod(DateTime fromDate, DateTime toDate, out int responseCode)
        //{
        //    responseCode = 0;
        //    GetInitialCustomersForCertainPeriodResponse results = new GetInitialCustomersForCertainPeriodResponse();

        //    //DateTime period = IntervalfunOpposite(periodToGetInitialNumbers);
        //    using (WSCEntities context = new WSCEntities())
        //    {
        //        results.BookedNumbers = new List<string>();
        //        List<Booked_Numbers> Numbers = context.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.initial && x.Email != null && (x.ReservationTime <= toDate && x.ReservationTime >= fromDate)).ToList();
        //        if (Numbers.Count > 0)
        //        {
        //            results.BookedNumbers.AddRange(Numbers.Select(x => x.BookedNumber));
        //            results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return results;

        //        }
        //        results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return results;
        //    }
        //}


        //public GetCustomerPropertiesResponse GetCustomerProperties(string MSISDN, List<string> properties, out int responseCode)
        //{

        //    responseCode = 0;
        //    GetCustomerPropertiesResponse results = new GetCustomerPropertiesResponse();

        //    using (WSCEntities context = new WSCEntities())
        //    {
        //        Booked_Numbers NumberDetails = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
        //        if (NumberDetails != null)
        //        {
        //            if (properties.Count > 0)
        //            {
        //                foreach (var propertie in properties)
        //                {
        //                    if (propertie.ToLower() == "simtype")
        //                    {
        //                        ESimDetails SimTypeDetail = context.ESimDetails.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID && x.IsValid == true);
        //                        if (SimTypeDetail != null)
        //                        {
        //                            string _value;
        //                            if (SimTypeDetail.IsESIM == true)
        //                            {
        //                                _value = "eSim";
        //                            }
        //                            else
        //                            {
        //                                _value = "Normal";
        //                            }
        //                            results.CustomerProperty = new List<CustomerProperty>()
        //                            {
        //                                new CustomerProperty
        //                                {
        //                                    Property=propertie,
        //                                    Value=_value
        //                                }
        //                            };

        //                        }
        //                        else
        //                        {
        //                            results.CustomerProperty = new List<CustomerProperty>()
        //                            {
        //                                new CustomerProperty
        //                                {
        //                                    Property=propertie,
        //                                    Value=""
        //                                }
        //                            };
        //                        }

        //                    }
        //                }
        //            }
        //            else
        //            {
        //                responseCode = -1;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -4;
        //        }
        //    }

        //    return results;
        //}




    }
}




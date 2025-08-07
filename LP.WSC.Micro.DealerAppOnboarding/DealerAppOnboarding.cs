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
using LP.WSC.Core.ITgmaDMSIntegration;
using LP.WSC.Micro.Register.API;
using LP.WSC.Core.MNPIntegration;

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
        private string DSTDeviceID = ConfigurationManager.AppSettings["DSTDeviceID"];
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        private static bool IsKuwait = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKuwait"]);


        APIResponse APIResultResponse = null;
        private static string Internal_APIURl = ConfigurationManager.AppSettings["Internal_APIURl"];

        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();

        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"];
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"];
        public OnboardingDetailsResponse GetOnboardingDetails(string Email, bool isSummary, out int responseCode)
        {
            OnboardingDetailsResponse OnboardingDetailsResponseobj = new OnboardingDetailsResponse();

            OnboardingDetailsResponseobj.BookedNumber = new List<BookedNumberV2>();
            OnboardingDetailsResponseobj.SavedPlan = new SavedPlanResponse();
            OnboardingDetailsResponseobj.CustomerDetails = new CustomerDetailsResponse();

            //int responseCode1 = -1;
            //int responseCode2 = -1;
            //int responseCode3 = -1;

            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                    if (UserReg != null)
                    {
                        Booked_Numbers bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserReg.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                        var paymentgateway = new PaymentGateWayAPIs();

                        #region "Mobile App Flag"
                        if (UserReg.IsLoggedin == true)
                        {
                            OnboardingDetailsResponseobj.IsMobileApp = true;
                        }
                        else
                        {
                            OnboardingDetailsResponseobj.IsMobileApp = false;
                        }
                        #endregion



                        #region "CustomerDetails"

                        CustomerDetailsResponse CustomerDetailsResponseobj = new CustomerDetailsResponse();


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
                                CustomerDetailsResponseobj.CardNo = cardInfo.CARDNO == null ? cardInfo.CARDNO : cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4));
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
                            List<DataContact.DealerAppOnboarding.BookedNumber> numbersResponse = GetMainUserBookedNumbers(Email, out result);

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
                        }

                        OnboardingDetailsResponseobj.CustomerDetails = CustomerDetailsResponseobj;
                        #endregion


                        if (bookingNumber != null)
                        {
                            string MSISDN = bookingNumber.BookedNumber;

                            #region "BookedNumbers"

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


                            numbers = db.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber)).ToList<Booked_Numbers>();
                            accesses = db.Access.Include("Booked_Numbers").Include("Booked_Numbers.Registration").Include("Booked_Numbers.ServicePayment").Include("Booked_Numbers.ServicePayment.OneTimeRechargeByCardLog").Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();
                            IsUserHasActiveNumber = db.Booked_Numbers.Any(x => x.RegId == UserReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                            List<ESimDetails> _esimDetails = db.ESimDetails.Where(x => x.RegID == UserReg.ID).ToList<ESimDetails>();

                            POPlanServices clientPoplan = new POPlanServices();
                            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                            List<Core.ExternalProductAPIs.Product> products = clientPoplan.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());

                            List<DataContact.DealerAppOnboarding.BookedNumberV2> response = new List<DataContact.DealerAppOnboarding.BookedNumberV2>();
                            foreach (var number in numbers)
                            {
                                int eNETTransactionCode = 0;
                                double eNETOutStanding = 0;
                                double eNETServiceCharge = 0;

                                if (EnableEnet && isSummary)
                                {
                                    if (number.IsMNP && number.ReservationStatus == 1)
                                    {
                                        string MSISDNEnet = number.BookedNumber.Replace(COUNTRY_CODE, "");
                                        eNETTransactionResponse res = eNetWrapper.TransactionByMSISDN(new eNETTransactionByMSISDNRequest { MSISDN = MSISDNEnet });
                                        eNETTransactionCode = res.TransactionId;

                                        #region OutStanding
                                        string MSISDN_To_Send = number.BookedNumber.Remove(0, 3);
                                        string donorID = string.Empty;
                                        string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                        var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                                        Dictionary<string, string> dict = new Dictionary<string, string>();
                                        foreach (var item in prefixesList)
                                        {
                                            dict.Add(item[0], item[1]);
                                        }

                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                        eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[number.BookedNumber[3].ToString()]);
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
                                        string OTP = "";
                                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == UserReg.ID && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                        if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                        {
                                            OTP = ExistVerification.Code;
                                        }
                                        else
                                        {
                                            responseCode = -4;
                                            return OnboardingDetailsResponseobj;
                                        }
                                        eNETAccountVerificationResponse accountVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID, OTP = OTP });
                                        //eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID });
                                        eNETOutStanding = accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]) ? 0 : accountVerification.CurrentBalance;
                                        eNETServiceCharge = accountVerification.ServiceCharge;
                                        #endregion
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
                                    if (SavedPlanResponse.Plan != null && (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids)))
                                    {
                                        int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                                        if (savedPlansIds != null)
                                        {
                                            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                            {
                                                int ProductCode = 0;
                                                if (UserReg.ProductCode == null) ProductCode = int.Parse(number.ProductCode);
                                                else ProductCode = int.Parse(UserReg.ProductCode);
                                                price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = ProductCode } }, true);
                                            }
                                        }
                                    }
                                }

                                VanityLevels vanitydetails = new VanityLevels();
                                if (number.VanityLevelId.HasValue)
                                    vanitydetails = db.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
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
                                        bool savedPlan = db.UserSelectedPlan.Any(x => x.RegId == UserReg.ID && x.IsPlanPaid && x.PromotionId == -1);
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

                                bool hasLostSIM = db.LostSIMsLogs.Any(x => x.BookedNumberId == number.ID && x.IsReplaced != true);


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
                                    //IsNumberPaid = number.ServicePaymentId == null ? false : true,
                                    //IsPlanPaid = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId)?.IsPlanPaid ?? false,
                                    PromotedESIM = true,
                                    eNETTransactionCode = eNETTransactionCode,
                                    HasLostSIM = hasLostSIM,
                                    MNPOutStanding = eNETOutStanding,
                                    MNPServiceCharge = eNETServiceCharge
                                };

                                if (number.ServicePaymentId != null)
                                {
                                    var numberPayment = db.ServicePayment.FirstOrDefault(x => x.ID == number.ServicePaymentId);
                                    if (numberPayment.IsConfirmed == true || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                                        bookedNumber.IsNumberPaid = true;
                                    else
                                        bookedNumber.IsNumberPaid = false;
                                }
                                else
                                {
                                    bookedNumber.IsNumberPaid = number.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? true : false;
                                }

                                var planSelected = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId);
                                if (planSelected != null)
                                {
                                    if (planSelected.IsPlanPaid)
                                        bookedNumber.IsPlanPaid = true;
                                    else if (planSelected.ServicePaymentId != null)
                                    {
                                        var numberPayment = db.ServicePayment.FirstOrDefault(x => x.ID == planSelected.ServicePaymentId);
                                        if (numberPayment.IsConfirmed == true)
                                            bookedNumber.IsPlanPaid = true;
                                        else
                                            bookedNumber.IsPlanPaid = false;
                                    }
                                    else
                                    {
                                        bookedNumber.IsPlanPaid = false;
                                    }
                                }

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
                                    if (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids))
                                    {
                                        int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                                        if (savedPlansIds != null)
                                        {
                                            using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                            {
                                                price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } }, true);
                                            }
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
                                    vanitydetails = db.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == access.Booked_Numbers.VanityLevelId).FirstOrDefault();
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

                            OnboardingDetailsResponseobj.BookedNumber = response;


                            #endregion

                            if (!string.IsNullOrEmpty(MSISDN))
                            {
                                #region "SavedPlan"

                                List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                SavedPlanResponse SavedPlanResponseObj = new SavedPlanResponse();
                                //Booked_Numbers bookednumberwithpromo = null;
                                Booked_Numbers promoCode = null;
                                POPlanServices clinet = new POPlanServices();

                                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

                                Booked_Numbers bookednumbers = new Booked_Numbers();
                                bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                                if (bookednumbers == null)
                                    bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));

                                if (bookednumbers != null)
                                {
                                    var usercard = db.UserCreditCard.FirstOrDefault(x => x.RegID == bookednumbers.RegId && x.IsActive && x.PaymentType == 1);
                                    var saveplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == bookednumbers.RegId && (x.BookedNumberId == bookednumbers.ID || x.BookedNumberId == null));
                                    var extras = db.UserSelectedAddOns.Where(p => p.RegID == bookednumbers.RegId && (p.BookedNumberId == bookednumbers.ID || p.BookedNumberId == null) && ((p.ProcessID == 1 && p.StatusId == 1) || (p.ProcessID == 2 && p.StatusId == 1))).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                                    if (saveplan != null)
                                    {
                                        ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(x => x.ID == saveplan.ServicePaymentId);
                                        if (servicePayment != null)
                                        {
                                            SavedPlanResponseObj.PaymentTransactionId = servicePayment.PaymentTransactionId;
                                        }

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



                                        if (!string.IsNullOrEmpty(saveplan.PromotionIDs))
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
                                        resultCode = null;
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


                                }

                                OnboardingDetailsResponseobj.SavedPlan = SavedPlanResponseObj;


                                #endregion
                            }

                        }


                        #region "CustomerIdentityDetails + CustomerAddressDetails"
                        UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == UserReg.ID);
                        if (userIdentity != null)
                        {
                            List<ImagesLookup> ImagestypeLookups = db.ImagesLookup.ToList();
                            List<UserIdentityImage> UserImages = new List<UserIdentityImage>();
                            UserIdentityImage UserImage = new UserIdentityImage();
                            foreach (IdentityImages Image in userIdentity.IdentityImages)
                            {
                                UserImage.Image = Image.Base64String;
                                UserImage.ImageType = ImagestypeLookups?.FirstOrDefault(x => x.ID == Image.Type).Name;
                                UserImages.Add(UserImage);
                                UserImage = new UserIdentityImage();
                            }




                            OnboardingDetailsResponseobj.CustomerIdentityDetails = new CustomerIdentity
                            {
                                IDNumber = userIdentity.IDNumber,
                                IDType = userIdentity.IDType,
                                FirstName = userIdentity.FirstName,
                                SecondName = userIdentity.SecondName,
                                ThirdName = userIdentity.ThirdName,
                                LastName = userIdentity.LastName,
                                DateOfBirth = userIdentity.DateOfBirth,
                                ExpiryDate = userIdentity.ExpiryDate,
                                PACINumber = userIdentity.PACINumber,
                                ContactNumber = userIdentity.ContactNumber,
                                UserIdentityImages = UserImages,


                            };

                            IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID);
                            if (address != null)
                            {
                                OnboardingDetailsResponseobj.CustomerAddressDetails = new CustomerAddress()
                                {
                                    GovernorateID = address.GovernorateID,
                                    AreaID = address.AreaID,
                                    Area = address.Area,
                                    Block = address.Block,
                                    Street = address.Street,
                                    Building = address.Building,
                                    Floor = address.Floor,
                                    Direction = address.Direction
                                };
                            }
                        }
                        #endregion



                        //OnboardingDetailsResponseobj.CustomerDetails = GetCustomerDetails(Email, out responseCode2);
                        //if (bookingNumber != null)
                        //{
                        //OnboardingDetailsResponseobj.BookedNumber = GetUserBookedNumbersV2(Email, out responseCode1);
                        //OnboardingDetailsResponseobj.SavedPlan = GetSavedPlan(bookingNumber.BookedNumber, out responseCode3);
                        //}

                        responseCode = 0;
                        return OnboardingDetailsResponseobj;
                    }
                    else
                    {
                        responseCode = -3;
                        return OnboardingDetailsResponseobj;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "DealerAppOnboarding-GetOnboardingDetails");
                responseCode = 0;
                return OnboardingDetailsResponseobj;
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

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber)).ToList<Booked_Numbers>();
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
                        if (SavedPlanResponse.Plan != null && (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids)))
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    int ProductCode = 0;
                                    if (UserReg.ProductCode == null) ProductCode = int.Parse(number.ProductCode);
                                    else ProductCode = int.Parse(UserReg.ProductCode);
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = ProductCode } }, true);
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
                        if (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids))
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } }, true);
                                }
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
                    Booked_Numbers bookednumbers = new Booked_Numbers();
                    bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                    if (bookednumbers == null)
                        bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));


                    if (bookednumbers != null)
                    {
                        var usercard = db.UserCreditCard.FirstOrDefault(x => x.RegID == bookednumbers.RegId && x.IsActive && x.PaymentType == 1);
                        var saveplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == bookednumbers.RegId && (x.BookedNumberId == bookednumbers.ID || x.BookedNumberId == null));
                        var extras = db.UserSelectedAddOns.Where(p => p.RegID == bookednumbers.RegId && (p.BookedNumberId == bookednumbers.ID || p.BookedNumberId == null) && ((p.ProcessID == 1 && p.StatusId == 1) || (p.ProcessID == 2 && p.StatusId == 1))).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        if (saveplan != null)
                        {
                            ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(x => x.ID == saveplan.ServicePaymentId);
                            if (servicePayment != null)
                            {
                                SavedPlanResponseObj.PaymentTransactionId = servicePayment.PaymentTransactionId;
                            }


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



                            if (!string.IsNullOrEmpty(saveplan.PromotionIDs))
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
                        POPlanServices client = new POPlanServices();
                        Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                        product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { });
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
                                RandomNumbers.ProductCode = product.ProductCode.ToString();
                                RandomNumbers.IsPrimary = true;
                                db.Booked_Numbers.Add(RandomNumbers);
                                db.SaveChanges();
                                responseCode = 0;
                                RandomNumbersResponseobj.RandomNumber = MSISDN;

                                #region Update Plan
                                var SavedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registrationTbl.ID);

                                if (SavedPlan != null)
                                {

                                    SavedPlan.BookedNumberId = RandomNumbers.ID;
                                    if (SavedPlan.IsPlanPaid)
                                    {
                                        DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
                                        RandomNumbers.BookingExpiryDate = commitexpiryDateWithPromo;

                                    }
                                    db.SaveChanges();

                                }


                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == registrationTbl.ID).ToList();
                                if (Customeroffer != null && Customeroffer.Count > 0)
                                {
                                    Customeroffer.ForEach(x => x.BookedNumberId = RandomNumbers.ID);
                                    db.SaveChanges();
                                }
                                #endregion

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

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList<Booked_Numbers>();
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
                    bool HasMNPOTP = false;
                    if (number.IsMNP)
                    {
                        Verification ExistVerification = context.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == UserReg.ID && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                        HasMNPOTP = ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code);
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
                        if (SavedPlanResponse.Plan != null && (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids)))
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    int ProductCode = 0;
                                    if (UserReg.ProductCode == null) ProductCode = int.Parse(number.ProductCode);
                                    else ProductCode = int.Parse(UserReg.ProductCode);
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = number.BookedNumber, ProductCode = ProductCode } }, true);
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
                    bool hasSimReplacement = number.SimReplacement != null && number.SimReplacement.IsBlocked == true;
                    bool hasLostSIM = context.LostSIMsLogs.Any(x => x.BookedNumberId == number.ID && x.IsReplaced != true);
                    string PAYID = "";
                    int nPaymentId = 0;
                    if (hasSimReplacement)
                    {
                        var ServesPayment = context.ServicePayment.FirstOrDefault(x => x.ID == number.SimReplacement.ServesPaymentId);
                        PAYID = ServesPayment != null ? ServesPayment.PAYID : "";
                        nPaymentId = ServesPayment != null ? Convert.ToInt32(ServesPayment.PaymentTransactionId) : 0;
                    }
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
                        PaymentTransactionID = (hasSimReplacement || hasLostSIM) ? PAYID : number.ServicePayment?.PAYID,
                        TagName = number.TagName,
                        DevicePrice = (product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0),
                        IsDealerReg = number.IsDealerReg,
                        EventId = _eventId,/*vanitydetails.EventID,*/
                        PromoId = _promoId,/*vanitydetails.PromotionID,*/
                        PromoDetails = _promoDetails,//new Dictionary<string, string> { { "VanityLevelID", vanitydetails.Id.ToString() } },
                        IsMNP = number.IsMNP,
                        MNPContactNumber = number.MNPContactNumber,
                        IsEsim = _esimDetails.Any(x => x.BookedNumberID == number.ID && x.IsESIM == true && x.IsValid == true),
                        OperatorId = number.OperatorId ?? 0,
                        IMSI = _esimDetails.FirstOrDefault(x => x.RegID == number.RegId && (x.BookedNumberID == number.ID || x.BookedNumberID == 0))?.IMSI,
                        //IsNumberPaid = number.ServicePaymentId == null ? false : true,
                        //IsPlanPaid = context.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId)?.IsPlanPaid ?? false,
                        PromotedESIM = true,
                        //HasValidMNPOTP = HasMNPOTP,
                        eNETTransactionCode = eNETTransactionCode,
                        HasLostSIM = hasLostSIM || hasSimReplacement,
                        PaymentId = hasSimReplacement && number.SimReplacement.ServesPaymentId != null ? Convert.ToInt32(context.ServicePayment.FirstOrDefault(x => x.ID == number.SimReplacement.ServesPaymentId).PaymentTransactionId) : 0,
                        HasValidMNPOTP = HasMNPOTP
                    };


                    if (number.ServicePaymentId != null)
                    {
                        var numberPayment = context.ServicePayment.FirstOrDefault(x => x.ID == number.ServicePaymentId);
                        if (numberPayment.IsConfirmed == true || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                            bookedNumber.IsNumberPaid = true;
                        else
                            bookedNumber.IsNumberPaid = false;
                    }
                    else
                    {
                        bookedNumber.IsNumberPaid = number.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? true : false;
                    }

                    var planSelected = context.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId);
                    if (planSelected != null)
                    {
                        if (planSelected.IsPlanPaid)
                            bookedNumber.IsPlanPaid = true;
                        else if (planSelected.ServicePaymentId != null)
                        {
                            var numberPayment = context.ServicePayment.FirstOrDefault(x => x.ID == planSelected.ServicePaymentId);
                            if (numberPayment.IsConfirmed == true)
                                bookedNumber.IsPlanPaid = true;
                            else
                                bookedNumber.IsPlanPaid = false;
                        }
                        else
                        {
                            bookedNumber.IsPlanPaid = false;
                        }
                    }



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
                        if (!string.IsNullOrEmpty(SavedPlanResponse.Plan.Ids))
                        {
                            int[] savedPlansIds = Array.ConvertAll<string, int>(SavedPlanResponse.Plan.Ids.Split(',').ToArray(), int.Parse);
                            if (savedPlansIds != null)
                            {
                                using (SREServices.PlanServiceClient client = new SREServices.PlanServiceClient())
                                {
                                    price = client.GetPackagePrice(new SREServices.SubscribeRequest { ServiceIds = savedPlansIds, CustomerInfo = new SREServices.SRECustomerInfo { MSISDN = access.Booked_Numbers.BookedNumber, ProductCode = int.Parse(UserReg.ProductCode) } }, true);
                                }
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
                    bool hasSimReplacement = access.Booked_Numbers.SimReplacement != null && access.Booked_Numbers.SimReplacement.IsBlocked == true;
                    bool hasLostSIM = context.LostSIMsLogs.Any(x => x.BookedNumberId == access.Booked_Numbers.ID && x.IsReplaced != true);
                    string PAYID = "";
                    int nPaymentId = 0;
                    if (hasSimReplacement)
                    {
                        var ServesPayment = context.ServicePayment.FirstOrDefault(x => x.ID == access.Booked_Numbers.SimReplacement.ServesPaymentId);
                        PAYID = ServesPayment != null ? ServesPayment.PAYID : "";
                        nPaymentId = ServesPayment != null ? Convert.ToInt32(ServesPayment.PaymentTransactionId) : 0;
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
                        PaymentTransactionID = (hasSimReplacement || hasLostSIM) ? PAYID : access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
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
                        PromotedESIM = true,
                        HasLostSIM = hasLostSIM || hasSimReplacement,
                        PaymentId = nPaymentId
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

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                reservationDate = string.Empty;
                _bookingCode = string.Empty;
                Registration UserReg = db.Registration.FirstOrDefault(x => x.Email == Email & x.IsActive);
                Booked_Numbers userbookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserReg.ID && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial));
                if (UserReg != null && userbookingNumber == null)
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
                    responseCode = 2;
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
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { });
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
            booked_numbers.ProductCode = product.ProductCode.ToString();//"1";
            //if (productList.FirstOrDefault().ProductCode.ToString() == "7")
            //    booked_numbers.ServicePaymentId = 7138;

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
                    int productCode = product.ProductCode;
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
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    Booked_Numbers number = db.Booked_Numbers.Where(x => x.BookedNumber == MSISDN && x.RegId == registrationTbl.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).OrderByDescending(x => x.ReservationTime).FirstOrDefault();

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
                var bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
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
                        //const int resType = (int)ReservationType.initial;
                        const int commitResType = (int)ReservationType.commit;
                        bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                        #endregion

                        if (booked_numbers != null && !paymentProcessed)
                        {
                            #region ----------------- if reservation status is initial ------------------
                            if (booked_numbers.ReservationStatus == (int)ReservationType.initial || booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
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

            string subscriptionType, brand = string.Empty;

            List<LP.WSC.Core.POPlanServices.Service> AvailableService = null;
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            if (booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                booked_numbers.ReservationStatus = (int)ReservationType.commitToChangeNumber;
            else
                booked_numbers.ReservationStatus = (int)ReservationType.commit;
            if (booked_numbers.ProductCode == "7")
                booked_numbers.ServicePaymentId = 7138;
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

                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(booked_numbers.BookedNumber, out subscriptionType);

                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                    {
                        if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                            brand = NotificationBrandVirgin;

                        if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                            brand = NotificationBrandFriendi;
                    }

                    NotificationEngine notification = new NotificationEngine();
                    notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child", brand).GetAwaiter().GetResult();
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
                                if (responseCode == 0 || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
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

                if (NumberPlansCanBeSelectedFromUser != 0 && selectedSubscriptionTypeIDs.Split(',').Count() != NumberPlansCanBeSelectedFromUser)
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
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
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
                            if (userOldPlan.ServicePaymentId == null || productCode == "7")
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
                                userOldPlan.IsPlanPaid = productCode == "7" ? true : false;
                                if (productCode == "7")
                                    userOldPlan.ServicePaymentId = 7138;

                            }

                            // migration change 
                            else if (userOldPlan.BookedNumberId != null)
                            {
                                Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.ID == userOldPlan.BookedNumberId && x.BookingStatus == 1 && x.ReservationStatus == (int)ReservationType.commit);

                                if (ActiveNumber != null)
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
                                    userOldPlan.IsPlanPaid = productCode == "7" ? true : false;
                                    if (productCode == "7")
                                        userOldPlan.ServicePaymentId = 7138;
                                }
                                else
                                {
                                    responseCode = 6;
                                    return saveSelectedPlanResponse;
                                }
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
                                    userOldPlan.IsPlanPaid = productCode == "7" ? true : false;
                                    if (productCode == "7")
                                        userOldPlan.ServicePaymentId = 7138;

                                }
                                else
                                {

                                    UserSelectedPlan UserSelectedPlanobj;
                                    if (productCode != "7")
                                    {
                                        UserSelectedPlanobj = new UserSelectedPlan
                                        {
                                            CreationDate = DateTime.Now,
                                            IsDiscounted = DiscountFlag,
                                            SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                            RegId = RegID,
                                            IsProductB = Convert.ToBoolean(IsProductB),
                                            BookedNumberId = bookedNumberId,
                                            IsPlanPaid = false


                                        };
                                    }
                                    else
                                    {
                                        UserSelectedPlanobj = new UserSelectedPlan
                                        {
                                            CreationDate = DateTime.Now,
                                            IsDiscounted = DiscountFlag,
                                            SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                            RegId = RegID,
                                            IsProductB = Convert.ToBoolean(IsProductB),
                                            BookedNumberId = bookedNumberId,
                                            IsPlanPaid = true,
                                            ServicePaymentId = 7138


                                        };
                                    }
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
                                UserSelectedPlan UserSelectedPlanobj;
                                if (productCode != "7")
                                {
                                    UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = DiscountFlag,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        RegId = RegID,
                                        IsProductB = Convert.ToBoolean(IsProductB),
                                        BookedNumberId = bookedNumberId,
                                        IsPlanPaid = false
                                    };
                                }
                                else
                                {
                                    UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = DiscountFlag,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        RegId = RegID,
                                        IsProductB = Convert.ToBoolean(IsProductB),
                                        BookedNumberId = bookedNumberId,
                                        IsPlanPaid = true,
                                        ServicePaymentId = 7138
                                    };
                                }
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
                            userOldPlan.IsPlanPaid = productCode == "7" ? true : false;
                            if (productCode == "7")
                                userOldPlan.ServicePaymentId = 7138;
                        }
                        else
                        {
                            UserSelectedPlan UserSelectedPlanobj;
                            if (productCode != "7")
                            {
                                UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = -1,
                                    DeviceId = deviceId,
                                    IsProductB = Convert.ToBoolean(IsProductB),
                                    BookedNumberId = bookedNumberId,
                                    ProductCode = productCode,
                                    IsPlanPaid = false
                                };
                            }
                            else
                            {
                                UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = -1,
                                    DeviceId = deviceId,
                                    IsProductB = Convert.ToBoolean(IsProductB),
                                    BookedNumberId = bookedNumberId,
                                    ProductCode = productCode,
                                    IsPlanPaid = true,
                                    ServicePaymentId = 7138
                                };
                            }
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
                        Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                        Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                        dicSelectorConfig["OnBoardingSubflowName"] = process;
                        product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });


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
                                            ProductCode = product.ProductCode.ToString(),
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
                var userreg = db.Registration.FirstOrDefault(x => x.Email == email && x.Booked_Numbers.Any(y => (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.initial || y.ReservationStatus == (int)ReservationType.commitToChangeNumber || y.ReservationStatus == (int)ReservationType.InitialToChangeNumber)));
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
                    request.AddParameter("DeviceID", DSTDeviceID, ParameterType.QueryString);
                    request.AddParameter("isSocial", false, ParameterType.QueryString);
                    response = client.Execute(request);


                    if (response.StatusCode == System.Net.HttpStatusCode.OK)

                    {
                        var newreg = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                        CustomerId = newreg.CustomerID;
                        AccountNumber = newreg.AccountNumber;
                        newreg.ProductCode = string.IsNullOrEmpty(productCode) ? DefaultProduct : productCode;
                        CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { contactid = CustomerId, mobilephone = contactNumber });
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

        //public bool VerifiEmailAddress(string email)
        //{

        //    bool issuccess = false;
        //    var requestUrl = string.Format("{0}?e={1}&k={2}", APIURl, email, APIKey);

        //    var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

        //    WebResponse webResponse = null;
        //    APIResultResponse = new APIResponse();
        //    try
        //    {
        //        webResponse = myRequest.GetResponse();
        //        using (var reader = new StreamReader(webResponse.GetResponseStream()))
        //        {
        //            dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
        //            APIResultResponse.result = result["result"];
        //        }

        //        if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
        //        {
        //            issuccess = true;
        //        }
        //        else
        //        {
        //            issuccess = false;
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        LP.WSC.Core.Logs.Logs.Error(exception, null);
        //    }
        //    finally
        //    {
        //        if (webResponse != null)
        //        {
        //            webResponse.Dispose();
        //        }
        //    }
        //    return issuccess;

        //}


        private bool VerifiEmailAddress(string email)
        {
            bool issuccess = false;

            using (WSCEntities db = new WSCEntities())
            {
                DateTime verificationAcceptedDate = DateTime.Now.AddDays(int.Parse(ConfigurationManager.AppSettings["VerificationExpiery"]) * -1);
                HippoVerifiedEmails VerifiedEmail = db.HippoVerifiedEmails.Where(h => h.Email.ToLower() == email.ToLower() && h.VerificationDate >= verificationAcceptedDate).OrderByDescending(h => h.VerificationDate).FirstOrDefault();


                APIResultResponse = new APIResponse();
                if (VerifiedEmail == null)
                {
                    if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                    {
                        var requestUrl = string.Format("{0}?e={1}&k={2}", APIURl, email, APIKey);
                        var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                        WebResponse webResponse = null;

                        try
                        {
                            webResponse = myRequest.GetResponse();

                            using (var reader = new StreamReader(webResponse.GetResponseStream()))
                            {
                                dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
                                APIResultResponse.result = result["result"];


                                if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                                {
                                    issuccess = true;
                                }
                                else
                                {
                                    issuccess = false;
                                }
                            }
                        }
                        catch (Exception exception)
                        {
                            LP.WSC.Core.Logs.Logs.Error(exception, "Email : " + email);
                            LP.WSC.Core.Logs.Logs.IntegrationError("the check email- " + APIURl, "Email : " + email);
                        }
                        finally
                        {
                            if (webResponse != null)
                            {
                                webResponse.Dispose();
                            }
                        }
                    }
                    else
                    {
                        if (bool.Parse(ConfigurationManager.AppSettings["UseCheckInternalService"]))
                        {
                            var requestUrl = string.Format("{0}?email={1}", Internal_APIURl, email);
                            var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                            String username = ConfigurationManager.AppSettings["InternalEmailCheck_UserName"];
                            String password = ConfigurationManager.AppSettings["InternalEmailCheck_Password"];
                            String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));
                            myRequest.Headers.Add("Authorization", "Basic " + encoded);

                            HttpWebResponse webResponse = null;

                            try
                            {
                                webResponse = (HttpWebResponse)myRequest.GetResponse();

                                if (webResponse.StatusCode == HttpStatusCode.OK)
                                {
                                    APIResultResponse.result = "success";
                                    if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                                    {
                                        issuccess = true;
                                    }
                                    else
                                    {
                                        issuccess = false;
                                    }
                                }
                            }
                            catch (Exception exception)
                            {
                                APIResultResponse.result = "failed";
                                LP.WSC.Core.Logs.Logs.Error(exception, "Email : " + email);
                                LP.WSC.Core.Logs.Logs.IntegrationError("the check email- " + Internal_APIURl, "Email : " + email);
                            }
                            finally
                            {
                                if (webResponse != null)
                                {
                                    webResponse.Dispose();
                                }
                            }
                        }
                    }
                }
                else
                {

                    APIResultResponse.result = "success";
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
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber || p.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                    if (number != null)
                    {
                        using (PaymentGateWayAPIs Client = new PaymentGateWayAPIs())
                        {
                            PaymentTransactionsResponse resp = Client.GetPaymentTransactionById(transactionID);

                            if (resp.StatusID == 4)
                            {


                                servicePayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == transactionID);
                                if (servicePayment == null)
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
                                db.SaveChanges();
                                Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                                if (IseNET)
                                {
                                    using (var pay = new PaymentGateWayAPIs())
                                    {
                                        var paymentTransactions = pay.GetPaymentTransactionsAllStatusesWithDetailsByUID(user.AccountNumber, servicePayment.CreationDate.AddMinutes(-10), servicePayment.CreationDate.AddMinutes(30));
                                        var transaction = paymentTransactions.FirstOrDefault(x => x.paymentTransactionID == servicePayment.PaymentTransactionId);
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
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == number.MNP_Details.Operator);

                                                        string OTP = "";
                                                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == number.RegId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                                        if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                                        {
                                                            OTP = ExistVerification.Code;
                                                        }


                                                        eNETAccountVerificationResponse accountVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString(), OTP = OTP });
                                                        //eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });
                                                        //if (accountVerification.MobileType == "PostPaid")
                                                        //{
                                                        if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                                            accountVerification.CurrentBalance = 0;

                                                        if (accountVerification.CurrentBalance > 0)
                                                        {
                                                            string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                            if (!string.IsNullOrEmpty(transactionId))
                                                                eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });
                                                        }
                                                        //}
                                                    }

                                                }
                                            }

                                        }
                                    }
                                }

                                if (number.ServicePayment == null || (number.ReservationStatus != (int)ReservationType.commit || number.ReservationStatus != (int)ReservationType.commitToChangeNumber))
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

                            responseCodeOut = 0;
                            return PaymentResponseobj;
                        }
                    }
                    else
                    {
                        responseCodeOut = -2;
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

        public List<GovernoratesAreasResponse> GetGovernoratesAreas(out int responseCodeOut)
        {
            List<GovernoratesAreasResponse> GovernoratesAreasResponseobj = new List<GovernoratesAreasResponse>();

            using (WSCEntities db = new WSCEntities())
            {
                List<Governorates> governorates = db.Governorates.ToList();

                foreach (var gov in governorates)
                {
                    GovernoratesAreasResponse obj = new GovernoratesAreasResponse();
                    obj.Code = gov.Code;
                    obj.Name = gov.Name;
                    obj.NameAr = gov.NameAr;
                    obj.Areas = new List<Area>();

                    foreach (var area in gov.GovernorateAreas)
                    {
                        obj.Areas.Add(new Area()
                        {
                            Code = area.Code,
                            Name = area.Name,
                            NameAr = area.NameAr
                        });
                    }
                    GovernoratesAreasResponseobj.Add(obj);
                }

                responseCodeOut = 0;
                return GovernoratesAreasResponseobj;
            }
        }

        public booleanResult OCRData(string Email, string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature, DataContact.DealerAppOnboarding.IdentityProvider provider, string PACINumber, string ContactNumber, out int responseCodeOut)
        {
            booleanResult PaymentResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.IsPrimary == true && x.ReservationStatus == 3 && x.BookingStatus == 1);

                if (user != null)
                {
                    int regId = user.ID;

                    if (!Enum.IsDefined(typeof(DataContact.DealerAppOnboarding.IdType), IDType))
                    {
                        responseCodeOut = -2;
                        return PaymentResponseobj;
                    }

                    if (db.UserIdentity.Any(x => x.RegId == regId))
                    {
                        //if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                        //{
                        //    responseCodeOut = -3;
                        //    return PaymentResponseobj;
                        //}

                        DataAccess.UserIdentity identity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                        identity.IDNumber = IDNumber;
                        identity.IDType = IDType;
                        identity.FirstName = FirstName;
                        identity.SecondName = SecondName;
                        identity.ThirdName = ThirdName;
                        identity.LastName = LastName;
                        identity.NationalityID = NationalityID;
                        identity.NationalityName = NationalityName;
                        identity.DateOfBirth = DateOfBirth;
                        identity.ExpiryDate = ExpiryDate;
                        identity.Gender = Gender;
                        identity.PACINumber = (string.IsNullOrEmpty(PACINumber) ? identity.PACINumber : PACINumber);
                        identity.ContactNumber = (string.IsNullOrEmpty(ContactNumber) ? identity.ContactNumber : ContactNumber);
                        identity.Provider = (int)provider;
                        identity.Channel = "DST";

                        if (IsKuwait)
                        {
                            if (!string.IsNullOrEmpty(Signature))
                            {
                                string SignatureDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                                {
                                    Base64 = Signature,
                                    FileName = "image_" + regId,
                                    Extention = "jpg",
                                    Tags = new List<string>() { "UID", "CONTACTID" }
                                }).DocumentId;

                                if (string.IsNullOrEmpty(SignatureDocumentId))
                                {
                                    responseCodeOut = -4;
                                    return PaymentResponseobj;
                                }

                                if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)DataContact.DealerAppOnboarding.IdentityImageType.SignatureOnID))
                                {
                                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == identity.ID && x.Type == (int)DataContact.DealerAppOnboarding.IdentityImageType.SignatureOnID);
                                    image.Base64String = SignatureDocumentId;
                                }
                                else
                                {
                                    db.IdentityImages.Add(new IdentityImages()
                                    {
                                        Type = (int)DataContact.DealerAppOnboarding.IdentityImageType.SignatureOnID,
                                        Base64String = SignatureDocumentId,
                                        UserIdentityID = identity.ID
                                    });
                                }
                            }
                        }


                        db.SaveChanges();
                    }
                    else
                    {
                        var userIdentityObj = new DataAccess.UserIdentity
                        {
                            CreationDate = DateTime.Now,
                            IDNumber = IDNumber,
                            IDType = IDType,
                            FirstName = FirstName,
                            SecondName = SecondName,
                            ThirdName = ThirdName,
                            LastName = LastName,
                            NationalityID = NationalityID,
                            NationalityName = NationalityName,
                            DateOfBirth = DateOfBirth,
                            ExpiryDate = ExpiryDate,
                            Gender = Gender,
                            PACINumber = PACINumber,
                            ContactNumber = ContactNumber,
                            RegId = regId,
                            Provider = (int)provider,
                            Channel = "DST"
                        };
                        db.UserIdentity.Add(userIdentityObj);
                        db.SaveChanges();

                        if (IsKuwait)
                        {
                            if (!string.IsNullOrEmpty(Signature))
                            {
                                string SignatureDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                                {
                                    Base64 = Signature,
                                    FileName = "image_" + regId,
                                    Extention = "jpg",
                                    Tags = new List<string>() { "UID", "CONTACTID" }
                                }).DocumentId;

                                if (string.IsNullOrEmpty(SignatureDocumentId))
                                {
                                    responseCodeOut = -4;
                                    return PaymentResponseobj;
                                }

                                db.IdentityImages.Add(new IdentityImages()
                                {
                                    Type = (int)DataContact.DealerAppOnboarding.IdentityImageType.SignatureOnID,
                                    Base64String = SignatureDocumentId,
                                    UserIdentityID = userIdentityObj.ID
                                });
                            }
                        }

                        db.SaveChanges();
                    }

                    string subscriptionType = String.Empty;
                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(oBooked_Numbers.BookedNumber, out subscriptionType);
                    string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                    {
                        List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
                        List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
                        string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
                        if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                        {
                            subscriptionType = NotificationBrandFriendi;
                        }
                        else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                        {
                            subscriptionType = NotificationBrandVirgin;
                        }

                    }
                    else
                    {
                        subscriptionType = NotificationBrandVirgin;
                    }
                    var SendInDayes = ConfigurationManager.AppSettings["SendInDayes"]?.Split(',').ToList();
                    NotificationEngine notification = new NotificationEngine();
                    notification.CallNotification("Cancel/Identity/Update", oBooked_Numbers.BookedNumber, new PostEventData() { EventParam = new List<EventParam>() }, "8", subscriptionType).GetAwaiter().GetResult();
                    System.Threading.Thread.Sleep(500);
                    foreach (string Days in SendInDayes)
                    {
                        int NoOfDays = Convert.ToInt16(Days);
                        string date = Convert.ToDateTime(ExpiryDate).AddDays(-NoOfDays).AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute).ToWSCFormat();
                        date = date.Remove(date.Length - 1);
                        List<EventParam> parameterList = new List<EventParam>
                                            {
                                                new EventParam() { Name = "scheduledDate", Value =date },
                                                new EventParam() { Name = "ExpiryDate", Value =Convert.ToDateTime(ExpiryDate).ToString("dd-MM-yyyy") },
                                                new EventParam() { Name = "IDNumber", Value =IDNumber},
                                                new EventParam() { Name = "MSISDN", Value = oBooked_Numbers.BookedNumber}
                                            };
                        notification.CallNotification("Identity/Update", oBooked_Numbers.BookedNumber, new PostEventData() { EventParam = parameterList }, Days, subscriptionType).GetAwaiter().GetResult();
                    }
                    //#region Update Customer CRM
                    //if (!string.IsNullOrEmpty(user.CustomerID))
                    //{
                    //    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                    //    {
                    //        contactid = user.CustomerID,
                    //        emailaddress = user.Email,
                    //        mobilephone = ContactNumber,
                    //        firstname = FirstName,
                    //        lastname = LastName,
                    //        idnumber = IDNumber,
                    //        idtype = IDType.ToString(),
                    //        nationality = NationalityName,
                    //        GenderCode = Gender.GetValueOrDefault().ToString(),
                    //        birthdate = DateOfBirth,
                    //        expirydate = ExpiryDate
                    //    });
                    //}
                    //#endregion

                    responseCodeOut = 0;
                    return PaymentResponseobj;
                }
                else
                {
                    responseCodeOut = -1;
                    return PaymentResponseobj;
                }
            }
        }

        public booleanResult SubmitAddress(string Email, string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor, string Direction, out int responseCodeOut)
        {
            booleanResult SubmitAddressResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

                if (user != null)
                {
                    int regId = user.ID;

                    if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                    {
                        responseCodeOut = -2;
                        return SubmitAddressResponseobj;
                    }

                    DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                    if (userIdentity == null)
                    {
                        responseCodeOut = -3;
                        return SubmitAddressResponseobj;
                    }


                    int governorateID = 0;
                    int areaID = 0;
                    GovernorateAreas governorateAreas = null;
                    List<string> governorateAreasList = new List<string>();


                    if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                    {
                        governorateAreasList = db.GovernorateAreas.Select(x => x.NameAr).ToList();
                    }
                    else
                    {
                        governorateAreasList = db.GovernorateAreas.Select(x => x.Name).ToList();
                    }

                    Dictionary<string, int> dict = new Dictionary<string, int>();

                    foreach (string item in governorateAreasList)
                    {
                        dict.Add(item, Compute(Area, item));
                    }

                    int maxLength = governorateAreasList.OrderByDescending(s => s.Length).First().Length;
                    int count = 0;
                    while (count < maxLength)
                    {
                        if (dict.ContainsValue(count))
                            break;

                        count++;
                    }

                    if (count == maxLength)
                    {
                        responseCodeOut = -4;
                        return SubmitAddressResponseobj;
                    }
                    string closest = dict.FirstOrDefault(x => x.Value == count).Key;

                    if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                    {
                        governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.NameAr == closest);
                    }
                    else
                    {
                        governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.Name == closest);
                    }


                    if (governorateAreas == null)
                    {
                        responseCodeOut = -4;
                        return SubmitAddressResponseobj;
                    }
                    areaID = governorateAreas.ID;
                    governorateID = governorateAreas.GovernorateID;



                    if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                    {
                        IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID);
                        address.GovernorateID = governorateID;
                        address.AreaID = areaID;
                        address.Area = closest;
                        address.Block = Block;
                        address.Street = Street;
                        address.Building = Building;
                        address.Floor = (string.IsNullOrEmpty(Floor) ? address.Floor : Floor);
                        address.Direction = (string.IsNullOrEmpty(Direction) ? address.Direction : Direction);
                    }
                    else
                    {
                        db.IdentityAddresses.Add(new IdentityAddresses()
                        {
                            UserIdentityID = userIdentity.ID,
                            GovernorateID = governorateID,
                            AreaID = areaID,
                            Area = closest,
                            Block = Block,
                            Street = Street,
                            Building = Building,
                            Floor = Floor,
                            Direction = Direction
                        });
                    }

                    db.SaveChanges();

                    #region Update Customer CRM
                    string customerAddress = string.Empty;
                    string governerate = string.Empty;
                    if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                    {
                        governerate = governorateAreas.Governorates.NameAr;
                        customerAddress += governorateAreas.Governorates.NameAr;
                    }
                    else
                    {
                        governerate = governorateAreas.Governorates.Name;
                        customerAddress += governorateAreas.Governorates.Name;
                    }
                    customerAddress += "-" + closest + "-" + Street;
                    if (!string.IsNullOrEmpty(user.CustomerID))
                    {
                        var updateCustomerRequest = new UpdateCustomerRequest()
                        {
                            contactid = user.CustomerID,
                            address = customerAddress,
                            Governerate = governerate,
                            Area = closest,
                            BlockNumber = Block,
                            BuildingNumber = Building,
                            StreetName = Street
                        };

                        if (!string.IsNullOrEmpty(Floor))
                            updateCustomerRequest.FloorNumber = Floor;

                        CRMWrapper.UpdateCustomer(updateCustomerRequest);
                    }
                    #endregion


                    responseCodeOut = 0;
                    return SubmitAddressResponseobj;
                }
                else
                {
                    responseCodeOut = -1;
                    return SubmitAddressResponseobj;
                }
            }
        }

        public int Compute(string s, string t)
        {
            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            // Step 1
            if (n == 0)
            {
                return m;
            }

            if (m == 0)
            {
                return n;
            }

            // Step 2
            for (int i = 0; i <= n; d[i, 0] = i++)
            {
            }

            for (int j = 0; j <= m; d[0, j] = j++)
            {
            }

            // Step 3
            for (int i = 1; i <= n; i++)
            {
                //Step 4
                for (int j = 1; j <= m; j++)
                {
                    // Step 5
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    // Step 6
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            // Step 7
            return d[n, m];
        }

        public booleanResult UploadCustomerImage(string Email, DataContact.DealerAppOnboarding.IdentityImageType ImageType, string ImageBase64, out int responseCodeOut)
        {
            booleanResult UploadCustomerImageResponseobj = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

                if (user != null)
                {
                    int regId = user.ID;

                    if (string.IsNullOrEmpty(ImageBase64))
                    {
                        responseCodeOut = -2;
                        return UploadCustomerImageResponseobj;
                    }

                    if (!db.ImagesLookup.Any(x => x.ID == (int)ImageType))
                    {
                        responseCodeOut = -3;
                        return UploadCustomerImageResponseobj;
                    }

                    //if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                    //{
                    //    responseCodeOut = -4;
                    //    return UploadCustomerImageResponseobj;
                    //}

                    DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                    if (userIdentity == null)
                    {
                        responseCodeOut = -5;
                        return UploadCustomerImageResponseobj;
                    }

                    //string DocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                    //{
                    //    Base64 = ImageBase64,
                    //    FileName = "image_" + regId,
                    //    Extention = "jpg",
                    //    Tags = new List<string>() { "UID", "CONTACTID" }
                    //}).DocumentId;

                    //if (string.IsNullOrEmpty(DocumentId))
                    //{
                    //    responseCodeOut = -6;
                    //    return UploadCustomerImageResponseobj;
                    //}

                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)ImageType))
                    {
                        IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)ImageType);
                        image.Base64String = ImageBase64;
                    }
                    else
                    {
                        db.IdentityImages.Add(new IdentityImages()
                        {
                            Type = (int)ImageType,
                            Base64String = ImageBase64,
                            UserIdentityID = userIdentity.ID
                        });
                    }

                    db.SaveChanges();

                    responseCodeOut = 0;
                    return UploadCustomerImageResponseobj;
                }
                else
                {
                    responseCodeOut = -1;
                    return UploadCustomerImageResponseobj;
                }
            }
        }

        public booleanResult UpdateSimReplacement(string MSISDN, out int responseCodeOut)
        {
            booleanResult UpdateSimReplacementResponseobj = new booleanResult();

            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCodeOut = -2;//phone number is empty
                return UpdateSimReplacementResponseobj;
            }
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (number != null)
                    {
                        if (number.SimReplacementId == null)
                        {
                            responseCodeOut = -3;
                            return UpdateSimReplacementResponseobj;
                        }

                        var sim = db.SimReplacement.FirstOrDefault(x => x.Id == number.SimReplacementId);


                        if (sim == null || (sim != null && sim.IsActivated == true))
                        {
                            responseCodeOut = -3;
                            return UpdateSimReplacementResponseobj;
                        }
                        else if (sim != null && sim.IsBlocked == true)
                        {
                            sim.IsActivated = true;
                            sim.IsBlocked = false;
                            db.SaveChanges();
                        }

                        var simLog = db.LostSIMsLogs.FirstOrDefault(x => x.BookedNumberId == number.ID);
                        if (simLog != null)
                        {
                            simLog.IsReplaced = true;
                            db.SaveChanges();
                        }

                        responseCodeOut = 0;
                        return UpdateSimReplacementResponseobj;
                    }
                    else
                    {
                        responseCodeOut = -2;
                        return UpdateSimReplacementResponseobj;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("ExternalApis-UpdateSimReplacement", "MSISDN=" + MSISDN + ",ex=" + ex);
                    responseCodeOut = -3;
                    return UpdateSimReplacementResponseobj;
                }
            }
        }


        public booleanResult ReserveNumberforChangeOwner(string MSISDN, string Email, out int responseCode)
        {
            booleanResult RandomNumbersResponseobj = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                var registrationTbl = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (registrationTbl != null)
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.BookedNumber == MSISDN);
                    var ChangeOwnerbookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registrationTbl.ID && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    if (db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && x.RegId == registrationTbl.ID && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber)))
                    {
                        responseCode = 0;
                        return RandomNumbersResponseobj;
                    }
                    if (db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber)))
                    {
                        responseCode = -6;
                        return RandomNumbersResponseobj;
                    }
                    if (bookednumber != null && ChangeOwnerbookednumber == null)
                    {
                        POPlanServices client = new POPlanServices();
                        Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                        product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { });

                        DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);

                        string bookingCode = NBO.ReserveNumbers.BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                        Booked_Numbers RandomNumbers = new Booked_Numbers();
                        RandomNumbers.RegId = registrationTbl.ID;
                        RandomNumbers.BookedNumber = MSISDN;
                        RandomNumbers.ReservationTime = DateTime.Now;
                        RandomNumbers.ReservationStatus = (int)ReservationType.InitialToChangeNumber;
                        RandomNumbers.BookingStatus = 0;
                        RandomNumbers.NumberBookingCode = bookingCode;
                        RandomNumbers.BookingExpiryDate = InitialexpiryDate;
                        RandomNumbers.Email = Email;
                        RandomNumbers.UserIP = "10.10.10.10";
                        RandomNumbers.VanityLevelId = bookednumber.VanityLevelId;
                        RandomNumbers.Language = "en";
                        RandomNumbers.ProductCode = product.ProductCode.ToString();
                        RandomNumbers.IsPrimary = true;
                        db.Booked_Numbers.Add(RandomNumbers);
                        db.SaveChanges();
                        responseCode = 0;

                        #region Update Plan
                        var SavedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registrationTbl.ID);

                        if (SavedPlan != null)
                        {

                            SavedPlan.BookedNumberId = RandomNumbers.ID;
                            if (SavedPlan.IsPlanPaid)
                            {
                                DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
                                RandomNumbers.BookingExpiryDate = commitexpiryDateWithPromo;

                            }
                            db.SaveChanges();

                        }


                        List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == registrationTbl.ID).ToList();
                        if (Customeroffer != null && Customeroffer.Count > 0)
                        {
                            Customeroffer.ForEach(x => x.BookedNumberId = RandomNumbers.ID);
                            db.SaveChanges();
                        }
                        #endregion

                        return RandomNumbersResponseobj;
                    }
                    else if (ChangeOwnerbookednumber != null)
                    {
                        responseCode = -5;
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
                    responseCode = -3;
                    return RandomNumbersResponseobj;
                }


            }



        }

        public string GetEmailByMsisdin(string MSISDN, out int responseCode)
        {
            string email = "";
            using (WSCEntities db = new WSCEntities())
            {
                var usernumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                if (usernumber != null)
                {
                    if (usernumber.Registration.Email == string.Empty || usernumber.Registration.Email == null) email = usernumber.Registration.DeviceId;
                    else email = usernumber.Registration.Email;
                }
                responseCode = 0;
                return email;
            }
        }

        public booleanResult NotifyChangeOwnerLogin(string MSISDN, out int responseCode)
        {
            booleanResult NotifyChangeOwnerLoginResponseobj = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                List<Booked_Numbers> NumbersDetail = db.Booked_Numbers.Where(x => x.BookedNumber == MSISDN && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();

                if (NumbersDetail.Count == 2)
                {
                    //------------Active Number to terminat--------
                    Booked_Numbers ActiveNumber = NumbersDetail.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    ActiveNumber.ReservationStatus = (int)ReservationType.Termination;
                    ActiveNumber.TerminationTime = DateTime.Now;

                    //----------- InitialToChangeNumber  To Activated and Assigne the old Crm Account 
                    Booked_Numbers ChangeNumber = NumbersDetail.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.InitialToChangeNumber);
                    ChangeNumber.ReservationStatus = (int)ReservationType.commit;
                    ChangeNumber.BookingStatus = 1;
                    ChangeNumber.RedemptionTime = DateTime.Now;



                    //--------------DeActivact The New Account In CRM and Update The Old Email  ---------------------//
                    //#region Update Customer CRM
                    //if (!string.IsNullOrEmpty(ActiveNumber.Registration.CustomerID))
                    //{
                    //    CRMWrapper.DeleteCustomer(new DeleteCustomerRequest()
                    //    {
                    //        contactid = ChangeNumber.Registration.CustomerID,

                    //    });

                    //    CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest()
                    //    {
                    //        contactid = ActiveNumber.Registration.CustomerID,
                    //        accountno = ActiveNumber.Registration.AccountNumber,
                    //        newemail = ChangeNumber.Registration.Email,
                    //        oldemail = ActiveNumber.Registration.Email,
                    //        Action_Level = 1

                    //    });
                    //}
                    //#endregion

                    ChangeNumber.Registration.CustomerID = ActiveNumber.Registration.CustomerID;
                    ChangeNumber.Registration.AccountNumber = ActiveNumber.Registration.AccountNumber;
                    db.SaveChanges();
                    responseCode = 0;
                    return NotifyChangeOwnerLoginResponseobj;
                }
                else
                {
                    responseCode = -3;
                    return NotifyChangeOwnerLoginResponseobj;
                }
            }
        }


        public booleanResult RegisterWithoutCRMAccountCreation(string email, string password, string lang, string contactNumber, string productCode, out int responseCode)
        {
            booleanResult response = new booleanResult();
            bool verifiEmail = VerifiEmailAddress(email);
            if (!verifiEmail)
            {
                responseCode = -3;
                return response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.Email == email && x.Booked_Numbers.Any(y => (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.initial)));
                if (userreg == null)
                {

                    LP.WSC.Micro.Register.API.RegisterOperation Client = new RegisterOperation();

                    var RegisterRE = Client.RegisterWithoutCRM(email, password, lang, "DST", "", false, productCode);
                    if (RegisterRE.Response.IsSuccess)
                    {
                        responseCode = 0;
                        return response;
                    }
                    else
                    {
                        responseCode = -1;
                        return response;
                    }

                }

                else if (!userreg.IsActive)
                {
                    responseCode = -4;
                    return response;
                }
                else
                {
                    responseCode = -2;
                    return response;
                }

            }
        }

        public booleanResult ReserveMNPNumber(string Email, string MSISDN, string ContactNumber)
        {

            bool IfUserHasBookedNumber = false;
            string contactNumber = null;
            int OperatorId;
            Registration UserRegistration = new Registration();
            string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            DateTime InitialexpiryDateAfterCreationEmail = Intervalfun(InitialReserveAfterAccountCreation);
            bool IsPrimary = true;
            booleanResult Result = new booleanResult();
            if (ContactNumber != null)
            {
                contactNumber = ContactNumber.Replace(" ", string.Empty);
                ContactNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(ContactNumber);
            }

            // Convert from Arabic Digit to English 
            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);

            ///////////////////////////////////////////////////////////////////////////////////

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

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
                OperatorId = donor.CompanyID;
            }
            else
            {
                donorID = donor.DonorId.ToString();
                OperatorId = donor.CompanyID;
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (!string.IsNullOrEmpty(Email))
                {
                    UserRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                }

                if (UserRegistration != null)
                {

                    POPlanServices client = new POPlanServices();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });


                    if (!IfUserHasBookedNumber || Email == null)
                    {
                        Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                        if (CheckIfMNPNumberExist == null)
                        {
                            if (UserRegistration.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now) && !(UserRegistration.Booked_Numbers.Any(x => x.BookingStatus == 1)))
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                                return Result;
                            }
                            if (UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true))
                            {
                                IsPrimary = false;
                            }


                            Booked_Numbers MNPBookedNumber = new Booked_Numbers
                            {
                                RegId = UserRegistration.ID,
                                Email = UserRegistration.Email,
                                BookedNumber = MSISDN,
                                OperatorId = OperatorId,
                                IsMNP = true,
                                ReservationStatus = (int)ReservationType.initial,
                                UserIP = (string)HttpClientContext.Get("UserIP"),
                                ProductCode = product.ProductCode.ToString(),
                                VanityLevelId = 0,
                                MNPContactNumber = contactNumber,
                                ReservationTime = DateTime.Now,
                                BookingStatus = 0,
                                MNPStatusID = (int)eMNPStatus.Pending,
                                IsPrimary = IsPrimary,
                                NumberBookingCode = bookingCode,
                                BookingExpiryDate = InitialexpiryDateAfterCreationEmail,
                            };


                            MNP_Details mnpdetails = db.MNP_Details.OrderByDescending(x => x.SubmitDate).FirstOrDefault(x => x.MNPNumber == MSISDN);
                            if (mnpdetails != null)
                            {
                                MNPBookedNumber.MNPDetailsID = mnpdetails.Id;
                            }

                            //----------------------------------Add new Check If there is Anuther number paied For the same Number -------------
                            Booked_Numbers paidNumber = db.Booked_Numbers.Where(x => x.RegId == UserRegistration.ID && x.ServicePaymentId != null && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel) && x.VanityLevelId == 0 && x.BookingStatus != 1).OrderByDescending(x => x.ReservationStatus).FirstOrDefault();
                            if (paidNumber != null)
                            {




                                string MSISDNWithoutCountry = MNPBookedNumber.BookedNumber;

                                if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                {
                                    MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                }

                                eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });

                                if ((decimal)accountVerification.CurrentBalance < Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                    accountVerification.CurrentBalance = 0.0;

                                if (Convert.ToDecimal(accountVerification.AmountWithCharges) == 0)
                                {
                                    MNPBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                    MNPBookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;
                                    MNPBookedNumber.CRMAccountID = paidNumber.CRMAccountID;

                                    VanityLevels vanitylevels = new VanityLevels();
                                    vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == MNPBookedNumber.VanityLevelId);
                                    string commitPeriod = "";
                                    commitPeriod = vanitylevels.CommitPeriod;
                                    MNPBookedNumber.CommitReservationTime = DateTime.Now;
                                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                    MNPBookedNumber.BookingExpiryDate = commitexpiryDate;
                                    MNPBookedNumber.ProductCode = paidNumber.ProductCode;
                                    if (UserRegistration.ProductCode != null && UserRegistration.ProductCode != paidNumber.ProductCode)
                                        UserRegistration.ProductCode = paidNumber.ProductCode;

                                }
                            }
                            //-------------------------------------------------------------------------------------------------------------------
                            db.Booked_Numbers.Add(MNPBookedNumber);
                            db.SaveChanges();
                            UserSelectedPlan UserplansDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == UserRegistration.ID);
                            //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                            if (UserplansDetails != null)
                            {

                                bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == UserRegistration.ID && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel));
                                if (IsNumberExpired)
                                {
                                    UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                    MNPBookedNumber.ProductCode = UserplansDetails.ProductCode;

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
                            db.SaveChanges();


                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.MsisdnAlreadyRegistered].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.UserHasAlreadyBookedANumber].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    return Result;
                }
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;



        }

        public booleanResult ReserveMNPNumberV2(string Email, string MSISDN, string ContactNumber, int OperatorId)
        {

            string contactNumber = null;
            string donorID = string.Empty;
            Registration UserRegistration = new Registration();
            string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            DateTime InitialexpiryDateAfterCreationEmail = Intervalfun(InitialReserveAfterAccountCreation);
            booleanResult Result = new booleanResult();
            if (ContactNumber != null)
            {
                contactNumber = ContactNumber.Replace(" ", string.Empty);
                ContactNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(ContactNumber);
            }

            // Convert from Arabic Digit to English 
            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);

            ///////////////////////////////////////////////////////////////////////////////////

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);
            if (IseNET)
            {
                string MSISDN_To_Send = MSISDN.Remove(0, 3);

                string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach (var item in prefixesList)
                {
                    dict.Add(item[0], item[1]);
                }

                List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MSISDN[3].ToString()]);
                OperatorId = donor.CompanyID;
                donorID = donor.DonorId.ToString();
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (!string.IsNullOrEmpty(Email))
                {
                    UserRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                }

                if (UserRegistration != null)
                {

                    POPlanServices client = new POPlanServices();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                    if (CheckIfMNPNumberExist == null)
                    {
                        if (UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now) && !(UserRegistration.Booked_Numbers.Any(x => x.BookingStatus == 1)))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                            return Result;
                        }


                        Booked_Numbers MNPBookedNumber = new Booked_Numbers
                        {
                            RegId = UserRegistration.ID,
                            Email = UserRegistration.Email,
                            BookedNumber = MSISDN,
                            OperatorId = OperatorId,
                            IsMNP = true,
                            ReservationStatus = (int)ReservationType.initial,
                            UserIP = (string)HttpClientContext.Get("UserIP"),
                            ProductCode = product.ProductCode.ToString(),
                            VanityLevelId = 0,
                            MNPContactNumber = contactNumber,
                            ReservationTime = DateTime.Now,
                            BookingStatus = 0,
                            MNPStatusID = (int)eMNPStatus.Pending,
                            IsPrimary = false,
                            NumberBookingCode = bookingCode,
                            BookingExpiryDate = InitialexpiryDateAfterCreationEmail,
                        };


                        MNP_Details mnpdetails = db.MNP_Details.OrderByDescending(x => x.SubmitDate).FirstOrDefault(x => x.MNPNumber == MSISDN);
                        if (mnpdetails != null)
                        {
                            MNPBookedNumber.MNPDetailsID = mnpdetails.Id;
                        }

                        //----------------------------------Add new Check If there is Anuther number paied For the same Number -------------
                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(x => x.RegId == UserRegistration.ID && x.ServicePaymentId != null && x.ServicePayment.IsConfirmed == true && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel) && x.VanityLevelId == 0 && x.BookingStatus != 1).OrderByDescending(x => x.ReservationStatus).FirstOrDefault();
                        if (paidNumber != null)
                        {
                            string MSISDNWithoutCountry = MNPBookedNumber.BookedNumber;

                            if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                            {
                                MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                            }
                            eNETAccountVerificationResponse accountVerification = null;
                            if (IseNET)
                            {
                                string OTP = "";
                                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == UserRegistration.ID && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                                if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now && !string.IsNullOrEmpty(ExistVerification.Code))
                                {
                                    OTP = ExistVerification.Code;
                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.MNPOTPExpired].Result;
                                    return Result;
                                }

                                accountVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donorID, OTP = OTP });
                                //accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donorID });

                                if ((decimal)accountVerification.CurrentBalance < Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                    accountVerification.CurrentBalance = 0.0;
                            }

                            if ((accountVerification != null && Convert.ToDecimal(accountVerification.AmountWithCharges) == 0) || IseNET == false)
                            {
                                MNPBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                MNPBookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;
                                MNPBookedNumber.CRMAccountID = paidNumber.CRMAccountID;

                                VanityLevels vanitylevels = new VanityLevels();
                                vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == MNPBookedNumber.VanityLevelId);
                                string commitPeriod = "";
                                commitPeriod = vanitylevels.CommitPeriod;
                                MNPBookedNumber.CommitReservationTime = DateTime.Now;
                                DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                MNPBookedNumber.BookingExpiryDate = commitexpiryDate;
                                MNPBookedNumber.ProductCode = paidNumber.ProductCode;
                                if (UserRegistration.ProductCode != null && UserRegistration.ProductCode != paidNumber.ProductCode)
                                    UserRegistration.ProductCode = paidNumber.ProductCode;

                            }
                        }
                        //-------------------------------------------------------------------------------------------------------------------
                        db.Booked_Numbers.Add(MNPBookedNumber);
                        db.SaveChanges();
                        UserSelectedPlan UserplansDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == UserRegistration.ID);
                        //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                        if (UserplansDetails != null)
                        {

                            bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == UserRegistration.ID && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel));
                            if (IsNumberExpired)
                            {
                                UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                MNPBookedNumber.ProductCode = UserplansDetails.ProductCode;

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
                        db.SaveChanges();


                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.MsisdnAlreadyRegistered].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    return Result;
                }
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;



        }

        public List<BookedNumber> GetMainUserBookedNumbers(string Email, out int result)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Access> accesses = new List<Access>();
            result = 0;
            using (WSCEntities context = new WSCEntities())
            {
                var UserReg = context.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (UserReg == null)
                {
                    return new List<BookedNumber>();
                }

                numbers = context.Booked_Numbers.Where(x => x.RegId == UserReg.ID && (x.ReservationStatus == 1 || x.ReservationStatus == 3)).ToList<Booked_Numbers>();
                accesses = context.Access.Where(x => x.RegID == UserReg.ID && ((x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || x.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && x.Booked_Numbers.BookingExpiryDate > DateTime.Now) && x.AccessTypeID == 1).ToList();
                List<BookedNumber> response = new List<BookedNumber>();
                foreach (var number in numbers)
                {
                    string reservationDate = string.Empty;
                    reservationDate = number.ReservationTime.ToWSCFormat();
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), number.ReservationStatus.ToString());
                    BookedNumber bookedNumber = new BookedNumber()
                    {
                        MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                        BookingCode = number.NumberBookingCode,
                        ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = number.BookingStatus == 1 && number.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = number?.PromoCode?.Code,
                        Email = UserReg.Email,
                        CRMAccountNo = number.CRMAccountID,
                        ProductCode = number.ProductCode,
                        IsPrimary = number.IsPrimary,
                        PaymentTransactionID = number.ServicePayment?.PAYID,
                        TagName = number.TagName,
                        IsDealerReg = number.IsDealerReg,
                        PromotedESIM = true
                    };
                    response.Add(bookedNumber);
                }
                foreach (var access in accesses)
                {
                    LP.WSC.Core.Utilites.ReservationType status = (ReservationType)Enum.Parse(typeof(ReservationType), access.Booked_Numbers.ReservationStatus.ToString());
                    string reservationDate = string.Empty;
                    reservationDate = access.Booked_Numbers.ReservationTime.ToWSCFormat();

                    BookedNumber bookedNumber = new BookedNumber()
                    {
                        MSISDN = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.BookedNumber : "",
                        BookingCode = access.Booked_Numbers.NumberBookingCode,
                        ExpiryDate = access.Booked_Numbers.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated.ToString() : status.ToString(),
                        StatusID = access.Booked_Numbers.BookingStatus == 1 && access.Booked_Numbers.ReservationStatus == (int)ReservationType.commit ? ReservationType.Activated : status,
                        PromoCode = access.Booked_Numbers?.PromoCode?.Code,
                        Email = access.Booked_Numbers.Registration.Email,
                        CRMAccountNo = access.Booked_Numbers.CRMAccountID?.ToString(),
                        ProductCode = access.Booked_Numbers.ProductCode,
                        PaymentTransactionID = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.ServicePayment?.PAYID : "",
                        TopupAmount = 0,
                        IsPrimary = false,
                        TagName = access.Booked_Numbers.BookedNumber != null ? access.Booked_Numbers.TagName : "",
                        PromotedESIM = true
                    };
                    response.Add(bookedNumber);
                }

                result = 0;
                return response;
            }

        }

    }
}




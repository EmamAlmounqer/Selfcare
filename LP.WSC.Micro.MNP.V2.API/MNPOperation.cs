using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.MNP;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using System.Text.RegularExpressions;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.MNPValidation;
using LP.WSC.Core.MNPIntegration;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LP.WSC.Micro.MNP.V2.API
{
    public class MNPOperation : OperationBase
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string MNPCodeExpiryPeriod = ConfigurationManager.AppSettings["MNPCodeExpiryPeriod"].ToString();
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString();
        private string InitialReserveAfterAccountCreation = System.Configuration.ConfigurationManager.AppSettings["InitialReserveAfterAccountCreation"];
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static bool IgnoreOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IgnoreOTP"]);
        private static bool IsOutStandingOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IsOutStandingOTP"] ?? "false");
        private static string MNPBaseAddress = ConfigurationManager.AppSettings["MNPBaseAddress"].ToString();
        private int MNPExpiryDateInMin = Convert.ToInt32(ConfigurationManager.AppSettings["MNPExpiryDateInMin"] ?? "0");
        private int NoOutStandingMNPExpiryDateInMin = Convert.ToInt32(ConfigurationManager.AppSettings["NoOutStandingMNPExpiryDateInMin"] ?? "0");

        //public MNPResponse GetMNPOTP(string MSISDN)
        //{
        //    string verficationCode = string.Empty;
        //    MNPResponse MNPResult = new MNPResponse();
        //    if (MSISDN.StartsWith(COUNTRY_CODE) && MSISDN.Length == 12)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
        //            if (ExistVerification != null)
        //                verficationCode = ExistVerification.Code;
        //            else
        //            {
        //                verficationCode = CommonUtilites.GeneratePin();
        //                //ADD RECORD TO VERFICATION TABLE
        //                VerificationOTP verficationTbl = (new VerificationOTP
        //                {
        //                    MSISDN = MSISDN,
        //                    Code = verficationCode,
        //                    CodeDateTime = DateTime.Now,
        //                    ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //                    Status = 1
        //                });
        //                db.VerificationOTP.Add(verficationTbl);
        //                db.SaveChanges();
        //            }

        //        }
        //        HttpClientContext.Add("ResponseCode", "MNPOTP");
        //        HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //        HttpClientContext.Add("VerficationCode", verficationCode);
        //        HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

        //        MNPResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return MNPResult;
        //    }

        //    MNPResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //    return MNPResult;



        //}

        //public OperatorsInfoResponse GetOperatorsInfo()
        //{
        //    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
        //    {
        //        OperatorsInfoResponse Result = new OperatorsInfoResponse();
        //        List<ListOfOperators> ListOfOperators = new List<ListOfOperators>();
        //        string lang = HttpClientContext.Get("Lang").ToLower();
        //        var Results = client.GetServiceProviders();
        //        if (lang == "ar")
        //        {
        //            foreach (var result in Results)
        //            {
        //                ListOfOperators Operator = new ListOfOperators()
        //                {
        //                    Id = result.ID,
        //                    Operator = result.NameAr
        //                };
        //                ListOfOperators.Add(Operator);
        //            }
        //        }
        //        else
        //        {
        //            foreach (var result in Results)
        //            {
        //                ListOfOperators Operator = new ListOfOperators()
        //                {
        //                    Id = result.ID,
        //                    Operator = result.NameEn
        //                };
        //                ListOfOperators.Add(Operator);

        //            }
        //        }
        //        Result.Operators = ListOfOperators;
        //        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return Result;

        //    }

        //}

        //public MNPStatusResponse CheckStatus(string MSISDN)
        //{
        //    MNPStatusResponse Result = new MNPStatusResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers MNPStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true);
        //        if (MNPStatus != null)
        //        {
        //            Result.MNPStatus = MNPStatus.MNPStatusID;




        //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return Result;
        //        }
        //        else
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //            return Result;
        //        }

        //    }
        //}

        public SubmitFormAndVerifyResponse SubmitFormAndVerify(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            bool IfUserHasBookedNumber = false;
            string contactNumber = null;
            string Brand = "";
            Registration UserRegistration = new Registration();
            string bookingCode = BookingCodeGenerator.GetBookingCode(MNPNumber.Substring(MNPNumber.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            DateTime InitialexpiryDateAfterCreationEmail = Intervalfun(InitialReserveAfterAccountCreation);
            bool IsPrimary = true;
            SubmitFormAndVerifyResponse Result = new SubmitFormAndVerifyResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
            {
                Brand = HttpClientContext.Get("Virgin-Brand");
            }
            else
                Brand = "Virgin";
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
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidProcessName].Result;
                            return Result;
                        }

                        POPlanServices client = new POPlanServices();
                        Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                        Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                        dicSelectorConfig["OnBoardingSubflowName"] = process;
                        dicSelectorConfig["Brand"] = Brand;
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
                                            Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                                            return Result;
                                        }
                                        if (UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true))
                                        {
                                            IsPrimary = false;
                                        }

                                        if (product.ProductCode.ToString() == "2" && process != "family_new_email_onboarding")
                                        {
                                            product.ProductCode = 1;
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

                                        MNP_Details mnpdetails = db.MNP_Details.OrderByDescending(x => x.SubmitDate).FirstOrDefault(x => x.MNPNumber == MNPNumber);
                                        if (mnpdetails != null)
                                        {
                                            MNPBookedNumber.MNPDetailsID = mnpdetails.Id;
                                        }

                                        //----------------------------------Add new Check If there is Anuther number paied For the same Number -------------
                                        Booked_Numbers paidNumber = db.Booked_Numbers.Where(x => x.RegId == UserRegistration.ID && x.ServicePaymentId != null && x.ServicePayment.IsConfirmed == true && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel) && x.VanityLevelId == 0 && x.BookingStatus != 1).OrderByDescending(x => x.ReservationStatus).FirstOrDefault();
                                        if (paidNumber != null && !db.Booked_Numbers.Any(x => x.ServicePaymentId == paidNumber.ServicePaymentId && x.ReservationStatus == 3 && x.BookingStatus == 1))
                                        {
                                            var paidplan = db.UserSelectedPlan.FirstOrDefault(x => x.ServicePaymentId == paidNumber.ServicePaymentId);
                                            if (paidplan != null && !db.Booked_Numbers.Any(x => x.ID == paidplan.BookedNumberId && x.ReservationStatus == 3))
                                            {
                                                //if (paidNumber.IsMNP)
                                                //{
                                                string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                                var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                                Dictionary<string, string> dict = new Dictionary<string, string>();
                                                foreach (var item in prefixesList)
                                                {
                                                    dict.Add(item[0], item[1]);
                                                }

                                                string MSISDNWithoutCountry = MNPBookedNumber.BookedNumber;

                                                if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                {
                                                    MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                }

                                                List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                var donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MNPBookedNumber.BookedNumber[3].ToString()]);
                                                eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });

                                                if ((decimal)accountVerification.CurrentBalance < Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                                    accountVerification.CurrentBalance = 0.0;

                                                if ((decimal)accountVerification.CurrentBalance == 0)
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
                                                //}
                                                //else
                                                //{
                                                //    MNPBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                                //    MNPBookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;

                                                //    VanityLevels vanitylevels = new VanityLevels();
                                                //    vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == MNPBookedNumber.VanityLevelId);
                                                //    string commitPeriod = "";
                                                //    commitPeriod = vanitylevels.CommitPeriod;
                                                //    MNPBookedNumber.CommitReservationTime = DateTime.Now;
                                                //    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                                //    MNPBookedNumber.BookingExpiryDate = commitexpiryDate;
                                                //    MNPBookedNumber.ProductCode = paidNumber.ProductCode;
                                                //}
                                            }
                                        }
                                        //-------------------------------------------------------------------------------------------------------------------
                                        db.Booked_Numbers.Add(MNPBookedNumber);
                                        db.SaveChanges();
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
                                            CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.SubRegId == UserRegistration.ID);
                                            if (pendingCustomer != null && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                            {
                                                pendingCustomer.BookedNumberId = MNPBookedNumber.ID;
                                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == pendingCustomer.SubRegId).ToList();
                                                PromoForLater _promoforlater = db.PromoForLater.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegID == pendingCustomer.SubRegId && x.IsReserved == true);
                                                ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingCustomer.SubRegId && x.IsValid == true);
                                                UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == pendingCustomer.SubRegId);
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
                                                if (UserPlan != null)
                                                {
                                                    UserPlan.BookedNumberId = MNPBookedNumber.ID;
                                                    MNPBookedNumber.ProductCode = UserPlan.ProductCode;
                                                    db.SaveChanges();
                                                }

                                                if (_promoforlater != null)
                                                {
                                                    _promoforlater.BookedNumberID = MNPBookedNumber.ID;
                                                }


                                                //-------------------ReAssigne Extras ----//
                                                List<UserSelectedAddOns> userAddOns = db.UserSelectedAddOns.Where(x => x.RegID == MNPBookedNumber.RegId && x.BookedNumberId != null).ToList();
                                                userAddOns.ForEach(x => x.BookedNumberId = MNPBookedNumber.ID);
                                                //-------------------ReAssigne Extras ----//
                                            }

                                        }



                                        db.SaveChanges();



                                        //--------------------------------------------If It is A Main Account And had plan Connect to Expired Number--------------------------------------
                                        if (process == "family_same_email_onboarding")
                                        {
                                            UserSelectedPlan UserplansDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == UserRegistration.ID /*&& x.ServicePayment == null*/);
                                            //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                                            if (UserplansDetails != null)
                                            {

                                                bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == UserRegistration.ID && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel));
                                                if (IsNumberExpired || UserplansDetails.BookedNumberId == 0 || UserplansDetails.BookedNumberId == null)
                                                {
                                                    UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                                    MNPBookedNumber.ProductCode = UserplansDetails.ProductCode;

                                                    CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == UserRegistration.ID);
                                                    if (pendingCustomer != null && pendingCustomer.SubRegId == UserRegistration.ID && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                                    {
                                                        pendingCustomer.BookedNumberId = MNPBookedNumber.ID;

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
                                                                    PromoForLater promo = db.PromoForLater.FirstOrDefault(x => x.RegID == UserRegistration.ID && x.BookedNumberID == offer.BookedNumberId);
                                                                    if (promo != null)
                                                                    {
                                                                        promo.BookedNumberID = MNPBookedNumber.ID;
                                                                    }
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
                                                else
                                                {
                                                    CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == UserRegistration.ID);
                                                    if (pendingCustomer != null && pendingCustomer.SubRegId == UserRegistration.ID && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                                    {
                                                        pendingCustomer.BookedNumberId = MNPBookedNumber.ID;
                                                        db.SaveChanges();
                                                    }
                                                }


                                                if (!IsNumberExpired && UserplansDetails.BookedNumberId == null)
                                                {
                                                    MNPBookedNumber.ProductCode = UserplansDetails.ProductCode;
                                                    UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                                    db.SaveChanges();
                                                }


                                                //-------------------------ReAssigned Extras ---------------------//
                                                Booked_Numbers OldNumberdetails = null;
                                                List<UserSelectedAddOns> userAddOns = db.UserSelectedAddOns.Where(x => x.RegID == MNPBookedNumber.RegId && x.BookedNumberId != null).ToList();
                                                int OldBookednumberId = userAddOns.OrderByDescending(x => x.CreationDate).Select(x => x.BookedNumberId).FirstOrDefault() ?? 0;

                                                if (OldBookednumberId != 0)
                                                    OldNumberdetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == OldBookednumberId && !(x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));

                                                if (OldNumberdetails != null)
                                                    userAddOns.Where(x => x.BookedNumberId == OldNumberdetails.ID).ToList().ForEach(x => x.BookedNumberId = MNPBookedNumber.ID);
                                                db.SaveChanges();
                                                //---------------------------------------------------------------//

                                                List<CustomersOffers> Customeroffer_family = db.CustomersOffers.Where(x => x.RegId == UserRegistration.ID).ToList();
                                                if (Customeroffer_family != null && Customeroffer_family.Count > 0)
                                                {
                                                    foreach (var offer in Customeroffer_family)
                                                    {
                                                        if (offer.BookedNumberId == null)
                                                            offer.BookedNumberId = MNPBookedNumber.ID;
                                                        else if (offer.BookedNumberId != null)
                                                        {
                                                            Booked_Numbers bookedNumberDetais = db.Booked_Numbers.FirstOrDefault(x => x.ID == offer.BookedNumberId && x.BookingStatus != 1);

                                                            if (bookedNumberDetais != null)
                                                            {
                                                                PromoForLater promo = db.PromoForLater.FirstOrDefault(x => x.RegID == UserRegistration.ID && x.BookedNumberID == offer.BookedNumberId);
                                                                if (promo != null)
                                                                {
                                                                    promo.BookedNumberID = MNPBookedNumber.ID;
                                                                }
                                                                offer.BookedNumberId = MNPBookedNumber.ID;
                                                            }
                                                        }
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                CustomerAgeRange pendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == UserRegistration.ID);
                                                if (pendingCustomer != null && pendingCustomer.SubRegId == UserRegistration.ID && (pendingCustomer.Booked_Numbers == null || (pendingCustomer.Booked_Numbers != null && pendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit)))
                                                {
                                                    pendingCustomer.BookedNumberId = MNPBookedNumber.ID;
                                                    db.SaveChanges();
                                                }
                                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == UserRegistration.ID).ToList();

                                                List<ESimDetails> SimDetails = db.ESimDetails.Where(x => x.RegID == UserRegistration.ID && x.IsValid == true).ToList();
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
                                                                PromoForLater promo = db.PromoForLater.FirstOrDefault(x => x.RegID == UserRegistration.ID && x.BookedNumberID == offer.BookedNumberId);
                                                                if (promo != null)
                                                                {
                                                                    promo.BookedNumberID = MNPBookedNumber.ID;
                                                                }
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

                                        //--------------------------------------------------------------------------------------------------------------------------------------------------
                                    }
                                    else
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeIncorrect].Result;
                                    return Result;
                                }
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
                //}
                //else
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                //    return Result;
                //}
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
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

        public NumberDetailsResponse NumberDetails(string MSISDN)
        {
            NumberDetailsResponse Result = new NumberDetailsResponse();
            try
            {
                int regId = 0;
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    }
                    catch
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return Result;
                    }

                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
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
                    }
                    else
                    {
                        donorID = donor.DonorId.ToString();
                    }

                    eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID });

                    //if (accountVerification == null || string.IsNullOrEmpty(accountVerification.Company))
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    //    return Result;
                    //}

                    if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                        accountVerification.CurrentBalance = 0;
                    Result.Amount = accountVerification.CurrentBalance;
                    Result.OperatorName = donor.CompanyName;
                    Result.OperatorId = donor.CompanyID.ToString();
                    if (IsOutStandingOTP)
                    {
                        Verification verficationTbl = (new Verification
                        {
                            RegID = regId,
                            CodeDateTime = DateTime.Now,
                            MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.MNP_OTP,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(MNPCodeExpiryPeriod)),
                            Status = 1
                        });
                        db.Verification.Add(verficationTbl);
                        db.SaveChanges();
                        Result.MNPOTPExpiryDate = verficationTbl.CodeDateTime.Value.AddMinutes(MNPExpiryDateInMin).ToWSCFormat();
                    }

                    //var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    //if (number != null)
                    //{
                    var mnp_details = new MNP_Details()
                    {
                        SubmitDate = DateTime.Now,
                        Operator = donor.CompanyName,
                        MNPRetryCounter = 0,
                        MNPNumber = MSISDN

                    };
                    db.MNP_Details.Add(mnp_details);
                    db.SaveChanges();
                    //number.MNPDetailsID = mnp_details.Id;
                    //db.SaveChanges();
                    //}


                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                var param = new Dictionary<string, object>();
                param.Add("MSISDN", MSISDN);
                Audit audit = new Audit(param, () => Result);
                audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return Result;
            }
        }

        public NumberDetailsResponse GetOutStanding(string MSISDN, string OTP)
        {
            NumberDetailsResponse Result = new NumberDetailsResponse();
            try
            {
                int regId = 0;
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    }
                    catch
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return Result;
                    }

                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }


                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);

                    if (ExistVerification != null)
                    {
                        ExistVerification.Code = OTP;
                        db.SaveChanges();
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PinExpired].Result;
                        return Result;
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
                    }
                    else
                    {
                        donorID = donor.DonorId.ToString();
                    }

                    eNETAccountVerificationResponse OutStandingtVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID, OTP = OTP });
                    if (OutStandingtVerification != null && OutStandingtVerification.Company != null)
                    {
                        if (OutStandingtVerification.CurrentBalance == Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                        {
                            ExistVerification.ExpiryDate = DateTime.Now.AddMinutes(NoOutStandingMNPExpiryDateInMin);
                            db.SaveChanges();
                        }
                        if (Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]) > OutStandingtVerification.CurrentBalance)
                            OutStandingtVerification.CurrentBalance = 0;
                        Result.Amount = OutStandingtVerification.CurrentBalance;
                        Result.ServiceCharge = OutStandingtVerification.ServiceCharge;
                        Result.LineType = OutStandingtVerification.MobileType?.ToUpper();
                        Result.OperatorName = donor.CompanyName;
                        Result.OperatorId = donor.CompanyID.ToString();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PinExpired].Result;
                        return Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                var param = new Dictionary<string, object>();
                param.Add("MSISDN", MSISDN);
                Audit audit = new Audit(param, () => Result);
                audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return Result;
            }
        }

    }
}
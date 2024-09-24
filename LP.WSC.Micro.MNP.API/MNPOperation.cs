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
using LP.WSC.NobillCommunicator;
using LP.WSC.Core;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Text.RegularExpressions;
using LP.WSC.Core.eNETIntegration;

namespace LP.WSC.Micro.MNP.API
{
    public class MNPOperation : OperationBase
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString();

        private static string InitialReserveAfterAccountCreation = ConfigurationManager.AppSettings["InitialReserveAfterAccountCreation"].ToString();
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static bool IsKSA = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKSA"]);
        private static bool IgnoreOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["IgnoreOTP"]);

        private static int MNP_Length_With_COUNTRY_CODE = Convert.ToInt16(ConfigurationManager.AppSettings["MNP_Length_With_COUNTRY_CODE"]);
        private static int MNP_Length_WithOut_COUNTRY_CODE = Convert.ToInt16(ConfigurationManager.AppSettings["MNP_Length_WithOut_COUNTRY_CODE"]);
        private static int MNPNumberOfRetries = Convert.ToInt16(ConfigurationManager.AppSettings["MNPNumberOfRetries"]);




        public MNPResponse GetMNPOTP(string MSISDN)
        {
            string verficationCode = string.Empty;
            MNPResponse MNPResult = new MNPResponse();
            CustomerData customerDataDetails;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            // Convert from Arabic Digit to English 
            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);

            ///////////////////////////////////////////////////////////////////////////////////
            if ((MSISDN.StartsWith(COUNTRY_CODE) && MSISDN.Length == 12) || (MSISDN.StartsWith("05") && MSISDN.Length == 10))
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    //-----------Check if There is Any Pending Numbes ---------------------------------------------------------------------
                    Booked_Numbers CustomerNumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial));
                    if (CustomerNumbers != null)
                    {
                        MNPResult.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                        return MNPResult;
                    }
                    //-----------Check If Number Existing -------------------------------------------------------------------------------
                    Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                    if (CheckIfMNPNumberExist != null)
                    {
                        MNPResult.Response = (new ValidationMsg())[ResponseCode.MsisdnAlreadyRegistered].Result;
                        return MNPResult;
                    }
                    //-------------------------------------------------------------------------------------------------------------------
                    //-----------Check If Number VM -------------------------------------------------------------------------------
                    int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
                    if (customerDetails == 0)
                    {
                        MNPResult.Response = (new ValidationMsg())[ResponseCode.VMNumber].Result;
                        return MNPResult;

                    }
                    else if (customerDetails == -1 || customerDataDetails == null)
                    {
                        MNPResult.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                        return MNPResult;
                    }
                    //-------------------------------------------------------------------------------------------------------------------
                    VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
                    if (ExistVerification != null)
                        verficationCode = ExistVerification.Code;
                    else
                    {
                        verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLE
                        VerificationOTP verficationTbl = (new VerificationOTP
                        {
                            MSISDN = MSISDN,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1
                        });
                        db.VerificationOTP.Add(verficationTbl);
                        db.SaveChanges();
                    }

                }
                HttpClientContext.Add("ResponseCode", "MNPOTP");
                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                HttpClientContext.Add("VerficationCode", verficationCode);
                HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));
                HttpClientContext.Add("Language", (string)HttpClientContext.Get("Lang"));

                MNPResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return MNPResult;
            }

            MNPResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            return MNPResult;



        }

        public OperatorsInfoResponse GetOperatorsInfo()
        {
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                OperatorsInfoResponse Result = new OperatorsInfoResponse();
                List<ListOfOperators> ListOfOperators = new List<ListOfOperators>();
                string lang = HttpClientContext.Get("Lang").ToLower();
                if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                {
                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    client.ClientCredentials.UserName.UserName = _activationUsername;
                    client.ClientCredentials.UserName.Password = _activationPassword;
                }
                var Results = client.GetServiceProviders();
                if (lang == "ar")
                {
                    foreach (var result in Results)
                    {
                        ListOfOperators Operator = new ListOfOperators()
                        {
                            Id = result.ID,
                            Operator = result.NameAr
                        };

                        ListOfOperators.Add(Operator);
                    }
                    if (IsKSA)
                    {
                        ListOfOperators STCNameingModify = ListOfOperators.FirstOrDefault(x => x.Operator == "اس تي سي");
                        STCNameingModify.Operator = "اس تي سي/ جوي";
                    }
                }
                else
                {
                    foreach (var result in Results)
                    {

                        ListOfOperators Operator = new ListOfOperators()
                        {
                            Id = result.ID,
                            Operator = result.NameEn
                        };
                        ListOfOperators.Add(Operator);

                    }
                    if (IsKSA)
                    {
                        ListOfOperators STCNameingModify = ListOfOperators.FirstOrDefault(x => x.Operator == "STC");
                        STCNameingModify.Operator = "STC/Jawwy";
                    }
                }
                Result.Operators = ListOfOperators;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }

        }

        public MNPStatusResponse CheckStatus(string MSISDN)
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            MNPStatusResponse Result = new MNPStatusResponse();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers MNPStatus = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == MSISDN && /*(x.ReservationStatus == 1 || x.ReservationStatus == 3) &&*/ x.IsMNP == true);
                if (MNPStatus != null)
                {
                    Result.MNPStatus = MNPStatus.MNPStatusID;
                    if (!IsKSA)
                    {


                        if (MNPStatus.MNP_Details != null)
                        {
                            Result.Code = MNPStatus.MNP_Details?.MNPErrorCode ?? 0;
                            Result.Message = MNPStatus?.MNP_Details.MNPErrorMessage;
                        }

                        if (MNPStatus.MNP_Details.MNPRetryCounter <= MNPNumberOfRetries && (MNPStatus.MNPStatusID == (int)eMNPStatus.SMSNotReceived || MNPStatus.MNPStatusID == (int)eMNPStatus.MNPSubmissionFailed))
                            Result.CanRetry = true;
                        else
                            Result.CanRetry = false;


                        MNPService.MNPServiceClient client = new MNPService.MNPServiceClient();
                        // var MNPResults = client.GetMNPRequests(MNPStatus.BookedNumber);
                        //if (MNPResults.FirstOrDefault() != null)
                        //{
                        Result.SubmitDate = MNPStatus?.MNP_Details.SubmitDate.ToWSCFormat();
                        Result.Operator = MNPStatus?.MNP_Details.Operator;
                        //}
                        //else
                        //{
                        //    Result.SubmitDate = MNPStatus.ReservationTime.ToWSCFormat();
                        //    Result.Operator = "";
                        //}

                    }



                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }

            }
        }

        public SubmitFormAndVerifyResponse SubmitFormAndVerify(string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            string bookingCode = BookingCodeGenerator.GetBookingCode(MNPNumber.Substring(MNPNumber.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            SubmitFormAndVerifyResponse Result = new SubmitFormAndVerifyResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                // Convert from Arabic Digit to English 
                MNPNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MNPNumber);
                ContactNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(ContactNumber);
                OTP = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(OTP);
                ///////////////////////////////////////////////////////////////////////////////////
                if ((MNPNumber.StartsWith(COUNTRY_CODE) && MNPNumber.Length == MNP_Length_With_COUNTRY_CODE) || (MNPNumber.StartsWith("05") && MNPNumber.Length == MNP_Length_WithOut_COUNTRY_CODE))
                {
                    if (!MNPNumber.StartsWith(COUNTRY_CODE))
                    {
                        MNPNumber = CommonUtilites.AddCountryCodeToMSISDN(MNPNumber);
                    }
                    POPlanServices client = new POPlanServices();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    //---------------------------------
                    string brand = HttpClientContext.Get("Virgin-Brand");
                    string process = "Virgin";
                    if (brand != null && brand.ToLower() == "friendi")
                        process = "Friendi";

                    else
                        process = "Virgin";


                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    dicSelectorConfig["Brand"] = process;
                    // ------------------------------------
                    product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    using (WSCEntities db = new WSCEntities())
                    {
                        Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                        Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MNPNumber && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                        if (CheckIfMNPNumberExist == null)
                        {
                            var ValidateOTP = db.VerificationOTP.Any(x => x.Code == OTP && x.ExpiryDate >= DateTime.Now);
                            if (IgnoreOTP || (ValidateOTP || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)))
                            {
                                if (UserRegistration.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now) && !(UserRegistration.Booked_Numbers.Any(x => x.BookingStatus == 1)))
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                                    return Result;
                                }
                                Booked_Numbers MNPBookedNumber = new Booked_Numbers
                                {
                                    RegId = regId,
                                    BookedNumber = MNPNumber,
                                    OperatorId = OperatorId,
                                    IsMNP = true,
                                    ReservationStatus = (int)ReservationType.initial,
                                    BookingExpiryDate = InitialexpiryDate,
                                    UserIP = (string)HttpClientContext.Get("UserIP"),
                                    ProductCode = product.ProductCode.ToString(),
                                    VanityLevelId = 0,
                                    MNPContactNumber = ContactNumber,
                                    ReservationTime = DateTime.Now,
                                    BookingStatus = 0,
                                    MNPStatusID = (int)eMNPStatus.Pending,
                                    IsPrimary = true,
                                    NumberBookingCode = bookingCode

                                };

                                if (string.IsNullOrEmpty(UserRegistration.Email))
                                {
                                    MNPBookedNumber.Email = UserRegistration.Email;
                                }

                                //----------------------------------Add new Check If there is Anuther number paied For the same Number -------------
                                Booked_Numbers paidNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.IsPrimary && x.ServicePaymentId != null && x.ReservationStatus != (int)ReservationType.Termination && x.VanityLevelId == 0);
                                if (paidNumber != null)
                                {
                                    if (paidNumber.IsMNP)
                                    {
                                        string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                        var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                        Dictionary<string, string> dict = new Dictionary<string, string>();
                                        foreach (var item in prefixesList)
                                        {
                                            dict.Add(item[0], item[1]);
                                        }

                                        string MSISDNWithoutCountry = paidNumber.BookedNumber;

                                        if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                        {
                                            MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                        }

                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[paidNumber.BookedNumber[3].ToString()]);
                                        eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });

                                        if ((decimal)accountVerification.CurrentBalance == 0)
                                        {
                                            MNPBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                            MNPBookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;

                                            VanityLevels vanitylevels = new VanityLevels();
                                            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == MNPBookedNumber.VanityLevelId);
                                            string commitPeriod = "";
                                            commitPeriod = vanitylevels.CommitPeriod;
                                            MNPBookedNumber.CommitReservationTime = DateTime.Now;
                                            DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                            MNPBookedNumber.BookingExpiryDate = commitexpiryDate;

                                        }
                                    }
                                    else
                                    {
                                        MNPBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                        MNPBookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;

                                        VanityLevels vanitylevels = new VanityLevels();
                                        vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == MNPBookedNumber.VanityLevelId);
                                        string commitPeriod = "";
                                        commitPeriod = vanitylevels.CommitPeriod;
                                        MNPBookedNumber.CommitReservationTime = DateTime.Now;
                                        DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                        MNPBookedNumber.BookingExpiryDate = commitexpiryDate;
                                    }
                                }
                                //-------------------------------------------------------------------------------------------------------------------

                                db.Booked_Numbers.Add(MNPBookedNumber);
                                db.SaveChanges();

                                //-------------------------------------------------logic to add selected plan for the new number of the MNp -------------------------------------------
                                UserSelectedPlan UserplansDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId /*&& x.ServicePayment == null*/);
                                //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                                if (UserplansDetails != null)
                                {
                                    bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == regId && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                    if (!IsNumberExpired)
                                    {
                                        UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                        db.SaveChanges();
                                    }

                                }
                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
                                if (Customeroffer != null && Customeroffer.Count > 0)
                                {
                                    Customeroffer.ForEach(x => x.BookedNumberId = MNPBookedNumber.ID);
                                    db.SaveChanges();
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.MsisdnAlreadyRegistered].Result;
                            return Result;
                        }
                    }
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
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

        public SubmitFormAndVerifyResponse SubmitFormAndVerifyV2(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            bool IfUserHasBookedNumber = false;
            Registration UserRegistration = new Registration();
            string bookingCode = BookingCodeGenerator.GetBookingCode(MNPNumber.Substring(MNPNumber.Length - 7, 7));
            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
            DateTime InitialexpiryDateAfterCreationEmail = Intervalfun(InitialReserveAfterAccountCreation);
            SubmitFormAndVerifyResponse Result = new SubmitFormAndVerifyResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                // Convert from Arabic Digit to English 
                MNPNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MNPNumber);
                ContactNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(ContactNumber);
                OTP = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(OTP);
                ///////////////////////////////////////////////////////////////////////////////////
                if ((MNPNumber.StartsWith(COUNTRY_CODE) && MNPNumber.Length == 12) || (MNPNumber.StartsWith("05") && MNPNumber.Length == 10))
                {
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
                            product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });


                            if (process == "family_new_email_onboarding") IfUserHasBookedNumber = UserRegistration.Booked_Numbers.Any(x => x.ReservationStatus == 1 || x.ReservationStatus == 3);
                            if (!IfUserHasBookedNumber || Email == null)
                            {
                                Booked_Numbers CheckIfMNPNumberExist = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MNPNumber && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                                if (CheckIfMNPNumberExist == null)
                                {
                                    var ValidateOTP = db.VerificationOTP.Any(x => x.Code == OTP && x.ExpiryDate >= DateTime.Now);
                                    if (ValidateOTP || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP))
                                    {
                                        if (UserRegistration.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now) && !(UserRegistration.Booked_Numbers.Any(x => x.BookingStatus == 1)))
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                                            return Result;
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
                                            MNPContactNumber = ContactNumber,
                                            ReservationTime = DateTime.Now,
                                            BookingStatus = 0,
                                            MNPStatusID = (int)eMNPStatus.Pending,
                                            IsPrimary = true,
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
                                        }
                                        db.SaveChanges();
                                        //--------------------------------------------If It is A Main Account And had plan Connect to Expired Number--------------------------------------
                                        if (process == "family_same_email_onboarding")
                                        {
                                            UserSelectedPlan UserplansDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == UserRegistration.ID /*&& x.ServicePayment == null*/);
                                            //-------------------------------------Extra check if the booked number in Userplans is Expired------------------------------------------------
                                            if (UserplansDetails != null)
                                            {
                                                bool IsNumberExpired = db.Booked_Numbers.Any(x => x.RegId == UserRegistration.ID && x.ID == UserplansDetails.BookedNumberId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                                if (!IsNumberExpired)
                                                {
                                                    UserplansDetails.BookedNumberId = MNPBookedNumber.ID;
                                                    db.SaveChanges();
                                                }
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
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

        }

        public RebookMNPResponse RebookMNP(string MSISDN, string Email, string process)
        {
            RebookMNPResponse Results = new RebookMNPResponse();
            Booked_Numbers ReBookingNumberDetails = new Booked_Numbers();
            int MainAccountRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            if (MainAccountRegId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (process.ToLower() == Enum.GetName(typeof(eprocess), eprocess.regular))
                    {

                        process = "family_same_email_onboarding";


                    }
                    else if (process.ToLower() == Enum.GetName(typeof(eprocess), eprocess.family))
                    {
                        bool isfamilysameEmail = db.Registration.Any(x => x.ID == MainAccountRegId && x.Email == Email);
                        if (isfamilysameEmail) process = "family_same_email_onboarding";
                        else process = "family_new_email_onboarding";

                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InvalidProcessName].Result;
                        return Results;
                    }

                    POPlanServices client = new POPlanServices();
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    dicSelectorConfig["OnBoardingSubflowName"] = process;
                    product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    //------------------------------------------Extra Check If the Number Reserved For Another Account-------------------------------------------------------
                    bool CheckNumberReservation = db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.IsMNP == true);
                    if (!CheckNumberReservation)
                    {
                        //-------------------------------------------------------------------------------------------------------------------------------------------------------
                        List<int> SubAccountsConnectedWithMainAccount = db.Access.Where(x => x.RegID == MainAccountRegId && x.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();//-----Check if the number is Reserved for Sub Account With Different Email Account  
                        if (SubAccountsConnectedWithMainAccount != null || process == "family_same_email_onboarding")
                        {
                            if (process == "family_same_email_onboarding")
                            {
                                ReBookingNumberDetails = db.Booked_Numbers.FirstOrDefault(z => z.RegId == MainAccountRegId && ((z.ReservationStatus == (int)ReservationType.autoCancel || z.ReservationStatus == (int)ReservationType.cancel) && !z.IsHidden) && z.IsMNP == true && z.Email == Email);
                            }
                            else
                            {
                                ReBookingNumberDetails = db.Booked_Numbers.FirstOrDefault(z => SubAccountsConnectedWithMainAccount.Contains(z.ID) && ((z.ReservationStatus == (int)ReservationType.autoCancel || z.ReservationStatus == (int)ReservationType.cancel) && !z.IsHidden) && z.IsMNP == true && z.Email == Email);
                            }


                            //------------------------------Modify Booked Number Details To ReReserve The Number   ----------------------------------------------------------------

                            if (ReBookingNumberDetails.CommitReservationTime != null)//------in case of the number Was Committed before Going Expired -------------------------------
                            {
                                VanityLevels vanitylevels = new VanityLevels();
                                vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == ReBookingNumberDetails.VanityLevelId);
                                string commitPeriod = "";
                                commitPeriod = vanitylevels.CommitPeriod;
                                DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                ReBookingNumberDetails.ReservationStatus = (int)ReservationType.commit;
                                ReBookingNumberDetails.BookingExpiryDate = commitexpiryDate;
                                ReBookingNumberDetails.CancelReservationTime = null;
                            }
                            else
                            {

                                ReBookingNumberDetails.ReservationStatus = (int)ReservationType.initial;
                                ReBookingNumberDetails.BookingExpiryDate = Intervalfun(InitialReserveAfterAccountCreation);
                                ReBookingNumberDetails.CancelReservationTime = null;

                            }
                            db.SaveChanges();
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Results;
                        }
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                        return Results;
                    }
                }
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }



        }

        public booleanResult AcknowledgeNumberStatus(string MSISDN)
        {
            booleanResult Results = new booleanResult();
            int MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int responseCode = -1;
            if (MainRegId != 0)
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    List<Booked_Numbers> NumberDetails = db.Booked_Numbers.Where(x => x.IsMNP == true && x.BookedNumber == MSISDN
                    && (x.ReservationStatus == (int)ReservationType.autoCancel || x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.initial
                    || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)
                    || (x.ReservationStatus == (int)ReservationType.commit && x.IsDealerReg == true))).ToList();
                    //-----------------------------------------------MainAccount Numbers-----------------------------------------------------------------
                    List<Booked_Numbers> MainAccountNumbersDetails = NumberDetails.Where(x => x.RegId == MainRegId).ToList();
                    if (MainAccountNumbersDetails != null && MainAccountNumbersDetails.Count != 0)
                    {
                        foreach (Booked_Numbers MainAccountNumber in MainAccountNumbersDetails)
                        {
                            if (!(MainAccountNumber.ReservationStatus == (int)ReservationType.autoCancel))
                            {
                                //responseCode = NumberBookingAPIs.UnReserveNumber(MainAccountNumber.BookedNumber);
                                //if (responseCode == 0)
                                //{
                                MainAccountNumber.ReservationStatus = (int)ReservationType.cancel;
                                MainAccountNumber.CancelReservationTime = DateTime.Now;
                                MainAccountNumber.IsHidden = true;

                                //}
                            }
                            else MainAccountNumber.IsHidden = true;
                        }
                    }
                    //--------------------------------------Sub Account Numbers -----------------------------------------------------------------------------------
                    List<int> AccessBookedNumberId = db.Access.Where(x => x.RegID == MainRegId && x.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();
                    List<Booked_Numbers> SubAccountNumbersDetails = NumberDetails.Where(x => AccessBookedNumberId.Contains(x.ID)).ToList();
                    if (SubAccountNumbersDetails != null && SubAccountNumbersDetails.Count != 0)
                    {
                        foreach (Booked_Numbers SubAccountNumber in SubAccountNumbersDetails)
                        {
                            if (!(SubAccountNumber.ReservationStatus == (int)ReservationType.autoCancel))
                            {
                                //responseCode = NumberBookingAPIs.UnReserveNumber(SubAccountNumber.BookedNumber);
                                //if (responseCode == 0)
                                //{
                                SubAccountNumber.ReservationStatus = (int)ReservationType.cancel;
                                SubAccountNumber.CancelReservationTime = DateTime.Now;
                                SubAccountNumber.IsHidden = true;
                                //ValidateVanityNumberWithPlans.CancelUserSelectedPlan(SubAccountNumber.RegId ?? 0);
                                //}
                            }
                            else SubAccountNumber.IsHidden = true;
                        }
                    }
                    db.SaveChanges();
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public CancelationRequestResponse CancelationRequest(string MSISDN)
        {
            CancelationRequestResponse Results = new CancelationRequestResponse();
            string CancelMNPErrorMessege;
            bool cancelRequests;
            WSCEntities db = new WSCEntities();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            Booked_Numbers UserBookedNumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.IsMNP == true);
            Access userSubAccount = db.Access.FirstOrDefault(x => x.BookedNumberID == UserBookedNumber.ID && x.RegID == regId && x.AccessTypeID == 1);
            if (UserBookedNumber.RegId == regId || userSubAccount != null)
            {
                if (UserBookedNumber.MNPStatusID != (int)eMNPStatus.Cancel)
                {
                    if (UserBookedNumber.MNPStatusID == (int)eMNPStatus.Pending)
                    {
                        Results.Status = (int)eMNPCancelationStatus.Success;
                        UserBookedNumber.ReservationStatus = (int)ReservationType.cancel;
                        UserBookedNumber.CancelReservationTime = DateTime.Now;
                        UserBookedNumber.MNPStatusID = (int)eMNPStatus.Cancel;
                        UserBookedNumber.IsHidden = true;
                        db.SaveChanges();

                    }
                    else
                    {
                        MNPService.MNPServiceClient client = new MNPService.MNPServiceClient();
                        cancelRequests = client.CancelRequests(MSISDN, out CancelMNPErrorMessege);
                        if (cancelRequests) Results.Status = (int)eMNPCancelationStatus.Success;
                        else
                        {
                            switch (CancelMNPErrorMessege)
                            {
                                case "Request cancellation is not allowed":
                                    Results.Status = (int)eMNPCancelationStatus.CanNotBeCancel;
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                case "Request cancellation is already in progress":
                                    Results.Status = (int)eMNPCancelationStatus.InProgress;
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                default:
                                    Results.Status = (int)eMNPCancelationStatus.CanNotBeCancel;
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    LP.WSC.Core.Logs.Logs.IntegrationError("MNPCancelation", "ErrorMessage=" + CancelMNPErrorMessege + "" + "ResponseCode=" + 0, null);
                                    return Results;

                            }

                        }
                    }
                }
                else Results.Status = (int)eMNPCancelationStatus.AlreadyCanceled;

            }
            else
            {
                Results.Status = (int)eMNPCancelationStatus.CanNotBeCancel;
                Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                LP.WSC.Core.Logs.Logs.IntegrationError("MNPCancelation", "ErrorMessage=" + Results.Response + "" + "ResponseCode=" + Results.Response, null);

            }
            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Results;
        }
    }
}
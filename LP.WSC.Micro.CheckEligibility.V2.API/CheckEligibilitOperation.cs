using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.CheckEligibility;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System.Configuration;
using RestSharp;


using System.Text;
using System.IO;
using Newtonsoft.Json;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.POPlanServices;
using System.Web.Http.ValueProviders;
using LP.Core.Utilities.CheckEligibility;

namespace LP.WSC.Micro.CheckEligibility.V2.API
{
    public class CheckEligibilitOperation : OperationBase
    {
        //string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        //string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private static int NumberOfRetries = Convert.ToInt16(ConfigurationManager.AppSettings["NumberOfRetries"]);
        private static List<string> _PassportTypeIds = ConfigurationManager.AppSettings["PassportTypeIds"].ToStringList();

        private static string sematiUrl = ConfigurationManager.AppSettings["sematiUrl"];
        private static string sematiUserName = ConfigurationManager.AppSettings["sematiUserName"];
        private static string sematiPassword = ConfigurationManager.AppSettings["sematiPassword"];
        private static List<string> OTPVerificationSkippedTypes = (ConfigurationManager.AppSettings["OTPVerificationSkippedTypes"]).ToStringList();
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static bool EnableTahaqoq = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableTahaqoq"]);
        private static bool EnableCrmCall = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableCrmCall"]);
        private static List<int> _eligibleCodesForVISAType = ConfigurationManager.AppSettings["EligibleCodesForVISAType"].ToIntegerList();
        private static string _VISATypeId = ConfigurationManager.AppSettings["VISATypeId"];
        private static string _GCCTypeId = ConfigurationManager.AppSettings["GCCTypeId"];
        private static List<string> _passportTypeIds = ConfigurationManager.AppSettings["PassportTypeIds"].ToStringList();

        private static List<int> _prepaidCodes = ConfigurationManager.AppSettings["PrepaidCodes"].ToIntegerList();
        private static List<string> _NONEligibleTypesForMNP = ConfigurationManager.AppSettings["NONEligibleTypesForMNP"].ToStringList();
        private static List<int> _eligibleCodesForGCCType = ConfigurationManager.AppSettings["EligibleCodesForGCCType"].ToIntegerList();
        private static List<int> _eligibleCodesForPassportType = ConfigurationManager.AppSettings["EligibleCodesForPassportType"].ToIntegerList();
        private static List<string> _eligibleTypesForPrepaid = ConfigurationManager.AppSettings["EligibleTypesForPrepaid"].ToStringList();

        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();

        private const string SaudiIdPrefix = "S";
        private const string IqamaIdPrefix = "I";

        public NationalitiesResponse GetNationalities(string IdType)
        {
            LP.WSC.Micro.CheckEligibility.V2.API.ActivationService.EngineLanguage language;
            NationalitiesResponse Result = new NationalitiesResponse();
            List<ListOfNationalities> ListOfNationalities = new List<ListOfNationalities>();
            string lang = HttpClientContext.Get("Lang").ToLower();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                {
                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    client.ClientCredentials.UserName.UserName = _activationUsername;
                    client.ClientCredentials.UserName.Password = _activationPassword;
                }
                if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                else language = ActivationService.EngineLanguage.Local;

                var Results = client.GetNationalityListByIDType(language, IdType);
                foreach (var result in Results)
                {

                    ListOfNationalities ListOfNationalitie = new ListOfNationalities()
                    {
                        Id = result.Code,
                        Nationality = result.Name
                    };
                    ListOfNationalities.Add(ListOfNationalitie);


                }

            }
            Result.Nationalities = ListOfNationalities;
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


        public CitiesResponse GetCities()
        {
            CitiesResponse Result = new CitiesResponse();
            List<ListOfCities> ListOfCities = new List<ListOfCities>();

            string lang = HttpClientContext.Get("Lang").ToLower();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                {
                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    client.ClientCredentials.UserName.UserName = _activationUsername;
                    client.ClientCredentials.UserName.Password = _activationPassword;
                }
                var Results = client.GetCityList();
                if (lang == "ar")
                {
                    foreach (var result in Results)
                    {
                        ListOfCities City = new ListOfCities()
                        {
                            Id = result.ID,
                            City = result.NameAr
                        };
                        ListOfCities.Add(City);


                    }

                }
                else
                {
                    foreach (var result in Results)
                    {
                        ListOfCities City = new ListOfCities()
                        {
                            Id = result.ID,
                            City = result.NameEn
                        };
                        ListOfCities.Add(City);


                    }
                }

            }

            Result.Cities = ListOfCities;
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public GetTypeResponse GetType(string MSISDN)
        {
            GetTypeResponse Result = new GetTypeResponse();
            List<ListOfTypes> ListOfTypes = new List<ListOfTypes>();
            ActivationService.EngineLanguage language;
            string lang = HttpClientContext.Get("Lang").ToLower();
            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
            else language = ActivationService.EngineLanguage.Local;

            using (WSCEntities db = new WSCEntities())
            {
                int customerCode = 0;
                // checking customer product code
                Booked_Numbers booked = new Booked_Numbers();
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    booked = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3);
                }
                else
                {
                    int registrationId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    booked = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registrationId);
                }
                if (booked != null) customerCode = Convert.ToInt16(booked.ProductCode);

                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                {
                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                    {
                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;
                    }
                    var Results = client.GetIdTypeList(language);

                    foreach (var result in Results)
                    {
                        ListOfTypes Type = new ListOfTypes()
                        {
                            Id = result.Code,
                            Type = result.Name
                        };

                        if (
                            (booked.IsMNP && (Type.Id == _GCCTypeId || Type.Id == _VISATypeId))
                            ||
                            (_prepaidCodes.Any(value => value == customerCode) && !_eligibleTypesForPrepaid.Any(code => code == Type.Id))
                            || (Type.Id == _VISATypeId && !_eligibleCodesForVISAType.Any(code => code == customerCode))
                            || (Type.Id == _GCCTypeId && (!_eligibleCodesForGCCType.Any(code => code == customerCode /*|| booked.IsMNP)*/)))
                            || (_PassportTypeIds.Any(code => code == Type.Id) && (!_eligibleCodesForPassportType.Any(code => code == customerCode /*|| booked.IsMNP*/)))

                            )
                            continue;

                        if (booked.IsMNP && _NONEligibleTypesForMNP.Any(code => code == Type.Id))
                            continue;

                        ListOfTypes.Add(Type);

                    }
                }

                var mergedList = ListOfTypes
                        .GroupBy(x => x.Id == SaudiIdPrefix || x.Id == IqamaIdPrefix ? "I" : x.Id)
                        .Select(g => new ListOfTypes { Id = g.Key, Type = string.Join("/", g.Select(x => x.Type)) }).ToList();

                Result.Types = mergedList;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        }

        public CheckEligibilityV2Response CheckEligibility(string IDNumber, string IDType, string NationalityID, string CityId, string ContactNumber, string PassportID, string iSOCode)
        {
            bool CheckEligibilityAgain = true;
            string UserSessionId = (string)HttpClientContext.Get("APISessionId");
            CheckEligibilityV2Response Result = new CheckEligibilityV2Response();
            if (ContactNumber != null)
                ContactNumber = ContactNumber.Replace(" ", "");

            int isMNP = 0;
            bool isVistorVisa = IDType == _VISATypeId ? true : false;
            bool isGCCType = IDType == _GCCTypeId ? true : false;
            bool isPassportType = _passportTypeIds.Any(x => x == IDType) ? true : false;

            IDType = IdentifyIqamaOrSaudiId.IdentifyIdTypeFromIdNumber(IDNumber, IDType);

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (UserSessionId != null)
                    {

                        int UserRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        ActivationService.EligibilityServiceResponse checkEligibility = new ActivationService.EligibilityServiceResponse();
                        Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == UserRegidInt);
                        UserSelectedPlan userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == UserRegidInt);
                        Booked_Numbers Usernumberdetails = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true && x.RegId == UserRegidInt);
                        if (Usernumberdetails != null)
                            isMNP = 1;
                        if (UserRegistration.CustomerEligibililty == null)
                        {
                            UserRegistration.CustomerEligibililty = new CustomerEligibililty()
                            {
                                IDNumber = IDNumber,
                                IDType = IDType,
                                NationalityID = NationalityID,
                                CityID = CityId,
                                PassportID = PassportID,
                                isoCode3 = iSOCode

                            };

                        }
                        else
                        {
                            if (UserRegistration.CustomerEligibililty.IsEligibile == false)
                            {
                                UserRegistration.CustomerEligibililty.IDNumber = IDNumber;
                                UserRegistration.CustomerEligibililty.IDType = IDType;
                                UserRegistration.CustomerEligibililty.NationalityID = NationalityID;
                                UserRegistration.CustomerEligibililty.CityID = CityId;
                                UserRegistration.CustomerEligibililty.PassportID = PassportID;
                                UserRegistration.CustomerEligibililty.isoCode3 = iSOCode;

                            }
                            else if (IDNumber != UserRegistration.CustomerEligibililty.IDNumber)
                            {
                                UserRegistration.CustomerEligibililty.IDNumber = IDNumber;
                                UserRegistration.CustomerEligibililty.IDType = IDType;
                                UserRegistration.CustomerEligibililty.NationalityID = NationalityID;
                                UserRegistration.CustomerEligibililty.CityID = CityId;
                                UserRegistration.CustomerEligibililty.PassportID = PassportID;
                                UserRegistration.CustomerEligibililty.isoCode3 = iSOCode;
                                CheckEligibilityAgain = true;
                            }
                            else
                            {
                                CheckEligibilityAgain = false;

                            }
                        }


                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {

                            try
                            {
                                if (CheckEligibilityAgain || !EnableTahaqoq)
                                {
                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                    {
                                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                        client.ClientCredentials.UserName.UserName = _activationUsername;
                                        client.ClientCredentials.UserName.Password = _activationPassword;
                                    }


                                    ActivationService.ActivationSubscriptionType _SubscriptionType;
                                    if (ratePlan == "postpaid")
                                        _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                                    else
                                        _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;



                                    if (userplan != null && postpaidproducts.Contains(userplan.ProductCode))
                                    {
                                        _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                                        Result.IsPostPaid = true;

                                    }

                                    checkEligibility = client.CheckEligibilityService(new ActivationService.EligibilityServiceRequest
                                    {
                                        IDNumber = IDNumber,
                                        IDType = IDType,
                                        NationalityCode = NationalityID,
                                        SubscriptionType = _SubscriptionType,
                                        IsPortIn = isMNP

                                    });

                                    Result.IsEligible = checkEligibility.IsEligible;
                                    UserRegistration.CustomerEligibililty.IsEligibile = checkEligibility.IsEligible;
                                    db.SaveChanges();
                                    if (checkEligibility.IsEligible)
                                    {
                                        UserRegistration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(UserRegistration.CustomerEligibililty.IDType);
                                        //UserRegistration.CustomerEligibililty.IsEligibleForAbsher ?? false;
                                        db.SaveChanges();
                                    }
                                }


                                if (!isVistorVisa && !isGCCType && !isPassportType)
                                {   //-------------------Add Tahaqoq Valedation on the Customer Contact number -----------------------

                                    if (EnableTahaqoq && (checkEligibility.IsEligible || CheckEligibilityAgain == false))
                                    {
                                        if (CheckEligibilityAgain == false)
                                        {
                                            Result.IsEligible = true;
                                        }
                                        List<ContactNumberValidation> _contactNumberValidation = db.ContactNumberValidation.Where(x => x.RegId == UserRegidInt).ToList();

                                        if (_contactNumberValidation != null && _contactNumberValidation.Count > 0)
                                        {
                                            if (OTPVerificationSkippedTypes.Contains(IDType.ToUpper()))
                                            {
                                                CustomerContactInfo customerContactInfo = new CustomerContactInfo();
                                                customerContactInfo.ContactNumber = ContactNumber;
                                                customerContactInfo.RegId = UserRegidInt;
                                                customerContactInfo.SubmitTime = DateTime.Now;
                                                db.CustomerContactInfo.Add(customerContactInfo);

                                                db.SaveChanges();
                                                Result.OTPNeeded = false;
                                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Result;

                                            }
                                            if (_contactNumberValidation.FirstOrDefault(x => x.ContactNumber == ContactNumber && x.IsValid == true) != null)
                                            {
                                                Result.IsEligible = true;
                                                Result.OTPNeeded = true;

                                                //if ((_contactNumberValidation.FirstOrDefault(x => x.ContactNumber == ContactNumber && x.IsValid == true).OTPVerificationDone == true))
                                                //    Result.OTPNeeded = false;
                                                //else
                                                //    Result.OTPNeeded = true;

                                            }
                                            else if (_contactNumberValidation.FirstOrDefault(x => x.ContactNumber == ContactNumber && x.IsValid == false) != null)
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.ContactNumberNotValid].Result;
                                                return Result;
                                            }
                                            else if (!isVistorVisa && (_contactNumberValidation.FirstOrDefault(x => /*x.IsValid == false &&*/ x.CNCounterOfRetry.CountOfRetry < NumberOfRetries && (x.CNCounterOfRetry.RetryDate == null || x.CNCounterOfRetry.RetryDate < DateTime.Today)) != null))
                                            {
                                                // restrict tahaqoq for visetor visa customer
                                                TahaqoqRequest tahaqoqRequest = new TahaqoqRequest();
                                                tahaqoqRequest.mobileNumber = ContactNumber;
                                                tahaqoqRequest.personId = IDNumber;
                                                tahaqoqRequest.personIdType = IDType.ToUpper();

                                                if (Tahaqoq(tahaqoqRequest))
                                                {
                                                    ContactNumberValidation _contactNumberDetails = new ContactNumberValidation();
                                                    _contactNumberDetails.ContactNumber = ContactNumber;
                                                    _contactNumberDetails.RegId = UserRegidInt;
                                                    _contactNumberDetails.SubmitTime = DateTime.Now;
                                                    _contactNumberDetails.IsValid = true;
                                                    db.ContactNumberValidation.Add(_contactNumberDetails);


                                                    //-----------Add contact Number in CustomerContactInfo Table 

                                                    //CustomerContactInfo customerContactInfo = new CustomerContactInfo();
                                                    //customerContactInfo.ContactNumber = ContactNumber;
                                                    //customerContactInfo.RegId = UserRegidInt;
                                                    //customerContactInfo.SubmitTime = DateTime.Now;
                                                    //db.CustomerContactInfo.Add(customerContactInfo);

                                                    db.SaveChanges();
                                                    Result.IsEligible = true;
                                                    Result.OTPNeeded = true;



                                                }
                                                else
                                                {
                                                    ContactNumberValidation _contactNumberDetails = new ContactNumberValidation();
                                                    _contactNumberDetails.ContactNumber = ContactNumber;
                                                    _contactNumberDetails.RegId = UserRegidInt;
                                                    _contactNumberDetails.SubmitTime = DateTime.Now;
                                                    _contactNumberDetails.IsValid = false;
                                                    db.ContactNumberValidation.Add(_contactNumberDetails);
                                                    _contactNumberValidation.FirstOrDefault().CNCounterOfRetry.CountOfRetry += 1;
                                                    _contactNumberValidation.FirstOrDefault().CNCounterOfRetry.RetryDate = DateTime.Today;
                                                    db.SaveChanges();

                                                    Result.Response = (new ValidationMsg())[ResponseCode.TahaqaqValidationFailed].Result;
                                                    return Result;
                                                }




                                            }
                                            else
                                            {
                                                Result.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                                return Result;
                                            }





                                        }
                                        else
                                        {
                                            if (!OTPVerificationSkippedTypes.Contains(IDType.ToUpper()))
                                            {


                                                TahaqoqRequest tahaqoqRequest = new TahaqoqRequest();
                                                tahaqoqRequest.mobileNumber = ContactNumber;
                                                tahaqoqRequest.personId = IDNumber;
                                                tahaqoqRequest.personIdType = IDType.ToUpper();

                                                if (Tahaqoq(tahaqoqRequest))
                                                {
                                                    CNCounterOfRetry CNCounterOfRetry = new CNCounterOfRetry()
                                                    {
                                                        CountOfRetry = 1,
                                                        RetryDate = DateTime.Today,
                                                        RegId = UserRegidInt
                                                    };
                                                    db.CNCounterOfRetry.Add(CNCounterOfRetry);
                                                    ContactNumberValidation _contactNumberDetails = new ContactNumberValidation();
                                                    _contactNumberDetails.ContactNumber = ContactNumber;
                                                    _contactNumberDetails.RegId = UserRegidInt;
                                                    _contactNumberDetails.SubmitTime = DateTime.Now;
                                                    _contactNumberDetails.IsValid = true;
                                                    db.ContactNumberValidation.Add(_contactNumberDetails);
                                                    db.SaveChanges();

                                                    //-----------Add contact Number in CustomerContactInfo Table 

                                                    //CustomerContactInfo customerContactInfo = new CustomerContactInfo();
                                                    //customerContactInfo.ContactNumber = ContactNumber;
                                                    //customerContactInfo.RegId = UserRegidInt;
                                                    //customerContactInfo.SubmitTime = DateTime.Now;
                                                    //db.CustomerContactInfo.Add(customerContactInfo);

                                                    db.SaveChanges();
                                                    Result.IsEligible = true;
                                                    Result.OTPNeeded = true;

                                                }
                                                else
                                                {

                                                    CNCounterOfRetry CNCounterOfRetry = new CNCounterOfRetry()
                                                    {
                                                        CountOfRetry = 1,
                                                        RetryDate = DateTime.Today,
                                                        RegId = UserRegidInt
                                                    };
                                                    db.CNCounterOfRetry.Add(CNCounterOfRetry);

                                                    ContactNumberValidation _contactNumberDetails = new ContactNumberValidation();
                                                    _contactNumberDetails.ContactNumber = ContactNumber;
                                                    _contactNumberDetails.RegId = UserRegidInt;
                                                    _contactNumberDetails.SubmitTime = DateTime.Now;
                                                    _contactNumberDetails.IsValid = false;
                                                    db.ContactNumberValidation.Add(_contactNumberDetails);
                                                    db.SaveChanges();




                                                    Result.Response = (new ValidationMsg())[ResponseCode.TahaqaqValidationFailed].Result;
                                                    return Result;
                                                }
                                            }
                                            else
                                            {
                                                CustomerContactInfo customerContactInfo = new CustomerContactInfo();
                                                customerContactInfo.ContactNumber = ContactNumber;
                                                customerContactInfo.RegId = UserRegidInt;
                                                customerContactInfo.SubmitTime = DateTime.Now;
                                                db.CustomerContactInfo.Add(customerContactInfo);

                                                db.SaveChanges();
                                                Result.IsEligible = true;
                                                Result.OTPNeeded = false;

                                            }

                                        }

                                    }
                                    else if (!EnableTahaqoq)
                                    {
                                        Result.IsEligible = checkEligibility.IsEligible;
                                        Result.OTPNeeded = checkEligibility.IsEligible;
                                    }

                                    //-------------------Add Tahaqoq valedation on teh customer Contact number -----------------------

                                    //--------------------Send otp ----------------
                                    if (Result.OTPNeeded)
                                    {
                                        string verficationCode;
                                        VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == ContactNumber && p.ExpiryDate > DateTime.Now && p.Status == 1);
                                        if (ExistVerification != null)
                                            verficationCode = ExistVerification.Code;
                                        else
                                        {
                                            verficationCode = CommonUtilites.GeneratePin();
                                            VerificationOTP verficationTbl = (new VerificationOTP
                                            {
                                                MSISDN = ContactNumber,
                                                Code = verficationCode,
                                                CodeDateTime = DateTime.Now,

                                                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                                                Status = 1
                                            });
                                            db.VerificationOTP.Add(verficationTbl);
                                            db.SaveChanges();
                                        }


                                        NotificationEngine notification = new NotificationEngine();
                                        List<EventParam> parameterList = new List<EventParam>();

                                        parameterList = new List<EventParam>();
                                        parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
                                        parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = VerficationCodeExpiryPeriod });
                                        //Dont send lang as requsted by NA team (Filip)
                                        //parameterList.Add(new EventParam() { Name = "App_Lang", Value = (string)HttpClientContext.Get("Lang") });
                                        //parameterList.Add(new EventParam() { Name = "Lang", Value = (string)HttpClientContext.Get("Lang") });
                                        //parameterList.Add(new EventParam() { Name = "Language", Value = (string)HttpClientContext.Get("Lang") });

                                        notification.CallNotification("Activation/SendActivationOTP", ContactNumber, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                                    }
                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                db.SaveChanges();
                                return Result;
                            }
                        }


                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return Result;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Result;
                }

            }
        }

        public IsEligibleForAbsherResponse IsEligibleForAbsher()
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            IsEligibleForAbsherResponse Result = new IsEligibleForAbsherResponse();

            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (UserDetails.CustomerEligibililty != null)
                    {
                        try
                        {
                            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                            {

                                UserDetails.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(UserDetails.CustomerEligibililty.IDType);
                                Result.IsEligible = UserDetails.CustomerEligibililty.IsEligibleForAbsher ?? false;
                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Activation-IsIdTypeEligibleForAbsher", regId.ToString(), ex);
                            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.IsEligible = false;
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public bool Tahaqoq(TahaqoqRequest requestData_)
        {
            string apiUrl = sematiUrl;
            string username = sematiUserName;
            string password = sematiPassword;

            string requestData = Newtonsoft.Json.JsonConvert.SerializeObject(requestData_);


            try
            {
                var client = new RestClient(apiUrl);
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(username + ":" + password)));
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", requestData, ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string responseContent = response.Content;
                    var test = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    return test["data"]["valid"];
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "TahaqoqServuce" /*+ requestData.mobileNumber + requestData.personId + requestData.personIdType*/);


            }
            return true;
        }


        public IsEligibleForPostpaidResponse IsEligibleForPostPaid(string MSISDN, string PPLCode, string FirstName, string LastName, DateTime DateOfBirth, int? MaritalStatus, int? Gender, string Residence, string Nationality, string PhoneNumber)
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            IsEligibleForPostpaidResponse Result = new IsEligibleForPostpaidResponse();
            EvaluateCustomerResponse evaluateCustomerResponse = null;
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                    Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (UserDetails.CustomerEligibililty != null && EnableCrmCall)
                    {
                        if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName) /*&& string.IsNullOrEmpty(DateOfBirth)*/ && MaritalStatus != 0 && Gender != 0 && string.IsNullOrEmpty(Residence) && string.IsNullOrEmpty(Nationality) && string.IsNullOrEmpty(PhoneNumber))
                        {
                            Result.IsEligible = false;
                            Result.CRMINFOMissing = false;
                            Result.CRMINFO = new CRMINFO()
                            {
                                DateOfBirth = null,
                                FirstName = null,
                                LastName = null,
                                Gender = 0,
                                MaritalStatus = 0,
                                Nationality = null,
                                PhoneNumber = null,
                                Residence = null

                            };
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        try
                        {
                            if (!string.IsNullOrEmpty(MSISDN) && !string.IsNullOrEmpty(PPLCode))
                            {
                                //-----------------update CRM Missing data -----------------------------
                                if (MaritalStatus != 0 && MaritalStatus != null)
                                {
                                    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest() { });
                                }

                                if (EnableCrmCall)
                                {
                                    evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = UserDetails.CustomerEligibililty.IDNumber, MSISDN = MSISDN, PPLCode = PPLCode, TransactionType = 3, DateOfBirth = DateOfBirth, FirstName = FirstName, FamilyName = LastName, Gender = Gender ?? 0, MaritalStatus = MaritalStatus ?? 0, IdType = UserDetails.CustomerEligibililty.IDType, Nationality = Convert.ToInt16(UserDetails.CustomerEligibililty.NationalityID) });
                                    if (evaluateCustomerResponse == null || evaluateCustomerResponse.AllowPreToPostMigration == false)
                                    {
                                        Result.IsEligible = false;
                                        Result.CRMINFOMissing = false;
                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                        return Result;
                                    }
                                    else
                                    {

                                        Result.IsEligible = true;
                                        Result.CRMINFOMissing = false;

                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    Result.IsEligible = true;
                                    Result.CRMINFOMissing = false;

                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;
                                }
                            }

                            else if (userplan != null && postpaidproducts.Contains(userplan.ProductCode))
                            {
                                ResultCode resultCode;
                                List<int> planIds = userplan.SubscriptionTypeIDs.ToIntegerList();
                                POPlanServices POclient = new POPlanServices();

                                List<PredefinedPlan> predefinedPlan = POclient.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(userplan.ProductCode), ServiceIds = planIds }, out resultCode);
                                if (resultCode.ErrorCode == "000" && predefinedPlan != null && predefinedPlan.Count > 0)
                                {

                                    evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = UserDetails.CustomerEligibililty.IDNumber, MSISDN = null, PPLCode = predefinedPlan.FirstOrDefault().Code, TransactionType = 1, DateOfBirth = DateOfBirth, FirstName = FirstName, FamilyName = LastName, Gender = Gender ?? 0, MaritalStatus = MaritalStatus ?? 0, IdType = UserDetails.CustomerEligibililty.IDType, Nationality = Convert.ToInt16(UserDetails.CustomerEligibililty.NationalityID) });

                                    if (evaluateCustomerResponse == null || evaluateCustomerResponse.AllowPostpaidActivation == false)
                                    {

                                        db.UserSelectedPlan.Remove(userplan);

                                        if (MaritalStatus != 0)
                                        {
                                            UserDetails.CustomerEligibililty.MaritalStatus = MaritalStatus;
                                            UserDetails.CustomerEligibililty.Gender = Gender;
                                        }

                                        db.SaveChanges();
                                        Result.IsEligible = false;


                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                        return Result;
                                    }
                                    else
                                    {
                                        Result.IsEligible = true;
                                        Result.CRMINFOMissing = false;
                                        //if (Result.CRMINFOMissing)
                                        //{
                                        //    ReadCustomerResponse result = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = UserDetails.CustomerID });

                                        //    if (result.Data != null)
                                        //    {
                                        //        Result.CRMINFO = new CRMINFO();
                                        //        Result.CRMINFO.FirstName = result.Data.firstname;
                                        //        Result.CRMINFO.LastName = result.Data.lastname;
                                        //        Result.CRMINFO.DateOfBirth = result.Data.birthdate;
                                        //        Result.CRMINFO.Residence = result.Data.address;
                                        //        Result.CRMINFO.Gender = result.Data.gender;
                                        //        Result.CRMINFO.MaritalStatus = null;

                                        //    }

                                        //}
                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.TheSelectedplannotAvailableUnderTheSelectedProduct].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result;
                                return Result;
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Activation-IsIdTypeEligibleForAbsher", regId.ToString(), ex);
                            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        if (EnableCrmCall)
                        {
                            Result.IsEligible = false;
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.IsEligible = true;
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public MaritalStatusesAndGendersResponse GetMaritalStatuses()
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            MaritalStatusesAndGendersResponse Result = new MaritalStatusesAndGendersResponse();

            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Result.MaritalStatuses = db.MaritalStatuses.Select(x => new Lookup()
                    {
                        Id = x.Id,
                        NameEn = x.NameEN,
                        NameAR = x.NameAR,
                        Code = x.Code
                    }).ToList();

                    Result.Genders = db.Genders.Select(x => new Lookup()
                    {
                        Id = x.Id,
                        NameEn = x.NameEN,
                        NameAR = x.NameAR,
                        Code = x.Code
                    }).ToList();
                }
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return Result;
        }


        public SIMDeloveryOptionsResponse SimDeliveryOptionsbyID()
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SIMDeloveryOptionsResponse result = new SIMDeloveryOptionsResponse();
            using (WSCEntities db = new WSCEntities())
            {
                if (regId != 0)
                {
                    Registration oRegistration = db.Registration.Where(x => x.ID == regId).FirstOrDefault();

                    CustomerEligibililty customerEligibililty = db.CustomerEligibililty.Where(x => x.ID == oRegistration.CustomerEligibililtyID).FirstOrDefault();
                    string customerIDType = customerEligibililty.IDType;

                    var data = db.SIMDeliveryOptionMapping.Where(x => x.IDType == customerIDType).ToList();
                    var options = data.Select(x => x.SIMDeliveryOption);

                    result.esim = options.Where(x => x.Option == "esim").FirstOrDefault().Value;
                    result.needs_delivery = options.Where(x => x.Option == "needs_delivery").FirstOrDefault().Value;
                    result.visit_store = options.Where(x => x.Option == "visit_store").FirstOrDefault().Value;
                    result.already_have_sim = options.Where(x => x.Option == "already_have_sim").FirstOrDefault().Value;

                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                }
                return result;
            }
        }

        public PhysicalSimDeliveryOptionsResponse PhysicalSimDeliveryOptions()
        {
            PhysicalSimDeliveryOptionsResponse response = new PhysicalSimDeliveryOptionsResponse();

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId == 0)
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

            Registration registration;
            CustomerEligibililty customerEligibility;
            List<SIMDeliveryOptionMapping> simDeliveryOptionMapping;
            List<SIMDeliveryOption> simOptions;

            using (WSCEntities db = new WSCEntities())
            {
                registration = db.Registration.Where(x => x.ID == regId).FirstOrDefault();
                customerEligibility = db.CustomerEligibililty.Where(x => x.ID == registration.CustomerEligibililtyID).FirstOrDefault();
                simDeliveryOptionMapping = db.SIMDeliveryOptionMapping.Where(x => x.IDType == customerEligibility.IDType).ToList();
                simOptions = simDeliveryOptionMapping.Select(o => o.SIMDeliveryOption).ToList();
            }

            response.NeedsDelivery = simOptions.Where(o => o.Option == "needs_delivery").FirstOrDefault().Value;
            response.VisitStore = simOptions.Where(o => o.Option == "visit_store").FirstOrDefault().Value;

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }
    }
}

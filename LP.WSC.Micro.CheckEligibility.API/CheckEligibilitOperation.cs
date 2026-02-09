using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.CheckEligibility;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.Utilites;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using System.Runtime.InteropServices;
using LP.Core.Utilities.CheckEligibility;

namespace LP.WSC.Micro.CheckEligibility.API
{
    public class CheckEligibilitOperation : OperationBase
    {

        //string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        //string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private static string _VISATypeId = ConfigurationManager.AppSettings["VISATypeId"];
        private static string _GCCTypeId = ConfigurationManager.AppSettings["GCCTypeId"];
        private static List<string> _PassportTypeIds = ConfigurationManager.AppSettings["PassportTypeIds"].ToStringList();

        private static string _baseAddressForActivation = ConfigurationManager.AppSettings["BaseAddressForActivation"];
        private static List<int> _eligibleCodesForVISAType = ConfigurationManager.AppSettings["EligibleCodesForVISAType"].ToIntegerList();
        private static List<int> _eligibleCodesForGCCType = ConfigurationManager.AppSettings["EligibleCodesForGCCType"].ToIntegerList();
        private static List<int> _eligibleCodesForPassportType = ConfigurationManager.AppSettings["EligibleCodesForPassportType"].ToIntegerList();
        private static List<string> _eligibleTypesForPrepaid = ConfigurationManager.AppSettings["EligibleTypesForPrepaid"].ToStringList();
        private static List<int> _prepaidCodes = ConfigurationManager.AppSettings["PrepaidCodes"].ToIntegerList();
        private static List<string> _NONEligibleTypesForMNP = ConfigurationManager.AppSettings["NONEligibleTypesForMNP"].ToStringList();

        private const string SaudiIdPrefix = "S";
        private const string IqamaIdPrefix = "I";

        public NationalitiesResponse GetNationalities(string IdType)
        {
            LP.WSC.Micro.CheckEligibility.API.ActivationService.EngineLanguage language;
            NationalitiesResponse Result = new NationalitiesResponse();
            List<ListOfNationalities> ListOfNationalities = new List<ListOfNationalities>();
            string lang = HttpClientContext.Get("Lang").ToLower();

            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
            else language = ActivationService.EngineLanguage.Local;


            HttpClient client = new HttpClient();
            try
            {
                string url = string.Format("{0}/getNationalityListByIdType?idType={1}&language={2}", _baseAddressForActivation, IdType, language.ToString().ToUpper());
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    NationalitiesAPIResponse data = JsonConvert.DeserializeObject<NationalitiesAPIResponse>(result);
                    ListOfNationalities = data.CountryList.Select(x => new DataContract.CheckEligibility.ListOfNationalities()
                    {
                        Id = x.Code.ToString(),
                        Nationality = x.Name,
                        isoCode = x.IsoCode,
                    }).ToList();
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("getNationalityListByIdType", "StatusCode: " + response.StatusCode);
                    HttpClientContext.Add("ResponseCode", "FAILED");
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("getNationalityListByIdType", "ex: " + ex);
                HttpClientContext.Add("ResponseCode", "FAILED");
            }
            //using (ActivationService.ActivationServiceClient client2 = new ActivationService.ActivationServiceClient())
            //{
            //    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
            //    {
            //        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
            //        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
            //        client2.ClientCredentials.UserName.UserName = _activationUsername;
            //        client2.ClientCredentials.UserName.Password = _activationPassword;
            //    }
            //    if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
            //    else language = ActivationService.EngineLanguage.Local;

            //    var Results = client2.GetNationalityListByIDType(language, IdType);
            //    foreach (var result in Results)
            //    {

            //        ListOfNationalities ListOfNationalitie = new ListOfNationalities()
            //        {
            //            Id = result.Code,
            //            Nationality = result.Name
            //        };
            //        ListOfNationalities.Add(ListOfNationalitie);


            //    }

            //}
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
            LP.WSC.Micro.CheckEligibility.API.ActivationService.EngineLanguage language;
            string lang = HttpClientContext.Get("Lang").ToLower();
            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
            else language = ActivationService.EngineLanguage.Local;

            using (WSCEntities db = new WSCEntities())
            {
                int customerCode = 0;
                
                // checking customer product code
                Booked_Numbers booked=new Booked_Numbers();
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    booked = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber==MSISDN && x.ReservationStatus==3);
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

        public CheckEligibilityResponse CheckEligibility(string IDNumber, string IDType, string NationalityID, string CityId)
        {
            string UserSessionId = (string)HttpClientContext.Get("APISessionId");
            IDType = IdentifyIqamaOrSaudiId.IdentifyIdTypeFromIdNumber(IDNumber, IDType);
            CheckEligibilityResponse Result = new CheckEligibilityResponse();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (UserSessionId != null)
                    {
                        //string UserRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == UserSessionId && x.APIKey == "RegId").APIValue;
                        //int UserRegidInt = int.Parse(UserRegid);
                        int UserRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == UserRegidInt);
                        if (UserRegistration.CustomerEligibililty == null)
                        {
                            UserRegistration.CustomerEligibililty = new CustomerEligibililty()
                            {
                                IDNumber = IDNumber,
                                IDType = IDType,
                                NationalityID = NationalityID,
                                CityID = CityId

                            };

                        }
                        else
                        {
                            UserRegistration.CustomerEligibililty.IDNumber = IDNumber;
                            UserRegistration.CustomerEligibililty.IDType = IDType;
                            UserRegistration.CustomerEligibililty.NationalityID = NationalityID;
                            UserRegistration.CustomerEligibililty.CityID = CityId;
                        }

                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {

                            try
                            {
                                if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                {
                                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                    client.ClientCredentials.UserName.UserName = _activationUsername;
                                    client.ClientCredentials.UserName.Password = _activationPassword;
                                }
                                ActivationService.EligibilityServiceResponse checkEligibility = new ActivationService.EligibilityServiceResponse();

                                ActivationService.ActivationSubscriptionType _SubscriptionType;
                                if (ratePlan == "postpaid")
                                    _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                                else
                                    _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;

                                checkEligibility = client.CheckEligibilityService(new ActivationService.EligibilityServiceRequest { IDNumber = IDNumber, IDType = IDType, NationalityCode = NationalityID, SubscriptionType = _SubscriptionType /*ActivationService.ActivationSubscriptionType.Postpaid */ });
                                Result.IsEligible = checkEligibility.IsEligible;
                                UserRegistration.CustomerEligibililty.IsEligibile = checkEligibility.IsEligible;
                                db.SaveChanges();
                                if (checkEligibility.IsEligible)
                                {
                                    UserRegistration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(UserRegistration.CustomerEligibililty.IDType);
                                    //UserRegistration.CustomerEligibililty.IsEligibleForAbsher ?? false;
                                    db.SaveChanges();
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
    }
}
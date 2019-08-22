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

namespace LP.WSC.Micro.CheckEligibility.API
{
    public class CheckEligibilitOperation : OperationBase
    {
        public NationalitiesResponse GetNationalities(string IdType)
        {
            LP.WSC.Micro.CheckEligibility.API.ActivationService.EngineLanguage language;
            NationalitiesResponse Result = new NationalitiesResponse();
            List<ListOfNationalities> ListOfNationalities = new List<ListOfNationalities>();
            string lang = HttpClientContext.Get("Lang").ToLower();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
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

        public GetTypeResponse GetType()
        {
            GetTypeResponse Result = new GetTypeResponse();
            List<ListOfTypes> ListOfTypes = new List<ListOfTypes>();
            LP.WSC.Micro.CheckEligibility.API.ActivationService.EngineLanguage language;
            string lang = HttpClientContext.Get("Lang").ToLower();
            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
            else language = ActivationService.EngineLanguage.Local;
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                var Results = client.GetIdTypeList(language);

                foreach (var result in Results)
                {
                    ListOfTypes Type = new ListOfTypes()
                    {
                        Id = result.Code,
                        Type = result.Name
                    };
                    ListOfTypes.Add(Type);


                }

            }   

            Result.Types = ListOfTypes;
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public CheckEligibilityResponse CheckEligibility(string IDNumber, string IDType, string NationalityID, string CityId)
        {
            CheckEligibilityResponse Result = new CheckEligibilityResponse();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                ActivationService.EligibilityServiceResponse checkEligibility = new ActivationService.EligibilityServiceResponse();

                checkEligibility = client.CheckEligibilityService(new ActivationService.EligibilityServiceRequest { IDNumber = IDNumber, IDType = IDType,NationalityCode = NationalityID , SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid  });

                Result.IsEligible = checkEligibility.IsEligible;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        
        }
    }
}
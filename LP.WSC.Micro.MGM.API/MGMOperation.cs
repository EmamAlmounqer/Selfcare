using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.MGM;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Services = LP.WSC.Micro.DataContract.MGM.Services;

namespace LP.WSC.Micro.MGM.API
{
    public class MGMOperation : OperationBase
    {
        private bool IsITGMAConnection = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsITGMAConnection") ?? "false");
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DefaultProduct") ?? "1");
        private int PromoID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PromoID"));

        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public MGMCodeDetailsResponse CodeDetails(string MSISDN)
        {
            DateTime UserActivationDateTime = DateTime.MinValue;
            MGMCodeDetailsResponse Response = new MGMCodeDetailsResponse();
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p =>/* p.RegId == RegID &&*/ p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        SubscribtionData subscribtionDetails = null;
                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NobillResult == 0)
                        {

                            string accountNumber = subscribtionDetails.account_number;
                            if (IsITGMAConnection)
                            {
                                using (ITGMAActivationService.ActivationServiceClient Client = new ITGMAActivationService.ActivationServiceClient())
                                {

                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                    {
                                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                        Client.ClientCredentials.UserName.UserName = _activationUsername;
                                        Client.ClientCredentials.UserName.Password = _activationPassword;
                                    }

                                    try
                                    {
                                        UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));                               
                                    }
                                    catch(Exception ex)
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + NumbersDetails.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + NumbersDetails.BookedNumber);
                                        Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                        return Response;
                                    }
                                }
                            }
                            else
                            {
                                ActivationService.GetClient Client = new ActivationService.GetClient();
                                try
                                {
                                    var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                    UserActivationDateTime = /*ActivationDetails.ActivationDate;*/ new DateTime(ActivationDetails.ActivationDate.Year, ActivationDetails.ActivationDate.Month, ActivationDetails.ActivationDate.Day, ActivationDetails.ActivationDate.Hour, ActivationDetails.ActivationDate.Minute, ActivationDetails.ActivationDate.Second, ActivationDetails.ActivationDate.Kind);


                                }
                                catch
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + NumbersDetails.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + NumbersDetails.BookedNumber);
                                    Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                                    return Response;
                                }
                            }

                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + NumbersDetails.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                            Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Response;
                        }
                        int NoOfActiveDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays"));
                        if ((DateTime.Now.AddDays(-NoOfActiveDays)) > UserActivationDateTime)
                        {
                            PromoCode oPromoCode = db.PromoCode.FirstOrDefault(e => e.IsMGM == true && e.BookedNumberId == NumbersDetails.ID && e.ExpiryDate > DateTime.Now);
                            if (oPromoCode != null)
                            {
                                Response.Code = oPromoCode.Code;
                                Response.CanGenerateAfter = UserActivationDateTime.AddDays(NoOfActiveDays);
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {
                                Random rand = new Random();
                                string refererCode = string.Empty;
                                string randomCode;
                                for (int retry = 1; retry <= 20; retry++)
                                {
                                    randomCode = string.Empty;
                                    //for (int item = 1; item <= 5; item++)
                                    //{
                                    //    randomCode = randomCode + rand.Next(1, 9);
                                    //}
                                    //refererCode = customerFullName.Substring(0, 5).ToUpper() + randomCode;
                                    //refererCode = randomCode;
                                    //const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                                    //refererCode = new string(Enumerable.Repeat(chars, 10)
                                    // .Select(s => s[rand.Next(s.Length)]).ToArray());
                                    refererCode = LP.WSC.Micro.MGM.API.CodeGenerator.CodeGenerator.GetGeneratedCode(MSISDN.Substring(MSISDN.Length - 7, 7)).Substring(0, 10);
                                    PromoCode promoCode = db.PromoCode.FirstOrDefault(x => x.Code == refererCode);
                                    if (promoCode == null)
                                    {
                                        db.PromoCode.Add(new PromoCode
                                        {
                                            IsMGM = true,
                                            BookedNumberId = NumbersDetails.ID,
                                            Code = refererCode,
                                            MaxNumberOfUses = 5000,
                                            ExpiryDate = DateTime.Now.AddDays(NoOfActiveDays),
                                            Status = 1,
                                            PromoID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PromoID")),
                                            PromoTypeID = 1,
                                            PluginCode = "",
                                            Permission="SC"
                                        });
                                        db.SaveChanges();
                                        Response.Code = refererCode;
                                        Response.CanGenerateAfter = UserActivationDateTime.AddDays(NoOfActiveDays);
                                        break;
                                    }
                                }
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            Response.CanGenerateAfter = UserActivationDateTime.AddDays(NoOfActiveDays);
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public MGMRecentRefereesResponse RecentReferees(string MSISDN)
        {
            MGMRecentRefereesResponse Response = new MGMRecentRefereesResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        POPlanServices POclient = new POPlanServices();
                        var currents = POclient.GetRecentMGMReferees(MSISDN, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            Response.Referees = new List<Referees>();
                            Referees oReferees;
                            if (currents.RefereeDetails != null && currents.RefereeDetails.Count > 0)
                            {
                                foreach (MGMRefereeDetails item in currents.RefereeDetails)
                                {
                                    oReferees = new Referees();
                                    oReferees.MSISDN = item.MSISDN;
                                    Response.Referees.Add(oReferees);
                                }
                            }
                            Response.Limits = new Limits();
                            //Limits oLimits = new Limits();
                            if (currents != null)
                            {
                                Response.Limits.Remaining = currents.RemainingReferees;
                                Response.Limits.MaxAllowed = currents.MGMConfigurations.MaxAllowedReferees;
                                //Response.Limits.Add(oLimits);
                            }
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                        else
                        {
                            Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                            Response.Response.IsSuccess = false;
                            Response.Response.ErrorMessage = resultCode.Message;
                            Response.Response.SuccessMessage = null;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public MGMPromoResponse Check(string MSISDN)
        {
            MGMPromoResponse Response = new MGMPromoResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        POPlanServices POclient = new POPlanServices();
                        var currents = POclient.GetRecentMGMReferees(MSISDN, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            if (currents.RefereeDetails != null && currents.RefereeDetails.Count() > 0)
                            {
                                PromotionDetails oPromotionDetails = currents.RefereeDetails.FirstOrDefault().Promotion;
                                if (oPromotionDetails != null && oPromotionDetails.PromotionSubscription != null && oPromotionDetails.PromotionSubscription.PromotionDTO != null)
                                {
                                    Response.Type = oPromotionDetails.PromotionSubscription.PromotionDTO.Type;
                                    Response.Value = Convert.ToInt32(oPromotionDetails.PromotionSubscription.PromotionDTO.Value);
                                    Response.PromotionCategory = "MGM";
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                            Response.Response.IsSuccess = false;
                            Response.Response.ErrorMessage = resultCode.Message;
                            Response.Response.SuccessMessage = null;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {

                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }


        public MGMCodeResponse Code(string MSISDN, string Code)
        {
            MGMCodeResponse Result = new MGMCodeResponse();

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

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }

                SubscribtionData subscribtionDetails = null;
                DateTime UserActivationDateTime;
                int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NobillResult == 0)
                {
                    int accountNumber = Convert.ToInt32(subscribtionDetails.account_number);
                    if (IsITGMAConnection)
                    {
                        using (ITGMAActivationService.ActivationServiceClient Client = new ITGMAActivationService.ActivationServiceClient())
                        {

                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                Client.ClientCredentials.UserName.UserName = _activationUsername;
                                Client.ClientCredentials.UserName.Password = _activationPassword;
                            }

                            try
                            {
                                UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber.ToString()));
                                //-------------------------------------------------- Get The Change Owner Date if it exist -----------------------
                                //ChangeOwnerHistory ChangeOwnerHistoryDetails = db.ChangeOwnerHistory.FirstOrDefault(x => x.MSISDN == MSISDN);
                                //if (ChangeOwnerHistoryDetails != null)
                                //{
                                //    if (ChangeOwnerHistoryDetails.CreationDate != null && UserActivationDateTime <= ChangeOwnerHistoryDetails.CreationDate)
                                //    {
                                //        UserActivationDateTime = ChangeOwnerHistoryDetails.CreationDate ?? DateTime.Now;
                                //    }
                                //}
                                //------------------------------------------------------------------------------------------------------------------------
                            }
                            catch
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Result;
                            }
                        }
                    }
                    else
                    {

                        ActivationService.GetClient Client = new ActivationService.GetClient();
                        try
                        {
                            var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(accountNumber);
                            UserActivationDateTime = ActivationDetails.ActivationDate;
                        }
                        catch
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                            Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                            return Result;
                        }
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Result;
                }

                if ((DateTime.Now.AddDays(-Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays")))) > UserActivationDateTime)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                    return Result;
                }
            }



            #region ---------Generate Deeplink & Notification Parameters----------
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            param.Add(new @params { key = "MSISDN", value = MSISDN });
            param.Add(new @params { key = "Code", value = Code });
            string Url = deepLinkingGeneration.GetDeepLinking("profile", "MGM Code", param);
            HttpClientContext.Add("URl_VerificationCode_DP", Url);
            HttpClientContext.Add("VerficationCode", Code);
            HttpClientContext.Add("MSISDN", MSISDN);
            HttpClientContext.Add("uniqueDeviceId", MSISDN);
            #endregion ---------Generate Deeplink & Notification Parameters----------
            // NotificationEngine notification = new NotificationEngine();
            // notification.CallNotification("MGM/Code", MainNumberReg.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public List<MGMPromotionsResponse> Promotions(string MSISDN, out ResponseResult ListResult)
        {
            List<MGMPromotionsResponse> Result = new List<MGMPromotionsResponse>();

            int regId = 0;
            int productCode = 0;
            List<LP.WSC.DataAccess.PlanType> plantypes = null;
            Booked_Numbers number = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    ListResult = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                 number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }

                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registration != null && registration.ProductCode != null)
                    productCode = Convert.ToInt32(registration.ProductCode);
                else
                    productCode = DefaultProduct;

                plantypes = db.PlanType.ToList();
            }

            ResultCode resultCode;

            List<Service> Services = null;
            List<PredefinedPlan> PredefinedServices = null;



            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                List<string> countryList = new List<string>();
                PromotionService.PromotionDetails[] promotionEligibilityDetails = client.GetPromotionEligibilityDetails(productCode, PromoID);





                foreach (var item in promotionEligibilityDetails)
                {
                    MGMPromotionsResponse obj = new MGMPromotionsResponse();
                    List<int> ListIDs = new List<int>();
                    obj.Type = item.PromotionBenefit.PromotionDTO.Type;
                    obj.Value = item.PromotionBenefit.PromotionDTO.Value;
                    obj.EligibleServices = new List<availablePacks>();

                    PromotionService.Attribute attribute = item.PromotionAttributes.FirstOrDefault(x => x.Key == "EligiblePlansIds");
                    ListIDs = attribute.Value.Split(',').Select(int.Parse).ToList();

                    PromotionService.Attribute PredefinedPlansattribute = item.PromotionAttributes.FirstOrDefault(x => x.Key == "EligiblePredefinedPlans");
                    List<string> strList = PredefinedPlansattribute.Value.Split(',').ToList();


                    using (POPlanServices POclient = new POPlanServices())
                    {
                        PredefinedServices = POclient.GetPredefinedPlans(new ServiceRequest { ProductCode = POclient.GetProductCode(regId), PackageTypeID = 7 }, out resultCode);
                        Services = POclient.GetServices(new ServiceRequest { ServiceIds = ListIDs, ProductCode = POclient.GetProductCode(regId) }, out resultCode);

                        ResultCode ResultCode;
                        var CountriesWithOperators = POclient.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, int.Parse(number.ProductCode), out ResultCode);
                        foreach (var availableService in Services)
                        {
                            availablePacks pack = new availablePacks();
                            pack.Services = new List<DataContract.MGM.Services>();
                            LP.WSC.Micro.DataContract.MGM.Services services = new LP.WSC.Micro.DataContract.MGM.Services();
                            services.ID = availableService.Id;

                            services.Name = availableService.Name;

                            services.Price = availableService.Cost;
                            services.Type = availableService.ServiceType.ToString().Replace('_', '-');

                            services.PriceVATExc = availableService.CostVATExc;
                            services.VATPercentage = availableService.VATPercentage;
                            services.ValidityInDays = availableService.DurationInDays;
                            services.Value = availableService.InitialValue;
                            services.Unit = UnitMaping(availableService.Unit);


                            services.CountryCode = availableService.CountryCode;

                            services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), availableService.ChargingType);
                            services.TimeSegment = availableService.TimeSegment.ToString();
                            if (availableService.ZoneIds != null)
                            {
                                countryList = new List<string>();
                                services.Countries = new List<string>();

                                List<string> ISO3 = null;

                                foreach (int ZoneId in availableService.ZoneIds)
                                {

                                    var Countries = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId));
                                    ISO3 = Countries.Select(x => x.CountryCodeISO3).ToList();
                                    services.Countries.AddRange(ISO3);
                                    countryList.AddRange(ISO3);





                                }


                            }
                            pack.PriceDetails = availableService.PriceDetails == null ? null : availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            pack.Services.Add(services);
                            pack.ID = availableService.Id.ToString();
                            pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                            pack.Price = availableService.CostVATExc;
                            pack.ValidityInDays = availableService.DurationInDays;
                            pack.Countries = countryList;

                            pack.ChargingType = availableService.ChargingType.ToString();
                            pack.packCode = "Single" + "_" + availableService.Id;

                            obj.EligibleServices.Add(pack);


                        }

                        if (strList != null)
                        {
                            PredefinedServices = PredefinedServices.Where(x => strList.Contains(x.Code)).ToList();
                            foreach (var Predefinedplan in PredefinedServices)
                            {

                                availablePacks pack = new availablePacks();
                                pack.Services = new List<DataContract.MGM.Services>();
                                foreach (var Service in Predefinedplan.ServiceList)
                                {
                                    List<string> PacksCountries = new List<string>();
                                    Services services = new Services();

                                    services.ID = Service.Id;
                                    services.Name = Service.Name;
                                    services.Price = Service.Cost;
                                    services.Type = Service.ServiceType.ToString().Replace('_', '-');
                                    services.PriceVATExc = Service.CostVATExc;
                                    services.VATPercentage = Service.VATPercentage;
                                    services.ValidityInDays = Service.DurationInDays;
                                    services.Value = Service.InitialValue;
                                    services.Unit = UnitMaping(Service.Unit);
                                    services.CountryCode = Service.CountryCode;

                                    if (Service.ZoneIds != null && Service.ZoneIds.Count > 0)
                                    {
                                        services.Countries = new List<string>();
                                        foreach (int Zones in Service.ZoneIds)
                                        {

                                            string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                            services.Countries.Add(_CountryCodeISO3);
                                        }
                                        //services.Countries = CountriesWithOperators.Where(x => Service.ZoneIds==x.ZoneIds).Select(x => x.CountryCodeISO3).ToList();


                                        foreach (string Countrie in services.Countries)
                                        {
                                            PacksCountries.Add(Countrie);
                                        }


                                    }


                                    services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                                    services.TimeSegment = Service.TimeSegment.ToString();
                                    pack.Services.Add(services);


                                }

                                if (Predefinedplan.PlanPrice?.PriceDetails == null)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = Predefinedplan.PlanPrice.NetCost } };
                                }
                                else
                                {
                                    pack.PriceDetails = Predefinedplan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                }
                                pack.ID = Predefinedplan.Id.ToString();
                                pack.PackageType = Predefinedplan.PackageType;
                                pack.Price = Predefinedplan.PlanPrice.NetCost;
                                pack.ValidityInDays = Predefinedplan.ServiceList.Select(x => x.DurationInDays).FirstOrDefault(); ;
                                pack.Countries = countryList;
                                pack.ChargingType = Predefinedplan.ServiceList.Select(x => x.ChargingType).FirstOrDefault().ToString();
                                pack.packCode = "Mix" + "_" + Predefinedplan.PredefinedPlanNameEn;

                                obj.EligibleServices.Add(pack);


                            }
                        }



                    }
                    Result.Add(obj);
                }
            }

            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }

        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
    }
}
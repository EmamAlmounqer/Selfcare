using LP.WSC.Core.General;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Service = LP.WSC.Core.POPlanServices.Service;
using SubscribeRequest = LP.WSC.Core.POPlanServices.SubscribeRequest;


namespace LP.WSC.Micro.GetPlans.API
{
    public class GetPlansOperation : OperationBase
    {
        private static readonly string systemName = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("System.Name")) ? "SelfCare" : ConfigurationManager.AppSettings.Get("System.Name");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public LocalAndRoamingAndInternationalResponse GetCurrentPlans(string MSISDN, bool IncludeExpiredPromo, bool isIncludePromotion)
        {
            LocalAndRoamingAndInternationalResponse Response = new LocalAndRoamingAndInternationalResponse();
            string Email = string.Empty;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }
            using (WSCEntities db = new WSCEntities())
            {
                var userNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && p.BookingStatus == 1);
                if (userNumber == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Response;
                }
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.GetCurrentPlans(MSISDN, regId, IncludeExpiredPromo, isIncludePromotion, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            if (responseCode == "001")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
        public AvailablePlansResponse GetAvailablePlans(PlansRequest request)
        {
            AvailablePlansResponse Response = new AvailablePlansResponse();            
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.GetEnabledServices(request, regId, systemName, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            else if (responseCode == "100")
                Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoPlansForThisZonesIds].Result;
            return Response;
        }        

        public PackagePriceResponse GetPackagePrice(string subscriptionTypeIDs, string MSISDN)
        {
            PackagePriceResponse Response = new PackagePriceResponse();
            string Email = null;
            GetPlans getPlansObj = new GetPlans();
            int regId = -1;
            int responseCode = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            Response = getPlansObj.GetPackagePrice(subscriptionTypeIDs, regId, out responseCode);
            if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidSubscriptionTypeIDsFormat].Result;
            }
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }
        }
        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes)
        {
            AvailablePlansWithBundlesResponse Response = new AvailablePlansWithBundlesResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.GetAvailablePlansWithBundles(MSISDN, serviceTypes, Email, regId, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
        public NextPlansRenewal GetNextPlanRewenal(string MSISDN)
        {
            NextPlansRenewal Response = new NextPlansRenewal();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.GetNextPlanRenewal(MSISDN, regId, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            else if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "001")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
        public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN)
        {

            IsEligibleForDoublingDataOffer Response = new IsEligibleForDoublingDataOffer();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.IsEligibleForDoublingDataOffer(MSISDN, regId, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            else if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "001")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan, string MSISDN, bool isIncludePromotion, bool IsEligibleForMviva)
        {
            AvailablePlansByProductCodeResponse Response = new AvailablePlansByProductCodeResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else if (ClientContext.Instance != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response.AvailablePlansWithPackagesPricing = getPlansObj.GetAvailablePlansByProductCodeAsync(productCodes, includeVanityPlan, regId, serviceTypes, MSISDN, isIncludePromotion, IsEligibleForMviva, out responseCode);
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;

        }

        public RecommendedPlansResponse GetRecommendedPlans(string MSISDN)
        {
            GetPlans getPlansObj = new GetPlans();
            RecommendedPlansResponse recommendedPlansResponse = new RecommendedPlansResponse();
            ResponseCode responseCode;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                recommendedPlansResponse.RecommendedPlans = getPlansObj.GetRecommendedPlans(MSISDN, regId, out responseCode);
                recommendedPlansResponse.Response = (new ValidationMsg())[responseCode].Result;
            }
            else
            {
                recommendedPlansResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return recommendedPlansResponse;
            }
            return recommendedPlansResponse;
        }

        public RetryRenewal _RenewCurrent(string MSISDN)
        {
            RetryRenewal Response = new RetryRenewal();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.RetryRenewal(MSISDN);
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

        public StopSubscriptionRenewalResponse StopSubscriptionRenewal(string MSISDN, int SubscriptionId)
        {
            StopSubscriptionRenewalResponse Response = new StopSubscriptionRenewalResponse();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.ManageSubscription(new ManageSubscriptionRequest() { MSISDN = MSISDN, SubscriptionAction = eSubscriptionAction.Pause, SubscriptionID = SubscriptionId }, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-StopSubscriptionRenewal", "MSISDN=" + MSISDN + ",serviceTypes=" + SubscriptionId + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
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

        public GetContentSubscriptionStatusResponse GetContentSubscriptionStatus(string MSISDN, string ServiceType)
        {
            LP.WSC.Core.POPlanServices.eServiceType eserviceType = new Core.POPlanServices.eServiceType();
            GetContentSubscriptionStatusResponse Response = new GetContentSubscriptionStatusResponse();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }
            int intServiceType = Convert.ToInt16(ServiceType);

            eserviceType = (LP.WSC.Core.POPlanServices.eServiceType)intServiceType;
            List<int> serviceType = new List<int>();
            serviceType.Add(intServiceType);

            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(MSISDN, eserviceType, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        Response.Status = contentSubscriptionStatus.Status.ToString();
                        Response.ExpiryDate = contentSubscriptionStatus.ExpiryDate.ToWSCFormat();
                        Response.CanSubscribeToServiceViaVM = contentSubscriptionStatus.CanSubscribeToServiceViaVM;
                        Response.IsAvaiableAsPackPromotion = contentSubscriptionStatus.IsAvaiableAsPackPromotion;

                        //Response.PromoExtendValidity = contentSubscriptionStatus.ExtensionPeriodInDays;
                        //Response.PromoOriginalValidity = contentSubscriptionStatus.OriginalPeriodInDays;


                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod && contentSubscriptionStatus.IsAvaiableAsPackPromotion)
                            {
                                var availablePlans = client.GetServices(new ServiceRequest { ServiceTypes = serviceType, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable }, MSISDN = MSISDN }, out resultCode);
                                if (availablePlans.Count > 0)
                                    Response.DaysOfTrailLeft = availablePlans.FirstOrDefault(x => x.IsTrialService)?.DurationInDays ?? 0;
                                else Response.DaysOfTrailLeft = 30;

                            }

                            else Response.DaysOfTrailLeft = -1;

                        }
                        else
                        {
                            DateTime DateOfExpiryDate = (DateTime)contentSubscriptionStatus.ExpiryDate;
                            DateTime DateOfSubscriptionDate = (DateTime)contentSubscriptionStatus.SubscriptionDate;
                            if (contentSubscriptionStatus.Service != null && contentSubscriptionStatus.Service.DurationInDays != 0)
                                Response.DaysOfTrailLeft = contentSubscriptionStatus.Service.DurationInDays;
                            else
                                Response.DaysOfTrailLeft = Convert.ToInt32((DateOfExpiryDate.Date - DateOfSubscriptionDate.Date).TotalDays + 1);
                        }


                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetContentSubscriptionStatus", "MSISDN=" + MSISDN + ",serviceTypes=" + ServiceType + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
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

        public CurrentPacksResponse CurrentPacks(string MSISDN, bool isIncludePromotion)
        {
            CurrentPacksResponse Results = new CurrentPacksResponse();
            string Email = string.Empty;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

                return Results;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            //------------------------------validate the number-------------------------
            WSCEntities db = new WSCEntities();
            Booked_Numbers numberDetail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
            if (numberDetail == null)
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                return Results;
            }

            //------------------------------validate the number-------------------------

            //------------------------------------------------------------------------
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Results = getPlansObj.GetCurrentPacks(MSISDN, regId, isIncludePromotion, out responseCode);
            if (Results != null && responseCode == "000")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == "-1")
                Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            if (responseCode == "-2")
                Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            if (responseCode == "001")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Results;

            return Results;
        }

        public SwitchContentServiceResponse SwitchContentService(int fromServiseId, int ToServiseId, string PromotionCode, string MSISDN)
        {
            SwitchContentServiceResponse oSwitchContentServiceResponse = new SwitchContentServiceResponse();
            Core.POPlanServices.ResultCode resultCode;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string pluginCode = null;
            if (regId != 0)
            {
                if ((fromServiseId == ToServiseId) && (fromServiseId != 0 && ToServiseId != 0))
                {
                    oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceType].Result;
                    return oSwitchContentServiceResponse;
                }
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    int PromotionId = 0;
                    string PluginCode = null;
                    if (PromotionCode != null)
                    {
                        string[] strList = PromotionCode.Split('_');

                        List<string> PromoDetailsList = new List<string>();

                        for (int i = 0; i < strList.Length; i++)
                        {
                            PromoDetailsList.Add(strList[i].Trim());
                        }

                        PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                        if (PromoDetailsList.Count > 1)
                            PluginCode = PromoDetailsList[1];
                    }

                    //Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    //if (number == null)
                    //{
                    //    oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    //    return oSwitchContentServiceResponse;
                    //}
                    POPlanServices client = new POPlanServices();
                    //var contentSubscriptionStatus = ;

                    if (client.SwitchContentService(MSISDN, fromServiseId, ToServiseId, PromotionId, PluginCode, out resultCode))
                    {
                        oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        if (resultCode.ErrorCode == "172")
                        {
                            oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.CustomerIsNotSubscribedToTheService].Result;
                        }
                        else if (resultCode.ErrorCode == "173")
                        {
                            oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.MaxAllowedSwitchContentReached].Result;
                        }
                        else if (resultCode.ErrorCode == "174")
                        {
                            oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveContentService].Result;
                        }
                        else if (resultCode.ErrorCode == "176")
                        {
                            oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.NotAllowedSwitchContentReachePromoLeftd].Result;
                        }

                        else
                            oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                }
            }
            else
            {
                oSwitchContentServiceResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oSwitchContentServiceResponse;
            }
            return oSwitchContentServiceResponse;
        }
        public AvaliableContentServicesResponse AvaliableContentServicesToSwitch(string MSISDN, string selectedSubscriptionTypeIDs)
        {
            AvaliableContentServicesResponse oAvaliableContentServicesResponse = new AvaliableContentServicesResponse();
            Core.POPlanServices.ResultCode resultCode;
            int PromotionId = 0;
            string PluginCode = null;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        if (number == null)
                        {
                            oAvaliableContentServicesResponse.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                            return oAvaliableContentServicesResponse;
                        }
                    }


                    List<int> serviceIds = new List<int>();
                    if (!string.IsNullOrWhiteSpace(selectedSubscriptionTypeIDs))
                    {
                        serviceIds = selectedSubscriptionTypeIDs.ToIntegerList();
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(MSISDN))
                        {
                            oAvaliableContentServicesResponse.Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result;
                            return oAvaliableContentServicesResponse;
                        }
                    }


                    POPlanServices client = new POPlanServices();

                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        List<LP.WSC.Core.POPlanServices.EligibileContentServices> EligibileContentServices = client.GetEligibileContentServicesForSwitch(MSISDN, serviceIds, out resultCode);
                        if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                        {
                            oAvaliableContentServicesResponse.Services = new List<ContentServicesToSwitch>();
                            if (EligibileContentServices != null && EligibileContentServices.Count > 0)
                            {
                                foreach (EligibileContentServices item in EligibileContentServices)
                                {
                                    oAvaliableContentServicesResponse.Services.Add(new ContentServicesToSwitch()
                                    {
                                        AlreadyStarted = item.IsSelected,
                                        IsSelected = item.IsSelected,//item.Services.,
                                        AlreadyUsed = false,
                                        Duration = Convert.ToDecimal(item.PromotionBenefit.FreePlan.Duration),
                                        GroupName = item.PromotionBenefit.Name,
                                        Unit = item.PromotionBenefit.FreePlan.Unit.ToString(),
                                        Type = item.PromotionBenefit.FreePlan.Type.ToString(),
                                        ID = item.PromotionBenefit.FreePlan.ID,
                                        Value = 0,
                                        ChargingType = "Promotion",//item.PromotionBenefit.FreePlan.ChargingType.ToString(),
                                        Status = item.IsSelected ? "Active" : "NotActive",
                                        PromotionCode = item.PromotionBenefit.PromotionId.ToString() + '_' + item.PromotionBenefit.PluginCode,
                                    });
                                }
                            }
                            oAvaliableContentServicesResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }
                    }
                    else
                    {
                        oAvaliableContentServicesResponse.Services = new List<ContentServicesToSwitch>();
                        PlanPrice _OgetPackagePrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = serviceIds, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, true, out resultCode);
                        if (_OgetPackagePrice.Promotions.Count > 0)
                        {
                            List<int> serviceId = new List<int>();
                            serviceId = _OgetPackagePrice.Promotions.Where(x => x.FreePlan?.IsOptional == true).Select(x => x.FreeServiceId).ToList();

                            List<Service> _OGetServices = client.GetServices(new ServiceRequest { ServiceIds = serviceId, ProductCode = client.GetProductCode(regId) }, out resultCode);
                            if (resultCode != null && resultCode.ErrorCode == "000")
                            {
                                if (_OGetServices.Count() > 0)
                                {
                                    List<Service> ContantService = _OGetServices.Where(x => x.ServiceCategory == eServiceCategory.Content).ToList();
                                    if (ContantService.Count() > 0)
                                    {
                                        foreach (Service item in _OGetServices)
                                        {
                                            var _PromotionCode = _OgetPackagePrice.Promotions.FirstOrDefault(x => x.FreeServiceId == item.Id);
                                            oAvaliableContentServicesResponse.Services.Add(new ContentServicesToSwitch()
                                            {
                                                AlreadyStarted = false,
                                                IsSelected = false,//item.Services.,
                                                AlreadyUsed = false,
                                                Duration = Convert.ToDecimal(item.DurationInDays),
                                                GroupName = item.Name,
                                                Unit = item.Unit.ToString(),
                                                Type = item.ServiceType.ToString(),
                                                ID = item.Id,
                                                Value = 0,
                                                ChargingType = "Promotion",//item.PromotionBenefit.FreePlan.ChargingType.ToString(),
                                                Status = "NotActive",
                                                PromotionCode = _PromotionCode.PromotionId.ToString() + "_" + _PromotionCode.PluginCode
                                            });

                                        }
                                    }


                                }


                                UserSelectedPlan userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                                if (userplan != null && !string.IsNullOrEmpty(userplan.PromotionIDs))
                                {
                                    List<string> promolist = userplan.PromotionIDs.ToStringList();

                                    foreach (string promo in promolist)
                                    {
                                        if (promo != null)
                                        {
                                            string[] strList = promo.Split('_');

                                            List<string> PromoDetailsList = new List<string>();

                                            for (int i = 0; i < strList.Length; i++)
                                            {
                                                PromoDetailsList.Add(strList[i].Trim());
                                            }

                                            PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                            if (PromoDetailsList.Count > 1)
                                                PluginCode = PromoDetailsList[1];

                                            var selectedService = _OGetServices.FirstOrDefault(x => x.Name == PluginCode);
                                            if (selectedService != null)
                                            {
                                                oAvaliableContentServicesResponse.Services.FirstOrDefault(x => x.ID == selectedService.Id).IsSelected = true;
                                            }



                                        }
                                    }


                                }

                            }
                        }
                        oAvaliableContentServicesResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }

                }

            }
            else
            {
                oAvaliableContentServicesResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return oAvaliableContentServicesResponse;
            }
            return oAvaliableContentServicesResponse;
        }
        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds, bool includingMVIVA)
        {
            PackDetailsResponse Results = new PackDetailsResponse();

            int regId = 0;
            Booked_Numbers number = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Results;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                               && x.BookedNumber == MSISDN
                                                                               && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Results;
                }
            }


            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Results = getPlansObj.GetPackDetails(MSISDN, SeviceIds, regId, number.ProductCode, includingMVIVA, out responseCode);
            if (Results != null && responseCode == "000")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == "-1")
                Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            if (responseCode == "-2")
                Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            if (responseCode == "001")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Results;
        }
        public EvaluateContentServicesResponse EvaluateContentServices(string Code, string MSISDN, string ServicesIDs)
        {
            EvaluateContentServicesResponse Results = new EvaluateContentServicesResponse();

            int regId = 0;
            Booked_Numbers number = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Results;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                               && x.BookedNumber == MSISDN
                                                                               && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Results;
                }
            }
            PromotionRequest promoRequest = new PromotionRequest();
            string[] strList = Code.Split('_');

            List<string> PromoDetailsList = new List<string>();
            for (int i = 0; i < strList.Length; i++)
            {
                PromoDetailsList.Add(strList[i].Trim());
            }

            promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
            if (PromoDetailsList.Count > 1)
                promoRequest.PluginCode = PromoDetailsList[1];

           LP.WSC.Micro.GetPlans.API.V6.PromotionService.PromotionServiceClient promotionServices = new LP.WSC.Micro.GetPlans.API.V6.PromotionService.PromotionServiceClient();
            List<int> servicesIds = new List<int>();
            if (ServicesIDs.Contains(','))
            {
                servicesIds = ServicesIDs.Split(',').ToList().Select(x => int.Parse(x)).ToList();
            }
            else
            {
                servicesIds.Add(int.Parse(ServicesIDs));
            }
            var promotionBenefit = promotionServices.EvaluatePromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promoRequest.PromotionId), promoRequest.PluginCode, MSISDN, servicesIds.ToArray(), null);
            if (promotionBenefit != null)
            {
                Results.IsEligible = promotionBenefit.IsAllowed;
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result; 
            }
          
            return Results;
        }

        public EvaluateContentServicesResponse IsEligibleForLineValidity(string MSISDN)
        {

            EvaluateContentServicesResponse Response = new EvaluateContentServicesResponse();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response = getPlansObj.IsEligibleForLineValidity(MSISDN, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            return Response;
        }       
    }
}
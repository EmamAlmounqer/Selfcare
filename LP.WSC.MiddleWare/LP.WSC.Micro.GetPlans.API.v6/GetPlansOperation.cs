using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.GetPlans.API
{
    public class GetPlansOperation : OperationBase
    {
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
        public AvailablePlansResponse GetAvailablePlans(string MSISDN, string serviceTypes, bool includeVanityPlan/*, string zonesIds*/)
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
            Response = getPlansObj.GetEnabledServices(MSISDN, serviceTypes, regId, includeVanityPlan/*, zonesIds*/, out responseCode);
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


        public AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan, string MSISDN, bool isIncludePromotion)
        {
            AvailablePlansByProductCodeResponse Response = new AvailablePlansByProductCodeResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else if(ClientContext.Instance != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response.AvailablePlansWithPackagesPricing = getPlansObj.GetAvailablePlansByProductCodeAsync(productCodes, includeVanityPlan, regId, serviceTypes, MSISDN, isIncludePromotion, out responseCode);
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


                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                            {
                                var availablePlans = client.GetServices(new ServiceRequest { ServiceTypes = serviceType, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable }, MSISDN = MSISDN }, out resultCode);
                                if (availablePlans.Count > 0)
                                    Response.DaysOfTrailLeft = availablePlans.FirstOrDefault(x => x.IsTrialService).DurationInDays;
                                else Response.DaysOfTrailLeft = 30;

                            }

                            else Response.DaysOfTrailLeft = -1;

                        }
                        else
                        {
                            DateTime DateOfExpiryDate = (DateTime)contentSubscriptionStatus.ExpiryDate;
                            DateTime DateOfSubscriptionDate = (DateTime)contentSubscriptionStatus.SubscriptionDate;
                            if (contentSubscriptionStatus.Service!=null && contentSubscriptionStatus.Service.DurationInDays != 0)
                                Response.DaysOfTrailLeft = contentSubscriptionStatus.Service.DurationInDays;
                            else
                                Response.DaysOfTrailLeft = Convert.ToInt32((DateOfExpiryDate.Date - DateOfSubscriptionDate.Date).TotalDays + 1 );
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

        //public CurrentPacksResponse CurrentPacks(string MSISDN, bool isIncludePromotion)
        //{
        //    CurrentPacksResponse Results = new CurrentPacksResponse();
        //    string Email = string.Empty;
        //    int regId = -1;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        Email = ClientContext.Instance["Email"];
        //        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    }
        //    else
        //    {
        //        Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

        //        return Results;
        //    }
        //    if (!string.IsNullOrEmpty(MSISDN))
        //        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //    else
        //    {
        //        if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
        //        {
        //            MSISDN = ClientContext.Instance["BookedNumber"].Trim();
        //        }
        //    }

        //    GetPlans getPlansObj = new GetPlans();
        //    string responseCode = "-1";
        //    Results = getPlansObj.GetCurrentPacks(MSISDN, regId, isIncludePromotion, out responseCode);
        //    if (Results != null && responseCode == "000")
        //        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    if (responseCode == "-1")
        //        Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
        //    if (responseCode == "-2")
        //        Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //    if (responseCode == "001")
        //        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    else if (responseCode == "-999")
        //        Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    return Results;

        //    return Results;
        //}

        //public availablePacksResponse AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort)
        //{
        //    availablePacksResponse Response = new availablePacksResponse();
        //    string Email = null;
        //    int regId = -1;
        //    if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
        //    {
        //        Email = ClientContext.Instance["Email"];
        //        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    }
        //    GetPlans getPlansObj = new GetPlans();
        //    string responseCode = "-1";
        //    Response.Packs = getPlansObj.AvailablePacks(MSISDN, producCodes, ServiceTypes, packType, filter, sort,regId, out responseCode);
        //    if (responseCode == "-1")
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
        //    }
        //    if (Response != null && responseCode == "000")
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    else if (responseCode == "-999")
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    return Response;
        //}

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
            if(numberDetail==null)
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                return Results;
            }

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

        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds)
        {
            PackDetailsResponse Results = new PackDetailsResponse();

            int regId = 0;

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

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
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
            Results = getPlansObj.GetPackDetails(MSISDN, SeviceIds, regId, out responseCode);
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

    }
}
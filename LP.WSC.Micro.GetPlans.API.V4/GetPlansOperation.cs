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
using System.Configuration;

namespace LP.WSC.Micro.GetPlans.API
{
    public class GetPlansOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public CurrentPlansResponseV2 GetCurrentPlans(string MSISDN)
        {
            CurrentPlansResponseV2 Response = new CurrentPlansResponseV2();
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
            Response = getPlansObj.GetCurrentPlans(MSISDN, regId, out responseCode);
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


        public AvailablePlansByProductCodeResponse GetAvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan)
        {
            AvailablePlansByProductCodeResponse Response = new AvailablePlansByProductCodeResponse();
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Response.AvailablePlansWithPackagesPricing = getPlansObj.GetAvailablePlansByProductCodeAsync(productCodes, includeVanityPlan, regId, serviceTypes, out responseCode);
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


        public RetryRenewal UpdateNA()
        {
            RetryRenewal Response = new RetryRenewal();
            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumbers = db.Booked_Numbers.Where(x => x.ReservationStatus == 3 && x.BookingStatus == 1).ToList().Take(10);
                UserIdentity userIdentity = null;
                foreach (var book in bookedNumbers)
                {
                    userIdentity = new UserIdentity();
                    userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == book.RegId);
                    if (userIdentity != null)
                    {
                        Random random = new Random();
                        TimeSpan start = TimeSpan.FromHours(10);
                        TimeSpan end = TimeSpan.FromHours(21);
                        int maxMinutes = (int)((end - start).TotalMinutes);
                        int minutes = random.Next(maxMinutes);
                        TimeSpan oTimeSpan = start.Add(TimeSpan.FromMinutes(minutes));

                        string subscriptionType = String.Empty;
                        string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(book.BookedNumber, out subscriptionType);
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
                        foreach (string Days in SendInDayes)
                        {
                            System.Threading.Thread.Sleep(100);
                            int NoOfDays = Convert.ToInt16(Days);
                            string date = Convert.ToDateTime(userIdentity.ExpiryDate).AddDays(-NoOfDays).Add(oTimeSpan).ToWSCFormat(true);
                            date = date.Remove(date.Length - 1);
                            List<EventParam> parameterList = new List<EventParam>
                                            {
                                                new EventParam() { Name = "scheduledDate", Value =date },
                                                new EventParam() { Name = "ExpiryDate", Value =Convert.ToDateTime(userIdentity.ExpiryDate).ToString("dd-MM-yyyy") },
                                                new EventParam() { Name = "IDNumber", Value =userIdentity.IDNumber},
                                                new EventParam() { Name = "MSISDN", Value = book.BookedNumber}
                                            };
                            notification.CallNotification("Identity/Update", book.BookedNumber, new PostEventData() { EventParam = parameterList }, Days, subscriptionType).GetAwaiter().GetResult();
                        }
                    }
                }

            }

            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

    }
}
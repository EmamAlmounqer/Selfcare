using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.DataSharing;
using LP.WSC.Micro.Notification;

namespace Lp.WSC.Micro.DataSharing.Api
{
    public class DataShareOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public PlanShareSummaryResponse Summary(string MSISDN, string Type)
        {
            ResultCode resultCode;
            PlanShareSummaryResponse results = new PlanShareSummaryResponse();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return results;

            }
            //----------------------------------------Collect customer Numbers ----------------------------------------------------------------------------------
            List<string> numbers = new List<string>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            using (WSCEntities db = new WSCEntities())
            {

                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                List<Access> access = db.Access.Where(z => z.RegID == registration.ID).ToList();
                List<int> accessId = access.Select(x => x.BookedNumberID).ToList();
                if (access != null)
                {
                    var numbersWitheAcces1 = db.Booked_Numbers./*Include("Registration").*/Include("VanityLevels").Where(y => (accessId.Contains(y.ID) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1));
                    if (numbersWitheAcces1 != null)
                    {
                        numbersWitheAcces.AddRange(numbersWitheAcces1);
                    }
                }

                List<Booked_Numbers> primaryNumber = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == registration.ID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1).ToList<Booked_Numbers>();
                if (primaryNumber == null)
                {
                    results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return results;
                }
                numbersWitheAcces.AddRange(primaryNumber);
                //---------------------Remove Main number from the list ----------------------------------/
                Booked_Numbers mainNumber = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == MSISDN);
                if (mainNumber != null)
                {
                    numbersWitheAcces.Remove(mainNumber);
                }
                else
                {
                    results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return results;
                }

                //---------------------Geting data from Po System ----------------------------------------------------------
                List<string> ListOfCustomerNumbers = numbersWitheAcces.Select(x => x.BookedNumber).ToList();
                List<LP.WSC.Core.POPlanServices.PlanSharingSummaryDetailsWithEligibility> POSummary = new List<PlanSharingSummaryDetailsWithEligibility>();
                POPlanServices client = new POPlanServices();
                POSummary = client.GetPlanSharingSummaryWithEligiblity(MSISDN, ListOfCustomerNumbers, (eServiceType)Enum.Parse(typeof(eServiceType), Type), out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    results.MaxAllowedLimit = 0;
                    results.MaxAllowedConsumers = 0;
                    results.Unit = "Byit";
                    results.Used = 22222222;

                    results.InactiveSharings = new List<InactiveSharingsObj>();
                    results.ActiveSharings = new List<ActiveSharingObj>();
                    List<PlanSharingEligibilityDetails> PoPlanSharingEligibilityDetails = POSummary.Select(x => x.PlanSharingEligibilityDetails).ToList();

                    foreach (var plan in POSummary)
                    {


                        if (plan.PlanSharingEligibilityDetails != null)
                        {
                            //foreach (var InActiveCustomer in PoPlanSharingEligibilityDetails)
                            //{
                            string relation = "Family";
                            InactiveSharingsObj inActive = new InactiveSharingsObj();
                            Booked_Numbers NumberDetails = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == plan.PlanSharingEligibilityDetails.MSISDN);
                            Access AccessDetails = access.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID);
                            if (AccessDetails == null)
                            {
                                relation = "Family";
                            }
                            else
                            {
                                if (AccessDetails.AccessTypeID == 1)
                                {
                                    relation = "Family";
                                }
                                else
                                {
                                    relation = "Friends";
                                }
                            }
                            inActive.MSISDN = NumberDetails.BookedNumber;
                            inActive.Relation = relation;
                            inActive.Type = eServiceType.DATA.ToString();
                            inActive.AvatarName = NumberDetails.Avatar;
                            inActive.Name = NumberDetails.TagName;
                            inActive.Eligilbity = new EligilbityObj();
                            inActive.Eligilbity.IsEligible = plan.PlanSharingEligibilityDetails.IsEligible;
                            inActive.Eligilbity.IneligibilityReasons = new List<IneligibilityReasonsObj>();
                            if (plan.PlanSharingEligibilityDetails.InEligibilityReasons.Count > 0)
                            {
                                foreach (string InEligibilityReason in plan.PlanSharingEligibilityDetails.InEligibilityReasons)
                                {
                                    IneligibilityReasonsObj Ineligibility = new IneligibilityReasonsObj();
                                    Ineligibility.Key = InEligibilityReason;
                                    if (InEligibilityReason == "NoActivePlan")
                                    {
                                        Ineligibility.Action = "ManagePlan";
                                    }
                                    else if (InEligibilityReason == "AlreadyWithSharedData")
                                    {
                                        Ineligibility.Action = "Notificaiton";
                                    }
                                    else
                                    {
                                        Ineligibility.Action = "";
                                    }
                                    inActive.Eligilbity.IneligibilityReasons.Add(Ineligibility);
                                }
                            }
                            else
                            {
                                inActive.Eligilbity.IneligibilityReasons = null;
                            }

                            inActive.Eligilbity.Warnings = new List<WarningsObj>();
                            if (plan.PlanSharingEligibilityDetails.Warning.Count > 0)
                            {
                                foreach (var Warning in plan.PlanSharingEligibilityDetails.Warning)
                                {
                                    WarningsObj warning = new WarningsObj()
                                    {
                                        Key = Warning,
                                        Action = ""
                                };
                                inActive.Eligilbity.Warnings.Add(warning);
                            }

                            //inActive.Eligilbity.Warnings.Key = InActiveCustomer.Warning.FirstOrDefault();
                            //inActive.Eligilbity.Warnings.Action = "";
                        }
                        else
                        {
                            inActive.Eligilbity.Warnings = null;
                        }

                        results.InactiveSharings.Add(inActive);
                        //}
                    }
                        else
                        {
                        results.InactiveSharings = null;
                    }

                    if (plan.PlanSharingDetails != null)
                    {

                        string relation = "Family";
                        ActiveSharingObj Active = new ActiveSharingObj();
                        Booked_Numbers NumberDetails = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == plan.PlanSharingDetails.Consumer);
                        Access AccessDetails = access.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID);
                        if (AccessDetails == null)
                        {
                            relation = "Family";
                        }
                        else
                        {
                            if (AccessDetails.AccessTypeID == 1)
                            {
                                relation = "Family";
                            }
                            else
                            {
                                relation = "Friends";
                            }
                        }

                        Active.AvatarName = NumberDetails.Avatar;
                        Active.MSISDN = NumberDetails.BookedNumber;
                        Active.Name = NumberDetails.TagName;
                        Active.Relation = relation;
                        Active.Limit = plan.PlanSharingDetails.Limit;
                        Active.Used = plan.PlanSharingDetails.Used;
                        Active.Type = eServiceType.DATA.ToString();
                        //------------
                        Active.PlanShareId = 0;
                        //------------
                        Active.Requests = new List<string>();
                        CustomersAllowanceRequests AllowanceRequestDetails = db.CustomersAllowanceRequests.FirstOrDefault(x => x.Regid == regId && x.BookedNumberId == NumberDetails.ID && x.IsValied == true);

                        if (AllowanceRequestDetails != null)
                        {
                            Active.Requests.Add("AskingForMorData");
                        }
                        else
                        {
                            Active.Requests = null;
                        }

                        results.ActiveSharings.Add(Active);

                    }
                    else
                    {
                        results.ActiveSharings = null;
                    }

                }
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return results;

            }

                else
                {
                results.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                results.Response.IsSuccess = false;
                results.Response.ErrorMessage = resultCode.Message;
                results.Response.SuccessMessage = null;
                return results;
            }


        }
    }


    public RequestMoreDataResponse RequestMoreData(string MSISDN, string CustomerMSISDN)
    {
        RequestMoreDataResponse Response = new RequestMoreDataResponse();
        ResultCode resultCode;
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
            var SharerbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.RegId == regId);
            if (SharerbookedNumber != null)
            {
                var ReciverbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == CustomerMSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (ReciverbookedNumber != null)
                {
                    var AllowanceRequestDetails = db.CustomersAllowanceRequests.FirstOrDefault(x => x.Regid == SharerbookedNumber.RegId && x.BookedNumberId == ReciverbookedNumber.ID);
                    if (AllowanceRequestDetails != null)
                    {
                        if (AllowanceRequestDetails.IsValied == true)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.youhavependingRequest].Result;
                            return Response;
                        }
                        else
                        {
                            CustomersAllowanceRequests AllowanceRequest = new CustomersAllowanceRequests()
                            {
                                BookedNumberId = ReciverbookedNumber.ID,
                                Regid = SharerbookedNumber.RegId,
                                IsValied = true,
                                TypeId = 1,
                                RequestTime = DateTime.Now

                            };
                            db.CustomersAllowanceRequests.Add(AllowanceRequest);
                            db.SaveChanges();
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                    }
                    else
                    {

                        CustomersAllowanceRequests AllowanceRequest = new CustomersAllowanceRequests()
                        {
                            BookedNumberId = ReciverbookedNumber.ID,
                            Regid = SharerbookedNumber.RegId,
                            IsValied = true,
                            TypeId = 1,
                            RequestTime = DateTime.Now

                        };
                        db.CustomersAllowanceRequests.Add(AllowanceRequest);
                        db.SaveChanges();
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.DestinationPhoneNumberNotFound].Result;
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

    public NotifyUserToAddPlanResponse NotifyUserToAddPlan(string MSISDN, string UserMSISDN)
    {
        NotifyUserToAddPlanResponse Response = new NotifyUserToAddPlanResponse();
        ResultCode resultCode;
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
            var SenderbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.RegId == regId);
            if (SenderbookedNumber != null)
            {

                NotificationEngine notification = new NotificationEngine();
                List<EventParam> parameterList = new List<EventParam>();

                parameterList = new List<EventParam>();
                parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });
                parameterList.Add(new EventParam() { Name = "UserMSISDN", Value = UserMSISDN });



                notification.CallNotification("DataShare/NotifyUserToAddPlan", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();


                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Response;
            }
        }
    }

    public PlanShareUpdateResponse Update(string MSISDN, List<PlanShareUpdateRequest> planShareDetails)
    {

        PlanShareUpdateResponse Response = new PlanShareUpdateResponse();
        ResultCode resultCode;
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
        System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PlanSharingRequest> requests = new List<PlanSharingRequest>();

        foreach (var planShareDetail in planShareDetails)
        {
            LP.WSC.Core.POPlanServices.PlanSharingRequest request = new PlanSharingRequest();
            request.ConsumerMsisdn = planShareDetail.MSISDN;
            request.Limit = Convert.ToInt16(planShareDetail.Limit);
            request.ServiceType = (eServiceType)Enum.Parse(typeof(eServiceType), planShareDetail.Type);
            requests.Add(request);
        }
        POPlanServices client = new POPlanServices();
        bool results = client.AssignPlanSharings(MSISDN, requests, out resultCode);
        if (results)
        {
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

    public DeletePlanShareResponse Delete(string MSISDN, int PlanShareId)
    {
        DeletePlanShareResponse Response = new DeletePlanShareResponse();
        ResultCode resultCode;
        bool PoResponse;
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
            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            return Response;
        }
        using (WSCEntities db = new WSCEntities())
        {
            Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
            if (NumberDetails != null)
            {
                POPlanServices client = new POPlanServices();
                if (PlanShareId == 0)
                {
                    PoResponse = client.RemoveAllPlanSharings(MSISDN, out resultCode);
                    if (PoResponse)
                    {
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
                    List<int> PlanShareIds = new List<int>();
                    PlanShareIds.Add(PlanShareId);
                    PoResponse = client.RemovePlanSharings(MSISDN, PlanShareIds, out resultCode);
                    if (PoResponse)
                    {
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
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                return Response;
            }
        }
    }
}
}
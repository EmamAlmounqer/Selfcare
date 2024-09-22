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


namespace Lp.WSC.Micro.DataSharing.Api
{
    public class DataShareOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public PlanShareSummaryResponse Summary(string MSISDN, string ServiceType)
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
                List<Access> access = registration.Access.Where(z => z.RegID == registration.ID).ToList();
                List<int> accessId = access.Select(x => x.BookedNumberID).ToList();
                if (access != null)
                {
                    var CustomerSubNumbers = db.Booked_Numbers./*Include("Registration").*/Include("VanityLevels").Where(y => (accessId.Contains(y.ID) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1));
                    if (CustomerSubNumbers != null)
                    {
                        numbersWitheAcces.AddRange(CustomerSubNumbers);
                    }
                }
                //POPlanServices Client = new POPlanServices();
                //var POiotProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"]*/);
                //List<Booked_Numbers> primaryNumber = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == registration.ID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && !(POiotProdact.Any(x => x.ProductCode == Convert.ToInt16(y.ProductCode)))).ToList<Booked_Numbers>();
                List<Booked_Numbers> primaryNumber = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == registration.ID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && y.ProductCode != "3").ToList<Booked_Numbers>();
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
                //----------------Remove Iot Number for the list ----------------------------------------------------------
                //List<Booked_Numbers> IOTNumber = numbersWitheAcces.Where(x => x.ProductCode == "3").ToList();

                //if (IOTNumber.Count > 0)
                //{
                //    numbersWitheAcces.RemoveAll(IOTNumber);
                //}



                //---------------------Geting data from Po System ----------------------------------------------------------
                List<CustomerAgeRange> customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == registration.ID).ToList();
                List<string> ListOfCustomerNumbers = numbersWitheAcces.Select(x => x.BookedNumber).ToList();
                PlanSharingSummaryDetailsWithEligibility POSummary = new PlanSharingSummaryDetailsWithEligibility();
                POPlanServices client = new POPlanServices();
                results.InactiveSharings = new List<InactiveSharingsObj>();
                results.ActiveSharings = new List<ActiveSharingObj>();
                results.RemovedSharings = new List<RemovedSharingsObj>();
                ServiceType = ServiceType.ToUpper();
                POSummary = client.GetPlanSharingSummaryWithEligiblity(MSISDN, ListOfCustomerNumbers, (eServiceType)Enum.Parse(typeof(eServiceType), ServiceType), out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    results.TotalPlan = POSummary.TotalPlan;
                    results.MaxAllowedLimit = POSummary.MaxAllowedLimit;
                    results.MaxAllowedConsumers = POSummary.MaxAllowedConsumers;
                    results.Unit = POSummary.Unit;
                    results.Used = POSummary.Used;

                    //------InactiveSharings------------------------
                    if (POSummary?.PlanSharingDetails?.InactiveSharings.Count > 0)
                    {
                        foreach (var plan in POSummary.PlanSharingDetailsAndEligibilities)
                        {
                            PlanSharingEligibilityDetails _planSharingEligibilityDetails = new PlanSharingEligibilityDetails();
                            _planSharingEligibilityDetails = plan.PlanSharingEligibilityDetails;
                            if (_planSharingEligibilityDetails != null && POSummary.PlanSharingDetails.InactiveSharings.Select(x => x.MSISDN).Contains(_planSharingEligibilityDetails.MSISDN))
                            {
                                string relation = "Family";
                                InactiveSharingsObj inActive = new InactiveSharingsObj();
                                Booked_Numbers NumberDetails = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == _planSharingEligibilityDetails.MSISDN);
                                Access AccessDetails = access.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID && x.RegID == regId);
                                if (AccessDetails == null)
                                {
                                    relation = "Customer";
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
                                if (customerAgeRange.Count > 0)
                                {
                                    var _customerAgeRange = customerAgeRange.FirstOrDefault(x => x.BookedNumberId == NumberDetails.ID);
                                    if (_customerAgeRange != null)
                                        inActive.Name = _customerAgeRange.TagName;
                                    else if (AccessDetails != null)
                                        inActive.Name = AccessDetails.TagName;
                                    else
                                        inActive.Name = NumberDetails.TagName;
                                }
                                else if (AccessDetails != null)
                                    inActive.Name = AccessDetails.TagName;
                                else
                                    inActive.Name = NumberDetails.TagName;
                                inActive.Eligilbity = new EligilbityObj();
                                inActive.Eligilbity.IsEligible = _planSharingEligibilityDetails.IsEligible;
                                inActive.Eligilbity.IneligibilityReasons = new List<IneligibilityReasonsObj>();
                                if (_planSharingEligibilityDetails != null && _planSharingEligibilityDetails.InEligibilityReasons.Count > 0)
                                {
                                    foreach (string InEligibilityReason in _planSharingEligibilityDetails.InEligibilityReasons)
                                    {
                                        IneligibilityReasonsObj Ineligibility = new IneligibilityReasonsObj();

                                        Ineligibility.Key = EligibilityMap(InEligibilityReason);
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
                                if (_planSharingEligibilityDetails.Warning.Count > 0)
                                {
                                    foreach (var Warning in _planSharingEligibilityDetails.Warning)
                                    {
                                        WarningsObj warning = new WarningsObj()
                                        {
                                            Key = Warning,
                                            Action = ""
                                        };
                                        inActive.Eligilbity.Warnings.Add(warning);
                                    }


                                }
                                else
                                {
                                    inActive.Eligilbity.Warnings = null;
                                }

                                results.InactiveSharings.Add(inActive);

                            }

                        }
                    }
                    //------InactiveSharings------------------------

                    PlanSharingSummaryResponse _planSharingSummary = new PlanSharingSummaryResponse();
                    _planSharingSummary = POSummary.PlanSharingDetails;

                    if (_planSharingSummary != null && _planSharingSummary.ActiveSharings.Count > 0)
                    {
                        foreach (var ActiveSharing in _planSharingSummary.ActiveSharings)
                        {


                            string relation = "Family";
                            ActiveSharingObj Active = new ActiveSharingObj();
                            Booked_Numbers NumberDetails = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == ActiveSharing.MSISDN);
                            if (NumberDetails == null)
                            {
                                NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == ActiveSharing.MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                            }
                            Access AccessDetails = access.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID && x.RegID == regId);
                            if (AccessDetails == null)
                            {
                                relation = "Customer";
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
                            if (customerAgeRange.Count > 0)
                            {
                                var _customerAgeRange = customerAgeRange.FirstOrDefault(x => x.BookedNumberId == NumberDetails.ID);
                                if (_customerAgeRange != null)
                                    Active.Name = _customerAgeRange.TagName;
                                else if (AccessDetails != null)
                                    Active.Name = AccessDetails.TagName;
                                else
                                    Active.Name = NumberDetails.TagName;
                            }
                            else if (AccessDetails != null)
                                Active.Name = AccessDetails.TagName;
                            else
                                Active.Name = NumberDetails.TagName;
                            Active.Relation = relation;
                            Active.Limit = ActiveSharing.Limit;
                            Active.Used = ActiveSharing.Used;
                            Active.Type = eServiceType.DATA.ToString();
                            Active.PlanShareId = ActiveSharing.PlanSharingId;
                            Active.Available = ActiveSharing.Available;

                            if (ActiveSharing.NextCycleShareAction != null)
                            {
                                Active.NextCycleShareAction = new NextCycleShareActionObj()
                                {
                                    Action = ActiveSharing.NextCycleShareAction.Action.ToString(),
                                    Amount = ActiveSharing.NextCycleShareAction.Amount
                                };

                                if (ActiveSharing.NextCycleShareAction.Action == ePlanShareAction.Suspend)
                                    Active.IsSuspended = true;
                                else
                                    Active.IsSuspended = false;

                            }
                            else
                            {
                                Active.NextCycleShareAction = null;
                                Active.IsSuspended = false;
                            }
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
                    }

                    if (_planSharingSummary != null && _planSharingSummary.RemovedSharings.Count > 0)
                    {

                        foreach (var RemovedSharing in _planSharingSummary.RemovedSharings)
                        {
                            Access AccessDetails = null;
                            Booked_Numbers NumberDetails = numbersWitheAcces.FirstOrDefault(x => x.BookedNumber == RemovedSharing.MSISDN);
                            if (NumberDetails != null && access.Count > 0)
                            {
                                AccessDetails = access.FirstOrDefault(x => x.BookedNumberID == NumberDetails.ID && x.RegID == regId);
                                string relation = "Family";
                                if (AccessDetails == null)
                                {
                                    relation = "Customer";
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
                                RemovedSharingsObj removed = new RemovedSharingsObj();
                                removed.MSISDN = RemovedSharing.MSISDN;
                                removed.Type = RemovedSharing.Type.ToString();
                                removed.Limit = RemovedSharing.Limit;
                                removed.Used = RemovedSharing.Used;
                                removed.Type = eServiceType.DATA.ToString();
                                removed.RemoveDate = RemovedSharing.RemovedDate.ToWSCFormat();

                                if (customerAgeRange.Count > 0)
                                {
                                    CustomerAgeRange _customerAgeRange = null;

                                    if (NumberDetails != null)
                                        _customerAgeRange = customerAgeRange.FirstOrDefault(x => x.BookedNumberId == NumberDetails.ID);


                                    if (_customerAgeRange != null)
                                        removed.Name = _customerAgeRange.TagName;
                                    else if (AccessDetails != null)
                                        removed.Name = AccessDetails.TagName;
                                    else
                                        removed.Name = NumberDetails.TagName;
                                }
                                else if (AccessDetails != null)
                                    removed.Name = AccessDetails.TagName;
                                else
                                    removed.Name = NumberDetails.TagName;
                                removed.Relation = relation;


                                //----------------Return the eligiability ------------------------
                                removed.Eligilbity = new EligilbityObj();
                                removed.Eligilbity.IneligibilityReasons = new List<IneligibilityReasonsObj>();
                                PlanSharingEligibilityDetails _planSharingEligibilityDetailsForremovedNumbers = new PlanSharingEligibilityDetails();
                                var EligibilityDetailsForremovedNumbers = POSummary.PlanSharingDetailsAndEligibilities.Select(x => x.PlanSharingEligibilityDetails).ToList();

                                var _eligibilityDetailsForremovedNumbers = EligibilityDetailsForremovedNumbers.FirstOrDefault(x => x.MSISDN == RemovedSharing.MSISDN);

                                removed.Eligilbity.IsEligible = _eligibilityDetailsForremovedNumbers.IsEligible;
                                if (_eligibilityDetailsForremovedNumbers != null && _eligibilityDetailsForremovedNumbers.InEligibilityReasons.Count > 0)
                                {
                                    foreach (string InEligibilityReason in _eligibilityDetailsForremovedNumbers.InEligibilityReasons)
                                    {
                                        IneligibilityReasonsObj Ineligibility = new IneligibilityReasonsObj();

                                        Ineligibility.Key = EligibilityMap(InEligibilityReason);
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
                                        removed.Eligilbity.IneligibilityReasons.Add(Ineligibility);
                                    }
                                }
                                else
                                {
                                    removed.Eligilbity.IneligibilityReasons = null;
                                }

                                removed.Eligilbity.Warnings = new List<WarningsObj>();
                                if (_eligibilityDetailsForremovedNumbers.Warning.Count > 0)
                                {
                                    foreach (var Warning in _eligibilityDetailsForremovedNumbers.Warning)
                                    {
                                        WarningsObj warning = new WarningsObj()
                                        {
                                            Key = Warning,
                                            Action = ""
                                        };
                                        removed.Eligilbity.Warnings.Add(warning);
                                    }


                                }
                                else
                                {
                                    removed.Eligilbity.Warnings = null;
                                }

                                results.RemovedSharings.Add(removed);
                            }

                            

                        }
                    }



                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return results;

                }
                else
                {
                    //results.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                    //results.Response.IsSuccess = false;
                    //results.Response.ErrorMessage = resultCode.Message;
                    //results.Response.SuccessMessage = null;
                    //return results;
                    if (mainNumber.IsMainPlanShare == true)
                    {
                        mainNumber.IsMainPlanShare = false;
                        db.SaveChanges();
                    }

                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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
                var SharerbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 /*&& x.RegId == regId*/);
                if (SharerbookedNumber != null)
                {
                    var ReciverbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == CustomerMSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.RegId == regId);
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
            POPlanServices client = new POPlanServices();
            System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PlanSharingRequest> requests = new List<PlanSharingRequest>();
            //---------------------------------------Call the Plan Share Summary Api from PO to get the Already Assigned Numbers Details ---------------------------------

            PlanSharingSummaryResponse AlreadyAssignedNumbersDetails = client.GetPlanSharingSummary(MSISDN, eServiceType.DATA, out resultCode);
            if (resultCode.ErrorCode == "000")
            {
                if (AlreadyAssignedNumbersDetails.ActiveSharings.Count > 0)
                {

                    foreach (var ActiveShare in AlreadyAssignedNumbersDetails.ActiveSharings)
                    {

                        if (!planShareDetails.Any(x => x.MSISDN == ActiveShare.MSISDN))
                        {

                            PlanShareUpdateRequest activeShare = new PlanShareUpdateRequest();
                            activeShare.Limit = Convert.ToDouble(ActiveShare.Limit);
                            activeShare.MSISDN = ActiveShare.MSISDN;
                            activeShare.Type = ActiveShare.Type.ToString();
                            planShareDetails.Add(activeShare);

                        }

                    }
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




            ///-------------------------------------------------------------------///
            WSCEntities db = new WSCEntities();
            List<int> BookedNumberIds = new List<int>();
            foreach (var planShareDetail in planShareDetails)
            {
                if (planShareDetail.Limit != 0)
                {
                    LP.WSC.Core.POPlanServices.PlanSharingRequest request = new PlanSharingRequest();
                    request.ConsumerMSISDN = planShareDetail.MSISDN;
                    request.Limit = Convert.ToInt64(planShareDetail.Limit);
                    planShareDetail.Type = planShareDetail.Type.ToUpper();
                    request.ServiceType = (eServiceType)Enum.Parse(typeof(eServiceType), planShareDetail.Type);
                    requests.Add(request);
                }




                var GetBookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == planShareDetail.MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (GetBookedNumberDetails != null)
                {
                    BookedNumberIds.Add(GetBookedNumberDetails.ID);
                }

            }

            bool results;
            if (requests.Count > 0)
                results = client.AssignPlanSharings(MSISDN, requests, out resultCode);
            else
                results = client.RemoveAllPlanSharings(MSISDN, out resultCode);

            if (results)
            {


                List<CustomersAllowanceRequests> AllowanceRequestDetails = db.CustomersAllowanceRequests.Where(x => BookedNumberIds.Contains(x.BookedNumberId ?? 0) && x.Regid == regId).ToList();
                if (AllowanceRequestDetails != null && AllowanceRequestDetails.Count > 0)
                {
                    db.CustomersAllowanceRequests.RemoveRange(AllowanceRequestDetails);
                    db.SaveChanges();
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
                        if (PoResponse || resultCode.ErrorCode == "000")
                        {
                            NumberDetails.IsMainPlanShare = false;
                            db.SaveChanges();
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
                        PoResponse = client.SuspendPlanSharing(MSISDN, PlanShareIds, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            //if(NumberDetails.IsMainPlanShare==true)
                            //{
                            //    NumberDetails.IsMainPlanShare = false;
                            //    db.SaveChanges();
                            //}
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

        public PlanShareConsumerResponse Consumer(string MSISDN, string ServiceType)
        {
            PlanShareConsumerResponse Response = new PlanShareConsumerResponse();
            ResultCode resultCode;
            LP.WSC.Core.POPlanServices.SharedPlanDetails POResponse = new SharedPlanDetails();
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
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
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
                    ServiceType = ServiceType.ToUpper();
                    POResponse = client.GetConsumerDetails(MSISDN, (eServiceType)Enum.Parse(typeof(eServiceType), ServiceType), out resultCode);
                    if (resultCode.ErrorCode == "000")
                    {
                        if (POResponse != null)
                        {
                            Response.SharedPlanDetails = new SharedPlanDetailsObj();
                            Response.SharedPlanDetails.Available = POResponse.Available;
                            Response.SharedPlanDetails.Limit = POResponse.Limit;
                            Response.SharedPlanDetails.MaxAllowedLimit = POResponse.MaxAllowedLimit;
                            Response.SharedPlanDetails.PlanShareId = POResponse.PlanShareId;
                            Response.SharedPlanDetails.SharedFrom = POResponse.SharedFrom;
                            Response.SharedPlanDetails.Type = POResponse.Type.ToString();
                            Response.SharedPlanDetails.Unit = POResponse.Unit;
                            Response.SharedPlanDetails.Used = POResponse.Used;
                            Response.SharedPlanDetails.MSISDN = POResponse.MSISDN;
                        }
                        else
                        {
                            Response.SharedPlanDetails = null;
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
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
        }

        public string EligibilityMap(string EligibilityReasone)
        {
            if (EligibilityReasone == "Customer doesn't has an active plan")
                return "NoActivePlan";
            else if (EligibilityReasone == "Customer not found")
                return "NotActive";
            else if (EligibilityReasone == "Customer product doesn't allow data share")
                return "ProductNotAllowed";
            else if (EligibilityReasone == "Customer has an active plan share")
                return "AlreadyWithSharedData";
            else if (EligibilityReasone == "Consumer has an active plan share")
                return "AlreadyWithSharedData";
            else if (EligibilityReasone == "Customer associated with this product is not eligible for shared plans")
                return "AssociateCustomerNotEligible";
            else
                return EligibilityReasone;
        }

        public MainNumberResponse MainNumber(string MSISDN)
        {
            MainNumberResponse Response = new MainNumberResponse();
            ResultCode resultCode;
            LP.WSC.Core.POPlanServices.SharedPlanDetails POResponse = new SharedPlanDetails();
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
                List<string> numbers = new List<string>();
                List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
                POPlanServices Client = new POPlanServices();
                //var POiotProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"]*/);
                //List<Booked_Numbers> NumbersDetails = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == regId && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && !(POiotProdact.Any(x => x.ProductCode == Convert.ToInt16(y.ProductCode)))).ToList<Booked_Numbers>();
                List<Booked_Numbers> NumbersDetails = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == regId && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && y.ProductCode != "3").ToList<Booked_Numbers>();
                if (NumbersDetails.Count > 0 && NumbersDetails.Any(x => x.BookedNumber == MSISDN))
                {
                    LP.WSC.Core.POPlanServices.PlanSharingEligibilityDetails PoCheckAbilityREsponse = new PlanSharingEligibilityDetails();
                    POPlanServices client = new POPlanServices();
                    PoCheckAbilityREsponse = client.CheckAbilityToSharePlan(MSISDN, eServiceType.DATA, out resultCode);
                    if (resultCode.ErrorCode == "000")
                    {
                        if (PoCheckAbilityREsponse.IsEligible)
                        {

                            Response.Eligilbity = new EligilbityObj();
                            Response.Eligilbity.IsEligible = PoCheckAbilityREsponse.IsEligible;
                            Response.Eligilbity.Warnings = new List<WarningsObj>();
                            Response.Eligilbity.IneligibilityReasons = null;
                            if (PoCheckAbilityREsponse.Warning.Count > 0)
                            {
                                foreach (var Warning in PoCheckAbilityREsponse.Warning)
                                {
                                    WarningsObj warning = new WarningsObj();
                                    if (Warning == "Remaining balance is less than the threshold")
                                    {
                                        warning.Key = "LowBalance";
                                        warning.Action = "ChangePlan";
                                    }
                                    else
                                    {
                                        warning.Key = Warning;
                                        warning.Action = "";
                                    }

                                    Response.Eligilbity.Warnings.Add(warning);



                                }
                            }
                            else
                            {
                                Response.Eligilbity.Warnings = null;
                            }


                            //---------------------Check All Customer Numbers if the MSISD IS Eligible For Data Sahring --------------//

                            List<Access> access = db.Access.Where(z => z.RegID == regId).ToList();
                            List<int> accessId = access.Select(x => x.BookedNumberID).ToList();
                            if (access != null)
                            {
                                var CustomerSubNumbers = db.Booked_Numbers.Include("VanityLevels").Where(y => (accessId.Contains(y.ID) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1));
                                if (CustomerSubNumbers != null)
                                {
                                    numbersWitheAcces.AddRange(CustomerSubNumbers);
                                }
                            }

                            numbersWitheAcces.AddRange(NumbersDetails);
                            numbersWitheAcces.ForEach(x => x.IsMainPlanShare = false);

                            NumbersDetails.FirstOrDefault(x => x.BookedNumber == MSISDN).IsMainPlanShare = true;
                            db.SaveChanges();
                            //--------------------------------------------------------------------------------------------------------
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                        else
                        {
                            Response.Eligilbity = new EligilbityObj();
                            Response.Eligilbity.IsEligible = PoCheckAbilityREsponse.IsEligible;
                            Response.Eligilbity.Warnings = null;
                            Response.Eligilbity.IneligibilityReasons = new List<IneligibilityReasonsObj>();

                            if (PoCheckAbilityREsponse.InEligibilityReasons.Count > 0)
                            {
                                foreach (string InEligibilityReason in PoCheckAbilityREsponse.InEligibilityReasons)
                                {
                                    IneligibilityReasonsObj Ineligibility = new IneligibilityReasonsObj();

                                    Ineligibility.Key = EligibilityMap(InEligibilityReason);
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
                                    Response.Eligilbity.IneligibilityReasons.Add(Ineligibility);
                                }
                            }
                            else
                            {
                                Response.Eligilbity.IneligibilityReasons = null;
                            }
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

        public PlanShareStatusResponse Status(string MSISDN, string ServiceType)
        {
            PlanShareStatusResponse Response = new PlanShareStatusResponse();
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
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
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
                    ServiceType = ServiceType.ToUpper();
                    SharerStatus shrerInfo = client.GetSharerStatus(MSISDN, (eServiceType)Enum.Parse(typeof(eServiceType), ServiceType), out resultCode);

                    if (resultCode.ErrorCode == "000")
                    {
                        Response.ActiveSharingCount = shrerInfo.ActiveSharingCount;
                        Response.IsPlanShared = shrerInfo.IsPlanShared;
                        Response.TotalSharingAmounts = shrerInfo.TotalSharingAmounts;
                        Response.Unit = shrerInfo.Unit;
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
    }
}
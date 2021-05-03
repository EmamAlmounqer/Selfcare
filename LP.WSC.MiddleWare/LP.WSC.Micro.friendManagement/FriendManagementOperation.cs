using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.friendManagement.DataContract;

namespace LP.WSC.Micro.friendManagement
{
    public class FriendManagementOperation : OperationBase
    {
        public confirmtionWithDataShareResponse ConfirmationDataShare(string MSISDN, string FriendName, string FriendMSISDN, string otp)
        {
            string UserSessionId = (string)HttpClientContext.Get("APISessionId");
            confirmtionWithDataShareResponse Result = new confirmtionWithDataShareResponse();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (UserSessionId != null)
                    {
                        int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);



                        Booked_Numbers friendNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == FriendMSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit
                                                                                && x.BookingStatus == 1
                                                                                && x.RegId != regId);


                        if (number == null || friendNumber == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                            return Result;
                        }

                        Verification activeOTP = db.Verification.FirstOrDefault(x => x.Code == otp
                                                                                   && x.RegID == regId
                                                                                   && x.Status == 1);

                        if (activeOTP == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                            return Result;
                        }
                        else
                        {
                            if (activeOTP.ExpiryDate < DateTime.Now)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                return Result;
                            }

                            activeOTP.Status = 0;
                            db.SaveChanges();
                        }


                        if (db.Access.Any(x => x.BookedNumberID == friendNumber.ID && (x.AccessTypeID == 1 || x.RegID == regId)))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                            return Result;
                        }
                        else
                        {
                            db.Access.Add(new Access
                            {
                                RegID = regId,
                                BookedNumberID = friendNumber.ID,
                                AccessTypeID = 2,
                                TagName = FriendName ?? string.Empty
                            });
                            db.SaveChanges();
                        }


                        ResultCode resultCode;
                        LP.WSC.Core.POPlanServices.PlanSharingEligibilityDetails PoCheckAbilityREsponse = new PlanSharingEligibilityDetails();
                        POPlanServices client = new POPlanServices();
                        PoCheckAbilityREsponse = client.CheckAbilityToSharePlan(FriendMSISDN, eServiceType.DATA, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            if (PoCheckAbilityREsponse.IsEligible)
                            {
                                List<LP.WSC.Core.POPlanServices.PlanSharingRequest> requests = new List<PlanSharingRequest>();

                                LP.WSC.Core.POPlanServices.PlanSharingRequest request = new PlanSharingRequest();
                                request.ConsumerMsisdn = FriendMSISDN;
                                request.Limit = 0;
                                request.ServiceType = eServiceType.DATA;
                                requests.Add(request);

                                bool results = client.AssignPlanSharings(MSISDN, requests, out resultCode);

                                if (resultCode.ErrorCode == "000" && results)
                                {
                                    Result.IsPlanSharedSuccessfully = PoCheckAbilityREsponse.IsEligible;
                                    Result.IneligibilityReasons = null;

                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;
                                }
                                else
                                {
                                    Result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                    Result.Response.IsSuccess = false;
                                    Result.Response.ErrorMessage = resultCode.Message;
                                    Result.Response.SuccessMessage = null;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.IsPlanSharedSuccessfully = PoCheckAbilityREsponse.IsEligible;
                                List<string> reasons = PoCheckAbilityREsponse.InEligibilityReasons;

                                Result.IneligibilityReasons = new List<IneligibilityObj>();

                                foreach (var item in reasons)
                                {
                                    var Ineligibility = new IneligibilityObj();
                                    Ineligibility.Key = EligibilityMap(item);

                                    if (Ineligibility.Key == "NoActivePlan")
                                    {
                                        Ineligibility.Action = "ManagePlan";
                                    }
                                    else if (Ineligibility.Key == "AlreadyWithSharedData")
                                    {
                                        Ineligibility.Action = "Notificaiton";
                                    }
                                    else
                                    {
                                        Ineligibility.Action = "";
                                    }

                                    Result.IneligibilityReasons.Add(Ineligibility);
                                }

                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                            Result.Response.IsSuccess = false;
                            Result.Response.ErrorMessage = resultCode.Message;
                            Result.Response.SuccessMessage = null;
                            return Result;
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
            else
                return EligibilityReasone;
        }
    }
}
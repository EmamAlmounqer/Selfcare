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
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Micro.friendManagement.DataContract;

namespace LP.WSC.Micro.friendManagement
{
    public class friendManagementOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");


        public booleanResult Delete(string MSISDN, string FreindMSISDN)
        {

            LP.WSC.Core.POPlanServices.SharedPlanDetails POResponse = new SharedPlanDetails();
            bool PoResponse;
            ResultCode resultCode;
            booleanResult results = new booleanResult();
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
            if (!string.IsNullOrEmpty(FreindMSISDN))
                FreindMSISDN = FreindMSISDN.StartsWith(COUNTRY_CODE) ? FreindMSISDN : COUNTRY_CODE + FreindMSISDN;
            else
            {
                results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                return results;
            }
            using (WSCEntities db = new WSCEntities())
            {
                // Registration Details 
                Registration MainNumberReg = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (MainNumberReg == null)
                {
                    results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return results;
                }
                //
                Booked_Numbers FreindNumerDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == FreindMSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (FreindNumerDetails != null)
                {
                    Access asseccDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == FreindNumerDetails.ID && x.RegID == regId && x.AccessTypeID == 2);
                    if (asseccDetails != null)
                    {


                        POPlanServices client = new POPlanServices();
                        POResponse = client.GetConsumerDetails(FreindNumerDetails.BookedNumber, eServiceType.DATA, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            if (POResponse != null)
                            {
                                List<int> PlanShareIds = new List<int>();
                                PlanShareIds.Add(POResponse.PlanShareId);
                                PoResponse = client.SuspendPlanSharing(FreindNumerDetails.BookedNumber, PlanShareIds, out resultCode);
                                if (PoResponse)
                                {
                                    db.Access.Remove(asseccDetails);
                                    db.SaveChanges();
                                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                    //----------------Add Notification 
                                    NotificationEngine notification = new NotificationEngine();
                                    List<EventParam> parameterList = new List<EventParam>();
                                    parameterList = new List<EventParam>();
                                    parameterList.Add(new EventParam() { Name = "ParentMSISDN", Value = MSISDN });
                                    parameterList.Add(new EventParam() { Name = "FriendMSISDN", Value = FreindMSISDN });
                                    parameterList.Add(new EventParam() { Name = "FriendEmail", Value = FreindNumerDetails.Email });

                                    notification.CallNotification("Friend/Delete", MainNumberReg.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                    //--------------------------------------------------------------------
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
                            else
                            {
                                db.Access.Remove(asseccDetails);
                                db.SaveChanges();
                                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                //----------------Add Notification 
                                NotificationEngine notification = new NotificationEngine();
                                List<EventParam> parameterList = new List<EventParam>();
                                parameterList = new List<EventParam>();
                                parameterList.Add(new EventParam() { Name = "ParentMSISDN", Value = MSISDN });
                                parameterList.Add(new EventParam() { Name = "FriendMSISDN", Value = FreindMSISDN });
                                parameterList.Add(new EventParam() { Name = "FriendEmail", Value = FreindNumerDetails.Email });

                                notification.CallNotification("Friend/Delete", MainNumberReg.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                //--------------------------------------------------------------------

                                return results;
                            }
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
                    else
                    {
                        results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return results;

                    }
                }

                else
                {
                    results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return results;
                }
            }
        }
        public confirmtionWithDataShareResponse confirmtionWithDataShare(string MSISDN, string FriendName, string FriendMSISDN, string otp)
        {
            confirmtionWithDataShareResponse Result = new confirmtionWithDataShareResponse();
            using (WSCEntities db = new WSCEntities())
            {

                int regId = 0;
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
                {
                    MSISDN = MSISDN.Replace(" ", string.Empty);
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }



                if (!string.IsNullOrEmpty(FriendMSISDN))
                {
                    FriendMSISDN = FriendMSISDN.Replace(" ", string.Empty);
                    if (!FriendMSISDN.StartsWith(COUNTRY_CODE))
                        FriendMSISDN = CommonUtilites.AddCountryCodeToMSISDN(FriendMSISDN);

                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }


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

                if (activeOTP == null && !(AllowTestEnviromentRegisterationOTP && otp == TestEnviromentRegisterationOTP))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return Result;
                }
                else if (!(AllowTestEnviromentRegisterationOTP && otp == TestEnviromentRegisterationOTP))
                {
                    if (activeOTP.ExpiryDate < DateTime.Now)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return Result;
                    }


                    db.SaveChanges();
                }


                if (db.Access.Any(x => x.BookedNumberID == friendNumber.ID && (x.AccessTypeID == 1 || x.RegID == regId)))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.YouaretryingtoaddduplicateFriend].Result;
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
                    if (activeOTP != null)
                        activeOTP.Status = 0;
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
                        //    List<LP.WSC.Core.POPlanServices.PlanSharingRequest> requests = new List<PlanSharingRequest>();

                        //    LP.WSC.Core.POPlanServices.PlanSharingRequest request = new PlanSharingRequest();
                        //    request.ConsumerMSISDN = FriendMSISDN;
                        //    request.Limit = Convert.ToInt64(1073741824.0);
                        //    request.ServiceType = eServiceType.DATA;
                        //    requests.Add(request);

                        //    bool results = client.AssignPlanSharings(MSISDN, requests, out resultCode);

                        //    if (resultCode.ErrorCode == "000" && results)
                        //    {
                        Result.IsPlanSharedSuccessfully = false;
                        Result.IneligibilityReasons = null;

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                        //}
                        //else
                        //{
                        //    Result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                        //    Result.Response.IsSuccess = false;
                        //    Result.Response.ErrorMessage = resultCode.Message;
                        //    Result.Response.SuccessMessage = null;
                        //    return Result;
                        //}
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

        public booleanResult Request(string MSISDN, string FriendName, string FriendMSISDN)
        {
            booleanResult Result = new booleanResult();
            try
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (MSISDN != null && !MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

                if (FriendMSISDN != null && !FriendMSISDN.StartsWith(COUNTRY_CODE))
                    FriendMSISDN = CommonUtilites.AddCountryCodeToMSISDN(FriendMSISDN);

                bool HaveBookedNumber = CheckFriendHaveBookedNumber(FriendMSISDN, regid);
                if (HaveBookedNumber)
                {
                    Result.Response = GenerateOTP(MSISDN, FriendMSISDN);
                    
                    return Result;
                }
                else if (!HaveBookedNumber)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumber].Result;
                    return Result;
                }
                return Result;
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }
        }

        public bool CheckFriendHaveBookedNumber(string FriendMSISDN, int REG_ID)
        {
            bool HaveBookedNumber = false;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == FriendMSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 /*&& x.BookingExpiryDate > DateTime.Now*/ && x.RegId != REG_ID);
                    HaveBookedNumber = bookednumber != null;
                }
                catch (Exception) { }
            }
            return HaveBookedNumber;
        }
        public ResponseResult GenerateOTP(string MSISDN, string FriendMSISDN)
        {
            string verficationCode = string.Empty;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.SendOTPCodeToMSISDN);
                if (ExistVerification != null)
                {
                    if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                    {
                        return (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                    }
                    ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                    if (ExistVerification.RetryCount > RetryRequestOTPCount)
                    {
                        ExistVerification.RetryCount = 1;
                    }
                    ExistVerification.LastRetryDatetime = DateTime.Now;
                    verficationCode = ExistVerification.Code;
                    db.SaveChanges();

                }

                else
                {
                    int retryCount = 1;
                    Verification oldVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.SendOTPCodeToMSISDN);
                    if (oldVerification != null)
                    {
                        if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                        {
                            return (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                        }
                        retryCount = (oldVerification.RetryCount ?? 1) + 1;
                        if (retryCount > RetryRequestOTPCount)
                        {
                            retryCount = 1;
                        }
                    }
                    verficationCode = CommonUtilites.GeneratePin();
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.SendOTPCodeToMSISDN,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1,
                        RetryCount = retryCount,
                        LastRetryDatetime = DateTime.Now

                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }
            }
            #region ---------Generate Deeplink & Notification Parameters----------
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            param.Add(new @params { key = "MSISDN", value = MSISDN });
            param.Add(new @params { key = "code", value = verficationCode });
            string Url = deepLinkingGeneration.GetDeepLinking("profile", "Friend OTP", param);
            HttpClientContext.Add("URl_VerificationCode_DP", Url);
            HttpClientContext.Add("VerficationCode", verficationCode);
            HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);
            HttpClientContext.Add("FriendMSISD", FriendMSISDN);
            HttpClientContext.Add("uniqueDeviceId", MSISDN);
            #endregion ---------Generate Deeplink & Notification Parameters----------
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }
    }
}


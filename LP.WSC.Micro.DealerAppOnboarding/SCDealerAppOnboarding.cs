using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.DealerAppOnboarding;
using VMSA.Common.AuditLog;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Linq;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
//using LP.WSC.Micro.DataContact.ExternalApis.SREServes;

namespace LP.WSC.Micro.DealerAppOnboarding
{

    public class SCDealerAppOnboarding : ISCDealerAppOnboarding
    {
        /// <summary>
        /// to get information Onboarding Details (BookedNumber,CustomerDetails,SavedPlan)
        /// </summary>
        /// <param name="Email">email address</param>
        /// <returns></returns>
        public OnboardingDetailsResponse GetOnboardingDetails(string Email, bool isSummary = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "isSummary", isSummary }};

            OnboardingDetailsResponse returnParam = new OnboardingDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetOnboardingDetails(Email, isSummary);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetOnboardingDetails");
                    return returnParam;

                    //returnParam.BookedNumber = new List<BookedNumberV2>();
                    //returnParam.CustomerDetails = new CustomerDetailsResponse();
                    //returnParam.SavedPlan = new SavedPlanResponse();

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to get information about customer
        /// </summary>
        /// <param name="Email">email address</param>
        /// <returns></returns>
        public CustomerDetailsResponse GetCustomerDetails(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            CustomerDetailsResponse returnParam = new CustomerDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetCustomerDetails(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetCustomerDetails");
                    return returnParam;


                    //returnParam.Relatives = new List<Relative>();

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        ///// <summary>
        ///// to get selected plan for specific phone number
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <returns></returns>
        public SavedPlanResponse GetSavedPlan(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN }};
            SavedPlanResponse returnParam = new SavedPlanResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetSavedPlan(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetSavedPlan");
                    return returnParam;

                    //returnParam.Plan = new Plan();
                    //returnParam.Bundle = new Bundle();
                    //returnParam.Promotion = new List<Promotion>();
                    //returnParam.RefererCustomer = new RefererCustomer();
                    //returnParam.ExtrasSummary = new DataContract.Extras.SummaryResult();
                    //returnParam.PromotionIDs = new List<PromotionIDs>();

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public BookedNumberResponseV2 GetUserBookedNumbersV2(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            BookedNumberResponseV2 returnParam = new BookedNumberResponseV2();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetUserBookedNumbersV2(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetUserBookedNumbers");
                    return returnParam;
                    //returnParam.ListResult = new List<BookedNumberV2>();

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        ///// <summary>
        ///// to get and reserve random number 
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        public RandomNumberResponse GetRandomNumber(string email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "email", email } };
            RandomNumberResponse returnParam = new RandomNumberResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetRandomNumber(email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetRandomNumber");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public ReservationResponse NumberReservation(string Email, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "MSISDN", MSISDN} };
            ReservationResponse returnParam = new ReservationResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.NumberReservation(Email, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_NumberReservation");
                    return returnParam;
                    //returnParam.bookingCode = string.Empty;
                    //returnParam.ReservationDate = string.Empty;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public VanityDetailsResponse VanityDetails(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            VanityDetailsResponse returnParam = new VanityDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.VanityDetails(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_VanityDetails");
                    return returnParam;

                    //returnParam.VanityDetailsDataContracts.Add(new VanityDetailsData());

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public booleanResult CommitReservation(string Email, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "MSISDN",MSISDN} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.CommitReservation(Email, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CommitReservation");
                    return returnParam;


                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult CancelReservation(string Email, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "MSISDN",MSISDN} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.CancelReservation(Email, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CancelReservation");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult SaveSelectedPlan(string Email, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "selectedSubscriptionTypeIDs",selectedSubscriptionTypeIDs},{ "PromotionCodes",PromotionCodes},{ "productCode",productCode} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.SaveSelectedPlan(Email, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_SaveSelectedPlan");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult MNPSubmitFormAndVerify(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }, { "process", process }, { "MNPNumber", MNPNumber }, { "ContactId", ContactNumber }, { "OperatorId", OperatorId }, { "OTP", OTP }};
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.MNPSubmitFormAndVerify(Email, process, MNPNumber, ContactNumber, OperatorId, OTP);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_MNPSubmitFormAndVerify");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        ///// <summary>
        ///// register new email address
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <param name="contactNumber">contact number</param>
        ///// <returns></returns>
        public RegisterResponse Register(string email, string contactNumber, string productCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email },{ "contactNumber", contactNumber },{ "productCode", productCode }};
            RegisterResponse returnParam = new RegisterResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.Register(email, contactNumber, productCode);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_RegisterWithContact");
                    return returnParam;
                    //returnParam.AccountNo = string.Empty;
                    //returnParam.CustomerId = string.Empty;


                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public booleanResult Payment(string email, int transactionID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email },{ "transactionID",transactionID} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.Payment(email, transactionID);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_Payment");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public List<GovernoratesAreasResponse> GetGovernoratesAreas()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            List<GovernoratesAreasResponse> returnParam = new List<GovernoratesAreasResponse>();

            //ClientContext.Instance["RegId"] = "15";

            using (Audit audit = new Audit(param, () => returnParam))
            {
                ResponseResult ListResult = new ResponseResult();

                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetGovernoratesAreas(out ListResult);
                    outParam.Add("ListResult", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetGovernoratesAreas");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    ListResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ListResult = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    ListResult = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ListResult = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult OCRData(string Email, string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature, DataContact.DealerAppOnboarding.IdentityProvider provider, string PACINumber = "", string ContactNumber = "")
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                { "Email", Email },
                {"IDNumber", IDNumber },
                {"IDType", IDType },
                {"FirstName", FirstName },
                {"SecondName", SecondName },
                {"ThirdName", ThirdName },
                {"LastName", LastName },
                { "NationalityID", NationalityID},
                {"NationalityName", NationalityName },
                {"DateOfBirth", DateOfBirth },
                {"ExpiryDate", ExpiryDate },
                {"Gender", Gender },
                {"Signature", Signature },
                {"PACINumber", PACINumber },
                {"ContactNumber", ContactNumber },
                {"provider", provider }
            };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.OCRData(Email, IDNumber, IDType, FirstName, SecondName, ThirdName, LastName, NationalityID, NationalityName, DateOfBirth, ExpiryDate, Gender, Signature, provider, PACINumber, ContactNumber);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_SaveCustomerIdentity");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult SubmitAddress(string Email, string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor = "", string Direction = "")
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                {"Email", Email },
                {"GovernorateID ", GovernorateID },
                {"AreaID", AreaID},
                {"Area", Area },
                {"Block", Block },
                {"Street", Street},
                {"Building", Building},
                {"Floor", Floor },
                {"Direction", Direction }
            };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.SubmitAddress(Email, GovernorateID, AreaID, Area, Block, Street, Building, Floor, Direction);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_SaveCustomerAddress");
                    return returnParam;

                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.SuccessMessage = "";
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public booleanResult UploadCustomerImage(string Email, DataContact.DealerAppOnboarding.IdentityImageType ImageType, string ImageBase64)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                {"Email", Email },
                {"ImageType ", ImageType },
                {"ImageBase64", ImageBase64}
            };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.UploadCustomerImage(Email, ImageType, ImageBase64);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_UploadCustomerImage");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult UpdateSimReplacement(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                {"MSISDN", MSISDN }
            };

            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.UpdateSimReplacement(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_UpdateSimReplacement");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public simResult SIM(bool IsESIM, string IMSI, string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                {"IsESIM", IsESIM },{"IMSI",IMSI },{"Email",Email }
            };

            simResult returnParam = new simResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.SIM(IsESIM, IMSI, Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_SIM");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public booleanResult BlockSIM(string MSISDN, bool block)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "block", block } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {

                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.BlockSIM(MSISDN, block);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_BlockSIM");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ReserveNumberforChangeOwner(string MSISDN, string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "Email", Email } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.ReserveNumberforChangeOwner(MSISDN, Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_ReserveNumberforChangeOwner");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN }};
            GetEmailByMsisdinResponse returnParam = new GetEmailByMsisdinResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetEmailByMsisdin(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_GetEmailByMsisdin");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        //public CheckEligiiblityStatusResponse CheckEligiiblityStatus(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN }};
        //    CheckEligiiblityStatusResponse returnParam = new CheckEligiiblityStatusResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CheckEligiiblityStatus(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CheckEligiiblityStatus");
        //            return returnParam;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            return returnParam;
        //        }
        //    }
        //}

        public booleanResult NotifyChangeOwnerLogin(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {

                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.NotifyChangeOwnerLogin(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_NotifyChangeOwnerLogin");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult RegisterWithoutCRMAccountCreation(string email, string contactNumber, string productCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email },{ "contactNumber", contactNumber },{ "productCode", productCode }};
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.RegisterWithoutCRMAccountCreation(email, contactNumber, productCode);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_RegisterWithoutCRMAccountCreation");
                    return returnParam;
                    //returnParam.AccountNo = string.Empty;
                    //returnParam.CustomerId = string.Empty;


                    //returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public simResult ScanSimReplacement(bool IsESIM, string IMSI, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                {"IsESIM", IsESIM },{"IMSI",IMSI },{"MSISDN",MSISDN }
            };

            simResult returnParam = new simResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.ScanSimReplacement(IsESIM, IMSI, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_ScanSimReplacement");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        #region MNP
        public CheckMNPNumberResponse CheckMNPNumber(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            CheckMNPNumberResponse returnParam = new CheckMNPNumberResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation oDealerAppOnboardingOperation = new DealerAppOnboardingOperation();
                    returnParam = oDealerAppOnboardingOperation.NumberDetails(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CheckMNPNumber");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        //public CheckMNPStatusResponse CheckMNPStatus(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    CheckMNPStatusResponse returnParam = new CheckMNPStatusResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation oDealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = oDealerAppOnboardingOperation.CheckStatus(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_MNPCheckStatus");
        //            return returnParam;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            return returnParam;
        //        }
        //    }
        //}


        public booleanResult ReserveMNPNumber(string Email, string MNPNumber, string ContactNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "MNPNumber", MNPNumber },{ "ContactNumber", ContactNumber }};
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.ReserveMNPNumber(Email, MNPNumber, ContactNumber);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_ReserveMNPNumber");
                    return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ReserveMNPNumberV2(string Email, string MNPNumber, string ContactNumber, int OperatorId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email },{ "MNPNumber", MNPNumber },{ "ContactNumber", ContactNumber },{ "OperatorId", OperatorId }};
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.ReserveMNPNumbeV2(Email, MNPNumber, ContactNumber, OperatorId);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_ReserveMNPNumberV2");
                    return returnParam;

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public CheckMNPNumberResponse CheckOutStandingMNPNumber(string Email, string MSISDN, string OTP)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "OTP", OTP } };
            CheckMNPNumberResponse returnParam = new CheckMNPNumberResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation oDealerAppOnboardingOperation = new DealerAppOnboardingOperation();
                    returnParam = oDealerAppOnboardingOperation.GetOutStandingBalance(Email, MSISDN, OTP);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CheckOutStandingMNPNumber");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public CheckMNPNumberResponse CheckMNPNumberV2(string Email, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "Email", Email } };
            CheckMNPNumberResponse returnParam = new CheckMNPNumberResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation oDealerAppOnboardingOperation = new DealerAppOnboardingOperation();
                    returnParam = oDealerAppOnboardingOperation.NumberDetailsV2(Email, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DealerAppOnboarding_CheckMNPNumberV2");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        #endregion

        public EvaluateDealerAppPromoResponse EvaluateDealerAppPromo(string MSISDN, string promoCode, int DummyID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "PromoCode", promoCode }, { "DummyID", DummyID } };
            EvaluateDealerAppPromoResponse returnParam = new EvaluateDealerAppPromoResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.EvaluateDealerAppPromo(MSISDN, promoCode, DummyID);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "EvaluateDealerAppPromo");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public booleanResult RedeemDealerAppPromoCode(string MSISDN, string promoCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "promoCode", promoCode } };

            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.RedeemDealerAppPromoCode(MSISDN, promoCode);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "RedeemDealerAppPromoCode");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }

        }

        public booleanResult AssignPromo(string MSISDN, int UID, int DummyID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "UID", UID }, { "DummyID", DummyID } };

            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.AssignPromo(MSISDN, UID, DummyID);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "AssignPromo");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


    }
}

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
        public OnboardingDetailsResponse GetOnboardingDetails(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            OnboardingDetailsResponse returnParam = new OnboardingDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
                    returnParam = opration.GetOnboardingDetails(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetOnboardingDetails");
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
                    audit.NotifyOutputParameters(outParam, "", "GetCustomerDetails");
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
                    audit.NotifyOutputParameters(outParam, "", "GetSavedPlan");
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
                    audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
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
                    audit.NotifyOutputParameters(outParam, "", "GetRandomNumber");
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
                    audit.NotifyOutputParameters(outParam, "", "NumberReservation");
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
                    audit.NotifyOutputParameters(outParam, "", "VanityDetails");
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
                    audit.NotifyOutputParameters(outParam, "", "CommitReservation");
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
                    audit.NotifyOutputParameters(outParam, "", "CancelReservation");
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
                    audit.NotifyOutputParameters(outParam, "", "SaveSelectedPlan");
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
                    audit.NotifyOutputParameters(outParam, "", "MNPSubmitFormAndVerify");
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
                    audit.NotifyOutputParameters(outParam, "", "RegisterWithContact");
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
                    audit.NotifyOutputParameters(outParam, "", "Payment");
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

        /// <summary>
        /// old Code
        /// </summary>
        //private static string _autoRechargeServiceURL = ConfigurationManager.AppSettings["AutoRechargeServiceURL"];
        ///// <summary>
        ///// if the email already registered
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public booleanResult CheckExistingEmail(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CheckExistingEmail(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CheckExistingEmail");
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

        ///// <summary>
        ///// to get MNP requests
        ///// </summary>
        ///// <param name="Email">email address</param>
        ///// <returns></returns>
        //public GetSavedRequestMNPResponse GetSavedRequestMNP(string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Email", Email }};
        //    GetSavedRequestMNPResponse returnParam = new GetSavedRequestMNPResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetSavedRequestMNP(Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetSavedRequestMNP");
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

        ///// <summary>
        ///// to get phone number and device Id
        ///// </summary>
        ///// <param name="Param">phone number or device Id</param>
        ///// <param name="ID">type of param (phone number or device Id)</param>
        ///// <returns></returns>
        //public DetailsResponse GetDetails(string Param, int ID)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Param", Param } , { "ID", ID } };
        //    DetailsResponse returnParam = new DetailsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetDetails(Param, ID);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetDetails");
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
        ///// <summary>
        ///// to get the current flow Status for specific email 
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public FlowStatusesResponse FlowStatuses(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //     { "email", email } };
        //    FlowStatusesResponse returnParam = new FlowStatusesResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.FlowStatuses(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "FlowStatuses");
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

        ///// <summary>
        ///// to get booked number
        ///// </summary>
        ///// <param name="Email">email address</param>
        ///// <returns></returns>
        //public BookedNumberResponse GetUserBookedNumbers(string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Email", Email }};
        //    BookedNumberResponse returnParam = new BookedNumberResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetUserBookedNumbers(Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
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


        ///// <summary>
        ///// to update email address
        ///// </summary>
        ///// <param name="NewEmail">old email address</param>
        ///// <param name="OldEmail">new email address</param>
        ///// <returns></returns>
        //public UpdateEmailRequestResponse UpdateEmailRequest(string NewEmail, string OldEmail)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "NewEmail", NewEmail }, { "OldEmail", OldEmail }};
        //    UpdateEmailRequestResponse returnParam = new UpdateEmailRequestResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.UpdateEmailRequest(NewEmail, OldEmail);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "UpdateEmailRequest");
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
        ///// <summary>
        ///// to check the operation requested by customer
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public CheckOperation checkRequestedOperation(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    CheckOperation returnParam = new CheckOperation();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.checkRequestedOperation(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "checkRequestedOperation");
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

        ///// <summary>
        ///// to change number status to activate
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <returns></returns>
        //public booleanResult Redeemnumber(string MSISDN, string token, string deviceIdentifier)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN } ,{"token",token } , {"deviceIdentifier",deviceIdentifier } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.Redeemnumber(MSISDN, token, deviceIdentifier);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "Redeemnumber");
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
        ///// <summary>
        ///// to register new email
        ///// </summary>
        ///// <param name="email"email address></param>
        ///// <returns></returns>
        //public RegisterResponse Register(string email, string productCode)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    RegisterResponse returnParam = new RegisterResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.Register(email, productCode);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "Register");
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
        ///// <summary>
        ///// to terminate specific number
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <returns></returns>
        //public booleanResult Terminatenumber(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.Terminatenumber(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "Terminatenumber");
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
        ///// <summary>
        ///// to get email address using phone number
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <returns></returns>
        //public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN }};
        //    GetEmailByMsisdinResponse returnParam = new GetEmailByMsisdinResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetEmailByMsisdin(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetEmailByMsisdin");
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
        ///// <summary>
        ///// to verify email address
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public booleanResult VerifiEmailAddress(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.VerifiEmailAddress(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "VerifiEmailAddress");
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
        ///// <summary>
        ///// to generator DeepLinking
        ///// </summary>
        ///// <param name="request">information to generator DeepLinking</param>
        ///// <returns></returns>
        //public NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "request", request }};
        //    NotifiDLGeneratorResponse returnParam = new NotifiDLGeneratorResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.NotificationDeepLinkingGenerator(request);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "NotificationDeepLinkingGenerator");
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
        ///// <summary>
        ///// update the MNP reservation status
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <param name="status">new status for MNP number</param>
        ///// <returns></returns>
        //public booleanResult UpdateSavedMNP(string email, int status)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email },{ "status", status }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.UpdateSavedMNP(email, status);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "UpdateSavedMNP");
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
        ///// <summary>
        ///// to get active credit card tha associated with specific
        ///// </summary>
        ///// <param name="MSISDNs">list of phone numbers</param>
        ///// <returns></returns>
        //public GetActiveCreditCardIDsByMSISDNsResponse GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDNs", MSISDNs }};
        //    GetActiveCreditCardIDsByMSISDNsResponse returnParam = new GetActiveCreditCardIDsByMSISDNsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetActiveCreditCardIDsByMSISDNs(MSISDNs);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetActiveCreditCardIDsByMSISDNs");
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


        //public GetActiveCreditCardIDsByMSISDNsResponse GetCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDNs", MSISDNs }};
        //    GetActiveCreditCardIDsByMSISDNsResponse returnParam = new GetActiveCreditCardIDsByMSISDNsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetCreditCardIDsByMSISDNs(MSISDNs);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCreditCardIDsByMSISDNs");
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

        ///// <summary>
        ///// Getting a credit cards ids by emails
        ///// </summary>
        ///// <param name="emails">Emails for searching</param>
        ///// <returns></returns>
        //public GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>
        //    {
        //        { "emails", emails }
        //    };
        //    var returnParam = new GetCreditCardIDsByEmailsResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.GetCreditCardIDsByEmails(emails);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCreditCardIDsByEmails");
        //            return returnParam;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = new ValidationMsg()[ResponseCode.SessionTimeOut].Result;
        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = new ValidationMsg()[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = new ValidationMsg()[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = new ValidationMsg()[ResponseCode.LpGeneralerror].Result;
        //            return returnParam;
        //        }
        //    }
        //}

        ///// <summary>
        ///// generate deepLink for specific operation
        ///// </summary>
        ///// <param name="operationId">operation Id</param>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorById(int operationId, string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "operationId", operationId } , { "email", email } };
        //    DeepLinkingGeneratorByIdResponse returnParam = new DeepLinkingGeneratorByIdResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.DeepLinkingGeneratorById(operationId, email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "DeepLinkingGeneratorById");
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
        ///// <summary>
        ///// get phone number using list of credit card Ids
        ///// </summary>
        ///// <param name="CreditCardIDs">list of credit card Ids</param>
        ///// <returns></returns>
        //public GetMSISDNsByCreditCardIDsResponse GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "CreditCardIDs", CreditCardIDs }};
        //    GetMSISDNsByCreditCardIDsResponse returnParam = new GetMSISDNsByCreditCardIDsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetMSISDNsByCreditCardIDs(CreditCardIDs);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetMSISDNsByCreditCardIDs");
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
        ///// <summary>
        ///// notify the sim has been activated 
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <param name="IMSI">IMSI</param>
        ///// <param name="dealerCode">dealer Code</param>
        ///// <returns></returns>
        //public booleanResult SIMActivated(string MSISDN, string IMSI, string dealerCode)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {{ "MSISDN", MSISDN },
        //    { "IMSI", IMSI }, { "dealerCode",dealerCode} };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.SIMActivated(MSISDN, IMSI, dealerCode);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "SIMActivated");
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
        ///// <summary>
        ///// to cancel committed number
        ///// </summary>
        ///// <param name="MSISDN">phone number</param>
        ///// <returns></returns>
        //public booleanResult CancelCommitedNumber(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CancelCommitedNumber(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelCommitedNumber");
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

        ///// <summary>
        ///// to get information about delivery for specific customer
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public GetDeiveryInfoResponse GetDeiveryInfomation(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email } };
        //    GetDeiveryInfoResponse returnParam = new GetDeiveryInfoResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetDeiveryInfomation(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetDeiveryInfomation");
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
        ///// <summary>
        ///// to extend the reservation period for specific number has status initial reservation to change number
        ///// </summary>
        ///// <param name="email"></param>
        ///// <returns></returns>
        //public booleanResult ExtendInitialNumberToChange(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ExtendInitialNumberToChange(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ExtendInitialNumberToChange");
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
        ///// <summary>
        ///// to terminate account using email address
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public booleanResult TerminationAccount(string email, string terminationReason = "")
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email }, { "terminationReason", terminationReason } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.TerminationAccount(email, terminationReason);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "TerminationAccount-ExternalApis");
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
        ///// <summary>
        ///// get all delivery requests that's not delivered yet
        ///// </summary>
        ///// <returns></returns>
        //public GetOngoingDeliveryResponse GetOngoingDeliveryData()
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { };
        //    GetOngoingDeliveryResponse returnParam = new GetOngoingDeliveryResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetOngoingDeliveryData();
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetOngoingDeliveryData");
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

        ///// <summary>
        ///// to cancel scheduled actions
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <param name="ScheduledAction">ScheduledAction type</param>
        ///// <returns></returns>
        //public booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }, {"ScheduledAction",ScheduledAction.ToString() } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CancelScheduledActions(email, ScheduledAction);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelScheduledActions");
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
        ///// <summary>
        ///// to update the customer id status
        ///// </summary>
        ///// <param name="updateIDRequest">information about the customer id status</param>
        ///// <returns></returns>
        ////public booleanResult UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest)
        ////{
        ////    var outParam = new Dictionary<string, object>();
        ////    var param = new Dictionary<string, object> {
        ////    { "ApprovalAction", updateIDRequest.Action.ToString() }, {"ActionDate",updateIDRequest.ActionDate.ToString() }, {"refernceCode",updateIDRequest.refernceCode } };
        ////    booleanResult returnParam = new booleanResult();

        ////    using (Audit audit = new Audit(param, () => returnParam))
        ////    {
        ////        try
        ////        {
        ////            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        ////            outParam.Add("returnParam", returnParam);
        ////            returnParam = opration.UpdateCustomerIdStatus(updateIDRequest);
        ////            audit.NotifyOutputParameters(outParam, "", "UpdateCustomerIdStatus");
        ////            return returnParam;
        ////        }
        ////        catch (FaultException ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        ////            return returnParam;
        ////        }
        ////        catch (SessionTimeOutException stoe)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        ////            return returnParam;
        ////        }
        ////        catch (UnAuthorizedException e)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(e, null);
        ////            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

        ////            return returnParam;
        ////        }
        ////        catch (LoginIdExpireException)
        ////        {
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        ////            return returnParam;
        ////        }
        ////        catch (Exception ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);

        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        ////            return returnParam;
        ////        }
        ////    }
        ////}
        ///// <summary>
        ///// to add new strip notification on home screen for specific customer
        ///// </summary>
        ///// <param name="notificationId">notification Id</param>
        ///// <param name="email">remail address</param>
        ///// <returns></returns>
        //public booleanResult AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "notificationId", notificationId }, { "email", email }, { "startDate", startDate }, { "endDate", endDate } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            outParam.Add("returnParam", returnParam);
        //            returnParam = opration.AddHomeScreenNotification(notificationId, email, startDate, endDate);
        //            audit.NotifyOutputParameters(outParam, "", "AddHomeScreenNotification");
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

        //public UsageHistoryResponse GetUsageHistorySummary(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "msisdn", msisdn }, { "fromDate", fromDate }, { "toDate", toDate } };
        //    UsageHistoryResponse returnParam = new UsageHistoryResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            outParam.Add("returnParam", returnParam);
        //            returnParam = opration.GetUsageHistorySummary(msisdn, fromDate, toDate);
        //            audit.NotifyOutputParameters(outParam, "", "GetUsageHistorySummary");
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

        //public UsageHistoryResponse GetUsageHistorySummaryForPayAsYouGo(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "msisdn", msisdn }, { "fromDate", fromDate }, { "toDate", toDate } };
        //    UsageHistoryResponse returnParam = new UsageHistoryResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            outParam.Add("returnParam", returnParam);
        //            returnParam = opration.GetUsageHistorySummaryForPayAsYouGo(msisdn, fromDate, toDate);
        //            audit.NotifyOutputParameters(outParam, "", "GetUsageHistorySummaryForPayAsYouGo");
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


        //public PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email }, { "fromDate", fromDate }, { "toDate", toDate } };
        //    PaymentHistoryLogs returnParam = new PaymentHistoryLogs();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            outParam.Add("returnParam", returnParam);
        //            returnParam = opration.GetPaymentTransactionsHistory(email, fromDate, toDate);
        //            audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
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


        //public CustomerAge GetCustomerAge(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email } };
        //    CustomerAge returnParam = new CustomerAge();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            outParam.Add("returnParam", returnParam);
        //            returnParam = opration.GetCustomerAge(email);
        //            audit.NotifyOutputParameters(outParam, "", "GetCustomerAge");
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

        //public GetMSISDNsByCreditCardIDsResponse GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "CreditCardIDs", CreditCardIDs }};
        //    GetMSISDNsByCreditCardIDsResponse returnParam = new GetMSISDNsByCreditCardIDsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetActiveMSISDNsByCreditCardIDs(CreditCardIDs);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetActiveMSISDNsByCreditCardIDs");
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

        //public booleanResult UpdateServiceStatus(ServiceStatusObj serviceStatusObj)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "serviceStatusObj", serviceStatusObj }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.UpdateServiceStatus(serviceStatusObj);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "UpdateServiceStatus");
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

        //public CustomerPromoCodesResponse GetCustomerPromoCodes(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    CustomerPromoCodesResponse returnParam = new CustomerPromoCodesResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetCustomerPromoCodes(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCustomerPromoCodes");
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

        //public CustomerScheduledActionResponse GetCustomerScheduledActions(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    CustomerScheduledActionResponse returnParam = new CustomerScheduledActionResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetCustomerScheduledActions(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCustomerScheduledActions");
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


        //public booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", email }};
        //    booleanResult returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ModifyCustomerScheduledAction");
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

        ///// <summary>
        ///// Get registration info
        ///// If registration is not exist - register
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns>Registered customer info</returns>
        ///// 
        ///// 
        //public GetRegistrationInfoResponse GetRegistrationInfo(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email } };
        //    var returnParam = new GetRegistrationInfoResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.GetRegistrationInfo(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetRegistrationInfo");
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

        ///// <summary>
        ///// Get number info
        ///// </summary>
        ///// <param name="msisdn">Phone number</param>
        ///// <returns>Phone number info</returns>
        //public GetNumberInfoResponse GetNumberInfo(string msisdn)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", msisdn } };
        //    var returnParam = new GetNumberInfoResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.GetNumberInfo(msisdn);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetNumberInfo");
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

        ///// <summary>
        ///// Reserve special number for customer
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <param name="msisdn">Phone number</param>
        ///// <param name="vanityLevel">Vanity level</param>
        ///// <returns>Reservation response</returns>
        //public ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Email", email }, { "MSISDN", msisdn }, { "VanityLevel", vanityLevel } };
        //    var returnParam = new ReserveNumberResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.ReserveNumber(email, msisdn, vanityLevel);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ReserveNumber");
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

        ///// <summary>
        ///// check is the Account Recovery in mode
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns>booleanResult response</returns>
        //public booleanResult IsAccountRecovery(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Email", email } };
        //    var returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.IsAccountRecovery(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "IsAccountRecovery");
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

        ///// <summary>
        ///// to retrieve the customer platform (Android, iOS)
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public GetCustomerChannelResponse GetCustomerChannel(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Email", email } };
        //    var returnParam = new GetCustomerChannelResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.GetCustomerChannel(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCustomerChannel");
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


        //public booleanResult VVIPSignUp(string msisdn, string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "msisdn", msisdn }, { "email", email } };
        //    var returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.VVIPSignUp(msisdn, email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "VVIPSignUp");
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


        //public booleanResult UpdateProduct(string productCode, string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "productCode", productCode }, { "email", email } };
        //    var returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.UpdateProduct(productCode, email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "UpdateProduct");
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


        //public booleanResult SendVerificationCode(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Email", email } };
        //    var returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.SendVerificationCode(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "SendVerificationCode");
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
        //public SendVerificationCodeForVVIPCustomerResponse GenerateVerificationCodeForVVIPCustomer(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Email", email } };
        //    var returnParam = new SendVerificationCodeForVVIPCustomerResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.SendVerificationCodeForVVIPCustomer(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GenerateVerificationCodeForVVIPCustomer");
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

        //public TerminationAccounts TerminationAccounts(List<AccountDetails> accounts)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "accounts", accounts } };
        //    var returnParam = new TerminationAccounts();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            returnParam = DealerAppOnboardingOperation.TerminationAccounts(accounts);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "TerminationAccounts");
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
        //public booleanResult CancelReservation(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    booleanResult returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();

        //            returnParam = DealerAppOnboardingOperation.CancelReservation(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelReservation");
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
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //        }
        //        return returnParam;
        //    }
        //}


        //public booleanResult NotifyNobillTrigger(string MSISDN, string NotificationId, Dictionary<string, string> Parameters)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "NotificationId", NotificationId }, { "Parameters", Parameters } };
        //    booleanResult returnParam = new booleanResult() { Response = new ResponseResult() { IsSuccess = true } };
        //    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("AlternativeEmail", MSISDN);
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();
        //            // wallet update trigger
        //            if (NotificationId.ToLower() == "Wallet_Usage".ToLower())
        //            {
        //                // get the trigger balance
        //                int triggerBalance = 0;
        //                if (Parameters.ContainsKey("BalanceBelow"))
        //                {
        //                    int.TryParse(Parameters["BalanceBelow"], out triggerBalance);
        //                }
        //                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("NobilNotificationWalletAmount", triggerBalance);
        //                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("OperationName", NotificationId);

        //                using (LP.WSC.DataAccess.WSCEntities db = new LP.WSC.DataAccess.WSCEntities())
        //                {
        //                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);

        //                    if (bookedNumber == null)
        //                        return returnParam;

        //                    //Get the registration
        //                    var registration = bookedNumber.Registration;
        //                    //Set the receiver details
        //                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", MSISDN);



        //                    DataAccess.UserCreditCard userCreditCard = null;
        //                    DataAccess.Threshold itemThreshold = null;
        //                    LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse userCreditCardDetails = null;

        //                    if (triggerBalance == 10 || triggerBalance == 20)
        //                    {
        //                        //Get credit card of the customer
        //                        userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == bookedNumber.RegId && ccr.IsActive);

        //                        if (userCreditCard != null && userCreditCard.ID > 0)
        //                        {
        //                            //Get card details from payment gateway
        //                            userCreditCardDetails = (new PaymentGateWayAPIs()).GetSavedCard(userCreditCard.CreditID.ToString(), eCardBy.Id);
        //                        }
        //                        //check if the customer set auto recharge setting
        //                        itemThreshold = db.Threshold.FirstOrDefault(x => x.RegId == bookedNumber.RegId);
        //                    }
        //                    switch (triggerBalance)
        //                    {
        //                        case 10:

        //                            if (itemThreshold == null)
        //                            {
        //                                // auto-recharge is not there, send notification (DKN-63)
        //                                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "10SAR.AutoRechargeNotSet");
        //                                return returnParam;
        //                            }

        //                            // auto-recharge is there, check if the customer card support offline payment

        //                            //if (userCreditCardDetails.CreditCardBlockedMethodID == 2)
        //                            //{
        //                            //    // send doesn't support offline notification (DKN-70)
        //                            //    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "10SAR.OfflinePaymentNotSupported");
        //                            //    return returnParam;
        //                            //}

        //                            //do auto recharge
        //                            bool isSuccessPayment = false;

        //                            var paymentResponseCode = TriggerAutoRecharge(MSISDN); //need to get the response and send the notification upon

        //                            //success :) do nothing

        //                            if (isSuccessPayment && paymentResponseCode == 10) //failed auto-recharge
        //                            {
        //                                //failed due to offline payment related reason, send notification (DKN-70) 
        //                                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "10SAR.OfflinePaymentNotSupported");
        //                            }
        //                            break;

        //                        case 20:

        //                            //if (itemThreshold != null && userCreditCardDetails != null)
        //                            //{
        //                            //    if (userCreditCardDetails.CreditCardBlockedMethodID == 2)
        //                            //    {
        //                            //        // send doesn't support offline notification (DKN-69)
        //                            //        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"{(triggerBalance).ToString()}SAR");
        //                            //    }
        //                            //}
        //                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "20SAR");

        //                            break;
        //                        default:
        //                            // bs send  notification 
        //                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"{(triggerBalance).ToString()}SAR");
        //                            break;
        //                    }
        //                }
        //            }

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
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //        }

        //    }
        //    return returnParam;
        //}

        //public booleanResult HandleSRETrigger(string msisdn, string triggerType, Dictionary<string, string> parameters, string triggerKey)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", msisdn }, { "TriggerType", triggerType }, { "Parameters", parameters }, { "triggerKey", triggerKey } };
        //    booleanResult returnParam = new booleanResult() { Response = new ResponseResult() { IsSuccess = true } };
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();

        //            returnParam = DealerAppOnboardingOperation.HandleSRETrigger(msisdn, triggerType, triggerKey);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "HandleSRETrigger");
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
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //        }

        //    }
        //    return returnParam;
        //}

        //private int TriggerAutoRecharge(string msisdn)
        //{
        //    int responseCode = 0;
        //    var client = new RestClient(string.Format(_autoRechargeServiceURL, msisdn));
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Sectokn", "cb52c1fd-eea4-4c33-b70e-0099889988554");
        //    request.AddHeader("Userip", "00.1.0.0");
        //    IRestResponse response = client.Execute(request);

        //    if (!response.IsSuccessful)
        //    {
        //        var errorResponse = JsonConvert.DeserializeObject<WebAPIResponse>(response.Content);
        //        if (errorResponse != null)
        //        {
        //            responseCode = errorResponse.ErrorCode;
        //        }
        //    }
        //    return responseCode;
        //}



        //public void OnbordingRefund(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", email } };
        //    booleanResult returnParam = new booleanResult() { Response = new ResponseResult() { IsSuccess = true } };
        //    using (Audit audit = new Audit(param, () => returnParam))
        //        try
        //        {
        //            var DealerAppOnboardingOperation = new DealerAppOnboardingOperation();

        //            DealerAppOnboardingOperation.OnbordingRefund(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "OnbordingRefund");
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;

        //            throw ex;
        //        }
        //}

        //public FatherAccountId GetFatherAccountId(string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Email", Email }};
        //    FatherAccountId returnParam = new FatherAccountId();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetFatherAccountId(Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetFatherAccountId");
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

        //public booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest request)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "ValidateAndRegisterFMRequest", request }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ValidateAndRegisterFamily(request);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ValidateAndRegisterFamily");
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

        //public booleanResult CancelDealerRegistertion(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "CancelDelarRegistertion", MSISDN }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CancelDealerRegistertion(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelDealerRegistertion");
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


        //public booleanResult ChangeEmail(string OldEmail, string NewEmail)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "OldEmail", OldEmail },{"NewEmail", NewEmail } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ChangeEmail(OldEmail, NewEmail);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ChangeEmail");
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



        //public CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "CRMAccountNumber", CRMAccountNumber }};
        //    CreditCardDetailsResponse returnParam = new CreditCardDetailsResponse();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetCreditCardDetails(CRMAccountNumber);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCreditCardDetails");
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

        //public booleanResult CancelDelarRegistertion(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "CancelDelarRegistertion", MSISDN }};
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CancelDealerRegistertion(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelDealerRegistertion");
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


        //public void MNPStatus(string MSISDN, int statusId)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN },{"statusId", statusId} };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            opration.MNPStatus(MSISDN, statusId);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "MNPStatus");
        //            //return returnParam;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            // return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            // return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            //return returnParam;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            // return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            //return returnParam;
        //        }
        //    }
        //}

        //public booleanResult CancelInitialReservation(string MSISDN, string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN },{"Email", Email} };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.CancelInitialReservation(MSISDN, Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CancelInitialReservation");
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

        //public booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN },{"Email", Email},{"ExtensionPeriodinDays", ExtensionPeriodinDays} };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ExtendNumberReservation(MSISDN, Email, ExtensionPeriodinDays);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ExtendNumberReservation");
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

        //public BookedNumberResponseV2 GetAllUserBookedNumbers(string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Email", Email }};
        //    BookedNumberResponseV2 returnParam = new BookedNumberResponseV2();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.GetAllUserBookedNumbers(Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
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

        ////public BookedNumberResponseV2 GetAllUserBookedNumbersV2(string Email)
        ////{
        ////    var outParam = new Dictionary<string, object>();
        ////    var param = new Dictionary<string, object> {
        ////    { "Email", Email }};
        ////    BookedNumberResponseV2 returnParam = new BookedNumberResponseV2();

        ////    using (Audit audit = new Audit(param, () => returnParam))
        ////    {
        ////        try
        ////        {
        ////            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        ////            returnParam = opration.GetAllUserBookedNumbersV2(Email);
        ////            outParam.Add("returnParam", returnParam);
        ////            audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
        ////            return returnParam;
        ////        }
        ////        catch (FaultException ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        ////            return returnParam;
        ////        }
        ////        catch (SessionTimeOutException stoe)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        ////            return returnParam;
        ////        }
        ////        catch (UnAuthorizedException e)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(e, null);
        ////            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        ////            return returnParam;
        ////        }
        ////        catch (LoginIdExpireException)
        ////        {
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        ////            return returnParam;
        ////        }
        ////        catch (Exception ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);

        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        ////            return returnParam;
        ////        }
        ////    }
        ////}

        //public booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "Email", email },{"expiredNumber",expiredNumber },{"extensionPeriodinDays",extensionPeriodinDays } };
        //    booleanResult returnParam = new booleanResult();

        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.ReBookExpiredNumber(expiredNumber, email, extensionPeriodinDays);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ReBookExpiredNumber");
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


        //public GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", email } };
        //    var Extra = new Dictionary<string, string> { { "Numberselection", "96657123456" } };
        //    GetOnboardingFulfillmentsResponse returnParam = new GetOnboardingFulfillmentsResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //        try
        //        {
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "OnbordingRefund");

        //            //returnParam.ListOf = new List<OnboardingFulfillment>();

        //            //OnboardingFulfillment NumberSelection = new OnboardingFulfillment();
        //            //NumberSelection.OnboardingItemType = "Number Selection";
        //            //Item ListOfItems1 = new Item();
        //            //ListOfItems1.Key = "60142";
        //            //ListOfItems1.ExtraData = new Dictionary<string, string> { { "MSISDN", "966573890886" } };
        //            //NumberSelection.ListOfItems = new List<Item>();
        //            //NumberSelection.ListOfItems.Add(ListOfItems1);
        //            //Item ListOfItems2 = new Item();
        //            //ListOfItems2.ExtraData = new Dictionary<string, string> { { "Vanity level", "legendary" } };
        //            //ListOfItems2.Key = "60142";
        //            //NumberSelection.ListOfItems.Add(ListOfItems2);
        //            //Item ListOfItems3 = new Item();
        //            //ListOfItems3.ExtraData = new Dictionary<string, string> { { "Reservation Date", "2020-03-23 14:30:28.460" } };
        //            //ListOfItems3.Key = "60142";
        //            //NumberSelection.ListOfItems.Add(ListOfItems3);
        //            //Item ListOfItems4 = new Item();
        //            //ListOfItems4.ExtraData = new Dictionary<string, string> { { "Expiry Date", "2020-04-22 14:34:35.180" } };
        //            //ListOfItems4.Key = "60142";
        //            //NumberSelection.ListOfItems.Add(ListOfItems3);
        //            //returnParam.ListOf.Add(NumberSelection);


        //            //OnboardingFulfillment PlanSelection = new OnboardingFulfillment();
        //            //PlanSelection.OnboardingItemType = "Plan Selection";
        //            //Item ListOfItemsp = new Item();
        //            //ListOfItemsp.Key = "78371";
        //            //ListOfItemsp.ExtraData = new Dictionary<string, string> { { "plan Ids", "9,54" } };
        //            //PlanSelection.ListOfItems = new List<Item>();
        //            //PlanSelection.ListOfItems.Add(ListOfItemsp);

        //            //Item ListOfItemsp2 = new Item();
        //            //ListOfItemsp2.ExtraData = new Dictionary<string, string> { { "promo Id", "7" } };
        //            //ListOfItemsp2.Key = "78371";
        //            //PlanSelection.ListOfItems.Add(ListOfItemsp2);

        //            //returnParam.ListOf.Add(PlanSelection);

        //            //OnboardingFulfillment AccountCreated = new OnboardingFulfillment();
        //            //AccountCreated.OnboardingItemType = "Account Created";
        //            //Item ListOfItemsA = new Item();
        //            //ListOfItemsA.Key = "78371";
        //            //ListOfItemsA.ExtraData = new Dictionary<string, string> { { "Email", "plan1002@mailinator.com" } };
        //            //AccountCreated.ListOfItems = new List<Item>();
        //            //AccountCreated.ListOfItems.Add(ListOfItemsA);

        //            //Item ListOfItemspA2 = new Item();
        //            //ListOfItemspA2.ExtraData = new Dictionary<string, string> { { "Registration Date", "2020-03-23 14:31:59.700" } };
        //            //ListOfItemspA2.Key = "78371";
        //            //AccountCreated.ListOfItems.Add(ListOfItemspA2);

        //            //Item ListOfItemspA3 = new Item();
        //            //ListOfItemspA3.ExtraData = new Dictionary<string, string> { { "Account Type", "Main Account" } };
        //            //ListOfItemspA3.Key = "78371";
        //            //AccountCreated.ListOfItems.Add(ListOfItemspA3);

        //            //returnParam.ListOf.Add(AccountCreated);

        //            //OnboardingFulfillment Payment = new OnboardingFulfillment();
        //            //Payment.OnboardingItemType = "Payment";
        //            //Item ListOfItemsPayment = new Item();
        //            //ListOfItemsPayment.Key = null;
        //            //ListOfItemsPayment.ExtraData = new Dictionary<string, string> { { "Amount", "1000" } };
        //            //Payment.ListOfItems = new List<Item>();
        //            //Payment.ListOfItems.Add(ListOfItemsPayment);

        //            //Item ListOfItemspPayment2 = new Item();
        //            //ListOfItemspPayment2.ExtraData = new Dictionary<string, string> { { "Payment Date", "2020-03-23 14:31:59.700" } };
        //            //ListOfItemspPayment2.Key = null;
        //            //Payment.ListOfItems.Add(ListOfItemspPayment2);
        //            //returnParam.ListOf.Add(Payment);

        //            //OnboardingFulfillment Delivery = new OnboardingFulfillment();
        //            //Delivery.OnboardingItemType = "Delivery";
        //            //Item ListOfItemsDelivery = new Item();
        //            //ListOfItemsDelivery.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
        //            //ListOfItemsDelivery.ExtraData = new Dictionary<string, string> { { "Request Time", "2020-03-23 14:31:59.700" } };
        //            //Delivery.ListOfItems = new List<Item>();
        //            //Delivery.ListOfItems.Add(ListOfItemsDelivery);

        //            //Item ListOfItemspDelivery2 = new Item();
        //            //ListOfItemspDelivery2.ExtraData = new Dictionary<string, string> { { "Driver Name", "Ahmad" } };
        //            //ListOfItemspDelivery2.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
        //            //NumberSelection.ListOfItems.Add(ListOfItemspDelivery2);

        //            //Item ListOfItemspDelivery3 = new Item();
        //            //ListOfItemspDelivery3.ExtraData = new Dictionary<string, string> { { "Request Status", "Delivered" } };
        //            //ListOfItemspDelivery3.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
        //            //Delivery.ListOfItems.Add(ListOfItemspDelivery3);


        //            //returnParam.ListOf.Add(Delivery);

        //            //OnboardingFulfillment SIMScan = new OnboardingFulfillment();
        //            //SIMScan.OnboardingItemType = "SIM Scan";
        //            //Item ListOfItemsSIMScan = new Item();
        //            //ListOfItemsSIMScan.Key = "60537";
        //            //ListOfItemsSIMScan.ExtraData = new Dictionary<string, string> { { "IMSI", "1009389634" } };
        //            //SIMScan.ListOfItems = new List<Item>();
        //            //SIMScan.ListOfItems.Add(ListOfItemsSIMScan);

        //            //Item ListOfItemspSIMScan2 = new Item();
        //            //ListOfItemspSIMScan2.ExtraData = new Dictionary<string, string> { { "Sim Type", "Ahmad" } };
        //            //ListOfItemspSIMScan2.Key = "60537";
        //            //SIMScan.ListOfItems.Add(ListOfItemspDelivery2);




        //            //returnParam.ListOf.Add(SIMScan);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;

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
        //}

        //public booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", Email },{"OnboardingItemType",OnboardingItemType },{"Key",Key } };

        //    booleanResult returnParam = new booleanResult();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            //DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            //returnParam = opration.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ModifyCustomerScheduledAction");
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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

        //public DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "deviceId", deviceId }};

        //    DevicePropertiesResponse returnParam = new DevicePropertiesResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {

        //            //returnParam = DealerAppOnboardingOperation.GetDevicePropertyByDeviceId(deviceId);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetDevicePropertyByDeviceId");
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

        //public DevicePropertiesResponse GetDevicePropertyByEmail(string Email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "email", Email }};

        //    DevicePropertiesResponse returnParam = new DevicePropertiesResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {

        //            //returnParam = DealerAppOnboardingOperation.GetDevicePropertyByEmail(Email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetDevicePropertyByEmail");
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

        ////public PaymentbooleanResult PaymentTool(string PaymentId)
        ////{
        ////    var outParam = new Dictionary<string, object>();
        ////    var param = new Dictionary<string, object>
        ////    {
        ////    };

        ////    PaymentbooleanResult returnParam = new PaymentbooleanResult();
        ////    using (Audit audit = new Audit(param, () => returnParam))
        ////    {
        ////        try
        ////        {
        ////            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        ////            returnParam = opration.PaymentTool(PaymentId);
        ////            outParam.Add("returnParam", returnParam);
        ////            audit.NotifyOutputParameters(outParam, "", "PaymentTool");
        ////            return returnParam;
        ////        }
        ////        catch (FaultException ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        ////            return returnParam;
        ////        }
        ////        catch (SessionTimeOutException stoe)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        ////            return returnParam;
        ////        }
        ////        catch (UnAuthorizedException e)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(e, null);
        ////            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        ////            return returnParam;
        ////        }
        ////        catch (LoginIdExpireException)
        ////        {
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        ////            return returnParam;
        ////        }
        ////        catch (Exception ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);

        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        ////            return returnParam;
        ////        }
        ////    }
        ////}
        ////public AddpaymentResult AddPaymentTool(string  PaymentTransactionids)
        ////{
        ////    var outParam = new Dictionary<string, object>();
        ////    var param = new Dictionary<string, object>
        ////    {
        ////    };

        ////    AddpaymentResult returnParam = new AddpaymentResult();
        ////    using (Audit audit = new Audit(param, () => returnParam))
        ////    {
        ////        try
        ////        {
        ////            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        ////            returnParam = opration.AddPaymentTool(PaymentTransactionids);
        ////            outParam.Add("returnParam", returnParam);
        ////            audit.NotifyOutputParameters(outParam, "", "PaymentTool");
        ////            return returnParam;
        ////        }
        ////        catch (FaultException ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        ////            return returnParam;
        ////        }
        ////        catch (SessionTimeOutException stoe)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        ////            return returnParam;
        ////        }
        ////        catch (UnAuthorizedException e)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(e, null);
        ////            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        ////            return returnParam;
        ////        }
        ////        catch (LoginIdExpireException)
        ////        {
        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        ////            return returnParam;
        ////        }
        ////        catch (Exception ex)
        ////        {
        ////            LP.WSC.Core.Logs.Logs.Error(ex, null);

        ////            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        ////            return returnParam;
        ////        }
        ////    }
        ////}


        ////    public  bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        ////    {
        ////        var outParam = new Dictionary<string, object>();
        ////        var param = new Dictionary<string, object> {
        ////        { "email", paymentTransactionId }};

        ////        bool returnParam = false;
        ////        int responseCode1;
        ////        using (Audit audit = new Audit(param, () => returnParam))
        ////        {
        ////            try
        ////            {

        ////                returnParam = DealerAppOnboardingOperation.ConfirmOneTimeRecharge(paymentTransactionId, orderID, status, out responseCode1);
        ////                outParam.Add("returnParam", returnParam);
        ////                audit.NotifyOutputParameters(outParam, "", "GetDevicePropertyByEmail");
        ////                responseCode = responseCode1;
        ////                return returnParam;
        ////            }
        ////            catch
        ////            {
        ////                responseCode = 1;
        ////                return returnParam;
        ////            }

        ////        }
        ////    }


        ////    public bool _ConfirmPayfortPayment(int paymentTransactionID, string cardid, string orderId, ePaymentStatus status, string callBackData, int DeliveryCount, out int responseCode)
        ////    {
        ////        bool result = false;
        ////        responseCode = 1;
        ////        //NumberBooking numberBookingObj = new NumberBooking();
        ////        //RegisterCCWVerify registerCCWVerify = new RegisterCCWVerify();
        ////        //RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance();
        ////        //ChangeNumber changenumber = new ChangeNumber();
        ////        //ConfirmDelivery confirmdelivery = new ConfirmDelivery();

        ////        var paymentTransaction = GetPaymentById(paymentTransactionID);
        ////        switch (paymentTransaction.ServiceId)
        ////        {
        ////            case (int)LP.WSC.Core.Utilites.Services.BookingNumber:
        ////            //   result = numberBookingObj.ConfirmCommitReservationPaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
        ////                  break;
        ////            case (int)LP.WSC.Core.Utilites.Services.VerifyCC:
        ////                //result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
        ////                break;
        ////            case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment:
        ////                //result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
        ////                break;
        ////            case (int)LP.WSC.Core.Utilites.Services.OneTimeRecharge:
        ////            case (int)LP.WSC.Core.Utilites.Services.TopUp:
        ////            case (int)LP.WSC.Core.Utilites.Services.QuickRecharge:
        ////                if (bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IgnorefirstRechargeCall"]) && DeliveryCount <= 1)
        ////                {
        ////                    result = false;
        ////                }
        ////                else
        ////                {

        ////                    result = ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
        ////                }
        ////                break;
        ////            //case (int)LP.WSC.Core.Utilites.Services.CancellationDeliveryFees:
        ////            //    result = confirmdelivery.ConfirmCancelDeliveryOnlinePaymentCallBack(paymentTransactionID, orderId, status, callBackData, out responseCode);
        ////            //    break;
        ////            //case (int)LP.WSC.Core.Utilites.Services.NumbeChangeFee:
        ////            //    result = changenumber.ConfirmChangeNumberOnlinePaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
        ////            //    break;
        ////            //case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge:
        ////            //    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
        ////            //    result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
        ////            //    break;



        ////        }
        ////        return result;
        ////    }

        ////    public ServicePayment GetPaymentById(int PaymentTransactionId)
        ////    {
        ////        using (WSCEntities db = new WSCEntities())
        ////        {
        ////            var ServicePayment = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == PaymentTransactionId);

        ////            return ServicePayment;
        ////        }
        ////    }
        ////}

        //public GetInitialCustomersForCertainPeriodResponse GetInitialCustomersForCertainPeriod(DateTime fromDate, DateTime toDate)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "fromDate", fromDate },{ "toDate", toDate } };
        //    GetInitialCustomersForCertainPeriodResponse returnParam = new GetInitialCustomersForCertainPeriodResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            returnParam = DealerAppOnboardingOperation.GetInitialCustomersForCertainPeriod(fromDate, toDate);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetInitialCustomersForCertainPeriod");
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

        //public GetCustomerPropertiesResponse GetCustomerProperties(string MSISDN, List<string> properties)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN },{ "properties", properties } };
        //    GetCustomerPropertiesResponse returnParam = new GetCustomerPropertiesResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            returnParam = DealerAppOnboardingOperation.GetCustomerProperties(MSISDN, properties);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "GetCustomerProperties");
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

        //public bool IsCustomerDownloadedApp(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> {
        //    { "MSISDN", MSISDN } };

        //    bool returnParam = new bool();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            DealerAppOnboardingOperation opration = new DealerAppOnboardingOperation();
        //            returnParam = opration.IsCustomerDownloadedApp(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "IsCustomerDownloadedApp");
        //            //returnParam = true;
        //            return returnParam;
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam = false;
        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam = false;
        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(e, null);
        //            returnParam = false;
        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam = false;
        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam = false;
        //            return returnParam;
        //        }
        //    }
        //}

        //public PaymentTestToolResponse PaymentTestTool(string Regids)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Regids", Regids }};
        //    PaymentTestToolResponse returnParam = new PaymentTestToolResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            returnParam = DealerAppOnboardingOperation.PaymentTestTool(Regids);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "PaymentTestTool");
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

        //public CustomerIdentityResponse CustomerIdentity(string email)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "email", email } };
        //    CustomerIdentityResponse returnParam = new CustomerIdentityResponse();
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            returnParam = DealerAppOnboardingOperation.CustomerIdentity(email);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "CustomerIdentity");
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
    }
}
